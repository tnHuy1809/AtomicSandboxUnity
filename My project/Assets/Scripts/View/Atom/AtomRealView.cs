using System.Collections.Generic;
using Automica.Core;
using UnityEngine;
using UnityEngine.InputSystem;

public class AtomRealView : MonoBehaviour
{
    const float CamDistance = 10f;
    const int Count = 300000;

    [SerializeField] string elementId = "C";
    const float Lifetime = 1.5f;
    [SerializeField, Range(0.05f, 1f)] float brightness = 0.35f;
    [SerializeField] float autoRotate = 12f; // độ/giây, 0 = đứng yên
    
    int dotCount = 2000;

    readonly Vector3[] points = new Vector3[Count]; // Å
    readonly int[] owner = new int[Count];          // chấm thuộc electron nào
    readonly float[] born = new float[Count];
    readonly ParticleSystem.Particle[] dots = new ParticleSystem.Particle[Count];
    readonly List<(Orbital orbital, Color color)> electrons = new();

    

    bool showShells = true;
    readonly List<(LineRenderer line, float radius)> shells = new();
    readonly bool[] positive = new bool[Count];
    readonly List<string> names = new() { "Tất cả" };
    readonly List<string> orbitalOf = new(); // tên orbital của từng electron
    int view;
    bool slice;

    AtomDef atom;
    ParticleSystem ps;
    Transform nucleus;
    float scale = 2.5f; // đơn vị Unity trên 1 Å
    float yaw, pitch, pending;
    int next;

    void Start()
    {
        atom = AtomCatalog.Find(elementId);
        if (atom == null)
        {
            Debug.LogError($"Không có '{elementId}' trong atom.json", this);
            enabled = false;
            return;
        }

        foreach (var o in atom.orbitals)
        {
            var orbital = new Orbital(o.n, o.l, o.m, o.zeff);
            Color color = o.n == 1 ? Color.yellow
                        : o.l == 0 ? Color.green
                        : new Color(0.35f, 0.8f, 1f);
            if (!shells.Exists(s => s.line.startColor == color)) AddShell(orbital, color);
            string name = o.n + "spdf".Substring(o.l, 1);
            if (o.l == 1) name += o.m == 1 ? "x" : o.m == -1 ? "z" : "y";
            names.Add(name);
            for (int i = 0; i < o.count; i++)
            {
                electrons.Add((orbital, color));
                orbitalOf.Add(name);
            }
        }

        var cam = Camera.main;
        cam.transform.SetPositionAndRotation(new Vector3(0, 0, -CamDistance), Quaternion.identity);
        cam.fieldOfView = 60f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;

        for (int i = 0; i < Count; i++) born[i] = -100f;

        var go = new GameObject("Cloud");
        ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.maxParticles = Count;
        var emission = ps.emission; emission.enabled = false;
        var shape = ps.shape; shape.enabled = false;
        
        go.GetComponent<ParticleSystemRenderer>().material = new Material(Shader.Find("Atom/Dot"));

        var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(sphere.GetComponent<Collider>());
        sphere.GetComponent<Renderer>().material =
            new Material(Shader.Find("Sprites/Default")) { color = new Color(1f, 0.4f, 0.3f) };
        nucleus = sphere.transform;
    }

