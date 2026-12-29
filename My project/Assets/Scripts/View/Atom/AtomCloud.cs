using System.Collections.Generic;
using UnityEngine;
using System.Linq;

/// Đám mây electron cho mọi nguyên tử. Orbital và bán kính đọc từ atoms.json.
public class AtomCloud : MonoBehaviour
{
    const int Count = 5000;
    const float Lifetime = 0.2f;      // giây
    const float DotSize = 0.01f;      // Å
    const float Brightness = 1f;

    const float Blur = 0.001f;
    int charge;

    static Material material;

    readonly Vector3[] points = new Vector3[Count];
    readonly float[] born = new float[Count];
    readonly ParticleSystem.Particle[] dots = new ParticleSystem.Particle[Count + 1];
    readonly List<(Orbital orbital, Color color)> electrons = new();

    Particle model;
    AtomDef atom;
    ParticleSystem ps;
    GameObject boundaryObject;
    Renderer boundaryRenderer;
    Material boundaryMaterial;
    MaterialPropertyBlock boundaryProperties;
    int n, l, m;            // trạng thái kích thích (nguyên tử 1 electron)
    float scale = 1f;

    public void Init(Particle particle, AtomDef definition)
    {
        model = particle;
        atom = definition;

        // Dùng đỉnh mật độ orbital ngoài cùng làm mốc để đổi đơn vị sang bán kính nguyên tử.
        OrbitalDef outer = atom.orbitals[0];
        foreach (var o in atom.orbitals)
            if (o.n > outer.n || (o.n == outer.n && o.l > outer.l)) outer = o;
        if (atom.radius > 0f)
        {
            scale = atom.radius / (float)new Orbital(outer.n, outer.l, outer.m, outer.zeff).PeakRadius();
            model.Diameter = 2f * atom.radius;
        }
        Build();

        if (atom.radius > 0f)
        {
            boundaryObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            boundaryObject.name = $"{atom.id}Boundary";
            var collider = boundaryObject.GetComponent<Collider>();
            if (collider) Destroy(collider);

            boundaryRenderer = boundaryObject.GetComponent<Renderer>();
            Shader shader = Shader.Find("Atom/Shell");
            if (shader)
            {
                boundaryMaterial = new Material(shader) { renderQueue = 3001 };
                boundaryRenderer.sharedMaterial = boundaryMaterial;
                boundaryProperties = new MaterialPropertyBlock();
                Color shellColor = AtomColorCatalog.Get(atom.id);
                shellColor.a = Blur;
                boundaryProperties.SetColor("_Color", shellColor);
                boundaryRenderer.SetPropertyBlock(boundaryProperties);
            }
            else
            {
                Debug.LogError("Shader 'Atom/Shell' was not found.", this);
                Destroy(boundaryObject);
                boundaryObject = null;
            }
        }

        var go = new GameObject("AtomCloud");
        ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.maxParticles = Count + 1;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = ps.emission; emission.enabled = false;
        var shape = ps.shape; shape.enabled = false;

        if (!material) material = new Material(Shader.Find("Atom/Dot"));
        go.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
        Debug.Log($"Created atom cloud for '{atom.id}' with {electrons.Count} electron(s).", this);
    }

    void Build()
    {
        n = model.N; l = model.L; m = model.M;
        electrons.Clear();

        bool oneElectron = atom.orbitals.Length == 1 && atom.orbitals[0].count == 1;
        if (oneElectron && n > 0)
            Add(n, l, m, 1, atom.orbitals[0].zeff);
        else foreach (var o in atom.orbitals.OrderBy(o => o.n).ThenBy(o => o.l))
            Add(o.n, o.l, o.m, o.count, o.zeff);

        charge = Mathf.RoundToInt(model.Charge);
        for (int i = 0; i < charge && electrons.Count > 0; i++)
            electrons.RemoveAt(electrons.Count - 1);

        if (electrons.Count == 0)
        {
            for (int i = 0; i < Count; i++) born[i] = Time.time;
            return;
        }

        for (int i = 0; i < Count; i++)
        {
            points[i] = electrons[i % electrons.Count].orbital.Sample(out _);
            born[i] = Time.time - Random.value * Lifetime;
        }
    }

    void Add(int qn, int ql, int qm, int count, float zeff)
    {
        var orbital = new Orbital(qn, ql, qm, zeff);
        Color color = AtomColorCatalog.Get(atom.id);
        for (int i = 0; i < count; i++) electrons.Add((orbital, color));
    }

    void LateUpdate()
    {
        var cam = Camera.main;
        if (model == null || !cam) return;
        if (model.N != n || model.L != l || model.M != m || Mathf.RoundToInt(model.Charge) != charge) Build();

        Vector3 center = model.Position;
        if (boundaryObject)
        {
            boundaryObject.transform.position = center;
            boundaryObject.transform.localScale = Vector3.one * (atom.radius * 2f);
        }

        if (electrons.Count == 0)
        {
            float nucleusSize = Mathf.Max(atom.nucleusDiameter, 0.01f);
            dots[0] = Dot(center, nucleusSize, new Color(1f, 0.4f, 0.3f));
            ps.SetParticles(dots, 1);
            return;
        }

        float depth = Mathf.Max(Vector3.Dot(center - cam.transform.position, cam.transform.forward),
                                cam.nearClipPlane);
        float pixel = 2f * depth * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / cam.pixelHeight;
        float size = Mathf.Max(DotSize, pixel * 1.5f);
        if (atom.radius > 0f) size = Mathf.Min(size, atom.radius * 2f);
        // Giữ cả tâm electron và phần chấm hiển thị bên trong mặt cầu bán kính atom.radius.
        float cloudRadius = atom.radius > 0f
            ? Mathf.Max(0f, atom.radius - size * 0.5f)
            : float.PositiveInfinity;

        for (int i = 0; i < Count; i++)
        {
            var (orbital, color) = electrons[i % electrons.Count];
            float age = (Time.time - born[i]) / Lifetime;
            if (age >= 1f)
            {
                points[i] = orbital.Sample(out _);
                born[i] = Time.time - Random.value * 0.1f;
                age = (Time.time - born[i]) / Lifetime;
            }
            color.a = Brightness * Mathf.Sin(Mathf.PI * Mathf.Clamp01(age));
            Vector3 offset = points[i] * scale;
            if (atom.radius > 0f) offset = Vector3.ClampMagnitude(offset, cloudRadius);
            dots[i] = Dot(center + offset, size, color);
        }

        dots[Count] = Dot(center, Mathf.Max(atom.nucleusDiameter, pixel * 3f), new Color(1f, 0.4f, 0.3f));
        ps.SetParticles(dots, dots.Length);
    }

    static ParticleSystem.Particle Dot(Vector3 position, float size, Color color) => new()
    {
        position = position,
        startSize = size,
        startColor = color,
        startLifetime = 1f,
        remainingLifetime = 1f
    };

    void OnDestroy()
    {
        if (ps) Destroy(ps.gameObject);
        if (boundaryObject) Destroy(boundaryObject);
        if (boundaryMaterial) Destroy(boundaryMaterial);
    }
}
