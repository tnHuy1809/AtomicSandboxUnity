using System;
using System.Collections.Generic;
using Automica.View;
using UnityEngine;
using UnityEngine.UIElements;
using System.Linq;

public class ParticleDragDrop : MonoBehaviour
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
    readonly List<VisualElement> slots = new();
    VisualElement activeSlot;
    ParticleView ghost;

    void Start()   // chạy sau khi UI đã dựng trong OnEnable
    {
        if (!document || !parameters || !chamber)
        {
            Debug.LogError("ParticleDragDrop cần UIDocument, ParametersPanel và SimulationChamber.", this);
            enabled = false;
            return;
        }

        document.rootVisualElement.Query<VisualElement>().ForEach(element =>
        {
            if (string.IsNullOrEmpty(element.name)
                || !element.name.EndsWith("-slot", StringComparison.Ordinal)) return;

            slots.Add(element);
            element.RegisterCallback<PointerDownEvent>(e => OnDown(element, e));
            element.RegisterCallback<PointerMoveEvent>(OnMove);
            element.RegisterCallback<PointerUpEvent>(OnUp);
            element.RegisterCallback<PointerCaptureOutEvent>(_ => Cancel());
        });
        if (slots.Count == 0) { Debug.LogError("Không tìm thấy particle slot"); return; }

        parameters.ResetClicked += Clear;
        if (chamber) parameters.ChamberScaleChanged += chamber.SetScale;
        fieldView.Source = () => Particles.Select(p => (p.Position, p.Charge));
    }

    void OnDestroy()
    {
        if (!parameters) return;
        parameters.ResetClicked -= Clear;
        if (chamber) parameters.ChamberScaleChanged -= chamber.SetScale;
    }

    void OnDown(VisualElement source, PointerDownEvent e)
    {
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
            Debug.LogError("ParticleDragDrop chưa được gán ParticleView prefab.", this);
            return;
        }

        activeSlot = source;
        activeSlot.CapturePointer(e.pointerId);
        ghost = Instantiate(prefab, WorldPoint(e.position), Quaternion.identity);
    }

    void OnMove(PointerMoveEvent e)
    {
        if (ghost) ghost.transform.position = WorldPoint(e.position);
    }

    void OnUp(PointerUpEvent e)
    {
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
            Particles.Add(particle);
            views.Add(ghost);
            ghost = null;
            UpdateComposition();
        }
        activeSlot.ReleasePointer(e.pointerId);
        Cancel();
    }

    void Cancel()
    {
        if (ghost) Destroy(ghost.gameObject);
        ghost = null;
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

        // mặt phẳng đi qua tâm hộp, song song màn hình
        Vector3 center = chamber.transform.position;
        float depth = Mathf.Max(Vector3.Dot(center - cam.transform.position, cam.transform.forward), 20f);
        Vector3 pos = ray.GetPoint(depth / Vector3.Dot(ray.direction, cam.transform.forward));

        Vector3 half = chamber.Size * 0.5f;
        return Vector3.Max(center - half, Vector3.Min(center + half, pos));
    }

    public void Move(ParticleView view, Vector3 position)
    {
        Vector3 center = chamber.transform.position;
        Vector3 half = chamber.Size * 0.5f;
        position = Vector3.Max(center - half, Vector3.Min(center + half, position));
        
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
        int Count(string id) => Particles.FindAll(x => x.Id == id).Count;
        int q = Mathf.RoundToInt(Particles.Sum(x => x.Charge));
        parameters.SetComposition(Particles.Count, Count("proton"), Count("neutron"), Count("electron"), q);
    }
    
    public void Spawn(string id, Vector3 position, Vector3 velocity)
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
            Mass = def.mass, Charge = def.charge, Diameter = def.displayDiameter,
            MeshImagePath = def.meshImage,
            Position = position, Velocity = velocity
        };
        var view = Instantiate(prefab, position, Quaternion.identity);
        view.Bind(particle);
        Particles.Add(particle);
        views.Add(view);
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
        float mass = p.Mass + e.Mass;
        var h = new Particle
        {
            Id = "hydrogen", DisplayName = "H", Mass = mass, Charge = 0f, Diameter = 1.06f,
            Position = (p.Position * p.Mass + e.Position * e.Mass) / mass,
            Velocity = (p.Velocity * p.Mass + e.Velocity * e.Mass) / mass
        };
        Remove(views.Find(v => v.Model == p));
        Remove(views.Find(v => v.Model == e));
        var view = Instantiate(prefab, h.Position, Quaternion.identity);
        view.Bind(h);
        Particles.Add(h);
        views.Add(view);
        return h;
    }
}
