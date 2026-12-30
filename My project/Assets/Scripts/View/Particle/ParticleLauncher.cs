using Automica.View;
using UnityEngine;
using UnityEngine.InputSystem;

public class ParticleLauncher : MonoBehaviour
{
    [SerializeField] ParametersPanel panel;
    [SerializeField] SimulationChamber chamber;
    [SerializeField] DragDrop particles;
    [SerializeField] float spawnDistance = 10f;     // Å
    [SerializeField] float launchVelocity = 20f;    // Å/fs

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null || mouse.rightButton.wasPressedThisFrame || !panel.LaunchMode
            || particles.LaunchId == null || !mouse.leftButton.wasPressedThisFrame) return;

        Vector2 pointer = mouse.position.ReadValue();
        if (ParametersPanel.IsPointerOverUI(pointer) || CreativeBar.IsPointerOverUI(pointer)
            || !chamber.IsScreenPointInsideBox(pointer)) return;

        Ray ray = Camera.main.ScreenPointToRay(pointer);
        var bounds = new Bounds(chamber.transform.position, chamber.Size);
        bounds.IntersectRay(ray, out float enter);
        Vector3 start = bounds.ClosestPoint(ray.GetPoint(Mathf.Max(enter, 0f) + spawnDistance));

        float v = particles.LaunchId == "neutrino" ? 2000f : panel.LaunchVelocity;
        particles.Spawn(particles.LaunchId, start, ray.direction * v);
    }
}
