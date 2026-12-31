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

    static int LoneCount(Atom a) => a.Def.protons <= 2 ? 0
        : Mathf.Max(0, (a.Def.outerElectrons - Mathf.RoundToInt(a.Charge) - a.UsedValence) / 2);

    static float Weight(int i, int bonds) => i < bonds ? 1f : LoneWeight;

    /// Gọi mỗi bước mô phỏng, sau vòng lực cặp và trước Kick.
    public static void Apply(Atom center)
    {
        int bonds = center.Neighbors.Count;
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
