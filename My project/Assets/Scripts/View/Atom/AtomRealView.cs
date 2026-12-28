using System.Collections.Generic;
using Automica.Core;
using UnityEngine;
using UnityEngine.InputSystem;

public class AtomRealView : MonoBehaviour
{
    const float CamDistance = 10f;
    const int Count = 300000;
    const int NucMax = 20000;
    const float Fm = 1e-5f; // Å trên mỗi fm

    [SerializeField] string elementId = "C";
    const float Lifetime = 0.5f;
    [SerializeField, Range(0.05f, 1f)] float brightness = 0.55f;
    [SerializeField] float autoRotate = 0f; // độ/giây, 0 = đứng yên
    [SerializeField] float nucleonRate = 200f;
    [SerializeField, Min(0.01f)] float nucleonLifetime = 0.5f;

    float samplesPerSecond = 2000f;

    readonly Vector3[] points = new Vector3[Count]; // Å
    readonly int[] owner = new int[Count];          // chấm thuộc electron nào
    readonly float[] born = new float[Count];
    readonly ParticleSystem.Particle[] dots = new ParticleSystem.Particle[Count];
    readonly ParticleSystem.Particle[] electronDots = new ParticleSystem.Particle[Count];
    readonly List<(Orbital orbital, Color color, int spin)> electrons = new();
    readonly List<int> visibleElectrons = new();
    readonly List<Transform> nucleons = new();
    Vector3[] electronPositions = System.Array.Empty<Vector3>();
    readonly Vector3[] nucPoints = new Vector3[NucMax]; // fm
    readonly float[] nucBorn = new float[NucMax];
    readonly bool[] nucProton = new bool[NucMax];
    readonly ParticleSystem.Particle[] nucDots = new ParticleSystem.Particle[NucMax];



    readonly bool[] positive = new bool[Count];
    readonly List<string> names = new() { "Tất cả" };
    readonly List<string> orbitalOf = new(); // tên orbital của từng electron
    int view;
    bool slice;
    Vector2 orbitalScroll;

    Texture2D panelTexture, cardTexture, selectedTexture, accentTexture;
    Texture2D pauseButtonTexture, pauseHoverTexture;
    GUIStyle titleStyle, textStyle, mutedStyle, sectionStyle, orbitalStyle, pauseButtonStyle;

