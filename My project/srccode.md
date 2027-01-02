# Atomic Sandbox Unity — Project Brief

## Cập nhật mô phỏng và hiển thị

- AtomRadii dùng bán kính theo điện tích cho sphere, đám mây, viền phân tử và lực lõi ion. Các ion phổ biến có bảng giá trị gần đúng, các trường hợp còn lại dùng ước lượng.
- MolecularForces kết hợp Coulomb và lõi đẩy tầm ngắn cho ion độc lập. ParticleSimulation có làm nguội minh họa và mũi tên lực hút giữa ion trái dấu.
- Radiation có electron impact, atom impact và Harpoon từ kim loại sang halogen. Harpoon xét chi phí phá liên kết của halogen và cập nhật động năng tương đối theo năng lượng ước lượng.
- Atom hỗ trợ hóa trị theo đối tác cho S và P khi liên kết với O hoặc F. Bảng Morse có thông số S–O và S=O. Có mục thử H2SO4 và Na + Cl2 trong menu component ParticleSimulation.
- Parameters có Simple atoms mặc định bật, tùy chọn ẩn viền chamber và các lưới riêng. Đám mây giảm số điểm theo kích thước trên màn hình. Đường sức và lưới cập nhật 10 lần mỗi giây, lớp viền và mũi tên cập nhật 20 lần mỗi giây.
- Các mô hình phản ứng, bán kính dự phòng và làm nguội còn gần đúng. Chưa có điện tích riêng phần theo độ âm điện hoặc cơ chế dung môi và chuyển proton hoàn chỉnh. Hướng tiếp theo có thể thử là 2H2O ⇌ H3O+ + OH-.
- Chưa xác nhận kết tinh NaCl, phản ứng H2SO4 hoặc hiệu năng bằng đo đạc trong Unity.
## Cập nhật liên kết và AtomReal

- Cho phép đóng vòng giữa hai nguyên tử cùng phân tử khi còn hóa trị.
- Thế xoắn C=C tính bốn bộ H–C=C–H, mỗi bộ dùng V = 1 eV.
- Parameters có Molecule stability để giảm dao động nội bộ và giữ chuyển động khối tâm, quay gần đúng.
- Phím 1 mở phân tử, phím 2 mở nguyên tử. AtomReal có chế độ phân tử với trục X, Y, Z theo Å và tùy chọn xem electron hóa trị.
- Nhãn sandbox và tiêu đề phân tử dùng Formula. Mỗi phân tử hiển thị một nhãn.
- Al2O3 chưa có cơ chế chuyển nhiều electron và hình thành mạng tinh thể đầy đủ. Harpoon hiện ưu tiên chất nhận thuộc nhóm halogen.
- Các thay đổi hình học và phản ứng chưa được xác nhận bằng chạy Unity.
## Cập nhật danh sách phân tử và bộ thử

- Resources/molecule.json chứa 12 phân tử H2, N2, O2, F2, Cl2, H2O, CO2, CH4, NH3, CO, SO2 và O3. Mỗi mục có tọa độ Å và bậc liên kết.
- MoleculeCatalog đọc JSON. Tab Molecule trên CreativeBar tải danh sách. DragDrop tạo các nguyên tử và liên kết theo dữ liệu khi đặt.
- ParticleSimulation có Reaction tests / Run suite gồm 8 trường hợp H2, O2, N2, H2O, CO2, CH4, C2H4 và NaCl. Console ghi MATCH hoặc OBSERVE theo điều kiện cấu trúc sau thời gian quan sát.
- Khi thu chamber, DragDrop giữ vận tốc và dịch cả nhóm vào biên mới. Mật độ cao vẫn có thể gây chồng lấn và lực đẩy lớn.
- Danh sách cung cấp cấu trúc ban đầu. Phản ứng tổng quát như H2 và O2 tạo nước qua tái sắp xếp liên kết còn chưa được mô phỏng đầy đủ.
- Chưa xác nhận kết quả bộ thử hoặc chuyển động sau khi thu buồng trong Unity.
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
    │   │   ├── anion.json                  # Ái lực electron của H–Xe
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
| `Scripts/Model/Orbital.cs`                                             | Lấy mẫu phân phối vị trí electron và cung cấp hàm phân bố tích lũy bán kính cho orbital. |
| `Scripts/View/Particle/ParticleSimulation.cs`                          | Coulomb, tích phân chuyển động, wall loss; neutrino không bị phản xạ ở thành.                                                                                                                                                                           |
| `Scripts/View/Radiation.cs`                                            | Ước lượng phát xạ hãm và bắt electron-proton; tạo hydrogen/photon và ghi năng lượng vào biểu đồ.                                                                                                                                                 |
| `Scripts/View/Particle/DragDrop.cs`                                    | Tạo/xóa/kéo particle từ slot UI động, cập nhật composition, chọn particle để launch; chuyển boson sang `PhotonSystem`; giữ vị trí/trail khi chamber đổi scale và áp dụng vận tốc theo giả định nén/giãn đoạn nhiệt khí lý tưởng. |
| `Scripts/View/Particle/ParticleView.cs`                                | Hiển thị particle, giữ kích thước tối thiểu theo pixel, vẽ trail và áp dụng mesh texture.                                                                                                                                                              |
| `Scripts/View/Particle/ParticleLauncher.cs`                            | Phóng particle đã chọn theo tia camera; dùng launch velocity từ panel, riêng neutrino dùng vận tốc 2000.                                                                                                                                                 |
| `Scripts/View/Particle/ParticleSelector.cs`                            | Hover/chọn/focus, kéo và xóa particle.                                                                                                                                                                                                                         |
| `Scripts/View/Particle/ParticleInspector.cs`                           | Thông tin particle đang focus.                                                                                                                                                                                                                                   |
| `Scripts/View/PhotonSystem.cs`                                         | Tính bước sóng photon từ `hc/E`, tô màu phổ gần đúng, vẽ gói sóng và cho photon di chuyển theo thời gian mô phỏng.                                                                                                                            |
| `Scripts/View/Photoionization.cs`                                      | Dùng `IonizationCatalog` để tra ngưỡng theo nguyên tố và điện tích hiện tại; photon đủ năng lượng làm tăng điện tích ion và tạo electron bật ra. |
| `Scripts/View/Atom/AtomRealView.cs`, `AtomCloud.cs`                  | Hai cách hiển thị electron cloud Monte Carlo; AtomRealView lấy mẫu electron theo orbital, hiển thị marker electron, proton/neutron, tàn ảnh và ba trục XYZ có tick Å co giãn theo zoom; AtomCloud dựng vỏ render tại phân vị xác suất bán kính 99%, còn đường kính va chạm giữ theo `atom.radius`. |
| `Scripts/View/Atom/AtomSceneSwitch.cs`                                 | Chuyển sang AtomReal khi bấm 1 trên nguyên tử được chọn; lưu hạt/camera của sandbox và snapshot cấu hình AtomReal để khôi phục khi quay lại. AtomReal không tự xoay; người dùng có thể xoay thủ công bằng chuột phải. |
| `Scripts/View/ChamberCamera.cs`                                        | Free camera/orbit; điều khiển camera không bị giới hạn trong chamber.                                                                                                                                                                                       |
| `Scripts/View/SimulationChamber.cs`                                    | Kích thước, scale, kiểm tra tia screen-bound và khung buồng.                                                                                                                                                                                                 |
| `Scripts/View/ElectricFieldView.cs`, `BoxFieldView.cs`               | Hai cách hiển thị đường sức/trường điện.                                                                                                                                                                                                                |
| `Assets/UI/CreativeBar.cs`, `EnergyChart.cs`, `ParametersPanel.cs` | Tab Atom đọc `atoms.json` và ghép `atomId` với particle definition; các UI còn lại hiển thị danh mục, biểu đồ năng lượng và tham số. Chamber scale dùng slider liên tục 1–10. |
| `Assets/TutorialInfo/Scripts/Readme.cs`, `Editor/ReadmeEditor.cs`    | Scripts thông tin và custom Inspector mẫu đi kèm Unity.                                                                                                                                                                                                       |

## Dữ liệu ảnh

`Resources/anion.json` chứa ái lực electron lần đầu của 54 nguyên tố, đơn vị eV. `charge: 0` chỉ nguyên tử trung hòa trước khi nhận electron. `predicted` đánh dấu giá trị dự đoán trong bảng nguồn, `boundAnion` đánh dấu giá trị ái lực dương trong dữ liệu. Các giá trị được đổi từ bảng kJ/mol đã làm tròn. Chưa nối dữ liệu này vào mô phỏng bắt electron.

- JSON `image` trỏ avatar trong `Resources/avt` để CreativeBar hiển thị.
- JSON `meshImage` trỏ texture riêng trong `Resources/Mesh` để `ParticleView` áp lên mesh.
- Các đường dẫn là relative từ `Assets/Resources`, không gồm phần mở rộng.

## Thời gian, photon và giới hạn hiện tại

- Panel speed: `0.0005–25000 as/s`, nhập tối đa 5 chữ số thập phân. 1000 as/s tương ứng 1 fs simulation mỗi giây thực.
- Elapsed time và các bước mô phỏng dùng cùng giới hạn frame delta `1/30 s`; thời gian hiển thị tới 9 chữ số thập phân fs.
- Photon dùng `λ = hc/E` (`hc = 12398.42 eV·Å`); bước sóng vẽ nhân `waveScale` rồi clamp 0.5–50 Å. Tốc độ là `c = 2997.92458 Å/fs`; `outsideMargin` mặc định 10 Å.
- AtomCloud trong SampleScene tính bán kính từ CDF tổng hợp các orbital để vỏ hiển thị chứa 99% xác suất electron; 1% đuôi xác suất vẫn có thể render ngoài vỏ. `atom.radius` tiếp tục đặt kích thước dùng cho va chạm.
- `atoms.json` thống nhất bán kính tính toán Clementi cho H–Xe theo WebElements, đổi từ pm sang Å. Giá trị là mốc cực đại phân bố xuyên tâm ngoài cùng, dùng làm mốc scale và bán kính va chạm quy ước. Vỏ xác suất 99% được tính riêng.
- Quang ion hóa trong sandbox đọc ngưỡng từ `Resources/ion.json`, dữ liệu được nhóm theo nguyên tố (`z`, `symbol`) với mảng `thresholds` (`charge`, `energyEv`). Dữ liệu hiện tại bao phủ Z=1–54; một số trạng thái điện tích cao dựa trên dữ liệu lý thuyết hoặc bán thực nghiệm. Thiếu ngưỡng thì `IonizationCatalog` trả `PositiveInfinity`, nên ion đó chưa hấp thụ photon; giới hạn điện tích tối đa theo số electron là Z.
- Proton/neutron trong AtomReal được lấy mẫu lại từ phân bố gần đúng và để lại tàn ảnh dạng sphere; chưa mô phỏng lực hạt nhân/Coulomb hay động lực học. Electron được lấy mẫu theo orbital. Zoom camera giữ nguyên tọa độ hạt và khoảng cách giữa chúng; marker electron được hiển thị nhỏ để dễ nhận biết ở xa. Mô phỏng hợp hạch chưa được triển khai.
- ParticleSimulation trong SampleScene chỉ tính lực Coulomb giữa particle; chưa có lực từ, trường điện từ biến thiên theo thời gian, hoặc tương tác mạnh/yếu.
- Launch velocity UI hiện được `ParticleLauncher` dùng; panel còn có wall-loss 0–1 và Space pause/resume nếu không nhập text.

## Mở project

Trong Unity Hub, mở `E:\ExtendProject\AtomicSandboxUnity\My project` — thư mục chứa `Assets`, `Packages` và `ProjectSettings`.

Ô search và ô nhập tham số chỉ nhận bàn phím sau khi nhấp đúp. Nhấp ra ngoài, Enter hoặc Escape kết thúc nhập.

## Snapshot toàn bộ C# scripts

Các khối sau được đồng bộ trực tiếp từ tất cả **33 file .cs** đang có dưới Assets.
Chỉnh sửa file nguồn rồi làm mới snapshot này.

### "Assets/Catalog/AtomCatalog.cs"

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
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
    [Serializable] class AtomList { public AtomDef[] atoms; }
    static AtomDef[] all;

    public static AtomDef[] All()
    {
        all ??= JsonUtility.FromJson<AtomList>(Resources.Load<TextAsset>("atoms").text).atoms;
        return all;
    }

    public static AtomDef Find(string id) => Array.Find(All(),
        a => string.Equals(a.id, id, StringComparison.OrdinalIgnoreCase));

    public static Atom Create(ParticleDef definition)
    {
        if (definition == null) return null;
        var atom = Find(string.IsNullOrEmpty(definition.atomId) ? definition.id : definition.atomId);
        if (atom == null) return null;
        return new Atom(atom)
        {
            Id = definition.id, DisplayName = atom.id, Mass = definition.mass,
            Charge = definition.charge, Diameter = definition.displayDiameter,
            MeshImagePath = definition.meshImage
        };
    }

    /// Chọn phân lớp còn chỗ và ưu tiên orbital trống trước khi ghép spin.
    public static OrbitalDef ExtraElectron(AtomDef atom,
        IReadOnlyList<(int n, int l, int m)> added = null)
    {
        if (atom?.orbitals == null || atom.orbitals.Length == 0) return null;
        added ??= Array.Empty<(int n, int l, int m)>();
        var os = atom.orbitals;
        int Occupied(int shellN, int angularL, int magneticM) =>
            os.Where(o => o.n == shellN && o.l == angularL && o.m == magneticM).Sum(o => o.count)
            + added.Count(o => o.n == shellN && o.l == angularL && o.m == magneticM);
        int ShellCount(int shellN, int angularL) =>
            Enumerable.Range(-angularL, 2 * angularL + 1).Sum(magnetic => Occupied(shellN, angularL, magnetic));

        var shells = os.Select(o => (o.n, o.l)).Concat(added.Select(o => (o.n, o.l)))
            .Distinct().Where(s => ShellCount(s.n, s.l) < 2 * (2 * s.l + 1))
            .OrderByDescending(s => s.n).ThenByDescending(s => s.l).ToList();
        int n = 0, l = 0;
        if (shells.Count > 0) (n, l) = shells[0];
        else
        {
            // Phân lớp tiếp theo theo thứ tự n+l khi mọi phân lớp hiện có đã đầy.
            for (int sum = 1; sum <= 10 && n == 0; sum++)
            for (int shell = 1; shell <= 7; shell++)
            {
                int angular = sum - shell;
                if (angular < 0 || angular > 3 || angular >= shell) continue;
                if (ShellCount(shell, angular) < 2 * (2 * angular + 1))
                { n = shell; l = angular; break; }
            }
        }
        if (n == 0) return null;
        int m = Enumerable.Range(-l, 2 * l + 1)
            .OrderBy(candidate => Occupied(n, l, candidate) == 0 ? 0 :
                Occupied(n, l, candidate) == 1 ? 1 : 2).First();
        var same = os.FirstOrDefault(o => o.n == n && o.l == l);
        var outer = os.OrderBy(o => o.n).ThenBy(o => o.l).Last();
        return new OrbitalDef { n = n, l = l, m = m, count = Occupied(n, l, m),
            zeff = same != null ? same.zeff : outer.zeff };
    }
}
```

### "Assets/Catalog/AtomColorCatalog.cs"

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

### "Assets/Catalog/IonizationCatalog.cs"

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class IonizationEntry
{
    public int charge;
    public float energyEv;
}

[Serializable]
public class ElementIonizationData
{
    public int z;
    public string symbol;
    public IonizationEntry[] thresholds;
}

public static class IonizationCatalog
{
    [Serializable]
    class IonizationList
    {
        public string energyUnit;
        public string chargeMeaning;
        public string sourceNote;
        public ElementIonizationData[] elements;
    }

    static Dictionary<(int z, int charge), float> energies;

    public static int MaxIonCharge(int z) => Mathf.Max(0, z);

    /// Returns the energy needed to change charge q to q+1, or positive infinity when no entry exists.
    public static float IonizationEnergy(int z, int q)
    {

        if (q == -1) return Affinity(z);
        Load();
        return energies.TryGetValue((z, q), out float energy)
            ? energy
            : float.PositiveInfinity;
    }

    static void Load()
    {
        if (energies != null) return;

        energies = new Dictionary<(int z, int charge), float>();
        TextAsset file = Resources.Load<TextAsset>("cation");
        if (!file)
        {
            Debug.LogError("Ionization data file 'Resources/cation.json' was not found.");
            return;
        }

        IonizationList data = JsonUtility.FromJson<IonizationList>(file.text);
        if (data?.elements == null)
        {
            Debug.LogError("Ionization data file has no 'elements' array.");
            return;
        }

        foreach (ElementIonizationData element in data.elements)
        {
            if (element == null || element.z < 1 || element.thresholds == null)
            {
                Debug.LogWarning("Ignored an invalid ionization element.");
                continue;
            }

            foreach (IonizationEntry threshold in element.thresholds)
            {
                if (threshold == null || threshold.charge < 0 || threshold.charge >= element.z || threshold.energyEv <= 0f)
                {
                    Debug.LogWarning($"Ignored an invalid ionization threshold for Z={element.z}.");
                    continue;
                }

                var key = (element.z, threshold.charge);
                if (energies.ContainsKey(key))
                    Debug.LogWarning($"Duplicate ionization threshold for Z={element.z}, charge={threshold.charge}; keeping the first value.");
                else
                    energies.Add(key, threshold.energyEv);
            }
        }

        Debug.Log($"Loaded {energies.Count} ionization threshold(s) from Resources/cation.json.");
    }

    [Serializable]
    class AnionEntry
    {
        public int z;
        public float affinityEv;
        public bool boundAnion;
        public float temporarySecondAttachmentCostEv;
        public float temporaryLifetimeFs;
    }

    [Serializable]
    class AnionList
    {
        public AnionEntry[] elements;
        public MetastableAnion[] metastableAnions;
    }

    [Serializable]
    public class MetastableAnion
    {
        public int z;
        public string state;
        public float lifetimeUs, lifetimeUncertaintyUs, bindingToExcitedParentEv, resonanceEnergyEv;
        public OrbitalDef[] subshells;
    }

    // Phân bố electron theo phân lớp đã ghi; zeff và hướng orbital chỉ dùng để vẽ.
    public static List<OrbitalDef> DisplayMetastableOrbitals(AtomDef atom, MetastableAnion state)
    {
        var result = new List<OrbitalDef>();
        if (state.subshells == null) return result;
        foreach (var shell in state.subshells)
        {
            float zeff = 1f;
            foreach (var original in atom.orbitals)
                if (original.n == shell.n && original.l == shell.l) { zeff = original.zeff; break; }
            int degeneracy = 2 * shell.l + 1;
            for (int m = -shell.l; m <= shell.l; m++)
            {
                int count = shell.count / degeneracy + (m + shell.l < shell.count % degeneracy ? 1 : 0);
                if (count == 0) continue;
                result.Add(new OrbitalDef { n = shell.n, l = shell.l, m = m, count = count, zeff = zeff });
            }
        }
        return result;
    }

    static Dictionary<int, float> affinities;
    static Dictionary<int, (float cost, float lifetime)> temporaryAnions;
    static Dictionary<int, MetastableAnion> metastable;

    public static bool TryGetMetastable(int z, out MetastableAnion state)
    {
        Affinity(z);
        return metastable.TryGetValue(z, out state);
    }

    public static bool TryGetExtraOrbital(AtomDef atom, List<(int n, int l, int m)> added,
        out int n, out int l, out int m, out int occupied, out float effectiveZ)
    {
        n = l = m = occupied = 0;
        effectiveZ = 0f;
        float affinity = Affinity(atom.protons);
        if (float.IsInfinity(affinity) && !TryGetMetastable(atom.protons, out _)) return false;
        OrbitalDef orbital = AtomCatalog.ExtraElectron(atom, added);
        if (orbital == null) return false;
        n = orbital.n; l = orbital.l; m = orbital.m;
        occupied = orbital.count; effectiveZ = orbital.zeff;
        return true;
    }

    /// Tham số minh họa cho trạng thái cộng hưởng, không phải ái lực đo được.
    public static bool TryGetTemporaryAnion(int z, out float cost, out float lifetime)
    {
        Affinity(z);
        if (temporaryAnions.TryGetValue(z, out var entry))
        {
            cost = entry.cost;
            lifetime = entry.lifetime;
            return true;
        }
        cost = lifetime = 0f;
        return false;
    }

    static float Affinity(int z)
    {
        if (affinities == null)
        {
            affinities = new Dictionary<int, float>();
            temporaryAnions = new Dictionary<int, (float, float)>();
            metastable = new Dictionary<int, MetastableAnion>();
            TextAsset file = Resources.Load<TextAsset>("anion");
            if (!file)
                Debug.LogError("Missing Resources/anion.json.");
            else
            {
                AnionList data = JsonUtility.FromJson<AnionList>(file.text);
                if (data?.metastableAnions != null)
                    foreach (var state in data.metastableAnions)
                        if (state != null && state.z > 0 && state.lifetimeUs > 0f &&
                            state.resonanceEnergyEv > 0f && state.bindingToExcitedParentEv > 0f)
                            metastable[state.z] = state;
                if (data?.elements != null)
                    foreach (AnionEntry a in data.elements)
                    {
                        if (a == null) continue;
                        if (a.boundAnion && a.affinityEv > 0f)
                            affinities[a.z] = a.affinityEv;
                        if (a.boundAnion && a.temporarySecondAttachmentCostEv > 0f && a.temporaryLifetimeFs > 0f)
                            temporaryAnions[a.z] = (a.temporarySecondAttachmentCostEv, a.temporaryLifetimeFs);
                    }
            }
        }

        return affinities.TryGetValue(z, out float ea) ? ea : float.PositiveInfinity;
    }
}
```

