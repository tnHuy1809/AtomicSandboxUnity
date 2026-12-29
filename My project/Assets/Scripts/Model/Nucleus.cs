using UnityEngine;

/// Mô hình cổ điển MINH HOẠ (không phải lời giải cơ học lượng tử).
/// Đơn vị: fm, MeV, thời gian fm/c (c = 1).
public class Nucleus
{
    const float M = 938.9f;          // MeV, khối lượng nucleon
    const float HbarC = 197.327f;    // MeV·fm
    const float Coulomb = 1.44f;     // MeV·fm
    const float Gamma = 0.05f;       // 1/(fm/c)
    const float ZeroPoint = 20f;     // MeV, nhiễu giả lập chuyển động lượng tử
    const float MaxDt = 0.5f;        // fm/c
    const float MinR = 0.3f;         // fm

    public readonly Vector3[] Position;
    readonly Vector3[] velocity, force;
    readonly int protons;
    readonly float well;             // MeV/fm², độ cứng trường trung bình
    readonly float pairScale;

    public Nucleus(int z, int a)
    {
        protons = z;
        Position = new Vector3[a];
        velocity = new Vector3[a];
        force = new Vector3[a];

        float w = 41f * Mathf.Pow(a, -1f / 3f) / HbarC;     // ħω = 41·A^(-1/3) MeV
        well = M * w * w;
        pairScale = 0.15f * Mathf.Min(1f, 12f / a);

        float spread = 1.4f * Mathf.Pow(a / 12f, 1f / 3f);
        for (int i = 0; i < a; i++) Position[i] = Gaussian() * spread;

        // Nới lỏng ban đầu: tránh hai hạt sinh ra chồng lên nhau rồi nổ tung
        for (int step = 0; step < 600; step++)
        {
            ComputeForces();
            for (int i = 0; i < a; i++)
                Position[i] += Vector3.ClampMagnitude(force[i] * 0.002f, 0.05f);
        }
        ComputeForces();
    }

    public void Advance(float time) // fm/c
    {
        if (time <= 0f || Position.Length < 2) return;
        int steps = Mathf.CeilToInt(time / MaxDt);
        float dt = time / steps;
        float keep = Mathf.Exp(-Gamma * dt);
        float kick = Mathf.Sqrt(ZeroPoint / M * (1f - keep * keep));

        for (int s = 0; s < steps; s++)
        {
            for (int i = 0; i < Position.Length; i++)
            {
                velocity[i] += force[i] * (0.5f * dt / M);
                Position[i] += velocity[i] * (0.5f * dt);
                velocity[i] = velocity[i] * keep + Gaussian() * kick;
                Position[i] += velocity[i] * (0.5f * dt);
            }
            ComputeForces();
            for (int i = 0; i < Position.Length; i++)
                velocity[i] += force[i] * (0.5f * dt / M);
        }
    }

    void ComputeForces()
    {
        int a = Position.Length;
        Vector3 center = Vector3.zero;
        foreach (var p in Position) center += p;
        center /= a;

        for (int i = 0; i < a; i++)
        {
            Position[i] -= center;                 // giữ khối tâm ở gốc
            force[i] = -well * Position[i];        // trường trung bình
        }

        for (int i = 0; i < a; i++)
            for (int j = i + 1; j < a; j++)
            {
                Vector3 d = Position[i] - Position[j];
                float r = Mathf.Max(d.magnitude, MinR);

                // Malfliet–Tjon: lõi đẩy tầm ngắn + hút tầm trung (F = -dV/dr)
                float rep = 1438.72f * Mathf.Exp(-3.11f * r) / r;
                float att = 570.4f * Mathf.Exp(-1.55f * r) / r;
                float f = pairScale * (rep * (3.11f + 1f / r) - att * (1.55f + 1f / r));

                if (i < protons && j < protons) f += Coulomb / (r * r);

                Vector3 v = d * (f / r);
                force[i] += v;
                force[j] -= v;
            }
    }

    static Vector3 Gaussian() => new(Normal(), Normal(), Normal());

    static float Normal() =>
        Mathf.Sqrt(-2f * Mathf.Log(1f - Random.value * 0.999999f))
        * Mathf.Cos(2f * Mathf.PI * Random.value);
}
