using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// Minh họa mật độ orbital nguyên tử và vùng liên kết của phân tử.
/// Chưa phải nghiệm hàm sóng của toàn phân tử.
public class MoleculeRealView : MonoBehaviour
{
    const int Count = 24000;
    readonly ParticleSystem.Particle[] dots = new ParticleSystem.Particle[Count];
    readonly Vector3[] samples = new Vector3[Count];
    readonly Color[] colors = new Color[Count];
    readonly List<(Orbital orbital, Vector3 center, Color color, bool valence)> orbitals = new();
    List<(Orbital orbital, Vector3 center, Color color, bool valence)> visible = new();
    Transform root;
    ParticleSystem cloud;
    Material material;
    Material nucleusMaterial;
    GpuPointCloud gpuCloud;
    float cloudTime;
    Material axisMaterial;
    bool showAxes = true;
    readonly List<GameObject> axes = new();
    readonly List<(Transform point, string label, Color color)> axisLabels = new();
    GUIStyle panelStyle, headingStyle;
    Texture2D panelTexture;
    float yaw, pitch, distance = 10f;
    int cursor, sampleCount;
    bool valenceOnly = true, bonds = true, paused;

    void Start()
    {
        var atoms = AtomSceneSwitch.MoleculeAtoms;
        if (atoms == null || atoms.Count == 0) { enabled = false; return; }
        root = new GameObject("Molecule probability").transform;
        float extent = 1f;
        foreach (var a in atoms)
        {
            var nucleus = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            nucleus.name = a.def.symbol + " nucleus";
            nucleus.transform.SetParent(root, false);
            nucleus.transform.localPosition = a.position;
            nucleus.transform.localScale = Vector3.one * 0.07f;
            var collider = nucleus.GetComponent<Collider>();
            if (collider) Destroy(collider);
            if (!nucleusMaterial) nucleusMaterial = new Material(Shader.Find("Sprites/Default"));
            nucleus.GetComponent<Renderer>().sharedMaterial = nucleusMaterial;
            var properties = new MaterialPropertyBlock();
            properties.SetColor("_Color", AtomColorCatalog.Get(a.def.id));
            nucleus.GetComponent<Renderer>().SetPropertyBlock(properties);
            extent = Mathf.Max(extent, a.position.magnitude + AtomRadii.Radius(a.def, a.charge));
            int outer = 0;
            foreach (var o in a.def.orbitals) outer = Mathf.Max(outer, o.n);
            int remove = Mathf.Max(0, Mathf.RoundToInt(a.charge));
            for (int i = a.def.orbitals.Length - 1; i >= 0; i--)
            {
                var o = a.def.orbitals[i];
                int count = o.count;
                int take = Mathf.Min(remove, count);
                remove -= take;
                count -= take;
                bool valence = o.n == outer || (o.l >= 2 && o.n == outer - 1);
                for (int e = 0; e < count; e++)
                    orbitals.Add((new Orbital(o.n, o.l, o.m, o.zeff), a.position,
                        AtomColorCatalog.Get(a.def.id), valence));
            }
            var added = new List<(int n, int l, int m)>();
            for (int e = 0; e < -Mathf.RoundToInt(a.charge); e++)
            {
                if (!IonizationCatalog.TryGetExtraOrbital(a.def, added, out int n, out int l,
                    out int m, out _, out float z)) break;
                added.Add((n, l, m));
                orbitals.Add((new Orbital(n, l, m, z), a.position, Color.green, true));
            }
        }
        distance = Mathf.Max(5f, extent * 4f);
        var cam = Camera.main;
        if (cam)
        {
            cam.transform.SetPositionAndRotation(new Vector3(0f, 0f, -distance), Quaternion.identity);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
        }
        cloud = new GameObject("Probability samples").AddComponent<ParticleSystem>();
        cloud.transform.SetParent(root, false);
        var main = cloud.main;
        main.maxParticles = Count;
        main.simulationSpeed = 0f;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        var emission = cloud.emission; emission.enabled = false;
        var shape = cloud.shape; shape.enabled = false;
        material = new Material(Shader.Find("Atom/Dot"));
        cloud.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
        BuildAxes(extent);
        Rebuild();
    }

    void BuildAxes(float extent)
    {
        axisMaterial = new Material(Shader.Find("Sprites/Default"));
        Vector3[] directions = { Vector3.right, Vector3.up, Vector3.forward };
        Color[] colors = { new Color(1f, 0.35f, 0.3f), new Color(0.35f, 0.9f, 0.5f), new Color(0.35f, 0.65f, 1f) };
        string[] labels = { "X", "Y", "Z" };
        float length = Mathf.Ceil(extent + 1f);
        void Line(Vector3 a, Vector3 b, Color color)
        {
            var go = new GameObject("Molecule axis");
            go.transform.SetParent(root, false);
            axes.Add(go);
            var line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.sharedMaterial = axisMaterial;
            line.positionCount = 2;
            line.startWidth = line.endWidth = 0.008f;
            line.startColor = line.endColor = color;
            line.SetPosition(0, a);
            line.SetPosition(1, b);
        }
        for (int i = 0; i < 3; i++)
        {
            Vector3 d = directions[i], tick = directions[(i + 1) % 3] * 0.07f;
            Line(-d * length, d * length, colors[i]);
            for (int t = -Mathf.FloorToInt(length); t <= Mathf.FloorToInt(length); t++)
            {
                if (t == 0) continue;
                Vector3 p = d * t;
                Line(p - tick, p + tick, colors[i]);
                var label = new GameObject("Axis label");
                label.transform.SetParent(root, false);
                label.transform.localPosition = p + tick * 2f;
                axes.Add(label);
                axisLabels.Add((label.transform, t + " Å", colors[i]));
            }
            var end = new GameObject("Axis name");
            end.transform.SetParent(root, false);
            end.transform.localPosition = d * length;
            axes.Add(end);
            axisLabels.Add((end.transform, labels[i], colors[i]));
        }
    }

