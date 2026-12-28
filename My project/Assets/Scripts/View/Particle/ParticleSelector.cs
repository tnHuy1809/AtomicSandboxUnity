using System.Collections.Generic;
using Automica.View;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[DefaultExecutionOrder(200)] // chạy sau camera để nhãn không bị trễ
public class ParticleSelector : MonoBehaviour
{
    [SerializeField] UIDocument document;          // UIDocument của CreativeBar
    [SerializeField] DragDrop particles;
    [SerializeField] ChamberCamera chamberCamera;
    [SerializeField] float pickRadius = 14f;       // pixel
    [SerializeField] float doubleClickTime = 0.3f; // giây
    [SerializeField] float clickDragThreshold = 6f;

    readonly List<ParticleView> selection = new();
    readonly List<Label> labels = new();
    readonly List<(ParticleView view, Vector3 position)> dragOrigins = new();

    VisualElement root, focusRing;
    ParticleView lastClicked, pressed;
    float lastClickTime;
    Vector2 pointerDownPosition;
    bool pointerCanSelect, dragging;
    Plane dragPlane;
    Vector3 grabOffset;
    Vector3 dragStartPosition;

    /// Hạt được chọn gần nhất, null nếu không chọn hạt nào.
    public ParticleView Selected => selection.Count > 0 ? selection[^1] : null;
    public static bool IsDragging { get; private set; }

    void Start() // sau khi CreativeBar đã dựng UI
    {
        if (!document || !particles || !chamberCamera)
        {
            Debug.LogError("ParticleSelector cần UIDocument, DragDrop và ChamberCamera.", this);
            enabled = false;
            return;
        }

        root = document.rootVisualElement;
        CreateFocusRing();
    }

    void LateUpdate()
    {
        var mouse = Mouse.current;
        var keys = Keyboard.current;
        Camera cam = Camera.main;
        if (root == null || mouse == null || !cam) return;

        selection.RemoveAll(v => !v); // hạt đã bị hủy

        bool overUI = CreativeBar.PointerOver || ParametersPanel.PointerOver
            || ParticleInspector.PointerOver;
        Vector2 pointer = mouse.position.ReadValue();
        ParticleView hovered = overUI ? null : Pick(cam, pointer);
        // Ctrl (hoặc Cmd trên Mac)
        bool multi = keys != null && (keys.ctrlKey.isPressed
            || keys.leftMetaKey.isPressed || keys.rightMetaKey.isPressed);

        if (keys != null && multi && keys.aKey.wasPressedThisFrame && !ParametersPanel.Typing)
            SelectAll();

        if (mouse.leftButton.wasPressedThisFrame)
        {
            pointerDownPosition = pointer;
            pointerCanSelect = !overUI;
            pressed = hovered;
            dragging = false;
            IsDragging = false;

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
                IsDragging = true;
                if (!selection.Contains(pressed)) SelectOnly(pressed);
                dragStartPosition = pressed.transform.position;
                dragOrigins.Clear();
                foreach (var view in selection)
                    if (view) dragOrigins.Add((view, view.transform.position));
            }
            if (dragging)
            {
                Ray ray = cam.ScreenPointToRay(pointer);
                if (dragPlane.Raycast(ray, out float d))
                {
                    Vector3 delta = ray.GetPoint(d) + grabOffset - dragStartPosition;
                    foreach (var (view, position) in dragOrigins)
                        if (view) particles.Move(view, position + delta);
                }
            }
        }

        if (mouse.leftButton.wasReleasedThisFrame)
        {
            bool isClick = !dragging
                && Vector2.Distance(pointerDownPosition, pointer) <= clickDragThreshold;
            if (pointerCanSelect && isClick && !overUI)
                Click(hovered, multi);
            pointerCanSelect = false;
            pressed = null;
            dragging = false;
            IsDragging = false;
            dragOrigins.Clear();
        }

        if (keys != null && !ParametersPanel.Typing
            && (keys.deleteKey.wasPressedThisFrame || keys.backspaceKey.wasPressedThisFrame))
        {
            foreach (var view in selection) particles.Remove(view);
            selection.Clear();
            lastClicked = pressed = null;
        }

        while (labels.Count < particles.Views.Count) labels.Add(CreateLabel());
        for (int i = 0; i < labels.Count; i++)
            Place(labels[i], i < particles.Views.Count ? particles.Views[i] : null, cam);
        PlaceFocusRing(chamberCamera.Target ? chamberCamera.Target.GetComponent<ParticleView>() : null, cam);
    }

    void OnDisable() => IsDragging = false;

    void SelectOnly(ParticleView view)
    {
        selection.Clear();
        if (view) selection.Add(view);
    }

    void SelectAll()
    {
        selection.Clear();
        foreach (var view in particles.Views)
            if (view) selection.Add(view);
        lastClicked = null;
    }

    void Click(ParticleView view, bool multi)
    {
        if (multi)
        {
            // Ctrl+Click: thêm hoặc bỏ chọn; bấm chỗ trống thì giữ nguyên
            if (view && !selection.Remove(view)) selection.Add(view);
            lastClicked = null;
            return;
        }

        SelectOnly(view);
        bool isDouble = view && view == lastClicked
            && Time.unscaledTime - lastClickTime <= doubleClickTime;
        if (isDouble) chamberCamera.FocusOn(view.transform);

        lastClicked = isDouble ? null : view;
        lastClickTime = Time.unscaledTime;
    }

    // Chọn hạt gần con trỏ nhất trên màn hình, không cần collider
    ParticleView Pick(Camera cam, Vector2 pointer)
    {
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
        bool visible = view && cam.WorldToViewportPoint(view.transform.position).z > 0f;
        label.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        if (!visible) return;

        Vector2 p = root.WorldToLocal(RuntimePanelUtils.CameraTransformWorldToPanel(
            root.panel, view.transform.position, cam));
        label.text = view.DisplayName;
        label.style.left = p.x + 12f;
        label.style.top = p.y - 9f;
    }

    Label CreateLabel()
    {
        var label = new Label { pickingMode = PickingMode.Ignore };
        label.style.position = Position.Absolute;
        label.style.color = Color.white;
        label.style.fontSize = 12;
        label.style.backgroundColor = new Color(0f, 0f, 0f, 0.7f);
        label.style.paddingLeft = label.style.paddingRight = 5;
        label.style.display = DisplayStyle.None;
        root.Add(label);
        return label;
    }

    void CreateFocusRing()
    {
        focusRing = new VisualElement { pickingMode = PickingMode.Ignore };
        var s = focusRing.style;
        s.position = Position.Absolute;
        s.width = s.height = 36f;
        s.borderTopWidth = s.borderRightWidth = s.borderBottomWidth = s.borderLeftWidth = 1f;
        s.borderTopColor = s.borderRightColor = s.borderBottomColor = s.borderLeftColor = Color.white;
        s.borderTopLeftRadius = s.borderTopRightRadius =
            s.borderBottomRightRadius = s.borderBottomLeftRadius = 18f;
        s.display = DisplayStyle.None;
        root.Add(focusRing);
    }

    void PlaceFocusRing(ParticleView view, Camera cam)
    {
        bool visible = view && cam.WorldToViewportPoint(view.transform.position).z > 0f;
        focusRing.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        if (!visible) return;

        Vector2 p = root.WorldToLocal(RuntimePanelUtils.CameraTransformWorldToPanel(
            root.panel, view.transform.position, cam));
        focusRing.style.left = p.x - 18f;
        focusRing.style.top = p.y - 18f;
    }
}
