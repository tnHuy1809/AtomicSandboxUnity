using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Automica.View;

[RequireComponent(typeof(UIDocument))]
public class ParametersPanel : MonoBehaviour
{
    [SerializeField] private StyleSheet style;
    [SerializeField] private CreativeBar creativeBar;
    [SerializeField] private float baseSide = 100f; // Å, cạnh hộp 1x

    [SerializeField] ElectricFieldView fieldView;

    [SerializeField] private BoxFieldView boxField;
    public float PhotonWavelength { get; private set; } = 500f; // nm
    public static bool PointerOver { get; private set; }
    public static bool Typing => DoubleClickInput.IsEditing;

    private static VisualElement rootElement;

    public static bool IsPointerOverUI(Vector2 screenPosition)
    {
        if (rootElement?.panel == null) return PointerOver;
        screenPosition.y = Screen.height - screenPosition.y;
        Vector2 panelPosition = RuntimePanelUtils.ScreenToPanel(rootElement.panel, screenPosition);
        return rootElement.panel.Pick(panelPosition) != null;
    }

    public static void BlurFocusedInput()
    {
        rootElement?.focusController?.focusedElement?.Blur();
        DoubleClickInput.EndEditing();
    }

    public float Temperature { get; private set; } = 300f;   // K
    public float Speed { get; private set; } = 1000f;        // as/s
    public float LaunchVelocity { get; private set; } = 20f; // Å/fs
    public float ChamberScale { get; private set; } = 1f;
    public static bool ShowBonds { get; private set; }
    public float MoleculeStability { get; private set; } = 0.1f;
    public static bool SimpleAtoms { get; private set; } = true;
    public static bool ShowChamberEdges { get; private set; } = true;
    public bool Running { get; private set; } = true;
    public float WallLoss { get; private set; } = 0f;   // 0 = đàn hồi

    // Chỉ giữ trạng thái khi chuyển scene sang AtomReal.
    struct SceneSettings
    {
        public float speed, wallLoss, velocity, wavelength, scale, temperature, stability;
        public double elapsed;
        public bool running, launch, field, box, xy, xz, yz, trail, chamberEdges, simpleAtoms;
    }

    static SceneSettings? pendingSettings;
    bool fieldOn, boxOn, showXY, showXZ = true, showYZ;

    public void SaveForSceneSwitch()
    {
        pendingSettings = new SceneSettings
        {
            speed = Speed, wallLoss = WallLoss, velocity = LaunchVelocity,
            wavelength = PhotonWavelength, scale = ChamberScale, temperature = Temperature,
            elapsed = elapsedFs, running = Running, launch = LaunchMode,
            field = fieldOn, box = boxOn, xy = showXY, xz = showXZ, yz = showYZ,
            trail = ParticleView.ShowTrail, chamberEdges = ShowChamberEdges, simpleAtoms = SimpleAtoms,
            stability = MoleculeStability
        };
    }

    public EnergyChart Chart { get; private set; }

    private const float MinLaunchVelocity = 0f;
    private const float MaxLaunchVelocity = 100f;

    public event System.Action<float> ChamberScaleChanged;
    public event System.Action<bool, bool, bool> GridPlanesChanged;
    public event System.Action ResetClicked;

    private VisualElement panel;
    private Label status, measuredT, pressure, ideal, volume, time, total, protons, neutrons, electrons, charge, state;
    private Button pauseButton;
    private System.Action toggleLaunch;
    private double elapsedFs;
    private int particleCount;

