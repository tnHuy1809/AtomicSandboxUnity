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
        return Array.Find(all, p => p.id == id);
    }
}
