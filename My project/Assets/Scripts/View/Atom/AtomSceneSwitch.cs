using System.Collections.Generic;
using Automica.View;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// Gắn vào một GameObject trong SampleScene.
public class AtomSceneSwitch : MonoBehaviour
{
    const string Sandbox = "SampleScene";
    const string AtomScene = "AtomReal";

    [SerializeField] DragDrop particles;
    [SerializeField] ParticleSelector selector;

    /// Nguyên tử được chọn, AtomRealView đọc giá trị này.
    public static string AtomId { get; private set; }
    public static float AtomCharge { get; private set; }
    public static bool AtomMetastable { get; private set; }
    public static bool ViewMolecule { get; private set; }
    public static string MoleculeFormula { get; private set; }
    public static List<(AtomDef def, Vector3 position, float charge)> MoleculeAtoms { get; private set; }
    public static List<(int a, int b, int order)> MoleculeBonds { get; private set; }

    public struct AtomRealSettings
    {
        public float scale, yaw, pitch, samplesPerSecond, brightness;
        public float nucleonRate, nucleonLifetime, fmPerSecond;
        public int orbitalIndex;
        public bool slice, paused;
    }

    static AtomRealSettings savedAtomRealSettings;
    static bool hasSavedAtomRealSettings;

    public static void SaveAtomRealSettings(AtomRealSettings settings)
    {
        savedAtomRealSettings = settings;
        hasSavedAtomRealSettings = true;
    }

    public static bool TryConsumeAtomRealSettings(out AtomRealSettings settings)
    {
        settings = savedAtomRealSettings;
        bool hasSettings = hasSavedAtomRealSettings;
        hasSavedAtomRealSettings = false;
        return hasSettings;
    }

    // Lưu tạm các hạt khi rời sandbox
    static readonly List<(string id, Vector3 position, Vector3 velocity, float charge, int n, int l, int m,
        float temporaryRemaining, float temporaryEnergy, bool metastable)> saved = new();
    static readonly List<(int spin, int electron, int proton, int captured)> savedSpins = new();
    static readonly List<(int a, int b, int order)> savedBonds = new();

    void Start()
    {
        var restored = new List<Particle>();
        for (int i = 0; i < saved.Count; i++)
        {
            var s = saved[i];
            restored.Add(null);
            if (ParticleCatalog.Find(s.id) == null) continue;
            int before = particles.Particles.Count;
            particles.Spawn(s.id, s.position, s.velocity, s.charge);
            if (particles.Particles.Count == before) continue;
            var p = particles.Particles[^1];
            restored[i] = p;
            p.N = s.n; p.L = s.l; p.M = s.m;
            p.TemporaryAnionRemainingFs = s.temporaryRemaining;
            p.TemporaryAnionEnergyEv = s.temporaryEnergy;
            p.IsMetastableAnion = s.metastable;
            var spin = savedSpins[i];
            p.SpinZ = spin.spin; p.ElectronSpin = spin.electron;
            p.ProtonSpin = spin.proton; p.CapturedElectrons = spin.captured;
        }
        foreach (var bond in savedBonds)
            if (restored[bond.a] is Atom a && restored[bond.b] is Atom b)
                new Molecule(a, b, bond.order);
        saved.Clear();
        savedSpins.Clear();
        savedBonds.Clear();
    }

    void Update()
    {
        var keys = Keyboard.current;
        if (keys == null) return;
        bool moleculeKey = keys.digit1Key.wasPressedThisFrame || keys.numpad1Key.wasPressedThisFrame;
        bool atomKey = keys.digit2Key.wasPressedThisFrame || keys.numpad2Key.wasPressedThisFrame;
        if (!moleculeKey && !atomKey) return;

        ParticleView view = selector ? selector.Selected : null;
        string atomId = view ? ParticleCatalog.Find(view.Model.Id)?.atomId : null;
        Debug.Log($"View {(moleculeKey ? "molecule" : "atom")}: typing={ParametersPanel.Typing}, selected={(view ? view.Model.Id : "null")}, atomId={atomId}");

        if (ParametersPanel.Typing || string.IsNullOrEmpty(atomId)) return;

        AtomId = atomId;
        AtomCharge = view.Model.Charge;
        AtomMetastable = view.Model.IsMetastableAnion;
        ViewMolecule = moleculeKey;
        MoleculeAtoms = null;
        MoleculeBonds = null;
        MoleculeFormula = null;
        if (ViewMolecule && view.Model is Atom selectedAtom && selectedAtom.Molecule != null)
        {
            MoleculeFormula = selectedAtom.Molecule.Formula;
            var members = new List<Atom>(selectedAtom.Molecule.Atoms);
            Vector3 center = Vector3.zero;
            foreach (var a in members) center += a.Position;
            center /= members.Count;
            MoleculeAtoms = new();
            MoleculeBonds = new();
            foreach (var a in members) MoleculeAtoms.Add((a.Def, a.Position - center, a.Charge));
            for (int i = 0; i < members.Count; i++)
                foreach (var n in members[i].Neighbors)
                {
                    int j = members.IndexOf(n);
                    if (j > i) MoleculeBonds.Add((i, j, Molecule.BondOrder(members[i], n)));
                }
        }
        var panel = FindFirstObjectByType<ParametersPanel>();
        if (panel) panel.SaveForSceneSwitch();
        else Debug.LogWarning("Could not save sandbox parameter settings.", this);
        saved.Clear();
        savedSpins.Clear();
        savedBonds.Clear();
        var indices = new Dictionary<Particle, int>();
        foreach (var p in particles.Particles)
        {
            indices[p] = saved.Count;
            saved.Add((p.Id, p.Position, p.Velocity, p.Charge, p.N, p.L, p.M,
                p.TemporaryAnionRemainingFs, p.TemporaryAnionEnergyEv, p.IsMetastableAnion));
            savedSpins.Add((p.SpinZ, p.ElectronSpin, p.ProtonSpin, p.CapturedElectrons));
        }
        foreach (var p in particles.Particles)
            if (p is Atom a)
                foreach (var pair in a.Orders)
                    if (indices.TryGetValue(pair.Key, out int j) && indices[a] < j)
                        savedBonds.Add((indices[a], j, pair.Value));

        var chamberCamera = FindFirstObjectByType<ChamberCamera>();
        if (chamberCamera) chamberCamera.SavePose();
        else Debug.LogWarning("Could not save the sandbox camera pose before loading AtomReal.", this);

        SceneManager.LoadScene(AtomScene);
    }

    public static void Back() => SceneManager.LoadScene(Sandbox);
}
