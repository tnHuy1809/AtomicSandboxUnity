using System.Collections.Generic;
using Automica.View;
using UnityEngine;
using UnityEngine.InputSystem;

public class ParticleLauncher : MonoBehaviour
{
    [SerializeField] ParametersPanel panel;
    [SerializeField] SimulationChamber chamber;
    [SerializeField] GameObject particlePrefab;     // prefab electron
    [SerializeField] float launchSpeed = 0.02f;     // Å/fs
    [SerializeField] float spawnDistance = 10f;     // Å trước camera

    class Shot { public Transform body; public Vector3 velocity; }
    readonly List<Shot> shots = new List<Shot>();

    void OnEnable() => panel.ResetClicked += Clear;
    void OnDisable() => panel.ResetClicked -= Clear;

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse != null && panel.LaunchMode && mouse.leftButton.wasPressedThisFrame)
            TryLaunch(mouse.position.ReadValue());

        if (!panel.Running) return;

        float dt = panel.Speed * Time.deltaTime; // fs
        Vector3 center = chamber.transform.position;
        Vector3 half = chamber.Size * 0.5f;
        shots.RemoveAll(s => s.body == null);

        foreach (var s in shots)
        {
            Vector3 p = s.body.position - center + s.velocity * dt;
            for (int i = 0; i < 3; i++)
            {
                if (p[i] > half[i]) s.velocity[i] = -Mathf.Abs(s.velocity[i]);
                else if (p[i] < -half[i]) s.velocity[i] = Mathf.Abs(s.velocity[i]);
                p[i] = Mathf.Clamp(p[i], -half[i], half[i]);
            }
            s.body.position = center + p;
        }
    }

    void TryLaunch(Vector2 pointer)
    {
        if (ParametersPanel.IsPointerOverUI(pointer) || CreativeBar.IsPointerOverUI(pointer)
            || !chamber.IsScreenPointInsideBox(pointer)) return;

        Ray ray = Camera.main.ScreenPointToRay(pointer);
        var bounds = new Bounds(chamber.transform.position, chamber.Size);
        bounds.IntersectRay(ray, out float enter);
        Vector3 start = bounds.ClosestPoint(ray.GetPoint(Mathf.Max(enter, 0f) + spawnDistance));

        var body = Instantiate(particlePrefab, start, Quaternion.identity).transform;
        shots.Add(new Shot { body = body, velocity = ray.direction * launchSpeed });
    }

    void Clear()
    {
        foreach (var s in shots)
            if (s.body != null) Destroy(s.body.gameObject);
        shots.Clear();
    }
}