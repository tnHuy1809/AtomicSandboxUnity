using UnityEngine;

public class ParticleView : MonoBehaviour
{
    [SerializeField] float minPixels = 4f;
    Particle model;

    public string DisplayName => model?.DisplayName ?? "Particle";
    public Particle Model => model;

    public void Bind(Particle particle) => model = particle;

    void LateUpdate()
    {
        if (model != null) transform.position = model.Position;

        var cam = Camera.main;
        if (!cam) return;
        float depth = Vector3.Dot(transform.position - cam.transform.position, cam.transform.forward);
        if (depth <= 0f) return;

        float unitsPerPixel = 2f * depth
            * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / cam.pixelHeight;
        float diameter = model != null ? model.Diameter : Particle.DefaultDiameter;
        transform.localScale = Vector3.one * Mathf.Max(diameter, unitsPerPixel * minPixels);
    }
}
