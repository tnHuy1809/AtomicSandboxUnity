using System.Collections.Generic;
using Automica.Core;
using UnityEngine;
using UnityEngine.InputSystem;

public class AtomRealView : MonoBehaviour
{
    const float CamDistance = 10f;
    const int Count = 300000;
    const int NucMax = 20000;
    const int MaxAxisTicks = 6;
    const float Fm = 1e-5f; // Å trên mỗi fm

    [SerializeField] string elementId = "C";
    const float Lifetime = 0.5f;
    [SerializeField, Range(0.05f, 1f)] float brightness = 0.55f;
    [SerializeField] float nucleonRate = 200f;
    [SerializeField, Min(0.01f)] float nucleonLifetime = 0.5f;
    Nucleus nucleus;
    [SerializeField] float fmPerSecond = 20f; // fm/c mỗi giây thực
    int ionCharge;
    int extraElectronIndex = -1;
    readonly List<(int n, int l, int m)> addedOrbitals = new();
    bool IsExtra(int index) => extraElectronIndex >= 0 && index >= extraElectronIndex;
    static readonly Color ExtraElectronColor = new(1f, 0.82f, 0.12f);
    static readonly Color ExtraCloudColor = new(0.25f, 1f, 0.35f);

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
    float[] electronFlashBorn = System.Array.Empty<float>();
    float[] nextFlash = System.Array.Empty<float>();
    const float FlashDuration = 0.06f;
    readonly Vector3[] nucPoints = new Vector3[NucMax]; // fm
    readonly float[] nucBorn = new float[NucMax];
    readonly bool[] nucProton = new bool[NucMax];
    readonly ParticleSystem.Particle[] nucDots = new ParticleSystem.Particle[NucMax];
    readonly LineRenderer[] axisLines = new LineRenderer[3];
    readonly LineRenderer[,] axisTicks = new LineRenderer[3, MaxAxisTicks * 2];
    readonly Color[] axisColors = { new(1f, 0.36f, 0.32f), new(0.38f, 0.9f, 0.58f), new(0.34f, 0.65f, 1f) };
    readonly List<(Vector3 position, string text, Color color)> axisLabels = new();
    Material axisMaterial;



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
    float yaw, pitch, visualTime;
    bool paused;
    int next, nextElectron, activeSamples;
    float pendingSamples;
    int nucNext, nucTurn, nucActive;

