using System;
using System.Collections.Generic;
using Automica.View;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using System.Linq;

public class DragDrop : MonoBehaviour
{
    [SerializeField] UIDocument document;        // UIDocument của CreativeBar
    [SerializeField] ParticleView prefab;
    [SerializeField] SimulationChamber chamber;
    [SerializeField] ParametersPanel parameters;
    [SerializeField] ElectricFieldView fieldView;
    [SerializeField] PhotonSystem photons;
    
    public readonly List<Particle> Particles = new();
    public IReadOnlyList<ParticleView> Views => views;

    readonly List<ParticleView> views = new();
    VisualElement activeSlot;
    int activePointerId;
    ParticleView ghost;
    float appliedChamberScale = 1f;
    string placementId;
    VisualElement placementSlot;
    ParticleView preview;
    GameObject guide;
    Mesh guideMesh;
    Material guideMaterial;
    bool waitForPointerMove;
    Vector2 lastPlacementPointer;
    int placementClickFrame = -1;
    public bool IsPlacementPreview { get; private set; }
    public bool PlacementClickedThisFrame => Time.frameCount == placementClickFrame;

    void Start()   // chạy sau khi UI đã dựng trong OnEnable
    {
        if (!document || !parameters || !chamber)
        {
            Debug.LogError("DragDrop cần UIDocument, ParametersPanel và SimulationChamber.", this);
            enabled = false;
            return;
        }

        var root = document.rootVisualElement;
        root.RegisterCallback<PointerDownEvent>(OnRootDown, TrickleDown.TrickleDown);

        parameters.ResetClicked += Clear;
        parameters.GridPlanesChanged += ApplyGridPlanes;
        appliedChamberScale = parameters.ChamberScale;
        if (chamber)
        {
            chamber.SetScale(appliedChamberScale);
            parameters.ChamberScaleChanged += ApplyChamberScale;
        }
        if (chamber)
        {
            parameters.GetGridPlanes(out bool xy, out bool xz, out bool yz);
            chamber.SetGridPlanes(xy, xz, yz);
        }
        fieldView.Source = () => Particles.Select(p => (p.Position, p.Charge));
    }

    void OnRootDown(PointerDownEvent e)
    {
        var element = e.target as VisualElement;
        while (element != null && element != document.rootVisualElement)
        {
            if (!string.IsNullOrEmpty(element.name)
                && element.name.EndsWith("-slot", StringComparison.Ordinal))
            {
                OnDown(element, e);
                return;
            }
            element = element.parent;
        }
    }

    void OnDestroy()
    {
        ClearPlacement();
        if (guide) Destroy(guide);
        if (guideMesh) Destroy(guideMesh);
        if (guideMaterial) Destroy(guideMaterial);
        if (!parameters) return;
        parameters.ResetClicked -= Clear;
        parameters.GridPlanesChanged -= ApplyGridPlanes;
        if (chamber) parameters.ChamberScaleChanged -= ApplyChamberScale;
    }

    void ApplyChamberScale(float newScale)
    {
        if (!chamber) return;
        newScale = Mathf.Clamp(newScale, 0.1f, 10f);
        if (Mathf.Approximately(newScale, appliedChamberScale)) return;

        float ratio = newScale / appliedChamberScale;
        Vector3 center = chamber.transform.position;
        var done = new HashSet<Particle>();
        foreach (Particle particle in Particles)
        {
            if (particle.Mass <= 0f || done.Contains(particle)) continue;
            var group = particle is Atom a && a.Molecule != null
                ? a.Molecule.Atoms.Cast<Particle>().ToList()
                : new List<Particle> { particle };
            float mass = 0f;
            Vector3 com = Vector3.zero;
            foreach (var p in group)
            {
                mass += p.Mass;
                com += p.Position * p.Mass;
            }
            if (mass <= 0f) continue;
            com /= mass;
            // Dời cả phân tử theo khối tâm, giữ độ dài và dao động bên trong.
            foreach (var p in group)
            {
                p.Position += (com - center) * (ratio - 1f);
                p.Trail.Clear();
                done.Add(p);
            }
            // Giữ cả nhóm trong buồng mới mà không ép ngắn liên kết.
            Vector3 half = chamber.Size * (0.5f * ratio);
            Vector3 correction = Vector3.zero;
            for (int k = 0; k < 3; k++)
            {
                float low = float.PositiveInfinity, high = float.NegativeInfinity;
                foreach (var p in group)
                {
                    float radius = p.Diameter * 0.5f;
                    low = Mathf.Min(low, p.Position[k] - radius);
                    high = Mathf.Max(high, p.Position[k] + radius);
                }
                float min = center[k] - half[k] - low;
                float max = center[k] + half[k] - high;
                correction[k] = min <= max ? Mathf.Clamp(0f, min, max) : (min + max) * 0.5f;
            }
            foreach (var p in group) p.Position += correction;
        }

        chamber.SetScale(newScale);
        appliedChamberScale = newScale;
    }

