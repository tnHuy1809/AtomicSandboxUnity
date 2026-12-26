using System.Collections.Generic;
using Automica.View;
using UnityEngine;
using UnityEngine.InputSystem;

/// Photon hiển thị dạng gói sóng. Bước sóng vẽ ra là quy ước, không đúng tỉ lệ.
public class PhotonSystem : MonoBehaviour
{
    [SerializeField] ParametersPanel panel;
    [SerializeField] SimulationChamber chamber;
    [SerializeField] float packetLength = 25f;   // Å
    [SerializeField] float amplitude = 1.5f;     // Å
    [SerializeField] float outsideMargin = 10f;  // Å tia đi thêm sau khi ra khỏi chamber
    [SerializeField] float trailTime = 0.4f;     // giây vệt còn lại sau khi rời buồng
    [SerializeField] float width = 0.15f;

    const int Points = 120;
    const float SpeedOfLightAngstromPerFemtosecond = 2997.92458f;

    class Photon
    {
        public Vector3 origin, direction, side;
        public float wavelength, travelled, end, fade;
        public LineRenderer wave, path;
        public Transform marker;
    }

    readonly List<Photon> photons = new();
    Material material;
    Material markerMaterial;

    void Awake()
    {
        material = new Material(Shader.Find("Sprites/Default"));

        Shader shader = Shader.Find("Universal Render Pipeline/Unlit")
            ?? Shader.Find("Unlit/Color")
            ?? Shader.Find("Sprites/Default");
        markerMaterial = new Material(shader);
        if (markerMaterial.HasProperty("_BaseColor"))
            markerMaterial.SetColor("_BaseColor", new Color(1f, 0.9f, 0.3f));
        if (markerMaterial.HasProperty("_Color"))
            markerMaterial.SetColor("_Color", new Color(1f, 0.9f, 0.3f));
    }

    void OnEnable() => panel.ResetClicked += Clear;
    void OnDisable() => panel.ResetClicked -= Clear;

    void OnDestroy()
    {
        if (material) Destroy(material);
        if (markerMaterial) Destroy(markerMaterial);
    }

    public void Emit(Vector3 origin, Vector3 direction, float energyEv)
    {
        direction.Normalize();
        Vector3 side = Vector3.Cross(direction, Vector3.up);
        if (side.sqrMagnitude < 0.01f) side = Vector3.Cross(direction, Vector3.right);

        // đi tới khi cả gói sóng ra khỏi buồng
        var bounds = new Bounds(chamber.transform.position, chamber.Size);
        float diagonal = chamber.Size.magnitude;
        var back = new Ray(origin + direction * diagonal, -direction);
        float exit = bounds.IntersectRay(back, out float hit) ? diagonal - hit : diagonal;

        var markerObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        markerObject.name = "PhotonMarker";
        markerObject.transform.SetParent(transform, true);
        markerObject.transform.position = origin;
        var collider = markerObject.GetComponent<Collider>();
        if (collider) Destroy(collider);
        markerObject.GetComponent<Renderer>().sharedMaterial = markerMaterial;

        photons.Add(new Photon
        {
            origin = origin,
            direction = direction,
            side = side.normalized,
            wavelength = Mathf.Clamp(40f / energyEv, 1.5f, 12f), // năng lượng cao thì sóng ngắn
            end = Mathf.Max(exit + outsideMargin, 0f),
            wave = CreateLine("PhotonWave", width),
            path = CreateLine("PhotonPath", width * 0.5f),
            marker = markerObject.transform
        });
    }

    void Update()
    {
        var keys = Keyboard.current;
        if (keys != null && keys.pKey.wasPressedThisFrame && !ParametersPanel.Typing)
            Emit(chamber.transform.position, Camera.main.transform.right, 10f);

        if (!panel.Running) return;

        for (int i = photons.Count - 1; i >= 0; i--)
        {
            Photon p = photons[i];
            float simulationDeltaFs = panel.Speed * 0.001f * Mathf.Min(Time.deltaTime, 1f / 30f);
            p.travelled += SpeedOfLightAngstromPerFemtosecond * simulationDeltaFs;
            if (p.travelled - packetLength > p.end) p.fade += Time.deltaTime;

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
        float tail = Mathf.Clamp(p.travelled - packetLength, 0f, p.end);
        float alpha = 1f - p.fade / trailTime;

        p.wave.positionCount = Points;
        for (int i = 0; i < Points; i++)
        {
            float t = i / (Points - 1f);
            float s = Mathf.Lerp(tail, head, t);
            float local = (p.travelled - s) / packetLength;          // 0 ở đầu gói
            float envelope = Mathf.Sin(Mathf.Clamp01(local) * Mathf.PI);
            float offset = amplitude * envelope * Mathf.Sin(2f * Mathf.PI * local * packetLength / p.wavelength);
            p.wave.SetPosition(i, p.origin + p.direction * s + p.side * offset);
        }
        SetColor(p.wave, alpha);

        p.path.positionCount = 2;
        p.path.SetPosition(0, p.origin);
        p.path.SetPosition(1, p.origin + p.direction * head);
        SetColor(p.path, alpha * 0.25f);
    }

    void LateUpdate()
    {
        Camera cam = Camera.main;
        if (!cam) return;

        foreach (Photon photon in photons)
        {
            if (!photon.marker) continue;

            float head = Mathf.Min(photon.travelled, photon.end);
            photon.marker.position = photon.origin + photon.direction * head;

            float depth = Vector3.Dot(photon.marker.position - cam.transform.position, cam.transform.forward);
            depth = Mathf.Max(depth, cam.nearClipPlane);
            float diameter = 2f * depth * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad)
                / cam.pixelHeight * 6f;
            photon.marker.localScale = Vector3.one * diameter;
        }
    }

    static void SetColor(LineRenderer line, float alpha)
    {
        line.startColor = line.endColor = new Color(1f, 0.9f, 0.3f, alpha);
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