    private void OnEnable()
    {
        LaunchMode = false;
        if (pendingSettings is SceneSettings settings)
        {
            pendingSettings = null;
            Speed = settings.speed;
            WallLoss = settings.wallLoss;
            LaunchVelocity = settings.velocity;
            PhotonWavelength = settings.wavelength;
            ChamberScale = settings.scale;
            Temperature = settings.temperature;
            elapsedFs = settings.elapsed;
            Running = settings.running;
            LaunchMode = settings.launch;
            fieldOn = settings.field;
            boxOn = settings.box;
            ShowChamberEdges = settings.chamberEdges;
            SimpleAtoms = settings.simpleAtoms;
            MoleculeStability = settings.stability;
            showXY = settings.xy;
            showXZ = settings.xz;
            showYZ = settings.yz;
            ParticleView.ShowTrail = settings.trail;
        }
        LaunchModeActive = LaunchMode;
        var root = GetComponent<UIDocument>().rootVisualElement;
        DoubleClickInput.Install(root);
        root.Clear();
        root.styleSheets.Add(style);
        root.pickingMode = PickingMode.Ignore;
        rootElement = root;
        
        root.RegisterCallback<NavigationMoveEvent>(e =>
        {
            e.StopPropagation();
            root.focusController.IgnoreEvent(e);
        }, TrickleDown.TrickleDown);
        panel = Box(root, "side");
        panel.RegisterCallback<PointerEnterEvent>(_ => PointerOver = true);
        panel.RegisterCallback<PointerLeaveEvent>(_ => PointerOver = false);

        var header = Box(panel, "head");
        Text(header, "Parameters", "h1");
        Btn(header, ">|", "square", () => panel.AddToClassList("side--closed"));
        Btn(panel, "<", "tab", () => panel.RemoveFromClassList("side--closed"));

        var scroll = new ScrollView();
        scroll.AddToClassList("body");
        panel.Add(scroll);

        var help = Section(scroll, "KEYBOARD & MOUSE");
        var helpToggle = new Button { text = "▶  Hướng dẫn phím tắt" };
        help.Add(helpToggle);
        var helpBody = Box(help, "shortcut-help");
        helpBody.style.display = DisplayStyle.None;
        foreach (string line in new[]
        {
            "W / S  ·  Camera tiến / lùi",
            "A / D  ·  Camera sang trái / phải",
            "E / X  ·  Camera lên / xuống",
            "Q  ·  Bật / tắt Launch Mode",
            "Shift trái + di chuyển  ·  Tăng tốc camera",
            "Giữ chuột phải + rê  ·  Xoay camera",
            "Con lăn  ·  Zoom camera",
            "Click trái  ·  Chọn hạt",
            "Ctrl + click  ·  Thêm / bỏ hạt khỏi nhóm chọn",
            "Ctrl + A  ·  Chọn tất cả hạt",
            "Giữ trái + kéo  ·  Di chuyển hạt đã chọn",
            "Nhấp đúp hạt  ·  Focus và xoay quanh hạt",
            "Delete / Backspace  ·  Xóa nhóm đã chọn",
            "1  ·  Mở AtomReal cho hạt đang chọn",
            "Space  ·  Tạm dừng / tiếp tục mô phỏng",
            "P  ·  Phát photon theo hướng phải camera",
            "Nhấp đúp ô nhập  ·  Bắt đầu nhập",
            "Enter / Esc hoặc click ngoài  ·  Kết thúc nhập",
            "Khi focus hạt, phím di chuyển hoặc Esc  ·  Thoát focus",
            "Kéo thẻ từ bar vào buồng  ·  Tạo hạt",
            "Con lăn trên bar  ·  Cuộn danh sách thẻ",
            "Kéo thanh nắm của bar  ·  Đổi chiều cao bar",
            "Chế độ Launch: chọn hạt trên bar, click trong buồng để phóng"
        })
        {
            var hint = new Label(line) { pickingMode = PickingMode.Ignore };
            hint.AddToClassList("shortcut-line");
            helpBody.Add(hint);
        }
        bool helpOpen = false;
        helpToggle.clicked += () =>
        {
            helpOpen = !helpOpen;
            helpBody.style.display = helpOpen ? DisplayStyle.Flex : DisplayStyle.None;
            helpToggle.text = helpOpen ? "▼  Hướng dẫn phím tắt" : "▶  Hướng dẫn phím tắt";
        };
        var c = Section(scroll, "CONTROLS");
        
        Control(c, "Simulation speed", "as/s", 0.0005f, 250000f, Speed, v => Speed = v, decimals: 5);
        Control(c, "Wall loss", "", 0f, 1f, WallLoss, v => WallLoss = v, decimals: 2);
        var row = Box(c, "row");
        pauseButton = Btn(row, "Pause", "btn", ToggleRunning);
        Btn(row, "Reset", "btn", () =>
        {
            elapsedFs = 0;
            Debug.Log("Applied parameter 'Reset': elapsed time set to 0 fs.", this);
            ResetClicked?.Invoke();
        });
        status = Text(row, "● Running", "status");

        var launchVelocityControl = Box(c, "launch-velocity-control");
        var velocityRow = Box(launchVelocityControl, "row");
        Text(velocityRow, "Launch velocity", "name");
        var velocityField = new TextField { isDelayed = true };
        velocityField.AddToClassList("field");
        velocityRow.Add(velocityField);
        Text(velocityRow, "Å/fs", "unit");
        var velocitySlider = new Slider(MinLaunchVelocity, MaxLaunchVelocity)
        {
            focusable = false
        };
        launchVelocityControl.Add(velocitySlider);
        var velocityLimits = Box(launchVelocityControl, "row");
        Text(velocityLimits, "0", "limit");
        Text(velocityLimits, "100 Å/fs", "limit");

        void SetLaunchVelocity(float value)
        {
            LaunchVelocity = Mathf.Clamp(value, MinLaunchVelocity, MaxLaunchVelocity);
            velocitySlider.SetValueWithoutNotify(LaunchVelocity);
            velocityField.SetValueWithoutNotify(LaunchVelocity.ToString("0.##", CultureInfo.InvariantCulture));
            velocityField.RemoveFromClassList("invalid");
        }

        void LogLaunchVelocity()
        {
            Debug.Log($"Applied parameter 'Launch velocity': {LaunchVelocity:0.##} Å/fs.", this);
        }

        velocitySlider.RegisterValueChangedCallback(e => SetLaunchVelocity(e.newValue));
        velocitySlider.RegisterCallback<PointerUpEvent>(_ => LogLaunchVelocity());
        velocityField.RegisterValueChangedCallback(e =>
        {
            bool valid = float.TryParse(e.newValue, NumberStyles.Float,
                CultureInfo.InvariantCulture, out float value)
                && !float.IsNaN(value) && !float.IsInfinity(value)
                && value >= MinLaunchVelocity && value <= MaxLaunchVelocity;
            if (valid)
            {
                SetLaunchVelocity(value);
                LogLaunchVelocity();
            }
            else velocityField.AddToClassList("invalid");
        });
        DoubleClickInput.Configure(velocityField);
        velocityField.RegisterCallback<FocusOutEvent>(_ =>
        {
            SetLaunchVelocity(LaunchVelocity);
        });
        SetLaunchVelocity(LaunchVelocity);
        launchVelocityControl.SetEnabled(LaunchMode);
        Label photonInfo = null;
        void SetWavelength(float nm)
        {
            PhotonWavelength = nm;
            if (photonInfo == null) return;
            Color color = PhotonSystem.SpectrumColor(nm);
            color.a = 1f;
            photonInfo.style.color = color;
            string band = nm < 380f ? "Tử ngoại / tia X" : nm > 750f ? "Hồng ngoại" : "Nhìn thấy";
            photonInfo.text = $"● {band} · E = {1239.842f / nm:0.###} eV";
        }
        Control(c, "Photon wavelength", "nm", 0.1f, 2000f, PhotonWavelength, SetWavelength, decimals: 1);
        photonInfo = Text(c, "", "status");
        SetWavelength(PhotonWavelength);

        //Launch mode button
        Button launch = null;
        toggleLaunch = () =>
        {
            LaunchMode = !LaunchMode;
            LaunchModeActive = LaunchMode;
            launch.text = LaunchMode ? "Launch: ON" : "Launch: OFF";
            launch.EnableInClassList("active", LaunchMode);
            launchVelocityControl.SetEnabled(LaunchMode);
        };
        launch = Btn(c, LaunchMode ? "Launch: ON" : "Launch: OFF", "btn", () => toggleLaunch());
        launch.tooltip = "Q · Bật / tắt Launch Mode";
        launch.EnableInClassList("active", LaunchMode);

        //electric field
        Button fieldButton = null;
        fieldButton = Btn(c, fieldOn ? "Electric field: ON" : "Electric field: OFF", "btn", () =>
        {
            if (!fieldView)
            {
                Debug.LogWarning("ParametersPanel chưa được gán ElectricFieldView.", this);
                return;
            }
            fieldOn = !fieldOn;
            fieldView.SetVisible(fieldOn);
            fieldButton.text = fieldOn ? "Electric field: ON" : "Electric field: OFF";
            fieldButton.EnableInClassList("active", fieldOn);
        });
        fieldButton.EnableInClassList("active", fieldOn);

        //electric field all of box
        Button boxButton = null;
        boxButton = Btn(c, boxOn ? "Box field: ON" : "Box field: OFF", "btn", () =>
        {
            if (!boxField) return;
            boxOn = !boxOn;
            boxField.SetVisible(boxOn);
            boxButton.text = boxOn ? "Box field: ON" : "Box field: OFF";
            boxButton.EnableInClassList("active", boxOn);
        });
        boxButton.EnableInClassList("active", boxOn);

        // Trail button
        Button trailButton = null;
        trailButton = Btn(c, ParticleView.ShowTrail ? "Trail: ON" : "Trail: OFF", "btn", () =>
        {
            ParticleView.ShowTrail = !ParticleView.ShowTrail;
            trailButton.text = ParticleView.ShowTrail ? "Trail: ON" : "Trail: OFF";
        });

        

        var size = Section(scroll, "CHAMBER SIZE");
        var scaleRow = Box(size, "row");
        Text(scaleRow, "Scale", "name");
        var scaleValue = Text(scaleRow, $"{ChamberScale:0.00}x", "value");
        var scaleSlider = new Slider(0.1f, 10f) { value = ChamberScale, focusable = false };
        scaleSlider.AddToClassList("chamber-scale-slider");
        size.Add(scaleSlider);
        var scaleLimits = Box(size, "row");
        Text(scaleLimits, "0.1x", "limit");
        Text(scaleLimits, "10x", "limit");

        void ApplyChamberScale(float scale)
        {
            ChamberScale = scale;
            scaleValue.text = $"{scale:0.00}x";
            UpdateDerived();
            ChamberScaleChanged?.Invoke(scale);
        }

        scaleSlider.RegisterValueChangedCallback(e => ApplyChamberScale(e.newValue));
        scaleSlider.RegisterCallback<PointerUpEvent>(_ =>
            Debug.Log($"Applied parameter 'Chamber scale': {ChamberScale:0.00}x.", this));

        var bondSection = Section(scroll, "MOLECULE");
        var simpleToggle = new Toggle("Simple atoms") { value = SimpleAtoms };
        bondSection.Add(simpleToggle);
        simpleToggle.RegisterValueChangedCallback(e => SimpleAtoms = e.newValue);
        var bondToggle = new Toggle("Show bonds") { value = ShowBonds };
        bondSection.Add(bondToggle);
        bondToggle.RegisterValueChangedCallback(e => ShowBonds = e.newValue);
        Control(bondSection, "Molecule stability", "1/fs", 0f, 2f, MoleculeStability,
            v => MoleculeStability = v, decimals: 2);

        var gridSection = Section(scroll, "CHAMBER GRID");
        var edgeToggle = new Toggle("Show chamber edges") { value = ShowChamberEdges };
        gridSection.Add(edgeToggle);
        edgeToggle.RegisterValueChangedCallback(e => ShowChamberEdges = e.newValue);
        var xyGrid = new Toggle("XY") { value = showXY };
        var xzGrid = new Toggle("XZ") { value = showXZ };
        var yzGrid = new Toggle("YZ") { value = showYZ };
        xyGrid.AddToClassList("grid-toggle");
        xzGrid.AddToClassList("grid-toggle");
        yzGrid.AddToClassList("grid-toggle");
        gridSection.Add(xyGrid);
        gridSection.Add(xzGrid);
        gridSection.Add(yzGrid);

        void ApplyGridPlanes()
        {
            showXY = xyGrid.value;
            showXZ = xzGrid.value;
            showYZ = yzGrid.value;
            GridPlanesChanged?.Invoke(xyGrid.value, xzGrid.value, yzGrid.value);
            Debug.Log($"Applied parameter 'Chamber grid': XY={xyGrid.value}, XZ={xzGrid.value}, YZ={yzGrid.value}.", this);
        }

        xyGrid.RegisterValueChangedCallback(_ => ApplyGridPlanes());
        xzGrid.RegisterValueChangedCallback(_ => ApplyGridPlanes());
        yzGrid.RegisterValueChangedCallback(_ => ApplyGridPlanes());

        var m = Section(scroll, "MEASUREMENTS");
        measuredT = Line(m, "Measured temperature");
        pressure = Line(m, "Pressure");
        ideal = Line(m, "Ideal gas reference");
        volume = Line(m, "Volume");
        time = Line(m, "Elapsed time");
        Chart = new EnergyChart();
        m.Add(Chart);

        var k = Section(scroll, "COMPOSITION");
        total = Line(k, "Total particles N");
        protons = Line(k, "Protons");
        neutrons = Line(k, "Neutrons");
        electrons = Line(k, "Electrons");
        charge = Line(k, "Net charge Q");
        state = Text(k, "", "state");

        SetMeasurements(null, null);
        SetComposition(0, 0, 0, 0, 0);
        RefreshRunState();
    }