    void Rebuild()
    {
        visible = orbitals.FindAll(o => !valenceOnly || o.valence);
        var links = AtomSceneSwitch.MoleculeBonds;
        var atoms = AtomSceneSwitch.MoleculeAtoms;
        int n = 0;
        for (int i = 0; i < Count; i++)
        {
            Vector3 p;
            Color c;
            if (bonds && links != null && links.Count > 0 && Random.value < 0.25f)
            {
                var link = links[Random.Range(0, links.Count)];
                Vector3 a = atoms[link.a].position, b = atoms[link.b].position;
                p = Vector3.Lerp(a, b, Random.Range(0.25f, 0.75f)) + Random.insideUnitSphere * 0.22f;
                c = new Color(0.5f, 0.9f, 1f);
            }
            else
            {
                if (visible.Count == 0) continue;
                var o = visible[Random.Range(0, visible.Count)];
                p = o.center + o.orbital.Sample(out _);
                c = o.color;
            }
            samples[n] = p;
            colors[n] = c;
            dots[n] = new ParticleSystem.Particle
            {
                position = p, startColor = c, startSize = 0.018f,
                startLifetime = 10f, remainingLifetime = 10f
            };
            n++;
        }
        sampleCount = n;
        if (cloud) cloud.SetParticles(dots, n);
        gpuCloud ??= new GpuPointCloud();
        gpuCloud.Set(n, i => new GpuPointCloud.Sample(samples[i], colors[i]));
    }

    void Update()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true) { AtomSceneSwitch.Back(); return; }
        if (Keyboard.current?.spaceKey.wasPressedThisFrame == true) paused = !paused;
        var mouse = Mouse.current;
        if (mouse != null)
        {
            if (mouse.rightButton.isPressed)
            {
                Vector2 d = mouse.delta.ReadValue() * 0.2f;
                yaw -= d.x; pitch += d.y;
            }
            float scroll = mouse.scroll.ReadValue().y;
            if (scroll != 0f) distance = Mathf.Clamp(distance * Mathf.Exp(-Mathf.Sign(scroll) * 0.25f), 0.1f, 10000f);
        }
        if (root) root.rotation = Quaternion.Euler(pitch, yaw, 0f);
        var cam = Camera.main;
        if (cam) cam.transform.position = new Vector3(0, 0, -distance);
        if (!paused) cloudTime += Time.deltaTime;
        bool drawn = root && gpuCloud != null &&
            gpuCloud.Draw(root.localToWorldMatrix, cloudTime, 1.5f, 1f, rate: 2f);
        if (cloud) cloud.GetComponent<ParticleSystemRenderer>().enabled = !drawn;
        if (drawn) return;
        if (!paused && cloud && sampleCount > 0 && visible.Count > 0)
        {
            for (int i = 0; i < Mathf.Min(128, sampleCount); i++)
            {
                int index = cursor++ % sampleCount;
                var o = visible[Random.Range(0, visible.Count)];
                dots[index].position = o.center + o.orbital.Sample(out _);
                dots[index].startColor = o.color;
            }
            cloud.SetParticles(dots, sampleCount);
        }
    }

    void OnGUI()
    {
        if (panelStyle == null)
        {
            panelTexture = new Texture2D(1, 1);
            panelTexture.SetPixel(0, 0, new Color(0.09f, 0.11f, 0.13f, 0.97f));
            panelTexture.Apply();
            panelStyle = new GUIStyle(GUI.skin.box) { padding = new RectOffset(16, 16, 14, 14) };
            panelStyle.normal.background = panelTexture;
            headingStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };
        }
        if (showAxes && Camera.main)
            foreach (var label in axisLabels)
            {
                Vector3 p = Camera.main.WorldToScreenPoint(label.point.position);
                if (p.z <= 0) continue;
                Color previous = GUI.color;
                GUI.color = label.color;
                GUI.Label(new Rect(p.x, Screen.height - p.y, 65, 20), label.label);
                GUI.color = previous;
            }
        GUILayout.BeginArea(new Rect(16, 16, 300, 230), panelStyle);
        GUILayout.Label(AtomSceneSwitch.MoleculeFormula ?? "MOLECULE VIEW", headingStyle);
        GUILayout.Space(8);
        bool v = GUILayout.Toggle(valenceOnly, "Valence electrons");
        bool b = GUILayout.Toggle(bonds, "Bond regions");
        if (v != valenceOnly || b != bonds)
        {
            valenceOnly = v; bonds = b; Rebuild();
        }
        bool axesOn = GUILayout.Toggle(showAxes, "Coordinate axes (Å)");
        if (axesOn != showAxes)
        {
            showAxes = axesOn;
            foreach (var go in axes) go.SetActive(showAxes);
        }
        if (GUILayout.Button(paused ? "Resume" : "Pause")) paused = !paused;
        GUILayout.Label("RMB rotate · Scroll zoom · Esc back");
        GUILayout.Label("Approximate density");
        GUILayout.EndArea();
    }

    void OnDestroy()
    {
        gpuCloud?.Dispose();
        if (root) Destroy(root.gameObject);
        if (material) Destroy(material);
        if (nucleusMaterial) Destroy(nucleusMaterial);
        if (axisMaterial) Destroy(axisMaterial);
        if (panelTexture) Destroy(panelTexture);
    }
}
