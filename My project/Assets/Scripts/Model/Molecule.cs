using System.Collections.Generic;
using System.Linq;

// Current two-atom bond model. Extend the bond collection for polyatomic molecules.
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

    public Molecule(Atom a, Atom b)
    {
        Atoms = new[] { a, b };
        a.Molecule = b.Molecule = this;
        a.Partner = b;
        b.Partner = a;
    }

    public static int BondCount(Atom atom) => atom?.Partner != null ? 1 : 0;

    public static void Detach(Atom atom)
    {
        if (atom == null) return;
        Atom partner = atom.Partner;
        if (partner != null)
        {
            partner.Partner = null;
            partner.Molecule = null;
            partner.BondStable = false;
        }
        atom.Partner = null;
        atom.Molecule = null;
        atom.BondStable = false;
    }
}
