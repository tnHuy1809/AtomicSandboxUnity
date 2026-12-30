using UnityEngine;
using System.Collections.Generic;

public class Particle
{
    public const float DefaultCharge = -1f;        // e
    public const float DefaultMass = 0.00054858f;  // u
    public const float DefaultDiameter = 0.1f;     // Å, kích thước quy ước

    public float Charge { get; set; } = DefaultCharge;
    public float Mass { get; set; } = DefaultMass;
    public float Diameter { get; set; } = DefaultDiameter;
    public string Id { get; set; } = "particle";
    public string DisplayName { get; set; } = "Particle";
    // Đường dẫn texture mesh trong Resources, ví dụ: "Mesh/electron".
    public string MeshImagePath { get; set; }

    public Vector3 Position;   // Å
    public Vector3 Velocity;   // Å/fs  
    public Vector3 Force;      // u·Å/fs²
    
    public readonly List<Vector3> Trail = new();
    const float TrailSpacing = 0.1f;   // Å giữa hai điểm
    const int TrailLength = 500;       // số điểm tối đa
    public int N, L, M;   // dùng cho H

    public int SpinZ;                      // hạt tự do
    public int ElectronSpin, ProtonSpin;   // dùng cho H
    public float TemporaryAnionRemainingFs, TemporaryAnionEnergyEv;
    public bool IsMetastableAnion;
    public int CapturedElectrons;

    public static int RandomSpin() => Random.value < 0.5f ? 1 : -1;
    

    public void AddForce(Vector3 f) => Force += f;

    public void Step(float dt)   // dt tính bằng fs
    {
        // Hạt không khối lượng (ví dụ photon) không dùng tích phân gia tốc F/m.
        // Giữ vận tốc khởi tạo và chỉ tiến vị trí theo vận tốc đó.
        if (Mass > 0f)
            Velocity += Force / Mass * dt;
        Position += Velocity * dt;
        Force = Vector3.zero;
        Record();
    }

    // Particle.cs: thay Step bằng hai hàm
    public void Drift(float dt) => Position += Velocity * dt;

    public void Kick(float dt)
    {
        if (Mass > 0f) Velocity += Force / Mass * dt;
        Force = Vector3.zero;
    }

    public void Record()
    {
        if (Trail.Count > 0 &&
            (Position - Trail[^1]).sqrMagnitude < TrailSpacing * TrailSpacing) return;
        Trail.Add(Position);
        if (Trail.Count > TrailLength) Trail.RemoveAt(0);
    }
}
