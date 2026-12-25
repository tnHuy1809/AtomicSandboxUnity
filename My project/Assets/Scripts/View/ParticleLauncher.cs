using Automica.View;
using UnityEngine;
using UnityEngine.InputSystem;

public class ParticleLauncher : MonoBehaviour
{
    [SerializeField] ParametersPanel panel;
    [SerializeField] SimulationChamber chamber;
    [SerializeField] ParticleDragDrop particles;
    [SerializeField] string particleId = "electron";
    [SerializeField] float launchVelocity = 20f;    // Å/fs
    [SerializeField] float spawnDistance = 10f;     // Å

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null || !panel.LaunchMode || !mouse.leftButton.wasPressedThisFrame) return;

        Vector2 pointer = mouse.position.ReadValue();
        if (ParametersPanel.IsPointerOverUI(pointer) || CreativeBar.IsPointerOverUI(pointer)
            || !chamber.IsScreenPointInsideBox(pointer)) return;

        Ray ray = Camera.main.ScreenPointToRay(pointer);
        var bounds = new Bounds(chamber.transform.position, chamber.Size);
        bounds.IntersectRay(ray, out float enter);
        Vector3 start = bounds.ClosestPoint(ray.GetPoint(Mathf.Max(enter, 0f) + spawnDistance));

        particles.Spawn(particleId, start, ray.direction * launchVelocity);
    }
}