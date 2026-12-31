using Automica.View;
using UnityEngine;
using UnityEngine.UIElements;

[DefaultExecutionOrder(200)]
public class ParticleInspector : MonoBehaviour
{
    [SerializeField] UIDocument document;       // UIDocument của CreativeBar
    [SerializeField] ChamberCamera chamberCamera;

    public static bool PointerOver { get; private set; }

    VisualElement panel;
    Label title, mass, charge, diameter, position, speed;

    void Start()
    {
        if (!document || !chamberCamera)
        {
            Debug.LogError("ParticleInspector cần UIDocument và ChamberCamera.", this);
            enabled = false;
            return;
        }

        panel = new VisualElement();
        panel.style.position = Position.Absolute;
        panel.style.left = panel.style.top = 10;
        panel.style.width = 252;
        panel.AddToClassList("inspector-panel");
        panel.RegisterCallback<PointerEnterEvent>(_ => PointerOver = true);
        panel.RegisterCallback<PointerLeaveEvent>(_ => PointerOver = false);
        document.rootVisualElement.Add(panel);

        var header = new VisualElement();
        header.AddToClassList("inspector-head");
        panel.Add(header);
        title = AddText(header, "", "inspector-title");

        var body = new VisualElement();
        body.AddToClassList("inspector-body");
        panel.Add(body);
        mass = AddText(body, "", "inspector-value");
        charge = AddText(body, "", "inspector-value");
        diameter = AddText(body, "", "inspector-value");
        position = AddText(body, "", "inspector-value");
        speed = AddText(body, "", "inspector-value");
        AddText(body, "Chuột trái: xoay · Cuộn: zoom · Esc: thoát", "inspector-hint");

        var close = new Button(chamberCamera.Unfocus) { text = "Bỏ khóa" };
        close.AddToClassList("inspector-close");
        body.Add(close);
        Hide();
    }

    void LateUpdate()
    {
        if (panel == null || chamberCamera == null) return;

        Transform target = chamberCamera.Target;
        if (target == null || !target.TryGetComponent(out ParticleView view) || view.Model == null)
        {
            Hide();
            return;
        }

        Particle particle = view.Model;
        panel.style.display = DisplayStyle.Flex;
        title.text = particle is Atom atom && atom.Molecule != null
            ? atom.Molecule.Formula : view.DisplayName;
        mass.text = $"Khối lượng: {particle.Mass:0.########} u";
        charge.text = $"Điện tích: {particle.Charge:0} e";
        diameter.text = $"Đường kính quy ước: {particle.Diameter:0.0} Å";
        position.text = $"Vị trí: ({particle.Position.x:0.0}, {particle.Position.y:0.0}, {particle.Position.z:0.0}) Å";
        speed.text = $"Tốc độ: {particle.Velocity.magnitude:0.00} Å/fs";
    }

    void Hide()
    {
        if (panel == null) return;
        panel.style.display = DisplayStyle.None;
        PointerOver = false;
    }

    static Label AddText(VisualElement parent, string text, string className)
    {
        var label = new Label(text);
        label.AddToClassList(className);
        parent.Add(label);
        return label;
    }
}
