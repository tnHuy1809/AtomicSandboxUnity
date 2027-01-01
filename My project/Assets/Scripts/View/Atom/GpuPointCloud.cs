using System;
using UnityEngine;
using UnityEngine.Rendering;

/// Render điểm xác suất bằng buffer chỉ cập nhật khi phân bố thay đổi.
public sealed class GpuPointCloud : IDisposable
{
    public struct Sample
    {
        public Vector4 position;
        public Vector4 color;
        public Sample(Vector3 p, Color c, bool positive = false)
        {
            position = new Vector4(p.x, p.y, p.z, positive ? 1f : 0f);
            color = c;
        }
    }

    GraphicsBuffer buffer;
    Material material;
    readonly MaterialPropertyBlock properties = new();
    int count;

    public bool Available => SystemInfo.supportsComputeShaders && SystemInfo.graphicsShaderLevel >= 45;

    public void Set(int size, Func<int, Sample> sample)
    {
        if (!Available || size <= 0) { count = 0; return; }
        if (buffer == null || buffer.count != size)
        {
            buffer?.Dispose();
            buffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, size, 32);
        }
        var data = new Sample[size];
        for (int i = 0; i < size; i++) data[i] = sample(i);
        buffer.SetData(data);
        count = size;
    }

    public bool Draw(Matrix4x4 localToWorld, float time, float pointSize, float brightness,
        bool slice = false, bool phase = false, int drawCount = 0, float rate = 2f)
    {
        if (!Available || count == 0 || buffer == null) return false;
        if (!material)
        {
            var shader = Resources.Load<Shader>("Shader/GpuProbability");
            if (!shader || !shader.isSupported) return false;
            material = new Material(shader);
        }
        properties.SetBuffer("_Samples", buffer);
        properties.SetMatrix("_LocalToWorld", localToWorld);
        properties.SetFloat("_Clock", time);
        properties.SetFloat("_Rate", rate);
        properties.SetFloat("_Size", pointSize);
        properties.SetFloat("_Brightness", brightness);
        properties.SetFloat("_Slice", slice ? 1f : 0f);
        properties.SetFloat("_Phase", phase ? 1f : 0f);
        properties.SetInt("_Count", count);
        var rp = new RenderParams(material)
        {
            matProps = properties,
            worldBounds = new Bounds(localToWorld.MultiplyPoint3x4(Vector3.zero), Vector3.one * 100000f),
            shadowCastingMode = ShadowCastingMode.Off,
            receiveShadows = false
        };
        int n = drawCount > 0 ? drawCount : count;
        Graphics.RenderPrimitives(rp, MeshTopology.Triangles, n * 6, 1);
        return true;
    }

    public void Dispose()
    {
        buffer?.Dispose();
        buffer = null;
        if (material) UnityEngine.Object.Destroy(material);
    }
}