    void Start()
    {
        if (AtomSceneSwitch.ViewMolecule && AtomSceneSwitch.MoleculeAtoms != null && AtomSceneSwitch.MoleculeAtoms.Count > 1)
        {
            gameObject.AddComponent<MoleculeRealView>();
            enabled = false;
            return;
        }

        elementId = AtomSceneSwitch.AtomId ?? elementId;
        atom = AtomCatalog.Find(elementId);
        if (atom == null)
        {
            Debug.LogError($"Không có '{elementId}' trong atom.json", this);
            enabled = false;
            return;
        }

        ionCharge = Mathf.RoundToInt(AtomSceneSwitch.AtomCharge);

        bool metastable = AtomSceneSwitch.AtomMetastable && ionCharge == -1 &&
            IonizationCatalog.TryGetMetastable(atom.protons, out _);
        var displayOrbitals = new List<OrbitalDef>(atom.orbitals);
        if (metastable && IonizationCatalog.TryGetMetastable(atom.protons, out var metaState))
            displayOrbitals = IonizationCatalog.DisplayMetastableOrbitals(atom, metaState);
        foreach (var o in displayOrbitals)
        {
            var orbital = new Orbital(o.n, o.l, o.m, o.zeff);
            Color color = AtomColorCatalog.Get(atom.id);
            string name = OrbitalName(o.n, o.l, o.m);
            names.Add(name);
            for (int i = 0; i < o.count; i++)
            {
                electrons.Add((orbital, color, i % 2 == 0 ? 1 : -1));
                orbitalOf.Add(name);
            }
        }
        for (int i = 0; i < ionCharge && electrons.Count > 0; i++)
        {
            electrons.RemoveAt(electrons.Count - 1);
            orbitalOf.RemoveAt(orbitalOf.Count - 1);
        }
        if (metastable)
            extraElectronIndex = electrons.Count - 1;
        else if (ionCharge <= -1)
        {
            AddExtraElectron();
            if (ionCharge == -2 && IonizationCatalog.TryGetTemporaryAnion(atom.protons, out _, out _))
                AddExtraElectron();
            else if (ionCharge < -1)
                Debug.LogWarning("This excess charge has no supported temporary state.", this);
        }

        if (AtomSceneSwitch.TryConsumeAtomRealSettings(out var settings))
        {
            scale = Mathf.Clamp(settings.scale, 0.5f, 5e5f);
            yaw = settings.yaw;
            pitch = settings.pitch;
            samplesPerSecond = Mathf.Clamp(settings.samplesPerSecond, 10f, 100000f);
            brightness = Mathf.Clamp(settings.brightness, 0.05f, 1f);
            nucleonRate = Mathf.Max(0f, settings.nucleonRate);
            nucleonLifetime = Mathf.Max(0.01f, settings.nucleonLifetime);
            fmPerSecond = Mathf.Max(0f, settings.fmPerSecond);
            view = Mathf.Clamp(settings.orbitalIndex, 0, names.Count - 1);
            slice = settings.slice;
            paused = settings.paused;
        }

        electronPositions = new Vector3[electrons.Count];
        electronFlashBorn = new float[electrons.Count];
        nextFlash = new float[electrons.Count];
        for (int i = 0; i < electrons.Count; i++)
        {
            electronPositions[i] = electrons[i].orbital.Sample(out _);
            electronFlashBorn[i] = -FlashDuration;
        }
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
        BuildAxes();
        int expectedCount = atom.protons - ionCharge;

        Debug.Assert(
            electrons.Count == expectedCount,
            $"Electron count mismatch: {electrons.Count}/{expectedCount}"
        );
    }

    static string OrbitalName(int n, int l, int m)
    {
        string name = n + "spdf".Substring(l, 1);
        if (l == 1) return name + (m == 1 ? "x" : m == -1 ? "z" : "y");
        if (l > 1) return name + $" (m={m})";
        return name;
    }

    void AddExtraElectron()
    {
        if (!IonizationCatalog.TryGetExtraOrbital(atom, addedOrbitals,
                out int n, out int l, out int m, out int occupied, out float effectiveZ))
        {
            Debug.LogWarning($"No supported excess orbital for {atom.id}.", this);
            return;
        }
        string name = OrbitalName(n, l, m);
        if (!names.Contains(name)) names.Add(name);
        if (extraElectronIndex < 0) extraElectronIndex = electrons.Count;
        addedOrbitals.Add((n, l, m));
        electrons.Add((new Orbital(n, l, m, effectiveZ), ExtraCloudColor, occupied == 1 ? -1 : 1));
        orbitalOf.Add(name);
    }
    void Update()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
        {
            AtomSceneSwitch.SaveAtomRealSettings(new AtomSceneSwitch.AtomRealSettings
            {
                scale = scale,
                yaw = yaw,
                pitch = pitch,
                samplesPerSecond = samplesPerSecond,
                brightness = brightness,
                nucleonRate = nucleonRate,
                nucleonLifetime = nucleonLifetime,
                fmPerSecond = fmPerSecond,
                orbitalIndex = view,
                slice = slice,
                paused = paused
            });
            AtomSceneSwitch.Back();
            return;
        }
        var keys = Keyboard.current;
        if (keys?.spaceKey.wasPressedThisFrame == true) SetPaused(!paused);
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
            // Sample every trail point at the requested rate, including samples
            // between visible flashes. A flash uses the same position as its trail.
            pendingSamples += samplesPerSecond * Time.deltaTime;
            int sampleBudget = Mathf.Min(Mathf.FloorToInt(pendingSamples), 10000);
            pendingSamples -= sampleBudget;
            for (int sample = 0; sample < sampleBudget && visibleElectrons.Count > 0; sample++)
            {
                int e = visibleElectrons[nextElectron];
                nextElectron = (nextElectron + 1) % visibleElectrons.Count;
                Vector3 samplePoint = electrons[e].orbital.Sample(out bool samplePositive);
                if (visualTime >= nextFlash[e])
                {
                    electronPositions[e] = samplePoint;
                    electronFlashBorn[e] = visualTime;
                    nextFlash[e] = visualTime + FlashDuration * 1.5f;
                }
                owner[next] = e;
                points[next] = samplePoint;
                positive[next] = samplePositive;
                born[next] = visualTime;
                next = (next + 1) % Count;
                activeSamples = Mathf.Min(activeSamples + 1, Count);
            }

