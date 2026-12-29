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

    // Lưu tạm các hạt khi rời sandbox
    static readonly List<(string id, Vector3 position, Vector3 velocity, float charge, int n, int l, int m)> saved = new();

    void Start()
    {
        foreach (var s in saved)
        {
            if (ParticleCatalog.Find(s.id) == null) continue;
            particles.Spawn(s.id, s.position, s.velocity, s.charge);
            var p = particles.Particles[^1];
            p.N = s.n; p.L = s.l; p.M = s.m;
        }
        saved.Clear();
    }

    void Update()
    {
        var keys = Keyboard.current;
        if (keys == null) return;
        if (!keys.digit1Key.wasPressedThisFrame && !keys.numpad1Key.wasPressedThisFrame) return;

        ParticleView view = selector ? selector.Selected : null;
        string atomId = view ? ParticleCatalog.Find(view.Model.Id)?.atomId : null;
        Debug.Log($"Phím 1: typing={ParametersPanel.Typing}, selected={(view ? view.Model.Id : "null")}, atomId={atomId}");

        if (ParametersPanel.Typing || string.IsNullOrEmpty(atomId)) return;

        AtomId = atomId;
        AtomCharge = view.Model.Charge;
        saved.Clear();
        foreach (var p in particles.Particles)
            saved.Add((p.Id, p.Position, p.Velocity, p.Charge, p.N, p.L, p.M));

        var chamberCamera = FindFirstObjectByType<ChamberCamera>();
        if (chamberCamera) chamberCamera.SavePose();
        else Debug.LogWarning("Could not save the sandbox camera pose before loading AtomReal.", this);

        SceneManager.LoadScene(AtomScene);
    }

    public static void Back() => SceneManager.LoadScene(Sandbox);
}
