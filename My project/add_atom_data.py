"""Thêm symbol, mass và nucleusDiameter thật vào atoms.json.

Cách chạy:  python add_atom_data.py "đường/dẫn/atoms.json"
mass = khối lượng (u) của đồng vị phổ biến nhất (Tc dùng Tc-98).
"""
import json
import shutil
import sys

SYMBOLS = """H He Li Be B C N O F Ne Na Mg Al Si P S Cl Ar K Ca Sc Ti V Cr Mn Fe Co Ni Cu Zn
Ga Ge As Se Br Kr Rb Sr Y Zr Nb Mo Tc Ru Rh Pd Ag Cd In Sn Sb Te I Xe""".split()

MASSES = [float(x) for x in """
1.007825 4.002603 7.016003 9.012183 11.009305 12.000000 14.003074 15.994915 18.998403 19.992440
22.989769 23.985042 26.981538 27.976927 30.973762 31.972071 34.968853 39.962383 38.963706 39.962591
44.955908 47.947942 50.943957 51.940506 54.938043 55.934936 58.933194 57.935342 62.929597 63.929142
68.925574 73.921178 74.921595 79.916522 78.918338 83.911498 84.911790 87.905613 88.905840 89.904698
92.906373 97.905404 97.907212 101.904344 102.905498 105.903480 106.905092 113.903365 114.903878 119.902202
120.903812 129.906223 126.904472 131.904155
""".split()]

path = sys.argv[1]
with open(path, encoding="utf-8-sig") as f:
    data = json.load(f)

shutil.copy(path, path + ".bak")  # bản sao lưu

for atom in data["atoms"]:
    z = sum(o["count"] for o in atom["orbitals"])  # nguyên tử trung hòa
    atom["symbol"] = SYMBOLS[z - 1]
    atom["mass"] = MASSES[z - 1]
    # đường kính hạt nhân (Å): R ≈ 1,2 fm × A^(1/3); proton ≈ 1,7 fm
    a = round(atom["mass"])
    outer = max(o["n"] for o in atom["orbitals"])
    atom["protons"] = z
    atom["neutrons"] = a - z
    atom["outerElectrons"] = sum(o["count"] for o in atom["orbitals"] if o["n"] == outer)
    atom["nucleusDiameter"] = 0.000017 if z == 1 else round(0.000024 * a ** (1 / 3), 7)

with open(path, "w", encoding="utf-8") as f:
    rows = ",\n".join("    " + json.dumps(a) for a in data["atoms"])
    f.write('{\n  "atoms": [\n' + rows + "\n  ]\n}\n")

print(f"Đã cập nhật {len(data['atoms'])} nguyên tử.")