            if (nucleus != null)
            {
                nucleus.Advance(fmPerSecond * Mathf.Min(Time.deltaTime, 1f / 30f));
                for (int i = 0; i < nucleons.Count; i++)
                {
                    Vector3 q = nucleus.Position[i];
                    nucleons[i].localPosition = q * Fm;
                    nucPoints[nucNext] = q;
                    nucProton[nucNext] = i < atom.protons;
                    nucBorn[nucNext] = visualTime;
                    nucNext = (nucNext + 1) % NucMax;
                    nucActive = Mathf.Min(nucActive + 1, NucMax);
                }
            }
        }

        var rot = Quaternion.Euler(pitch, yaw, 0f);
        int used = 0;
        for (int sample = 0; sample < activeSamples; sample++)
        {
            int i = (next - 1 - sample + Count) % Count;
            float life = 1f - (visualTime - born[i]) / Lifetime;
            if (life <= 0f) break; // Samples are visited newest first.
            int e = owner[i];
            Vector3 p = rot * points[i] * scale;
            if (slice && Mathf.Abs(p.z) > 0.05f * scale) continue; // lát dày 0,1 Å
            if (!IsExtra(e) && p.sqrMagnitude > 400f) continue; // ngoài khung nhìn

            Color c = IsExtra(e) ? ExtraCloudColor :
                view == 0 ? electrons[e].color : positive[i] ? new Color(0.3f, 0.5f, 1f) : new Color(1f, 0.3f, 0.3f);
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
            if (!IsExtra(e) && p.sqrMagnitude > 400f) continue;
            float age = visualTime - electronFlashBorn[e];
            if (age < 0f || age >= FlashDuration) continue;
            Color spinColor = IsExtra(e) ? ExtraElectronColor : electrons[e].spin > 0
                ? new Color(0.25f, 0.78f, 1f)
                : new Color(1f, 0.58f, 0.28f);
            spinColor.a = brightness * (1f - age / FlashDuration);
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

        UpdateAxes(rot);
    }

    void BuildAxes()
    {
        axisMaterial = new Material(Shader.Find("Sprites/Default"));
        string[] names = { "X", "Y", "Z" };
        for (int axis = 0; axis < 3; axis++)
        {
            axisLines[axis] = CreateAxisLine($"Axis {names[axis]}", axisColors[axis]);
            for (int tick = 0; tick < MaxAxisTicks * 2; tick++)
                axisTicks[axis, tick] = CreateAxisLine($"Axis {names[axis]} tick {tick}", axisColors[axis]);
        }
    }

    LineRenderer CreateAxisLine(string objectName, Color color)
    {
        var line = new GameObject(objectName).AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.positionCount = 2;
        line.sharedMaterial = axisMaterial;
        line.startColor = line.endColor = color;
        line.numCapVertices = 2;
        return line;
    }

    void UpdateAxes(Quaternion rotation)
    {
        Camera cam = Camera.main;
        if (!cam) return;

        float depth = Mathf.Max(Vector3.Dot(-cam.transform.position, cam.transform.forward), cam.nearClipPlane);
        float unitsPerPixel = 2f * depth * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / cam.pixelHeight;
        float stepAngstrom = NiceAxisStep(70f * unitsPerPixel / scale);
        float halfLengthAngstrom = 0.42f * Mathf.Min(cam.pixelWidth, cam.pixelHeight) * unitsPerPixel / scale;
        int ticksPerSide = Mathf.Clamp(Mathf.FloorToInt(halfLengthAngstrom / stepAngstrom), 1, MaxAxisTicks);
        Vector3[] directions = { rotation * Vector3.right, rotation * Vector3.up, rotation * Vector3.forward };
        float lineWidth = Mathf.Max(unitsPerPixel * 1.4f, 0.00001f);
        axisLabels.Clear();

        for (int axis = 0; axis < 3; axis++)
        {
            Vector3 direction = directions[axis].normalized;
            Vector3 end = direction * halfLengthAngstrom * scale;
            axisLines[axis].startWidth = axisLines[axis].endWidth = lineWidth;
            axisLines[axis].SetPosition(0, -end);
            axisLines[axis].SetPosition(1, end);

            Vector3 perpendicular = Vector3.Cross(direction, cam.transform.forward);
            if (perpendicular.sqrMagnitude < 0.001f) perpendicular = Vector3.Cross(direction, cam.transform.up);
            perpendicular.Normalize();
            float tickHalfLength = unitsPerPixel * 4f;

            for (int i = 1; i <= MaxAxisTicks; i++)
            {
                bool visible = i <= ticksPerSide;
                for (int signIndex = 0; signIndex < 2; signIndex++)
                {
                    int sign = signIndex == 0 ? -1 : 1;
                    LineRenderer tickLine = axisTicks[axis, (i - 1) * 2 + signIndex];
                    tickLine.enabled = visible;
                    if (!visible) continue;

                    Vector3 position = direction * (sign * i * stepAngstrom * scale);
                    tickLine.startWidth = tickLine.endWidth = lineWidth;
                    tickLine.SetPosition(0, position - perpendicular * tickHalfLength);
                    tickLine.SetPosition(1, position + perpendicular * tickHalfLength);
                    axisLabels.Add((position + perpendicular * (tickHalfLength * 2f),
                        FormatAxisValue(sign * i * stepAngstrom), axisColors[axis]));
                }
            }

            axisLabels.Add((end, "XYZ"[axis] + " (Å)", axisColors[axis]));
        }
    }

    static float NiceAxisStep(float raw)
    {
        raw = Mathf.Max(raw, 0.000001f);
        float power = Mathf.Pow(10f, Mathf.Floor(Mathf.Log10(raw)));
        float normalized = raw / power;
        float nice = normalized <= 1f ? 1f : normalized <= 2f ? 2f : normalized <= 5f ? 5f : 10f;
        return nice * power;
    }

    static string FormatAxisValue(float value)
    {
        int decimals = Mathf.Clamp(Mathf.CeilToInt(-Mathf.Log10(Mathf.Abs(value))) + 1, 0, 6);
        return value.ToString(decimals == 0 ? "0" : "0." + new string('#', decimals)) + " Å";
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

        nucleus = new Nucleus(z, a);        
        for (int i = 0; i < a; i++)
        {
            bool isProton = i < z;
            int k = isProton ? i : i - z; // proton và neutron lấp vỏ riêng

            var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = isProton ? $"Proton {k + 1}" : $"Neutron {k + 1}";
            Destroy(sphere.GetComponent<Collider>());
            sphere.transform.SetParent(nucleusRoot, false);
            sphere.transform.localPosition = nucleus.Position[i] * Fm;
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

    bool shortcutHelpOpen;

    void OnGUI()
    {
        if (atom == null) return;
        EnsurePanelStyles();
        DrawAxisLabels();

        float width = Mathf.Min(340f, Screen.width - 32f);
        float gridContentHeight = Mathf.Ceil(names.Count / 3f) * 30f;
        float gridHeight = Mathf.Min(gridContentHeight, 150f);
        float panelHeight = 328f + gridHeight + (shortcutHelpOpen ? 116f : 0f);
        var panel = new Rect(16f, 16f, width, Mathf.Min(panelHeight, Screen.height - 32f));
        GUI.DrawTexture(panel, panelTexture);

        float x = panel.x + 18f;
        float contentWidth = panel.width - 36f;
        float y = panel.y + 16f;
        GUI.DrawTexture(new Rect(x, y + 2f, 4f, 26f), accentTexture);
        GUI.Label(new Rect(x + 13f, y, contentWidth - 52f, 26f), "ATOM VIEW", titleStyle);
        string title = atom.id;
        if (AtomSceneSwitch.AtomMetastable && ionCharge == -1 &&
            IonizationCatalog.TryGetMetastable(atom.protons, out var state))
            title = $"{state.state} · {state.lifetimeUs:G4} µs";
        GUI.Label(new Rect(x + 13f, y + 27f, contentWidth - 13f, 20f), title, mutedStyle);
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
            pendingSamples = 0f;
            RefreshVisibleElectrons();
            for (int i = 0; i < Count; i++) born[i] = -100f;
        }

        y += gridHeight + 10f;
        slice = GUI.Toggle(new Rect(x, y, contentWidth, 26f), slice, "Show cross-section", textStyle);
        y += 35f;
        GUI.Label(new Rect(x, y, contentWidth, 18f), "Spin: ↑ blue     ↓ orange", mutedStyle);
        y += 22f;
        GUI.DrawTexture(new Rect(x, y, contentWidth, 1f), accentTexture);
        if (GUI.Button(new Rect(x, y + 8f, contentWidth, 24f),
                shortcutHelpOpen ? "▼  Hướng dẫn phím tắt" : "▶  Hướng dẫn phím tắt"))
            shortcutHelpOpen = !shortcutHelpOpen;
        if (shortcutHelpOpen)
        {
            GUI.Label(new Rect(x, y + 36f, contentWidth, 20f), "Space  ·  Tạm dừng / tiếp tục", mutedStyle);
            GUI.Label(new Rect(x, y + 54f, contentWidth, 20f), "Esc  ·  Lưu cấu hình và về Sandbox", mutedStyle);
            GUI.Label(new Rect(x, y + 72f, contentWidth, 20f), "Chuột phải + rê  ·  Xoay góc nhìn", mutedStyle);
            GUI.Label(new Rect(x, y + 90f, contentWidth, 20f), "Con lăn  ·  Phóng to / thu nhỏ", mutedStyle);
            GUI.Label(new Rect(x, y + 108f, contentWidth, 20f), "1  ·  Đặt lại mức zoom mặc định", mutedStyle);
        }
    }

    void DrawAxisLabels()
    {
        Camera cam = Camera.main;
        if (!cam) return;

        Color previous = GUI.color;
        foreach (var label in axisLabels)
        {
            Vector3 screen = cam.WorldToScreenPoint(label.position);
            if (screen.z <= 0f) continue;
            GUI.color = label.color;
            GUI.Label(new Rect(screen.x + 4f, Screen.height - screen.y - 9f, 55f, 18f), label.text, mutedStyle);
        }
        GUI.color = previous;
    }

    void RefreshVisibleElectrons()
    {
        visibleElectrons.Clear();
        for (int i = 0; i < electrons.Count; i++)
            if (view == 0 || orbitalOf[i] == names[view]) visibleElectrons.Add(i);
        // Stagger flashes across electrons.
        float period = Mathf.Max(FlashDuration * 1.5f,
            visibleElectrons.Count / Mathf.Max(1f, samplesPerSecond));
        for (int i = 0; i < visibleElectrons.Count; i++)
        {
            int e = visibleElectrons[i];
            nextFlash[e] = visualTime + period * i / visibleElectrons.Count;
            electronFlashBorn[e] = visualTime - FlashDuration;
        }
    }

    void SetPaused(bool value)
    {
        if (paused == value) return;
        paused = value;
        // Keep the current visual state frozen while paused.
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
        foreach (LineRenderer line in axisLines)
            if (line) Destroy(line.gameObject);
        foreach (LineRenderer line in axisTicks)
            if (line) Destroy(line.gameObject);
        if (axisMaterial) Destroy(axisMaterial);
    }
}
