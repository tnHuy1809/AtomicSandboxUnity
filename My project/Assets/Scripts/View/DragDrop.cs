using System;
using System.Collections.Generic;
using Automica.View;
using UnityEngine;
using UnityEngine.UIElements;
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
    ParticleView ghost;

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
        if (chamber) parameters.ChamberScaleChanged += chamber.SetScale;
        if (chamber) chamber.SetGridPlanes(true, true, true);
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
        if (!parameters) return;
        parameters.ResetClicked -= Clear;
        parameters.GridPlanesChanged -= ApplyGridPlanes;
        if (chamber) parameters.ChamberScaleChanged -= chamber.SetScale;
    }

    void ApplyGridPlanes(bool xy, bool xz, bool yz)
    {
        if (chamber) chamber.SetGridPlanes(xy, xz, yz);
    }

    void OnDown(VisualElement source, PointerDownEvent e)
    {
        Debug.Log($"Down {source.name}, launch={parameters.LaunchMode}, ghost={ghost}");
        if (e.button != 0 || ghost) return;
        if (parameters.LaunchMode)
        {
            ToggleLaunch(source);
            return;       // đang Launch thì không kéo thả
        }

        string slotId = source.name.Substring(0, source.name.Length - "-slot".Length);
        if (ParticleCatalog.Find(slotId)?.family == "boson") return; 


        if (!prefab)
        {
            Debug.LogError("DragDrop chưa được gán ParticleView prefab.", this);
            return;
        }

        activeSlot = source;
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

        if (activeSlot.panel.Pick(e.position) == null)   // không thả lên UI
        {
            string id = activeSlot.name.EndsWith("-slot", StringComparison.Ordinal)
                ? activeSlot.name.Substring(0, activeSlot.name.Length - 5)
                : "particle";
            var title = activeSlot.Q<Label>(className: "title");
            var particle = new Particle
            {
                Id = id,
                DisplayName = title?.text ?? id,
                Position = WorldPoint(e.position)
            };

            var def = ParticleCatalog.Find(id);
            if (def != null)
            {
                particle.Mass = def.mass;
                particle.Charge = def.charge;
                particle.Diameter = def.displayDiameter;
                particle.MeshImagePath = def.meshImage;
            }

            ghost.Bind(particle);
            if (id == "electron" || id == "proton" || id == "neutron")
            particle.SpinZ = Particle.RandomSpin();
            Particles.Add(particle);
            views.Add(ghost);
            Debug.Log($"Created particle '{particle.Id}' at {particle.Position}.", this);
            ghost = null;
            UpdateComposition();
        }
        var slot = activeSlot;
        Cancel();
        slot.ReleasePointer(e.pointerId);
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
        var def = ParticleCatalog.Find(id);
        if (def == null) return;

        if (def.family == "boson")
        {
            float energy = id == "photon" ? 1239.842f / parameters.PhotonWavelength : def.energyEv;
            photons.Emit(position, velocity, energy);
            return;
        }

        var particle = new Particle
        {
            Id = id, DisplayName = def.label,
            Mass = def.mass, Charge = chargeOverride ?? def.charge, Diameter = def.displayDiameter,
            MeshImagePath = def.meshImage,
            Position = position, Velocity = velocity
        };
        var view = Instantiate(prefab, position, Quaternion.identity);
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
        if (parameters && !parameters.LaunchMode && LaunchId != null)
            ClearLaunchSelection();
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
        var h = new Particle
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
