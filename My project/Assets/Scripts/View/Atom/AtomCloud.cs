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
    const double CloudProbability = 0.99;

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
    float cloudRadius99;
    float effectiveRadius;
    GpuPointCloud gpu;
    float cloudClock;

    void BuildGpu()
    {
        gpu ??= new GpuPointCloud();
        if (electrons.Count == 0) return;
        gpu.Set(Mathf.Min(65536, electrons.Count * 4096), i =>
        {
            var (orbital, color) = electrons[i % electrons.Count];
            Vector3 p = orbital.Sample(out bool positive);
            return new GpuPointCloud.Sample(p, color, positive);
        });
    }

    GameObject ring;
    Mesh ringMesh;
    Material ringMaterial;

    public void Init(Particle particle, AtomDef definition)
    {
        model = particle;
        atom = definition;

        effectiveRadius = AtomRadii.Radius(atom, model.Charge);
        model.Diameter = 2f * effectiveRadius;
        Build();
        BuildGpu();
        CreateRing();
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
        Debug.Log($"Created atom cloud for '{atom.id}' with {electrons.Count} electron(s); render shell targets {CloudProbability:P0} of orbital probability.", this);
    }

    void Build()
    {
        n = model.N; l = model.L; m = model.M;
        electrons.Clear();

        bool metastable = model.IsMetastableAnion && IonizationCatalog.TryGetMetastable(atom.protons, out _);
        bool oneElectron = atom.orbitals.Length == 1 && atom.orbitals[0].count == 1;
        if (metastable && IonizationCatalog.TryGetMetastable(atom.protons, out var state))
        {
            foreach (var o in IonizationCatalog.DisplayMetastableOrbitals(atom, state))
                Add(o.n, o.l, o.m, o.count, o.zeff);
        }
        else if (oneElectron && n > 0)
            Add(n, l, m, 1, atom.orbitals[0].zeff);
        else foreach (var o in atom.orbitals.OrderBy(o => o.n).ThenBy(o => o.l))
            Add(o.n, o.l, o.m, o.count, o.zeff);
        if (metastable && electrons.Count > 0)
        {
            int last = electrons.Count - 1;
            electrons[last] = (electrons[last].orbital, new Color(0.25f, 1f, 0.35f));
        }

        charge = Mathf.RoundToInt(model.Charge);
        for (int i = 0; i < charge && electrons.Count > 0; i++)
            electrons.RemoveAt(electrons.Count - 1);

        var added = new List<(int n, int l, int m)>();
        // Compound-context presets may include multiply charged anions.
        int extraCount = !metastable && charge < 0 ? -charge : 0;
        for (int i = 0; i < extraCount; i++)
        {
            if (!IonizationCatalog.TryGetExtraOrbital(atom, added,
                    out int qn, out int ql, out int qm, out _, out float zeff)) break;
            added.Add((qn, ql, qm));
            electrons.Add((new Orbital(qn, ql, qm, zeff), new Color(0.25f, 1f, 0.35f)));
        }

        // Highlight captured electrons even when a positive ion remains positive or becomes neutral.
        int highlighted = Mathf.Min(electrons.Count, model.CapturedElectrons);
        for (int i = 0; i < highlighted; i++)
        {
            int index = electrons.Count - 1 - i;
            electrons[index] = (electrons[index].orbital, new Color(0.25f, 1f, 0.35f));
        }

        // Recalculate on every charge change, including H+ receiving its first electron.
        scale = 1f;
        cloudRadius99 = (float)ComputeCloudRadius(CloudProbability);
        effectiveRadius = AtomRadii.Radius(atom, model.Charge);
        model.Diameter = 2f * effectiveRadius;
        if (effectiveRadius > 0f && cloudRadius99 > 0f)
        {
            const float ringFactor = 1.5f;
            scale = effectiveRadius * ringFactor / cloudRadius99;
            cloudRadius99 *= scale;
        }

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

    double ComputeCloudRadius(double probability)
    {
        if (electrons.Count == 0) return 0;

        double low = 0;
        double high = 0;
        foreach (var electron in electrons)
            high = System.Math.Max(high, electron.orbital.MaxRadius);

        for (int iteration = 0; iteration < 40; iteration++)
        {
            double middle = (low + high) * 0.5;
            double cumulative = 0;
            foreach (var electron in electrons)
                cumulative += electron.orbital.RadialCumulativeProbability(middle);
            cumulative /= electrons.Count;

            if (cumulative < probability) low = middle;
            else high = middle;
        }

        return high * scale;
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
        if (model.N != n || model.L != l || model.M != m || Mathf.RoundToInt(model.Charge) != charge)
        {
            Build();
            BuildGpu();
        }

        Vector3 center = model.Position;
        UpdateRing(center, cam);
        if (boundaryObject)
        {
            boundaryObject.transform.position = center;
            boundaryObject.transform.localScale = Vector3.one * (cloudRadius99 * 2f);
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
        if (cloudRadius99 > 0f) size = Mathf.Min(size, cloudRadius99 * 2f);

        // Giảm số điểm ở xa theo bán kính chiếu trên màn hình.
        float projectedRadius = cloudRadius99 / Mathf.Max(pixel, 0.000001f);
        int visibleCount = Mathf.Clamp(Mathf.RoundToInt(projectedRadius * 24f), 256, Count);
        visibleCount = Mathf.Min(Count, Mathf.Max(visibleCount, electrons.Count));
        cloudClock += Time.deltaTime;
        if (gpu != null && gpu.Draw(Matrix4x4.TRS(center, Quaternion.identity, Vector3.one * scale),
                cloudClock, 1.5f, Brightness, drawCount: visibleCount, rate: 1f / Lifetime))
        {
            dots[0] = Dot(center, Mathf.Max(atom.nucleusDiameter, pixel * 3f), new Color(1f, 0.4f, 0.3f));
            ps.SetParticles(dots, 1);
            return;
        }
        for (int i = 0; i < visibleCount; i++)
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
            dots[i] = Dot(center + offset, size, color);
        }

        dots[visibleCount] = Dot(center, Mathf.Max(atom.nucleusDiameter, pixel * 3f), new Color(1f, 0.4f, 0.3f));
        ps.SetParticles(dots, visibleCount + 1);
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
        gpu?.Dispose();
        if (ps) Destroy(ps.gameObject);
        if (boundaryObject) Destroy(boundaryObject);
        if (boundaryMaterial) Destroy(boundaryMaterial);
        if (ring) Destroy(ring);
        if (ringMesh) Destroy(ringMesh);
        if (ringMaterial) Destroy(ringMaterial);
    }

    void CreateRing()
    {
        const int Dashes = 36, Steps = 3;   // số nét, số đoạn trong mỗi nét
        const float DashRatio = 0.55f;      // phần có nét, còn lại là khoảng hở

        var vertices = new List<Vector3>();
        for (int d = 0; d < Dashes; d++)
            for (int s = 0; s < Steps; s++)
                for (int end = 0; end < 2; end++)
                {
                    float a = (d + DashRatio * (s + end) / Steps) / Dashes * 2f * Mathf.PI;
                    vertices.Add(new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f));
                }

        Color color = AtomColorCatalog.Get(atom.id);
        color.a = 0.7f;

        ringMesh = new Mesh();
        ringMesh.SetVertices(vertices);
        ringMesh.SetColors(Enumerable.Repeat(color, vertices.Count).ToList());
        ringMesh.SetIndices(Enumerable.Range(0, vertices.Count).ToArray(), MeshTopology.Lines, 0);

        ring = new GameObject("AtomRing");
        ring.AddComponent<MeshFilter>().sharedMesh = ringMesh;
        ringMaterial = new Material(Shader.Find("Sprites/Default"));
        ring.AddComponent<MeshRenderer>().sharedMaterial = ringMaterial;
    }

    void UpdateRing(Vector3 center, Camera cam)
    {
        if (!ring) return;
        ring.SetActive(electrons.Count > 0 && (model is not Atom a || a.Molecule == null));

        float depth = Mathf.Max(Vector3.Dot(center - cam.transform.position, cam.transform.forward),
                                cam.nearClipPlane);
        float pixel = 2f * depth * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / cam.pixelHeight;

        ring.transform.SetPositionAndRotation(center, cam.transform.rotation);
        ring.transform.localScale = Vector3.one * Mathf.Max(cloudRadius99, pixel * 12f); // xa vẫn còn thấy
    }
}
