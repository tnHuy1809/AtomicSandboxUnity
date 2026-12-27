using System.Collections.Generic;
using Automica.Core;
using UnityEngine;
using UnityEngine.InputSystem;

public class AtomRealView : MonoBehaviour
{
    const float CamDistance = 10f;
    const int Count = 300000;

    [SerializeField] string elementId = "C";
    const float Lifetime = 0.5f;
    [SerializeField, Range(0.05f, 1f)] float brightness = 0.55f;
    [SerializeField] float autoRotate = 0f; // độ/giây, 0 = đứng yên

    int dotCount = 2000;

    readonly Vector3[] points = new Vector3[Count]; // Å
    readonly int[] owner = new int[Count];          // chấm thuộc electron nào
    readonly float[] born = new float[Count];
    readonly ParticleSystem.Particle[] dots = new ParticleSystem.Particle[Count];
    readonly List<(Orbital orbital, Color color)> electrons = new();



    readonly bool[] positive = new bool[Count];
    readonly List<string> names = new() { "Tất cả" };
    readonly List<string> orbitalOf = new(); // tên orbital của từng electron
    int view;
    bool slice;
    Vector2 orbitalScroll;

    Texture2D panelTexture, cardTexture, selectedTexture, accentTexture;
    GUIStyle titleStyle, textStyle, mutedStyle, sectionStyle, orbitalStyle;

    AtomDef atom;
    ParticleSystem ps;
    Transform nucleusRoot;
    Material protonMaterial, neutronMaterial;
    float scale = 2.5f; // đơn vị Unity trên 1 Å
    float yaw, pitch, pending;
    int next;

    void Start()
    {

        elementId = AtomSceneSwitch.AtomId ?? elementId;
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
            Color color = AtomColorCatalog.Get(atom.id);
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

        BuildNucleus();
    }

    void Update()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
        {
            AtomSceneSwitch.Back();
            return;
        }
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