    void ApplyGridPlanes(bool xy, bool xz, bool yz)
    {
        if (chamber) chamber.SetGridPlanes(xy, xz, yz);
    }

    void OnDown(VisualElement source, PointerDownEvent e)
    {
        Debug.Log($"Down {source.name}, launch={parameters.LaunchMode}, ghost={ghost}");
        if (e.button != 0 || ghost) return;
        string slotId = source.name.Substring(0, source.name.Length - "-slot".Length);
        if (!parameters.LaunchMode)
        {
            if (placementSlot == source) ClearPlacement();
            else
            {
                ClearPlacement();
                placementSlot = source;
                placementId = slotId;
                source.AddToClassList("card--selected");
            }
        }
        if (ParticleCatalog.Find(slotId)?.family == "boson")
        {
            if (parameters.LaunchMode) ToggleLaunch(source);
            return;
        }


        if (!prefab)
        {
            Debug.LogError("DragDrop chưa được gán ParticleView prefab.", this);
            return;
        }

        activeSlot = source;
        activePointerId = e.pointerId;
        activeSlot.RegisterCallback<PointerMoveEvent>(OnMove);
        activeSlot.RegisterCallback<PointerUpEvent>(OnUp);
        activeSlot.RegisterCallback<PointerCaptureOutEvent>(OnCaptureOut);
        activeSlot.CapturePointer(e.pointerId);
        ghost = Instantiate(prefab, WorldPoint(e.position), Quaternion.identity);
    }

    void OnMove(PointerMoveEvent e)
    {
        if (ghost) ghost.transform.position = WorldPoint(e.position);
    }

    void OnUp(PointerUpEvent e)
    {
        Debug.Log($"Up ghost={ghost}, pick={activeSlot?.panel.Pick(e.position)}");
        if (!ghost || activeSlot == null || e.button != 0) return;

        var picked = activeSlot.panel.Pick(e.position);
        if (parameters.LaunchMode && picked != null && (picked == activeSlot || activeSlot.Contains(picked)))
            ToggleLaunch(activeSlot);

        if (activeSlot.panel.Pick(e.position) == null)   // không thả lên UI
        {
            string id = activeSlot.name.EndsWith("-slot", StringComparison.Ordinal)
                ? activeSlot.name.Substring(0, activeSlot.name.Length - 5)
                : "particle";
            var title = activeSlot.Q<Label>(className: "title");
            var def = ParticleCatalog.Find(id);
            Particle particle = (Particle)AtomCatalog.Create(def) ?? new Particle
            {
                Id = id,
                DisplayName = title?.text ?? id,
                Position = WorldPoint(e.position)
            };

            if (def != null)
            {
                particle.Id = def.id;
                particle.Mass = def.mass;
                particle.Charge = def.charge;
                particle.Diameter = def.displayDiameter;
                particle.MeshImagePath = def.meshImage;
            }
            particle.Position = WorldPoint(e.position);

            IonSpeciesCatalog.InitializeDecay(id, particle);
            ghost.Bind(particle);
            if (id == "electron" || id == "proton" || id == "neutron")
            particle.SpinZ = Particle.RandomSpin();
            Particles.Add(particle);
            views.Add(ghost);
            Debug.Log($"Created particle '{particle.Id}' at {particle.Position}.", this);
            ghost = null;
            UpdateComposition();
        }
        Cancel();
    }

