using UnityEngine;

public class Radiation : MonoBehaviour
{
    const float EvPerUnit = 103.64f, K = 0.138935f, Soft = 0.2f, Ry = 13.6f;
    const float C = 2997.92458f;  // Å/fs
    const double RelativisticEvPerUnit = 103.6426965;
    const float MinEv = 0.1f; // bỏ qua photon quá yếu

    [SerializeField] DragDrop particles;
    [SerializeField] PhotonSystem photons;
    [SerializeField] float bremsBoost = 1e6f;   // 1 = thật
    [SerializeField] float captureBoost = 1e5f; // 1 = thật
    [SerializeField, Min(0.1f)] float transferRadius = 5f;
    [SerializeField, Range(0f, 1f)] float transferChance = 1f;
    [SerializeField] bool debugCapture = true;
    [SerializeField, Range(0f, 1f)] float debugCaptureChance = 0.25f;
    [SerializeField] ParametersPanel panel;
    [SerializeField, Range(0f, 1f)] float boundDecayChance = 0.2f; // mỗi vòng quay
    [SerializeField, Range(0f, 1f)] float temporaryAttachmentChance = 0.25f;
    [SerializeField, Min(0.01f)] float metastableCaptureWindowEv = 0.5f;
    [SerializeField, Min(0.000000000001f)] float metastableDisplayTimeScale = 1e-9f;
    [SerializeField, Min(0.001f)] float annihilationRadius = 0.5f; // Å, bán kính minh họa
    double photonEv;
    float timer;

    double quantumEv;

    /// Hủy cặp khi đường đi gần nhất trong bước hiện tại đi vào bán kính minh họa.
    public bool TryAnnihilate(float dt)
    {
        var views = particles.Views;
        for (int i = 0; i < views.Count; i++)
        {
            Particle a = views[i].Model;
            if (a.Id != "positron") continue;
            for (int j = 0; j < views.Count; j++)
            {
                Particle b = views[j].Model;
                if (b.Id != "electron") continue;
                Vector3 r = a.Position - b.Position, v = a.Velocity - b.Velocity;
                float t = v.sqrMagnitude > 0f
                    ? Mathf.Clamp(-Vector3.Dot(r, v) / v.sqrMagnitude, -dt, 0f) : 0f;
                if ((r + v * t).sqrMagnitude > annihilationRadius * annihilationRadius) continue;

                if (!FourMomentum(a, out double ea, out Vector3 pa) ||
                    !FourMomentum(b, out double eb, out Vector3 pb)) continue;
                double total = ea + eb;
                Vector3 pc = pa + pb; // tổng p*c, đơn vị eV
                double invariant = total * total - (double)pc.x * pc.x -
                    (double)pc.y * pc.y - (double)pc.z * pc.z;
                if (invariant <= 0d) continue;

                // E1 từ điều kiện photon thứ hai cũng có p*c = E.
                Vector3 dir1 = Random.onUnitSphere;
                double e1 = invariant / (2d * (total - Vector3.Dot(pc, dir1)));
                double e2 = total - e1;
                Vector3 pc2 = pc - dir1 * (float)e1;
                if (e1 <= 0d || e2 <= 0d || pc2.sqrMagnitude <= 0f) continue;

                Vector3 origin = (a.Position * a.Mass + b.Position * b.Mass) / (a.Mass + b.Mass);
                ParticleView positron = views[i], electron = views[j];
                particles.Remove(positron);
                particles.Remove(electron);
                photons.Emit(origin, dir1, (float)e1, true);
                photons.Emit(origin, pc2.normalized, (float)e2, true);
                photonEv += total;
                Debug.Log($"Annihilation e+ e-: gamma energies {e1:F1}, {e2:F1} eV; total momentum conserved.", this);
                return true;
            }
        }
        return false;
    }

    static bool FourMomentum(Particle particle, out double energy, out Vector3 pc)
    {
        double beta2 = particle.Velocity.sqrMagnitude / ((double)C * C);
        energy = 0d;
        pc = Vector3.zero;
        if (particle.Mass <= 0f || beta2 >= 1d) return false;
        double gamma = 1d / System.Math.Sqrt(1d - beta2);
        energy = gamma * particle.Mass * RelativisticEvPerUnit * C * C;
        pc = particle.Velocity * (float)(gamma * particle.Mass * RelativisticEvPerUnit * C);
        return true;
    }

