using UnityEngine;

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

    public Vector3 Position;   // Å
    public Vector3 Velocity;   // Å/fs  
    public Vector3 Force;      // u·Å/fs²

    public void AddForce(Vector3 f) => Force += f;

    public void Step(float dt)   // dt tính bằng fs
    {
        Velocity += Force / Mass * dt;
        Position += Velocity * dt;
        Force = Vector3.zero;
    }
}