### "Assets/Catalog/MoleculeCatalog.cs"

```csharp
using System;
using UnityEngine;

[Serializable] public class MoleculeDefinition
{
    public string id, formula;
    public MoleculeSite[] atoms;
    public MoleculeLink[] bonds;
}
[Serializable] public class MoleculeSite
{
    public string atom;
    public float x, y, z;
    public Vector3 Position => new Vector3(x, y, z);
}
[Serializable] public class MoleculeLink { public int a, b, order = 1; }

public static class MoleculeCatalog
{
    [Serializable] class Data { public MoleculeDefinition[] molecules; }
    static MoleculeDefinition[] entries;
    public static MoleculeDefinition[] All()
    {
        if (entries != null) return entries;
        var file = Resources.Load<TextAsset>("molecule");
        entries = file ? JsonUtility.FromJson<Data>(file.text)?.molecules : null;
        return entries ??= Array.Empty<MoleculeDefinition>();
    }
    public static MoleculeDefinition Find(string id)
    {
        if (id == null || !id.StartsWith("mol~", StringComparison.Ordinal)) return null;
        return Array.Find(All(), m => m.id == id.Substring(4));
    }
}
```

### "Assets/Catalog/ParticleCatalog.cs"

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
        var molecule = MoleculeCatalog.Find(id);
        if (molecule?.atoms != null && molecule.atoms.Length > 0)
        {
            var first = AtomCatalog.Find(molecule.atoms[0].atom);
            if (first == null) return null;
            return new ParticleDef { id = id, atomId = first.id, label = molecule.formula,
                family = "molecule", mass = first.mass, charge = 0f, displayDiameter = first.radius * 2f };
        }
        if (id != null && id.StartsWith("species~", StringComparison.Ordinal))
            return IonSpeciesCatalog.FindParticle(id);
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

[Serializable]
public class IonSpecies
{
    public int z, charge;
    public string atomId, symbol, context;
    public float decayMeanFs, decayEnergyEv;
    public string CardId => $"species~{z}~{charge}";
    public string Formula
    {
        get
        {
            const string digits = "⁰¹²³⁴⁵⁶⁷⁸⁹";
            int magnitude = Mathf.Abs(charge);
            return symbol + (magnitude == 1 ? "" : digits[magnitude].ToString())
                + (charge > 0 ? "⁺" : "⁻");
        }
    }
}

public static class IonSpeciesCatalog
{
    [Serializable] class SpeciesList { public IonSpecies[] species; }
    static IonSpecies[] positive, negative;

    static IonSpecies[] Load(string resource)
    {
        var file = Resources.Load<TextAsset>(resource);
        if (!file) return Array.Empty<IonSpecies>();
        return JsonUtility.FromJson<SpeciesList>(file.text)?.species ?? Array.Empty<IonSpecies>();
    }

    public static IonSpecies[] All(bool anions)
    {
        if (anions) return negative ??= Load("anion_list");
        return positive ??= Load("cation_list");
    }

    public static ParticleDef FindParticle(string id)
    {
        foreach (bool anions in new[] { false, true })
        foreach (var species in All(anions))
        {
            if (species.CardId != id) continue;
            var atom = AtomCatalog.Find(species.atomId);
            if (atom == null) return null;
            return new ParticleDef
            {
                id = atom.id, atomId = atom.id, label = species.Formula, family = "atom",
                mass = atom.mass, charge = species.charge, displayDiameter = 2f * atom.radius
            };
        }
        return null;
    }

    public static void InitializeDecay(string cardId, Particle particle)
    {
        if (cardId == null || !cardId.StartsWith("species~", StringComparison.Ordinal)) return;
        foreach (var species in All(true))
        {
            if (species.CardId != cardId || species.decayMeanFs <= 0f || species.decayEnergyEv <= 0f) continue;
            particle.TemporaryAnionEnergyEv = species.decayEnergyEv;
            particle.TemporaryAnionRemainingFs = -species.decayMeanFs
                * Mathf.Log(Mathf.Clamp(UnityEngine.Random.value, 0.000001f, 0.999999f));
            return;
        }
    }
}
```

### "Assets/Scripts/Core/UnitFormatter.cs"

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

### "Assets/Scripts/Model/Atom.cs"

```csharp
using UnityEngine;
using System.Collections.Generic;

public class Atom : Particle
{
    public readonly AtomDef Def;
    public Molecule Molecule;
    public readonly List<Atom> Neighbors = new();
    public readonly Dictionary<Atom, int> Orders = new();   // bậc của từng liên kết
    public readonly HashSet<Atom> CooledNeighbors = new();
    public Vector3[] LonePairs;
    public bool TetrahedralSeeded;
    public Atom Partner => Neighbors.Count > 0 ? Neighbors[0] : null;
    public bool BondStable;

    public Atom(AtomDef def) => Def = def;

    // Gần đúng cho nguyên tố nhóm chính. O⁻ = 1, N⁺ = 4, O⁺ = 3.
    public int Valence
    {
        get
        {
            int q = Mathf.RoundToInt(Charge);
            if (Def.protons <= 2) return Def.protons == 1 && q == 0 ? 1 : 0;
            int e = Def.outerElectrons - q;
            return e <= 4 ? Mathf.Max(0, e) : Mathf.Max(0, 8 - e);
        }
    }

    public int UsedValence
    {
        get
        {
            int sum = 0;
            foreach (var order in Orders.Values) sum += order;
            return sum;
        }
    }

    public int FreeValence => Mathf.Max(0, Valence - UsedValence);

    static bool Pulls(Atom a) => a.Def.protons == 8 || a.Def.protons == 9;

    public int Capacity(Atom partner)
    {
        if (Mathf.RoundToInt(Charge) == 0 && Pulls(partner))
        {
            if (Def.protons == 16) return 6;
            if (Def.protons == 15) return 5;
        }
        return Valence;
    }

    public int FreeToward(Atom partner) => Mathf.Max(0, Capacity(partner) - UsedValence);

    public bool OverValence
    {
        get
        {
            int max = Valence;
            foreach (var n in Neighbors) max = Mathf.Max(max, Capacity(n));
            return UsedValence > max;
        }
    }
}
```

### "Assets/Scripts/Model/AtomRadii.cs"

```csharp
using UnityEngine;

/// Bán kính hiệu dụng theo điện tích, tính bằng Å.
/// Giá trị ion tham khảo gần đúng cho số phối trí 6.
public static class AtomRadii
{
    public static float Radius(AtomDef atom, float charge)
    {
        int q = Mathf.RoundToInt(charge);
        if (q == 0) return Mathf.Max(0.01f, atom.radius);
        float known = (atom.protons, q) switch
        {
            (3, 1) => 0.76f, (11, 1) => 1.02f, (19, 1) => 1.38f,
            (12, 2) => 0.72f, (20, 2) => 1.00f, (13, 3) => 0.535f,
            (9, -1) => 1.33f, (17, -1) => 1.81f, (35, -1) => 1.96f,
            (53, -1) => 2.20f, (8, -2) => 1.40f,
            _ => 0f
        };
        if (known > 0f) return known;
        // Ước lượng cho trạng thái chưa có trong bảng.
        float factor = q > 0 ? Mathf.Pow(0.8f, q) : Mathf.Pow(1.15f, -q);
        return Mathf.Max(0.01f, atom.radius * Mathf.Clamp(factor, 0.2f, 2.5f));
    }
}
```

### "Assets/Scripts/Model/BondAngles.cs"

```csharp
using System.Collections.Generic;
using UnityEngine;

/// Góc liên kết từ lực đẩy giữa các miền electron (mô hình VSEPR cổ điển, minh hoạ).
/// Miền liên kết nằm theo hướng tới hàng xóm, cặp electron riêng tự xoay quanh tâm.
public static class BondAngles
{
    const float EvPerUnit = 103.64f;
    const float Strength = 9f;       // eV, cho độ cứng uốn H2O cỡ vài eV/rad²
    const float LoneWeight = 1.25f;  // khớp H2O ≈ 104.4°, NH3 ≈ 106.7°

    static readonly Dictionary<(int bonds, int lone), float> minima = new();

    // Mỗi bộ H–C=C–H đóng góp thế năng xoắn. Tổng bốn bộ có V = 4 eV.
    public static void ApplyTorsion(Atom a, Atom b)
    {
        if (a.Def.protons != 6 || b.Def.protons != 6 ||
            Molecule.BondOrder(a, b) != 2 || a.Neighbors.Count != 3 || b.Neighbors.Count != 3) return;
        foreach (var i in a.Neighbors)
        {
            if (i.Def.protons != 1) continue;
            foreach (var l in b.Neighbors)
                if (l.Def.protons == 1) Torsion(i, a, b, l, 1f);
        }
    }

    static void Torsion(Atom i, Atom j, Atom k, Atom l, float v)
    {
        Vector3 f = i.Position - j.Position, g = j.Position - k.Position, h = l.Position - k.Position;
        Vector3 a = Vector3.Cross(f, g), b = Vector3.Cross(h, g);
        float a2 = a.sqrMagnitude, b2 = b.sqrMagnitude, length = g.magnitude;
        if (a2 < 1e-6f || b2 < 1e-6f || length < 1e-6f) return;
        float phi = Mathf.Atan2(Vector3.Dot(Vector3.Cross(b, a), g) / length, Vector3.Dot(a, b));
        float derivative = v * Mathf.Sin(2f * phi) / EvPerUnit;
        Vector3 di = -length / a2 * a, dl = length / b2 * b;
        Vector3 s = Vector3.Dot(f, g) / (a2 * length) * a
                  - Vector3.Dot(h, g) / (b2 * length) * b;
        i.AddForce(-derivative * di);
        l.AddForce(-derivative * dl);
        j.AddForce(-derivative * (-di + s));
        k.AddForce(-derivative * (-dl - s));
    }

    static int LoneCount(Atom a) => a.Def.protons <= 2 ? 0
        : Mathf.Max(0, (a.Def.outerElectrons - Mathf.RoundToInt(a.Charge) - a.UsedValence) / 2);

    static float Weight(int i, int bonds) => i < bonds ? 1f : LoneWeight;

    /// Gọi mỗi bước mô phỏng, sau vòng lực cặp và trước Kick.
    public static void Apply(Atom center)
    {
        int bonds = center.Neighbors.Count;
        if (bonds != 4) center.TetrahedralSeeded = false;
        // Bốn liên kết trong một mặt phẳng có thể giữ nguyên mặt phẳng mãi.
        // Nhiễu nhỏ theo pháp tuyến cho phép cấu hình tứ diện hình thành.
        if (bonds == 4 && center.UsedValence == 4 && LoneCount(center) == 0 && !center.TetrahedralSeeded)
        {
            center.TetrahedralSeeded = true;
            Vector3 origin = center.Position;
            Vector3 normal = Vector3.Cross(center.Neighbors[0].Position - origin,
                                            center.Neighbors[1].Position - origin);
            if (normal.sqrMagnitude < 1e-6f)
                normal = Vector3.Cross(center.Neighbors[0].Position - origin,
                                       center.Neighbors[2].Position - origin);
            if (normal.sqrMagnitude > 1e-6f)
            {
                normal.Normalize();
                bool planar = true;
                foreach (var n in center.Neighbors)
                    if (Mathf.Abs(Vector3.Dot((n.Position - origin).normalized, normal)) > 0.001f)
                        planar = false;
                if (planar)
                {
                    var order = new List<Atom>(center.Neighbors);
                    Vector3 tangent = Vector3.Cross(normal, center.Neighbors[0].Position - origin).normalized;
                    Vector3 radial = Vector3.Cross(tangent, normal);
                    order.Sort((a, b) => Mathf.Atan2(Vector3.Dot(a.Position - origin, tangent), Vector3.Dot(a.Position - origin, radial))
                        .CompareTo(Mathf.Atan2(Vector3.Dot(b.Position - origin, tangent), Vector3.Dot(b.Position - origin, radial))));
                    Vector3 shift = Vector3.zero;
                    float mass = center.Mass;
                    for (int i = 0; i < 4; i++)
                    {
                        Vector3 delta = normal * (i % 2 == 0 ? 0.02f : -0.02f);
                        order[i].Position += delta;
                        shift += delta * order[i].Mass;
                        mass += order[i].Mass;
                    }
                    if (mass > 0f)
                    {
                        shift /= mass;
                        center.Position -= shift;
                        foreach (var n in order) n.Position -= shift;
                    }
                }
            }
        }
        if (bonds < 2) return;
        Vector3[] u = Domains(center);

        for (int i = 0; i < bonds; i++)
        {
            Atom n = center.Neighbors[i];
            float r = Vector3.Distance(n.Position, center.Position);
            if (r < 0.1f) continue;
            // Chỉ lấy thành phần tiếp tuyến: độ dài liên kết đã do thế Morse lo.
            Vector3 push = Vector3.ProjectOnPlane(Repulsion(u, i, bonds), u[i]);
            Vector3 force = push * (Strength / r / EvPerUnit);
            n.AddForce(force);
            center.AddForce(-force);   // bảo toàn động lượng
        }
    }

    /// Năng lượng uốn (eV), bằng 0 ở hình học cân bằng.
    public static float EnergyEv(Atom center)
    {
        int bonds = center.Neighbors.Count;
        if (bonds < 2) return 0f;
        return Strength * (Sum(Domains(center), bonds) - Minimum(bonds, LoneCount(center)));
    }

