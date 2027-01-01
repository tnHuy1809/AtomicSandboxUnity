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
    GraphicsBuffer chargeBuffer;
    Vector4[] chargeData = System.Array.Empty<Vector4>();
    bool gpuField;

    void Awake()
    {
        mesh = new Mesh { name = "Electric field grid", indexFormat = IndexFormat.UInt32 };
        mesh.MarkDynamic();
        GetComponent<MeshFilter>().sharedMesh = mesh;
        meshRenderer = GetComponent<MeshRenderer>();
        var shader = Resources.Load<Shader>("Shader/GpuBoxField");
        gpuField = SystemInfo.supportsComputeShaders && shader && shader.isSupported;
        material = new Material(gpuField ? shader : Shader.Find("Sprites/Default"));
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
        if (gpuField) UpdateGpuCharges(size, spacing);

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

    void UpdateGpuCharges(Vector3 size, float spacing)
    {
        int count = 0;
        foreach (var p in particles.Particles) if (p.Charge != 0f) count++;
        int capacity = Mathf.NextPowerOfTwo(Mathf.Max(1, count));
        if (chargeBuffer == null || chargeBuffer.count < capacity)
        {
            chargeBuffer?.Dispose();
            chargeBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, capacity, 16);
            chargeData = new Vector4[capacity];
        }
        int i = 0;
        foreach (var p in particles.Particles)
            if (p.Charge != 0f)
                chargeData[i++] = new Vector4(p.Position.x, p.Position.y, p.Position.z, p.Charge);
        if (count > 0) chargeBuffer.SetData(chargeData, 0, 0, count);
        material.SetBuffer("_Charges", chargeBuffer);
        material.SetInt("_ChargeCount", count);
        material.SetFloat("_Spacing", spacing);
        material.SetFloat("_Bend", bendRatio);
        material.SetFloat("_Reference", fieldReference);
        material.SetFloat("_Opacity", opacity);
        material.SetFloat("_FadeStart", cameraFadeStart);
        material.SetFloat("_FadeEnd", Mathf.Max(cameraFadeStart + 0.01f, cameraFadeEnd));
        material.SetFloat("_Extent", Mathf.Max(size.x, Mathf.Max(size.y, size.z)));
    }

    void Edge(Vector3 start, Vector3 delta, Vector3 corner, Vector3 size, float spacing)
    {
        int pieces = Mathf.Clamp(segments, 2, 12);
        for (int i = 0; i <= pieces; i++)
        {
            Vector3 p = start + delta * (i / (float)pieces);
            if (gpuField)
            {
                Vector3 local1 = p - corner;
                float wall = Mathf.Min(Mathf.Min(local1.x, size.x - local1.x),
                    Mathf.Min(Mathf.Min(local1.y, size.y - local1.y), Mathf.Min(local1.z, size.z - local1.z)));
                int vertex = vertices.Count;
                vertices.Add(transform.InverseTransformPoint(p));
                colors.Add(new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(wall / spacing))));
                if (i > 0) { indices.Add(vertex - 1); indices.Add(vertex); }
                continue;
            }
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
        chargeBuffer?.Dispose();
        if (mesh) Destroy(mesh);
        if (material) Destroy(material);
    }
}
