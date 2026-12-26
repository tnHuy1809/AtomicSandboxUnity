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
        panel.style.width = 220;
        panel.style.paddingLeft = panel.style.paddingRight = 10;
        panel.style.paddingTop = panel.style.paddingBottom = 8;
        panel.style.backgroundColor = new Color(0.04f, 0.05f, 0.06f, 0.92f);
        panel.RegisterCallback<PointerEnterEvent>(_ => PointerOver = true);
        panel.RegisterCallback<PointerLeaveEvent>(_ => PointerOver = false);
        document.rootVisualElement.Add(panel);

        title = AddText("", 14);
        mass = AddText("", 11);
        charge = AddText("", 11);
        diameter = AddText("", 11);
        position = AddText("", 11);
        speed = AddText("", 11);
        AddText("Chuột trái: xoay · Cuộn: zoom · Esc: thoát", 9);

        var close = new Button(chamberCamera.Unfocus) { text = "Bỏ khóa" };
        panel.Add(close);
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
        title.text = view.DisplayName;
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

    Label AddText(string text, int size)
    {
        var label = new Label(text);
        label.style.color = Color.white;
        label.style.fontSize = size;
        label.style.whiteSpace = WhiteSpace.Normal;
        panel.Add(label);
        return label;
    }
}
