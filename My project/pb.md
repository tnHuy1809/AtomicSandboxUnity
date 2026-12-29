# Atomic Sandbox Unity — Project Brief

## Mục tiêu

Unity project có hai scene: sandbox hạt trong buồng 3D (`SampleScene`) và chế độ quan sát electron cloud/orbital cùng cấu trúc hạt nhân (`AtomReal`). Sandbox có mô phỏng Coulomb giữa particle, field visualization, photon wave/marker, panel tham số và tương tác camera.

## Cây thư mục hiện tại

```text
AtomicSandboxUnity/                         # Git repository
└── My project/                             # Unity project root
    ├── pb.md                               # Tài liệu này và snapshot C# scripts
    ├── formular.md                         # Công thức vật lý dạng LaTeX
    ├── Assets/
    │   ├── InputSystem_Actions.inputactions
    │   ├── Materials/ParticleMat.mat
    │   ├── Prefabs/particle.prefab
    │   ├── Resources/
    │   │   ├── atoms.json
    │   │   ├── ion.json                    # Ngưỡng ion hóa theo Z và điện tích ion trước khi mất electron
    │   │   ├── particles.json
    │   │   ├── color.json                  # Màu theo tên nguyên tố
    │   │   ├── avt/                         # Avatar hiển thị trên CreativeBar
    │   │   ├── Mesh/electron.png            # Texture mesh riêng
    │   │   └── Shader/                     # AtomDot.shader, AtomShell.shader, AtomParticleGlow.shader, AtomNucleonGlow.shader
    │   ├── Scenes/AtomReal.unity
    │   ├── Scenes/SampleScene.unity
    │   ├── Catalog/
    │   │   ├── AtomCatalog.cs
    │   │   ├── AtomColorCatalog.cs
    │   │   ├── IonizationCatalog.cs
    │   │   └── ParticleCatalog.cs
    │   ├── Scripts/
    │   │   ├── Core/UnitFormatter.cs
    │   │   ├── Model/Orbital.cs
    │   │   ├── Model/Particle.cs
    │   │   ├── View/Atom/AtomRealView.cs
    │   │   ├── View/Atom/AtomCloud.cs
    │   │   ├── View/Atom/AtomSceneSwitch.cs
    │   │   ├── View/Particle/DragDrop.cs
    │   │   ├── View/Particle/ParticleInspector.cs
    │   │   ├── View/Particle/ParticleLauncher.cs
    │   │   ├── View/Particle/ParticleSelector.cs
    │   │   ├── View/Particle/ParticleSimulation.cs
    │   │   ├── View/Particle/ParticleView.cs
    │   │   ├── View/BoxFieldView.cs
    │   │   ├── View/ChamberCamera.cs
    │   │   ├── View/ElectricFieldView.cs
    │   │   ├── View/PhotonSystem.cs
    │   │   ├── View/Photoionization.cs
│   │   ├── View/Radiation.cs
    │   │   └── View/SimulationChamber.cs
    │   ├── Settings/                        # URP và volume profiles
    │   ├── TutorialInfo/Scripts/
    │   │   ├── Readme.cs
    │   │   └── Editor/ReadmeEditor.cs
    │   ├── UI/
    │   │   ├── CreativeBar.cs
│   │   ├── EnergyChart.cs
    │   │   ├── CreativeBar.uss
    │   │   ├── ParametersPanel.cs
    │   │   └── ParametersPanel.uss
    │   └── UI Toolkit/                      # Panel settings/theme
    ├── Packages/manifest.json
    └── ProjectSettings/
```

## Vai trò chính của script

| File                                                                     | Vai trò hiện tại                                                                                                                                                                                                                                                |
| ------------------------------------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `Scripts/Model/Particle.cs`                                            | Dữ liệu particle, lực, vận tốc, vị trí, trail; bỏ cập nhật gia tốc nếu mass bằng 0.                                                                                                                                                                   |
| `Assets/Catalog/ParticleCatalog.cs`                                    | Đọc `Resources/particles.json`, tra particle theo ID hoặc nguyên tử theo `atomId`.                                                                                                                                                                        |
| `Assets/Catalog/AtomCatalog.cs`                                        | Đọc và cache danh sách nguyên tử từ `Resources/atoms.json`, gồm `protons` và `neutrons`.                                                                                                                                                            |
| `Assets/Catalog/AtomColorCatalog.cs`                                   | Đọc màu nguyên tố từ `Resources/color.json`.                                                                                                                                                                                                               |
| `Assets/Catalog/IonizationCatalog.cs`                                  | Đọc ngưỡng ion hóa từ `Resources/ion.json`, tra theo số proton Z và điện tích ion hiện tại q.                                                                                                                                                               |
| `Scripts/Model/Orbital.cs`                                             | Lấy mẫu phân phối vị trí electron cho orbital.                                                                                                                                                                                                               |
| `Scripts/View/Particle/ParticleSimulation.cs`                          | Coulomb, tích phân chuyển động, wall loss; neutrino không bị phản xạ ở thành.                                                                                                                                                                           |
| `Scripts/View/Radiation.cs`                                            | Ước lượng phát xạ hãm và bắt electron-proton; tạo hydrogen/photon và ghi năng lượng vào biểu đồ.                                                                                                                                                 |
| `Scripts/View/Particle/DragDrop.cs`                                    | Tạo/xóa/kéo particle từ slot UI động, cập nhật composition, chọn particle để launch; chuyển boson sang `PhotonSystem`.                                                                                                                               |
| `Scripts/View/Particle/ParticleView.cs`                                | Hiển thị particle, giữ kích thước tối thiểu theo pixel, vẽ trail và áp dụng mesh texture.                                                                                                                                                              |
| `Scripts/View/Particle/ParticleLauncher.cs`                            | Phóng particle đã chọn theo tia camera; dùng launch velocity từ panel, riêng neutrino dùng vận tốc 2000.                                                                                                                                                 |
| `Scripts/View/Particle/ParticleSelector.cs`                            | Hover/chọn/focus, kéo và xóa particle.                                                                                                                                                                                                                         |
| `Scripts/View/Particle/ParticleInspector.cs`                           | Thông tin particle đang focus.                                                                                                                                                                                                                                   |
| `Scripts/View/PhotonSystem.cs`                                         | Tính bước sóng photon từ `hc/E`, tô màu phổ gần đúng, vẽ gói sóng và cho photon di chuyển theo thời gian mô phỏng.                                                                                                                            |
| `Scripts/View/Photoionization.cs`                                      | Dùng `IonizationCatalog` để tra ngưỡng theo nguyên tố và điện tích hiện tại; photon đủ năng lượng làm tăng điện tích ion và tạo electron bật ra. |
| `Scripts/View/Atom/AtomRealView.cs`, `AtomCloud.cs`                  | Hai cách hiển thị electron cloud Monte Carlo; AtomRealView lấy mẫu electron theo orbital, hiển thị marker electron và proton/neutron cùng tàn ảnh; zoom di chuyển camera trong khoảng hữu hạn, AtomCloud gắn cloud vào nguyên tử trong sandbox. |
| `Scripts/View/Atom/AtomSceneSwitch.cs`                                 | Chuyển sang AtomReal khi bấm 1 trên nguyên tử được chọn; lưu hạt và camera để khôi phục sandbox khi quay lại.                                                                                                                                     |
| `Scripts/View/ChamberCamera.cs`                                        | Free camera/orbit; điều khiển camera không bị giới hạn trong chamber.                                                                                                                                                                                       |
| `Scripts/View/SimulationChamber.cs`                                    | Kích thước, scale, kiểm tra tia screen-bound và khung buồng.                                                                                                                                                                                                 |
| `Scripts/View/ElectricFieldView.cs`, `BoxFieldView.cs`               | Hai cách hiển thị đường sức/trường điện.                                                                                                                                                                                                                |
| `Assets/UI/CreativeBar.cs`, `EnergyChart.cs`, `ParametersPanel.cs` | Tab Atom đọc `atoms.json` và ghép `atomId` với particle definition; các UI còn lại hiển thị danh mục, biểu đồ năng lượng và tham số.                                                                                                        |
| `Assets/TutorialInfo/Scripts/Readme.cs`, `Editor/ReadmeEditor.cs`    | Scripts thông tin và custom Inspector mẫu đi kèm Unity.                                                                                                                                                                                                       |

## Dữ liệu ảnh

- JSON `image` trỏ avatar trong `Resources/avt` để CreativeBar hiển thị.
- JSON `meshImage` trỏ texture riêng trong `Resources/Mesh` để `ParticleView` áp lên mesh.
- Các đường dẫn là relative từ `Assets/Resources`, không gồm phần mở rộng.

## Thời gian, photon và giới hạn hiện tại

- Panel speed: `0.0005–25000 as/s`, nhập tối đa 5 chữ số thập phân. 1000 as/s tương ứng 1 fs simulation mỗi giây thực.
- Elapsed time và các bước mô phỏng dùng cùng giới hạn frame delta `1/30 s`; thời gian hiển thị tới 9 chữ số thập phân fs.
- Photon dùng `λ = hc/E` (`hc = 12398.42 eV·Å`); bước sóng vẽ nhân `waveScale` rồi clamp 0.5–50 Å. Tốc độ là `c = 2997.92458 Å/fs`; `outsideMargin` mặc định 10 Å.
- Quang ion hóa trong sandbox đọc ngưỡng từ `Resources/ion.json`, mỗi entry chứa Z, điện tích hiện tại q và năng lượng eV để bật electron kế tiếp. Dữ liệu hiện có gồm ngưỡng đầu cho Z=1–18 và ngưỡng tuần tự cho O+ đến O7+, Na+ và Mg+/Mg2+. Thiếu entry thì `IonizationCatalog` trả `PositiveInfinity`, nên ion đó chưa hấp thụ photon; giới hạn điện tích tối đa theo số electron là Z.
- Proton/neutron trong AtomReal được lấy mẫu lại từ phân bố gần đúng và để lại tàn ảnh dạng sphere; chưa mô phỏng lực hạt nhân/Coulomb hay động lực học. Electron được lấy mẫu theo orbital. Zoom camera giữ nguyên tọa độ hạt và khoảng cách giữa chúng; marker electron được hiển thị nhỏ để dễ nhận biết ở xa. Mô phỏng hợp hạch chưa được triển khai.
- ParticleSimulation trong SampleScene chỉ tính lực Coulomb giữa particle; chưa có lực từ, trường điện từ biến thiên theo thời gian, hoặc tương tác mạnh/yếu.
- Launch velocity UI hiện được `ParticleLauncher` dùng; panel còn có wall-loss 0–1 và Space pause/resume nếu không nhập text.

## Mở project

Trong Unity Hub, mở `E:\ExtendProject\AtomicSandboxUnity\My project` — thư mục chứa `Assets`, `Packages` và `ProjectSettings`.

## Snapshot toàn bộ C# scripts

Các khối sau được đồng bộ trực tiếp từ tất cả **29 file .cs** đang có dưới Assets, gồm Scripts, UI và TutorialInfo.
Chỉnh sửa file nguồn rồi làm mới snapshot này.


### `Assets/Catalog/AtomCatalog.cs`

```csharp
using System;
using UnityEngine;

[Serializable]
public class OrbitalDef
{
    public int n, l, m, count;
    public float zeff;
}

[Serializable]
public class AtomDef
{
    public string id;
    public float nucleusDiameter;
    public OrbitalDef[] orbitals;

    public float radius;

    public string symbol, image;
    public float mass, charge;
    public int protons, neutrons, outerElectrons;
}

public static class AtomCatalog
{
    [Serializable] class List { public AtomDef[] atoms; }
    static AtomDef[] all;

    public static AtomDef[] All()
    {
        all ??= JsonUtility.FromJson<List>(Resources.Load<TextAsset>("atoms").text).atoms;
        return all;
    }

    public static AtomDef Find(string id) => Array.Find(All(), a => a.id == id);
}
```

### `Assets/Catalog/AtomColorCatalog.cs`

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AtomColorEntry
{
    public string id;
    public string hex;
}

[Serializable]
public class AtomColorFile
{
    public AtomColorEntry[] colors;
}

public static class AtomColorCatalog
{
    static Dictionary<string, Color> colors;

    public static Color Get(string elementId)
    {
        Load();

        if (colors.TryGetValue(elementId, out Color color))
            return color;

        Debug.LogWarning($"No color mapping found for atom '{elementId}'. Using fallback color.");
        return new Color(0.2f, 0.75f, 1f);
    }

    static void Load()
    {
        if (colors != null) return;

        colors = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase);
        TextAsset file = Resources.Load<TextAsset>("color");
        if (file == null)
        {
            Debug.LogError("Missing Resources/color.json.");
            return;
        }

        AtomColorFile data = JsonUtility.FromJson<AtomColorFile>(file.text);
        if (data?.colors == null) return;

        foreach (AtomColorEntry entry in data.colors)
        {
            if (string.IsNullOrWhiteSpace(entry.id) ||
                !ColorUtility.TryParseHtmlString(entry.hex, out Color parsed))
            {
                Debug.LogWarning($"Invalid atom color mapping for '{entry.id}'.");
                continue;
            }

            colors[entry.id] = parsed;
        }
    }
}
```

### `Assets/Catalog/IonizationCatalog.cs`

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class IonizationEntry
{
    public int z;
    public int charge;
    public float energyEv;
}

public static class IonizationCatalog
{
    [Serializable]
    class IonizationList
    {
        public string energyUnit;
        public string chargeMeaning;
        public string sourceNote;
        public IonizationEntry[] entries;
    }

    static Dictionary<(int z, int charge), float> energies;

    public static int MaxIonCharge(int z) => Mathf.Max(0, z);

    /// Returns the energy needed to change charge q to q+1, or positive infinity when no entry exists.
    public static float IonizationEnergy(int z, int q)
    {
        if (z < 1 || q < 0 || q >= MaxIonCharge(z)) return float.PositiveInfinity;
        Load();
        return energies.TryGetValue((z, q), out float energy)
            ? energy
            : float.PositiveInfinity;
    }

    static void Load()
    {
        if (energies != null) return;

        energies = new Dictionary<(int z, int charge), float>();
        TextAsset file = Resources.Load<TextAsset>("ion");
        if (!file)
        {
            Debug.LogError("Ionization data file 'Resources/ion.json' was not found.");
            return;
        }

        IonizationList data = JsonUtility.FromJson<IonizationList>(file.text);
        if (data?.entries == null)
        {
            Debug.LogError("Ionization data file has no 'entries' array.");
            return;
        }

        foreach (IonizationEntry entry in data.entries)
        {
            if (entry == null || entry.z < 1 || entry.charge < 0 || entry.energyEv <= 0f)
            {
                Debug.LogWarning("Ignored an invalid ionization data entry.");
                continue;
            }

            var key = (entry.z, entry.charge);
            if (energies.ContainsKey(key))
                Debug.LogWarning($"Duplicate ionization data entry for Z={entry.z}, charge={entry.charge}; keeping the first value.");
            else
                energies.Add(key, entry.energyEv);
        }

        Debug.Log($"Loaded {energies.Count} ionization threshold(s) from Resources/ion.json.");
    }
}
```

### `Assets/Catalog/ParticleCatalog.cs`

```csharp
using System;
using UnityEngine;

[Serializable]
public class ParticleDef
{
    public string id, label, image, meshImage, family;
    public float mass, charge, displayDiameter, chargeRadiusFm;
    public float spin, magneticMoment, lifetime;
    public int leptonNumber, baryonNumber;
    public float energyEv;   // chỉ dùng cho photon
    public float radius;
    public string atomId;
}

public static class ParticleCatalog
{
    [Serializable] class List { public ParticleDef[] particles; }
    static ParticleDef[] all;

    public static ParticleDef Find(string id)
    {
        all ??= JsonUtility.FromJson<List>(Resources.Load<TextAsset>("particles").text).particles;
        var def = Array.Find(all, p => p.id == id);
        if (def != null) return def;

        var atom = AtomCatalog.Find(id);   // nguyên tử lấy thẳng từ atoms.json
        if (atom == null) return null;
        return new ParticleDef
        {
            id = atom.id, atomId = atom.id, label = atom.id, image = atom.image,
            family = "atom", mass = atom.mass, charge = atom.charge,
            displayDiameter = 2f * atom.radius
        };
    }
}
```

