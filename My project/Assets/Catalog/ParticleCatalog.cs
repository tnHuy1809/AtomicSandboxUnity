using System;
using UnityEngine;

[Serializable]
public class ParticleDef
{
    public string id, label, image, meshImage, family;
    public float mass, charge, displayDiameter, chargeRadiusFm;
    public float spin, magneticMoment, lifetime;
    public int leptonNumber, baryonNumber;
    public float energyEv;   // chỉ dùng cho photon
    public float radius;
    public string atomId;
}

public static class ParticleCatalog
{
    [Serializable] class List { public ParticleDef[] particles; }
    static ParticleDef[] all;

    public static ParticleDef Find(string id)
    {
        all ??= JsonUtility.FromJson<List>(Resources.Load<TextAsset>("particles").text).particles;
        var def = Array.Find(all, p => p.id == id);
        if (def != null) return def;

        var atom = AtomCatalog.Find(id);   // nguyên tử lấy thẳng từ atoms.json
        if (atom == null) return null;
        return new ParticleDef
        {
            id = atom.id, atomId = atom.id, label = atom.symbol, image = atom.image,
            family = "atom", mass = atom.mass, charge = atom.charge,
            displayDiameter = 2f * atom.radius
        };
    }
}