    static Vector3[] Domains(Atom center)
    {
        int bonds = center.Neighbors.Count, lone = LoneCount(center);
        if (center.LonePairs == null || center.LonePairs.Length != lone)
        {
            center.LonePairs = new Vector3[lone];
            for (int i = 0; i < lone; i++) center.LonePairs[i] = Random.onUnitSphere;
        }

        var u = new Vector3[bonds + lone];
        for (int i = 0; i < bonds; i++)
            u[i] = (center.Neighbors[i].Position - center.Position).normalized;
        center.LonePairs.CopyTo(u, bonds);

        Relax(u, bonds, bonds, 4);   // chỉ cặp riêng được di chuyển
        for (int i = 0; i < lone; i++) center.LonePairs[i] = u[bonds + i];
        return u;
    }

    static Vector3 Repulsion(Vector3[] u, int i, int bonds)
    {
        Vector3 sum = Vector3.zero;
        for (int j = 0; j < u.Length; j++)
        {
            if (j == i) continue;
            Vector3 d = u[i] - u[j];
            float m = Mathf.Max(d.magnitude, 0.2f);
            sum += d * (Weight(i, bonds) * Weight(j, bonds) / (m * m * m));
        }
        return sum;
    }

    static void Relax(Vector3[] u, int firstFree, int bonds, int iterations)
    {
        for (int k = 0; k < iterations; k++)
            for (int i = firstFree; i < u.Length; i++)
            {
                Vector3 step = Vector3.ProjectOnPlane(Repulsion(u, i, bonds), u[i]) * 0.1f;
                u[i] = (u[i] + Vector3.ClampMagnitude(step, 0.2f)).normalized;
            }
    }

    static float Sum(Vector3[] u, int bonds)
    {
        float e = 0f;
        for (int i = 0; i < u.Length; i++)
            for (int j = i + 1; j < u.Length; j++)
                e += Weight(i, bonds) * Weight(j, bonds) / Mathf.Max(Vector3.Distance(u[i], u[j]), 0.2f);
        return e;
    }

    static float Minimum(int bonds, int lone)
    {
        if (minima.TryGetValue((bonds, lone), out float e)) return e;
        var u = new Vector3[bonds + lone];
        for (int i = 0; i < u.Length; i++)   // điểm đầu cố định, rải đều trên mặt cầu
        {
            float y = 1f - 2f * (i + 0.5f) / u.Length;
            float s = Mathf.Sqrt(1f - y * y), a = i * 2.39996323f;
            u[i] = new Vector3(Mathf.Cos(a) * s, y, Mathf.Sin(a) * s);
        }
        Relax(u, 0, bonds, 400);
        return minima[(bonds, lone)] = Sum(u, bonds);
    }
}
```

### "Assets/Scripts/View/Atom/MoleculeRealView.cs"

```csharp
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
        if (root) Destroy(root.gameObject);
        if (material) Destroy(material);
        if (nucleusMaterial) Destroy(nucleusMaterial);
        if (axisMaterial) Destroy(axisMaterial);
        if (panelTexture) Destroy(panelTexture);
    }
}
```

### "Assets/Scripts/Model/MolecularForces.cs"

```csharp
using UnityEngine;

/// Thế Morse theo từng bậc liên kết. Số liệu xấp xỉ.
public static class MolecularForces
{
    const float EvPerUnit = 103.64f;
    const float Cutoff = 3f;          // bội số của r0
    const float BondRange = 1.25f;    // bội số của r0
    const float CoulombK = 0.138935f;
    const float CoulombSoft = 0.2f;

    // Lõi đẩy xấp xỉ cho hai ion độc lập. Bán kính cộng hóa trị chỉ là
    // đại diện khi chưa có bán kính ion theo điện tích và số phối trí.
    static bool IonicCore(Atom a, Atom b, float r, out float energy, out float force)
    {
        energy = force = 0f;
        if (a.Charge == 0f || b.Charge == 0f ||
            (a.Molecule != null && a.Molecule == b.Molecule)) return false;
        float r0 = Mathf.Max(0.6f, AtomRadii.Radius(a.Def, a.Charge) + AtomRadii.Radius(b.Def, b.Charge));
        float rho = Mathf.Clamp(0.15f * r0, 0.15f, 0.5f);
        float softened = r0 * r0 + CoulombSoft * CoulombSoft;
        // Cân bằng hút Coulomb tại r0 cho cặp trái dấu.
        float f0 = CoulombK * Mathf.Abs(a.Charge * b.Charge) * r0
                   / (softened * Mathf.Sqrt(softened));
        force = f0 * Mathf.Exp((r0 - r) / rho);
        energy = force * rho;
        return true;
    }

    public static Vector3 IonicCoreForce(Atom a, Atom b)
    {
        Vector3 d = a.Position - b.Position;
        float r = d.magnitude;
        if (r < 0.0001f || !IonicCore(a, b, r, out _, out float force)) return Vector3.zero;
        return d * (force / r);
    }

    public static float IonicCoreEnergyEv(Atom a, Atom b)
    {
        IonicCore(a, b, Vector3.Distance(a.Position, b.Position), out float energy, out _);
        return energy * EvPerUnit;
    }

    // Bán kính cộng hoá trị (Å), dùng cho cặp không có trong bảng.
    static float Radius(Atom a) => a.Def.protons switch
    {
        1 => 0.31f, 6 => 0.76f, 7 => 0.71f, 8 => 0.66f,
        9 => 0.57f, 14 => 1.11f, 15 => 1.07f, 16 => 1.05f,
        17 => 1.02f, 35 => 1.20f, 53 => 1.39f,
        _ => Mathf.Clamp(a.Def.radius * 0.65f, 0.4f, 2.5f)
    };

    // (Z nhỏ, Z lớn, bậc) -> (độ dài Å, độ sâu eV)
    static void Parameters(Atom a, Atom b, int order, out float r0, out float depth)
    {
        int z1 = Mathf.Min(a.Def.protons, b.Def.protons);
        int z2 = Mathf.Max(a.Def.protons, b.Def.protons);
        (r0, depth) = (z1, z2, order) switch
        {
            (1, 1, 1) => (0.741f, 4.75f),
            (1, 6, 1) => (1.09f, 4.3f),
            (1, 7, 1) => (1.01f, 4.0f),
            (1, 8, 1) => (0.96f, 4.8f),
            (1, 9, 1) => (0.92f, 5.9f),
            (1, 17, 1) => (1.27f, 4.5f),
            (6, 6, 1) => (1.54f, 3.6f), (6, 6, 2) => (1.34f, 6.3f), (6, 6, 3) => (1.20f, 8.7f),
            (6, 7, 1) => (1.47f, 3.0f), (6, 7, 2) => (1.28f, 6.4f), (6, 7, 3) => (1.16f, 9.2f),
            (6, 8, 1) => (1.43f, 3.7f), (6, 8, 2) => (1.21f, 7.7f), (6, 8, 3) => (1.13f, 11.1f),
            (7, 7, 1) => (1.45f, 1.7f), (7, 7, 2) => (1.25f, 4.3f), (7, 7, 3) => (1.10f, 9.8f),
            (7, 8, 1) => (1.40f, 2.1f), (7, 8, 2) => (1.21f, 6.3f),
            (8, 8, 1) => (1.48f, 1.5f), (8, 8, 2) => (1.21f, 5.1f),
            (8, 16, 1) => (1.57f, 3.7f), (8, 16, 2) => (1.43f, 5.4f),
            (9, 9, 1) => (1.42f, 1.6f),
            (17, 17, 1) => (1.99f, 2.5f),
            _ => ((Radius(a) + Radius(b)) * (1f - 0.1f * (order - 1)), 2f * order)
        };
    }

    static float Alpha(float r0) => 1.944f * 0.741f / r0;

    static float Morse(float r, float r0, float depth)
    {
        float x = Mathf.Exp(Mathf.Min(12f, -Alpha(r0) * (r - r0)));
        return depth * ((1f - x) * (1f - x) - 1f);
    }

    // Đã liên kết: bậc đang có. Chưa: bậc có thể tạo. 0 = chỉ đẩy.
    static int PairOrder(Atom a, Atom b)
    {
        if (a.Orders.TryGetValue(b, out int order)) return order;
        if (a.Charge != 0f && b.Charge != 0f) return 0; // Không tạo liên kết giữa hai ion.
        // Hai nguyên tử chưa nối trong cùng phân tử vẫn có thể đóng vòng.
        // Khi đóng vòng, tạo liên kết đơn trước nếu cả hai còn hóa trị.
        if (a.Molecule != null && a.Molecule == b.Molecule)
            return Mathf.Min(1, Mathf.Min(a.FreeToward(b), b.FreeToward(a)));
        return Mathf.Min(3, Mathf.Min(a.FreeToward(b), b.FreeToward(a)));
    }

    public static void Unbind(Particle p)
    {
        if (p is Atom atom) Molecule.Detach(atom);
    }

    /// Thế của một cặp, khớp đúng với lực trong Apply.
    public static float EnergyEv(Atom a, Atom b)
    {
        if (a.Charge != 0f && b.Charge != 0f && !a.Orders.ContainsKey(b)) return 0f;
        int order = PairOrder(a, b);
        Parameters(a, b, Mathf.Max(1, order), out float r0, out float depth);
        float r = Vector3.Distance(a.Position, b.Position);
        if (order > 0) return r > Cutoff * r0 ? 0f : Morse(r, r0, depth);
        return r < r0 ? Morse(r, r0, depth) + depth : 0f;
    }

    /// Trả về năng lượng (eV) phát ra dưới dạng photon.
    public static float Apply(Particle a, Particle b, bool canRadiate)
    {
        if (a is not Atom x || b is not Atom y) return 0f;

        bool bonded = x.Orders.ContainsKey(y);
        if (bonded && x.Charge * y.Charge > 0f)
        {
            Molecule.Unlink(x, y);
            return 0f;
        }
        // Mất hoá trị (ion hoá, nhận electron): tháo, bước sau tự nối lại với bậc thấp hơn.
        if (bonded && (x.OverValence || y.OverValence))
        {
            Molecule.Unlink(x, y);
            return 0f;
        }
        if (!bonded && x.Charge != 0f && y.Charge != 0f) return 0f;

        int order = PairOrder(x, y);
        Parameters(x, y, Mathf.Max(1, order), out float r0, out float depth);
        Vector3 d = a.Position - b.Position;
        float r = d.magnitude;
        if (bonded && r > Cutoff * r0)
        {
            Molecule.Unlink(x, y);
            return 0f;
        }
        if (r < 0.0001f || (order == 0 ? r >= r0 : r > Cutoff * r0)) return 0f;

        if (!bonded && order > 0 && r < BondRange * r0)
        {
            new Molecule(x, y, order);
            bonded = true;
            Debug.Log($"Bond {x.Def.symbol}-{y.Def.symbol}, order {order}");
        }

        float alpha = Alpha(r0);
        float exp = Mathf.Exp(Mathf.Min(12f, -alpha * (r - r0)));
        Vector3 force = -2f * alpha * depth / EvPerUnit * exp * (1f - exp) * d / r;
        a.AddForce(force);
        b.AddForce(-force);

        if (!canRadiate || !bonded) return 0f;

        // Còn hoá trị ở cả hai đầu thì nâng bậc, phần thế giảm được phát ra.
        int higher = Mathf.Min(3, order + Mathf.Min(x.FreeToward(y), y.FreeToward(x)));
        if (higher > order)
        {
            Parameters(x, y, higher, out float r1, out float depth1);
            float drop = Morse(r, r0, depth) - Morse(r, r1, depth1);
            if (r < BondRange * r1 && drop > 0.05f)
            {
                x.Orders[y] = y.Orders[x] = higher;
                x.CooledNeighbors.Remove(y);
                y.CooledNeighbors.Remove(x);
                return drop;
            }
        }

        // Làm nguội một lần gần đáy giếng để cặp bị bắt lại.
        Vector3 v = a.Velocity - b.Velocity;
        if (r > 1.1f * r0 || Vector3.Dot(d, v) >= 0f || x.CooledNeighbors.Contains(y)) return 0f;
        float total = a.Mass + b.Mass;
        float ke = 0.5f * a.Mass * b.Mass / total * v.sqrMagnitude * EvPerUnit;
        float remaining = -depth + Mathf.Min(0.3f, depth * 0.1f) - Morse(r, r0, depth);
        if (remaining < 0f || ke - remaining < 0.05f || ke - remaining > depth + 1f) return 0f;
        Vector3 center = (a.Velocity * a.Mass + b.Velocity * b.Mass) / total;
        v *= Mathf.Sqrt(remaining / ke);
        a.Velocity = center + v * (b.Mass / total);
        b.Velocity = center - v * (a.Mass / total);
        x.BondStable = y.BondStable = true;
        x.CooledNeighbors.Add(y);
        y.CooledNeighbors.Add(x);
        return ke - remaining;
    }
}
```

### "Assets/Scripts/Model/Molecule.cs"

```csharp
using System.Collections.Generic;
using System.Linq;

public class Molecule
{
    public readonly IReadOnlyList<Atom> Atoms;

    public string Formula
    {
        get
        {
            var elements = Atoms.GroupBy(a => a.Def.symbol)
                .ToDictionary(g => g.Key, g => g.Count());
            bool hasCarbon = elements.ContainsKey("C");
            return string.Concat(elements.Keys
                .OrderBy(s => hasCarbon && s == "C" ? 0 : hasCarbon && s == "H" ? 1 : 2)
                .ThenBy(s => s, System.StringComparer.Ordinal)
                .Select(s => s + (elements[s] == 1 ? "" : Subscript(elements[s]))));
        }
    }

    static string Subscript(int count)
    {
        const string digits = "₀₁₂₃₄₅₆₇₈₉";
        return new string(count.ToString(System.Globalization.CultureInfo.InvariantCulture)
            .Select(c => digits[c - '0']).ToArray());
    }

    public Molecule(Atom a, Atom b, int order = 1)
    {
        var members = new HashSet<Atom>();
        if (a.Molecule != null) members.UnionWith(a.Molecule.Atoms);
        if (b.Molecule != null) members.UnionWith(b.Molecule.Atoms);
        members.Add(a);
        members.Add(b);
        Atoms = members.ToList();
        if (!a.Neighbors.Contains(b)) a.Neighbors.Add(b);
        if (!b.Neighbors.Contains(a)) b.Neighbors.Add(a);
        a.Orders[b] = order;
        b.Orders[a] = order;
        foreach (var atom in Atoms) atom.Molecule = this;
    }

    Molecule(IReadOnlyList<Atom> atoms) => Atoms = atoms;

    public static int BondCount(Atom atom) => atom?.Neighbors.Count ?? 0;

    public static int BondOrder(Atom a, Atom b) =>
        a != null && b != null && a.Orders.TryGetValue(b, out int order) ? order : 0;

    public static void Detach(Atom atom)
    {
        if (atom == null) return;
        foreach (var partner in atom.Neighbors.ToArray()) Unlink(atom, partner);
    }

    public static void Unlink(Atom a, Atom b)
    {
        a.CooledNeighbors.Remove(b);
        b.CooledNeighbors.Remove(a);
        a.Neighbors.Remove(b);
        b.Neighbors.Remove(a);
        a.Orders.Remove(b);
        b.Orders.Remove(a);
        Rebuild(a);
        Rebuild(b);
    }

    static void Rebuild(Atom root)
    {
        var seen = new HashSet<Atom>();
        var pending = new Stack<Atom>();
        pending.Push(root);
        while (pending.Count > 0)
        {
            Atom a = pending.Pop();
            if (!seen.Add(a)) continue;
            foreach (var n in a.Neighbors) pending.Push(n);
        }
        var molecule = new Molecule(seen.ToList());
        foreach (var a in seen) a.Molecule = seen.Count > 1 ? molecule : null;
    }
}
```

### "Assets/Scripts/Model/Nucleus.cs"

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

### "Assets/Scripts/Model/Orbital.cs"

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

    public double MaxRadius => rMax;

    public double RadialCumulativeProbability(double radius)
    {
        if (radius <= 0) return 0;
        if (radius >= rMax) return 1;

        double position = radius / rMax * N;
        int index = (int)position;
        double fraction = position - index;
        double cumulative = radial[index] + (radial[index + 1] - radial[index]) * fraction;
        return cumulative / radial[N];
    }
}
```

### "Assets/Scripts/Model/Particle.cs"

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
    public float TemporaryAnionRemainingFs, TemporaryAnionEnergyEv;
    public bool IsMetastableAnion;
    public int CapturedElectrons;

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

### "Assets/Scripts/View/Atom/AtomCloud.cs"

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
        if (model.N != n || model.L != l || model.M != m || Mathf.RoundToInt(model.Charge) != charge) Build();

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
```

### "Assets/Scripts/View/Atom/AtomRealView.cs"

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
```

