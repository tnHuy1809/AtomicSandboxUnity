using Automica.View;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[DefaultExecutionOrder(200)] // chạy sau camera để nhãn không bị trễ
public class ParticleSelector : MonoBehaviour
{
    [SerializeField] UIDocument document;          // UIDocument của CreativeBar
    [SerializeField] ParticleDragDrop particles;
    [SerializeField] ChamberCamera chamberCamera;
    [SerializeField] float pickRadius = 14f;       // pixel
    [SerializeField] float doubleClickTime = 0.3f; // giây

    VisualElement root;
    Label hoverLabel, selectedLabel;
    VisualElement focusRing;
    ParticleView selected, lastClicked;
    float lastClickTime;
    Vector2 pointerDownPosition;
    bool pointerCanSelect;
    
    ParticleView pressed;
    bool dragging;
    Plane dragPlane;
    Vector3 grabOffset;

    [SerializeField] float clickDragThreshold = 6f;

    void Start() // sau khi CreativeBar đã dựng UI
    {
        if (!document || !particles || !chamberCamera)
        {
            Debug.LogError("ParticleSelector cần UIDocument, ParticleDragDrop và ChamberCamera.", this);
            enabled = false;
            return;
        }

        root = document.rootVisualElement;
        CreateFocusRing();
        hoverLabel = CreateLabel();
        selectedLabel = CreateLabel();
    }

    void LateUpdate()
    {
        if (root == null || particles == null || chamberCamera == null) return;

        var mouse = Mouse.current;
        Camera cam = Camera.main;
        if (mouse == null || cam == null) return;

        bool overUI = CreativeBar.PointerOver || ParametersPanel.PointerOver
            || ParticleInspector.PointerOver;
        ParticleView hovered = overUI ? null : Pick(cam, mouse.position.ReadValue());

        Vector2 pointer = mouse.position.ReadValue();

        if (mouse.leftButton.wasPressedThisFrame)
        {
            pointerDownPosition = pointer;
            pointerCanSelect = !overUI;
            pressed = overUI ? null : Pick(cam, pointer);
            dragging = false;

            if (pressed)
            {
                // mặt phẳng kéo đi qua hạt, song song màn hình
                dragPlane = new Plane(-cam.transform.forward, pressed.transform.position);
                Ray ray = cam.ScreenPointToRay(pointer);
                if (dragPlane.Raycast(ray, out float d))
                    grabOffset = pressed.transform.position - ray.GetPoint(d);
            }
        }

        if (mouse.leftButton.isPressed && pressed && pressed.transform != chamberCamera.Target)
        {
            if (!dragging && Vector2.Distance(pointerDownPosition, pointer) > clickDragThreshold)
            {
                dragging = true;
                selected = pressed;
            }
            if (dragging)
            {
                Ray ray = cam.ScreenPointToRay(pointer);
                if (dragPlane.Raycast(ray, out float d))
                    particles.Move(pressed, ray.GetPoint(d) + grabOffset);
            }
        }

        if (mouse.leftButton.wasReleasedThisFrame)
        {
            bool isClick = !dragging
                && Vector2.Distance(pointerDownPosition, pointer) <= clickDragThreshold;
            if (pointerCanSelect && isClick && !overUI)
                Click(Pick(cam, pointer));
            pointerCanSelect = false;
            pressed = null;
            dragging = false;
        }

        var keys = Keyboard.current;
        if (keys != null && keys.deleteKey.wasPressedThisFrame
            && !ParametersPanel.Typing && selected)
        {
            particles.Remove(selected);
            selected = lastClicked = pressed = null;
        }

        Place(selectedLabel, selected, cam);
        Place(hoverLabel, hovered != selected ? hovered : null, cam);
        PlaceFocusRing(chamberCamera.Target?.GetComponent<ParticleView>(), cam);
    }

    void Click(ParticleView view)
    {
        selected = view;
        bool isDouble = view != null && view == lastClicked
            && Time.unscaledTime - lastClickTime <= doubleClickTime;
        if (isDouble) chamberCamera.FocusOn(view.transform);

        lastClicked = isDouble ? null : view;
        lastClickTime = Time.unscaledTime;
    }

    // Chọn hạt gần con trỏ nhất trên màn hình, không cần collider
    ParticleView Pick(Camera cam, Vector2 pointer)
    {
        if (particles == null) return null;

        ParticleView best = null;
        float bestDistance = pickRadius;
        foreach (var view in particles.Views)
        {
            Vector3 screen = cam.WorldToScreenPoint(view.transform.position);
            if (screen.z <= 0f) continue;
            float distance = Vector2.Distance(pointer, screen);
            if (distance <= bestDistance) { best = view; bestDistance = distance; }
        }
        return best;
    }

    void Place(Label label, ParticleView view, Camera cam)
    {
        bool visible = view != null
            && cam.WorldToViewportPoint(view.transform.position).z > 0f;
        label.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        if (!visible) return;

        Vector2 p = RuntimePanelUtils.CameraTransformWorldToPanel(
            root.panel, view.transform.position, cam);
        p = root.WorldToLocal(p);
        label.text = view.DisplayName;
        label.style.left = p.x + 12f;
        label.style.top = p.y - 9f;
    }

    Label CreateLabel()
    {
        var label = new Label { pickingMode = PickingMode.Ignore };
        label.style.position = Position.Absolute;
        label.style.color = Color.white;
        label.style.fontSize = 11;
        label.style.backgroundColor = new Color(0f, 0f, 0f, 0.7f);
        label.style.paddingLeft = label.style.paddingRight = 5;
        label.style.display = DisplayStyle.None;
        root.Add(label);
        return label;
    }

    void CreateFocusRing()
    {
        focusRing = new VisualElement { pickingMode = PickingMode.Ignore };
        focusRing.style.position = Position.Absolute;
        focusRing.style.width = 36f;
        focusRing.style.height = 36f;
        focusRing.style.borderTopWidth = 1f;
        focusRing.style.borderRightWidth = 1f;
        focusRing.style.borderBottomWidth = 1f;
        focusRing.style.borderLeftWidth = 1f;
        focusRing.style.borderTopColor = Color.white;
        focusRing.style.borderRightColor = Color.white;
        focusRing.style.borderBottomColor = Color.white;
        focusRing.style.borderLeftColor = Color.white;
        focusRing.style.borderTopLeftRadius = 18f;
        focusRing.style.borderTopRightRadius = 18f;
        focusRing.style.borderBottomRightRadius = 18f;
        focusRing.style.borderBottomLeftRadius = 18f;
        focusRing.style.display = DisplayStyle.None;
        root.Add(focusRing);
    }

    void PlaceFocusRing(ParticleView view, Camera cam)
    {
        bool visible = view != null
            && cam.WorldToViewportPoint(view.transform.position).z > 0f;
        focusRing.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        if (!visible) return;

        Vector2 p = RuntimePanelUtils.CameraTransformWorldToPanel(
            root.panel, view.transform.position, cam);
        p = root.WorldToLocal(p);
        focusRing.style.left = p.x - 18f;
        focusRing.style.top = p.y - 18f;
    }
}
