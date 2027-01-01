using Automica.View;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class ParticleSimulation : MonoBehaviour
{
    const float K = 0.138935f;      // hằng số Coulomb (u·Å³/fs²/e²)
    const float Softening = 0.2f;   // Å, tránh lực vô hạn khi hai hạt chạm nhau
    const float MaxStep = 0.0005f;  // fs
    const int MaxStepsPerFrame = 2048;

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
        total = Mathf.Min(total, MaxStepsPerFrame * MaxStep);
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
