using UnityEngine;

public class Atom : Particle
{
    public readonly AtomDef Def;
    public Molecule Molecule;   // chuyển từ Particle sang đây
    public Atom Partner;
    public bool BondStable;

    public Atom(AtomDef def) => Def = def;

    // Gần đúng cho nguyên tố nhóm chính, chưa đúng cho kim loại chuyển tiếp
    public int Valence => Def.protons == 2 ? 0
        : Def.outerElectrons <= 4 ? Def.outerElectrons
        : Mathf.Max(0, 8 - Def.outerElectrons);
}