    public void Apply(float dt)
    {
        if (TransferElectron(dt)) return;
        if (ImpactIonize(dt)) return;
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

    // Illustrative mutual neutralization at closest approach. One electron changes owner.
    bool TransferElectron(float dt)
    {
        foreach (var donor in particles.Particles)
        {
            if (donor is not Atom negative || donor.Charge != -1f || donor.IsMetastableAnion) continue;
            float affinity = IonizationCatalog.IonizationEnergy(negative.Def.protons, -1);
            if (float.IsInfinity(affinity)) continue;

            foreach (var acceptor in particles.Particles)
            {
                if (acceptor is not Atom positive || acceptor.Charge < 1f) continue;
                int q = Mathf.RoundToInt(acceptor.Charge);
                float binding = IonizationCatalog.IonizationEnergy(positive.Def.protons, q - 1);
                if (float.IsInfinity(binding)) continue;
                Vector3 r = donor.Position - acceptor.Position;
                Vector3 v = donor.Velocity - acceptor.Velocity;
                float radial = Vector3.Dot(r, v);
                if (r.sqrMagnitude > transferRadius * transferRadius || radial < 0f ||
                    radial - v.sqrMagnitude * dt >= 0f) continue;

                // Neutralizing removes the attractive Coulomb potential at this distance.
                float released = binding - affinity - EvPerUnit * K * q
                    / Mathf.Sqrt(r.sqrMagnitude + Soft * Soft);
                if (released <= 0f || Random.value >= transferChance) continue;
                donor.Charge = 0f;
                acceptor.Charge = q - 1;
                donor.CapturedElectrons = Mathf.Max(0, donor.CapturedElectrons - 1);
                acceptor.CapturedElectrons++;
                donor.TemporaryAnionRemainingFs = donor.TemporaryAnionEnergyEv = 0f;
                photons.Emit((donor.Position + acceptor.Position) * 0.5f, Random.onUnitSphere, released);
                photonEv += released;
                Debug.Log($"Electron transfer: {negative.Def.symbol}- to {positive.Def.symbol}{q}+, photon {released:F2} eV.", this);
                return true;
            }
        }
        return false;
    }

    void LateUpdate()
    {
        DecayTemporaryAnions();
        var list = particles.Particles;
        if (list.Count == 0) { photonEv = 0; panel.Chart.Clear(); return; }
        if (!panel.Running || (timer += Time.deltaTime) < 0.1f) return;
        timer = 0f;

        float kinetic = 0f, potential = 0f;
        for (int i = 0; i < list.Count; i++)
        {
            kinetic += 0.5f * list[i].Mass * list[i].Velocity.sqrMagnitude * EvPerUnit;
            if (list[i].Id == "hydrogen") potential -= Ry;
            for (int j = i + 1; j < list.Count; j++){
                potential += EvPerUnit * K * list[i].Charge * list[j].Charge / Mathf.Sqrt((list[i].Position - list[j].Position).sqrMagnitude + Soft * Soft);
                if (list[i] is Atom bondedAtom && list[j] is Atom other && bondedAtom.Neighbors.Contains(other))
                    potential += MolecularForces.PairPotentialEv(bondedAtom, other, Vector3.Distance(bondedAtom.Position, other.Position));
            }
        }
        panel.Chart.Push(kinetic, potential, (float)photonEv);
    }

    // Xét ion +1 và nguyên tử trung hòa nhận electron.
    bool CaptureByIon(float dt)
    {
        foreach (var view in particles.Views)
        {
            Particle e = view.Model;
            if (e.Id != "electron") continue;

            foreach (var ion in particles.Particles)
            {
                AtomDef atom = AtomCatalog.Find(ion.Id);
                if (atom == null) continue;
                if (ion is Atom bondedAtom && bondedAtom.Partner != null) continue;

                int q = Mathf.RoundToInt(ion.Charge);

                // Cửa sổ bắt và xác suất là xấp xỉ minh họa. Tuổi thọ lấy từ bảng NIST.
                if (q == 0 && IonizationCatalog.TryGetMetastable(atom.protons, out var state))
                {
                    Vector3 rMeta = e.Position - ion.Position, vMeta = e.Velocity - ion.Velocity;
                    float radial = Vector3.Dot(rMeta, vMeta);
                    if (rMeta.sqrMagnitude >= 25f || radial < 0f ||
                        radial - vMeta.sqrMagnitude * dt >= 0f) continue;
                    float muMeta = ion.Mass * e.Mass / (ion.Mass + e.Mass);
                    float incomingMeta = 0.5f * muMeta * vMeta.sqrMagnitude * EvPerUnit;
                    if (Mathf.Abs(incomingMeta - state.resonanceEnergyEv) > metastableCaptureWindowEv ||
                        Random.value >= temporaryAttachmentChance) continue;
                    ion.Velocity = (ion.Velocity * ion.Mass + e.Velocity * e.Mass) / (ion.Mass + e.Mass);
                    ion.Charge = -1;
                    ion.IsMetastableAnion = true;
                    ion.TemporaryAnionEnergyEv = incomingMeta;
                    ion.TemporaryAnionRemainingFs = -state.lifetimeUs * 1e9f * metastableDisplayTimeScale
                        * Mathf.Log(Mathf.Clamp(Random.value, 0.000001f, 0.999999f));
                    particles.Remove(view);
                    Debug.Log($"Metastable anion formed: {state.state} (time compressed).");
                    return true;
                }

                if (q == -1 && IonizationCatalog.TryGetTemporaryAnion(atom.protons,
                        out float cost, out float lifetime))
                {
                    Vector3 separation = e.Position - ion.Position;
                    Vector3 relative = e.Velocity - ion.Velocity;
                    float radial = Vector3.Dot(separation, relative);
                    if (separation.sqrMagnitude >= 25f || radial < 0f ||
                        radial - relative.sqrMagnitude * dt >= 0f) continue;
                    float reducedMass = ion.Mass * e.Mass / (ion.Mass + e.Mass);
                    float incoming = 0.5f * reducedMass * relative.sqrMagnitude * EvPerUnit;
                    if (incoming < cost || Random.value >= temporaryAttachmentChance) continue;

                    ion.Velocity = (ion.Velocity * ion.Mass + e.Velocity * e.Mass) / (ion.Mass + e.Mass);
                    ion.Charge = -2;
                    ion.TemporaryAnionEnergyEv = incoming;
                    ion.TemporaryAnionRemainingFs = -lifetime * Mathf.Log(Mathf.Clamp(Random.value, 0.000001f, 0.999999f));
                    particles.Remove(view);
                    Debug.Log($"Temporary anion formed: {atom.symbol}2-, illustrative lifetime.");
                    return true;
                }

                // +1 → 0 hoặc 0 → -1
                if (q != 1 && q != 0) continue;

                float bindingEnergy = q == 1
                    ? IonizationCatalog.IonizationEnergy(atom.protons, 0)
                    : IonizationCatalog.IonizationEnergy(atom.protons, -1);

                if (float.IsInfinity(bindingEnergy)) continue;

                Vector3 r = e.Position - ion.Position, v = e.Velocity - ion.Velocity;
                float vr = Vector3.Dot(r, v);
                // chỉ xét đúng lúc electron vừa qua điểm gần nhất
                if (r.sqrMagnitude >= 25f || vr < 0f || vr - v.sqrMagnitude * dt >= 0f) continue;

                float mu = ion.Mass * e.Mass / (ion.Mass + e.Mass);
                // Nguyên tử trung hòa không có thế Coulomb đơn cực.
                float energy = 0.5f * mu * v.sqrMagnitude * EvPerUnit
                            - q * EvPerUnit * K / Mathf.Sqrt(r.sqrMagnitude + Soft * Soft);
                float released = energy + bindingEnergy;
                if (released <= 0f) continue;

                if (debugCapture)
                {
                    // One trial at closest approach, after the binding-energy check.
                    if (Random.value >= debugCaptureChance) continue;
                }
                else if (energy <= 0f)
                {
                    if (Random.value >= boundDecayChance) continue;
                }
                else
                {
                    float E = Mathf.Max(energy, 0.01f);
                    float sigma = 2.105e-6f * bindingEnergy * bindingEnergy / (E * (bindingEnergy + E));
                    float b = Vector3.Cross(r, v).magnitude / Mathf.Sqrt(2f * E / EvPerUnit / mu);
                    if (Mathf.PI * b * b >= captureBoost * sigma) continue;
                }

                ion.Velocity = (ion.Velocity * ion.Mass + e.Velocity * e.Mass) / (ion.Mass + e.Mass);
                ion.Charge = q - 1;
                ion.CapturedElectrons++;
                particles.Remove(view);

                photons.Emit(ion.Position, Random.onUnitSphere, released);
                photonEv += released;
                if (debugCapture)
                    Debug.Log($"Debug attachment: {atom.symbol}, charge {q} -> {q - 1}, photon {released:F3} eV.", this);
                return true;                  // danh sách đã đổi, thoát ngay
            }

        }
        return false;
    }

    void DecayTemporaryAnions()
    {
        if (!panel.Running) return;
        float dt = panel.Speed * 0.001f * Mathf.Min(Time.deltaTime, 1f / 30f);
        var list = particles.Particles;
        for (int i = list.Count - 1; i >= 0; i--)
        {
            Particle ion = list[i];
            if (ion.TemporaryAnionRemainingFs <= 0f) continue;
            ion.TemporaryAnionRemainingFs -= dt;
            if (ion.TemporaryAnionRemainingFs > 0f) continue;

            float energy = ion.TemporaryAnionEnergyEv;
            float electronMass = Particle.DefaultMass;
            float mu = ion.Mass * electronMass / (ion.Mass + electronMass);
            Vector3 relative = Random.onUnitSphere * Mathf.Sqrt(2f * energy / (EvPerUnit * mu));
            Vector3 centerVelocity = ion.Velocity;
            ion.Velocity = centerVelocity - relative * (electronMass / (ion.Mass + electronMass));
            ion.Charge = ion.IsMetastableAnion ? 0 : Mathf.RoundToInt(ion.Charge) + 1;
            ion.IsMetastableAnion = false;
            ion.TemporaryAnionRemainingFs = ion.TemporaryAnionEnergyEv = 0f;
            particles.Spawn("electron", ion.Position + relative.normalized * 1f,
                centerVelocity + relative * (ion.Mass / (ion.Mass + electronMass)));
            Debug.Log($"Temporary anion decayed: {ion.Id}-, electron released.");
        }
    }

    bool ImpactIonize(float dt)
    {
        const float Ke = EvPerUnit * K;
        foreach (var view in particles.Views)
        {
            Particle e = view.Model;
            if (e.Id != "electron") continue;

            foreach (var target in particles.Views)
            {
                Particle ion = target.Model;
                AtomDef atom = AtomCatalog.Find(ion.Id);
                if (atom == null) continue;   // nếu đã thêm liên kết: bỏ qua cả ion.Partner != null

                int q = Mathf.RoundToInt(ion.Charge);
                float I = IonizationCatalog.IonizationEnergy(atom.protons, q);
                if (float.IsInfinity(I)) continue;

                Vector3 r = e.Position - ion.Position, v = e.Velocity - ion.Velocity;
                float vr = Vector3.Dot(r, v);
                if (vr < 0f || vr - v.sqrMagnitude * dt >= 0f) continue; // điểm gần nhất

                float mu = ion.Mass * e.Mass / (ion.Mass + e.Mass);
                float before = 0.5f * mu * v.sqrMagnitude * EvPerUnit
                            - q * Ke / Mathf.Sqrt(r.sqrMagnitude + Soft * Soft);
                if (before <= I) continue;

                int n = Mathf.Max(1, atom.outerElectrons - Mathf.Max(0, q));
                float sigma = 450f * n * Mathf.Log(before / I) / (before * I);
                if (Mathf.PI * r.sqrMagnitude >= sigma) continue;

                Vector3 dir = r.sqrMagnitude > 1e-6f ? r.normalized : Random.onUnitSphere;
                float dist = Mathf.Max(ion.Diameter * 0.5f, 0.5f) + 0.5f;
                float after = -2f * (q + 1) * Ke / Mathf.Sqrt(dist * dist + Soft * Soft)
                            + Ke / Mathf.Sqrt(4f * dist * dist + Soft * Soft);
                float kinetic = before - I - after;   // bảo toàn năng lượng
                if (kinetic <= 0f) continue;

                float share = Random.value;
                Vector3 u1 = Random.onUnitSphere * Mathf.Sqrt(share);
                Vector3 u2 = Random.onUnitSphere * Mathf.Sqrt(1f - share);
                Vector3 recoil = -(u1 + u2) * (e.Mass / ion.Mass); // bảo toàn động lượng
                float raw = 0.5f * EvPerUnit * (e.Mass * (u1.sqrMagnitude + u2.sqrMagnitude)
                                                + ion.Mass * recoil.sqrMagnitude);
                float s = Mathf.Sqrt(kinetic / raw);

                Vector3 vc = (ion.Velocity * ion.Mass + e.Velocity * e.Mass) / (ion.Mass + e.Mass);
                Vector3 center = ion.Position;
                e.Position = center + dir * dist;
                e.Velocity = vc + u1 * s;

                if (atom.protons == 1 && q == 0)
                {
                    particles.Remove(target);
                    particles.Spawn("proton", center, vc + recoil * s);
                }
                else
                {
                    ion.Velocity = vc + recoil * s;
                    ion.Charge = q + 1;
                    ion.CapturedElectrons = Mathf.Max(0, ion.CapturedElectrons - 1);
                    ion.IsMetastableAnion = false;
                    ion.TemporaryAnionRemainingFs = ion.TemporaryAnionEnergyEv = 0f;
                }
                particles.Spawn("electron", center - dir * dist, vc + u2 * s);
                return true;   // danh sách đã đổi
            }
        }
        return false;
    }

    [ContextMenu("Test ion hóa do va chạm")]
    void TestImpact()
    {
        particles.Spawn("hydrogen", Vector3.zero, Vector3.zero);
        particles.Spawn("electron", new Vector3(-5f, 0.2f, 0f), Vector3.right * 40f);
    }

    public void EmitBondPhoton(Vector3 position, float ev)
    {
        photons.Emit(position, Random.onUnitSphere, ev);
        photonEv += ev;
    }


}