        if (nucleusRoot)
        {
            nucleusRoot.position = Vector3.zero;
            nucleusRoot.rotation = rot;
            nucleusRoot.localScale = Vector3.one * scale;
        }
    }

    void BuildNucleus()
    {
        int protonCount = Mathf.Max(0, atom.protons);
        int neutronCount = Mathf.Max(0, atom.neutrons);
        int nucleonCount = protonCount + neutronCount;
        if (nucleonCount == 0 || atom.nucleusDiameter <= 0f) return;

        nucleusRoot = new GameObject($"{atom.id} nucleus").transform;
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit")
                     ?? Shader.Find("Unlit/Color")
                     ?? Shader.Find("Sprites/Default");
        protonMaterial = new Material(shader) { color = new Color(0.95f, 0.18f, 0.16f) * brightness };
        neutronMaterial = new Material(shader) { color = Color.white * brightness };

        float nucleusRadius = atom.nucleusDiameter * 0.5f;
        int shellCount = Mathf.CeilToInt(Mathf.Pow(nucleonCount, 1f / 3f));
        float nucleonDiameter = atom.nucleusDiameter / shellCount;
        float goldenAngle = Mathf.PI * (3f - Mathf.Sqrt(5f));
        int seed = unchecked(atom.protons * 73856093 ^ atom.neutrons * 19349663);
        var random = new System.Random(seed);

        for (int i = 0; i < nucleonCount; i++)
        {
            float y = 1f - 2f * (i + 0.5f) / nucleonCount;
            float planarRadius = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y));
            float angle = i * goldenAngle;
            Vector3 direction = new Vector3(
                planarRadius * Mathf.Cos(angle), y, planarRadius * Mathf.Sin(angle));

            // Discrete concentric shells grow with the cube root of the nucleon count.
            int shell = Mathf.Min(shellCount - 1,
                Mathf.FloorToInt(Mathf.Pow((i + 0.5f) / nucleonCount, 1f / 3f) * shellCount));
            float jitter = ((float)random.NextDouble() - 0.5f) * nucleonDiameter * 0.08f;
            float outerCenterRadius = Mathf.Max(0f, nucleusRadius - nucleonDiameter * 0.5f);
            float radius = Mathf.Clamp(outerCenterRadius * (shell + 1f) / shellCount + jitter,
                0f, Mathf.Max(0f, nucleusRadius - nucleonDiameter * 0.5f));

            bool isProton = Mathf.FloorToInt((i + 1f) * protonCount / nucleonCount)
                          > Mathf.FloorToInt(i * protonCount / (float)nucleonCount);
            var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = isProton ? $"Proton {i + 1}" : $"Neutron {i + 1}";
            Destroy(sphere.GetComponent<Collider>());
            sphere.transform.SetParent(nucleusRoot, false);
            sphere.transform.localPosition = direction * radius;
            sphere.transform.localScale = Vector3.one * nucleonDiameter;
            sphere.GetComponent<Renderer>().sharedMaterial = isProton ? protonMaterial : neutronMaterial;
        }
    }

    void OnGUI()
    {
        if (atom == null) return;
        EnsurePanelStyles();

        float width = Mathf.Min(340f, Screen.width - 32f);
        float gridContentHeight = Mathf.Ceil(names.Count / 3f) * 30f;
        float gridHeight = Mathf.Min(gridContentHeight, 150f);
        float panelHeight = 284f + gridHeight;
        var panel = new Rect(16f, 16f, width, Mathf.Min(panelHeight, Screen.height - 32f));
        GUI.DrawTexture(panel, panelTexture);

        float x = panel.x + 18f;
        float contentWidth = panel.width - 36f;
        float y = panel.y + 16f;
        GUI.DrawTexture(new Rect(x, y + 2f, 4f, 26f), accentTexture);
        GUI.Label(new Rect(x + 13f, y, contentWidth - 13f, 26f), "ATOM VIEW", titleStyle);
        GUI.Label(new Rect(x + 13f, y + 27f, contentWidth - 13f, 20f), atom.id, mutedStyle);

        y += 58f;
        GUI.DrawTexture(new Rect(x, y, contentWidth, 1f), accentTexture);
        y += 14f;

        GUI.Label(new Rect(x, y, contentWidth, 20f), "ELECTRON CLOUD", sectionStyle);
        y += 24f;
        GUI.Label(new Rect(x, y, contentWidth, 20f), $"Visible samples     {dotCount:N0}", textStyle);
        y += 22f;
        float t = GUI.HorizontalSlider(new Rect(x, y, contentWidth, 18f),
            Mathf.Log10(dotCount), 0f, Mathf.Log10(Count));
        dotCount = Mathf.Clamp(Mathf.RoundToInt(Mathf.Pow(10f, t)), 1, Count);
        y += 20f;
        GUI.Label(new Rect(x, y, contentWidth, 18f), "1 sample                                      300,000 samples", mutedStyle);

        y += 27f;
        GUI.Label(new Rect(x, y, contentWidth, 20f), "ORBITAL FILTER", sectionStyle);
        y += 25f;
        var gridRect = new Rect(x, y, contentWidth, gridHeight);
        orbitalScroll = GUI.BeginScrollView(
            gridRect,
            orbitalScroll,
            new Rect(0f, 0f, contentWidth - 18f, gridContentHeight),
            false,
            true);
        int chosen = GUI.SelectionGrid(
            new Rect(0f, 0f, contentWidth - 18f, gridContentHeight),
            view,
            names.ToArray(),
            3,
            orbitalStyle);
        GUI.EndScrollView();
        if (chosen != view)
        {
            view = chosen;
            for (int i = 0; i < Count; i++) born[i] = -100f;
        }

        y += gridHeight + 10f;
        slice = GUI.Toggle(new Rect(x, y, contentWidth, 26f), slice, "Show cross-section", textStyle);
        y += 35f;
        GUI.DrawTexture(new Rect(x, y, contentWidth, 1f), accentTexture);
        GUI.Label(new Rect(x, y + 9f, contentWidth, 22f), "ESC   Return to sandbox", mutedStyle);
    }

    void EnsurePanelStyles()
    {
        if (panelTexture) return;

        panelTexture = MakeTexture(new Color(0.075f, 0.086f, 0.10f, 0.96f));
        cardTexture = MakeTexture(new Color(0.14f, 0.16f, 0.18f, 1f));
        selectedTexture = MakeTexture(new Color(0.34f, 0.38f, 0.43f, 1f));
        accentTexture = MakeTexture(new Color(0.72f, 0.77f, 0.83f, 1f));

        titleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 18,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft
        };
        titleStyle.normal.textColor = Color.white;

        textStyle = new GUIStyle(GUI.skin.label) { fontSize = 13 };
        textStyle.normal.textColor = new Color(0.90f, 0.92f, 0.95f);

        mutedStyle = new GUIStyle(GUI.skin.label) { fontSize = 12 };
        mutedStyle.normal.textColor = new Color(0.64f, 0.68f, 0.73f);

        sectionStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 11,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft
        };
        sectionStyle.normal.textColor = new Color(0.76f, 0.80f, 0.85f);

        orbitalStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 12,
            fixedHeight = 27f,
            alignment = TextAnchor.MiddleCenter
        };
        orbitalStyle.normal.background = cardTexture;
        orbitalStyle.normal.textColor = new Color(0.85f, 0.88f, 0.92f);
        orbitalStyle.hover.background = selectedTexture;
        orbitalStyle.active.background = selectedTexture;
        orbitalStyle.onNormal.background = selectedTexture;
        orbitalStyle.onNormal.textColor = Color.white;
        orbitalStyle.onHover.background = selectedTexture;
        orbitalStyle.onHover.textColor = Color.white;
    }

    static Texture2D MakeTexture(Color color)
    {
        var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave
        };
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }

    void OnDestroy()
    {
        if (panelTexture) Destroy(panelTexture);
        if (cardTexture) Destroy(cardTexture);
        if (selectedTexture) Destroy(selectedTexture);
        if (accentTexture) Destroy(accentTexture);
        if (nucleusRoot) Destroy(nucleusRoot.gameObject);
        if (protonMaterial) Destroy(protonMaterial);
        if (neutronMaterial) Destroy(neutronMaterial);
    }
}
