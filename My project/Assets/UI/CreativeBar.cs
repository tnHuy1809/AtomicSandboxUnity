using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class CreativeBar : MonoBehaviour
{
    [SerializeField] private StyleSheet style;

    /// Phần tạo hạt sẽ đăng ký vào sự kiện này sau.
    public event System.Action ElectronClicked;

    /// Camera / công cụ khác kiểm tra cờ này để bỏ qua chuột khi đang ở trên thanh.
    public static bool PointerOver { get; private set; }

    // Placeholder UI only. Replace this entry with real element data later.
    private static readonly (string name, string imageName)[] Elements =
    {
        ("Element 1", "element1"),
    };

    // No particle data is available yet, so the Particles tab stays empty.
    private static readonly (string name, string imageName)[] Particles =
        System.Array.Empty<(string name, string imageName)>();

    private const float MinHeight = 180f, DefaultHeight = 220f;
    private const float ClosedHeight = 36f;
    private float height = DefaultHeight;
    private VisualElement bar;
    private VisualElement tabRow, fill;
    private ScrollView cards;
    private Label count;

    public float Height => bar != null && bar.ClassListContains("bar--closed")
        ? ClosedHeight
        : height;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        root.Clear();
        root.styleSheets.Add(style);
        root.pickingMode = PickingMode.Ignore;

        bar = Add(root, "bar");
        bar.RegisterCallback<PointerEnterEvent>(_ => PointerOver = true);
        bar.RegisterCallback<PointerLeaveEvent>(_ => PointerOver = false);

        var grip = Add(bar, "grip");
        Add(grip, "grip-line");
        var header = Add(bar, "header");
        tabRow = Add(header, "tabs");
        Add(header, "spacer");
        count = AddText(header, "", "count");
        var mode = Add(header, "mode");
        Add(mode, "dot");
        AddText(mode, "SANDBOX MODE", "mode-text");

        var close = new Button { text = "▼" };
        close.AddToClassList("toggle");
        header.Add(close);

        var open = new Button { text = "▲  Element Bar" };
        open.AddToClassList("open");
        bar.Add(open);
        close.clicked += () => bar.AddToClassList("bar--closed");
        open.clicked += () => bar.RemoveFromClassList("bar--closed");

        // Cao tối đa = 1/3 chiều cao màn hình
        void Resize(float wanted)
        {
            float max = root.layout.height / 3f;
            if (!(max > 0f)) return;
            height = Mathf.Clamp(wanted, Mathf.Min(MinHeight, max), max);
            bar.style.height = bar.ClassListContains("bar--closed")
                ? ClosedHeight : height;
        }
        root.RegisterCallback<GeometryChangedEvent>(_ => Resize(height));
        close.clicked += () => Resize(height);
        open.clicked += () => Resize(height);

        grip.RegisterCallback<PointerDownEvent>(e =>
        {
            grip.CapturePointer(e.pointerId);
            e.StopPropagation();
        });
        grip.RegisterCallback<PointerMoveEvent>(e =>
        {
            if (grip.HasPointerCapture(e.pointerId))
                Resize(root.layout.height - root.WorldToLocal(e.position).y);
        });
        grip.RegisterCallback<PointerUpEvent>(e => grip.ReleasePointer(e.pointerId));

        var panel = Add(bar, "panel");
        cards = new ScrollView(ScrollViewMode.Horizontal)
        {
            horizontalScrollerVisibility = ScrollerVisibility.Hidden,
            verticalScrollerVisibility = ScrollerVisibility.Hidden
        };
        cards.AddToClassList("cards");
        panel.Add(cards);

        var footer = Add(panel, "footer");
        var track = Add(footer, "track");
        fill = Add(track, "fill");
        AddText(footer, "↔ SCROLL", "hint");

        cards.horizontalScroller.valueChanged += _ => UpdateFill();
        cards.contentContainer.RegisterCallback<GeometryChangedEvent>(_ => UpdateFill());
        cards.RegisterCallback<WheelEvent>(e =>
        {
            cards.scrollOffset += new Vector2(e.delta.y * 40f, 0f);
            e.StopPropagation();
        });

        foreach (var tab in new[] { "Particles", "Atom", "Molecule", "Saved" })
        {
            var button = new Button { text = tab, name = tab };
            button.AddToClassList("tab");
            button.clicked += () => Show(tab);
            tabRow.Add(button);
        }
        Show("Particles");
    }

    private void OnDisable() => PointerOver = false;

    private void Show(string tab)
    {
        foreach (var t in tabRow.Children())
            t.EnableInClassList("tab--active", t.name == tab);

        cards.Clear();
        cards.scrollOffset = Vector2.zero;

        if (tab == "Particles")
        {
            foreach (var particle in Particles)
                AddImageCard(particle.name, particle.imageName, null);
            count.text = Particles.Length == 0
                ? "EMPTY"
                : $"{Particles.Length:00} PARTICLES";
        }
        else if (tab == "Atom")
        {
            foreach (var element in Elements)
                AddImageCard(element.name, element.imageName, null);
            count.text = Elements.Length == 0
                ? "EMPTY"
                : $"{Elements.Length:00} ELEMENTS";
        }
        else count.text = "EMPTY";
    }

    private void AddImageCard(string title, string imageName, System.Action onClick)
    {
        var card = new Button();
        card.AddToClassList("card");
        if (onClick != null) card.clicked += onClick;

        var icon = Add(card, "icon");
        // Put the file at Assets/Resources/element1.png (without the extension here).
        var image = Resources.Load<Texture2D>(imageName);
        if (image != null)
        {
            var imageView = new Image
            {
                image = image,
                scaleMode = ScaleMode.ScaleToFit
            };
            imageView.AddToClassList("element-image");
            icon.Add(imageView);
        }

        AddText(card, title, "title");
        cards.Add(card);
    }

    private void UpdateFill()
    {
        float view = cards.contentViewport.layout.width;
        float content = cards.contentContainer.layout.width;
        if (!(view > 0f) || !(content > 0f)) return;

        float size = Mathf.Clamp01(view / content);
        float max = Mathf.Max(0f, content - view);
        float pos = max > 0f ? Mathf.Clamp01(cards.scrollOffset.x / max) : 0f;
        fill.style.width = Length.Percent(size * 100f);
        fill.style.left = Length.Percent(pos * (1f - size) * 100f);
    }

    private static VisualElement Add(VisualElement parent, string cls)
    {
        var e = new VisualElement();
        e.AddToClassList(cls);
        parent.Add(e);
        return e;
    }

    private static Label AddText(VisualElement parent, string text, string cls)
    {
        var l = new Label(text);
        l.AddToClassList(cls);
        parent.Add(l);
        return l;
    }
}
