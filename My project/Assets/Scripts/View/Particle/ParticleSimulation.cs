using Automica.View;
using UnityEngine;

public class ParticleSimulation : MonoBehaviour
{
    const float K = 0.138935f;      // hằng số Coulomb (u·Å³/fs²/e²)
    const float Softening = 0.2f;   // Å, tránh lực vô hạn khi hai hạt chạm nhau
    const float MaxStep = 0.0005f;  // fs

    [SerializeField] ParticleDragDrop particles;
    [SerializeField] ParametersPanel panel;
    [SerializeField] SimulationChamber chamber;

    [SerializeField] Radiation radiation;

    void Update()
    {
        if (!panel.Running) return;

        // thanh tốc độ tính bằng as/s: 1000 as/s = 1 fs/s
        float total = panel.Speed * 0.001f * Mathf.Min(Time.deltaTime, 1f / 30f);
        int steps = Mathf.CeilToInt(total / MaxStep);
        if (steps <= 0) return;
        float dt = total / steps;

        for (int i = 0; i < steps; i++) { Step(dt); radiation.Apply(dt); }
    }

    void Step(float dt)
    {
        var list = particles.Particles;

        for (int i = 0; i < list.Count; i++)
            for (int j = i + 1; j < list.Count; j++)
            {
                Particle a = list[i], b = list[j];
                Vector3 r = a.Position - b.Position;
                float d2 = r.sqrMagnitude + Softening * Softening;
                Vector3 f = K * a.Charge * b.Charge / (d2 * Mathf.Sqrt(d2)) * r;
                a.AddForce(f);
                b.AddForce(-f);   // định luật III Newton
            }

        Vector3 center = chamber.transform.position;
        Vector3 half = chamber.Size * 0.5f;

        foreach (var p in list)
        {
            p.Step(dt);
            if (p.Id == "neutrino") continue;
            for (int k = 0; k < 3; k++)   // bật lại ở thành buồng
            {
                float x = p.Position[k] - center[k];
                if (Mathf.Abs(x) <= half[k]) continue;
                p.Position[k] = center[k] + Mathf.Sign(x) * half[k];
                p.Velocity[k] = -Mathf.Sign(x) * Mathf.Abs(p.Velocity[k]) * (1f - panel.WallLoss);
            }
        }
    }
}