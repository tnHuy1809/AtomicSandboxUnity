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
        var molecule = MoleculeCatalog.Find(id);
        if (molecule?.atoms != null && molecule.atoms.Length > 0)
        {
            var first = AtomCatalog.Find(molecule.atoms[0].atom);
            if (first == null) return null;
            return new ParticleDef { id = id, atomId = first.id, label = molecule.formula,
                family = "molecule", mass = first.mass, charge = 0f, displayDiameter = first.radius * 2f };
        }
        if (id != null && id.StartsWith("species~", StringComparison.Ordinal))
            return IonSpeciesCatalog.FindParticle(id);
        all ??= JsonUtility.FromJson<List>(Resources.Load<TextAsset>("particles").text).particles;
        var def = Array.Find(all, p => p.id == id);
        if (def != null) return def;

        var atom = AtomCatalog.Find(id);   // nguyên tử lấy thẳng từ atoms.json
        if (atom == null) return null;
        return new ParticleDef
        {
            id = atom.id, atomId = atom.id, label = atom.id, image = atom.image,
            family = "atom", mass = atom.mass, charge = atom.charge,
            displayDiameter = 2f * atom.radius
        };
    }
}

[Serializable]
public class IonSpecies
{
    public int z, charge;
    public string atomId, symbol, context;
    public float decayMeanFs, decayEnergyEv;
    public string CardId => $"species~{z}~{charge}";
    public string Formula
    {
        get
        {
            const string digits = "⁰¹²³⁴⁵⁶⁷⁸⁹";
            int magnitude = Mathf.Abs(charge);
            return symbol + (magnitude == 1 ? "" : digits[magnitude].ToString())
                + (charge > 0 ? "⁺" : "⁻");
        }
    }
}

public static class IonSpeciesCatalog
{
    [Serializable] class SpeciesList { public IonSpecies[] species; }
    static IonSpecies[] positive, negative;

    static IonSpecies[] Load(string resource)
    {
        var file = Resources.Load<TextAsset>(resource);
        if (!file) return Array.Empty<IonSpecies>();
        return JsonUtility.FromJson<SpeciesList>(file.text)?.species ?? Array.Empty<IonSpecies>();
    }

    public static IonSpecies[] All(bool anions)
    {
        if (anions) return negative ??= Load("anion_list");
        return positive ??= Load("cation_list");
    }

    public static ParticleDef FindParticle(string id)
    {
        foreach (bool anions in new[] { false, true })
        foreach (var species in All(anions))
        {
            if (species.CardId != id) continue;
            var atom = AtomCatalog.Find(species.atomId);
            if (atom == null) return null;
            return new ParticleDef
            {
                id = atom.id, atomId = atom.id, label = species.Formula, family = "atom",
                mass = atom.mass, charge = species.charge, displayDiameter = 2f * atom.radius
            };
        }
        return null;
    }

    public static void InitializeDecay(string cardId, Particle particle)
    {
        if (cardId == null || !cardId.StartsWith("species~", StringComparison.Ordinal)) return;
        foreach (var species in All(true))
        {
            if (species.CardId != cardId || species.decayMeanFs <= 0f || species.decayEnergyEv <= 0f) continue;
            particle.TemporaryAnionEnergyEv = species.decayEnergyEv;
            particle.TemporaryAnionRemainingFs = -species.decayMeanFs
                * Mathf.Log(Mathf.Clamp(UnityEngine.Random.value, 0.000001f, 0.999999f));
            return;
        }
    }
}
