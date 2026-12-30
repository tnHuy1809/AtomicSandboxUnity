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
    [SerializeField] bool showSphereIntersections = true;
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
        int used = 0;
        var cam = Camera.main;
        if (showSphereIntersections && cam && particles)
        {
            var list = particles.Particles;
            for (int i = 0; i < list.Count; i++)
            for (int j = i + 1; j < list.Count; j++)
            {
                if (list[i] is not Atom a || list[j] is not Atom b) continue;
                float ra = a.Diameter * 0.5f, rb = b.Diameter * 0.5f;
                Vector3 delta = b.Position - a.Position;
                float d = delta.magnitude;
                if (d <= Mathf.Abs(ra - rb) || d >= ra + rb || d < 0.0001f) continue;
                // Intersection of two spheres is a circle in a plane normal to their centers.
                Vector3 normal = delta / d;
                float offset = (ra * ra - rb * rb + d * d) / (2f * d);
                float radius = Mathf.Sqrt(Mathf.Max(0f, ra * ra - offset * offset));
                Vector3 center = a.Position + normal * offset;
                Vector3 u = Vector3.Cross(normal, Mathf.Abs(normal.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
                Vector3 v = Vector3.Cross(normal, u);
                if (used == intersectionLines.Count)
                {
                    if (!intersectionMaterial) intersectionMaterial = new Material(Shader.Find("Sprites/Default"));
                    var go = new GameObject("Atom sphere intersection");
                    go.transform.SetParent(transform);
                    var line = go.AddComponent<LineRenderer>();
                    line.sharedMaterial = intersectionMaterial;
                    line.useWorldSpace = true;
                    line.loop = true;
                    line.positionCount = 48;
                    line.startColor = line.endColor = new Color(0.55f, 0.85f, 1f, 0.65f);
                    intersectionLines.Add(line);
                }
                var ring = intersectionLines[used++];
                ring.gameObject.SetActive(true);
                float depth = Mathf.Max(cam.nearClipPlane, Vector3.Dot(center - cam.transform.position, cam.transform.forward));
                ring.widthMultiplier = 2f * depth * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Max(1, cam.pixelHeight);
                for (int k = 0; k < 48; k++)
                {
                    float t = k * Mathf.PI * 2f / 48f;
                    ring.SetPosition(k, center + radius * (u * Mathf.Cos(t) + v * Mathf.Sin(t)));
                }
            }
        }
        for (int i = used; i < intersectionLines.Count; i++) intersectionLines[i].gameObject.SetActive(false);
        UpdateMoleculeOutlines(cam);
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
            float radius = Mathf.Max(a.Def.radius * 1.5f * pixelsPerUnit, 12f);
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
                    float otherRadius = Mathf.Max(member.Def.radius * 1.5f * otherScale, 12f);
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
                float released = MolecularForces.Apply(a, b, radiationOn);
                if (released > 0f) radiation.EmitBondPhoton((a.Position + b.Position) * 0.5f, released);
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
    [ContextMenu("Test H2")]
    void SpawnH2Test()
    {
        Vector3 c = chamber.transform.position;
        particles.Spawn("hydrogen", c - Vector3.right * 0.4f, Vector3.zero);
        particles.Spawn("hydrogen", c + Vector3.right * 0.4f, Vector3.zero);
    }
}
