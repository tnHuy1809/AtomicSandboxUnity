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
