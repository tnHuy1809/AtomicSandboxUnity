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

    public string symbol, image;
    public float mass, charge;
    public int protons, neutrons, outerElectrons;
}

public static class AtomCatalog
{
    [Serializable] class List { public AtomDef[] atoms; }
    static AtomDef[] all;

    public static AtomDef[] All()
    {
        all ??= JsonUtility.FromJson<List>(Resources.Load<TextAsset>("atoms").text).atoms;
        return all;
    }

    public static AtomDef Find(string id) => Array.Find(All(), a => a.id == id);
}
