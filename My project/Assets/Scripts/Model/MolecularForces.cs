using UnityEngine;

public static class MolecularForces
{
    const float EvPerUnit = 103.64f;

    // Covalent radii in Å for common elements. Other elements use a rough estimate.
    static float Radius(Atom a) => a.Def.protons switch
    {
        1 => 0.31f, 6 => 0.76f, 7 => 0.71f, 8 => 0.66f,
        9 => 0.57f, 14 => 1.11f, 15 => 1.07f, 16 => 1.05f,
        17 => 1.02f, 35 => 1.20f, 53 => 1.39f,
        _ => Mathf.Clamp(a.Def.radius * 0.65f, 0.4f, 2.5f)
    };

    static void Parameters(Atom a, Atom b, out float r0, out float depth)
    {
        int z1 = Mathf.Min(a.Def.protons, b.Def.protons);
        int z2 = Mathf.Max(a.Def.protons, b.Def.protons);
        // Approximate bond energies for selected pairs; fallback is illustrative.
        r0 = Radius(a) + Radius(b);
        depth = (z1, z2) switch
        {
            (1, 1) => 4.75f, (1, 6) => 4.3f, (1, 7) => 4.0f,
            (1, 8) => 4.8f, (6, 6) => 3.6f, (7, 7) => 9.8f,
            (8, 8) => 5.1f, _ => 2f
        };
        if (z1 == 1 && z2 == 1) r0 = 0.741f;
        if (z1 == 7 && z2 == 7) r0 = 1.098f;
        if (z1 == 8 && z2 == 8) r0 = 1.21f;
    }

    public static void Unbind(Particle p)
    {
        if (p is Atom atom) Molecule.Detach(atom);
    }

    public static float PotentialEv(float r)
    {
        float x = Mathf.Exp(-1.944f * (r - 0.741f));
        return 4.75f * ((1f - x) * (1f - x) - 1f);
    }

    public static float PairPotentialEv(Atom a, Atom b, float r)
    {
        Parameters(a, b, out float r0, out float depth);
        float x = Mathf.Exp(Mathf.Min(12f, -1.944f * 0.741f / r0 * (r - r0)));
        return depth * ((1f - x) * (1f - x) - 1f);
    }

    /// Pairwise Morse prototype. Valence limits new links; parameters are approximate.
    public static float Apply(Particle a, Particle b, bool canRadiate)
    {
        if (a is not Atom x || b is not Atom y) return 0f;
        if (Mathf.Abs(a.Charge) > 0.01f || Mathf.Abs(b.Charge) > 0.01f)
        {
            if (x.Neighbors.Contains(y)) Molecule.Unlink(x, y);
            return 0f;
        }
        Parameters(x, y, out float r0, out float depth);
        Vector3 d = a.Position - b.Position;
        float r = d.magnitude;
        bool bonded = x.Neighbors.Contains(y);
        if (r > 2.5f * r0)
        {
            if (bonded) Molecule.Unlink(x, y);
            return 0f;
        }
        if (r < 0.0001f) return 0f;
        bool available = bonded || (Molecule.BondCount(x) < x.Valence && Molecule.BondCount(y) < y.Valence);
        // Saturated atoms retain short range repulsion.
        if (!available && r >= r0) return 0f;
        if (available && !bonded && r < 1.25f * r0) new Molecule(x, y);
        float alpha = 1.944f * 0.741f / r0;
        float exp = Mathf.Exp(Mathf.Min(12f, -alpha * (r - r0)));
        Vector3 force = -2f * alpha * depth / EvPerUnit * exp * (1f - exp) * d / r;
        a.AddForce(force);
        b.AddForce(-force);

        Vector3 v = a.Velocity - b.Velocity;
        if (!canRadiate || !x.Neighbors.Contains(y) || r > 1.1f * r0 || Vector3.Dot(d, v) >= 0f) return 0f;
        if (x.CooledNeighbors.Contains(y)) return 0f;
        // Illustrative energy loss near the well minimum can trap an incoming pair.
        // Keep a small vibration and preserve the center of mass velocity.
        float total = a.Mass + b.Mass;
        float mu = a.Mass * b.Mass / total;
        float ke = 0.5f * mu * v.sqrMagnitude * EvPerUnit;
        float potential = PairPotentialEv(x, y, r);
        float target = -depth + Mathf.Min(0.3f, depth * 0.1f);
        float remainingKe = target - potential;
        const float minEmissionEv = 0.05f;
        if (remainingKe < 0f || ke - remainingKe < minEmissionEv) return 0f;
        Vector3 center = (a.Velocity * a.Mass + b.Velocity * b.Mass) / total;
        v *= Mathf.Sqrt(remainingKe / ke);
        a.Velocity = center + v * (b.Mass / total);
        b.Velocity = center - v * (a.Mass / total);
        x.BondStable = y.BondStable = true;
        x.CooledNeighbors.Add(y);
        y.CooledNeighbors.Add(x);
        return ke - remainingKe;
    }
}
