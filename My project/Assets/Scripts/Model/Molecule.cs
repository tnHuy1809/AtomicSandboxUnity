using System.Collections.Generic;
using System.Linq;

public class Molecule
{
    public readonly IReadOnlyList<Atom> Atoms;

    public string Formula
    {
        get
        {
            var elements = Atoms.GroupBy(a => a.Def.symbol)
                .ToDictionary(g => g.Key, g => g.Count());
            bool hasCarbon = elements.ContainsKey("C");
            return string.Concat(elements.Keys
                .OrderBy(s => hasCarbon && s == "C" ? 0 : hasCarbon && s == "H" ? 1 : 2)
                .ThenBy(s => s, System.StringComparer.Ordinal)
                .Select(s => s + (elements[s] == 1 ? "" : Subscript(elements[s]))));
        }
    }

    static string Subscript(int count)
    {
        const string digits = "₀₁₂₃₄₅₆₇₈₉";
        return new string(count.ToString(System.Globalization.CultureInfo.InvariantCulture)
            .Select(c => digits[c - '0']).ToArray());
    }

    public Molecule(Atom a, Atom b, int order = 1)
    {
        var members = new HashSet<Atom>();
        if (a.Molecule != null) members.UnionWith(a.Molecule.Atoms);
        if (b.Molecule != null) members.UnionWith(b.Molecule.Atoms);
        members.Add(a);
        members.Add(b);
        Atoms = members.ToList();
        if (!a.Neighbors.Contains(b)) a.Neighbors.Add(b);
        if (!b.Neighbors.Contains(a)) b.Neighbors.Add(a);
        a.Orders[b] = order;
        b.Orders[a] = order;
        foreach (var atom in Atoms) atom.Molecule = this;
    }

    Molecule(IReadOnlyList<Atom> atoms) => Atoms = atoms;

    public static int BondCount(Atom atom) => atom?.Neighbors.Count ?? 0;

    public static int BondOrder(Atom a, Atom b) =>
        a != null && b != null && a.Orders.TryGetValue(b, out int order) ? order : 0;

    public static void Detach(Atom atom)
    {
        if (atom == null) return;
        foreach (var partner in atom.Neighbors.ToArray()) Unlink(atom, partner);
    }

    public static void Unlink(Atom a, Atom b)
    {
        a.CooledNeighbors.Remove(b);
        b.CooledNeighbors.Remove(a);
        a.Neighbors.Remove(b);
        b.Neighbors.Remove(a);
        a.Orders.Remove(b);
        b.Orders.Remove(a);
        Rebuild(a);
        Rebuild(b);
    }

    static void Rebuild(Atom root)
    {
        var seen = new HashSet<Atom>();
        var pending = new Stack<Atom>();
        pending.Push(root);
        while (pending.Count > 0)
        {
            Atom a = pending.Pop();
            if (!seen.Add(a)) continue;
            foreach (var n in a.Neighbors) pending.Push(n);
        }
        var molecule = new Molecule(seen.ToList());
        foreach (var a in seen) a.Molecule = seen.Count > 1 ? molecule : null;
    }
}