    void Update()
    {
        if (electrons.Count == 0) return;
        var mouse = Mouse.current;
        var keys = Keyboard.current;
        if (mouse != null)
        {
            float scroll = mouse.scroll.ReadValue().y;
            if (scroll != 0f) scale *= Mathf.Exp(Mathf.Sign(scroll) * 0.25f);
            if (mouse.rightButton.isPressed)
            {
                Vector2 d = mouse.delta.ReadValue() * 0.2f;
                yaw -= d.x;
                pitch += d.y;
            }
        }
        if (keys != null && keys.digit1Key.wasPressedThisFrame) scale = 2.5f;
        scale = Mathf.Clamp(scale, 0.5f, 5e5f);

        next %= dotCount; // phòng khi vừa kéo giảm
        pending += dotCount / Lifetime * Time.deltaTime;
        for (; pending >= 1f; pending--)
        {
           int e = next % electrons.Count;
            if (view > 0)
                do e = Random.Range(0, electrons.Count);
                while (orbitalOf[e] != names[view]);
            owner[next] = e;
            points[next] = electrons[e].orbital.Sample(out positive[next]);
            born[next] = Time.time;
            next = (next + 1) % dotCount;
        }

        yaw += autoRotate * Time.deltaTime;

        var rot = Quaternion.Euler(pitch, yaw, 0f);
        int used = 0;
        for (int i = 0; i < dotCount; i++)
        {
            float life = 1f - (Time.time - born[i]) / Lifetime;
            if (life <= 0f) continue;
            Vector3 p = rot * points[i] * scale;
            if (slice && Mathf.Abs(p.z) > 0.05f * scale) continue; // lát dày 0,1 Å
            if (p.sqrMagnitude > 400f) continue; // ngoài khung nhìn

            Color c = view == 0 ? electrons[owner[i]].color : positive[i] ? new Color(0.3f, 0.5f, 1f) : new Color(1f, 0.3f, 0.3f);
            float near = Mathf.InverseLerp(1.5f * scale, -1.5f * scale, p.z); // 1 = gần camera
            c.a = life * brightness * Mathf.Lerp(0.15f, 1f, near);
            dots[used++] = new ParticleSystem.Particle
            {
                position = p,
                startSize = Mathf.Lerp(0.04f, 0.11f, near),
                startColor = c,
                startLifetime = 1f,
                remainingLifetime = 1f
            };
        }
        ps.SetParticles(dots, used);

        nucleus.localScale = Vector3.one * (atom.nucleusDiameter * scale);
        foreach (var (line, radius) in shells)
        {
            line.enabled = showShells;
            for (int i = 0; i < 128; i++)
            {
                float a = i * 2f * Mathf.PI / 128;
                line.SetPosition(i, new Vector3(Mathf.Cos(a), Mathf.Sin(a)) * (radius * scale));
            }
        }
    }

    void OnGUI()
    {
        if (atom == null) return;
        float height = 2f * CamDistance * Mathf.Tan(30f * Mathf.Deg2Rad) / scale; // Å
        float pixels = atom.nucleusDiameter / height * Screen.height;
        GUI.Label(new Rect(12, 96, 200, 20), $"Số chấm: {dotCount:N0}");
        float t = GUI.HorizontalSlider(new Rect(12, 118, 220, 20),
            Mathf.Log10(dotCount), 0f, Mathf.Log10(Count));
        dotCount = Mathf.Clamp(Mathf.RoundToInt(Mathf.Pow(10f, t)), 1, Count);
        showShells = GUI.Toggle(new Rect(12, 142, 250, 20), showShells, " Hiện vỏ (90% xác suất)");
        int chosen = GUI.SelectionGrid(new Rect(12, 168, 360, 22), view, names.ToArray(), names.Count);
        if (chosen != view)
        {
            view = chosen;
            for (int i = 0; i < Count; i++) born[i] = -100f;
        }
        slice = GUI.Toggle(new Rect(12, 196, 250, 20), slice, " Xem lát cắt");
    }

    void AddShell(Orbital orbital, Color color)
    {
        var r = new float[5000];
        for (int i = 0; i < r.Length; i++) r[i] = orbital.Sample(out _).magnitude;
        System.Array.Sort(r);

        var line = new GameObject("Shell").AddComponent<LineRenderer>();
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = line.endColor = color;
        line.widthMultiplier = 0.03f;
        line.loop = true;
        line.positionCount = 128;
        shells.Add((line, r[(int)(r.Length * 0.9f)]));
    }
}