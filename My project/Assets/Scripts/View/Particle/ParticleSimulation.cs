using Automica.View;
using UnityEngine;
using UnityEngine.InputSystem;

public class ParticleSimulation : MonoBehaviour
{
    const float K = 0.138935f;      // hằng số Coulomb (u·Å³/fs²/e²)
    const float Softening = 0.2f;   // Å, tránh lực vô hạn khi hai hạt chạm nhau
    const float MaxStep = 0.0005f;  // fs

    [SerializeField] DragDrop particles;
    [SerializeField] ParametersPanel panel;
    [SerializeField] SimulationChamber chamber;
    [SerializeField] Radiation radiation;
    [SerializeField] bool radiationOn = true; // tắt khi kiểm tra Coulomb

    void Update()
    {
        if (!panel.Running) return;

        // thanh tốc độ tính bằng as/s: 1000 as/s = 1 fs/s
        float total = panel.Speed * 0.001f * Mathf.Min(Time.deltaTime, 1f / 30f);
        int steps = Mathf.CeilToInt(total / MaxStep);
        if (steps <= 0) return;
        float dt = total / steps;
        var keys = Keyboard.current;
        bool cameraMoving = keys != null &&
            (keys.wKey.isPressed || keys.aKey.isPressed || keys.sKey.isPressed || keys.dKey.isPressed
            || keys.eKey.isPressed || keys.xKey.isPressed);
        bool pointerHeld = Mouse.current?.leftButton.isPressed == true;

        for (int i = 0; i < steps; i++)
        {
            Step(dt);
            if (radiationOn) radiation.TryAnnihilate(dt);
            if (radiationOn && !pointerHeld && !cameraMoving && !ParticleSelector.IsDragging)
                radiation.Apply(dt);
        }
    }

    // Leapfrog: drift nửa bước → tính lực → kick → drift nửa bước
    void Step(float dt)
    {
        var list = particles.Particles;
        float half = 0.5f * dt;

        foreach (var p in list) p.Drift(half);

        for (int i = 0; i < list.Count; i++)
            for (int j = i + 1; j < list.Count; j++)
            {
                Particle a = list[i], b = list[j];
                Vector3 r = a.Position - b.Position;
                float d2 = r.sqrMagnitude + Softening * Softening;
                Vector3 f = K * a.Charge * b.Charge / (d2 * Mathf.Sqrt(d2)) * r;
                float released = MolecularForces.Apply(a, b, radiationOn);
                if (released > 0f) radiation.EmitBondPhoton((a.Position + b.Position) * 0.5f, released);
                a.AddForce(f);
                b.AddForce(-f);   // định luật III Newton
            }

        foreach (var p in list)
        {
            p.Kick(dt);
            p.Drift(half);
            if (p.Id != "neutrino") Bounce(p);
            p.Record();
        }
    }

    void Bounce(Particle p)
    {
        Vector3 center = chamber.transform.position;
        Vector3 size = chamber.Size * 0.5f;
        float radius = Mathf.Max(0f, p.Diameter * 0.5f);

        for (int k = 0; k < 3; k++)
        {
            float x = p.Position[k] - center[k];
            float centerLimit = Mathf.Max(0f, size[k] - radius);
            if (Mathf.Abs(x) <= centerLimit) continue;
            p.Position[k] = center[k] + Mathf.Sign(x) * centerLimit;
            p.Velocity[k] = -Mathf.Sign(x) * Mathf.Abs(p.Velocity[k]) * (1f - panel.WallLoss);
        }
    }

    [ContextMenu("Test quỹ đạo tròn")]
    void SpawnOrbitTest()
    {
        Vector3 c = chamber.transform.position;
        particles.Spawn("proton", c, Vector3.zero);
        particles.Spawn("electron", c + Vector3.right * 2f, Vector3.up * 11.17f);
    }
    [ContextMenu("Test H2")]
    void SpawnH2Test()
    {
        Vector3 c = chamber.transform.position;
        particles.Spawn("hydrogen", c - Vector3.right * 0.4f, Vector3.zero);
        particles.Spawn("hydrogen", c + Vector3.right * 0.4f, Vector3.zero);
    }
}