    void OnCaptureOut(PointerCaptureOutEvent e) => Cancel();


    void Cancel()
    {
        if (ghost) Destroy(ghost.gameObject);
        ghost = null;
        if (activeSlot == null) return;

        activeSlot.UnregisterCallback<PointerMoveEvent>(OnMove);
        activeSlot.UnregisterCallback<PointerUpEvent>(OnUp);
        activeSlot.UnregisterCallback<PointerCaptureOutEvent>(OnCaptureOut);
        if (activeSlot.HasPointerCapture(activePointerId)) activeSlot.ReleasePointer(activePointerId);
        activeSlot = null;
    }

    void Clear()
    {
        foreach (var v in views) Destroy(v.gameObject);
        views.Clear();
        Particles.Clear();
        parameters.SetComposition(0, 0, 0, 0, 0);
    }

    Vector3 WorldPoint(Vector2 p)
    {
        Camera cam = Camera.main;
        Rect r = activeSlot.panel.visualTree.worldBound;
        Ray ray = cam.ViewportPointToRay(new Vector3(p.x / r.width, 1f - p.y / r.height));

        Vector3 center = chamber.transform.position;
        // Keep placement in 3D along the pointer ray, close to the camera.
        float distanceToChamber = Vector3.Distance(cam.transform.position, center);
        float placementDistance = Mathf.Max(cam.nearClipPlane + 0.1f, distanceToChamber * 0.9f);
        Vector3 pos = ray.GetPoint(placementDistance);

        Vector3 half = chamber.Size * 0.5f;
        return Vector3.Max(center - half, Vector3.Min(center + half, pos));
    }

    public void Move(ParticleView view, Vector3 position)
    {
        Vector3 center = chamber.transform.position;
        Vector3 half = chamber.Size * 0.5f;
        float radius = view.Model != null ? Mathf.Max(0f, view.Model.Diameter * 0.5f) : 0f;
        Vector3 centerLimit = Vector3.Max(Vector3.zero, half - Vector3.one * radius);
        position = Vector3.Max(center - centerLimit, Vector3.Min(center + centerLimit, position));
        
        view.Model.Trail.Clear();

        view.Model.Position = position;
        view.Model.Velocity = Vector3.zero;
        view.transform.position = position;
    }

    public void Remove(ParticleView view)
    {
        if (!view || !views.Remove(view)) return;
        MolecularForces.Unbind(view.Model);
        Particles.Remove(view.Model);
        Destroy(view.gameObject);
        UpdateComposition();
    }

    void UpdateComposition()
    {
        int p = 0, n = 0, e = 0;
        foreach (var x in Particles)
        {
            var atom = AtomCatalog.Find(x.Id);
            if (atom != null)
            {
                p += atom.protons;
                n += atom.neutrons;
                e += atom.protons - Mathf.RoundToInt(x.Charge);
            }
            else if (x.Id == "proton") p++;
            else if (x.Id == "neutron") n++;
            else if (x.Id == "electron") e++;
        }
        int q = Mathf.RoundToInt(Particles.Sum(x => x.Charge));
        parameters.SetComposition(Particles.Count, p, n, e, q);
    }
    
