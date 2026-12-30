using UnityEngine;

/// Photon đập vào nguyên tử/ion: nếu E >= ngưỡng ion hoá kế tiếp thì bật ra 1 electron.
public class Photoionization : MonoBehaviour
{
    const float EvPerUnit = 103.64f;      // 1 u·Å²/fs² = 103.64 eV
    const float CoulombEv = 14.4f;        // eV·Å

    /// Tối đa về mặt số electron là Z. `charge` là điện tích ion trước lần ion hoá kế tiếp.
    public static int MaxIonCharge(int z) => IonizationCatalog.MaxIonCharge(z);

    /// Trả về ngưỡng (eV) để chuyển ion có điện tích q thành q+1; Infinity nghĩa là chưa có dữ liệu.
    public static float IonizationEnergy(int z, int q)
    {
        return IonizationCatalog.IonizationEnergy(z, q);
    }

    [SerializeField] DragDrop particles;

    static float DetachmentThreshold(Particle particle, AtomDef atom)
    {
        if (particle.IsMetastableAnion &&
            IonizationCatalog.TryGetMetastable(atom.protons, out var state))
            return -state.resonanceEnergyEv;
        return IonizationEnergy(atom.protons, Mathf.RoundToInt(particle.Charge));
    }

    /// Xét đoạn đường photon vừa đi: từ `from` đến `to` (Å, tính từ origin).
    /// Trả về true nếu photon bị hấp thụ.
    public bool TryAbsorb(Vector3 origin, Vector3 direction, float from, float to, float energyEv)
    {
        ParticleView hit = null;
        AtomDef hitAtom = null;
        float nearest = float.MaxValue;

        foreach (var view in particles.Views)
        {
            Particle p = view.Model;
            AtomDef atom = AtomCatalog.Find(p.Id);
            if (atom == null) continue;
            int charge = Mathf.RoundToInt(p.Charge);
            float threshold = DetachmentThreshold(p, atom);
            if (float.IsInfinity(threshold) || energyEv < threshold) continue;

            float radius = Mathf.Max(p.Diameter * 0.5f, 0.5f);
            Vector3 toAtom = p.Position - origin;
            if (toAtom.magnitude <= radius) continue;   // photon do chính nguyên tử này phát ra

            float along = Vector3.Dot(toAtom, direction);
            if (along < from || along > to || along >= nearest) continue;
            if ((toAtom - direction * along).magnitude > radius) continue;

            hit = view;
            hitAtom = atom;
            nearest = along;
        }

        if (!hit) return false;
        Ionize(hit, hitAtom, energyEv, DetachmentThreshold(hit.Model, hitAtom));
        return true;
    }

    void Ionize(ParticleView view, AtomDef atom, float energyEv, float ionizationEnergy)
    {
        Particle ion = view.Model;
        Vector3 center = ion.Position, velocity = ion.Velocity;
        float distance = Mathf.Max(ion.Diameter * 0.5f, 0.5f) + 0.5f;
        Vector3 direction = Random.onUnitSphere;
        int oldCharge = Mathf.RoundToInt(ion.Charge);

        // Bảo toàn năng lượng: ra xa vô cực electron còn lại đúng E - I
        float kinetic = energyEv - ionizationEnergy
                      + (oldCharge + 1) * CoulombEv / Mathf.Sqrt(distance * distance + 0.04f);
        float speed = Mathf.Sqrt(2f * kinetic / (EvPerUnit * Particle.DefaultMass));

        if (atom.protons == 1 && oldCharge == 0)
        {
            // H → H+ + electron
            particles.Remove(view);
            particles.Spawn("proton", center, velocity);
        }
        else
            {
                // H- → H hoặc nguyên tố khác mất một electron
                ion.Charge = oldCharge + 1;
                ion.CapturedElectrons = Mathf.Max(0, ion.CapturedElectrons - 1);
                ion.IsMetastableAnion = false;
                ion.TemporaryAnionRemainingFs = ion.TemporaryAnionEnergyEv = 0f;
            }

        particles.Spawn("electron", center + direction * distance, velocity + direction * speed);
    }
}
