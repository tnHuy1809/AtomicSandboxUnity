using System.Collections.Generic;
using Automica.View;
using UnityEngine;
using UnityEngine.Rendering;

/// Vẽ điện trường tổng hợp trên khắp buồng bằng các đoạn đường sức ngắn.
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class BoxFieldView : MonoBehaviour
{
    [SerializeField] ParticleDragDrop particles;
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