### `Assets/Scripts/Core/UnitFormatter.cs`

```csharp
using System;
using System.Globalization;

namespace Automica.Core
{
    /// Quy ước: 1 đơn vị trong lõi mô phỏng = 1 Å.
    public static class UnitFormatter
    {
        public const double FmPerAngstrom = 1e5;

        public static string Length(double angstrom)
        {
            double a = Math.Abs(angstrom);
            var c = CultureInfo.InvariantCulture;
            if (a == 0) return "0 Å";
            if (a < 0.01) return (angstrom * FmPerAngstrom).ToString("0.##", c) + " fm";
            if (a < 10) return angstrom.ToString("0.###", c) + " Å";
            return (angstrom / 10).ToString("0.##", c) + " nm";
        }
    }
}
```

### `Assets/Scripts/Model/Nucleus.cs`

```csharp
using UnityEngine;

/// Mô hình cổ điển MINH HOẠ (không phải lời giải cơ học lượng tử).
/// Đơn vị: fm, MeV, thời gian fm/c (c = 1).
public class Nucleus
{
    const float M = 938.9f;          // MeV, khối lượng nucleon
    const float HbarC = 197.327f;    // MeV·fm
    const float Coulomb = 1.44f;     // MeV·fm
    const float Gamma = 0.05f;       // 1/(fm/c)
    const float ZeroPoint = 20f;     // MeV, nhiễu giả lập chuyển động lượng tử
    const float MaxDt = 0.5f;        // fm/c
    const float MinR = 0.3f;         // fm

    public readonly Vector3[] Position;
    readonly Vector3[] velocity, force;
    readonly int protons;
    readonly float well;             // MeV/fm², độ cứng trường trung bình
    readonly float pairScale;

    public Nucleus(int z, int a)
    {
        protons = z;
        Position = new Vector3[a];
        velocity = new Vector3[a];
        force = new Vector3[a];

        float w = 41f * Mathf.Pow(a, -1f / 3f) / HbarC;     // ħω = 41·A^(-1/3) MeV
        well = M * w * w;
        pairScale = 0.15f * Mathf.Min(1f, 12f / a);

        float spread = 1.4f * Mathf.Pow(a / 12f, 1f / 3f);
        for (int i = 0; i < a; i++) Position[i] = Gaussian() * spread;

        // Nới lỏng ban đầu: tránh hai hạt sinh ra chồng lên nhau rồi nổ tung
        for (int step = 0; step < 600; step++)
        {
            ComputeForces();
            for (int i = 0; i < a; i++)
                Position[i] += Vector3.ClampMagnitude(force[i] * 0.002f, 0.05f);
        }
        ComputeForces();
    }

    public void Advance(float time) // fm/c
    {
        if (time <= 0f || Position.Length < 2) return;
        int steps = Mathf.CeilToInt(time / MaxDt);
        float dt = time / steps;
        float keep = Mathf.Exp(-Gamma * dt);
        float kick = Mathf.Sqrt(ZeroPoint / M * (1f - keep * keep));

        for (int s = 0; s < steps; s++)
        {
            for (int i = 0; i < Position.Length; i++)
            {
                velocity[i] += force[i] * (0.5f * dt / M);
                Position[i] += velocity[i] * (0.5f * dt);
                velocity[i] = velocity[i] * keep + Gaussian() * kick;
                Position[i] += velocity[i] * (0.5f * dt);
            }
            ComputeForces();
            for (int i = 0; i < Position.Length; i++)
                velocity[i] += force[i] * (0.5f * dt / M);
        }
    }

    void ComputeForces()
    {
        int a = Position.Length;
        Vector3 center = Vector3.zero;
        foreach (var p in Position) center += p;
        center /= a;

        for (int i = 0; i < a; i++)
        {
            Position[i] -= center;                 // giữ khối tâm ở gốc
            force[i] = -well * Position[i];        // trường trung bình
        }

        for (int i = 0; i < a; i++)
            for (int j = i + 1; j < a; j++)
            {
                Vector3 d = Position[i] - Position[j];
                float r = Mathf.Max(d.magnitude, MinR);

                // Malfliet–Tjon: lõi đẩy tầm ngắn + hút tầm trung (F = -dV/dr)
                float rep = 1438.72f * Mathf.Exp(-3.11f * r) / r;
                float att = 570.4f * Mathf.Exp(-1.55f * r) / r;
                float f = pairScale * (rep * (3.11f + 1f / r) - att * (1.55f + 1f / r));

                if (i < protons && j < protons) f += Coulomb / (r * r);

                Vector3 v = d * (f / r);
                force[i] += v;
                force[j] -= v;
            }
    }

    static Vector3 Gaussian() => new(Normal(), Normal(), Normal());

    static float Normal() =>
        Mathf.Sqrt(-2f * Mathf.Log(1f - Random.value * 0.999999f))
        * Mathf.Cos(2f * Mathf.PI * Random.value);
}
```

### `Assets/Scripts/Model/Orbital.cs`

```csharp
using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Orbital
{
    const int N = 2048;
    const double A0 = 0.529177; // Å

    readonly int n, l, m, am;
    readonly double a, rMax;
    readonly double[] radial, polar;

    public Orbital(int n, int l, int m, double z = 1)
    {
        if (n < 1 || l < 0 || l >= n || Math.Abs(m) > l)
            throw new ArgumentException("Cần n ≥ 1, 0 ≤ l < n, |m| ≤ l");
        this.n = n; this.l = l; this.m = m; am = Math.Abs(m);
        a = A0 / z;
        rMax = a * (2 * n * n + 10 * n);
        radial = Cdf(0, rMax, r => { double v = r * R(r); return v * v; });
        polar = Cdf(-1, 1, x => { double v = P(x); return v * v; });
    }

    public Vector3 Sample(out bool positive)
    {
        double r = Invert(radial, 0, rMax);
        double x = Invert(polar, -1, 1);

        float phi;
        double t;
        do
        {
            phi = Random.value * 2f * Mathf.PI;
            t = m > 0 ? Math.Cos(am * phi) : m < 0 ? Math.Sin(am * phi) : 1;
        } while (Random.value > t * t);

        positive = R(r) * P(x) * t >= 0; // dấu của ψ
        float s = (float)Math.Sqrt(Math.Max(0, 1 - x * x));
        // trục z trong vật lý = trục y của Unity
        return (float)r * new Vector3(s * Mathf.Cos(phi), (float)x, s * Mathf.Sin(phi));
    }

    double R(double r)
    {
        double rho = 2 * r / (n * a);
        int k = n - l - 1, alpha = 2 * l + 1;
        double prev = 1, cur = k == 0 ? 1 : 1 + alpha - rho;
        for (int i = 1; i < k; i++)
            (prev, cur) = (cur, ((2 * i + 1 + alpha - rho) * cur - (i + alpha) * prev) / (i + 1));
        return Math.Pow(rho, l) * Math.Exp(-rho / 2) * cur;
    }

    double P(double x)
    {
        double pmm = 1, s = Math.Sqrt(Math.Max(0, 1 - x * x));
        for (int i = 1; i <= am; i++) pmm *= -(2 * i - 1) * s;
        if (l == am) return pmm;
        double prev = pmm, cur = x * (2 * am + 1) * pmm;
        for (int i = am + 2; i <= l; i++)
            (prev, cur) = (cur, (x * (2 * i - 1) * cur - (i + am - 1) * prev) / (i - am));
        return cur;
    }

    static double[] Cdf(double min, double max, Func<double, double> density)
    {
        var c = new double[N + 1];
        double h = (max - min) / N;
        for (int i = 0; i < N; i++) c[i + 1] = c[i] + density(min + (i + 0.5) * h);
        return c;
    }

    static double Invert(double[] c, double min, double max)
    {
        double u = Random.value * c[N];
        int i = Array.BinarySearch(c, u);
        if (i < 0) i = ~i;
        i = Mathf.Clamp(i, 1, N);
        double f = c[i] > c[i - 1] ? (u - c[i - 1]) / (c[i] - c[i - 1]) : 0;
        return min + (i - 1 + f) * (max - min) / N;
    }

    public double PeakRadius()
    {
        double best = 0, peak = 0;
        for (int i = 1; i <= N; i++)
        {
            double r = rMax * i / N, v = r * R(r);
            if (v * v > best) { best = v * v; peak = r; }
        }
        return peak;
    }
}
```

### `Assets/Scripts/Model/Particle.cs`

```csharp
using UnityEngine;
using System.Collections.Generic;

public class Particle
{
    public const float DefaultCharge = -1f;        // e
    public const float DefaultMass = 0.00054858f;  // u
    public const float DefaultDiameter = 0.1f;     // Å, kích thước quy ước

    public float Charge { get; set; } = DefaultCharge;
    public float Mass { get; set; } = DefaultMass;
    public float Diameter { get; set; } = DefaultDiameter;
    public string Id { get; set; } = "particle";
    public string DisplayName { get; set; } = "Particle";
    // Đường dẫn texture mesh trong Resources, ví dụ: "Mesh/electron".
    public string MeshImagePath { get; set; }

    public Vector3 Position;   // Å
    public Vector3 Velocity;   // Å/fs
    public Vector3 Force;      // u·Å/fs²

    public readonly List<Vector3> Trail = new();
    const float TrailSpacing = 0.1f;   // Å giữa hai điểm
    const int TrailLength = 500;       // số điểm tối đa
    public int N, L, M;   // dùng cho H

    public int SpinZ;                      // hạt tự do
    public int ElectronSpin, ProtonSpin;   // dùng cho H

    public static int RandomSpin() => Random.value < 0.5f ? 1 : -1;


    public void AddForce(Vector3 f) => Force += f;

    public void Step(float dt)   // dt tính bằng fs
    {
        // Hạt không khối lượng (ví dụ photon) không dùng tích phân gia tốc F/m.
        // Giữ vận tốc khởi tạo và chỉ tiến vị trí theo vận tốc đó.
        if (Mass > 0f)
            Velocity += Force / Mass * dt;
        Position += Velocity * dt;
        Force = Vector3.zero;
        Record();
    }

    // Particle.cs: thay Step bằng hai hàm
    public void Drift(float dt) => Position += Velocity * dt;

    public void Kick(float dt)
    {
        if (Mass > 0f) Velocity += Force / Mass * dt;
        Force = Vector3.zero;
    }

    public void Record()
    {
        if (Trail.Count > 0 &&
            (Position - Trail[^1]).sqrMagnitude < TrailSpacing * TrailSpacing) return;
        Trail.Add(Position);
        if (Trail.Count > TrailLength) Trail.RemoveAt(0);
    }
}
```

### `Assets/Scripts/View/Atom/AtomCloud.cs`

```csharp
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
```

### `Assets/Scripts/View/Atom/AtomRealView.cs`

```csharp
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
    Nucleus nucleus;
    [SerializeField] float fmPerSecond = 20f; // fm/c mỗi giây thực
    int ionCharge;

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

        ionCharge = Mathf.Max(0, Mathf.RoundToInt(AtomSceneSwitch.AtomCharge));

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
        for (int i = 0; i < ionCharge && electrons.Count > 0; i++)
        {
            electrons.RemoveAt(electrons.Count - 1);
            orbitalOf.RemoveAt(orbitalOf.Count - 1);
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
        pending = 0f;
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
```

### `Assets/Scripts/View/Atom/AtomSceneSwitch.cs`

```csharp
using System.Collections.Generic;
using Automica.View;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// Gắn vào một GameObject trong SampleScene.
public class AtomSceneSwitch : MonoBehaviour
{
    const string Sandbox = "SampleScene";
    const string AtomScene = "AtomReal";

    [SerializeField] DragDrop particles;
    [SerializeField] ParticleSelector selector;

    /// Nguyên tử được chọn, AtomRealView đọc giá trị này.
    public static string AtomId { get; private set; }
    public static float AtomCharge { get; private set; }

    // Lưu tạm các hạt khi rời sandbox
    static readonly List<(string id, Vector3 position, Vector3 velocity, float charge, int n, int l, int m)> saved = new();

    void Start()
    {
        foreach (var s in saved)
        {
            if (ParticleCatalog.Find(s.id) == null) continue;
            particles.Spawn(s.id, s.position, s.velocity, s.charge);
            var p = particles.Particles[^1];
            p.N = s.n; p.L = s.l; p.M = s.m;
        }
        saved.Clear();
    }

    void Update()
    {
        var keys = Keyboard.current;
        if (keys == null) return;
        if (!keys.digit1Key.wasPressedThisFrame && !keys.numpad1Key.wasPressedThisFrame) return;

        ParticleView view = selector ? selector.Selected : null;
        string atomId = view ? ParticleCatalog.Find(view.Model.Id)?.atomId : null;
        Debug.Log($"Phím 1: typing={ParametersPanel.Typing}, selected={(view ? view.Model.Id : "null")}, atomId={atomId}");

        if (ParametersPanel.Typing || string.IsNullOrEmpty(atomId)) return;

        AtomId = atomId;
        AtomCharge = view.Model.Charge;
        saved.Clear();
        foreach (var p in particles.Particles)
            saved.Add((p.Id, p.Position, p.Velocity, p.Charge, p.N, p.L, p.M));

        var chamberCamera = FindFirstObjectByType<ChamberCamera>();
        if (chamberCamera) chamberCamera.SavePose();
        else Debug.LogWarning("Could not save the sandbox camera pose before loading AtomReal.", this);

        SceneManager.LoadScene(AtomScene);
    }

    public static void Back() => SceneManager.LoadScene(Sandbox);
}
```

### `Assets/Scripts/View/BoxFieldView.cs`

