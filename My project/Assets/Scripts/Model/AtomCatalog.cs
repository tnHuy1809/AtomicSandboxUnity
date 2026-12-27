using System;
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
}

public static class AtomCatalog
{
    [Serializable] class List { public AtomDef[] atoms; }

    public static AtomDef Find(string id) => Array.Find(
        JsonUtility.FromJson<List>(Resources.Load<TextAsset>("atoms").text).atoms,
        a => a.id == id);
}