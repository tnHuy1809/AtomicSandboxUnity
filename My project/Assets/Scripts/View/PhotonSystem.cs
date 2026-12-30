using System.Collections.Generic;
using Automica.View;
using UnityEngine;
using UnityEngine.InputSystem;

/// Photon dạng gói sóng. λ = hc/E; bước sóng vẽ = λ thật × waveScale.
public class PhotonSystem : MonoBehaviour
{
    [SerializeField] ParametersPanel panel;
    [SerializeField] SimulationChamber chamber;
    [SerializeField] float waveScale = 0.01f;    // 1 = đúng tỉ lệ
    [SerializeField] float packetLength = 25f;   // Å, tối thiểu
    [SerializeField] float amplitude = 1.5f;     // Å
    [SerializeField] float outsideMargin = 10f;  // Å
    [SerializeField] float trailTime = 0.4f;     // giây
    [SerializeField] float width = 0.15f;
    [SerializeField] Photoionization ionization;

    const int Points = 240;
    const float HcEvAngstrom = 12398.42f;        // hc, eV·Å
    const float SpeedOfLight = 2997.92458f;      // Å/fs

    class Photon
    {
        public Vector3 origin, direction, side;
        public float wavelength, length, travelled, end, fade;
        public Color color;
        public LineRenderer wave, path;
        public Transform marker;
        public float energy;
        public bool annihilationGamma;
    }

    readonly List<Photon> photons = new();
    Material material, markerMaterial;

    void Awake()
    {
        material = new Material(Shader.Find("Sprites/Default"));
        markerMaterial = new Material(Shader.Find("Sprites/Default"));
    }

    void OnEnable() => panel.ResetClicked += Clear;
    void OnDisable() => panel.ResetClicked -= Clear;

    void OnDestroy()
    {
        if (material) Destroy(material);
        if (markerMaterial) Destroy(markerMaterial);
    }

    /// Màu gần đúng theo bước sóng (nm). Ngoài vùng nhìn thấy thì vẽ mờ.
    public static Color SpectrumColor(float nm)
    {
        if (nm < 380f) return new Color(0.45f, 0.2f, 0.7f, 0.45f); // tử ngoại trở xuống: tím mờ
        if (nm > 750f) return new Color(0.6f, 0.1f, 0.08f, 0.45f); // hồng ngoại trở lên: đỏ mờ

        float r = 0f, g = 0f, b = 0f;
        if (nm < 440f) { r = (440f - nm) / 60f; b = 1f; }
        else if (nm < 490f) { g = (nm - 440f) / 50f; b = 1f; }
        else if (nm < 510f) { g = 1f; b = (510f - nm) / 20f; }
        else if (nm < 580f) { r = (nm - 510f) / 70f; g = 1f; }
        else if (nm < 645f) { r = 1f; g = (645f - nm) / 65f; }
        else r = 1f;

        // mắt kém nhạy ở hai đầu dải
        float k = nm < 420f ? 0.4f + 0.6f * (nm - 380f) / 40f
                : nm > 700f ? 0.4f + 0.6f * (750f - nm) / 50f
                : 1f;
        return new Color(r * k, g * k, b * k, 1f);
    }

    public void Emit(Vector3 origin, Vector3 direction, float energyEv, bool annihilationGamma = false)
    {
        if (energyEv <= 0f || float.IsNaN(energyEv) || float.IsInfinity(energyEv)) return;
        direction.Normalize();
        Vector3 side = Vector3.Cross(direction, Vector3.up);
        if (side.sqrMagnitude < 0.01f) side = Vector3.Cross(direction, Vector3.right);

        var bounds = new Bounds(chamber.transform.position, chamber.Size);
        float diagonal = chamber.Size.magnitude;
        var back = new Ray(origin + direction * diagonal, -direction);
        float exit = bounds.IntersectRay(back, out float hit) ? diagonal - hit : diagonal;

        float lambda = HcEvAngstrom / energyEv;                  // Å
        float drawn = Mathf.Clamp(lambda * waveScale, 0.5f, 50f);
        Color color = annihilationGamma ? new Color(1f, 0.85f, 0.4f, 1f)
            : SpectrumColor(lambda * 0.1f);                    // màu minh họa gamma

        var marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        marker.name = "PhotonMarker";
        marker.transform.SetParent(transform, true);
        marker.transform.position = origin;
        Destroy(marker.GetComponent<Collider>());
        var renderer = marker.GetComponent<Renderer>();
        renderer.sharedMaterial = markerMaterial;
        var block = new MaterialPropertyBlock();
        block.SetColor("_Color", color);
        renderer.SetPropertyBlock(block);

        photons.Add(new Photon
        {
            origin = origin,
            direction = direction,
            side = side.normalized,
            wavelength = drawn,
            length = Mathf.Max(packetLength, 3f * drawn), // đủ thấy 3 chu kỳ
            color = color,
            end = Mathf.Max(exit + outsideMargin, 0f),
            wave = CreateLine("PhotonWave", width),
            path = CreateLine("PhotonPath", width * 0.5f),
            marker = marker.transform,
            energy = energyEv,
            annihilationGamma = annihilationGamma
        });
        Debug.Log($"Created photon: energy={energyEv:0.###} eV, wavelength={lambda:0.###} Å, origin={origin}, direction={direction}.", this);
    }