```csharp
using System.Collections.Generic;
using Automica.View;
using UnityEngine;
using UnityEngine.Rendering;

/// Vẽ điện trường tổng hợp trên khắp buồng bằng các đoạn đường sức ngắn.
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class BoxFieldView : MonoBehaviour
{
    [SerializeField] DragDrop particles;
    [SerializeField] SimulationChamber chamber;
    [SerializeField] Vector3Int resolution = new(12, 12, 12); // đặt Y = 1 để xem lát cắt
    [SerializeField, Range(2, 20)] int segments = 8;
    [SerializeField, Range(0.2f, 1f)] float lengthRatio = 0.7f; // so với khoảng cách ô

    readonly List<Vector3> vertices = new();
    readonly List<Color> colors = new();
    readonly List<int> indices = new();
    Mesh mesh;
    MeshRenderer meshRenderer;

    void Awake()
    {
        mesh = new Mesh { indexFormat = IndexFormat.UInt32 };
        mesh.MarkDynamic();
        GetComponent<MeshFilter>().sharedMesh = mesh;
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.material = new Material(Shader.Find("Sprites/Default"));
        meshRenderer.enabled = false;
    }

    public void SetVisible(bool on) => meshRenderer.enabled = on;

    void LateUpdate()
    {
        if (!meshRenderer.enabled) return;

        vertices.Clear();
        colors.Clear();
        indices.Clear();

        Vector3 size = chamber.Size;
        Vector3 corner = chamber.transform.position - size * 0.5f;
        var cell = new Vector3(size.x / resolution.x, size.y / resolution.y, size.z / resolution.z);
        float spacing = Mathf.Min(cell.x, cell.z);
        float step = spacing * lengthRatio / segments;

        for (int x = 0; x < resolution.x; x++)
            for (int y = 0; y < resolution.y; y++)
                for (int z = 0; z < resolution.z; z++)
                    Trace(corner + Vector3.Scale(cell, new Vector3(x + 0.5f, y + 0.5f, z + 0.5f)), step);

        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetColors(colors);
        mesh.SetIndices(indices, MeshTopology.Lines, 0);
    }

    void Trace(Vector3 p, float step)
    {
        for (int i = 0; i < segments; i++)
        {
            Vector3 field = Field(p, out float potential);
            float strength = field.magnitude;
            if (strength < 1e-8f) return;

            Vector3 next = p + field * (step / strength);
            // thang log vì cường độ chênh nhau nhiều bậc
            float alpha = Mathf.Lerp(0.08f, 1f, Mathf.InverseLerp(-4f, -0.5f, Mathf.Log10(strength)));
            Color color = potential > 0f ? new Color(1f, 0.4f, 0.3f) : new Color(0.3f, 0.6f, 1f);

            Add(p, color, alpha * (i + 0.3f) / segments);        // đậm dần theo chiều trường
            Add(next, color, alpha * (i + 1.3f) / segments);
            p = next;
        }
    }

    void Add(Vector3 world, Color color, float alpha)
    {
        color.a = Mathf.Clamp01(alpha);
        indices.Add(vertices.Count);
        vertices.Add(transform.InverseTransformPoint(world));
        colors.Add(color);
    }

    Vector3 Field(Vector3 p, out float potential)
    {
        Vector3 field = Vector3.zero;
        potential = 0f;
        foreach (var c in particles.Particles)
        {
            if (c.Charge == 0f) continue;
            Vector3 r = p - c.Position;
            float d = Mathf.Max(r.magnitude, 0.2f);
            field += r * (c.Charge / (d * d * d));
            potential += c.Charge / d;
        }
        return field;
    }
}
```

### `Assets/Scripts/View/ChamberCamera.cs`

```csharp
using UnityEngine;
using UnityEngine.InputSystem;

namespace Automica.View
{
    public class ChamberCamera : MonoBehaviour
    {
        [SerializeField] SimulationChamber chamber;
        [SerializeField] float lookSpeed = 0.15f;
        [SerializeField] float moveSpeed = 0.5f;        // phần cạnh khối mỗi giây
        [SerializeField] float zoomStep = 0.08f;        // phần cạnh khối mỗi nấc cuộn
        [SerializeField] float maxDistanceRatio = 3f;   // giới hạn xa tính từ tâm
        [SerializeField] float focusDistance = 5f;      // Å, khoảng cách khi mới focus
        [SerializeField] float focusSmoothTime = 0.25f; // giây

        float yaw, pitch;
        Vector3 offset, offsetVelocity;

        public void FocusOn(Transform target)
        {
            Target = target;
            distance = Vector3.Distance(transform.position, target.position);
            offset = transform.position + transform.forward * distance - target.position;
            wantedDistance = focusDistance;
            offsetVelocity = Vector3.zero;
            distanceVelocity = 0f;
        }
        float distance, wantedDistance, distanceVelocity;
        bool orbiting;

        /// Hạt đang được khóa làm tâm xoay, null = bay tự do.
        public Transform Target { get; private set; }


        public void Unfocus() => Target = null;

        void Orbit(Mouse mouse, Keyboard keys)
        {
            bool leave = keys.escapeKey.isPressed || keys.wKey.isPressed || keys.aKey.isPressed
                || keys.sKey.isPressed || keys.dKey.isPressed
                || keys.xKey.isPressed || keys.eKey.isPressed || keys.qKey.isPressed;
            if (leave) { Unfocus(); return; }

            Vector2 pointer = mouse.position.ReadValue();
            bool overUI = IsOverUI(pointer);
            if (!overUI)
            {
                if (orbiting)
                {
                    Vector2 d = mouse.delta.ReadValue();
                    yaw += d.x * lookSpeed;
                    pitch = Mathf.Clamp(pitch - d.y * lookSpeed, -89f, 89f);
                }
                if (!orbiting)
                {
                    float scroll = mouse.scroll.ReadValue().y;
                    if (scroll != 0f)
                        wantedDistance = Mathf.Clamp(
                            wantedDistance * (scroll > 0f ? 0.85f : 1.18f), 0.5f, 50f);
                }
            }

            offset = Vector3.SmoothDamp(offset, Vector3.zero, ref offsetVelocity, focusSmoothTime);
            Vector3 pivot = Target.position + offset;
            distance = Mathf.SmoothDamp(distance, wantedDistance, ref distanceVelocity, focusSmoothTime);
            var rot = Quaternion.Euler(pitch, yaw, 0f);
            transform.SetPositionAndRotation(pivot - rot * Vector3.forward * distance, rot);
        }

        static (Vector3 position, float yaw, float pitch)? savedPose;

        public void SavePose() => savedPose = (transform.position, yaw, pitch);

        void Start()
        {
            if (savedPose is { } pose)
            {
                yaw = pose.yaw;
                pitch = pose.pitch;
                transform.SetPositionAndRotation(pose.position, Quaternion.Euler(pitch, yaw, 0f));
                savedPose = null;
                return;
            }
            transform.position = chamber.transform.position
                + new Vector3(0f, 0f, -chamber.MaxSide * 2f);
            transform.rotation = Quaternion.identity;
        }

        void LateUpdate()
        {
            var mouse = Mouse.current;
            var keys = Keyboard.current;
            if (mouse == null || keys == null) return;

            if (keys.enterKey.wasPressedThisFrame || keys.escapeKey.wasPressedThisFrame)
                BlurUIFocus();

            Vector2 pointer = mouse.position.ReadValue();
            if ((mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame)
            && !IsOverUI(pointer))
            BlurUIFocus();
            UpdateOrbitState(mouse, pointer);

            // Đang khóa vào hạt (hạt bị xóa thì tự thoát)
            if (Target != null)
            {
                Orbit(mouse, keys);
                return;
            }

            bool overUI = IsOverUI(pointer);
            if (overUI || ParametersPanel.Typing)
                return;

            if (orbiting)
            {
                Vector2 d = mouse.delta.ReadValue();
                yaw += d.x * lookSpeed;
                pitch = Mathf.Clamp(pitch - d.y * lookSpeed, -89f, 89f);
            }

            var rot = Quaternion.Euler(pitch, yaw, 0f);

            float side = chamber.MaxSide;
            var input = new Vector3(
                Axis(keys.dKey.isPressed, keys.aKey.isPressed),
                0f,
                Axis(keys.wKey.isPressed, keys.sKey.isPressed));
            float boost = keys.leftShiftKey.isPressed ? 3f : 1f;
            Vector3 move = rot * input.normalized * (side * moveSpeed * boost * Time.deltaTime);

            // E bay lên, X/Q bay xuống theo trục đứng của thế giới.
            float vertical = Axis(keys.eKey.isPressed,
                                  keys.xKey.isPressed || keys.qKey.isPressed);
            move += Vector3.up * (vertical * side * moveSpeed * boost * Time.deltaTime);

            float scroll = mouse.scroll.ReadValue().y;
            if (scroll != 0)
                move += rot * Vector3.forward * (Mathf.Sign(scroll) * side * zoomStep);

            // Không cho đi quá xa khối
            Vector3 center = chamber.transform.position;
            Vector3 offset = transform.position + move - center;
            offset = Vector3.ClampMagnitude(offset, side * maxDistanceRatio);
            Vector3 position = center + offset;

            transform.SetPositionAndRotation(position, rot);
        }

        static float Axis(bool positive, bool negative) =>
            (positive ? 1f : 0f) - (negative ? 1f : 0f);

        void UpdateOrbitState(Mouse mouse, Vector2 pointer)
        {
            if (mouse.rightButton.wasPressedThisFrame)
            {
                bool overUI = IsOverUI(pointer);
                orbiting = !overUI;
                if (orbiting) BlurUIFocus();
            }

            if (!mouse.rightButton.isPressed)
                orbiting = false;
        }

        static bool IsOverUI(Vector2 screenPosition) =>
            ParametersPanel.PointerOver
            || CreativeBar.PointerOver || ParticleInspector.PointerOver
            || ParametersPanel.IsPointerOverUI(screenPosition)
            || CreativeBar.IsPointerOverUI(screenPosition);

        static void BlurUIFocus()
        {
            ParametersPanel.BlurFocusedInput();
            CreativeBar.BlurFocusedInput();
        }
    }
}
```

### `Assets/Scripts/View/DragDrop.cs`

```csharp
using System;
using System.Collections.Generic;
using Automica.View;
using UnityEngine;
using UnityEngine.UIElements;
using System.Linq;

public class DragDrop : MonoBehaviour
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
    VisualElement activeSlot;
    ParticleView ghost;

    void Start()   // chạy sau khi UI đã dựng trong OnEnable
    {
        if (!document || !parameters || !chamber)
        {
            Debug.LogError("DragDrop cần UIDocument, ParametersPanel và SimulationChamber.", this);
            enabled = false;
            return;
        }

        var root = document.rootVisualElement;
        root.RegisterCallback<PointerDownEvent>(OnRootDown, TrickleDown.TrickleDown);

        parameters.ResetClicked += Clear;
        parameters.GridPlanesChanged += ApplyGridPlanes;
        if (chamber) parameters.ChamberScaleChanged += chamber.SetScale;
        if (chamber) chamber.SetGridPlanes(true, true, true);
        fieldView.Source = () => Particles.Select(p => (p.Position, p.Charge));
    }

    void OnRootDown(PointerDownEvent e)
    {
        var element = e.target as VisualElement;
        while (element != null && element != document.rootVisualElement)
        {
            if (!string.IsNullOrEmpty(element.name)
                && element.name.EndsWith("-slot", StringComparison.Ordinal))
            {
                OnDown(element, e);
                return;
            }
            element = element.parent;
        }
    }

    void OnDestroy()
    {
        if (!parameters) return;
        parameters.ResetClicked -= Clear;
        parameters.GridPlanesChanged -= ApplyGridPlanes;
        if (chamber) parameters.ChamberScaleChanged -= chamber.SetScale;
    }

    void ApplyGridPlanes(bool xy, bool xz, bool yz)
    {
        if (chamber) chamber.SetGridPlanes(xy, xz, yz);
    }

    void OnDown(VisualElement source, PointerDownEvent e)
    {
        Debug.Log($"Down {source.name}, launch={parameters.LaunchMode}, ghost={ghost}");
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
            Debug.LogError("DragDrop chưa được gán ParticleView prefab.", this);
            return;
        }

        activeSlot = source;
        activeSlot.RegisterCallback<PointerMoveEvent>(OnMove);
        activeSlot.RegisterCallback<PointerUpEvent>(OnUp);
        activeSlot.RegisterCallback<PointerCaptureOutEvent>(OnCaptureOut);
        activeSlot.CapturePointer(e.pointerId);
        ghost = Instantiate(prefab, WorldPoint(e.position), Quaternion.identity);
    }

    void OnMove(PointerMoveEvent e)
    {
        if (ghost) ghost.transform.position = WorldPoint(e.position);
    }

    void OnUp(PointerUpEvent e)
    {
        Debug.Log($"Up ghost={ghost}, pick={activeSlot?.panel.Pick(e.position)}");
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
            if (id == "electron" || id == "proton" || id == "neutron")
            particle.SpinZ = Particle.RandomSpin();
            Particles.Add(particle);
            views.Add(ghost);
            Debug.Log($"Created particle '{particle.Id}' at {particle.Position}.", this);
            ghost = null;
            UpdateComposition();
        }
        var slot = activeSlot;
        Cancel();
        slot.ReleasePointer(e.pointerId);
    }

    void OnCaptureOut(PointerCaptureOutEvent e) => Cancel();

    void Cancel()
    {
        if (ghost) Destroy(ghost.gameObject);
        ghost = null;
        if (activeSlot == null) return;

        activeSlot.UnregisterCallback<PointerMoveEvent>(OnMove);
        activeSlot.UnregisterCallback<PointerUpEvent>(OnUp);
        activeSlot.UnregisterCallback<PointerCaptureOutEvent>(OnCaptureOut);
        activeSlot = null;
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

        Vector3 center = chamber.transform.position;
        // Keep placement in 3D along the pointer ray, close to the camera.
        float distanceToChamber = Vector3.Distance(cam.transform.position, center);
        float placementDistance = Mathf.Max(cam.nearClipPlane + 0.1f, distanceToChamber * 0.9f);
        Vector3 pos = ray.GetPoint(placementDistance);

        Vector3 half = chamber.Size * 0.5f;
        return Vector3.Max(center - half, Vector3.Min(center + half, pos));
    }

    public void Move(ParticleView view, Vector3 position)
    {
        Vector3 center = chamber.transform.position;
        Vector3 half = chamber.Size * 0.5f;
        float radius = view.Model != null ? Mathf.Max(0f, view.Model.Diameter * 0.5f) : 0f;
        Vector3 centerLimit = Vector3.Max(Vector3.zero, half - Vector3.one * radius);
        position = Vector3.Max(center - centerLimit, Vector3.Min(center + centerLimit, position));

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
        int p = 0, n = 0, e = 0;
        foreach (var x in Particles)
        {
            var atom = AtomCatalog.Find(x.Id);
            if (atom != null)
            {
                p += atom.protons;
                n += atom.neutrons;
                e += atom.protons - Mathf.RoundToInt(x.Charge);
            }
            else if (x.Id == "proton") p++;
            else if (x.Id == "neutron") n++;
            else if (x.Id == "electron") e++;
        }
        int q = Mathf.RoundToInt(Particles.Sum(x => x.Charge));
        parameters.SetComposition(Particles.Count, p, n, e, q);
    }

    public void Spawn(string id, Vector3 position, Vector3 velocity, float? chargeOverride = null)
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
            Mass = def.mass, Charge = chargeOverride ?? def.charge, Diameter = def.displayDiameter,
            MeshImagePath = def.meshImage,
            Position = position, Velocity = velocity
        };
        var view = Instantiate(prefab, position, Quaternion.identity);
        view.Bind(particle);
        if (id == "electron" || id == "proton" || id == "neutron")
        particle.SpinZ = Particle.RandomSpin();
        Particles.Add(particle);
        views.Add(view);
        Debug.Log($"Created particle '{particle.Id}' at {particle.Position} with velocity {particle.Velocity}.", this);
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
        var definition = ParticleCatalog.Find("hydrogen");
        float mass = definition != null ? definition.mass : p.Mass + e.Mass;
        var h = new Particle
        {
            Id = definition?.id ?? "hydrogen",
            DisplayName = definition?.label ?? "Hydrogen",
            Mass = mass,
            Charge = definition?.charge ?? 0f,
            Diameter = definition?.displayDiameter ?? 1.06f,
            MeshImagePath = definition?.meshImage,
            ElectronSpin = e.SpinZ,
            ProtonSpin = p.SpinZ,
            Position = (p.Position * p.Mass + e.Position * e.Mass) / mass,
            Velocity = (p.Velocity * p.Mass + e.Velocity * e.Mass) / mass
        };
        Remove(views.Find(v => v.Model == p));
        Remove(views.Find(v => v.Model == e));
        var view = Instantiate(prefab, h.Position, Quaternion.identity);
        view.Bind(h);

        Particles.Add(h);
        views.Add(view);
        UpdateComposition();
        Debug.Log($"Created particle '{h.Id}' by combining an electron and a proton at {h.Position}.", this);
        return h;
    }
}
```

### `Assets/Scripts/View/ElectricFieldView.cs`

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;

/// Vẽ đường sức điện trường (cổ điển, Coulomb) của các hạt mang điện.
public class ElectricFieldView : MonoBehaviour
{
    // Gán từ bên ngoài: trả về vị trí (unit) và điện tích (e) của mọi hạt.
    public Func<IEnumerable<(Vector3 pos, float charge)>> Source;

