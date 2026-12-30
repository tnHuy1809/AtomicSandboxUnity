using UnityEngine.UIElements;

/// Chỉ cho nhập văn bản sau khi nhấp đúp vào ô nhập.
public static class DoubleClickInput
{
    static TextField active;
    public static bool IsEditing => active != null;

    public static void Install(VisualElement root)
    {
        root.RegisterCallback<PointerDownEvent>(e =>
        {
            if (active != null && !ContainsTarget(active, e.target as VisualElement))
                EndEditing();
        }, TrickleDown.TrickleDown);
        root.RegisterCallback<DetachFromPanelEvent>(_ =>
        {
            if (active != null && root.Contains(active)) EndEditing();
        });
    }

    public static void Configure(TextField field)
    {
        field.isReadOnly = true;
        field.RegisterCallback<PointerDownEvent>(e =>
        {
            if (e.button != 0 || active == field) return;
            if (e.clickCount >= 2)
            {
                EndEditing();
                active = field;
                field.isReadOnly = false;
                field.Focus();
            }
            // Giữ lần nhấp đầu khỏi chuyển focus vào ô nhập.
            e.StopImmediatePropagation();
        }, TrickleDown.TrickleDown);
        field.RegisterCallback<FocusOutEvent>(e =>
        {
            if (active == field && !ContainsTarget(field, e.relatedTarget as VisualElement))
            {
                active = null;
                field.isReadOnly = true;
            }
        });
        field.RegisterCallback<KeyDownEvent>(e =>
        {
            if (active != field) return;
            if (e.keyCode == UnityEngine.KeyCode.Escape || e.keyCode == UnityEngine.KeyCode.Return ||
                e.keyCode == UnityEngine.KeyCode.KeypadEnter)
            {
                EndEditing();
                e.StopPropagation();
            }
        }, TrickleDown.TrickleDown);
    }

    static bool ContainsTarget(TextField field, VisualElement target) =>
        target != null && (target == field || field.Contains(target));

    public static void EndEditing()
    {
        TextField field = active;
        if (field == null) return;
        active = null;
        field.Blur();
        field.isReadOnly = true;
    }
}
