using UnityEngine;
using System.Collections.Generic;

public class Atom : Particle
{
    public readonly AtomDef Def;
    public Molecule Molecule;
    public readonly List<Atom> Neighbors = new();
    public readonly Dictionary<Atom, int> Orders = new();   // bậc của từng liên kết
    public readonly HashSet<Atom> CooledNeighbors = new();
    public Vector3[] LonePairs;
    public bool TetrahedralSeeded;
    public Atom Partner => Neighbors.Count > 0 ? Neighbors[0] : null;
    public bool BondStable;

    public Atom(AtomDef def) => Def = def;

    // Gần đúng cho nguyên tố nhóm chính. O⁻ = 1, N⁺ = 4, O⁺ = 3.
    public int Valence
    {
        get
        {
            int q = Mathf.RoundToInt(Charge);
            if (Def.protons <= 2) return Def.protons == 1 && q == 0 ? 1 : 0;
            int e = Def.outerElectrons - q;
            return e <= 4 ? Mathf.Max(0, e) : Mathf.Max(0, 8 - e);
        }
    }

    public int UsedValence
    {
        get
        {
            int sum = 0;
            foreach (var order in Orders.Values) sum += order;
            return sum;
        }
    }

    public int FreeValence => Mathf.Max(0, Valence - UsedValence);

    static bool Pulls(Atom a) => a.Def.protons == 8 || a.Def.protons == 9;

    public int Capacity(Atom partner)
    {
        if (Mathf.RoundToInt(Charge) == 0 && Pulls(partner))
        {
            if (Def.protons == 16) return 6;
            if (Def.protons == 15) return 5;
        }
        return Valence;
    }

    public int FreeToward(Atom partner) => Mathf.Max(0, Capacity(partner) - UsedValence);

    public bool OverValence
    {
        get
        {
            int max = Valence;
            foreach (var n in Neighbors) max = Mathf.Max(max, Capacity(n));
            return UsedValence > max;
        }
    }
}