### "Assets/Scripts/View/Atom/AtomSceneSwitch.cs"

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
    public static bool AtomMetastable { get; private set; }
    public static bool ViewMolecule { get; private set; }
    public static string MoleculeFormula { get; private set; }
    public static List<(AtomDef def, Vector3 position, float charge)> MoleculeAtoms { get; private set; }
    public static List<(int a, int b, int order)> MoleculeBonds { get; private set; }

    public struct AtomRealSettings
    {
        public float scale, yaw, pitch, samplesPerSecond, brightness;
        public float nucleonRate, nucleonLifetime, fmPerSecond;
        public int orbitalIndex;
        public bool slice, paused;
    }

    static AtomRealSettings savedAtomRealSettings;
    static bool hasSavedAtomRealSettings;

    public static void SaveAtomRealSettings(AtomRealSettings settings)
    {
        savedAtomRealSettings = settings;
        hasSavedAtomRealSettings = true;
    }

    public static bool TryConsumeAtomRealSettings(out AtomRealSettings settings)
    {
        settings = savedAtomRealSettings;
        bool hasSettings = hasSavedAtomRealSettings;
        hasSavedAtomRealSettings = false;
        return hasSettings;
    }

    // Lưu tạm các hạt khi rời sandbox
    static readonly List<(string id, Vector3 position, Vector3 velocity, float charge, int n, int l, int m,
        float temporaryRemaining, float temporaryEnergy, bool metastable)> saved = new();

    void Start()
    {
        foreach (var s in saved)
        {
            if (ParticleCatalog.Find(s.id) == null) continue;
            particles.Spawn(s.id, s.position, s.velocity, s.charge);
            var p = particles.Particles[^1];
            p.N = s.n; p.L = s.l; p.M = s.m;
            p.TemporaryAnionRemainingFs = s.temporaryRemaining;
            p.TemporaryAnionEnergyEv = s.temporaryEnergy;
            p.IsMetastableAnion = s.metastable;
        }
        saved.Clear();
    }

    void Update()
    {
        var keys = Keyboard.current;
        if (keys == null) return;
        bool moleculeKey = keys.digit1Key.wasPressedThisFrame || keys.numpad1Key.wasPressedThisFrame;
        bool atomKey = keys.digit2Key.wasPressedThisFrame || keys.numpad2Key.wasPressedThisFrame;
        if (!moleculeKey && !atomKey) return;

        ParticleView view = selector ? selector.Selected : null;
        string atomId = view ? ParticleCatalog.Find(view.Model.Id)?.atomId : null;
        Debug.Log($"View {(moleculeKey ? "molecule" : "atom")}: typing={ParametersPanel.Typing}, selected={(view ? view.Model.Id : "null")}, atomId={atomId}");

        if (ParametersPanel.Typing || string.IsNullOrEmpty(atomId)) return;

        AtomId = atomId;
        AtomCharge = view.Model.Charge;
        AtomMetastable = view.Model.IsMetastableAnion;
        ViewMolecule = moleculeKey;
        MoleculeAtoms = null;
        MoleculeBonds = null;
        MoleculeFormula = null;
        if (ViewMolecule && view.Model is Atom selectedAtom && selectedAtom.Molecule != null)
        {
            MoleculeFormula = selectedAtom.Molecule.Formula;
            var members = new List<Atom>(selectedAtom.Molecule.Atoms);
            Vector3 center = Vector3.zero;
            foreach (var a in members) center += a.Position;
            center /= members.Count;
            MoleculeAtoms = new();
            MoleculeBonds = new();
            foreach (var a in members) MoleculeAtoms.Add((a.Def, a.Position - center, a.Charge));
            for (int i = 0; i < members.Count; i++)
                foreach (var n in members[i].Neighbors)
                {
                    int j = members.IndexOf(n);
                    if (j > i) MoleculeBonds.Add((i, j, Molecule.BondOrder(members[i], n)));
                }
        }
        var panel = FindFirstObjectByType<ParametersPanel>();
        if (panel) panel.SaveForSceneSwitch();
        else Debug.LogWarning("Could not save sandbox parameter settings.", this);
        saved.Clear();
        foreach (var p in particles.Particles)
            saved.Add((p.Id, p.Position, p.Velocity, p.Charge, p.N, p.L, p.M,
                p.TemporaryAnionRemainingFs, p.TemporaryAnionEnergyEv, p.IsMetastableAnion));

        var chamberCamera = FindFirstObjectByType<ChamberCamera>();
        if (chamberCamera) chamberCamera.SavePose();
        else Debug.LogWarning("Could not save the sandbox camera pose before loading AtomReal.", this);

        SceneManager.LoadScene(AtomScene);
    }

    public static void Back() => SceneManager.LoadScene(Sandbox);
}
```

### "Assets/Scripts/View/BoxFieldView.cs"

```csharp
using System.Collections.Generic;
using Automica.View;
using UnityEngine;
using UnityEngine.Rendering;