    [SerializeField] int linesPerCharge = 48;
    [SerializeField] int maxSteps = 120;
    [SerializeField] float maxRadius = 5f;       // đường sức dài tới đâu quanh hạt gốc
    [SerializeField] float seedRadius = 0.1f;
    [SerializeField] float width = 0.015f;

    readonly List<(Vector3 pos, float charge)> charges = new();
    readonly List<LineRenderer> pool = new();
    readonly List<Vector3> points = new();
    Material material;
    bool visible;
    int used;

    void Awake() => material = new Material(Shader.Find("Sprites/Default"));

    public void SetVisible(bool on)
    {
        visible = on;
        if (!on) foreach (var line in pool) line.enabled = false;
    }

    void LateUpdate()
    {
        if (!visible || Source == null) return;

        charges.Clear();
        foreach (var c in Source())
            if (c.charge != 0f) charges.Add(c);   // neutron không tạo điện trường

        used = 0;
        foreach (var c in charges)
            for (int i = 0; i < linesPerCharge; i++)
                Trace(c.pos, Mathf.Sign(c.charge), SpherePoint(i, linesPerCharge));

        for (int i = used; i < pool.Count; i++) pool[i].enabled = false;
    }

    void Trace(Vector3 origin, float sign, Vector3 dir)
    {
        points.Clear();
        Vector3 p = origin + dir * seedRadius;
        points.Add(p);

        for (int step = 0; step < maxSteps; step++)
        {
            Vector3 field = Vector3.zero;
            float nearest = float.MaxValue;
            bool hit = false;

            foreach (var c in charges)
            {
                Vector3 r = p - c.pos;
                float d = Mathf.Max(r.magnitude, 0.01f);
                field += c.charge * r / (d * d * d);   // chỉ cần hướng nên bỏ hằng số k
                nearest = Mathf.Min(nearest, d);
                if (c.charge * sign < 0f && d < seedRadius) hit = true;
            }

            if (hit)
            {
                // Đường nối (+) với (-) đã được vẽ từ phía (+), bỏ bản trùng.
                if (sign < 0f) return;
                break;
            }
            if (field.sqrMagnitude < 1e-12f) break;

            float length = Mathf.Clamp(nearest * 0.2f, 0.02f, 0.4f);
            p += field.normalized * (sign * length);
            points.Add(p);
            if ((p - origin).sqrMagnitude > maxRadius * maxRadius) break;
        }

        Draw(sign);
    }

    void Draw(float sign)
    {
        if (used == pool.Count)
        {
            var go = new GameObject("FieldLine");
            go.transform.SetParent(transform, false);
            var created = go.AddComponent<LineRenderer>();
            created.sharedMaterial = material;
            created.useWorldSpace = true;
            pool.Add(created);
        }

        var line = pool[used++];
        var color = sign > 0 ? new Color(1f, 0.4f, 0.3f) : new Color(0.3f, 0.6f, 1f);
        line.enabled = true;
        line.startWidth = line.endWidth = width;
        line.startColor = color;
        line.endColor = new Color(color.r, color.g, color.b, 0.05f);
        line.positionCount = points.Count;
        for (int i = 0; i < points.Count; i++) line.SetPosition(i, points[i]);
    }

    // Rải đều n điểm trên mặt cầu (Fibonacci sphere).
    static Vector3 SpherePoint(int i, int n)
    {
        float y = 1f - 2f * (i + 0.5f) / n;
        float r = Mathf.Sqrt(1f - y * y);
        float a = i * 2.39996323f;
        return new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
    }
}
```

### `Assets/Scripts/View/Particle/ParticleInspector.cs`

```csharp
using Automica.View;
using UnityEngine;
using UnityEngine.UIElements;

[DefaultExecutionOrder(200)]
public class ParticleInspector : MonoBehaviour
{
    [SerializeField] UIDocument document;       // UIDocument của CreativeBar
    [SerializeField] ChamberCamera chamberCamera;

    public static bool PointerOver { get; private set; }

    VisualElement panel;
    Label title, mass, charge, diameter, position, speed;

    void Start()
    {
        if (!document || !chamberCamera)
        {
            Debug.LogError("ParticleInspector cần UIDocument và ChamberCamera.", this);
            enabled = false;
            return;
        }

        panel = new VisualElement();
        panel.style.position = Position.Absolute;
        panel.style.left = panel.style.top = 10;
        panel.style.width = 252;
        panel.AddToClassList("inspector-panel");
        panel.RegisterCallback<PointerEnterEvent>(_ => PointerOver = true);
        panel.RegisterCallback<PointerLeaveEvent>(_ => PointerOver = false);
        document.rootVisualElement.Add(panel);

        var header = new VisualElement();
        header.AddToClassList("inspector-head");
        panel.Add(header);
        title = AddText(header, "", "inspector-title");

        var body = new VisualElement();
        body.AddToClassList("inspector-body");
        panel.Add(body);
        mass = AddText(body, "", "inspector-value");
        charge = AddText(body, "", "inspector-value");
        diameter = AddText(body, "", "inspector-value");
        position = AddText(body, "", "inspector-value");
        speed = AddText(body, "", "inspector-value");
        AddText(body, "Chuột trái: xoay · Cuộn: zoom · Esc: thoát", "inspector-hint");

        var close = new Button(chamberCamera.Unfocus) { text = "Bỏ khóa" };
        close.AddToClassList("inspector-close");
        body.Add(close);
        Hide();
    }

    void LateUpdate()
    {
        if (panel == null || chamberCamera == null) return;

        Transform target = chamberCamera.Target;
        if (target == null || !target.TryGetComponent(out ParticleView view) || view.Model == null)
        {
            Hide();
            return;
        }

        Particle particle = view.Model;
        panel.style.display = DisplayStyle.Flex;
        title.text = view.DisplayName;
        mass.text = $"Khối lượng: {particle.Mass:0.########} u";
        charge.text = $"Điện tích: {particle.Charge:0} e";
        diameter.text = $"Đường kính quy ước: {particle.Diameter:0.0} Å";
        position.text = $"Vị trí: ({particle.Position.x:0.0}, {particle.Position.y:0.0}, {particle.Position.z:0.0}) Å";
        speed.text = $"Tốc độ: {particle.Velocity.magnitude:0.00} Å/fs";
    }

    void Hide()
    {
        if (panel == null) return;
        panel.style.display = DisplayStyle.None;
        PointerOver = false;
    }

    static Label AddText(VisualElement parent, string text, string className)
    {
        var label = new Label(text);
        label.AddToClassList(className);
        parent.Add(label);
        return label;
    }
}
```

### `Assets/Scripts/View/Particle/ParticleLauncher.cs`

```csharp
using Automica.View;
using UnityEngine;
using UnityEngine.InputSystem;

public class ParticleLauncher : MonoBehaviour
{
    [SerializeField] ParametersPanel panel;
    [SerializeField] SimulationChamber chamber;
    [SerializeField] DragDrop particles;
    [SerializeField] float spawnDistance = 10f;     // Å
    [SerializeField] float launchVelocity = 20f;    // Å/fs

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null || !panel.LaunchMode || particles.LaunchId == null || !mouse.leftButton.wasPressedThisFrame) return;

        Vector2 pointer = mouse.position.ReadValue();
        if (ParametersPanel.IsPointerOverUI(pointer) || CreativeBar.IsPointerOverUI(pointer)
            || !chamber.IsScreenPointInsideBox(pointer)) return;

        Ray ray = Camera.main.ScreenPointToRay(pointer);
        var bounds = new Bounds(chamber.transform.position, chamber.Size);
        bounds.IntersectRay(ray, out float enter);
        Vector3 start = bounds.ClosestPoint(ray.GetPoint(Mathf.Max(enter, 0f) + spawnDistance));

        float v = particles.LaunchId == "neutrino" ? 2000f : panel.LaunchVelocity;
        particles.Spawn(particles.LaunchId, start, ray.direction * v);
    }
}
```

### `Assets/Scripts/View/Particle/ParticleSelector.cs`

```csharp
using System.Collections.Generic;
using Automica.View;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[DefaultExecutionOrder(200)] // chạy sau camera để nhãn không bị trễ
public class ParticleSelector : MonoBehaviour
{
    [SerializeField] UIDocument document;          // UIDocument của CreativeBar
    [SerializeField] DragDrop particles;
    [SerializeField] ChamberCamera chamberCamera;
    [SerializeField] float pickRadius = 14f;       // pixel
    [SerializeField] float doubleClickTime = 0.3f; // giây
    [SerializeField] float clickDragThreshold = 6f;

    readonly List<ParticleView> selection = new();
    readonly List<Label> labels = new();
    readonly List<(ParticleView view, Vector3 position)> dragOrigins = new();

    VisualElement root, focusRing, hoverRing;
    readonly List<VisualElement> selectionRings = new();
    ParticleView lastClicked, pressed;
    float lastClickTime;
    Vector2 pointerDownPosition;
    bool pointerCanSelect, dragging;
    Plane dragPlane;
    Vector3 grabOffset;
    Vector3 dragStartPosition;

    /// Hạt được chọn gần nhất, null nếu không chọn hạt nào.
    public ParticleView Selected => selection.Count > 0 ? selection[^1] : null;
    public static bool IsDragging { get; private set; }

    void Start() // sau khi CreativeBar đã dựng UI
    {
        if (!document || !particles || !chamberCamera)
        {
            Debug.LogError("ParticleSelector cần UIDocument, DragDrop và ChamberCamera.", this);
            enabled = false;
            return;
        }

        root = document.rootVisualElement;
        CreateFocusRing();
        hoverRing = CreateRing(new Color(0.78f, 0.84f, 0.9f, 0.85f), 1f);
    }

    void LateUpdate()
    {
        var mouse = Mouse.current;
        var keys = Keyboard.current;
        Camera cam = Camera.main;
        if (root == null || mouse == null || !cam) return;

        selection.RemoveAll(v => !v); // hạt đã bị hủy

        bool overUI = CreativeBar.PointerOver || ParametersPanel.PointerOver
            || ParticleInspector.PointerOver;
        Vector2 pointer = mouse.position.ReadValue();
        ParticleView hovered = overUI ? null : Pick(cam, pointer);
        // Ctrl (hoặc Cmd trên Mac)
        bool multi = keys != null && (keys.ctrlKey.isPressed
            || keys.leftMetaKey.isPressed || keys.rightMetaKey.isPressed);

        if (keys != null && multi && keys.aKey.wasPressedThisFrame && !ParametersPanel.Typing)
            SelectAll();

        if (mouse.leftButton.wasPressedThisFrame)
        {
            pointerDownPosition = pointer;
            pointerCanSelect = !overUI;
            pressed = hovered;
            dragging = false;
            IsDragging = false;

            if (pressed)
            {
                // mặt phẳng kéo đi qua hạt, song song màn hình
                dragPlane = new Plane(-cam.transform.forward, pressed.transform.position);
                Ray ray = cam.ScreenPointToRay(pointer);
                if (dragPlane.Raycast(ray, out float d))
                    grabOffset = pressed.transform.position - ray.GetPoint(d);
            }
        }

        if (mouse.leftButton.isPressed && pressed && pressed.transform != chamberCamera.Target)
        {
            if (!dragging && Vector2.Distance(pointerDownPosition, pointer) > clickDragThreshold)
            {
                dragging = true;
                IsDragging = true;
                if (!selection.Contains(pressed)) SelectOnly(pressed);
                dragStartPosition = pressed.transform.position;
                dragOrigins.Clear();
                foreach (var view in selection)
                    if (view) dragOrigins.Add((view, view.transform.position));
            }
            if (dragging)
            {
                Ray ray = cam.ScreenPointToRay(pointer);
                if (dragPlane.Raycast(ray, out float d))
                {
                    Vector3 delta = ray.GetPoint(d) + grabOffset - dragStartPosition;
                    foreach (var (view, position) in dragOrigins)
                        if (view) particles.Move(view, position + delta);
                }
            }
        }

        if (mouse.leftButton.wasReleasedThisFrame)
        {
            bool isClick = !dragging
                && Vector2.Distance(pointerDownPosition, pointer) <= clickDragThreshold;
            if (pointerCanSelect && isClick && !overUI)
                Click(hovered, multi);
            pointerCanSelect = false;
            pressed = null;
            dragging = false;
            IsDragging = false;
            dragOrigins.Clear();
        }

        if (keys != null && !ParametersPanel.Typing
            && (keys.deleteKey.wasPressedThisFrame || keys.backspaceKey.wasPressedThisFrame))
        {
            foreach (var view in selection) particles.Remove(view);
            selection.Clear();
            lastClicked = pressed = null;
        }

        while (labels.Count < particles.Views.Count) labels.Add(CreateLabel());
        while (selectionRings.Count < particles.Views.Count)
            selectionRings.Add(CreateRing(new Color(0.35f, 0.78f, 1f, 0.95f), 2f));
        for (int i = 0; i < labels.Count; i++)
            Place(labels[i], i < particles.Views.Count ? particles.Views[i] : null, cam);
        for (int i = 0; i < selectionRings.Count; i++)
        {
            ParticleView view = i < particles.Views.Count ? particles.Views[i] : null;
            PlaceRing(selectionRings[i], view && selection.Contains(view) ? view : null, cam, 10f);
        }
        PlaceRing(hoverRing, hovered && !selection.Contains(hovered) ? hovered : null, cam, 4f);
        PlaceFocusRing(chamberCamera.Target ? chamberCamera.Target.GetComponent<ParticleView>() : null, cam);
    }

    void OnDisable() => IsDragging = false;

    void SelectOnly(ParticleView view)
    {
        selection.Clear();
        if (view) selection.Add(view);
    }

    void SelectAll()
    {
        selection.Clear();
        foreach (var view in particles.Views)
            if (view) selection.Add(view);
        lastClicked = null;
    }

    void Click(ParticleView view, bool multi)
    {
        if (multi)
        {
            // Ctrl+Click: thêm hoặc bỏ chọn; bấm chỗ trống thì giữ nguyên
            if (view && !selection.Remove(view)) selection.Add(view);
            lastClicked = null;
            return;
        }

        SelectOnly(view);
        bool isDouble = view && view == lastClicked
            && Time.unscaledTime - lastClickTime <= doubleClickTime;
        if (isDouble) chamberCamera.FocusOn(view.transform);

        lastClicked = isDouble ? null : view;
        lastClickTime = Time.unscaledTime;
    }

    // Chọn hạt gần con trỏ nhất trên màn hình, không cần collider
    ParticleView Pick(Camera cam, Vector2 pointer)
    {
        ParticleView best = null;
        float bestDistance = pickRadius;
        foreach (var view in particles.Views)
        {
            Vector3 screen = cam.WorldToScreenPoint(view.transform.position);
            if (screen.z <= 0f) continue;
            float distance = Vector2.Distance(pointer, screen);
            if (distance <= bestDistance) { best = view; bestDistance = distance; }
        }
        return best;
    }

    void Place(Label label, ParticleView view, Camera cam)
    {
        bool visible = view && cam.WorldToViewportPoint(view.transform.position).z > 0f;
        label.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        if (!visible) return;

        Vector2 p = root.WorldToLocal(RuntimePanelUtils.CameraTransformWorldToPanel(
            root.panel, view.transform.position, cam));
        label.text = view.DisplayName;
        label.style.left = p.x + 12f;
        label.style.top = p.y - 9f;
    }

    Label CreateLabel()
    {
        var label = new Label { pickingMode = PickingMode.Ignore };
        label.style.position = Position.Absolute;
        label.style.color = Color.white;
        label.style.fontSize = 12;
        label.style.backgroundColor = new Color(0f, 0f, 0f, 0.7f);
        label.style.paddingLeft = label.style.paddingRight = 5;
        label.style.display = DisplayStyle.None;
        root.Add(label);
        return label;
    }

