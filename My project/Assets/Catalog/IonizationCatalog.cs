using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class IonizationEntry
{
    public int charge;
    public float energyEv;
}

[Serializable]
public class ElementIonizationData
{
    public int z;
    public string symbol;
    public IonizationEntry[] thresholds;
}

public static class IonizationCatalog
{
    [Serializable]
    class IonizationList
    {
        public string energyUnit;
        public string chargeMeaning;
        public string sourceNote;
        public ElementIonizationData[] elements;
    }

    static Dictionary<(int z, int charge), float> energies;

    public static int MaxIonCharge(int z) => Mathf.Max(0, z);

    /// Returns the energy needed to change charge q to q+1, or positive infinity when no entry exists.
    public static float IonizationEnergy(int z, int q)
    {

        if (q == -1) return Affinity(z);
        Load();
        return energies.TryGetValue((z, q), out float energy)
            ? energy
            : float.PositiveInfinity;
    }

    static void Load()
    {
        if (energies != null) return;

        energies = new Dictionary<(int z, int charge), float>();
        TextAsset file = Resources.Load<TextAsset>("cation");
        if (!file)
        {
            Debug.LogError("Ionization data file 'Resources/cation.json' was not found.");
            return;
        }

        IonizationList data = JsonUtility.FromJson<IonizationList>(file.text);
        if (data?.elements == null)
        {
            Debug.LogError("Ionization data file has no 'elements' array.");
            return;
        }

        foreach (ElementIonizationData element in data.elements)
        {
            if (element == null || element.z < 1 || element.thresholds == null)
            {
                Debug.LogWarning("Ignored an invalid ionization element.");
                continue;
            }

            foreach (IonizationEntry threshold in element.thresholds)
            {
                if (threshold == null || threshold.charge < 0 || threshold.charge >= element.z || threshold.energyEv <= 0f)
                {
                    Debug.LogWarning($"Ignored an invalid ionization threshold for Z={element.z}.");
                    continue;
                }

                var key = (element.z, threshold.charge);
                if (energies.ContainsKey(key))
                    Debug.LogWarning($"Duplicate ionization threshold for Z={element.z}, charge={threshold.charge}; keeping the first value.");
                else
                    energies.Add(key, threshold.energyEv);
            }
        }

        Debug.Log($"Loaded {energies.Count} ionization threshold(s) from Resources/cation.json.");
    }

    [Serializable]
    class AnionEntry
    {
        public int z;
        public float affinityEv;
        public bool boundAnion;
        public float temporarySecondAttachmentCostEv;
        public float temporaryLifetimeFs;
    }

    [Serializable]
    class AnionList
    {
        public AnionEntry[] elements;
        public MetastableAnion[] metastableAnions;
    }

    [Serializable]
    public class MetastableAnion
    {
        public int z;
        public string state;
        public float lifetimeUs, lifetimeUncertaintyUs, bindingToExcitedParentEv, resonanceEnergyEv;
        public OrbitalDef[] subshells;
    }

    // Phân bố electron theo phân lớp đã ghi; zeff và hướng orbital chỉ dùng để vẽ.
    public static List<OrbitalDef> DisplayMetastableOrbitals(AtomDef atom, MetastableAnion state)
    {
        var result = new List<OrbitalDef>();
        if (state.subshells == null) return result;
        foreach (var shell in state.subshells)
        {
            float zeff = 1f;
            foreach (var original in atom.orbitals)
                if (original.n == shell.n && original.l == shell.l) { zeff = original.zeff; break; }
            int degeneracy = 2 * shell.l + 1;
            for (int m = -shell.l; m <= shell.l; m++)
            {
                int count = shell.count / degeneracy + (m + shell.l < shell.count % degeneracy ? 1 : 0);
                if (count == 0) continue;
                result.Add(new OrbitalDef { n = shell.n, l = shell.l, m = m, count = count, zeff = zeff });
            }
        }
        return result;
    }

    static Dictionary<int, float> affinities;
    static Dictionary<int, (float cost, float lifetime)> temporaryAnions;
    static Dictionary<int, MetastableAnion> metastable;

    public static bool TryGetMetastable(int z, out MetastableAnion state)
    {
        Affinity(z);
        return metastable.TryGetValue(z, out state);
    }

    public static bool TryGetExtraOrbital(AtomDef atom, List<(int n, int l, int m)> added,
        out int n, out int l, out int m, out int occupied, out float effectiveZ)
    {
        n = l = m = occupied = 0;
        effectiveZ = 0f;
        float affinity = Affinity(atom.protons);
        if (float.IsInfinity(affinity) && !TryGetMetastable(atom.protons, out _)) return false;
        OrbitalDef orbital = AtomCatalog.ExtraElectron(atom, added);
        if (orbital == null) return false;
        n = orbital.n; l = orbital.l; m = orbital.m;
        occupied = orbital.count; effectiveZ = orbital.zeff;
        return true;
    }

    /// Tham số minh họa cho trạng thái cộng hưởng, không phải ái lực đo được.
    public static bool TryGetTemporaryAnion(int z, out float cost, out float lifetime)
    {
        Affinity(z);
        if (temporaryAnions.TryGetValue(z, out var entry))
        {
            cost = entry.cost;
            lifetime = entry.lifetime;
            return true;
        }
        cost = lifetime = 0f;
        return false;
    }

    static float Affinity(int z)
    {
        if (affinities == null)
        {
            affinities = new Dictionary<int, float>();
            temporaryAnions = new Dictionary<int, (float, float)>();
            metastable = new Dictionary<int, MetastableAnion>();
            TextAsset file = Resources.Load<TextAsset>("anion");
            if (!file)
                Debug.LogError("Missing Resources/anion.json.");
            else
            {
                AnionList data = JsonUtility.FromJson<AnionList>(file.text);
                if (data?.metastableAnions != null)
                    foreach (var state in data.metastableAnions)
                        if (state != null && state.z > 0 && state.lifetimeUs > 0f &&
                            state.resonanceEnergyEv > 0f && state.bindingToExcitedParentEv > 0f)
                            metastable[state.z] = state;
                if (data?.elements != null)
                    foreach (AnionEntry a in data.elements)
                    {
                        if (a == null) continue;
                        if (a.boundAnion && a.affinityEv > 0f)
                            affinities[a.z] = a.affinityEv;
                        if (a.boundAnion && a.temporarySecondAttachmentCostEv > 0f && a.temporaryLifetimeFs > 0f)
                            temporaryAnions[a.z] = (a.temporarySecondAttachmentCostEv, a.temporaryLifetimeFs);
                    }
            }
        }

        return affinities.TryGetValue(z, out float ea) ? ea : float.PositiveInfinity;
    }
}
