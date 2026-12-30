using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class OrbitalDef
{
    public int n, l, m, count;
    public float zeff;
}

[Serializable]
public class AtomDef
{
    public string id;
    public float nucleusDiameter;
    public OrbitalDef[] orbitals;

    public float radius;

    public string symbol, image;
    public float mass, charge;
    public int protons, neutrons, outerElectrons;
}

public static class AtomCatalog
{
    [Serializable] class AtomList { public AtomDef[] atoms; }
    static AtomDef[] all;

    public static AtomDef[] All()
    {
        all ??= JsonUtility.FromJson<AtomList>(Resources.Load<TextAsset>("atoms").text).atoms;
        return all;
    }

    public static AtomDef Find(string id) => Array.Find(All(),
        a => string.Equals(a.id, id, StringComparison.OrdinalIgnoreCase));

    public static Atom Create(ParticleDef definition)
    {
        if (definition == null) return null;
        var atom = Find(string.IsNullOrEmpty(definition.atomId) ? definition.id : definition.atomId);
        if (atom == null) return null;
        return new Atom(atom)
        {
            Id = definition.id, DisplayName = atom.id, Mass = definition.mass,
            Charge = definition.charge, Diameter = definition.displayDiameter,
            MeshImagePath = definition.meshImage
        };
    }

    /// Chọn phân lớp còn chỗ và ưu tiên orbital trống trước khi ghép spin.
    public static OrbitalDef ExtraElectron(AtomDef atom,
        IReadOnlyList<(int n, int l, int m)> added = null)
    {
        if (atom?.orbitals == null || atom.orbitals.Length == 0) return null;
        added ??= Array.Empty<(int n, int l, int m)>();
        var os = atom.orbitals;
        int Occupied(int shellN, int angularL, int magneticM) =>
            os.Where(o => o.n == shellN && o.l == angularL && o.m == magneticM).Sum(o => o.count)
            + added.Count(o => o.n == shellN && o.l == angularL && o.m == magneticM);
        int ShellCount(int shellN, int angularL) =>
            Enumerable.Range(-angularL, 2 * angularL + 1).Sum(magnetic => Occupied(shellN, angularL, magnetic));

        var shells = os.Select(o => (o.n, o.l)).Concat(added.Select(o => (o.n, o.l)))
            .Distinct().Where(s => ShellCount(s.n, s.l) < 2 * (2 * s.l + 1))
            .OrderByDescending(s => s.n).ThenByDescending(s => s.l).ToList();
        int n = 0, l = 0;
        if (shells.Count > 0) (n, l) = shells[0];
        else
        {
            // Phân lớp tiếp theo theo thứ tự n+l khi mọi phân lớp hiện có đã đầy.
            for (int sum = 1; sum <= 10 && n == 0; sum++)
            for (int shell = 1; shell <= 7; shell++)
            {
                int angular = sum - shell;
                if (angular < 0 || angular > 3 || angular >= shell) continue;
                if (ShellCount(shell, angular) < 2 * (2 * angular + 1))
                { n = shell; l = angular; break; }
            }
        }
        if (n == 0) return null;
        int m = Enumerable.Range(-l, 2 * l + 1)
            .OrderBy(candidate => Occupied(n, l, candidate) == 0 ? 0 :
                Occupied(n, l, candidate) == 1 ? 1 : 2).First();
        var same = os.FirstOrDefault(o => o.n == n && o.l == l);
        var outer = os.OrderBy(o => o.n).ThenBy(o => o.l).Last();
        return new OrbitalDef { n = n, l = l, m = m, count = Occupied(n, l, m),
            zeff = same != null ? same.zeff : outer.zeff };
    }
}