    void CreateFocusRing()
    {
        focusRing = CreateRing(Color.white, 1f);
    }

    VisualElement CreateRing(Color color, float borderWidth)
    {
        var ring = new VisualElement { pickingMode = PickingMode.Ignore };
        var s = ring.style;
        s.position = Position.Absolute;
        s.width = s.height = 36f;
        s.backgroundColor = Color.clear;
        s.borderTopWidth = s.borderRightWidth = s.borderBottomWidth = s.borderLeftWidth = borderWidth;
        s.borderTopColor = s.borderRightColor = s.borderBottomColor = s.borderLeftColor = color;
        s.borderTopLeftRadius = s.borderTopRightRadius =
            s.borderBottomRightRadius = s.borderBottomLeftRadius = 18f;
        s.display = DisplayStyle.None;
        root.Add(ring);
        return ring;
    }

    void PlaceRing(VisualElement ring, ParticleView view, Camera cam, float padding)
    {
        bool visible = view && cam.WorldToViewportPoint(view.transform.position).z > 0f;
        ring.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        if (!visible) return;

        Vector3 screen = cam.WorldToScreenPoint(view.transform.position);
        Vector2 p = root.WorldToLocal(RuntimePanelUtils.CameraTransformWorldToPanel(
            root.panel, view.transform.position, cam));
        float worldPerPixel = 2f * screen.z * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad)
                            / Mathf.Max(1, cam.pixelHeight);
        float diameterPixels = view.transform.lossyScale.x / Mathf.Max(worldPerPixel, 0.000001f);
        float size = Mathf.Clamp(diameterPixels + padding * 2f, 28f, 120f);
        ring.style.width = size;
        ring.style.height = size;
        float radius = size * 0.5f;
        ring.style.borderTopLeftRadius = ring.style.borderTopRightRadius =
            ring.style.borderBottomRightRadius = ring.style.borderBottomLeftRadius = radius;
        ring.style.left = p.x - radius;
        ring.style.top = p.y - radius;
    }

    void PlaceFocusRing(ParticleView view, Camera cam)
    {
        bool visible = view && cam.WorldToViewportPoint(view.transform.position).z > 0f;
        PlaceRing(focusRing, visible ? view : null, cam, 10f);
    }
}
```

### `Assets/Scripts/View/Particle/ParticleSimulation.cs`

```csharp
using Automica.View;
using UnityEngine;
using UnityEngine.InputSystem;

public class ParticleSimulation : MonoBehaviour
{
    const float K = 0.138935f;      // hằng số Coulomb (u·Å³/fs²/e²)
    const float Softening = 0.2f;   // Å, tránh lực vô hạn khi hai hạt chạm nhau
    const float MaxStep = 0.0005f;  // fs

    [SerializeField] DragDrop particles;
    [SerializeField] ParametersPanel panel;
    [SerializeField] SimulationChamber chamber;
    [SerializeField] Radiation radiation;
    [SerializeField] bool radiationOn = true; // tắt khi kiểm tra Coulomb

    void Update()
    {
        if (!panel.Running) return;

        // thanh tốc độ tính bằng as/s: 1000 as/s = 1 fs/s
        float total = panel.Speed * 0.001f * Mathf.Min(Time.deltaTime, 1f / 30f);
        int steps = Mathf.CeilToInt(total / MaxStep);
        if (steps <= 0) return;
        float dt = total / steps;
        var keys = Keyboard.current;
        bool cameraMoving = keys != null &&
            (keys.wKey.isPressed || keys.aKey.isPressed || keys.sKey.isPressed || keys.dKey.isPressed
            || keys.eKey.isPressed || keys.xKey.isPressed || keys.qKey.isPressed);
        bool pointerHeld = Mouse.current?.leftButton.isPressed == true;

        for (int i = 0; i < steps; i++)
        {
            Step(dt);
            if (radiationOn && !pointerHeld && !cameraMoving && !ParticleSelector.IsDragging)
                radiation.Apply(dt);
        }
    }

    // Leapfrog: drift nửa bước → tính lực → kick → drift nửa bước
    void Step(float dt)
    {
        var list = particles.Particles;
        float half = 0.5f * dt;

        foreach (var p in list) p.Drift(half);

        for (int i = 0; i < list.Count; i++)
            for (int j = i + 1; j < list.Count; j++)
            {
                Particle a = list[i], b = list[j];
                Vector3 r = a.Position - b.Position;
                float d2 = r.sqrMagnitude + Softening * Softening;
                Vector3 f = K * a.Charge * b.Charge / (d2 * Mathf.Sqrt(d2)) * r;
                a.AddForce(f);
                b.AddForce(-f);   // định luật III Newton
            }

        foreach (var p in list)
        {
            p.Kick(dt);
            p.Drift(half);
            if (p.Id != "neutrino") Bounce(p);
            p.Record();
        }
    }

    void Bounce(Particle p)
    {
        Vector3 center = chamber.transform.position;
        Vector3 size = chamber.Size * 0.5f;
        float radius = Mathf.Max(0f, p.Diameter * 0.5f);

        for (int k = 0; k < 3; k++)
        {
            float x = p.Position[k] - center[k];
            float centerLimit = Mathf.Max(0f, size[k] - radius);
            if (Mathf.Abs(x) <= centerLimit) continue;
            p.Position[k] = center[k] + Mathf.Sign(x) * centerLimit;
            p.Velocity[k] = -Mathf.Sign(x) * Mathf.Abs(p.Velocity[k]) * (1f - panel.WallLoss);
        }
    }

    [ContextMenu("Test quỹ đạo tròn")]
    void SpawnOrbitTest()
    {
        Vector3 c = chamber.transform.position;
        particles.Spawn("proton", c, Vector3.zero);
        particles.Spawn("electron", c + Vector3.right * 2f, Vector3.up * 11.17f);
    }
}
```

### `Assets/Scripts/View/Particle/ParticleView.cs`

```csharp
using UnityEngine;

public class ParticleView : MonoBehaviour
{
    [SerializeField] float minPixels = 4f;
    Particle model;
    Renderer particleRenderer;
    MaterialPropertyBlock imageProperties;


    static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
    static readonly int MainTexId = Shader.PropertyToID("_MainTex");

    public string DisplayName
    {
        get
        {
            if (model == null) return "Particle";

            var definition = ParticleCatalog.Find(model.Id);
            string atomId = definition?.atomId;
            AtomDef atom = !string.IsNullOrEmpty(atomId)
                ? AtomCatalog.Find(atomId)
                : AtomCatalog.Find(model.Id);
            if (atom == null) return model.DisplayName;

            int charge = Mathf.RoundToInt(model.Charge);
            if (charge == 0) return atom.symbol;
            return atom.symbol + ToSuperscriptCharge(charge);
        }
    }

    static string ToSuperscriptCharge(int charge)
    {
        const string digits = "⁰¹²³⁴⁵⁶⁷⁸⁹";
        string magnitude = Mathf.Abs(charge) == 1 ? string.Empty : Mathf.Abs(charge).ToString();
        for (int i = 0; i < digits.Length; i++)
            magnitude = magnitude.Replace((char)('0' + i), digits[i]);
        return magnitude + (charge > 0 ? "⁺" : "⁻");
    }
    public Particle Model => model;



    void Awake() => particleRenderer = GetComponent<Renderer>();

    public void Bind(Particle particle)
    {
        model = particle;
        string atomId = ParticleCatalog.Find(model.Id)?.atomId;
        var atom = string.IsNullOrEmpty(atomId) ? null : AtomCatalog.Find(atomId);
        if (atom != null)
        {
            // Bar cards use the scientific atom id; sandbox labels use the element symbol.
            model.DisplayName = atom.symbol;
            particleRenderer.enabled = false;
            gameObject.AddComponent<AtomCloud>().Init(model, atom);
            return;
        }
        UpdateImage();
    }

    void UpdateImage()
    {
        if (!particleRenderer) particleRenderer = GetComponent<Renderer>();
        if (!particleRenderer) return;

        if (string.IsNullOrWhiteSpace(model?.MeshImagePath))
        {
            particleRenderer.SetPropertyBlock(null);
            return;
        }

        Texture2D texture = Resources.Load<Texture2D>(model.MeshImagePath);
        if (!texture)
        {
            Debug.LogWarning($"Không tìm thấy texture Resources/{model.MeshImagePath} cho particle '{model.Id}'.", this);
            return;
        }

        imageProperties ??= new MaterialPropertyBlock();
        particleRenderer.GetPropertyBlock(imageProperties);
        imageProperties.SetTexture(BaseMapId, texture);
        imageProperties.SetTexture(MainTexId, texture);
        particleRenderer.SetPropertyBlock(imageProperties);
    }

    public static bool ShowTrail = true;

    void LateUpdate()
    {
        if (model != null) transform.position = model.Position;

        var cam = Camera.main;
        if (!cam) return;
        float depth = Vector3.Dot(transform.position - cam.transform.position, cam.transform.forward);
        if (depth <= 0f) return;

        float unitsPerPixel = 2f * depth
            * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / cam.pixelHeight;

        if (model != null) DrawTrail(unitsPerPixel * 1.5f);
        float diameter = model != null ? model.Diameter : Particle.DefaultDiameter;
        transform.localScale = Vector3.one * Mathf.Max(diameter, unitsPerPixel * minPixels);
    }

    LineRenderer trail;

    void DrawTrail(float width)
    {
        if (!trail)
        {
            var go = new GameObject("Trail");
            go.transform.SetParent(transform, false);
            trail = go.AddComponent<LineRenderer>();
            trail.useWorldSpace = true;
            trail.material = new Material(Shader.Find("Sprites/Default"));
            var color = model.Charge > 0 ? new Color(1f, 0.4f, 0.3f)
                    : model.Charge < 0 ? new Color(0.3f, 0.8f, 1f) : Color.gray;
            trail.startColor = new Color(color.r, color.g, color.b, 0f);  // đuôi
            trail.endColor = color;                                       // đầu
        }

        trail.enabled = ShowTrail;

        trail.widthMultiplier = width;
        trail.positionCount = model.Trail.Count;
        for (int i = 0; i < model.Trail.Count; i++) trail.SetPosition(i, model.Trail[i]);
    }

}
```

### `Assets/Scripts/View/Photoionization.cs`

```csharp
using UnityEngine;

/// Photon đập vào nguyên tử/ion: nếu E >= ngưỡng ion hoá kế tiếp thì bật ra 1 electron.
public class Photoionization : MonoBehaviour
{
    const float EvPerUnit = 103.64f;      // 1 u·Å²/fs² = 103.64 eV
    const float CoulombEv = 14.4f;        // eV·Å

    /// Tối đa về mặt số electron là Z. `charge` là điện tích ion trước lần ion hoá kế tiếp.
    public static int MaxIonCharge(int z) => IonizationCatalog.MaxIonCharge(z);

    /// Trả về ngưỡng (eV) để chuyển ion có điện tích q thành q+1; Infinity nghĩa là chưa có dữ liệu.
    public static float IonizationEnergy(int z, int q)
    {
        return IonizationCatalog.IonizationEnergy(z, q);
    }

    [SerializeField] DragDrop particles;

    /// Xét đoạn đường photon vừa đi: từ `from` đến `to` (Å, tính từ origin).
    /// Trả về true nếu photon bị hấp thụ.
    public bool TryAbsorb(Vector3 origin, Vector3 direction, float from, float to, float energyEv)
    {
        ParticleView hit = null;
        AtomDef hitAtom = null;
        float nearest = float.MaxValue;

        foreach (var view in particles.Views)
        {
            Particle p = view.Model;
            AtomDef atom = AtomCatalog.Find(p.Id);
            if (atom == null) continue;
            int charge = Mathf.RoundToInt(p.Charge);
            float threshold = IonizationEnergy(atom.protons, charge);
            if (float.IsInfinity(threshold) || energyEv < threshold) continue;

            float radius = Mathf.Max(p.Diameter * 0.5f, 0.5f);
            Vector3 toAtom = p.Position - origin;
            if (toAtom.magnitude <= radius) continue;   // photon do chính nguyên tử này phát ra

            float along = Vector3.Dot(toAtom, direction);
            if (along < from || along > to || along >= nearest) continue;
            if ((toAtom - direction * along).magnitude > radius) continue;

            hit = view;
            hitAtom = atom;
            nearest = along;
        }

        if (!hit) return false;
        Ionize(hit, hitAtom, energyEv, IonizationEnergy(hitAtom.protons, Mathf.RoundToInt(hit.Model.Charge)));
        return true;
    }

    void Ionize(ParticleView view, AtomDef atom, float energyEv, float ionizationEnergy)
    {
        Particle ion = view.Model;
        Vector3 center = ion.Position, velocity = ion.Velocity;
        float distance = Mathf.Max(ion.Diameter * 0.5f, 0.5f) + 0.5f;
        Vector3 direction = Random.onUnitSphere;

        // Bảo toàn năng lượng: ra xa vô cực electron còn lại đúng E - I
        float kinetic = energyEv - ionizationEnergy
                      + CoulombEv / Mathf.Sqrt(distance * distance + 0.04f);
        float speed = Mathf.Sqrt(2f * kinetic / (EvPerUnit * Particle.DefaultMass));

        if (atom.protons == 1)   // H mất electron thì chỉ còn proton
        {
            particles.Remove(view);
            particles.Spawn("proton", center, velocity);
        }
        else ion.Charge = Mathf.Min(ion.Charge + 1f, MaxIonCharge(atom.protons)); // đặt trước Spawn để bảng đếm đúng

        particles.Spawn("electron", center + direction * distance, velocity + direction * speed);
    }
}
```

### `Assets/Scripts/View/PhotonSystem.cs`

```csharp
using System.Collections.Generic;
using Automica.View;
using UnityEngine;
using UnityEngine.InputSystem;

/// Photon dạng gói sóng. λ = hc/E; bước sóng vẽ = λ thật × waveScale.
public class PhotonSystem : MonoBehaviour
{
    [SerializeField] ParametersPanel panel;
    [SerializeField] SimulationChamber chamber;
    [SerializeField] float waveScale = 0.01f;    // 1 = đúng tỉ lệ
    [SerializeField] float packetLength = 25f;   // Å, tối thiểu
    [SerializeField] float amplitude = 1.5f;     // Å
    [SerializeField] float outsideMargin = 10f;  // Å
    [SerializeField] float trailTime = 0.4f;     // giây
    [SerializeField] float width = 0.15f;
    [SerializeField] Photoionization ionization;

    const int Points = 240;
    const float HcEvAngstrom = 12398.42f;        // hc, eV·Å
    const float SpeedOfLight = 2997.92458f;      // Å/fs

    class Photon
    {
        public Vector3 origin, direction, side;
        public float wavelength, length, travelled, end, fade;
        public Color color;
        public LineRenderer wave, path;
        public Transform marker;
        public float energy;
    }

    readonly List<Photon> photons = new();
    Material material, markerMaterial;

    void Awake()
    {
        material = new Material(Shader.Find("Sprites/Default"));
        markerMaterial = new Material(Shader.Find("Sprites/Default"));
    }

    void OnEnable() => panel.ResetClicked += Clear;
    void OnDisable() => panel.ResetClicked -= Clear;

    void OnDestroy()
    {
        if (material) Destroy(material);
        if (markerMaterial) Destroy(markerMaterial);
    }

