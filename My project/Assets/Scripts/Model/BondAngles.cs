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