    public void Spawn(string id, Vector3 position, Vector3 velocity, float? chargeOverride = null)
    {
        var molecule = MoleculeCatalog.Find(id);
        if (molecule != null)
        {
            var atoms = new List<Atom>();
            foreach (var site in molecule.atoms)
                if (site == null || AtomCatalog.Find(site.atom) == null) return;
            foreach (var site in molecule.atoms)
            {
                int before = Particles.Count;
                Spawn(site.atom, position + site.Position, velocity);
                if (Particles.Count == before || Particles[Particles.Count - 1] is not Atom atom) return;
                atoms.Add(atom);
            }
            foreach (var bond in molecule.bonds)
                if (bond.a >= 0 && bond.b >= 0 && bond.a < atoms.Count && bond.b < atoms.Count && bond.a != bond.b)
                    new Molecule(atoms[bond.a], atoms[bond.b], Mathf.Clamp(bond.order, 1, 3));
            return;
        }
        var def = ParticleCatalog.Find(id);
        if (def == null) return;

        if (def.family == "boson")
        {
            float energy = id == "photon" ? 1239.842f / parameters.PhotonWavelength : def.energyEv;
            photons.Emit(position, velocity, energy);
            return;
        }

        Particle particle = (Particle)AtomCatalog.Create(def) ?? new Particle
        {
            Id = def.id, DisplayName = def.label,
            Mass = def.mass, Charge = chargeOverride ?? def.charge, Diameter = def.displayDiameter,
            MeshImagePath = def.meshImage,
            Position = position, Velocity = velocity
        };
        particle.Charge = chargeOverride ?? def.charge;
        particle.Position = position;
        particle.Velocity = velocity;
        var view = Instantiate(prefab, position, Quaternion.identity);
        IonSpeciesCatalog.InitializeDecay(id, particle);
        view.Bind(particle);
        if (id == "electron" || id == "proton" || id == "neutron")
        particle.SpinZ = Particle.RandomSpin();
        Particles.Add(particle);
        views.Add(view);
        Debug.Log($"Created particle '{particle.Id}' at {particle.Position} with velocity {particle.Velocity}.", this);
        UpdateComposition();
    }

    // Launch all of particles
    public string LaunchId { get; private set; }   // null = chưa chọn hạt nào
    VisualElement launchSlot;

    void ToggleLaunch(VisualElement slot)
    {
        bool same = launchSlot == slot;
        ClearLaunchSelection();
        if (same) return;

        launchSlot = slot;
        LaunchId = slot.name.Substring(0, slot.name.Length - "-slot".Length);
        slot.AddToClassList("card--selected");
    }

    void ClearLaunchSelection()
    {
        launchSlot?.RemoveFromClassList("card--selected");
        launchSlot = null;
        LaunchId = null;
    }