    /// Màu gần đúng theo bước sóng (nm). Ngoài vùng nhìn thấy thì vẽ mờ.
    public static Color SpectrumColor(float nm)
    {
        if (nm < 380f) return new Color(0.45f, 0.2f, 0.7f, 0.45f); // tử ngoại trở xuống: tím mờ
        if (nm > 750f) return new Color(0.6f, 0.1f, 0.08f, 0.45f); // hồng ngoại trở lên: đỏ mờ

        float r = 0f, g = 0f, b = 0f;
        if (nm < 440f) { r = (440f - nm) / 60f; b = 1f; }
        else if (nm < 490f) { g = (nm - 440f) / 50f; b = 1f; }
        else if (nm < 510f) { g = 1f; b = (510f - nm) / 20f; }
        else if (nm < 580f) { r = (nm - 510f) / 70f; g = 1f; }
        else if (nm < 645f) { r = 1f; g = (645f - nm) / 65f; }
        else r = 1f;

        // mắt kém nhạy ở hai đầu dải
        float k = nm < 420f ? 0.4f + 0.6f * (nm - 380f) / 40f
                : nm > 700f ? 0.4f + 0.6f * (750f - nm) / 50f
                : 1f;
        return new Color(r * k, g * k, b * k, 1f);
    }

    public void Emit(Vector3 origin, Vector3 direction, float energyEv)
    {
        if (energyEv <= 0f) return;
        direction.Normalize();
        Vector3 side = Vector3.Cross(direction, Vector3.up);
        if (side.sqrMagnitude < 0.01f) side = Vector3.Cross(direction, Vector3.right);

        var bounds = new Bounds(chamber.transform.position, chamber.Size);
        float diagonal = chamber.Size.magnitude;
        var back = new Ray(origin + direction * diagonal, -direction);
        float exit = bounds.IntersectRay(back, out float hit) ? diagonal - hit : diagonal;

        float lambda = HcEvAngstrom / energyEv;                  // Å
        float drawn = Mathf.Clamp(lambda * waveScale, 0.5f, 50f);
        Color color = SpectrumColor(lambda * 0.1f);              // Å → nm

        var marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        marker.name = "PhotonMarker";
        marker.transform.SetParent(transform, true);
        marker.transform.position = origin;
        Destroy(marker.GetComponent<Collider>());
        var renderer = marker.GetComponent<Renderer>();
        renderer.sharedMaterial = markerMaterial;
        var block = new MaterialPropertyBlock();
        block.SetColor("_Color", color);
        renderer.SetPropertyBlock(block);

        photons.Add(new Photon
        {
            origin = origin,
            direction = direction,
            side = side.normalized,
            wavelength = drawn,
            length = Mathf.Max(packetLength, 3f * drawn), // đủ thấy 3 chu kỳ
            color = color,
            end = Mathf.Max(exit + outsideMargin, 0f),
            wave = CreateLine("PhotonWave", width),
            path = CreateLine("PhotonPath", width * 0.5f),
            marker = marker.transform,
            energy = energyEv
        });
        Debug.Log($"Created photon: energy={energyEv:0.###} eV, wavelength={lambda:0.###} Å, origin={origin}, direction={direction}.", this);
    }

    void Update()
    {
        var keys = Keyboard.current;
        if (keys != null && keys.pKey.wasPressedThisFrame && !ParametersPanel.Typing)
            Emit(chamber.transform.position, Camera.main.transform.right, HcEvAngstrom / (panel.PhotonWavelength * 10f));

        if (!panel.Running) return;

        float deltaFs = panel.Speed * 0.001f * Mathf.Min(Time.deltaTime, 1f / 30f);
        for (int i = photons.Count - 1; i >= 0; i--)
        {
            Photon p = photons[i];
            float before = Mathf.Min(p.travelled, p.end);
            p.travelled += SpeedOfLight * deltaFs;
            float after = Mathf.Min(p.travelled, p.end);

            if (after > before && ionization &&
                ionization.TryAbsorb(p.origin, p.direction, before, after, p.energy))
            {
                Remove(p);
                photons.RemoveAt(i);
                continue;
            }
            if (p.travelled - p.length > p.end) p.fade += Time.deltaTime;

            if (p.fade >= trailTime)
            {
                Remove(p);
                photons.RemoveAt(i);
                continue;
            }
            Draw(p);
        }
    }

    void Draw(Photon p)
    {
        float head = Mathf.Min(p.travelled, p.end);
        float tail = Mathf.Clamp(p.travelled - p.length, 0f, p.end);
        float alpha = 1f - p.fade / trailTime;

        p.wave.positionCount = Points;
        for (int i = 0; i < Points; i++)
        {
            float s = Mathf.Lerp(tail, head, i / (Points - 1f));
            float behind = p.travelled - s;                        // Å sau đầu gói
            float envelope = Mathf.Sin(Mathf.Clamp01(behind / p.length) * Mathf.PI);
            float offset = amplitude * envelope * Mathf.Sin(2f * Mathf.PI * behind / p.wavelength);
            p.wave.SetPosition(i, p.origin + p.direction * s + p.side * offset);
        }
        SetColor(p.wave, p.color, alpha);

        p.path.positionCount = 2;
        p.path.SetPosition(0, p.origin);
        p.path.SetPosition(1, p.origin + p.direction * head);
        SetColor(p.path, p.color, alpha * 0.25f);
    }

    void LateUpdate()
    {
        Camera cam = Camera.main;
        if (!cam) return;

        foreach (Photon p in photons)
        {
            p.marker.position = p.origin + p.direction * Mathf.Min(p.travelled, p.end);
            float depth = Mathf.Max(Vector3.Dot(p.marker.position - cam.transform.position,
                                    cam.transform.forward), cam.nearClipPlane);
            float diameter = 2f * depth * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad)
                / cam.pixelHeight * 6f;
            p.marker.localScale = Vector3.one * diameter;
        }
    }

    static void SetColor(LineRenderer line, Color color, float alpha)
    {
        color.a *= alpha;
        line.startColor = line.endColor = color;
    }

    LineRenderer CreateLine(string name, float lineWidth)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        var line = go.AddComponent<LineRenderer>();
        line.sharedMaterial = material;
        line.useWorldSpace = true;
        line.widthMultiplier = lineWidth;
        line.positionCount = 0;
        return line;
    }

    static void Remove(Photon p)
    {
        Destroy(p.wave.gameObject);
        Destroy(p.path.gameObject);
        if (p.marker) Destroy(p.marker.gameObject);
    }

    void Clear()
    {
        foreach (var p in photons) Remove(p);
        photons.Clear();
    }
}
```

### `Assets/Scripts/View/Radiation.cs`

```csharp
using UnityEngine;

public class Radiation : MonoBehaviour
{
    const float EvPerUnit = 103.64f, K = 0.138935f, Soft = 0.2f, Ry = 13.6f;
    const float C = 2997.9f;  // Å/fs
    const float MinEv = 0.1f; // bỏ qua photon quá yếu

    [SerializeField] DragDrop particles;
    [SerializeField] PhotonSystem photons;
    [SerializeField] float bremsBoost = 1e6f;   // 1 = thật
    [SerializeField] float captureBoost = 1e5f; // 1 = thật
    [SerializeField] ParametersPanel panel;
    [SerializeField, Range(0f, 1f)] float boundDecayChance = 0.2f; // mỗi vòng quay
    double photonEv;
    float timer;

    double quantumEv;

    public void Apply(float dt)
    {
        if (CaptureByIon(dt)) return;
        foreach (var e in particles.Particles)
        {
            if (e.Id != "electron") continue;

            Particle p = null;
            float best = 100f; // chỉ xét proton trong 10 Å
            foreach (var q in particles.Particles)
            {
                if (q.Id != "proton") continue;
                float d = (q.Position - e.Position).sqrMagnitude;
                if (d < best) { best = d; p = q; }
            }
            if (p == null) continue;

            Vector3 r = e.Position - p.Position, v = e.Velocity - p.Velocity;
            float d2 = r.sqrMagnitude + Soft * Soft;
            float mu = p.Mass * e.Mass / (p.Mass + e.Mass);
            float kinetic = 0.5f * mu * v.sqrMagnitude * EvPerUnit;
            float energy = kinetic - EvPerUnit * K / Mathf.Sqrt(d2);
            if (energy <= 0f)
            {
                float vr = Vector3.Dot(r, v);
                bool nearest = r.sqrMagnitude < 25f && vr >= 0f && vr - v.sqrMagnitude * dt < 0f;
                if (nearest && Random.value < boundDecayChance)
                {
                    var h = particles.FormHydrogen(p, e);
                    h.N = 1;
                    float released = energy + Ry;
                    if (released > 0f)
                    {
                        photons.Emit(h.Position, Random.onUnitSphere, released);
                        photonEv += released;
                    }
                    else quantumEv += released; // sâu hơn 1s: ghi phần chênh, không phát photon
                    return;
                }
                continue;
            }

            // Bắt: xét đúng lúc vừa qua điểm gần nhất
            float approach = Vector3.Dot(r, v);
            if (r.sqrMagnitude < 25f && approach >= 0f && approach - v.sqrMagnitude * dt < 0f)
            {
                float E = Mathf.Max(energy, 0.01f);
                float sigma = 2.105e-6f * Ry * Ry / (E * (Ry + E)); // Å², n = 1
                float b = Vector3.Cross(r, v).magnitude / Mathf.Sqrt(2f * E / EvPerUnit / mu);
                if (Mathf.PI * b * b < captureBoost * sigma)
                {
                    var h = particles.FormHydrogen(p, e);
                    h.N = 1;
                    photons.Emit(h.Position, Random.onUnitSphere, energy + Ry);
                    photonEv += energy + Ry;
                    return; // danh sách đã đổi
                }
            }

            // Bremsstrahlung: electron vẫn tự do sau khi phát
            if (energy <= MinEv) continue;
            Vector3 a = K / (d2 * Mathf.Sqrt(d2) * e.Mass) * r;
            float power = 2f / 3f * K * a.sqrMagnitude / (C * C * C) * EvPerUnit; // eV/fs
            float mean = (energy - MinEv) / Mathf.Log(energy / MinEv);
            if (Random.value > power * dt * bremsBoost / mean) continue;

            float photon = MinEv * Mathf.Pow(energy / MinEv, Random.value); // phổ ~ 1/E
            Vector3 slower = v * Mathf.Sqrt(1f - photon / kinetic);
            Vector3 center = (p.Velocity * p.Mass + e.Velocity * e.Mass) / (p.Mass + e.Mass);
            e.Velocity = center + slower * (p.Mass / (p.Mass + e.Mass));
            p.Velocity = center - slower * (e.Mass / (p.Mass + e.Mass));

            Vector3 direction = Vector3.ProjectOnPlane(Random.onUnitSphere, a);
            photons.Emit(e.Position, direction, photon);
            photonEv += photon;
        }
    }

    void LateUpdate()
    {
        var list = particles.Particles;
        if (list.Count == 0) { photonEv = 0; panel.Chart.Clear(); return; }
        if (!panel.Running || (timer += Time.deltaTime) < 0.1f) return;
        timer = 0f;

        float kinetic = 0f, potential = 0f;
        for (int i = 0; i < list.Count; i++)
        {
            kinetic += 0.5f * list[i].Mass * list[i].Velocity.sqrMagnitude * EvPerUnit;
            if (list[i].Id == "hydrogen") potential -= Ry;
            for (int j = i + 1; j < list.Count; j++)
                potential += EvPerUnit * K * list[i].Charge * list[j].Charge
                    / Mathf.Sqrt((list[i].Position - list[j].Position).sqrMagnitude + Soft * Soft);
        }
        panel.Chart.Push(kinetic, potential, (float)photonEv);
    }

