using UnityEngine;

public static class MolecularForces
{
    const float EvPerUnit = 103.64f;
    const float R0 = 0.741f, A = 1.944f, DeEv = 4.75f;
    const float Cutoff = 4f, KeepEv = 0.3f;

    static bool IsH(Particle p) => p is Atom atom && atom.Def.protons == 1 && Mathf.RoundToInt(p.Charge) == 0;

    public static void Unbind(Particle p)
    {
        if (p is Atom atom) Molecule.Detach(atom);
    }

    public static float PotentialEv(float r)
    {
        float x = Mathf.Exp(-A * (r - R0));
        return DeEv * ((1f - x) * (1f - x) - 1f);
    }

    /// Cộng lực Morse, trả về năng lượng photon (eV) nếu có.
    public static float Apply(Particle a, Particle b, bool canRadiate)
    {
        if (a is not Atom x || b is not Atom y || !IsH(a) || !IsH(b)) return 0f;
        bool bonded = x.Partner == y;
        if (!bonded && (Molecule.BondCount(x) >= x.Valence || Molecule.BondCount(y) >= y.Valence)) return 0f;

        Vector3 d = a.Position - b.Position;
        float r = d.magnitude;
        if (r > Cutoff) { if (bonded) Unbind(a); return 0f; }
        if (r < 1e-4f) return 0f;
        if (!bonded) new Molecule(x, y);

        float exponential = Mathf.Exp(-A * (r - R0));
        Vector3 f = -2f * A * (DeEv / EvPerUnit) * exponential * (1f - exponential) / r * d;
        a.AddForce(f);
        b.AddForce(-f);

        Vector3 v = a.Velocity - b.Velocity;
        if (!canRadiate || x.BondStable || r > R0 || Vector3.Dot(d, v) >= 0f) return 0f;

        x.BondStable = y.BondStable = true;
        float total = a.Mass + b.Mass;
        float ke = 0.5f * a.Mass * b.Mass / total * v.sqrMagnitude * EvPerUnit;
        if (ke <= KeepEv) return 0f;

        Vector3 center = (a.Velocity * a.Mass + b.Velocity * b.Mass) / total;
        v *= Mathf.Sqrt(KeepEv / ke);
        a.Velocity = center + v * (b.Mass / total);
        b.Velocity = center - v * (a.Mass / total);
        return ke - KeepEv;
    }
}