/// Lưới 3D minh họa điện trường bằng độ lệch tại các điểm trên lưới.
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class BoxFieldView : MonoBehaviour
{
    [SerializeField] DragDrop particles;
    [SerializeField] SimulationChamber chamber;
    [SerializeField] Vector3Int resolution = new(6, 4, 6);
    [SerializeField, Range(2, 12)] int segments = 4;
    [SerializeField, Range(0f, 0.45f)] float bendRatio = 0.3f;
    [SerializeField, Min(0.0001f)] float fieldReference = 0.05f;
    [SerializeField, Range(0f, 1f)] float opacity = 0.32f;
    [SerializeField, Range(0.01f, 1f)] float cameraFadeStart = 0.05f;
    [SerializeField, Min(0.02f)] float cameraFadeEnd = 0.8f;

    readonly List<Vector3> vertices = new();
    readonly List<Color> colors = new();
    readonly List<int> indices = new();
    Mesh mesh;
    MeshRenderer meshRenderer;
    Material material;
    Camera fieldCamera;

    void Awake()
    {
        mesh = new Mesh { name = "Electric field grid", indexFormat = IndexFormat.UInt32 };
        mesh.MarkDynamic();
        GetComponent<MeshFilter>().sharedMesh = mesh;
        meshRenderer = GetComponent<MeshRenderer>();
        material = new Material(Shader.Find("Sprites/Default"));
        meshRenderer.sharedMaterial = material;
        meshRenderer.enabled = false;
    }

    public void SetVisible(bool on)
    {
        if (meshRenderer) meshRenderer.enabled = on;
    }

    float nextFieldUpdate;

    void LateUpdate()
    {
        if (!meshRenderer.enabled || !particles || !chamber) return;
        if (Time.unscaledTime < nextFieldUpdate) return;
        nextFieldUpdate = Time.unscaledTime + 0.1f;
        if (!fieldCamera) fieldCamera = Camera.main;
        vertices.Clear();
        colors.Clear();
        indices.Clear();

        Vector3 size = chamber.Size;
        Vector3 corner = chamber.transform.position - size * 0.5f;
        var cells = new Vector3Int(Mathf.Clamp(resolution.x, 1, 16),
            Mathf.Clamp(resolution.y, 1, 16), Mathf.Clamp(resolution.z, 1, 16));
        Vector3 cell = new(size.x / cells.x, size.y / cells.y, size.z / cells.z);
        float spacing = Mathf.Min(cell.x, Mathf.Min(cell.y, cell.z));

        // Mỗi cạnh chỉ vẽ một lần. Các cạnh dùng cùng hàm biến dạng tại nút chung.
        for (int x = 0; x <= cells.x; x++)
        for (int y = 0; y <= cells.y; y++)
        for (int z = 0; z <= cells.z; z++)
        {
            Vector3 p = corner + Vector3.Scale(cell, new Vector3(x, y, z));
            if (x < cells.x) Edge(p, Vector3.right * cell.x, corner, size, spacing);
            if (y < cells.y) Edge(p, Vector3.up * cell.y, corner, size, spacing);
            if (z < cells.z) Edge(p, Vector3.forward * cell.z, corner, size, spacing);
        }

        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetColors(colors);
        mesh.SetIndices(indices, MeshTopology.Lines, 0);
        mesh.RecalculateBounds();
    }

    void Edge(Vector3 start, Vector3 delta, Vector3 corner, Vector3 size, float spacing)
    {
        int pieces = Mathf.Clamp(segments, 2, 12);
        for (int i = 0; i <= pieces; i++)
        {
            Vector3 p = start + delta * (i / (float)pieces);
            Vector3 field = Field(p);
            float strength = field.magnitude;
            float weight = strength / (strength + Mathf.Max(fieldReference, 0.0001f));
            Vector3 local = p - corner;
            float wallDistance = Mathf.Min(Mathf.Min(local.x, size.x - local.x),
                Mathf.Min(Mathf.Min(local.y, size.y - local.y), Mathf.Min(local.z, size.z - local.z)));
            float anchor = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(wallDistance / spacing));
            Vector3 bent = p;
            if (strength > 1e-8f)
                bent += field / strength * (spacing * bendRatio * weight * anchor);

            int index = vertices.Count;
            vertices.Add(transform.InverseTransformPoint(bent));
            float fade = 1f;
            if (fieldCamera)
            {
                float distance = Vector3.Distance(fieldCamera.transform.position, bent)
                    / Mathf.Max(size.x, Mathf.Max(size.y, size.z));
                fade = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(cameraFadeStart,
                    Mathf.Max(cameraFadeStart + 0.01f, cameraFadeEnd), distance));
            }
            // Native lines are one pixel wide. Low alpha gives the curved grid a finer appearance.
            colors.Add(new Color(0.52f, 0.66f, 0.74f,
                opacity * 0.4f * Mathf.Lerp(0.45f, 1f, weight) * fade));
            if (i > 0) { indices.Add(index - 1); indices.Add(index); }
        }
    }

    Vector3 Field(Vector3 p)
    {
        Vector3 field = Vector3.zero;
        foreach (var particle in particles.Particles)
        {
            if (particle.Charge == 0f) continue;
            Vector3 r = p - particle.Position;
            float d2 = r.sqrMagnitude + 0.2f * 0.2f;
            field += r * (particle.Charge / (d2 * Mathf.Sqrt(d2)));
        }
        return field;
    }

    void OnDestroy()
    {
        if (mesh) Destroy(mesh);
        if (material) Destroy(material);
    }
}
```

### "Assets/Scripts/View/ChamberCamera.cs"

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
                || keys.xKey.isPressed || keys.eKey.isPressed;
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
                                  keys.xKey.isPressed);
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

### "Assets/Scripts/View/DragDrop.cs"

```csharp
using System;
using System.Collections.Generic;
using Automica.View;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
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
    int activePointerId;
    ParticleView ghost;
    float appliedChamberScale = 1f;
    string placementId;
    VisualElement placementSlot;
    ParticleView preview;
    GameObject guide;
    Mesh guideMesh;
    Material guideMaterial;
    bool waitForPointerMove;
    Vector2 lastPlacementPointer;
    int placementClickFrame = -1;
    public bool IsPlacementPreview { get; private set; }
    public bool PlacementClickedThisFrame => Time.frameCount == placementClickFrame;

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
        appliedChamberScale = parameters.ChamberScale;
        if (chamber)
        {
            chamber.SetScale(appliedChamberScale);
            parameters.ChamberScaleChanged += ApplyChamberScale;
        }
        if (chamber)
        {
            parameters.GetGridPlanes(out bool xy, out bool xz, out bool yz);
            chamber.SetGridPlanes(xy, xz, yz);
        }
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
        ClearPlacement();
        if (guide) Destroy(guide);
        if (guideMesh) Destroy(guideMesh);
        if (guideMaterial) Destroy(guideMaterial);
        if (!parameters) return;
        parameters.ResetClicked -= Clear;
        parameters.GridPlanesChanged -= ApplyGridPlanes;
        if (chamber) parameters.ChamberScaleChanged -= ApplyChamberScale;
    }

    void ApplyChamberScale(float newScale)
    {
        if (!chamber) return;
        newScale = Mathf.Clamp(newScale, 0.1f, 10f);
        if (Mathf.Approximately(newScale, appliedChamberScale)) return;

        float ratio = newScale / appliedChamberScale;
        Vector3 center = chamber.transform.position;
        var done = new HashSet<Particle>();
        foreach (Particle particle in Particles)
        {
            if (particle.Mass <= 0f || done.Contains(particle)) continue;
            var group = particle is Atom a && a.Molecule != null
                ? a.Molecule.Atoms.Cast<Particle>().ToList()
                : new List<Particle> { particle };
            float mass = 0f;
            Vector3 com = Vector3.zero;
            foreach (var p in group)
            {
                mass += p.Mass;
                com += p.Position * p.Mass;
            }
            if (mass <= 0f) continue;
            com /= mass;
            // Dời cả phân tử theo khối tâm, giữ độ dài và dao động bên trong.
            foreach (var p in group)
            {
                p.Position += (com - center) * (ratio - 1f);
                p.Trail.Clear();
                done.Add(p);
            }
            // Giữ cả nhóm trong buồng mới mà không ép ngắn liên kết.
            Vector3 half = chamber.Size * (0.5f * ratio);
            Vector3 correction = Vector3.zero;
            for (int k = 0; k < 3; k++)
            {
                float low = float.PositiveInfinity, high = float.NegativeInfinity;
                foreach (var p in group)
                {
                    float radius = p.Diameter * 0.5f;
                    low = Mathf.Min(low, p.Position[k] - radius);
                    high = Mathf.Max(high, p.Position[k] + radius);
                }
                float min = center[k] - half[k] - low;
                float max = center[k] + half[k] - high;
                correction[k] = min <= max ? Mathf.Clamp(0f, min, max) : (min + max) * 0.5f;
            }
            foreach (var p in group) p.Position += correction;
        }

        chamber.SetScale(newScale);
        appliedChamberScale = newScale;
    }

    void ApplyGridPlanes(bool xy, bool xz, bool yz)
    {
        if (chamber) chamber.SetGridPlanes(xy, xz, yz);
    }

    void OnDown(VisualElement source, PointerDownEvent e)
    {
        Debug.Log($"Down {source.name}, launch={parameters.LaunchMode}, ghost={ghost}");
        if (e.button != 0 || ghost) return;
        string slotId = source.name.Substring(0, source.name.Length - "-slot".Length);
        if (!parameters.LaunchMode)
        {
            if (placementSlot == source) ClearPlacement();
            else
            {
                ClearPlacement();
                placementSlot = source;
                placementId = slotId;
                source.AddToClassList("card--selected");
            }
        }
        if (ParticleCatalog.Find(slotId)?.family == "boson")
        {
            if (parameters.LaunchMode) ToggleLaunch(source);
            return;
        }


        if (!prefab)
        {
            Debug.LogError("DragDrop chưa được gán ParticleView prefab.", this);
            return;
        }

        activeSlot = source;
        activePointerId = e.pointerId;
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

        var picked = activeSlot.panel.Pick(e.position);
        if (parameters.LaunchMode && picked != null && (picked == activeSlot || activeSlot.Contains(picked)))
            ToggleLaunch(activeSlot);

        if (activeSlot.panel.Pick(e.position) == null)   // không thả lên UI
        {
            string id = activeSlot.name.EndsWith("-slot", StringComparison.Ordinal)
                ? activeSlot.name.Substring(0, activeSlot.name.Length - 5)
                : "particle";
            var title = activeSlot.Q<Label>(className: "title");
            var def = ParticleCatalog.Find(id);
            Particle particle = (Particle)AtomCatalog.Create(def) ?? new Particle
            {
                Id = id,
                DisplayName = title?.text ?? id,
                Position = WorldPoint(e.position)
            };

            if (def != null)
            {
                particle.Id = def.id;
                particle.Mass = def.mass;
                particle.Charge = def.charge;
                particle.Diameter = def.displayDiameter;
                particle.MeshImagePath = def.meshImage;
            }
            particle.Position = WorldPoint(e.position);

            IonSpeciesCatalog.InitializeDecay(id, particle);
            ghost.Bind(particle);
            if (id == "electron" || id == "proton" || id == "neutron")
            particle.SpinZ = Particle.RandomSpin();
            Particles.Add(particle);
            views.Add(ghost);
            Debug.Log($"Created particle '{particle.Id}' at {particle.Position}.", this);
            ghost = null;
            UpdateComposition();
        }
        Cancel();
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
        if (activeSlot.HasPointerCapture(activePointerId)) activeSlot.ReleasePointer(activePointerId);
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
        MolecularForces.Unbind(view.Model);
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
        var molecule = MoleculeCatalog.Find(id);
        if (molecule != null)
        {
            var atoms = new List<Atom>();
            foreach (var site in molecule.atoms)
                if (site == null || AtomCatalog.Find(site.atom) == null) return;
            foreach (var site in molecule.atoms)
            {
                int before = Particles.Count;
                Spawn(site.atom, position + site.Position, velocity);
                if (Particles.Count == before || Particles[Particles.Count - 1] is not Atom atom) return;
                atoms.Add(atom);
            }
            foreach (var bond in molecule.bonds)
                if (bond.a >= 0 && bond.b >= 0 && bond.a < atoms.Count && bond.b < atoms.Count && bond.a != bond.b)
                    new Molecule(atoms[bond.a], atoms[bond.b], Mathf.Clamp(bond.order, 1, 3));
            return;
        }
        var def = ParticleCatalog.Find(id);
        if (def == null) return;

        if (def.family == "boson")
        {
            float energy = id == "photon" ? 1239.842f / parameters.PhotonWavelength : def.energyEv;
            photons.Emit(position, velocity, energy);
            return;
        }

        Particle particle = (Particle)AtomCatalog.Create(def) ?? new Particle
        {
            Id = def.id, DisplayName = def.label,
            Mass = def.mass, Charge = chargeOverride ?? def.charge, Diameter = def.displayDiameter,
            MeshImagePath = def.meshImage,
            Position = position, Velocity = velocity
        };
        particle.Charge = chargeOverride ?? def.charge;
        particle.Position = position;
        particle.Velocity = velocity;
        var view = Instantiate(prefab, position, Quaternion.identity);
        IonSpeciesCatalog.InitializeDecay(id, particle);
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
        if (!parameters) return;
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            ClearPlacement();
            ClearLaunchSelection();
            Cancel();
        }
        if (parameters.LaunchMode)
        {
            if (placementId != null) ClearPlacement();
            return; // Launch Mode handles its own selection and firing.
        }
        if (LaunchId != null)
            ClearLaunchSelection();
        UpdatePlacement();
    }

    void ClearPlacement()
    {
        waitForPointerMove = false;
        placementSlot?.RemoveFromClassList("card--selected");
        placementSlot = null;
        placementId = null;
        HidePreview();
    }

    void HidePreview()
    {
        IsPlacementPreview = false;
        if (preview) Destroy(preview.gameObject);
        preview = null;
        if (guide) guide.SetActive(false);
    }

    void UpdatePlacement()
    {
        if (!parameters || parameters.LaunchMode) { HidePreview(); return; }
        var mouse = Mouse.current;
        var cam = Camera.main;
        if (placementId == null || activeSlot != null || mouse == null || !cam || !prefab)
        { HidePreview(); return; }
        Vector2 pointer = mouse.position.ReadValue();
        if (waitForPointerMove)
        {
            if ((pointer - lastPlacementPointer).sqrMagnitude < 1f)
            { HidePreview(); return; }
            waitForPointerMove = false;
        }
        if (ParametersPanel.IsPointerOverUI(pointer) || CreativeBar.IsPointerOverUI(pointer) ||
            !chamber.IsScreenPointInsideBox(pointer))
        { HidePreview(); return; }

        Vector3 anchor = chamber.transform.position;
        float nearest = float.PositiveInfinity;
        foreach (var view in views)
        {
            if (!view) continue;
            float distance = (view.transform.position - cam.transform.position).sqrMagnitude;
            if (distance < nearest) { nearest = distance; anchor = view.transform.position; }
        }
        // Place on the horizontal world XZ plane through the nearest object.
        var plane = new Plane(Vector3.up, anchor);
        Ray ray = cam.ScreenPointToRay(pointer);
        if (!plane.Raycast(ray, out float t)) { HidePreview(); return; }
        Vector3 point = ray.GetPoint(t);
        var bounds = new Bounds(chamber.transform.position, chamber.Size);
        if (!bounds.Contains(point)) { HidePreview(); return; }

        if (!preview)
        {
            preview = Instantiate(prefab, point, Quaternion.identity);
            foreach (var collider in preview.GetComponentsInChildren<Collider>()) collider.enabled = false;
            var def = ParticleCatalog.Find(placementId);
            if (def == null) { HidePreview(); return; }
            preview.Bind((Particle)AtomCatalog.Create(def) ?? new Particle
            {
                Id = def.id, DisplayName = def.label,
                Mass = def.mass, Charge = def.charge, Diameter = def.displayDiameter,
                MeshImagePath = def.meshImage, Position = point
            });
        }
        preview.Model.Position = point;
        preview.transform.position = point;
        IsPlacementPreview = true;
        DrawGuide(anchor, point);
        if (mouse.leftButton.wasPressedThisFrame)
        {
            placementClickFrame = Time.frameCount;
            lastPlacementPointer = pointer;
            waitForPointerMove = true;
            var def = ParticleCatalog.Find(placementId);
            Spawn(placementId, point, def?.family == "boson" ? cam.transform.forward : Vector3.zero);
            HidePreview();
        }
    }

    void DrawGuide(Vector3 a, Vector3 b)
    {
        if (!guide)
        {
            guide = new GameObject("Placement guide");
            guideMesh = new Mesh { name = "Dashed placement guide" };
            guide.AddComponent<MeshFilter>().sharedMesh = guideMesh;
            guideMaterial = new Material(Shader.Find("Sprites/Default"));
            guide.AddComponent<MeshRenderer>().sharedMaterial = guideMaterial;
        }
        guide.SetActive(true);
        Camera cam = Camera.main;
        float length = cam ? Vector2.Distance(cam.WorldToScreenPoint(a), cam.WorldToScreenPoint(b)) : 0f;
        int count = Mathf.Clamp(Mathf.CeilToInt(length / 12f), 1, 512);
        var points = new Vector3[count * 2];
        for (int i = 0; i < count; i++)
        {
            points[2 * i] = Vector3.Lerp(a, b, i / (float)count);
            points[2 * i + 1] = Vector3.Lerp(a, b, (i + 0.55f) / count);
        }
        guideMesh.Clear();
        guideMesh.vertices = points;
        guideMesh.SetIndices(System.Linq.Enumerable.Range(0, points.Length).ToArray(), MeshTopology.Lines, 0);
        guideMesh.RecalculateBounds();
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
        Particle h = (Particle)AtomCatalog.Create(definition) ?? new Particle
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
        h.ElectronSpin = e.SpinZ;
        h.ProtonSpin = p.SpinZ;
        h.Position = (p.Position * p.Mass + e.Position * e.Mass) / mass;
        h.Velocity = (p.Velocity * p.Mass + e.Velocity * e.Mass) / mass;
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

### "Assets/Scripts/View/ElectricFieldView.cs"

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;

/// Vẽ đường sức điện trường (cổ điển, Coulomb) của các hạt mang điện.
public class ElectricFieldView : MonoBehaviour
{
    // Gán từ bên ngoài: trả về vị trí (unit) và điện tích (e) của mọi hạt.
    public Func<IEnumerable<(Vector3 pos, float charge)>> Source;
    
    [SerializeField, Min(1)] int linesPerCharge = 6;
    [SerializeField, Min(1)] int maxLinesPerParticle = 60;
    [SerializeField] int maxSteps = 120;
    [SerializeField, Min(0.1f)] float maxRadius = 5f; // bán kính vẽ cho mỗi đơn vị điện tích
    [SerializeField] float seedRadius = 0.1f;
    [SerializeField] float width = 0.015f;

    readonly List<(Vector3 pos, float charge)> charges = new();
    readonly List<LineRenderer> pool = new();
    readonly List<Vector3> points = new();
    Material material;
    bool visible;
    int used;
    float nextTrace;

    void Awake() => material = new Material(Shader.Find("Sprites/Default"));

    public void SetVisible(bool on)
    {
        visible = on;
        nextTrace = 0f;
        if (!on) foreach (var line in pool) line.enabled = false;
    }

    void LateUpdate()
    {
        if (!visible || Source == null) return;
        if (Time.unscaledTime < nextTrace) return;
        nextTrace = Time.unscaledTime + 0.1f;

        charges.Clear();
        foreach (var c in Source())
            if (c.charge != 0f) charges.Add(c);   // neutron không tạo điện trường

        used = 0;
        foreach (var c in charges)
        {
            float magnitude = Mathf.Abs(c.charge);
            int count = Mathf.Clamp(Mathf.RoundToInt(linesPerCharge * magnitude), 1, maxLinesPerParticle);
            float radius = maxRadius * magnitude;
            for (int i = 0; i < count; i++)
                Trace(c.pos, Mathf.Sign(c.charge), SpherePoint(i, count), radius);
        }

        for (int i = used; i < pool.Count; i++) pool[i].enabled = false;
    }

    void Trace(Vector3 origin, float sign, Vector3 dir, float radius)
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
            if ((p - origin).sqrMagnitude > radius * radius) break;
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

### "Assets/Scripts/View/Particle/ParticleInspector.cs"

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
        title.text = particle is Atom atom && atom.Molecule != null
            ? atom.Molecule.Formula : view.DisplayName;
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

### "Assets/Scripts/View/Particle/ParticleLauncher.cs"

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
        if (mouse == null || mouse.rightButton.wasPressedThisFrame || !panel.LaunchMode
            || particles.LaunchId == null || !mouse.leftButton.wasPressedThisFrame) return;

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

### "Assets/Scripts/View/Particle/ParticleSelector.cs"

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

        if (ParametersPanel.LaunchModeActive && dragging)
        {
            dragging = IsDragging = pointerCanSelect = false;
            pressed = null;
            dragOrigins.Clear();
        }

        bool overUI = CreativeBar.PointerOver || ParametersPanel.PointerOver
            || ParticleInspector.PointerOver || particles.IsPlacementPreview
            || particles.PlacementClickedThisFrame;
        Vector2 pointer = mouse.position.ReadValue();
        ParticleView hovered = overUI ? null : Pick(cam, pointer);
        if (mouse.rightButton.wasPressedThisFrame)
        {
            if (dragging)
                foreach (var (view, position) in dragOrigins)
                    if (view) particles.Move(view, position);
            dragging = IsDragging = pointerCanSelect = false;
            pressed = null;
            dragOrigins.Clear();
        }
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

        if (!ParametersPanel.LaunchModeActive && mouse.leftButton.isPressed && pressed && pressed.transform != chamberCamera.Target)
        {
            if (!dragging && Vector2.Distance(pointerDownPosition, pointer) > clickDragThreshold)
            {
                dragging = true;
                IsDragging = true;
                if (!selection.Contains(pressed)) SelectOnly(pressed);
                dragStartPosition = pressed.transform.position;
                dragOrigins.Clear();
                bool single = keys != null && keys.altKey.isPressed; // giữ Alt để tách một nguyên tử
                foreach (var view in particles.Views)
                {
                    bool moved = selection.Contains(view);
                    if (!moved && !single && view.Model is Atom a && a.Molecule != null)
                        moved = selection.Exists(s => s && s.Model is Atom b && b.Molecule == a.Molecule);
                    if (moved) dragOrigins.Add((view, view.transform.position));
                }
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

        Vector3 position = view.transform.position;
        string text = view.DisplayName;
        if (view.Model is Atom atom && atom.Molecule != null)
        {
            var molecule = atom.Molecule;
            if (molecule.Atoms[0] != atom)
            {
                label.style.display = DisplayStyle.None;
                return;
            }
            position = Vector3.zero;
            foreach (var member in molecule.Atoms) position += member.Position;
            position /= molecule.Atoms.Count;
            text = molecule.Formula;
        }
        Vector2 p = root.WorldToLocal(RuntimePanelUtils.CameraTransformWorldToPanel(
            root.panel, position, cam));
        label.text = text;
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

### "Assets/Scripts/View/Particle/ParticleSimulation.cs"

```csharp
using Automica.View;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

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
    [SerializeField, Min(0f)] float ionCoolingRate = 0.02f; // 1/fs, làm nguội minh họa
    [SerializeField] bool showIonAttraction = true;
    [SerializeField, Min(0.1f)] float attractionDisplayRange = 6f;
    readonly List<LineRenderer> attractionLines = new();
    Material attractionMaterial;
    float nextOverlayUpdate;

    readonly List<LineRenderer> intersectionLines = new();
    Material intersectionMaterial;
    GameObject outlineObject;
    Mesh outlineMesh;
    Material outlineMaterial;
    readonly List<Vector3> outlineVertices = new();
    readonly List<Color> outlineColors = new();
    readonly List<int> outlineIndices = new();

    void LateUpdate()
    {
        var cam = Camera.main;
        UpdateBondLines(cam);
        // Các lớp phủ hình học không cần dựng lại ở mọi khung hình.
        if (Time.unscaledTime < nextOverlayUpdate) return;
        nextOverlayUpdate = Time.unscaledTime + 0.05f;
        UpdateMoleculeOutlines(cam);
        UpdateIonAttraction(cam);
    }

    void UpdateIonAttraction(Camera cam)
    {
        int used = 0;
        if (showIonAttraction && cam && particles)
        {
            var list = particles.Particles;
            for (int i = 0; i < list.Count; i++)
            for (int j = i + 1; j < list.Count; j++)
            {
                if (list[i] is not Atom a || list[j] is not Atom b || a.Charge * b.Charge >= 0f) continue;
                Vector3 d = b.Position - a.Position;
                float length = d.magnitude;
                if (length < 0.001f || length > attractionDisplayRange) continue;
                for (int direction = 0; direction < 2; direction++)
                {
                Atom source = direction == 0 ? a : b;
                Vector3 delta = direction == 0 ? d : -d;
                Vector3 axis = delta / length;
                Vector3 side = Vector3.Cross(axis, cam.transform.forward).normalized;
                if (side.sqrMagnitude < 0.01f) side = cam.transform.right;
                if (!attractionMaterial) attractionMaterial = new Material(Shader.Find("Sprites/Default"));
                if (used == attractionLines.Count)
                {
                    var go = new GameObject("Ion attraction");
                    go.transform.SetParent(transform);
                    var line = go.AddComponent<LineRenderer>();
                    line.sharedMaterial = attractionMaterial;
                    line.useWorldSpace = true;
                    line.positionCount = 4;
                    attractionLines.Add(line);
                }
                var arrow = attractionLines[used++];
                arrow.gameObject.SetActive(true);
                arrow.widthMultiplier = 0.015f;
                arrow.startColor = arrow.endColor = AtomColorCatalog.Get(source.Def.id);
                Vector3 tip = source.Position + delta * 0.45f;
                float head = Mathf.Min(0.2f, length * 0.15f);
                arrow.SetPosition(0, source.Position);
                arrow.SetPosition(1, tip);
                arrow.SetPosition(2, tip - axis * head + side * head * 0.5f);
                arrow.SetPosition(3, tip);
                }
            }
        }
        for (int i = used; i < attractionLines.Count; i++) attractionLines[i].gameObject.SetActive(false);
    }

    void CoolIons(float dt)
    {
        var list = particles.Particles;
        float mass = 0f;
        Vector3 centerVelocity = Vector3.zero;
        foreach (var p in list)
            if (p is Atom && p.Charge != 0f && p.Mass > 0f)
            { mass += p.Mass; centerVelocity += p.Velocity * p.Mass; }
        if (mass <= 0f) return;
        centerVelocity /= mass;
        float factor = Mathf.Exp(-ionCoolingRate * dt);
        foreach (var p in list)
            if (p is Atom && p.Charge != 0f && p.Mass > 0f)
                p.Velocity = centerVelocity + (p.Velocity - centerVelocity) * factor;
    }

    void UpdateBondLines(Camera cam)
    {
        int used = 0;
        if (ParametersPanel.ShowBonds && cam && particles)
        {
            var list = particles.Particles;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] is not Atom a) continue;
                foreach (var b in a.Neighbors)
                {
                    // Draw each connection once, using parallel lines for its order.
                    int j = list.IndexOf(b);
                    if (j <= i) continue;
                    Vector3 axis = b.Position - a.Position;
                    Vector3 side = Vector3.Cross(axis, cam.transform.forward).normalized;
                    if (side.sqrMagnitude < 0.01f) side = cam.transform.right;
                    float depth = Mathf.Max(cam.nearClipPlane, Vector3.Dot(
                        (a.Position + b.Position) * 0.5f - cam.transform.position, cam.transform.forward));
                    float pixel = 2f * depth * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Max(1, cam.pixelHeight);
                    int order = Molecule.BondOrder(a, b);
                    for (int k = 0; k < order; k++)
                    {
                        if (used == intersectionLines.Count)
                        {
                            if (!intersectionMaterial) intersectionMaterial = new Material(Shader.Find("Sprites/Default"));
                            var go = new GameObject("Molecular bond");
                            go.transform.SetParent(transform);
                            var line = go.AddComponent<LineRenderer>();
                            line.sharedMaterial = intersectionMaterial;
                            line.useWorldSpace = true;
                            line.positionCount = 2;
                            line.startColor = line.endColor = new Color(0.85f, 0.9f, 1f, 0.9f);
                            intersectionLines.Add(line);
                        }
                        var bond = intersectionLines[used++];
                        bond.gameObject.SetActive(true);
                        bond.widthMultiplier = pixel * 1.5f;
                        Vector3 offset = side * ((k - (order - 1) * 0.5f) * pixel * 4f);
                        bond.SetPosition(0, a.Position + offset);
                        bond.SetPosition(1, b.Position + offset);
                    }
                }
            }
        }
        for (int i = used; i < intersectionLines.Count; i++) intersectionLines[i].gameObject.SetActive(false);
    }

    // Draw the visible boundary of the projected circles in each connected molecule.
    void UpdateMoleculeOutlines(Camera cam)
    {
        if (!cam || !particles) return;
        outlineVertices.Clear();
        outlineColors.Clear();
        outlineIndices.Clear();
        var list = particles.Particles;
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] is not Atom a || a.Molecule == null) continue;
            Vector3 screen = cam.WorldToScreenPoint(a.Position);
            if (screen.z <= cam.nearClipPlane) continue;
            float pixelsPerUnit = cam.pixelHeight / (2f * screen.z * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad));
            float radius = Mathf.Max(AtomRadii.Radius(a.Def, a.Charge) * 1.5f * pixelsPerUnit, 12f);
            Color color = AtomColorCatalog.Get(a.Def.id);
            color.a = 0.85f;
            const int segments = 128;
            for (int k = 0; k < segments; k++)
            {
                float mid = (k + 0.5f) * Mathf.PI * 2f / segments;
                Vector2 sample = (Vector2)screen + new Vector2(Mathf.Cos(mid), Mathf.Sin(mid)) * radius;
                bool hidden = false;
                foreach (var member in a.Molecule.Atoms)
                {
                    if (member == a) continue;
                    Vector3 other = cam.WorldToScreenPoint(member.Position);
                    if (other.z <= cam.nearClipPlane) continue;
                    float otherScale = cam.pixelHeight / (2f * other.z * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad));
                    float otherRadius = Mathf.Max(AtomRadii.Radius(member.Def, member.Charge) * 1.5f * otherScale, 12f);
                    if ((sample - (Vector2)other).sqrMagnitude < otherRadius * otherRadius)
                    { hidden = true; break; }
                }
                if (hidden) continue;
                int start = outlineVertices.Count;
                for (int end = 0; end < 2; end++)
                {
                    float t = (k + end) * Mathf.PI * 2f / segments;
                    outlineVertices.Add(cam.ScreenToWorldPoint(new Vector3(
                        screen.x + radius * Mathf.Cos(t), screen.y + radius * Mathf.Sin(t), screen.z)));
                    outlineColors.Add(color);
                }
                outlineIndices.Add(start);
                outlineIndices.Add(start + 1);
            }
        }
        if (!outlineObject && outlineVertices.Count == 0) return;
        if (!outlineObject)
        {
            outlineObject = new GameObject("Molecule outlines");
            outlineMesh = new Mesh { name = "Molecule outlines" };
            outlineMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            outlineMesh.MarkDynamic();
            outlineObject.AddComponent<MeshFilter>().sharedMesh = outlineMesh;
            outlineMaterial = new Material(Shader.Find("Sprites/Default"));
            outlineObject.AddComponent<MeshRenderer>().sharedMaterial = outlineMaterial;
        }
        outlineMesh.Clear();
        outlineMesh.SetVertices(outlineVertices);
        outlineMesh.SetColors(outlineColors);
        outlineMesh.SetIndices(outlineIndices, MeshTopology.Lines, 0);
        outlineMesh.RecalculateBounds();
    }

    void OnDestroy()
    {
        if (intersectionMaterial) Destroy(intersectionMaterial);
        if (outlineObject) Destroy(outlineObject);
        if (outlineMesh) Destroy(outlineMesh);
        if (outlineMaterial) Destroy(outlineMaterial);
        if (attractionMaterial) Destroy(attractionMaterial);
    }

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
            || keys.eKey.isPressed || keys.xKey.isPressed);
        bool pointerHeld = Mouse.current?.leftButton.isPressed == true;

        for (int i = 0; i < steps; i++)
        {
            Step(dt);
            if (radiationOn) radiation.TryAnnihilate(dt);
            if (radiationOn && !pointerHeld && !cameraMoving && !ParticleSelector.IsDragging)
                radiation.Apply(dt);
        }
        CoolIons(total);
        StabilizeMolecules(total);
    }

    // Giảm vận tốc dao động bên trong, giữ vận tốc khối tâm và quay gần đúng.
    void StabilizeMolecules(float dt)
    {
        float rate = panel.MoleculeStability;
        if (rate <= 0f || ParticleSelector.IsDragging) return;
        float factor = Mathf.Exp(-rate * dt);
        var seen = new HashSet<Molecule>();
        foreach (var p in particles.Particles)
        {
            if (p is not Atom a || a.Molecule == null || !seen.Add(a.Molecule)) continue;
            var atoms = a.Molecule.Atoms;
            float mass = 0f;
            Vector3 center = Vector3.zero, velocity = Vector3.zero;
            foreach (var n in atoms)
            {
                mass += n.Mass;
                center += n.Position * n.Mass;
                velocity += n.Velocity * n.Mass;
            }
            if (mass <= 0f) continue;
            center /= mass;
            velocity /= mass;
            Matrix4x4 inertia = Matrix4x4.zero;
            inertia.m33 = 1f;
            Vector3 angular = Vector3.zero;
            foreach (var n in atoms)
            {
                Vector3 r = n.Position - center;
                angular += n.Mass * Vector3.Cross(r, n.Velocity - velocity);
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                        inertia[i, j] += n.Mass * ((i == j ? r.sqrMagnitude : 0f) - r[i] * r[j]);
            }
            // Điều chuẩn nhỏ cho phân tử thẳng, có mômen quán tính bằng 0 quanh trục.
            float epsilon = Mathf.Max(1e-8f, mass * 1e-7f);
            for (int i = 0; i < 3; i++) inertia[i, i] += epsilon;
            Vector3 omega = inertia.inverse.MultiplyVector(angular);
            foreach (var n in atoms)
            {
                Vector3 rigid = velocity + Vector3.Cross(omega, n.Position - center);
                n.Velocity = rigid + (n.Velocity - rigid) * factor;
            }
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
                bool sameMol = a is Atom m && b is Atom n && m.Molecule != null && m.Molecule == n.Molecule;
                Vector3 f = sameMol ? Vector3.zero : K * a.Charge * b.Charge / (d2 * Mathf.Sqrt(d2)) * r;
                if (!sameMol && a is Atom ionA && b is Atom ionB)
                    f += MolecularForces.IonicCoreForce(ionA, ionB);
                float released = MolecularForces.Apply(a, b, radiationOn);
                if (a is Atom carbonA && b is Atom carbonB)
                    BondAngles.ApplyTorsion(carbonA, carbonB);
                if (released > 0f) radiation.EmitBondPhoton((a.Position + b.Position) * 0.5f, released);
                a.AddForce(f);
                b.AddForce(-f);   // định luật III Newton
            }
            
        foreach (var p in list)
            if (p is Atom atom) BondAngles.Apply(atom);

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
    [ContextMenu("Test Na + Cl2")]
    void SpawnSaltTest()
    {
        Vector3 c = chamber.transform.position;
        particles.Spawn("Chlorine", c - Vector3.right * 0.995f, Vector3.zero);
        particles.Spawn("Chlorine", c + Vector3.right * 0.995f, Vector3.zero);
        particles.Spawn("Sodium", c - Vector3.right * 10f, Vector3.right * 0.03f);
        particles.Spawn("Sodium", c + Vector3.right * 10f, -Vector3.right * 0.03f);
    }

    [ContextMenu("Test H2")]
    void SpawnH2Test()
    {
        Vector3 c = chamber.transform.position;
        particles.Spawn("hydrogen", c - Vector3.right * 0.4f, Vector3.zero);
        particles.Spawn("hydrogen", c + Vector3.right * 0.4f, Vector3.zero);
    }
    [ContextMenu("Test H2O")]
    void SpawnWaterTest()
    {
        Vector3 c = chamber.transform.position;
        particles.Spawn("Oxygen", c, Vector3.zero);
        particles.Spawn("hydrogen", c + Vector3.right * 0.97f, Vector3.zero);
        particles.Spawn("hydrogen", c + Vector3.up * 0.97f, Vector3.zero);
    }
    [ContextMenu("Test H2SO4")]
    void SpawnSulfuricAcid()
    {
        Vector3 c = chamber.transform.position;
        Vector3[] d = { new Vector3(1,1,1).normalized, new Vector3(-1,-1,1).normalized,
                        new Vector3(-1,1,-1).normalized, new Vector3(1,-1,-1).normalized };
        for (int i = 0; i < 2; i++)
        {
            Vector3 o = c + d[i] * 1.57f;
            Vector3 side = Vector3.Cross(d[i], Vector3.up).normalized;
            particles.Spawn("Oxygen", o, Vector3.zero);
            var oxygen = particles.Particles[particles.Particles.Count - 1] as Atom;
            particles.Spawn("hydrogen", o + (d[i] * 0.333f + side * 0.943f) * 0.96f, Vector3.zero);
            var hydrogen = particles.Particles[particles.Particles.Count - 1] as Atom;
            // Hai hạt được thả trong cùng frame, nên nối O–H trước bước mô phỏng đầu tiên.
            if (oxygen != null && hydrogen != null) new Molecule(oxygen, hydrogen);
        }
        particles.Spawn("Sulfur", c, Vector3.zero);
        particles.Spawn("Oxygen", c + d[2] * 1.43f, Vector3.zero);
        particles.Spawn("Oxygen", c + d[3] * 1.43f, Vector3.zero);
    }

    [ContextMenu("Test bond order")]
    void SpawnBondOrderTest()
    {
        Vector3 c = chamber.transform.position;
        void Put(string id, float x, float y) =>
            particles.Spawn(id, c + new Vector3(x, y, 0f), Vector3.zero);
        Put("Oxygen", -0.6f, 8f);    Put("Oxygen", 0.6f, 8f);      // O=O
        Put("Nitrogen", -0.55f, 0f); Put("Nitrogen", 0.55f, 0f);   // N≡N
        Put("Carbon", 0f, -8f);                                    // CO2
        Put("Oxygen", -1.21f, -8f);  Put("Oxygen", 1.21f, -8f);
    }

    [SerializeField, Min(1f)] float reactionTestSeconds = 5f;
    readonly List<Particle> reactionTestParticles = new();
    Coroutine reactionSuite;

    [ContextMenu("Reaction tests/Run suite")]
    void RunReactionSuite()
    {
        if (!Application.isPlaying || !particles || !chamber) return;
        StopReactionSuite();
        reactionSuite = StartCoroutine(ReactionSuite());
    }

    [ContextMenu("Reaction tests/Stop and remove test particles")]
    void StopReactionSuite()
    {
        if (reactionSuite != null) StopCoroutine(reactionSuite);
        reactionSuite = null;
        ClearReactionTest();
    }

    void ClearReactionTest()
    {
        if (particles)
            for (int i = particles.Views.Count - 1; i >= 0; i--)
                if (reactionTestParticles.Contains(particles.Views[i].Model))
                    particles.Remove(particles.Views[i]);
        reactionTestParticles.Clear();
    }

    // Mỗi trường hợp bắt đầu từ các nguyên tử rời, gần khoảng cách liên kết.
    // Kết quả ghi nhận cấu trúc quan sát được sau thời gian thực đã chọn.
    System.Collections.IEnumerator ReactionSuite()
    {
        var cases = new List<(string name, string[] ids, Vector3[] positions, int orderSum, bool ionic)>
        {
            ("H2", new[]{"Hydrogen", "Hydrogen"},
                new[]{Vector3.left * 0.37f, Vector3.right * 0.37f}, 1, false),
            ("O2", new[]{"Oxygen", "Oxygen"},
                new[]{Vector3.left * 0.605f, Vector3.right * 0.605f}, 2, false),
            ("N2", new[]{"Nitrogen", "Nitrogen"},
                new[]{Vector3.left * 0.55f, Vector3.right * 0.55f}, 3, false),
            ("H2O", new[]{"Oxygen", "Hydrogen", "Hydrogen"},
                new[]{Vector3.zero, Vector3.right * 0.96f,
                    new Vector3(-0.25f, 0.927f, 0f)}, 2, false),
            ("CO2", new[]{"Carbon", "Oxygen", "Oxygen"},
                new[]{Vector3.zero, Vector3.right * 1.21f, Vector3.left * 1.21f}, 4, false),
            ("CH4", new[]{"Carbon", "Hydrogen", "Hydrogen", "Hydrogen", "Hydrogen"},
                new[]{Vector3.zero, new Vector3(1,1,1).normalized * 1.09f,
                    new Vector3(1,-1,-1).normalized * 1.09f,
                    new Vector3(-1,1,-1).normalized * 1.09f,
                    new Vector3(-1,-1,1).normalized * 1.09f}, 4, false),
            ("C2H4", new[]{"Carbon", "Carbon", "Hydrogen", "Hydrogen", "Hydrogen", "Hydrogen"},
                new[]{Vector3.left * 0.67f, Vector3.right * 0.67f,
                    new Vector3(-1.25f,0.92f,0), new Vector3(-1.25f,-0.92f,0),
                    new Vector3(1.25f,0.92f,0), new Vector3(1.25f,-0.92f,0)}, 6, false),
            ("NaCl", new[]{"Sodium", "Chlorine"},
                new[]{Vector3.left * 1.75f, Vector3.right * 1.75f}, 0, true)
        };
        int matched = 0;
        foreach (var test in cases)
        {
            ClearReactionTest();
            Vector3 center = chamber.transform.position;
            for (int i = 0; i < test.ids.Length; i++)
            {
                int before = particles.Particles.Count;
                particles.Spawn(test.ids[i], center + test.positions[i], Vector3.zero);
                if (particles.Particles.Count > before)
                    reactionTestParticles.Add(particles.Particles[particles.Particles.Count - 1]);
            }
            Debug.Log($"Reaction test started: {test.name}", this);
            yield return new WaitForSecondsRealtime(reactionTestSeconds);
            int orders = 0, charged = 0;
            float totalCharge = 0f;
            bool connected = reactionTestParticles.Count == test.ids.Length;
            Molecule group = null;
            foreach (var p in reactionTestParticles)
            {
                if (p.Charge != 0f) charged++;
                totalCharge += p.Charge;
                if (p is not Atom a) { connected = false; continue; }
                orders += a.UsedValence;
                if (group == null) group = a.Molecule;
                if (a.Molecule == null || a.Molecule != group) connected = false;
            }
            orders /= 2;
            bool expected = test.ionic
                ? reactionTestParticles.Count == test.ids.Length && charged == test.ids.Length && Mathf.Abs(totalCharge) < 0.01f
                : connected && orders == test.orderSum;
            if (expected) matched++;
            Debug.Log($"Reaction {test.name}: {(expected ? "MATCH" : "OBSERVE")}, bond orders={orders}, connected={connected}, charged={charged}", this);
        }
        ClearReactionTest();
        reactionSuite = null;
        Debug.Log($"Reaction suite finished: {matched}/{cases.Count} matched.", this);
    }
}
```

### "Assets/Scripts/View/Particle/ParticleView.cs"

```csharp
using UnityEngine;

public class ParticleView : MonoBehaviour
{
    [SerializeField] float minPixels = 4f;
    Particle model;
    Renderer particleRenderer;
    MaterialPropertyBlock imageProperties;
    AtomDef atomDefinition;
    AtomCloud cloud;
    bool? simpleMode;
    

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
            return atom.symbol + ToSuperscriptCharge(charge) + (model.IsMetastableAnion ? "*" : "");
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
            atomDefinition = atom;
            model.Diameter = 2f * AtomRadii.Radius(atom, model.Charge);
            ApplyAtomMode();
            return;
        }
        UpdateImage();
    }

    void ApplyAtomMode()
    {
        if (atomDefinition == null || simpleMode == ParametersPanel.SimpleAtoms) return;
        simpleMode = ParametersPanel.SimpleAtoms;
        particleRenderer.enabled = simpleMode.Value;
        if (simpleMode.Value)
        {
            if (cloud) { cloud.enabled = false; Destroy(cloud); cloud = null; }
            imageProperties ??= new MaterialPropertyBlock();
            particleRenderer.GetPropertyBlock(imageProperties);
            Color color = AtomColorCatalog.Get(atomDefinition.id);
            imageProperties.SetColor("_BaseColor", color);
            imageProperties.SetColor("_Color", color);
            particleRenderer.SetPropertyBlock(imageProperties);
        }
        else
        {
            cloud = gameObject.AddComponent<AtomCloud>();
            cloud.Init(model, atomDefinition);
        }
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
        if (atomDefinition != null)
        {
            model.Diameter = 2f * AtomRadii.Radius(atomDefinition, model.Charge);
            ApplyAtomMode();
        }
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
        if (!ShowTrail)
        {
            if (trail) trail.enabled = false;
            return;
        }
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

### "Assets/Scripts/View/Photoionization.cs"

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

    static float DetachmentThreshold(Particle particle, AtomDef atom)
    {
        if (particle.IsMetastableAnion &&
            IonizationCatalog.TryGetMetastable(atom.protons, out var state))
            return -state.resonanceEnergyEv;
        return IonizationEnergy(atom.protons, Mathf.RoundToInt(particle.Charge));
    }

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
            float threshold = DetachmentThreshold(p, atom);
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
        Ionize(hit, hitAtom, energyEv, DetachmentThreshold(hit.Model, hitAtom));
        return true;
    }

    void Ionize(ParticleView view, AtomDef atom, float energyEv, float ionizationEnergy)
    {
        Particle ion = view.Model;
        Vector3 center = ion.Position, velocity = ion.Velocity;
        float distance = Mathf.Max(ion.Diameter * 0.5f, 0.5f) + 0.5f;
        Vector3 direction = Random.onUnitSphere;
        int oldCharge = Mathf.RoundToInt(ion.Charge);

        // Bảo toàn năng lượng: ra xa vô cực electron còn lại đúng E - I
        float kinetic = energyEv - ionizationEnergy
                      + (oldCharge + 1) * CoulombEv / Mathf.Sqrt(distance * distance + 0.04f);
        float speed = Mathf.Sqrt(2f * kinetic / (EvPerUnit * Particle.DefaultMass));

        if (atom.protons == 1 && oldCharge == 0)
        {
            // H → H+ + electron
            particles.Remove(view);
            particles.Spawn("proton", center, velocity);
        }
        else
            {
                // H- → H hoặc nguyên tố khác mất một electron
                ion.Charge = oldCharge + 1;
                ion.CapturedElectrons = Mathf.Max(0, ion.CapturedElectrons - 1);
                ion.IsMetastableAnion = false;
                ion.TemporaryAnionRemainingFs = ion.TemporaryAnionEnergyEv = 0f;
            }

        particles.Spawn("electron", center + direction * distance, velocity + direction * speed);
    }
}
```

### "Assets/Scripts/View/PhotonSystem.cs"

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
        public bool annihilationGamma;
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

    public void Emit(Vector3 origin, Vector3 direction, float energyEv, bool annihilationGamma = false)
    {
        if (energyEv <= 0f || float.IsNaN(energyEv) || float.IsInfinity(energyEv)) return;
        direction.Normalize();
        Vector3 side = Vector3.Cross(direction, Vector3.up);
        if (side.sqrMagnitude < 0.01f) side = Vector3.Cross(direction, Vector3.right);

        var bounds = new Bounds(chamber.transform.position, chamber.Size);
        float diagonal = chamber.Size.magnitude;
        var back = new Ray(origin + direction * diagonal, -direction);
        float exit = bounds.IntersectRay(back, out float hit) ? diagonal - hit : diagonal;

        float lambda = HcEvAngstrom / energyEv;                  // Å
        float drawn = Mathf.Clamp(lambda * waveScale, 0.5f, 50f);
        Color color = annihilationGamma ? new Color(1f, 0.85f, 0.4f, 1f)
            : SpectrumColor(lambda * 0.1f);                    // màu minh họa gamma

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
            energy = energyEv,
            annihilationGamma = annihilationGamma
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

            if (!p.annihilationGamma && after > before && ionization &&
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

### "Assets/Scripts/View/Radiation.cs"

```csharp
using UnityEngine;

public class Radiation : MonoBehaviour
{
    const float EvPerUnit = 103.64f, K = 0.138935f, Soft = 0.2f, Ry = 13.6f;
    const float C = 2997.92458f;  // Å/fs
    const double RelativisticEvPerUnit = 103.6426965;
    const float MinEv = 0.1f; // bỏ qua photon quá yếu

    [SerializeField] DragDrop particles;
    [SerializeField] PhotonSystem photons;
    [SerializeField] float bremsBoost = 1e6f;   // 1 = thật
    [SerializeField] float captureBoost = 1e5f; // 1 = thật
    [SerializeField, Min(0.1f)] float transferRadius = 5f;
    [SerializeField, Range(0f, 1f)] float transferChance = 1f;
    [SerializeField] bool harpoonEnabled = true;
    [SerializeField] bool debugCapture = false;
    [SerializeField, Range(0f, 1f)] float debugCaptureChance = 0.25f;
    [SerializeField] ParametersPanel panel;
    [SerializeField, Range(0f, 1f)] float boundDecayChance = 0.2f; // mỗi vòng quay
    [SerializeField, Range(0f, 1f)] float temporaryAttachmentChance = 0.25f;
    [SerializeField, Min(0.01f)] float metastableCaptureWindowEv = 0.5f;
    [SerializeField, Min(0.000000000001f)] float metastableDisplayTimeScale = 1e-9f;
    [SerializeField, Min(0.001f)] float annihilationRadius = 0.5f; // Å, bán kính minh họa
    [SerializeField, Range(0f, 1f)] float atomImpactChance = 0.1f;
    double photonEv;
    float timer;

    double quantumEv;

    /// Hủy cặp khi đường đi gần nhất trong bước hiện tại đi vào bán kính minh họa.
    public bool TryAnnihilate(float dt)
    {
        var views = particles.Views;
        for (int i = 0; i < views.Count; i++)
        {
            Particle a = views[i].Model;
            if (a.Id != "positron") continue;
            for (int j = 0; j < views.Count; j++)
            {
                Particle b = views[j].Model;
                if (b.Id != "electron") continue;
                Vector3 r = a.Position - b.Position, v = a.Velocity - b.Velocity;
                float t = v.sqrMagnitude > 0f
                    ? Mathf.Clamp(-Vector3.Dot(r, v) / v.sqrMagnitude, -dt, 0f) : 0f;
                if ((r + v * t).sqrMagnitude > annihilationRadius * annihilationRadius) continue;

                if (!FourMomentum(a, out double ea, out Vector3 pa) ||
                    !FourMomentum(b, out double eb, out Vector3 pb)) continue;
                double total = ea + eb;
                Vector3 pc = pa + pb; // tổng p*c, đơn vị eV
                double invariant = total * total - (double)pc.x * pc.x -
                    (double)pc.y * pc.y - (double)pc.z * pc.z;
                if (invariant <= 0d) continue;

                // E1 từ điều kiện photon thứ hai cũng có p*c = E.
                Vector3 dir1 = Random.onUnitSphere;
                double e1 = invariant / (2d * (total - Vector3.Dot(pc, dir1)));
                double e2 = total - e1;
                Vector3 pc2 = pc - dir1 * (float)e1;
                if (e1 <= 0d || e2 <= 0d || pc2.sqrMagnitude <= 0f) continue;

                Vector3 origin = (a.Position * a.Mass + b.Position * b.Mass) / (a.Mass + b.Mass);
                ParticleView positron = views[i], electron = views[j];
                particles.Remove(positron);
                particles.Remove(electron);
                photons.Emit(origin, dir1, (float)e1, true);
                photons.Emit(origin, pc2.normalized, (float)e2, true);
                photonEv += total;
                Debug.Log($"Annihilation e+ e-: gamma energies {e1:F1}, {e2:F1} eV; total momentum conserved.", this);
                return true;
            }
        }
        return false;
    }

    static bool FourMomentum(Particle particle, out double energy, out Vector3 pc)
    {
        double beta2 = particle.Velocity.sqrMagnitude / ((double)C * C);
        energy = 0d;
        pc = Vector3.zero;
        if (particle.Mass <= 0f || beta2 >= 1d) return false;
        double gamma = 1d / System.Math.Sqrt(1d - beta2);
        energy = gamma * particle.Mass * RelativisticEvPerUnit * C * C;
        pc = particle.Velocity * (float)(gamma * particle.Mass * RelativisticEvPerUnit * C);
        return true;
    }

    public void Apply(float dt)
    {
        if (harpoonEnabled && Harpoon()) return;
        if (TransferElectron(dt)) return;
        if (ImpactIonize(dt)) return;
        if (AtomImpactIonize(dt)) return;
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

    // Chuyển electron minh họa từ kim loại kiềm/kiềm thổ sang halogen.
    bool Harpoon()
    {
        foreach (var p in particles.Particles)
        {
            if (p is not Atom metal || metal.Charge != 0f || metal.Molecule != null ||
                metal.Def.protons <= 2 || metal.Def.outerElectrons > 2) continue;
            foreach (var q in particles.Particles)
            {
                if (q is not Atom halogen || halogen.Charge != 0f ||
                    halogen.Def.outerElectrons != 7 || halogen == metal) continue;
                float ie = IonizationCatalog.IonizationEnergy(metal.Def.protons, 0);
                float ea = IonizationCatalog.IonizationEnergy(halogen.Def.protons, -1);
                if (!(ie > 0f) || !(ea > 0f) || float.IsInfinity(ie) || float.IsInfinity(ea)) continue;
                Vector3 r = metal.Position - halogen.Position;
                float distance = Mathf.Sqrt(r.sqrMagnitude + Soft * Soft);
                float gap = ie - ea;
                if (gap > 0f && distance > EvPerUnit * K / gap) continue;

                // Nếu halogen đang liên kết, tính chi phí phá các liên kết đó.
                float bondCost = 0f;
                foreach (var neighbor in halogen.Neighbors)
                    bondCost -= Mathf.Min(0f, MolecularForces.EnergyEv(halogen, neighbor));
                float released = EvPerUnit * K / distance - gap - bondCost;
                float mu = metal.Mass * halogen.Mass / (metal.Mass + halogen.Mass);
                if (mu <= 0f) continue;
                Vector3 v = metal.Velocity - halogen.Velocity;
                float kinetic = 0.5f * mu * v.sqrMagnitude * EvPerUnit;
                if (kinetic + released < 0f) continue;
                Vector3 axis = v.sqrMagnitude > 1e-10f ? v.normalized : r.normalized;
                if (axis.sqrMagnitude < 0.5f) axis = Vector3.right;
                Vector3 center = (metal.Velocity * metal.Mass + halogen.Velocity * halogen.Mass)
                                 / (metal.Mass + halogen.Mass);
                Vector3 relative = axis * Mathf.Sqrt(2f * (kinetic + released) / (mu * EvPerUnit));
                Molecule.Detach(halogen);
                metal.Velocity = center + relative * (halogen.Mass / (metal.Mass + halogen.Mass));
                halogen.Velocity = center - relative * (metal.Mass / (metal.Mass + halogen.Mass));
                metal.Charge = 1f;
                halogen.Charge = -1f;
                halogen.CapturedElectrons++;
                Debug.Log($"Harpoon: {metal.Def.symbol} -> {halogen.Def.symbol}, energy change {released:F2} eV.", this);
                return true;
            }
        }
        return false;
    }

    // Illustrative mutual neutralization at closest approach. One electron changes owner.
    bool TransferElectron(float dt)
    {
        foreach (var donor in particles.Particles)
        {
            if (donor is not Atom negative || donor.Charge != -1f || donor.IsMetastableAnion || negative.Molecule != null) continue;
            float affinity = IonizationCatalog.IonizationEnergy(negative.Def.protons, -1);
            if (float.IsInfinity(affinity)) continue;

            foreach (var acceptor in particles.Particles)
            {
                if (acceptor is not Atom positive || acceptor.Charge < 1f || positive.Molecule != null) continue;
                int q = Mathf.RoundToInt(acceptor.Charge);
                float binding = IonizationCatalog.IonizationEnergy(positive.Def.protons, q - 1);
                if (float.IsInfinity(binding)) continue;
                Vector3 r = donor.Position - acceptor.Position;
                Vector3 v = donor.Velocity - acceptor.Velocity;
                float radial = Vector3.Dot(r, v);
                if (r.sqrMagnitude > transferRadius * transferRadius || radial < 0f ||
                    radial - v.sqrMagnitude * dt >= 0f) continue;

                // Neutralizing removes the attractive Coulomb potential at this distance.
                float released = binding - affinity - EvPerUnit * K * q
                    / Mathf.Sqrt(r.sqrMagnitude + Soft * Soft);
                if (released <= 0f || Random.value >= transferChance) continue;
                donor.Charge = 0f;
                acceptor.Charge = q - 1;
                donor.CapturedElectrons = Mathf.Max(0, donor.CapturedElectrons - 1);
                acceptor.CapturedElectrons++;
                donor.TemporaryAnionRemainingFs = donor.TemporaryAnionEnergyEv = 0f;
                photons.Emit((donor.Position + acceptor.Position) * 0.5f, Random.onUnitSphere, released);
                photonEv += released;
                Debug.Log($"Electron transfer: {negative.Def.symbol}- to {positive.Def.symbol}{q}+, photon {released:F2} eV.", this);
                return true;
            }
        }
        return false;
    }

    void LateUpdate()
    {
        DecayTemporaryAnions();
        var list = particles.Particles;
        if (list.Count == 0) { photonEv = 0; panel.Chart.Clear(); return; }
        if (!panel.Running || (timer += Time.deltaTime) < 0.1f) return;
        timer = 0f;

        float kinetic = 0f, potential = 0f;
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] is Atom c) potential += BondAngles.EnergyEv(c);
            kinetic += 0.5f * list[i].Mass * list[i].Velocity.sqrMagnitude * EvPerUnit;
            if (list[i].Id == "hydrogen") potential -= Ry;
            for (int j = i + 1; j < list.Count; j++){
                Atom x = list[i] as Atom, y = list[j] as Atom;
                if (x == null || y == null || x.Molecule == null || x.Molecule != y.Molecule)
                    potential += EvPerUnit * K * list[i].Charge * list[j].Charge
                        / Mathf.Sqrt((list[i].Position - list[j].Position).sqrMagnitude + Soft * Soft);
                if (x != null && y != null)
                    potential += MolecularForces.EnergyEv(x, y) + MolecularForces.IonicCoreEnergyEv(x, y);
            }
        }
        panel.Chart.Push(kinetic, potential, (float)photonEv);
    }

    // Xét ion +1 và nguyên tử trung hòa nhận electron.
    bool CaptureByIon(float dt)
    {
        foreach (var view in particles.Views)
        {
            Particle e = view.Model;
            if (e.Id != "electron") continue;

            foreach (var ion in particles.Particles)
            {
                AtomDef atom = AtomCatalog.Find(ion.Id);
                if (atom == null) continue;
                if (ion is Atom bondedAtom && bondedAtom.Partner != null) continue;

                int q = Mathf.RoundToInt(ion.Charge);

                // Cửa sổ bắt và xác suất là xấp xỉ minh họa. Tuổi thọ lấy từ bảng NIST.
                if (q == 0 && IonizationCatalog.TryGetMetastable(atom.protons, out var state))
                {
                    Vector3 rMeta = e.Position - ion.Position, vMeta = e.Velocity - ion.Velocity;
                    float radial = Vector3.Dot(rMeta, vMeta);
                    if (rMeta.sqrMagnitude >= 25f || radial < 0f ||
                        radial - vMeta.sqrMagnitude * dt >= 0f) continue;
                    float muMeta = ion.Mass * e.Mass / (ion.Mass + e.Mass);
                    float incomingMeta = 0.5f * muMeta * vMeta.sqrMagnitude * EvPerUnit;
                    if (Mathf.Abs(incomingMeta - state.resonanceEnergyEv) > metastableCaptureWindowEv ||
                        Random.value >= temporaryAttachmentChance) continue;
                    ion.Velocity = (ion.Velocity * ion.Mass + e.Velocity * e.Mass) / (ion.Mass + e.Mass);
                    ion.Charge = -1;
                    ion.IsMetastableAnion = true;
                    ion.TemporaryAnionEnergyEv = incomingMeta;
                    ion.TemporaryAnionRemainingFs = -state.lifetimeUs * 1e9f * metastableDisplayTimeScale
                        * Mathf.Log(Mathf.Clamp(Random.value, 0.000001f, 0.999999f));
                    particles.Remove(view);
                    Debug.Log($"Metastable anion formed: {state.state} (time compressed).");
                    return true;
                }

                if (q == -1 && IonizationCatalog.TryGetTemporaryAnion(atom.protons,
                        out float cost, out float lifetime))
                {
                    Vector3 separation = e.Position - ion.Position;
                    Vector3 relative = e.Velocity - ion.Velocity;
                    float radial = Vector3.Dot(separation, relative);
                    if (separation.sqrMagnitude >= 25f || radial < 0f ||
                        radial - relative.sqrMagnitude * dt >= 0f) continue;
                    float reducedMass = ion.Mass * e.Mass / (ion.Mass + e.Mass);
                    float incoming = 0.5f * reducedMass * relative.sqrMagnitude * EvPerUnit;
                    if (incoming < cost || Random.value >= temporaryAttachmentChance) continue;

                    ion.Velocity = (ion.Velocity * ion.Mass + e.Velocity * e.Mass) / (ion.Mass + e.Mass);
                    ion.Charge = -2;
                    ion.TemporaryAnionEnergyEv = incoming;
                    ion.TemporaryAnionRemainingFs = -lifetime * Mathf.Log(Mathf.Clamp(Random.value, 0.000001f, 0.999999f));
                    particles.Remove(view);
                    Debug.Log($"Temporary anion formed: {atom.symbol}2-, illustrative lifetime.");
                    return true;
                }

                // +1 → 0 hoặc 0 → -1
                if (q != 1 && q != 0) continue;

                float bindingEnergy = q == 1
                    ? IonizationCatalog.IonizationEnergy(atom.protons, 0)
                    : IonizationCatalog.IonizationEnergy(atom.protons, -1);

                if (float.IsInfinity(bindingEnergy)) continue;

                Vector3 r = e.Position - ion.Position, v = e.Velocity - ion.Velocity;
                float vr = Vector3.Dot(r, v);
                // chỉ xét đúng lúc electron vừa qua điểm gần nhất
                if (r.sqrMagnitude >= 25f || vr < 0f || vr - v.sqrMagnitude * dt >= 0f) continue;

                float mu = ion.Mass * e.Mass / (ion.Mass + e.Mass);
                // Nguyên tử trung hòa không có thế Coulomb đơn cực.
                float energy = 0.5f * mu * v.sqrMagnitude * EvPerUnit
                            - q * EvPerUnit * K / Mathf.Sqrt(r.sqrMagnitude + Soft * Soft);
                float released = energy + bindingEnergy;
                if (released <= 0f) continue;

                if (debugCapture)
                {
                    // One trial at closest approach, after the binding-energy check.
                    if (Random.value >= debugCaptureChance) continue;
                }
                else if (energy <= 0f)
                {
                    if (Random.value >= boundDecayChance) continue;
                }
                else
                {
                    float E = Mathf.Max(energy, 0.01f);
                    float sigma = 2.105e-6f * bindingEnergy * bindingEnergy / (E * (bindingEnergy + E));
                    float b = Vector3.Cross(r, v).magnitude / Mathf.Sqrt(2f * E / EvPerUnit / mu);
                    if (Mathf.PI * b * b >= captureBoost * sigma) continue;
                }

                ion.Velocity = (ion.Velocity * ion.Mass + e.Velocity * e.Mass) / (ion.Mass + e.Mass);
                ion.Charge = q - 1;
                ion.CapturedElectrons++;
                particles.Remove(view);

                photons.Emit(ion.Position, Random.onUnitSphere, released);
                photonEv += released;
                if (debugCapture)
                    Debug.Log($"Debug attachment: {atom.symbol}, charge {q} -> {q - 1}, photon {released:F3} eV.", this);
                return true;                  // danh sách đã đổi, thoát ngay
            }

        }
        return false;
    }

    void DecayTemporaryAnions()
    {
        if (!panel.Running) return;
        float dt = panel.Speed * 0.001f * Mathf.Min(Time.deltaTime, 1f / 30f);
        var list = particles.Particles;
        for (int i = list.Count - 1; i >= 0; i--)
        {
            Particle ion = list[i];
            if (ion.TemporaryAnionRemainingFs <= 0f) continue;
            ion.TemporaryAnionRemainingFs -= dt;
            if (ion.TemporaryAnionRemainingFs > 0f) continue;

            float energy = ion.TemporaryAnionEnergyEv;
            float electronMass = Particle.DefaultMass;
            float mu = ion.Mass * electronMass / (ion.Mass + electronMass);
            Vector3 relative = Random.onUnitSphere * Mathf.Sqrt(2f * energy / (EvPerUnit * mu));
            Vector3 centerVelocity = ion.Velocity;
            ion.Velocity = centerVelocity - relative * (electronMass / (ion.Mass + electronMass));
            ion.Charge = ion.IsMetastableAnion ? 0 : Mathf.RoundToInt(ion.Charge) + 1;
            ion.IsMetastableAnion = false;
            ion.TemporaryAnionRemainingFs = ion.TemporaryAnionEnergyEv = 0f;
            particles.Spawn("electron", ion.Position + relative.normalized * 1f,
                centerVelocity + relative * (ion.Mass / (ion.Mass + electronMass)));
            Debug.Log($"Temporary anion decayed: {ion.Id}-, electron released.");
        }
    }

    // Xét một lần khi đi qua điểm gần nhất trong bước thời gian.
    static bool ClosestApproach(Vector3 r, Vector3 v, float dt, out Vector3 closest)
    {
        closest = r;
        float vv = v.sqrMagnitude;
        if (vv <= 1e-12f || dt <= 0f) return false;
        float elapsed = Vector3.Dot(r, v) / vv;
        if (elapsed < 0f || elapsed >= dt) return false;
        closest = r - v * elapsed;
        return true;
    }

    static float Coulomb(float q1, float q2, Vector3 separation) =>
        EvPerUnit * K * q1 * q2 / Mathf.Sqrt(separation.sqrMagnitude + Soft * Soft);

    // Va chạm nguyên tử tự do. Xác suất minh họa theo ngưỡng và tham số va chạm.
    bool AtomImpactIonize(float dt)
    {
        var views = particles.Views;
        for (int i = 0; i < views.Count; i++)
        {
            if (views[i].Model is not Atom a || a.Molecule != null) continue;
            for (int j = i + 1; j < views.Count; j++)
            {
                if (views[j].Model is not Atom b || b.Molecule != null) continue;
                Vector3 r = a.Position - b.Position, v = a.Velocity - b.Velocity;
                if (!ClosestApproach(r, v, dt, out Vector3 closest)) continue;
                float radius = Mathf.Max(0.1f, (a.Diameter + b.Diameter) * 0.5f);
                if (closest.sqrMagnitude >= radius * radius) continue;

                // Chọn ngẫu nhiên nguyên tử bị ion hóa nếu cả hai đều có thể mất electron.
                bool flip = Random.value < 0.5f;
                for (int attempt = 0; attempt < 2; attempt++)
                {
                    int targetIndex = (flip ^ (attempt == 1)) ? i : j;
                    int otherIndex = targetIndex == i ? j : i;
                    var target = (Atom)views[targetIndex].Model;
                    var other = (Atom)views[otherIndex].Model;
                    int q = Mathf.RoundToInt(target.Charge);
                    float threshold = IonizationCatalog.IonizationEnergy(target.Def.protons, q);
                    if (!(threshold > 0f) || float.IsInfinity(threshold)) continue;
                    float mass = target.Mass + other.Mass;
                    if (mass <= 0f || other.Mass <= 0f || target.Mass <= 0f) continue;
                    Vector3 rel = target.Velocity - other.Velocity;
                    float mu = target.Mass * other.Mass / mass;
                    float energy = 0.5f * mu * rel.sqrMagnitude * EvPerUnit;
                    if (energy <= threshold) continue;
                    float geometry = 1f - closest.sqrMagnitude / (radius * radius);
                    float chance = atomImpactChance * geometry * (1f - threshold / energy);
                    if (Random.value >= chance) return false;

                    Vector3 direction = (target.Position - other.Position).normalized;
                    if (direction.sqrMagnitude < 0.5f) direction = Random.onUnitSphere;
                    float distance = Mathf.Max(target.Diameter * 0.5f, 0.5f) + 0.5f;
                    Vector3 electronPosition = target.Position + direction * distance;
                    float initialU = Coulomb(target.Charge, other.Charge, target.Position - other.Position);
                    float finalU = Coulomb(q + 1, other.Charge, target.Position - other.Position)
                        + Coulomb(q + 1, -1f, target.Position - electronPosition)
                        + Coulomb(other.Charge, -1f, other.Position - electronPosition);
                    float available = energy - threshold + initialU - finalU;
                    if (available <= 0f) continue;

                    // Chia động năng bằng tọa độ Jacobi để giữ tổng động lượng.
                    float me = Particle.DefaultMass;
                    float targetMass = target.Mass - me;
                    if (targetMass <= 0f) continue;
                    float heavyMass = targetMass + other.Mass;
                    float totalMass = heavyMass + me;
                    float muElectron = heavyMass * me / totalMass;
                    float muHeavy = targetMass * other.Mass / heavyMass;
                    float fraction = Random.Range(0.1f, 0.7f);
                    Vector3 w = (rel.normalized + Random.onUnitSphere * 0.35f).normalized
                        * Mathf.Sqrt(2f * available * (1f - fraction) / (EvPerUnit * muHeavy));
                    Vector3 u = direction * Mathf.Sqrt(2f * available * fraction / (EvPerUnit * muElectron));
                    Vector3 vc = (target.Velocity * target.Mass + other.Velocity * other.Mass) / mass;
                    Vector3 heavyVelocity = vc - u * (me / totalMass);
                    Vector3 targetVelocity = heavyVelocity + w * (other.Mass / heavyMass);
                    other.Velocity = heavyVelocity - w * (targetMass / heavyMass);
                    string targetId = target.Id;
                    if (target.Def.protons == 1 && q == 0)
                    {
                        Vector3 position = target.Position;
                        particles.Remove(views[targetIndex]);
                        particles.Spawn("proton", position, targetVelocity);
                    }
                    else
                    {
                    target.Mass = targetMass;
                    target.Velocity = targetVelocity;
                    target.Charge = q + 1;
                    target.CapturedElectrons = Mathf.Max(0, target.CapturedElectrons - 1);
                    target.IsMetastableAnion = false;
                    target.TemporaryAnionRemainingFs = target.TemporaryAnionEnergyEv = 0f;
                    }
                    particles.Spawn("electron", electronPosition, vc + u * (heavyMass / totalMass));
                    Debug.Log($"Atom impact ionization: {targetId} q={q}->{q + 1}, E={energy:F2} eV, I={threshold:F2} eV.", this);
                    return true;
                }
            }
        }
        return false;
    }

    bool ImpactIonize(float dt)
    {
        const float Ke = EvPerUnit * K;
        foreach (var view in particles.Views)
        {
            Particle e = view.Model;
            if (e.Id != "electron") continue;

            foreach (var target in particles.Views)
            {
                Particle ion = target.Model;
                if (ion is Atom linked && linked.Molecule != null) continue;
                AtomDef atom = AtomCatalog.Find(ion.Id);
                if (atom == null) continue;   // nếu đã thêm liên kết: bỏ qua cả ion.Partner != null

                int q = Mathf.RoundToInt(ion.Charge);
                float I = IonizationCatalog.IonizationEnergy(atom.protons, q);
                if (!(I > 0f) || float.IsInfinity(I)) continue;

                Vector3 r = e.Position - ion.Position, v = e.Velocity - ion.Velocity;
                if (!ClosestApproach(r, v, dt, out Vector3 closest)) continue;

                float mu = ion.Mass * e.Mass / (ion.Mass + e.Mass);
                float before = 0.5f * mu * v.sqrMagnitude * EvPerUnit
                            - q * Ke / Mathf.Sqrt(r.sqrMagnitude + Soft * Soft);
                if (before <= I) continue;

                int n = Mathf.Max(1, atom.outerElectrons - Mathf.Max(0, q));
                float sigma = 450f * n * Mathf.Log(before / I) / (before * I);
                if (Mathf.PI * closest.sqrMagnitude >= sigma) continue;

                Vector3 dir = r.sqrMagnitude > 1e-6f ? r.normalized : Random.onUnitSphere;
                float dist = Mathf.Max(ion.Diameter * 0.5f, 0.5f) + 0.5f;
                float after = -2f * (q + 1) * Ke / Mathf.Sqrt(dist * dist + Soft * Soft)
                            + Ke / Mathf.Sqrt(4f * dist * dist + Soft * Soft);
                float kinetic = before - I - after;   // bảo toàn năng lượng
                if (kinetic <= 0f) continue;

                float ionMass = ion.Mass - e.Mass;
                if (ionMass <= 0f) continue;
                float share = Random.value;
                Vector3 u1 = Random.onUnitSphere * Mathf.Sqrt(share);
                Vector3 u2 = Random.onUnitSphere * Mathf.Sqrt(1f - share);
                Vector3 recoil = -(u1 + u2) * (e.Mass / ionMass); // bảo toàn động lượng
                float raw = 0.5f * EvPerUnit * (e.Mass * (u1.sqrMagnitude + u2.sqrMagnitude)
                                                + ionMass * recoil.sqrMagnitude);
                float s = Mathf.Sqrt(kinetic / raw);

                Vector3 vc = (ion.Velocity * ion.Mass + e.Velocity * e.Mass) / (ion.Mass + e.Mass);
                Vector3 center = ion.Position;
                e.Position = center + dir * dist;
                e.Velocity = vc + u1 * s;

                if (atom.protons == 1 && q == 0)
                {
                    particles.Remove(target);
                    particles.Spawn("proton", center, vc + recoil * s);
                }
                else
                {
                    ion.Mass = ionMass;
                    ion.Velocity = vc + recoil * s;
                    ion.Charge = q + 1;
                    ion.CapturedElectrons = Mathf.Max(0, ion.CapturedElectrons - 1);
                    ion.IsMetastableAnion = false;
                    ion.TemporaryAnionRemainingFs = ion.TemporaryAnionEnergyEv = 0f;
                }
                particles.Spawn("electron", center - dir * dist, vc + u2 * s);
                Debug.Log($"Electron impact ionization: {atom.symbol} q={q}->{q + 1}, E={before:F2} eV, I={I:F2} eV.", this);
                return true;   // danh sách đã đổi
            }
        }
        return false;
    }

    [ContextMenu("Test ion hóa do va chạm")]
    void TestImpact()
    {
        particles.Spawn("hydrogen", Vector3.zero, Vector3.zero);
        particles.Spawn("electron", new Vector3(-5f, 0.2f, 0f), Vector3.right * 40f);
    }

    public void EmitBondPhoton(Vector3 position, float ev)
    {
        photons.Emit(position, Random.onUnitSphere, ev);
        photonEv += ev;
    }


}
```

### "Assets/Scripts/View/SimulationChamber.cs"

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
        [SerializeField, Range(0.1f, 10f)] float scale = 1f;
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
        [SerializeField, Range(0.01f, 1f)] float gridFadeStart = 0.05f;
        [SerializeField, Min(0.02f)] float gridFadeEnd = 0.8f;
        [SerializeField, Range(8, 64)] int maxGridDivisionsPerHalf = 24;
        bool showXYGrid = false;
        bool showXZGrid = true;
        bool showYZGrid = false;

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
        Color[] gridColors;
        Vector3[] gridVertices;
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

        public void SetScale(float value)
        {
            scale = Mathf.Clamp(value, 0.1f, 10f);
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

            foreach (var edge in edges)
                if (edge) edge.enabled = ParametersPanel.ShowChamberEdges;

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
                color = Color.white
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
            float minSpacing = MaxSide * 2f / maxGridDivisionsPerHalf;
            float spacing = NiceSpacing(Mathf.Max(minSpacing, worldPerPixel * targetGridPixels * 1.5f));
            if (!Mathf.Approximately(spacing, lastGridSpacing) || lastGridSize != Size)
            {
                lastGridSpacing = spacing;
                lastGridSize = Size;
                BuildGrid(spacing);
            }
            UpdateGridColors();
        }

        void UpdateGridColors()
        {
            if (gridVertices == null || gridColors == null) return;
            float side = Mathf.Max(MaxSide, 0.001f);
            for (int i = 0; i < gridVertices.Length; i++)
            {
                Vector3 world = transform.TransformPoint(gridVertices[i]);
                float distance = Vector3.Distance(view.transform.position, world) / side;
                float fade = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(gridFadeStart,
                    Mathf.Max(gridFadeStart + 0.01f, gridFadeEnd), distance));
                // Native line primitives stay one pixel wide. Alpha softens their appearance.
                gridColors[i] = new Color(0.58f, 0.61f, 0.66f, gridOpacity * 0.6f * (1f - fade));
            }
            gridMesh.colors = gridColors;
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
            gridVertices = vertices.ToArray();
            gridColors = new Color[gridVertices.Length];
            gridMesh.RecalculateBounds();
        }

        static void AddGridLine(List<Vector3> vertices, List<int> indices, Vector3 a, Vector3 b)
        {
            const int segments = 24;
            for (int i = 0; i < segments; i++)
            {
                int start = vertices.Count;
                vertices.Add(Vector3.Lerp(a, b, i / (float)segments));
                vertices.Add(Vector3.Lerp(a, b, (i + 1f) / segments));
                indices.Add(start);
                indices.Add(start + 1);
            }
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

### "Assets/TutorialInfo/Scripts/Editor/ReadmeEditor.cs"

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

### "Assets/TutorialInfo/Scripts/Readme.cs"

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

### "Assets/UI/CreativeBar.cs"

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
    private readonly List<VisualElement> cationCards = new();
    private readonly List<VisualElement> anionCards = new();

    public float Height => bar != null && bar.ClassListContains("bar--closed")
        ? ClosedHeight
        : height;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        DoubleClickInput.Install(root);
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
        DoubleClickInput.Configure(searchField);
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
        LoadSpecies(false, cationCards);
        LoadSpecies(true, anionCards);
        LoadMolecules();

        foreach (var tab in new[] { "Particles", "Atom", "Cation", "Anion", "Molecule", "Saved" })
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

    readonly List<VisualElement> moleculeCards = new();

    private void LoadMolecules()
    {
        moleculeCards.Clear();
        foreach (var molecule in MoleculeCatalog.All())
        {
            var card = CreateCard(new VisualElement { name = "mol~" + molecule.id + "-slot" },
                molecule.formula, null);
            var icon = card.Q<VisualElement>(className: "icon");
            if (icon != null) AddText(icon, molecule.formula, "title");
            moleculeCards.Add(card);
        }
    }

    private void LoadAtoms()
    {
        atomCards.Clear();
        foreach (var atom in AtomCatalog.All())
        {
            string avatarPath = string.IsNullOrWhiteSpace(atom.image)
                ? $"avt/{atom.protons} · {atom.id}"
                : atom.image;

            atomCards.Add(CreateCard(
                new VisualElement { name = atom.id + "-slot" },
                atom.id,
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

    private void LoadSpecies(bool anions, List<VisualElement> destination)
    {
        destination.Clear();
        foreach (var species in IonSpeciesCatalog.All(anions))
        {
            var atom = AtomCatalog.Find(species.atomId);
            if (atom == null) continue;
            string image = string.IsNullOrWhiteSpace(atom.image)
                ? $"avt/{atom.protons} · {atom.id}" : atom.image;
            var card = CreateCard(new VisualElement { name = species.CardId + "-slot" },
                species.Formula, image);
            card.tooltip = species.context == "compound"
                ? $"{species.Formula}: stable in suitable compounds; isolated state is not stable."
                : $"{species.Formula} · {atom.id}";
            destination.Add(card);
        }
    }

    private void RefreshCards()
    {
        cards.Clear();
        cards.scrollOffset = Vector2.zero;

        List<VisualElement> source = activeTab == "Particles" ? particleCards
            : activeTab == "Atom" ? atomCards
            : activeTab == "Cation" ? cationCards
            : activeTab == "Anion" ? anionCards
            : activeTab == "Molecule" ? moleculeCards : null;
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

        string category = activeTab == "Particles" ? "PARTICLES" : activeTab.ToUpperInvariant() + "S";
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

### "Assets/UI/DoubleClickInput.cs"

```csharp
using UnityEngine.UIElements;

/// Chỉ cho nhập văn bản sau khi nhấp đúp vào ô nhập.
public static class DoubleClickInput
{
    static TextField active;
    public static bool IsEditing => active != null;

    public static void Install(VisualElement root)
    {
        root.RegisterCallback<PointerDownEvent>(e =>
        {
            if (active != null && !ContainsTarget(active, e.target as VisualElement))
                EndEditing();
        }, TrickleDown.TrickleDown);
        root.RegisterCallback<DetachFromPanelEvent>(_ =>
        {
            if (active != null && root.Contains(active)) EndEditing();
        });
    }

    public static void Configure(TextField field)
    {
        field.isReadOnly = true;
        field.RegisterCallback<PointerDownEvent>(e =>
        {
            if (e.button != 0 || active == field) return;
            if (e.clickCount >= 2)
            {
                EndEditing();
                active = field;
                field.isReadOnly = false;
                field.Focus();
            }
            // Giữ lần nhấp đầu khỏi chuyển focus vào ô nhập.
            e.StopImmediatePropagation();
        }, TrickleDown.TrickleDown);
        field.RegisterCallback<FocusOutEvent>(e =>
        {
            if (active == field && !ContainsTarget(field, e.relatedTarget as VisualElement))
            {
                active = null;
                field.isReadOnly = true;
            }
        });
        field.RegisterCallback<KeyDownEvent>(e =>
        {
            if (active != field) return;
            if (e.keyCode == UnityEngine.KeyCode.Escape || e.keyCode == UnityEngine.KeyCode.Return ||
                e.keyCode == UnityEngine.KeyCode.KeypadEnter)
            {
                EndEditing();
                e.StopPropagation();
            }
        }, TrickleDown.TrickleDown);
    }

    static bool ContainsTarget(TextField field, VisualElement target) =>
        target != null && (target == field || field.Contains(target));

    public static void EndEditing()
    {
        TextField field = active;
        if (field == null) return;
        active = null;
        field.Blur();
        field.isReadOnly = true;
    }
}
```

### "Assets/UI/EnergyChart.cs"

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

### "Assets/UI/ParametersPanel.cs"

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
```