    // H đã có đoạn riêng bên dưới, ở đây chỉ xét ion +1 với Z = 2..18
    bool CaptureByIon(float dt)
    {
        foreach (var view in particles.Views)
        {
            Particle e = view.Model;
            if (e.Id != "electron") continue;

            foreach (var ion in particles.Particles)
            {
                AtomDef atom = AtomCatalog.Find(ion.Id);
                if (atom == null || Mathf.RoundToInt(ion.Charge) != 1) continue;
                if (atom.protons < 2) continue;

                Vector3 r = e.Position - ion.Position, v = e.Velocity - ion.Velocity;
                float vr = Vector3.Dot(r, v);
                // chỉ xét đúng lúc electron vừa qua điểm gần nhất
                if (r.sqrMagnitude >= 25f || vr < 0f || vr - v.sqrMagnitude * dt >= 0f) continue;

                float mu = ion.Mass * e.Mass / (ion.Mass + e.Mass);
                float energy = 0.5f * mu * v.sqrMagnitude * EvPerUnit
                            - EvPerUnit * K / Mathf.Sqrt(r.sqrMagnitude + Soft * Soft);
                float I = IonizationCatalog.IonizationEnergy(atom.protons, 0);
                if (float.IsInfinity(I)) continue;

                if (energy <= 0f)
                {
                    if (Random.value >= boundDecayChance) continue;
                }
                else
                {
                    float E = Mathf.Max(energy, 0.01f);
                    float sigma = 2.105e-6f * I * I / (E * (I + E));
                    float b = Vector3.Cross(r, v).magnitude / Mathf.Sqrt(2f * E / EvPerUnit / mu);
                    if (Mathf.PI * b * b >= captureBoost * sigma) continue;
                }

                ion.Velocity = (ion.Velocity * ion.Mass + e.Velocity * e.Mass) / (ion.Mass + e.Mass);
                ion.Charge = 0f;              // đặt trước Remove để bảng thành phần đếm đúng
                particles.Remove(view);

                float released = energy + I;
                if (released > 0f)
                {
                    photons.Emit(ion.Position, Random.onUnitSphere, released);
                    photonEv += released;
                }
                else quantumEv += released;
                return true;                  // danh sách đã đổi, thoát ngay
            }
        }
        return false;
    }
}
```

### `Assets/Scripts/View/SimulationChamber.cs`

```csharp
using System.Collections.Generic;
using Automica.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace Automica.View
{
    [DefaultExecutionOrder(100)] // chạy sau camera để không trễ một khung hình
    public class SimulationChamber : MonoBehaviour
    {
        const int Points = 8; // Gradient của Unity chỉ nhận tối đa 8 khóa

        [SerializeField] Vector3 baseSize = new Vector3(100f, 100f, 100f); // Å, mức 1x
        [SerializeField, Range(1, 10)] int scale = 1;
        [SerializeField] Material lineMaterial;   // shader Sprites/Default
        [SerializeField] Camera view;

        [Header("Độ dày")]
        [SerializeField] float pixelWidth = 1.5f;
        [SerializeField] float minWidthRatio = 0.00002f; // theo MaxSide
        [SerializeField] float maxWidthRatio = 0.01f;

        [Header("Mờ dần, khoảng cách theo MaxSide")]
        [SerializeField] float fadeStart = 0.5f;
        [SerializeField] float fadeEnd = 4f;
        [SerializeField, Range(0f, 1f)] float farAlpha = 0.25f;

        [Header("Lưới trục")]
        [SerializeField, Min(8f)] float targetGridPixels = 60f;
        [SerializeField, Range(0.05f, 1f)] float gridOpacity = 0.28f;
        [SerializeField, Range(8, 64)] int maxGridDivisionsPerHalf = 24;
        bool showXYGrid = true;
        bool showXZGrid = true;
        bool showYZGrid = true;

        readonly LineRenderer[] edges = new LineRenderer[12];
        readonly Keyframe[] widths = new Keyframe[Points];
        readonly GradientAlphaKey[] alphas = new GradientAlphaKey[Points];
        readonly GradientColorKey[] colors =
            { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) };
        readonly AnimationCurve curve = new AnimationCurve();
        readonly Gradient gradient = new Gradient();
        bool missingViewWarningShown;
        Mesh gridMesh;
        Material gridMaterial;
        float lastGridSpacing = -1f;
        Vector3 lastGridSize;

        public Vector3 Size => baseSize * scale;
        public float MaxSide => Mathf.Max(Size.x, Size.y, Size.z);

       public bool IsScreenPointInsideBox(Vector2 screenPoint)
        {
            Camera camera = view != null ? view : Camera.main;
            if (camera == null) return false;

            var bounds = new Bounds(transform.position, Size);
            if (bounds.Contains(camera.transform.position)) return true;
            return bounds.IntersectRay(camera.ScreenPointToRay(screenPoint));
        }

        public void SetScale(int value)
        {
            scale = value;
            Debug.Log("Cạnh khối: " + UnitFormatter.Length(MaxSide));
        }

        public void SetGridPlanes(bool xy, bool xz, bool yz)
        {
            if (showXYGrid == xy && showXZGrid == xz && showYZGrid == yz) return;
            showXYGrid = xy;
            showXZGrid = xz;
            showYZGrid = yz;
            lastGridSpacing = -1f;
        }

        void Awake()
        {
            EnsureRuntimeReferences();
        }

        void Start()
        {
            EnsureRuntimeReferences();
            SetScale(scale);
        }

        bool EnsureRuntimeReferences()
        {
            if (view == null) view = Camera.main;
            if (view == null)
            {
                if (!missingViewWarningShown)
                {
                    Debug.LogWarning("SimulationChamber cần một Camera để vẽ simulation box.", this);
                    missingViewWarningShown = true;
                }
                return false;
            }

            bool allEdgesReady = true;
            for (int i = 0; i < edges.Length; i++)
            {
                if (edges[i] == null)
                {
                    allEdgesReady = false;
                    break;
                }
            }
            if (allEdgesReady) return true;

            for (int i = 0; i < 12; i++)
            {
                var go = transform.Find("Edge" + i);
                if (go == null)
                {
                    var edgeObject = new GameObject("Edge" + i);
                    edgeObject.transform.SetParent(transform, false);
                    go = edgeObject.transform;
                }

                var line = go.GetComponent<LineRenderer>();
                if (line == null) line = go.gameObject.AddComponent<LineRenderer>();
                line.useWorldSpace = true;
                line.positionCount = Points;
                line.alignment = LineAlignment.View;
                line.shadowCastingMode = ShadowCastingMode.Off;
                line.receiveShadows = false;
                line.sharedMaterial = lineMaterial;
                edges[i] = line;
            }
            EnsureGrid();
            return true;
        }

        void LateUpdate()
        {
            if (!EnsureRuntimeReferences()) return;

            Vector3 h = Size * 0.5f;
            int e = 0;
            for (int axis = 0; axis < 3; axis++)
                for (int u = -1; u <= 1; u += 2)
                    for (int v = -1; v <= 1; v += 2)
                    {
                        int j = (axis + 1) % 3, k = (axis + 2) % 3;
                        Vector3 a = Vector3.zero;
                        a[axis] = -h[axis];
                        a[j] = u * h[j];
                        a[k] = v * h[k];
                        Vector3 b = a;
                        b[axis] = h[axis];
                        Draw(edges[e++], transform.position + a, transform.position + b);
                    }
            UpdateGrid();
        }

        void EnsureGrid()
        {
            if (gridMesh != null) return;

            var gridObject = new GameObject("AxisGrid");
            gridObject.transform.SetParent(transform, false);
            var filter = gridObject.AddComponent<MeshFilter>();
            var renderer = gridObject.AddComponent<MeshRenderer>();
            gridMesh = new Mesh { name = "Adaptive Axis Grid" };
            gridMesh.MarkDynamic();
            filter.sharedMesh = gridMesh;

            Shader shader = Shader.Find("Sprites/Default")
                         ?? Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
            {
                Debug.LogWarning("No unlit shader found for the chamber grid.", this);
                gridObject.SetActive(false);
                return;
            }

            gridMaterial = new Material(shader)
            {
                color = new Color(0.58f, 0.61f, 0.66f, gridOpacity)
            };
            renderer.sharedMaterial = gridMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        void UpdateGrid()
        {
            if (gridMesh == null || view == null) return;

            float depth = Mathf.Max(Vector3.Dot(transform.position - view.transform.position,
                view.transform.forward), view.nearClipPlane);
            float worldPerPixel = 2f * depth * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad)
                                / Mathf.Max(1, view.pixelHeight);
            float minSpacing = MaxSide / maxGridDivisionsPerHalf;
            float spacing = NiceSpacing(Mathf.Max(minSpacing, worldPerPixel * targetGridPixels));
            if (Mathf.Approximately(spacing, lastGridSpacing) && lastGridSize == Size) return;

            lastGridSpacing = spacing;
            lastGridSize = Size;
            BuildGrid(spacing);
        }

        static float NiceSpacing(float value)
        {
            float power = Mathf.Pow(10f, Mathf.Floor(Mathf.Log10(Mathf.Max(value, 0.0001f))));
            float normalized = value / power;
            float step = normalized <= 1f ? 1f : normalized <= 2f ? 2f : normalized <= 5f ? 5f : 10f;
            return step * power;
        }

        void BuildGrid(float spacing)
        {
            var vertices = new List<Vector3>();
            var indices = new List<int>();
            Vector3 half = Size * 0.5f;

            if (showXYGrid)
            {
                for (float x = -half.x; x <= half.x + spacing * 0.01f; x += spacing)
                    AddGridLine(vertices, indices, new Vector3(x, -half.y, 0f), new Vector3(x, half.y, 0f));
                for (float y = -half.y; y <= half.y + spacing * 0.01f; y += spacing)
                    AddGridLine(vertices, indices, new Vector3(-half.x, y, 0f), new Vector3(half.x, y, 0f));
            }

            if (showXZGrid)
            {
                for (float x = -half.x; x <= half.x + spacing * 0.01f; x += spacing)
                    AddGridLine(vertices, indices, new Vector3(x, 0f, -half.z), new Vector3(x, 0f, half.z));
                for (float z = -half.z; z <= half.z + spacing * 0.01f; z += spacing)
                    AddGridLine(vertices, indices, new Vector3(-half.x, 0f, z), new Vector3(half.x, 0f, z));
            }

            if (showYZGrid)
            {
                for (float y = -half.y; y <= half.y + spacing * 0.01f; y += spacing)
                    AddGridLine(vertices, indices, new Vector3(0f, y, -half.z), new Vector3(0f, y, half.z));
                for (float z = -half.z; z <= half.z + spacing * 0.01f; z += spacing)
                    AddGridLine(vertices, indices, new Vector3(0f, -half.y, z), new Vector3(0f, half.y, z));
            }

            gridMesh.Clear();
            gridMesh.SetVertices(vertices);
            gridMesh.SetIndices(indices, MeshTopology.Lines, 0);
            gridMesh.RecalculateBounds();
        }

        static void AddGridLine(List<Vector3> vertices, List<int> indices, Vector3 a, Vector3 b)
        {
            int start = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            indices.Add(start);
            indices.Add(start + 1);
        }

        void Draw(LineRenderer line, Vector3 a, Vector3 b)
        {
            if (line == null || view == null) return;

            Transform cam = view.transform;
            float side = MaxSide;
            // chiều cao thế giới ứng với 1 pixel, tại độ sâu bằng 1
            float perPixel = 2f * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad) / view.pixelHeight;

            for (int i = 0; i < Points; i++)
            {
                float t = i / (Points - 1f);
                Vector3 p = Vector3.Lerp(a, b, t);
                line.SetPosition(i, p);

                float depth = Mathf.Max(Vector3.Dot(p - cam.position, cam.forward), view.nearClipPlane);
                float width = Mathf.Clamp(depth * perPixel * pixelWidth,
                                          side * minWidthRatio, side * maxWidthRatio);
                widths[i] = new Keyframe(t, width);

                float dist = Vector3.Distance(cam.position, p) / side;
                float fade = Mathf.InverseLerp(fadeStart, fadeEnd, dist);
                alphas[i] = new GradientAlphaKey(Mathf.Lerp(1f, farAlpha, fade), t);
            }

            // tiếp tuyến tuyến tính giữa các khóa
            for (int i = 0; i < Points - 1; i++)
            {
                float slope = (widths[i + 1].value - widths[i].value) * (Points - 1);
                widths[i].outTangent = slope;
                widths[i + 1].inTangent = slope;
            }

            curve.keys = widths;
            line.widthCurve = curve;
            gradient.SetKeys(colors, alphas);
            line.colorGradient = gradient;
        }

        void OnDestroy()
        {
            if (gridMesh != null) Destroy(gridMesh);
            if (gridMaterial != null) Destroy(gridMaterial);
        }
    }
}
```

### `Assets/TutorialInfo/Scripts/Editor/ReadmeEditor.cs`

```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Reflection;

[CustomEditor(typeof(Readme))]
[InitializeOnLoad]
public class ReadmeEditor : Editor
{
    static string s_ShowedReadmeSessionStateName = "ReadmeEditor.showedReadme";

    static string s_ReadmeSourceDirectory = "Assets/TutorialInfo";

    const float k_Space = 16f;

    static ReadmeEditor()
    {
        EditorApplication.delayCall += SelectReadmeAutomatically;
    }

    static void RemoveTutorial()
    {
        if (EditorUtility.DisplayDialog("Remove Readme Assets",

            $"All contents under {s_ReadmeSourceDirectory} will be removed, are you sure you want to proceed?",
            "Proceed",
            "Cancel"))
        {
            if (Directory.Exists(s_ReadmeSourceDirectory))
            {
                FileUtil.DeleteFileOrDirectory(s_ReadmeSourceDirectory);
                FileUtil.DeleteFileOrDirectory(s_ReadmeSourceDirectory + ".meta");
            }
            else
            {
                Debug.Log($"Could not find the Readme folder at {s_ReadmeSourceDirectory}");
            }

            var readmeAsset = SelectReadme();
            if (readmeAsset != null)
            {
                var path = AssetDatabase.GetAssetPath(readmeAsset);
                FileUtil.DeleteFileOrDirectory(path + ".meta");
                FileUtil.DeleteFileOrDirectory(path);
            }

            AssetDatabase.Refresh();
        }
    }

    static void SelectReadmeAutomatically()
    {
        if (!SessionState.GetBool(s_ShowedReadmeSessionStateName, false))
        {
            var readme = SelectReadme();
            SessionState.SetBool(s_ShowedReadmeSessionStateName, true);

            if (readme && !readme.loadedLayout)
            {
                LoadLayout();
                readme.loadedLayout = true;
            }
        }
    }

    static void LoadLayout()
    {
        var assembly = typeof(EditorApplication).Assembly;
        var windowLayoutType = assembly.GetType("UnityEditor.WindowLayout", true);
        var method = windowLayoutType.GetMethod("LoadWindowLayout", BindingFlags.Public | BindingFlags.Static);
        method.Invoke(null, new object[] { Path.Combine(Application.dataPath, "TutorialInfo/Layout.wlt"), false });
    }

    static Readme SelectReadme()
    {
        var ids = AssetDatabase.FindAssets("Readme t:Readme");
        if (ids.Length == 1)
        {
            var readmeObject = AssetDatabase.LoadMainAssetAtPath(AssetDatabase.GUIDToAssetPath(ids[0]));

            Selection.objects = new UnityEngine.Object[] { readmeObject };

            return (Readme)readmeObject;
        }
        else
        {
            Debug.Log("Couldn't find a readme");
            return null;
        }
    }

    protected override void OnHeaderGUI()
    {
        var readme = (Readme)target;
        Init();

        var iconWidth = Mathf.Min(EditorGUIUtility.currentViewWidth / 3f - 20f, 128f);

        GUILayout.BeginHorizontal("In BigTitle");
        {
            if (readme.icon != null)
            {
                GUILayout.Space(k_Space);
                GUILayout.Label(readme.icon, GUILayout.Width(iconWidth), GUILayout.Height(iconWidth));
            }
            GUILayout.Space(k_Space);
            GUILayout.BeginVertical();
            {

                GUILayout.FlexibleSpace();
                GUILayout.Label(readme.title, TitleStyle);
                GUILayout.FlexibleSpace();
            }
            GUILayout.EndVertical();
            GUILayout.FlexibleSpace();
        }
        GUILayout.EndHorizontal();
    }

    public override void OnInspectorGUI()
    {
        var readme = (Readme)target;
        Init();

        foreach (var section in readme.sections)
        {
            if (!string.IsNullOrEmpty(section.heading))
            {
                GUILayout.Label(section.heading, HeadingStyle);
            }

            if (!string.IsNullOrEmpty(section.text))
            {
                GUILayout.Label(section.text, BodyStyle);
            }

            if (!string.IsNullOrEmpty(section.linkText))
            {
                if (LinkLabel(new GUIContent(section.linkText)))
                {
                    Application.OpenURL(section.url);
                }
            }

            GUILayout.Space(k_Space);
        }

        if (GUILayout.Button("Remove Readme Assets", ButtonStyle))
        {
            RemoveTutorial();
        }
    }

    bool m_Initialized;

    GUIStyle LinkStyle
    {
        get { return m_LinkStyle; }
    }

    [SerializeField]
    GUIStyle m_LinkStyle;

    GUIStyle TitleStyle
    {
        get { return m_TitleStyle; }
    }

    [SerializeField]
    GUIStyle m_TitleStyle;

    GUIStyle HeadingStyle
    {
        get { return m_HeadingStyle; }
    }

    [SerializeField]
    GUIStyle m_HeadingStyle;

    GUIStyle BodyStyle
    {
        get { return m_BodyStyle; }
    }

    [SerializeField]
    GUIStyle m_BodyStyle;

    GUIStyle ButtonStyle
    {
        get { return m_ButtonStyle; }
    }

    [SerializeField]
    GUIStyle m_ButtonStyle;

    void Init()
    {
        if (m_Initialized)
            return;
        m_BodyStyle = new GUIStyle(EditorStyles.label);
        m_BodyStyle.wordWrap = true;
        m_BodyStyle.fontSize = 14;
        m_BodyStyle.richText = true;

        m_TitleStyle = new GUIStyle(m_BodyStyle);
        m_TitleStyle.fontSize = 26;

        m_HeadingStyle = new GUIStyle(m_BodyStyle);
        m_HeadingStyle.fontStyle = FontStyle.Bold;
        m_HeadingStyle.fontSize = 18;

        m_LinkStyle = new GUIStyle(m_BodyStyle);
        m_LinkStyle.wordWrap = false;

        // Match selection color which works nicely for both light and dark skins
        m_LinkStyle.normal.textColor = new Color(0x00 / 255f, 0x78 / 255f, 0xDA / 255f, 1f);
        m_LinkStyle.stretchWidth = false;

        m_ButtonStyle = new GUIStyle(EditorStyles.miniButton);
        m_ButtonStyle.fontStyle = FontStyle.Bold;

        m_Initialized = true;
    }

    bool LinkLabel(GUIContent label, params GUILayoutOption[] options)
    {
        var position = GUILayoutUtility.GetRect(label, LinkStyle, options);

        Handles.BeginGUI();
        Handles.color = LinkStyle.normal.textColor;
        Handles.DrawLine(new Vector3(position.xMin, position.yMax), new Vector3(position.xMax, position.yMax));
        Handles.color = Color.white;
        Handles.EndGUI();

        EditorGUIUtility.AddCursorRect(position, MouseCursor.Link);

        return GUI.Button(position, label, LinkStyle);
    }
}
```

### `Assets/TutorialInfo/Scripts/Readme.cs`

```csharp
using System;
using UnityEngine;

public class Readme : ScriptableObject
{
    public Texture2D icon;
    public string title;
    public Section[] sections;
    public bool loadedLayout;