    void Update()
    {
        var keys = Keyboard.current;
        if (keys != null && keys.pKey.wasPressedThisFrame && !ParametersPanel.Typing)
            Emit(chamber.transform.position, Camera.main.transform.right, HcEvAngstrom / (panel.PhotonWavelength * 10f));

        if (!panel.Running) return;

        float deltaFs = panel.Speed * 0.001f * Mathf.Min(Time.deltaTime, 1f / 30f);
        for (int i = photons.Count - 1; i >= 0; i--)
        {
            Photon p = photons[i];
            float before = Mathf.Min(p.travelled, p.end);
            p.travelled += SpeedOfLight * deltaFs;
            float after = Mathf.Min(p.travelled, p.end);

            if (!p.annihilationGamma && after > before && ionization &&
                ionization.TryAbsorb(p.origin, p.direction, before, after, p.energy))
            {
                Remove(p);
                photons.RemoveAt(i);
                continue;
            }
            if (p.travelled - p.length > p.end) p.fade += Time.deltaTime;

            if (p.fade >= trailTime)
            {
                Remove(p);
                photons.RemoveAt(i);
                continue;
            }
            Draw(p);
        }
    }

    void Draw(Photon p)
    {
        float head = Mathf.Min(p.travelled, p.end);
        float tail = Mathf.Clamp(p.travelled - p.length, 0f, p.end);
        float alpha = 1f - p.fade / trailTime;

        p.wave.positionCount = Points;
        for (int i = 0; i < Points; i++)
        {
            float s = Mathf.Lerp(tail, head, i / (Points - 1f));
            float behind = p.travelled - s;                        // Å sau đầu gói
            float envelope = Mathf.Sin(Mathf.Clamp01(behind / p.length) * Mathf.PI);
            float offset = amplitude * envelope * Mathf.Sin(2f * Mathf.PI * behind / p.wavelength);
            p.wave.SetPosition(i, p.origin + p.direction * s + p.side * offset);
        }
        SetColor(p.wave, p.color, alpha);

        p.path.positionCount = 2;
        p.path.SetPosition(0, p.origin);
        p.path.SetPosition(1, p.origin + p.direction * head);
        SetColor(p.path, p.color, alpha * 0.25f);
    }

    void LateUpdate()
    {
        Camera cam = Camera.main;
        if (!cam) return;

        foreach (Photon p in photons)
        {
            p.marker.position = p.origin + p.direction * Mathf.Min(p.travelled, p.end);
            float depth = Mathf.Max(Vector3.Dot(p.marker.position - cam.transform.position,
                                    cam.transform.forward), cam.nearClipPlane);
            float diameter = 2f * depth * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad)
                / cam.pixelHeight * 6f;
            p.marker.localScale = Vector3.one * diameter;
        }
    }

    static void SetColor(LineRenderer line, Color color, float alpha)
    {
        color.a *= alpha;
        line.startColor = line.endColor = color;
    }

    LineRenderer CreateLine(string name, float lineWidth)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        var line = go.AddComponent<LineRenderer>();
        line.sharedMaterial = material;
        line.useWorldSpace = true;
        line.widthMultiplier = lineWidth;
        line.positionCount = 0;
        return line;
    }

    static void Remove(Photon p)
    {
        Destroy(p.wave.gameObject);
        Destroy(p.path.gameObject);
        if (p.marker) Destroy(p.marker.gameObject);
    }

    void Clear()
    {
        foreach (var p in photons) Remove(p);
        photons.Clear();
    }
}
