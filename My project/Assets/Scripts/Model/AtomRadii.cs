using UnityEngine;

/// Bán kính hiệu dụng theo điện tích, tính bằng Å.
/// Giá trị ion tham khảo gần đúng cho số phối trí 6.
public static class AtomRadii
{
    public static float Radius(AtomDef atom, float charge)
    {
        int q = Mathf.RoundToInt(charge);
        if (q == 0) return Mathf.Max(0.01f, atom.radius);
        float known = (atom.protons, q) switch
        {
            (3, 1) => 0.76f, (11, 1) => 1.02f, (19, 1) => 1.38f,
            (12, 2) => 0.72f, (20, 2) => 1.00f, (13, 3) => 0.535f,
            (9, -1) => 1.33f, (17, -1) => 1.81f, (35, -1) => 1.96f,
            (53, -1) => 2.20f, (8, -2) => 1.40f,
            _ => 0f
        };
        if (known > 0f) return known;
        // Ước lượng cho trạng thái chưa có trong bảng.
        float factor = q > 0 ? Mathf.Pow(0.8f, q) : Mathf.Pow(1.15f, -q);
        return Mathf.Max(0.01f, atom.radius * Mathf.Clamp(factor, 0.2f, 2.5f));
    }
}