    public void GetGridPlanes(out bool xy, out bool xz, out bool yz)
    {
        xy = showXY; xz = showXZ; yz = showYZ;
    }

    void Start()
    {
        // Các renderer được khởi tạo trong Awake.
        if (fieldView) fieldView.SetVisible(fieldOn);
        if (boxField) boxField.SetVisible(boxOn);
    }

    private void OnDisable()
    {
        LaunchModeActive = false;
        PointerOver = false;
        DoubleClickInput.EndEditing();
        rootElement = null;
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard.qKey.wasPressedThisFrame && !Typing)
            toggleLaunch?.Invoke();
        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame && !Typing)
            ToggleRunning();

        if (creativeBar != null) panel.style.bottom = creativeBar.Height;
        float frameDelta = Mathf.Min(Time.deltaTime, 1f / 30f);
        if (Running) elapsedFs += (double)Speed * 0.001 * frameDelta;
        time.text = $"{elapsedFs:0.#########} fs";
    }

    private void ToggleRunning()
    {
        Running = !Running;
        Debug.Log($"Applied parameter 'Simulation state': {(Running ? "Running" : "Paused")}.", this);
        RefreshRunState();
    }

    private void RefreshRunState()
    {
        if (pauseButton != null) pauseButton.text = Running ? "Pause" : "Play";
        if (status == null) return;
        status.text = Running ? "● Running" : "● Paused";
        status.EnableInClassList("paused", !Running);
    }

    /// Phần mô phỏng gọi hàm này. null = chưa đo được.
    public void SetMeasurements(float? kelvin, float? megaPascal)
    {
        measuredT.text = kelvin.HasValue ? $"{kelvin:0.0} K" : "—";
        pressure.text = megaPascal.HasValue ? $"{megaPascal:0.00} MPa" : "—";
    }

    public void SetComposition(int count, int p, int n, int e, int q)
    {
        particleCount = count;
        total.text = count.ToString();
        protons.text = p.ToString();
        neutrons.text = n.ToString();
        electrons.text = e.ToString();
            
        charge.text = q > 0 ? $"+{q} e" : $"{q} e";
        state.text = q > 0 ? "Positive" : q < 0 ? "Negative" : "Neutral";
        state.EnableInClassList("positive", q > 0);
        state.EnableInClassList("negative", q < 0);
        UpdateDerived();
    }

    private void UpdateDerived()
    {
        double side = baseSide * ChamberScale;
        double v = side * side * side; // Å³
        volume.text = v.ToString("N0", CultureInfo.InvariantCulture) + " Å³";
        double mpa = particleCount * 1.380649e-23 * Temperature / (v * 1e-30) / 1e6;
        ideal.text = $"{mpa:0.###} MPa";
    }

    private void Control(VisualElement parent, string name, string unit,
                         float min, float max, float start, System.Action<float> apply,
                         int decimals = 0)
    {
        var row = Box(parent, "row");
        Text(row, name, "name");
        var field = new TextField { isDelayed = true };
        field.AddToClassList("field");
        row.Add(field);
        Text(row, unit, "unit");
        var slider = new Slider(min, max) { focusable = false };
        parent.Add(slider);
        var limits = Box(parent, "row");
        string format = decimals > 0 ? "0.#####" : "0";
        Text(limits, min.ToString(format, CultureInfo.InvariantCulture), "limit");
        Text(limits, $"{max.ToString(format, CultureInfo.InvariantCulture)} {unit}", "limit");

        float factor = Mathf.Pow(10f, decimals);
        float validValue = Mathf.Clamp(Mathf.Round(start * factor) / factor, min, max);

        void RestoreValidValue()
        {
            field.SetValueWithoutNotify(validValue.ToString(format, CultureInfo.InvariantCulture));
            field.RemoveFromClassList("invalid");
        }

        void Set(float v)
        {
            v = Mathf.Clamp(Mathf.Round(v * factor) / factor, min, max);
            validValue = v;
            apply(v);
            slider.SetValueWithoutNotify(validValue);
            field.SetValueWithoutNotify(validValue.ToString(format, CultureInfo.InvariantCulture));
            field.RemoveFromClassList("invalid");
            if (volume != null) UpdateDerived();
        }
        void LogAppliedValue()
        {
            string suffix = string.IsNullOrEmpty(unit) ? "" : $" {unit}";
            Debug.Log($"Applied parameter '{name}': {validValue.ToString(format, CultureInfo.InvariantCulture)}{suffix}.", this);
        }
        slider.RegisterValueChangedCallback(e => Set(e.newValue));
        slider.RegisterCallback<PointerUpEvent>(_ => LogAppliedValue());
        field.RegisterValueChangedCallback(e =>
        {
            if (float.TryParse(e.newValue, NumberStyles.Float, CultureInfo.InvariantCulture, out var v)
                && !float.IsNaN(v) && !float.IsInfinity(v) && v >= min && v <= max)
            {
                Set(v);
                LogAppliedValue();
            }
            else
                RestoreValidValue();
        });
        DoubleClickInput.Configure(field);
        field.RegisterCallback<FocusOutEvent>(_ =>
        {
            RestoreValidValue();
        });
        Set(start);
    }

    private static VisualElement Section(VisualElement parent, string title)
    {
        var s = Box(parent, "section");
        Text(s, title, "h2");
        return s;
    }

    private static Label Line(VisualElement parent, string name)
    {
        var row = Box(parent, "row");
        Text(row, name, "name");
        return Text(row, "", "value");
    }

    private static VisualElement Box(VisualElement parent, string cls)
    {
        var e = new VisualElement();
        e.AddToClassList(cls);
        parent.Add(e);
        return e;
    }

    private static Label Text(VisualElement parent, string text, string cls)
    {
        var l = new Label(text);
        l.AddToClassList(cls);
        parent.Add(l);
        return l;
    }

    private static Button Btn(VisualElement parent, string text, string cls, System.Action click)
    {
        var b = new Button(click) { text = text };
        b.AddToClassList(cls);
        b.focusable = false;
        parent.Add(b);
        return b;
    }

    public bool LaunchMode {get; private set;}
    public static bool LaunchModeActive { get; private set; }


}