    AtomDef atom;
    ParticleSystem ps;
    ParticleSystem electronPs;
    ParticleSystem nucPs;
    Material nucTrailMaterial;
    Transform nucleusRoot;
    Material protonMaterial, neutronMaterial;
    float scale = 2.5f; // đơn vị Unity trên 1 Å
    float yaw, pitch, pending, visualTime;
    bool paused;
    int next, nextElectron, activeSamples;
    int nucNext, nucTurn, nucActive;
    float nucPending;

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
                electrons.Add((orbital, color, i % 2 == 0 ? 1 : -1));
                orbitalOf.Add(name);
            }
        }
        electronPositions = new Vector3[electrons.Count];
        for (int i = 0; i < electrons.Count; i++)
            electronPositions[i] = electrons[i].orbital.Sample(out _);
        RefreshVisibleElectrons();

        var cam = Camera.main;
        cam.transform.SetPositionAndRotation(new Vector3(0, 0, -CamDistance), Quaternion.identity);
        cam.fieldOfView = 60f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;

        for (int i = 0; i < Count; i++) born[i] = -100f;
        for (int i = 0; i < NucMax; i++) nucBorn[i] = -100f;

        var go = new GameObject("Cloud");
        ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.maxParticles = Count + electrons.Count;
        var emission = ps.emission; emission.enabled = false;
        var shape = ps.shape; shape.enabled = false;
        
        go.GetComponent<ParticleSystemRenderer>().material = new Material(Shader.Find("Atom/Dot"));

        var electronObject = new GameObject("ElectronMarkers");
        electronPs = electronObject.AddComponent<ParticleSystem>();
        var electronMain = electronPs.main;
        electronMain.maxParticles = electrons.Count;
        var electronEmission = electronPs.emission;
        electronEmission.enabled = false;
        var electronShape = electronPs.shape;
        electronShape.enabled = false;
        electronObject.GetComponent<ParticleSystemRenderer>().material =
            new Material(Shader.Find("Atom/ParticleGlow"));

        BuildNucleus();
    }

    void Update()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
        {
            AtomSceneSwitch.Back();
            return;
        }
        var keys = Keyboard.current;
        if (keys?.spaceKey.wasPressedThisFrame == true) SetPaused(!paused);
        if (electrons.Count == 0) return;
        var mouse = Mouse.current;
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

        if (!paused)
        {
            visualTime += Time.deltaTime;
            activeSamples = Mathf.Min(activeSamples,
                Mathf.Min(Count, Mathf.CeilToInt(samplesPerSecond * Lifetime)));
            pending += samplesPerSecond * Time.deltaTime;
            int sampleBudget = Mathf.Min(Mathf.FloorToInt(pending), 10000);
            pending -= sampleBudget;
            for (int sample = 0; sample < sampleBudget; sample++)
            {
                if (visibleElectrons.Count == 0) break;
                int e = visibleElectrons[nextElectron];
                nextElectron = (nextElectron + 1) % visibleElectrons.Count;
                Vector3 samplePoint = electrons[e].orbital.Sample(out bool samplePositive);
                electronPositions[e] = samplePoint;
                owner[next] = e;
                points[next] = samplePoint;
                positive[next] = samplePositive;
                born[next] = visualTime;
                next = (next + 1) % Count;
                activeSamples = Mathf.Min(activeSamples + 1,
                    Mathf.Min(Count, Mathf.CeilToInt(samplesPerSecond * Lifetime)));
            }

            nucPending += nucleonRate * Time.deltaTime;
            for (; nucPending >= 1f && nucleons.Count > 0; nucPending--)
            {
                int i = nucTurn++ % nucleons.Count;
                Vector3 q = SampleNucleon(i);
                nucleons[i].localPosition = q * Fm;
                nucPoints[nucNext] = q;
                nucProton[nucNext] = i < atom.protons;
                nucBorn[nucNext] = visualTime;
                nucNext = (nucNext + 1) % NucMax;
                nucActive = Mathf.Min(nucActive + 1, NucMax);
            }
            yaw += autoRotate * Time.deltaTime;
        }

        var rot = Quaternion.Euler(pitch, yaw, 0f);
        int used = 0;
        for (int sample = 0; sample < activeSamples; sample++)
        {
            int i = (next - 1 - sample + Count) % Count;
            float life = 1f - (visualTime - born[i]) / Lifetime;
            if (life <= 0f) continue;
            int e = owner[i];
            Vector3 p = rot * points[i] * scale;
            if (slice && Mathf.Abs(p.z) > 0.05f * scale) continue; // lát dày 0,1 Å
            if (p.sqrMagnitude > 400f) continue; // ngoài khung nhìn

            Color c = view == 0 ? electrons[e].color : positive[i] ? new Color(0.3f, 0.5f, 1f) : new Color(1f, 0.3f, 0.3f);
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

        int liveElectronCount = 0;
        foreach (int e in visibleElectrons)
        {
            Vector3 p = rot * electronPositions[e] * scale;
            if (slice && Mathf.Abs(p.z) > 0.05f * scale) continue;
            if (p.sqrMagnitude > 400f) continue;
            Color spinColor = electrons[e].spin > 0
                ? new Color(0.25f, 0.78f, 1f)
                : new Color(1f, 0.58f, 0.28f);
            electronDots[liveElectronCount++] = new ParticleSystem.Particle
            {
                position = p,
                startSize = 0.18f,
                startColor = spinColor,
                startLifetime = 1f,
                remainingLifetime = 1f
            };
        }
        ps.SetParticles(dots, used);
        electronPs.SetParticles(electronDots, liveElectronCount);

        if (nucleusRoot)
        {
            nucleusRoot.position = Vector3.zero;
            nucleusRoot.rotation = rot;
            nucleusRoot.localScale = Vector3.one * scale;
        }

        if (nucPs)
        {
            int usedNucDots = 0;
            for (int sample = 0; sample < nucActive; sample++)
            {
                int i = (nucNext - 1 - sample + NucMax) % NucMax;
                float life = 1f - (visualTime - nucBorn[i]) / nucleonLifetime;
                if (life <= 0f) continue;
                Color c = nucProton[i]
                    ? new Color(1f, 0.3f, 0.2f)
                    : new Color(0.8f, 0.85f, 1f);
                c.a = life * brightness;
                nucDots[usedNucDots++] = new ParticleSystem.Particle
                {
                    position = rot * nucPoints[i] * (Fm * scale),
                    startSize = 0.55f * Fm * scale,
                    startColor = c,
                    startLifetime = 1f,
                    remainingLifetime = 1f
                };
            }
            nucPs.SetParticles(nucDots, usedNucDots);
        }
    }

    void BuildNucleus()
    {
        int z = atom.protons, a = z + atom.neutrons;
        if (a <= 0) return;

        nucleusRoot = new GameObject($"{atom.id} nucleus").transform;
        Shader shader = Shader.Find("Atom/NucleonGlow");
        if (shader == null)
        {
            Debug.LogError("Shader 'Atom/NucleonGlow' was not found.", this);
            return;
        }
        protonMaterial = new Material(shader);
        protonMaterial.SetColor("_Color", new Color(1f, 0.2f, 0.17f));
        protonMaterial.SetFloat("_GlowIntensity", 0.35f);
        neutronMaterial = new Material(shader);
        neutronMaterial.SetColor("_Color", new Color(0.92f, 0.95f, 1f));
        neutronMaterial.SetFloat("_GlowIntensity", 0.25f);

        for (int i = 0; i < a; i++)
        {
            bool isProton = i < z;
            int k = isProton ? i : i - z; // proton và neutron lấp vỏ riêng

            var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = isProton ? $"Proton {k + 1}" : $"Neutron {k + 1}";
            Destroy(sphere.GetComponent<Collider>());
            sphere.transform.SetParent(nucleusRoot, false);
            sphere.transform.localPosition = SampleNucleon(i) * Fm;
            sphere.transform.localScale = Vector3.one * (1.2f * Fm);
            sphere.GetComponent<Renderer>().sharedMaterial = isProton ? protonMaterial : neutronMaterial;
            nucleons.Add(sphere.transform);
        }

        var trailObject = new GameObject("NucleusTrail");
        nucPs = trailObject.AddComponent<ParticleSystem>();
        var main = nucPs.main;
        main.maxParticles = NucMax;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = nucPs.emission;
        emission.enabled = false;
        var shape = nucPs.shape;
        shape.enabled = false;
        var trailRenderer = trailObject.GetComponent<ParticleSystemRenderer>();
        trailRenderer.renderMode = ParticleSystemRenderMode.Mesh;
        trailRenderer.mesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
        nucTrailMaterial = new Material(Shader.Find("Sprites/Default"));
        trailRenderer.sharedMaterial = nucTrailMaterial;
        trailRenderer.enableGPUInstancing = true;
    }

    Vector3 SampleNucleon(int i)
    {
        int a = atom.protons + atom.neutrons;
        int k = i < atom.protons ? i : i - atom.protons;
        int l = k < 2 ? 0 : k < 8 ? 1 : 2;
        float b = 197.327f / Mathf.Sqrt(939f * 41f * Mathf.Pow(a, -1f / 3f));

        float g = Mathf.Sqrt(-2f * Mathf.Log(1f - Random.value * 0.999999f))
                * Mathf.Cos(2f * Mathf.PI * Random.value);
        float t = 0.5f * g * g;
        for (int j = 0; j <= l; j++) t -= Mathf.Log(1f - Random.value * 0.999999f);
        return Random.onUnitSphere * (b * Mathf.Sqrt(t));
    }

    void OnGUI()
    {
        if (atom == null) return;
        EnsurePanelStyles();

        float width = Mathf.Min(340f, Screen.width - 32f);
        float gridContentHeight = Mathf.Ceil(names.Count / 3f) * 30f;
        float gridHeight = Mathf.Min(gridContentHeight, 150f);
        float panelHeight = 328f + gridHeight;
        var panel = new Rect(16f, 16f, width, Mathf.Min(panelHeight, Screen.height - 32f));
        GUI.DrawTexture(panel, panelTexture);

        float x = panel.x + 18f;
        float contentWidth = panel.width - 36f;
        float y = panel.y + 16f;
        GUI.DrawTexture(new Rect(x, y + 2f, 4f, 26f), accentTexture);
        GUI.Label(new Rect(x + 13f, y, contentWidth - 52f, 26f), "ATOM VIEW", titleStyle);
        GUI.Label(new Rect(x + 13f, y + 27f, contentWidth - 13f, 20f), atom.id, mutedStyle);
        if (GUI.Button(new Rect(x + contentWidth - 34f, y - 2f, 32f, 32f),
                paused ? "▶" : "Ⅱ", pauseButtonStyle))
            SetPaused(!paused);

        y += 58f;
        GUI.DrawTexture(new Rect(x, y, contentWidth, 1f), accentTexture);
        y += 14f;

        GUI.Label(new Rect(x, y, contentWidth, 20f), "ELECTRON CLOUD", sectionStyle);
        y += 24f;
        GUI.Label(new Rect(x, y, contentWidth, 20f), $"Cloud sample rate     {samplesPerSecond:N0}/s", textStyle);
        y += 22f;
        float t = GUI.HorizontalSlider(new Rect(x, y, contentWidth, 18f),
            Mathf.Log10(samplesPerSecond), 1f, 5f);
        samplesPerSecond = Mathf.Clamp(Mathf.Pow(10f, t), 10f, 100000f);
        y += 20f;
        GUI.Label(new Rect(x, y, contentWidth, 18f), "10/s                                      100,000/s", mutedStyle);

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
            activeSamples = next = nextElectron = 0;
            RefreshVisibleElectrons();
            for (int i = 0; i < Count; i++) born[i] = -100f;
        }

        y += gridHeight + 10f;
        slice = GUI.Toggle(new Rect(x, y, contentWidth, 26f), slice, "Show cross-section", textStyle);
        y += 35f;
        GUI.Label(new Rect(x, y, contentWidth, 18f), "Spin: ↑ blue     ↓ orange", mutedStyle);
        y += 22f;
        GUI.DrawTexture(new Rect(x, y, contentWidth, 1f), accentTexture);
        GUI.Label(new Rect(x, y + 9f, contentWidth, 22f), "SPACE   Pause / resume     ·     ESC   Return", mutedStyle);
    }

    void RefreshVisibleElectrons()
    {
        visibleElectrons.Clear();
        for (int i = 0; i < electrons.Count; i++)
            if (view == 0 || orbitalOf[i] == names[view]) visibleElectrons.Add(i);
    }

    void SetPaused(bool value)
    {
        if (paused == value) return;
        paused = value;
        if (!paused) return;

        // Clear accumulated probability samples while keeping current electron/nucleon markers.
        activeSamples = next = 0;
        nucActive = nucNext = 0;
        pending = nucPending = 0f;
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

        pauseButtonTexture = MakeCircleTexture(new Color(0.22f, 0.25f, 0.29f, 1f),
            new Color(0.62f, 0.67f, 0.73f, 1f));
        pauseHoverTexture = MakeCircleTexture(new Color(0.37f, 0.41f, 0.47f, 1f), Color.white);
        pauseButtonStyle = new GUIStyle(GUI.skin.button)
        {
            fixedWidth = 32f,
            fixedHeight = 32f,
            alignment = TextAnchor.MiddleCenter,
            fontSize = 14,
            fontStyle = FontStyle.Bold,
            padding = new RectOffset(0, 0, 0, 1)
        };
        pauseButtonStyle.normal.background = pauseButtonTexture;
        pauseButtonStyle.hover.background = pauseHoverTexture;
        pauseButtonStyle.active.background = pauseHoverTexture;
        pauseButtonStyle.normal.textColor = new Color(0.94f, 0.96f, 0.98f);
        pauseButtonStyle.hover.textColor = Color.white;
        pauseButtonStyle.active.textColor = Color.white;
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

    static Texture2D MakeCircleTexture(Color fill, Color border)
    {
        const int size = 40;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave
        };
        var pixels = new Color[size * size];
        Vector2 center = new(size * 0.5f, size * 0.5f);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                pixels[y * size + x] = distance <= 18f ? (distance >= 16.5f ? border : fill) : Color.clear;
            }
        texture.SetPixels(pixels);
        texture.Apply();
        return texture;
    }

    void OnDestroy()
    {
        if (panelTexture) Destroy(panelTexture);
        if (cardTexture) Destroy(cardTexture);
        if (selectedTexture) Destroy(selectedTexture);
        if (accentTexture) Destroy(accentTexture);
        if (pauseButtonTexture) Destroy(pauseButtonTexture);
        if (pauseHoverTexture) Destroy(pauseHoverTexture);
        if (nucPs) Destroy(nucPs.gameObject);
        if (electronPs) Destroy(electronPs.gameObject);
        if (nucTrailMaterial) Destroy(nucTrailMaterial);
        if (nucleusRoot) Destroy(nucleusRoot.gameObject);
        if (protonMaterial) Destroy(protonMaterial);
        if (neutronMaterial) Destroy(neutronMaterial);
    }
}
