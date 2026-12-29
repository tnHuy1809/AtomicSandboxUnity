using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class IonizationEntry
{
    public int z;
    public int charge;
    public float energyEv;
}

public static class IonizationCatalog
{
    [Serializable]
    class IonizationList
    {
        public string energyUnit;
        public string chargeMeaning;
        public string sourceNote;
        public IonizationEntry[] entries;
    }

    static Dictionary<(int z, int charge), float> energies;

    public static int MaxIonCharge(int z) => Mathf.Max(0, z);

    /// Returns the energy needed to change charge q to q+1, or positive infinity when no entry exists.
    public static float IonizationEnergy(int z, int q)
    {
        if (z < 1 || q < 0 || q >= MaxIonCharge(z)) return float.PositiveInfinity;
        Load();
        return energies.TryGetValue((z, q), out float energy)
            ? energy
            : float.PositiveInfinity;
    }

    static void Load()
    {
        if (energies != null) return;

        energies = new Dictionary<(int z, int charge), float>();
        TextAsset file = Resources.Load<TextAsset>("ion");
        if (!file)
        {
            Debug.LogError("Ionization data file 'Resources/ion.json' was not found.");
            return;
        }

        IonizationList data = JsonUtility.FromJson<IonizationList>(file.text);
        if (data?.entries == null)
        {
            Debug.LogError("Ionization data file has no 'entries' array.");
            return;
        }

        foreach (IonizationEntry entry in data.entries)
        {
            if (entry == null || entry.z < 1 || entry.charge < 0 || entry.energyEv <= 0f)
            {
                Debug.LogWarning("Ignored an invalid ionization data entry.");
                continue;
            }

            var key = (entry.z, entry.charge);
            if (energies.ContainsKey(key))
                Debug.LogWarning($"Duplicate ionization data entry for Z={entry.z}, charge={entry.charge}; keeping the first value.");
            else
                energies.Add(key, entry.energyEv);
        }

        Debug.Log($"Loaded {energies.Count} ionization threshold(s) from Resources/ion.json.");
    }
}
