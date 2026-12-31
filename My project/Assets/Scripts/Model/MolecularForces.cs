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
