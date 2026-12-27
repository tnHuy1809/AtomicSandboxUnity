using System.Collections.Generic;
using UnityEngine;

/// Đám mây electron cho mọi nguyên tử. Orbital và bán kính đọc từ atoms.json.
public class AtomCloud : MonoBehaviour
{
    const int Count = 4000;
    const float Lifetime = 1.2f;      // giây
    const float DotSize = 0.05f;      // Å
    const float Brightness = 0.3f;

    static Material material;

    readonly Vector3[] points = new Vector3[Count];
    readonly float[] born = new float[Count];
    readonly ParticleSystem.Particle[] dots = new ParticleSystem.Particle[Count + 1];
    readonly List<(Orbital orbital, Color color)> electrons = new();

    Particle model;
    AtomDef atom;
    ParticleSystem ps;
    int n, l, m;            // trạng thái kích thích (nguyên tử 1 electron)
    float scale = 1f;

    public void Init(Particle particle, AtomDef definition)
    {
        model = particle;
        atom = definition;

        // Bán kính = đỉnh mật độ xuyên tâm của orbital ngoài cùng
        OrbitalDef outer = atom.orbitals[0];
        foreach (var o in atom.orbitals)
            if (o.n > outer.n || (o.n == outer.n && o.l > outer.l)) outer = o;
        if (atom.radius > 0f)
        {
            scale = atom.radius / (float)new Orbital(outer.n, outer.l, outer.m, outer.zeff).PeakRadius();
            model.Diameter = 2f * atom.radius;
        }
        Build();

        var go = new GameObject("AtomCloud");
        ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.maxParticles = Count + 1;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = ps.emission; emission.enabled = false;
        var shape = ps.shape; shape.enabled = false;

        if (!material) material = new Material(Shader.Find("Atom/Dot"));
        go.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
    }

    void Build()
    {
        n = model.N; l = model.L; m = model.M;
        electrons.Clear();

        bool oneElectron = atom.orbitals.Length == 1 && atom.orbitals[0].count == 1;
        if (oneElectron && n > 0)
            Add(n, l, m, 1, atom.orbitals[0].zeff);
        else
            foreach (var o in atom.orbitals) Add(o.n, o.l, o.m, o.count, o.zeff);

        for (int i = 0; i < Count; i++)
        {
            points[i] = electrons[i % electrons.Count].orbital.Sample(out _);
            born[i] = Time.time - Random.value * Lifetime;
        }
    }

    void Add(int qn, int ql, int qm, int count, float zeff)
    {
        var orbital = new Orbital(qn, ql, qm, zeff);
        Color color = qn == 1 ? Color.yellow
                    : ql == 0 ? Color.green
                    : new Color(0.35f, 0.8f, 1f);
        for (int i = 0; i < count; i++) electrons.Add((orbital, color));
    }

    void LateUpdate()
    {
        var cam = Camera.main;
        if (model == null || !cam) return;
        if (model.N != n || model.L != l || model.M != m) Build();

        Vector3 center = model.Position;
        float depth = Mathf.Max(Vector3.Dot(center - cam.transform.position, cam.transform.forward),
                                cam.nearClipPlane);
        float pixel = 2f * depth * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / cam.pixelHeight;
        float size = Mathf.Max(DotSize, pixel * 1.5f);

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
            dots[i] = Dot(center + points[i] * scale, size, color);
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
    }
}
