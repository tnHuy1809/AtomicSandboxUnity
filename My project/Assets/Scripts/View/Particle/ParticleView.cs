using UnityEngine;

public class ParticleView : MonoBehaviour
{
    [SerializeField] float minPixels = 4f;
    Particle model;
    Renderer particleRenderer;
    MaterialPropertyBlock imageProperties;
    AtomDef atomDefinition;
    AtomCloud cloud;
    bool? simpleMode;
    

    static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
    static readonly int MainTexId = Shader.PropertyToID("_MainTex");

    public string DisplayName
    {
        get
        {
            if (model == null) return "Particle";

            var definition = ParticleCatalog.Find(model.Id);
            string atomId = definition?.atomId;
            AtomDef atom = !string.IsNullOrEmpty(atomId)
                ? AtomCatalog.Find(atomId)
                : AtomCatalog.Find(model.Id);
            if (atom == null) return model.DisplayName;

            int charge = Mathf.RoundToInt(model.Charge);
            if (charge == 0) return atom.symbol;
            return atom.symbol + ToSuperscriptCharge(charge) + (model.IsMetastableAnion ? "*" : "");
        }
    }

    static string ToSuperscriptCharge(int charge)
    {
        const string digits = "⁰¹²³⁴⁵⁶⁷⁸⁹";
        string magnitude = Mathf.Abs(charge) == 1 ? string.Empty : Mathf.Abs(charge).ToString();
        for (int i = 0; i < digits.Length; i++)
            magnitude = magnitude.Replace((char)('0' + i), digits[i]);
        return magnitude + (charge > 0 ? "⁺" : "⁻");
    }
    public Particle Model => model;

    

    void Awake() => particleRenderer = GetComponent<Renderer>();

    public void Bind(Particle particle)
    {
        model = particle;
        string atomId = ParticleCatalog.Find(model.Id)?.atomId;
        var atom = string.IsNullOrEmpty(atomId) ? null : AtomCatalog.Find(atomId);
        if (atom != null)
        {
            // Bar cards use the scientific atom id; sandbox labels use the element symbol.
            model.DisplayName = atom.symbol;
            atomDefinition = atom;
            model.Diameter = 2f * AtomRadii.Radius(atom, model.Charge);
            ApplyAtomMode();
            return;
        }
        UpdateImage();
    }

    void ApplyAtomMode()
    {
        if (atomDefinition == null || simpleMode == ParametersPanel.SimpleAtoms) return;
        simpleMode = ParametersPanel.SimpleAtoms;
        particleRenderer.enabled = simpleMode.Value;
        if (simpleMode.Value)
        {
            if (cloud) { cloud.enabled = false; Destroy(cloud); cloud = null; }
            imageProperties ??= new MaterialPropertyBlock();
            particleRenderer.GetPropertyBlock(imageProperties);
            Color color = AtomColorCatalog.Get(atomDefinition.id);
            imageProperties.SetColor("_BaseColor", color);
            imageProperties.SetColor("_Color", color);
            particleRenderer.SetPropertyBlock(imageProperties);
        }
        else
        {
            cloud = gameObject.AddComponent<AtomCloud>();
            cloud.Init(model, atomDefinition);
        }
    }

    void UpdateImage()
    {
        if (!particleRenderer) particleRenderer = GetComponent<Renderer>();
        if (!particleRenderer) return;

        if (string.IsNullOrWhiteSpace(model?.MeshImagePath))
        {
            particleRenderer.SetPropertyBlock(null);
            return;
        }

        Texture2D texture = Resources.Load<Texture2D>(model.MeshImagePath);
        if (!texture)
        {
            Debug.LogWarning($"Không tìm thấy texture Resources/{model.MeshImagePath} cho particle '{model.Id}'.", this);
            return;
        }

        imageProperties ??= new MaterialPropertyBlock();
        particleRenderer.GetPropertyBlock(imageProperties);
        imageProperties.SetTexture(BaseMapId, texture);
        imageProperties.SetTexture(MainTexId, texture);
        particleRenderer.SetPropertyBlock(imageProperties);
    }

    public static bool ShowTrail = true;

    void LateUpdate()
    {
        if (atomDefinition != null)
        {
            model.Diameter = 2f * AtomRadii.Radius(atomDefinition, model.Charge);
            ApplyAtomMode();
        }
        if (model != null) transform.position = model.Position;

        var cam = Camera.main;
        if (!cam) return;
        float depth = Vector3.Dot(transform.position - cam.transform.position, cam.transform.forward);
        if (depth <= 0f) return;

        float unitsPerPixel = 2f * depth
            * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / cam.pixelHeight;

        if (model != null) DrawTrail(unitsPerPixel * 1.5f);
        float diameter = model != null ? model.Diameter : Particle.DefaultDiameter;
        transform.localScale = Vector3.one * Mathf.Max(diameter, unitsPerPixel * minPixels);
    }
    
    LineRenderer trail;

    void DrawTrail(float width)
    {
        if (!ShowTrail)
        {
            if (trail) trail.enabled = false;
            return;
        }
        if (!trail)
        {
            var go = new GameObject("Trail");
            go.transform.SetParent(transform, false);
            trail = go.AddComponent<LineRenderer>();
            trail.useWorldSpace = true;
            trail.material = new Material(Shader.Find("Sprites/Default"));
            var color = model.Charge > 0 ? new Color(1f, 0.4f, 0.3f)
                    : model.Charge < 0 ? new Color(0.3f, 0.8f, 1f) : Color.gray;
            trail.startColor = new Color(color.r, color.g, color.b, 0f);  // đuôi
            trail.endColor = color;                                       // đầu
        }

        trail.enabled = ShowTrail;

        trail.widthMultiplier = width;
        trail.positionCount = model.Trail.Count;
        for (int i = 0; i < model.Trail.Count; i++) trail.SetPosition(i, model.Trail[i]);
    }
    
}
