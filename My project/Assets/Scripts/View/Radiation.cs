using UnityEngine;

public class Radiation : MonoBehaviour
{
    const float EvPerUnit = 103.64f, K = 0.138935f, Soft = 0.2f, Ry = 13.6f;
    const float C = 2997.9f;  // Å/fs
    const float MinEv = 0.1f; // bỏ qua photon quá yếu

    [SerializeField] DragDrop particles;
    [SerializeField] PhotonSystem photons;
    [SerializeField] float bremsBoost = 1e6f;   // 1 = thật
    [SerializeField] float captureBoost = 1e5f; // 1 = thật
    [SerializeField] ParametersPanel panel;
    [SerializeField, Range(0f, 1f)] float boundDecayChance = 0.2f; // mỗi vòng quay
    double photonEv;
    float timer;

    double quantumEv;

    public void Apply(float dt)
    {
        if (CaptureByIon(dt)) return;
        foreach (var e in particles.Particles)
        {
            if (e.Id != "electron") continue;
            
            Particle p = null;
            float best = 100f; // chỉ xét proton trong 10 Å
            foreach (var q in particles.Particles)
            {
                if (q.Id != "proton") continue;
                float d = (q.Position - e.Position).sqrMagnitude;
                if (d < best) { best = d; p = q; }
            }
            if (p == null) continue;

            Vector3 r = e.Position - p.Position, v = e.Velocity - p.Velocity;
            float d2 = r.sqrMagnitude + Soft * Soft;
            float mu = p.Mass * e.Mass / (p.Mass + e.Mass);
            float kinetic = 0.5f * mu * v.sqrMagnitude * EvPerUnit;
            float energy = kinetic - EvPerUnit * K / Mathf.Sqrt(d2);
            if (energy <= 0f)
            {
                float vr = Vector3.Dot(r, v);
                bool nearest = r.sqrMagnitude < 25f && vr >= 0f && vr - v.sqrMagnitude * dt < 0f;
                if (nearest && Random.value < boundDecayChance)
                {
                    var h = particles.FormHydrogen(p, e);
                    h.N = 1;
                    float released = energy + Ry;
                    if (released > 0f)
                    {
                        photons.Emit(h.Position, Random.onUnitSphere, released);
                        photonEv += released;
                    }
                    else quantumEv += released; // sâu hơn 1s: ghi phần chênh, không phát photon
                    return;
                }
                continue;
            }

            // Bắt: xét đúng lúc vừa qua điểm gần nhất
            float approach = Vector3.Dot(r, v);
            if (r.sqrMagnitude < 25f && approach >= 0f && approach - v.sqrMagnitude * dt < 0f)
            {
                float E = Mathf.Max(energy, 0.01f);
                float sigma = 2.105e-6f * Ry * Ry / (E * (Ry + E)); // Å², n = 1
                float b = Vector3.Cross(r, v).magnitude / Mathf.Sqrt(2f * E / EvPerUnit / mu);
                if (Mathf.PI * b * b < captureBoost * sigma)
                {
                    var h = particles.FormHydrogen(p, e);
                    h.N = 1;
                    photons.Emit(h.Position, Random.onUnitSphere, energy + Ry);
                    photonEv += energy + Ry;
                    return; // danh sách đã đổi
                }
            }

            // Bremsstrahlung: electron vẫn tự do sau khi phát
            if (energy <= MinEv) continue;
            Vector3 a = K / (d2 * Mathf.Sqrt(d2) * e.Mass) * r;
            float power = 2f / 3f * K * a.sqrMagnitude / (C * C * C) * EvPerUnit; // eV/fs
            float mean = (energy - MinEv) / Mathf.Log(energy / MinEv);
            if (Random.value > power * dt * bremsBoost / mean) continue;

            float photon = MinEv * Mathf.Pow(energy / MinEv, Random.value); // phổ ~ 1/E
            Vector3 slower = v * Mathf.Sqrt(1f - photon / kinetic);
            Vector3 center = (p.Velocity * p.Mass + e.Velocity * e.Mass) / (p.Mass + e.Mass);
            e.Velocity = center + slower * (p.Mass / (p.Mass + e.Mass));
            p.Velocity = center - slower * (e.Mass / (p.Mass + e.Mass));

            Vector3 direction = Vector3.ProjectOnPlane(Random.onUnitSphere, a);
            photons.Emit(e.Position, direction, photon);
            photonEv += photon;
        }
    }

    void LateUpdate()
    {
        var list = particles.Particles;
        if (list.Count == 0) { photonEv = 0; panel.Chart.Clear(); return; }
        if (!panel.Running || (timer += Time.deltaTime) < 0.1f) return;
        timer = 0f;

        float kinetic = 0f, potential = 0f;
        for (int i = 0; i < list.Count; i++)
        {
            kinetic += 0.5f * list[i].Mass * list[i].Velocity.sqrMagnitude * EvPerUnit;
            if (list[i].Id == "hydrogen") potential -= Ry;
            for (int j = i + 1; j < list.Count; j++)
                potential += EvPerUnit * K * list[i].Charge * list[j].Charge
                    / Mathf.Sqrt((list[i].Position - list[j].Position).sqrMagnitude + Soft * Soft);
        }
        panel.Chart.Push(kinetic, potential, (float)photonEv);
    }

    // H đã có đoạn riêng bên dưới, ở đây chỉ xét ion +1 với Z = 2..18
    bool CaptureByIon(float dt)
    {
        foreach (var view in particles.Views)
        {
            Particle e = view.Model;
            if (e.Id != "electron") continue;

            foreach (var ion in particles.Particles)
            {
                AtomDef atom = AtomCatalog.Find(ion.Id);
                if (atom == null || Mathf.RoundToInt(ion.Charge) != 1) continue;
                if (atom.protons < 2) continue;

                Vector3 r = e.Position - ion.Position, v = e.Velocity - ion.Velocity;
                float vr = Vector3.Dot(r, v);
                // chỉ xét đúng lúc electron vừa qua điểm gần nhất
                if (r.sqrMagnitude >= 25f || vr < 0f || vr - v.sqrMagnitude * dt >= 0f) continue;

                float mu = ion.Mass * e.Mass / (ion.Mass + e.Mass);
                float energy = 0.5f * mu * v.sqrMagnitude * EvPerUnit
                            - EvPerUnit * K / Mathf.Sqrt(r.sqrMagnitude + Soft * Soft);
                float I = IonizationCatalog.IonizationEnergy(atom.protons, 0);
                if (float.IsInfinity(I)) continue;

                if (energy <= 0f)
                {
                    if (Random.value >= boundDecayChance) continue;
                }
                else
                {
                    float E = Mathf.Max(energy, 0.01f);
                    float sigma = 2.105e-6f * I * I / (E * (I + E));
                    float b = Vector3.Cross(r, v).magnitude / Mathf.Sqrt(2f * E / EvPerUnit / mu);
                    if (Mathf.PI * b * b >= captureBoost * sigma) continue;
                }

                ion.Velocity = (ion.Velocity * ion.Mass + e.Velocity * e.Mass) / (ion.Mass + e.Mass);
                ion.Charge = 0f;              // đặt trước Remove để bảng thành phần đếm đúng
                particles.Remove(view);

                float released = energy + I;
                if (released > 0f)
                {
                    photons.Emit(ion.Position, Random.onUnitSphere, released);
                    photonEv += released;
                }
                else quantumEv += released;
                return true;                  // danh sách đã đổi, thoát ngay
            }
        }
        return false;
    }
}