    void Update()
    {
        if (!parameters) return;
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            ClearPlacement();
            ClearLaunchSelection();
            Cancel();
        }
        if (parameters.LaunchMode)
        {
            if (placementId != null) ClearPlacement();
            return; // Launch Mode handles its own selection and firing.
        }
        if (LaunchId != null)
            ClearLaunchSelection();
        UpdatePlacement();
    }

    void ClearPlacement()
    {
        waitForPointerMove = false;
        placementSlot?.RemoveFromClassList("card--selected");
        placementSlot = null;
        placementId = null;
        HidePreview();
    }

    void HidePreview()
    {
        IsPlacementPreview = false;
        if (preview) Destroy(preview.gameObject);
        preview = null;
        if (guide) guide.SetActive(false);
    }

    void UpdatePlacement()
    {
        if (!parameters || parameters.LaunchMode) { HidePreview(); return; }
        var mouse = Mouse.current;
        var cam = Camera.main;
        if (placementId == null || activeSlot != null || mouse == null || !cam || !prefab)
        { HidePreview(); return; }
        Vector2 pointer = mouse.position.ReadValue();
        if (waitForPointerMove)
        {
            if ((pointer - lastPlacementPointer).sqrMagnitude < 1f)
            { HidePreview(); return; }
            waitForPointerMove = false;
        }
        if (ParametersPanel.IsPointerOverUI(pointer) || CreativeBar.IsPointerOverUI(pointer) ||
            !chamber.IsScreenPointInsideBox(pointer))
        { HidePreview(); return; }

        Vector3 anchor = chamber.transform.position;
        float nearest = float.PositiveInfinity;
        foreach (var view in views)
        {
            if (!view) continue;
            float distance = (view.transform.position - cam.transform.position).sqrMagnitude;
            if (distance < nearest) { nearest = distance; anchor = view.transform.position; }
        }
        // Place on the horizontal world XZ plane through the nearest object.
        var plane = new Plane(Vector3.up, anchor);
        Ray ray = cam.ScreenPointToRay(pointer);
        if (!plane.Raycast(ray, out float t)) { HidePreview(); return; }
        Vector3 point = ray.GetPoint(t);
        var bounds = new Bounds(chamber.transform.position, chamber.Size);
        if (!bounds.Contains(point)) { HidePreview(); return; }

        if (!preview)
        {
            preview = Instantiate(prefab, point, Quaternion.identity);
            foreach (var collider in preview.GetComponentsInChildren<Collider>()) collider.enabled = false;
            var def = ParticleCatalog.Find(placementId);
            if (def == null) { HidePreview(); return; }
            preview.Bind((Particle)AtomCatalog.Create(def) ?? new Particle
            {
                Id = def.id, DisplayName = def.label,
                Mass = def.mass, Charge = def.charge, Diameter = def.displayDiameter,
                MeshImagePath = def.meshImage, Position = point
            });
        }
        preview.Model.Position = point;
        preview.transform.position = point;
        IsPlacementPreview = true;
        DrawGuide(anchor, point);
        if (mouse.leftButton.wasPressedThisFrame)
        {
            placementClickFrame = Time.frameCount;
            lastPlacementPointer = pointer;
            waitForPointerMove = true;
            var def = ParticleCatalog.Find(placementId);
            Spawn(placementId, point, def?.family == "boson" ? cam.transform.forward : Vector3.zero);
            HidePreview();
        }
    }

    void DrawGuide(Vector3 a, Vector3 b)
    {
        if (!guide)
        {
            guide = new GameObject("Placement guide");
            guideMesh = new Mesh { name = "Dashed placement guide" };
            guide.AddComponent<MeshFilter>().sharedMesh = guideMesh;
            guideMaterial = new Material(Shader.Find("Sprites/Default"));
            guide.AddComponent<MeshRenderer>().sharedMaterial = guideMaterial;
        }
        guide.SetActive(true);
        Camera cam = Camera.main;
        float length = cam ? Vector2.Distance(cam.WorldToScreenPoint(a), cam.WorldToScreenPoint(b)) : 0f;
        int count = Mathf.Clamp(Mathf.CeilToInt(length / 12f), 1, 512);
        var points = new Vector3[count * 2];
        for (int i = 0; i < count; i++)
        {
            points[2 * i] = Vector3.Lerp(a, b, i / (float)count);
            points[2 * i + 1] = Vector3.Lerp(a, b, (i + 0.55f) / count);
        }
        guideMesh.Clear();
        guideMesh.vertices = points;
        guideMesh.SetIndices(System.Linq.Enumerable.Range(0, points.Length).ToArray(), MeshTopology.Lines, 0);
        guideMesh.RecalculateBounds();
    }
    void LateUpdate()
    {
        if (!chamber) return;
        float limit = chamber.MaxSide * 2f;
        for (int i = views.Count - 1; i >= 0; i--)
        {
            Particle p = views[i].Model;
            if (p.Id == "neutrino" &&
                (p.Position - chamber.transform.position).sqrMagnitude > limit * limit)
                Remove(views[i]);
        }
    }

    public Particle FormHydrogen(Particle p, Particle e)
    {
        var definition = ParticleCatalog.Find("hydrogen");
        float mass = definition != null ? definition.mass : p.Mass + e.Mass;
        Particle h = (Particle)AtomCatalog.Create(definition) ?? new Particle
        {
            Id = definition?.id ?? "hydrogen",
            DisplayName = definition?.label ?? "Hydrogen",
            Mass = mass,
            Charge = definition?.charge ?? 0f,
            Diameter = definition?.displayDiameter ?? 1.06f,
            MeshImagePath = definition?.meshImage,
            ElectronSpin = e.SpinZ,
            ProtonSpin = p.SpinZ,
            Position = (p.Position * p.Mass + e.Position * e.Mass) / mass,
            Velocity = (p.Velocity * p.Mass + e.Velocity * e.Mass) / mass
        };
        h.ElectronSpin = e.SpinZ;
        h.ProtonSpin = p.SpinZ;
        h.Position = (p.Position * p.Mass + e.Position * e.Mass) / mass;
        h.Velocity = (p.Velocity * p.Mass + e.Velocity * e.Mass) / mass;
        Remove(views.Find(v => v.Model == p));
        Remove(views.Find(v => v.Model == e));
        var view = Instantiate(prefab, h.Position, Quaternion.identity);
        view.Bind(h);
        
        Particles.Add(h);
        views.Add(view);
        UpdateComposition();
        Debug.Log($"Created particle '{h.Id}' by combining an electron and a proton at {h.Position}.", this);
        return h;
    }
}