    [Serializable]
    public class Section
    {
        public string heading, text, linkText, url;
    }
}
```

### `Assets/UI/CreativeBar.cs`

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class CreativeBar : MonoBehaviour
{
    [SerializeField] private StyleSheet style;

    /// Camera / công cụ khác kiểm tra cờ này để bỏ qua chuột khi đang ở trên thanh.
    public static bool PointerOver { get; private set; }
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
    }

    [System.Serializable]
    private class ParticleInfo { public string id; public string label; public string image; public string family; }

    [System.Serializable]
    private class ParticleList { public ParticleInfo[] particles; }

    private const float MinHeight = 180f, DefaultHeight = 220f;
    private const float ClosedHeight = 36f;
    private float height = DefaultHeight;
    private VisualElement bar;
    private VisualElement tabRow, fill;
    private ScrollView cards;
    private Label count;
    private TextField searchField;
    private string activeTab = "Particles";
    private string searchQuery = string.Empty;
    private readonly List<VisualElement> particleCards = new();
    private readonly List<VisualElement> atomCards = new();

    public float Height => bar != null && bar.ClassListContains("bar--closed")
        ? ClosedHeight
        : height;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        root.Clear();
        root.styleSheets.Add(style);
        root.pickingMode = PickingMode.Ignore;
        rootElement = root;

        bar = Add(root, "bar");
        bar.RegisterCallback<PointerEnterEvent>(_ => PointerOver = true);
        bar.RegisterCallback<PointerLeaveEvent>(_ => PointerOver = false);

        var grip = Add(bar, "grip");
        Add(grip, "grip-line");
        var header = Add(bar, "header");
        tabRow = Add(header, "tabs");
        Add(header, "spacer");
        count = AddText(header, "", "count");
        var mode = Add(header, "mode");
        Add(mode, "dot");
        AddText(mode, "SANDBOX MODE", "mode-text");

        var search = Add(header, "search");
        AddText(search, "⌕", "search-icon");
        searchField = new TextField { name = "bar-search" };
        searchField.AddToClassList("search-field");
        search.Add(searchField);
        searchField.RegisterValueChangedCallback(e =>
        {
            searchQuery = e.newValue.Trim();
            RefreshCards();
        });

        var close = new Button { text = "▼" };
        close.AddToClassList("toggle");
        header.Add(close);

        var open = new Button { text = "▲  Element Bar" };
        open.AddToClassList("open");
        bar.Add(open);
        close.clicked += () => bar.AddToClassList("bar--closed");
        open.clicked += () => bar.RemoveFromClassList("bar--closed");

        // Cao tối đa = 1/3 chiều cao màn hình
        void Resize(float wanted)
        {
            float max = root.layout.height / 3f;
            if (!(max > 0f)) return;
            height = Mathf.Clamp(wanted, Mathf.Min(MinHeight, max), max);
            bar.style.height = bar.ClassListContains("bar--closed")
                ? ClosedHeight : height;
        }
        root.RegisterCallback<GeometryChangedEvent>(_ => Resize(height));
        close.clicked += () => Resize(height);
        open.clicked += () => Resize(height);

        grip.RegisterCallback<PointerDownEvent>(e =>
        {
            grip.CapturePointer(e.pointerId);
            e.StopPropagation();
        });
        grip.RegisterCallback<PointerMoveEvent>(e =>
        {
            if (grip.HasPointerCapture(e.pointerId))
                Resize(root.layout.height - root.WorldToLocal(e.position).y);
        });
        grip.RegisterCallback<PointerUpEvent>(e => grip.ReleasePointer(e.pointerId));

        var panel = Add(bar, "panel");
        cards = new ScrollView(ScrollViewMode.Horizontal)
        {
            horizontalScrollerVisibility = ScrollerVisibility.Hidden,
            verticalScrollerVisibility = ScrollerVisibility.Hidden
        };
        cards.AddToClassList("cards");
        panel.Add(cards);

        var footer = Add(panel, "footer");
        var track = Add(footer, "track");
        fill = Add(track, "fill");
        AddText(footer, "↔ SCROLL", "hint");

        cards.horizontalScroller.valueChanged += _ => UpdateFill();
        cards.contentContainer.RegisterCallback<GeometryChangedEvent>(_ => UpdateFill());
        cards.RegisterCallback<WheelEvent>(e =>
        {
            cards.scrollOffset += new Vector2(e.delta.y * 40f, 0f);
            e.StopPropagation();
        });

        LoadParticles();
        LoadAtoms();

        foreach (var tab in new[] { "Particles", "Atom", "Molecule", "Saved" })
        {
            var button = new Button { text = tab, name = tab };
            button.AddToClassList("tab");
            button.clicked += () => Show(tab);
            tabRow.Add(button);
        }
        Show("Particles");
    }

    private void OnDisable()
    {
        PointerOver = false;
        rootElement = null;
    }

    private void LoadParticles()
    {
        particleCards.Clear();

        // Assets/Resources/particles.json (không ghi đuôi khi Load)
        var file = Resources.Load<TextAsset>("particles");
        if (file == null) { Debug.LogError("Thiếu Resources/particles.json"); return; }

        var data = JsonUtility.FromJson<ParticleList>(file.text);
        if (data?.particles == null) { Debug.LogError("particles.json thiếu mảng particles"); return; }

        foreach (var p in data.particles)
        {
            if (p.family == "atom") continue;
            particleCards.Add(CreateCard(new VisualElement { name = p.id + "-slot" }, p.label, p.image));
        }
    }

    private void LoadAtoms()
    {
        atomCards.Clear();
        foreach (var atom in AtomCatalog.All())
        {
            var particle = ParticleCatalog.Find(atom.id);
            if (particle == null)
            {
                Debug.LogWarning($"Atom '{atom.id}' chưa có ParticleDef với atomId tương ứng.");
                continue;
            }

            string avatarPath = string.IsNullOrWhiteSpace(particle.image)
                ? $"avt/{atom.protons} · {atom.id}"
                : particle.image;

            atomCards.Add(CreateCard(
                new VisualElement { name = particle.id + "-slot" },
                particle.label,
                avatarPath));
        }
    }

    private void Show(string tab)
    {
        activeTab = tab;
        foreach (var t in tabRow.Children())
            t.EnableInClassList("tab--active", t.name == tab);

        RefreshCards();
    }

    private void RefreshCards()
    {
        cards.Clear();
        cards.scrollOffset = Vector2.zero;

        List<VisualElement> source = activeTab == "Particles" ? particleCards
            : activeTab == "Atom" ? atomCards : null;
        if (source == null)
        {
            count.text = "EMPTY";
            return;
        }

        int shown = 0;
        foreach (var card in source)
        {
            string title = card.Q<Label>(className: "title")?.text ?? card.name;
            if (!string.IsNullOrEmpty(searchQuery)
                && title.IndexOf(searchQuery, StringComparison.OrdinalIgnoreCase) < 0
                && card.name.IndexOf(searchQuery, StringComparison.OrdinalIgnoreCase) < 0)
                continue;

            cards.Add(card);
            shown++;
        }

        string category = activeTab == "Particles" ? "PARTICLES" : "ATOMS";
        count.text = shown == 0 ? "EMPTY" : $"{shown:00} {category}";
    }

    private static VisualElement CreateCard(VisualElement card, string title, string imageName)
    {
        card.AddToClassList("card");

        var icon = Add(card, "icon");
        // Ảnh đặt trong Assets/Resources, không ghi đuôi file
        var texture = string.IsNullOrEmpty(imageName) ? null : Resources.Load<Texture2D>(imageName);
        if (texture != null)
        {
            var image = new Image { image = texture, scaleMode = ScaleMode.ScaleToFit };
            image.AddToClassList("element-image");
            icon.Add(image);
        }
        else if (!string.IsNullOrEmpty(imageName))
        {
            Debug.LogWarning($"Avatar not found at Resources/{imageName}.png");
        }

        AddText(card, title, "title");
        return card;
    }

    private void UpdateFill()
    {
        float view = cards.contentViewport.layout.width;
        float content = cards.contentContainer.layout.width;
        if (!(view > 0f) || !(content > 0f)) return;

        float size = Mathf.Clamp01(view / content);
        float max = Mathf.Max(0f, content - view);
        float pos = max > 0f ? Mathf.Clamp01(cards.scrollOffset.x / max) : 0f;
        fill.style.width = Length.Percent(size * 100f);
        fill.style.left = Length.Percent(pos * (1f - size) * 100f);
    }

    private static VisualElement Add(VisualElement parent, string cls)
    {
        var e = new VisualElement();
        e.AddToClassList(cls);
        parent.Add(e);
        return e;
    }

    private static Label AddText(VisualElement parent, string text, string cls)
    {
        var l = new Label(text);
        l.AddToClassList(cls);
        parent.Add(l);
        return l;
    }

}
```

### `Assets/UI/EnergyChart.cs`

```csharp
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class EnergyChart : VisualElement
{
    const int Max = 200;
    static readonly string[] Names = { "Kinetic", "Potential", "Photon", "Total" };
    static readonly Color[] Colors =
        { new(1f, 0.45f, 0.35f), new(0.35f, 0.65f, 1f), new(1f, 0.9f, 0.3f), Color.white };

    readonly List<float[]> samples = new();
    readonly Label[] legend = new Label[4];
    readonly Label range = new();
    readonly VisualElement plot = new();

    float min, max = 1f;

    public EnergyChart()
    {
        plot.style.height = 120;
        plot.style.backgroundColor = new Color(0f, 0f, 0f, 0.4f);
        plot.generateVisualContent += Draw;
        Add(plot);

        range.style.fontSize = 9;
        range.style.color = Color.gray;
        Add(range);

        for (int i = 0; i < 4; i++)
        {
            legend[i] = new Label(Names[i]);
            legend[i].style.fontSize = 10;
            legend[i].style.color = Colors[i];
            Add(legend[i]);
        }
    }

    public void Push(float kinetic, float potential, float photon)
    {
        var s = new[] { kinetic, potential, photon, kinetic + potential + photon };
        samples.Add(s);
        if (samples.Count > Max) samples.RemoveAt(0);
        for (int i = 0; i < 4; i++) legend[i].text = $"{Names[i]}: {s[i]:0.00} eV";

        min = 0f; max = 1f;
        foreach (var sample in samples)
            foreach (var value in sample) { min = Mathf.Min(min, value); max = Mathf.Max(max, value); }
        range.text = $"{min:0.#} → {max:0.#} eV";

        plot.MarkDirtyRepaint();
    }

    public void Clear() // ẩn VisualElement.Clear một cách cố ý
    {
        samples.Clear();
        plot.MarkDirtyRepaint();
    }

    void Draw(MeshGenerationContext context)
    {
        if (samples.Count < 2) return;

        Rect rect = plot.contentRect;
        float Y(float value) => rect.height - (value - min) / (max - min) * rect.height;
        var pen = context.painter2D;

        void Line(Color color, float width, System.Func<int, float> value)
        {
            pen.strokeColor = color;
            pen.lineWidth = width;
            pen.BeginPath();
            pen.MoveTo(new Vector2(0, Y(value(0))));
            for (int i = 1; i < samples.Count; i++)
                pen.LineTo(new Vector2(rect.width * i / (Max - 1f), Y(value(i))));
            pen.Stroke();
        }

        Line(Color.gray, 0.5f, _ => 0f); // trục 0
        for (int k = 0; k < 4; k++) Line(Colors[k], 1.5f, i => samples[i][k]);
    }
}
```

### `Assets/UI/ParametersPanel.cs`

```csharp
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
    public static bool Typing { get; private set; }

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
        Typing = false;
    }

    public float Temperature { get; private set; } = 300f;   // K
    public float Speed { get; private set; } = 1000f;        // as/s
    public float LaunchVelocity { get; private set; } = 20f; // Å/fs
    public int ChamberScale { get; private set; } = 1;
    public bool Running { get; private set; } = true;
    public float WallLoss { get; private set; } = 0f;   // 0 = đàn hồi

    public EnergyChart Chart { get; private set; }

    private const float MinLaunchVelocity = 0f;
    private const float MaxLaunchVelocity = 100f;

    public event System.Action<int> ChamberScaleChanged;
    public event System.Action<bool, bool, bool> GridPlanesChanged;
    public event System.Action ResetClicked;

    private VisualElement panel;
    private Label status, measuredT, pressure, ideal, volume, time, total, protons, neutrons, electrons, charge, state;
    private Button pauseButton;
    private double elapsedFs;
    private int particleCount;

    private void OnEnable()
    {
        LaunchMode = false;
        var root = GetComponent<UIDocument>().rootVisualElement;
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

        var c = Section(scroll, "CONTROLS");

        Control(c, "Simulation speed", "as/s", 0.0005f, 25000f, Speed, v => Speed = v, decimals: 5);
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
        velocityField.RegisterCallback<FocusInEvent>(_ => Typing = true);
        velocityField.RegisterCallback<FocusOutEvent>(_ =>
        {
            Typing = false;
            SetLaunchVelocity(LaunchVelocity);
        });
        SetLaunchVelocity(LaunchVelocity);
        launchVelocityControl.SetEnabled(false);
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
        Control(c, "Photon wavelength", "nm", 10f, 2000f, PhotonWavelength, SetWavelength, decimals: 1);
        photonInfo = Text(c, "", "status");
        SetWavelength(PhotonWavelength);

        //Launch mode button
        Button launch = null;
        launch = Btn(c, "Launch: OFF", "btn", () =>
        {
            LaunchMode = !LaunchMode;
            launch.text = LaunchMode ? "Launch: ON" : "Launch: OFF";
            launch.EnableInClassList("active", LaunchMode);
            launchVelocityControl.SetEnabled(LaunchMode);
        });

        //electric field
        bool fieldOn = false;
        Button fieldButton = null;
        fieldButton = Btn(c, "Electric field: OFF", "btn", () =>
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

        //electric field all of box
        bool boxOn = false;
        Button boxButton = null;
        boxButton = Btn(c, "Box field: OFF", "btn", () =>
        {
            if (!boxField) return;
            boxOn = !boxOn;
            boxField.SetVisible(boxOn);
            boxButton.text = boxOn ? "Box field: ON" : "Box field: OFF";
            boxButton.EnableInClassList("active", boxOn);
        });

        // Trail button
        Button trailButton = null;
        trailButton = Btn(c, "Trail: ON", "btn", () =>
        {
            ParticleView.ShowTrail = !ParticleView.ShowTrail;
            trailButton.text = ParticleView.ShowTrail ? "Trail: ON" : "Trail: OFF";
        });



        var size = Box(Section(scroll, "CHAMBER SIZE"), "segments");
        foreach (var s in new[] { 1, 5, 10 })
        {
            Button b = null;
            b = Btn(size, s + "x", "segment", () =>
            {
                ChamberScale = s;
                Debug.Log($"Applied parameter 'Chamber scale': {s}x.", this);
                foreach (var other in size.Children()) other.EnableInClassList("active", other == b);
                UpdateDerived();
                ChamberScaleChanged?.Invoke(s);
            });
            b.EnableInClassList("active", s == ChamberScale);
        }

        var gridSection = Section(scroll, "CHAMBER GRID");
        var xyGrid = new Toggle("XY") { value = true };
        var xzGrid = new Toggle("XZ") { value = true };
        var yzGrid = new Toggle("YZ") { value = true };
        xyGrid.AddToClassList("grid-toggle");
        xzGrid.AddToClassList("grid-toggle");
        yzGrid.AddToClassList("grid-toggle");
        gridSection.Add(xyGrid);
        gridSection.Add(xzGrid);
        gridSection.Add(yzGrid);

        void ApplyGridPlanes()
        {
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
    }

    private void OnDisable()
    {
        PointerOver = Typing = false;
        rootElement = null;
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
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
        field.RegisterCallback<FocusInEvent>(_ => Typing = true);
        field.RegisterCallback<FocusOutEvent>(_ =>
        {
            Typing = false;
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


}
```