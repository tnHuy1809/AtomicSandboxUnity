using System;
using UnityEngine;

[Serializable] public class MoleculeDefinition
{
    public string id, formula;
    public MoleculeSite[] atoms;
    public MoleculeLink[] bonds;
}
[Serializable] public class MoleculeSite
{
    public string atom;
    public float x, y, z;
    public Vector3 Position => new Vector3(x, y, z);
}
[Serializable] public class MoleculeLink { public int a, b, order = 1; }

public static class MoleculeCatalog
{
    [Serializable] class Data { public MoleculeDefinition[] molecules; }
    static MoleculeDefinition[] entries;
    public static MoleculeDefinition[] All()
    {
        if (entries != null) return entries;
        var file = Resources.Load<TextAsset>("molecule");
        entries = file ? JsonUtility.FromJson<Data>(file.text)?.molecules : null;
        return entries ??= Array.Empty<MoleculeDefinition>();
    }
    public static MoleculeDefinition Find(string id)
    {
        if (id == null || !id.StartsWith("mol~", StringComparison.Ordinal)) return null;
        return Array.Find(All(), m => m.id == id.Substring(4));
    }
}
