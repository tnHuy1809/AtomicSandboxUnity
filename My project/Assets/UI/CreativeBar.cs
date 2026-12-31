using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class CreativeBar : MonoBehaviour
{
    [SerializeField] private StyleSheet style;

    /// Camera / công cụ khác kiểm tra cờ này để bỏ qua chuột khi đang ở trên thanh.
    public static bool PointerOver { get; private set; }
    private static VisualElement rootElement;

    public static bool IsPointerOverUI(Vector2 screenPosition)
    {
        if (rootElement?.panel == null) return PointerOver;
        screenPosition.y = Screen.height - screenPosition.y;
        Vector2 panelPosition = RuntimePanelUtils.ScreenToPanel(rootElement.panel, screenPosition);
        return rootElement.panel.Pick(panelPosition) != null;
    }

    public static void BlurFocusedInput()
    {
        rootElement?.focusController?.focusedElement?.Blur();
    }

    [System.Serializable]
    private class ParticleInfo { public string id; public string label; public string image; public string family; }

    [System.Serializable]
    private class ParticleList { public ParticleInfo[] particles; }

    private const float MinHeight = 180f, DefaultHeight = 220f;
    private const float ClosedHeight = 36f;
    private float height = DefaultHeight;
    private VisualElement bar;
    private VisualElement tabRow, fill;
    private ScrollView cards;
    private Label count;
    private TextField searchField;
    private string activeTab = "Particles";
    private string searchQuery = string.Empty;
    private readonly List<VisualElement> particleCards = new();
    private readonly List<VisualElement> atomCards = new();
    private readonly List<VisualElement> cationCards = new();
    private readonly List<VisualElement> anionCards = new();

    public float Height => bar != null && bar.ClassListContains("bar--closed")
        ? ClosedHeight
        : height;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        DoubleClickInput.Install(root);
        root.Clear();
        root.styleSheets.Add(style);
        root.pickingMode = PickingMode.Ignore;
        rootElement = root;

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

        var search = Add(header, "search");
        AddText(search, "⌕", "search-icon");
        searchField = new TextField { name = "bar-search" };
        DoubleClickInput.Configure(searchField);
        searchField.AddToClassList("search-field");
        search.Add(searchField);
        searchField.RegisterValueChangedCallback(e =>
        {
            searchQuery = e.newValue.Trim();
            RefreshCards();
        });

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

        LoadParticles();
        LoadAtoms();
        LoadSpecies(false, cationCards);
        LoadSpecies(true, anionCards);
        LoadMolecules();

        foreach (var tab in new[] { "Particles", "Atom", "Cation", "Anion", "Molecule", "Saved" })
        {
            var button = new Button { text = tab, name = tab };
            button.AddToClassList("tab");
            button.clicked += () => Show(tab);
            tabRow.Add(button);
        }
        Show("Particles");
    }

    private void OnDisable()
    {
        PointerOver = false;
        rootElement = null;
    }

    private void LoadParticles()
    {
        particleCards.Clear();

        // Assets/Resources/particles.json (không ghi đuôi khi Load)
        var file = Resources.Load<TextAsset>("particles");
        if (file == null) { Debug.LogError("Thiếu Resources/particles.json"); return; }

        var data = JsonUtility.FromJson<ParticleList>(file.text);
        if (data?.particles == null) { Debug.LogError("particles.json thiếu mảng particles"); return; }

        foreach (var p in data.particles)
        {
            if (p.family == "atom") continue;
            particleCards.Add(CreateCard(new VisualElement { name = p.id + "-slot" }, p.label, p.image));
        }
    }

    readonly List<VisualElement> moleculeCards = new();

    private void LoadMolecules()
    {
        moleculeCards.Clear();
        foreach (var molecule in MoleculeCatalog.All())
        {
            var card = CreateCard(new VisualElement { name = "mol~" + molecule.id + "-slot" },
                molecule.formula, null);
            var icon = card.Q<VisualElement>(className: "icon");
            if (icon != null) AddText(icon, molecule.formula, "title");
            moleculeCards.Add(card);
        }
    }

    private void LoadAtoms()
    {
        atomCards.Clear();
        foreach (var atom in AtomCatalog.All())
        {
            string avatarPath = string.IsNullOrWhiteSpace(atom.image)
                ? $"avt/{atom.protons} · {atom.id}"
                : atom.image;

            atomCards.Add(CreateCard(
                new VisualElement { name = atom.id + "-slot" },
                atom.id,
                avatarPath));
        }
    }

    private void Show(string tab)
    {
        activeTab = tab;
        foreach (var t in tabRow.Children())
            t.EnableInClassList("tab--active", t.name == tab);

        RefreshCards();
    }

    private void LoadSpecies(bool anions, List<VisualElement> destination)
    {
        destination.Clear();
        foreach (var species in IonSpeciesCatalog.All(anions))
        {
            var atom = AtomCatalog.Find(species.atomId);
            if (atom == null) continue;
            string image = string.IsNullOrWhiteSpace(atom.image)
                ? $"avt/{atom.protons} · {atom.id}" : atom.image;
            var card = CreateCard(new VisualElement { name = species.CardId + "-slot" },
                species.Formula, image);
            card.tooltip = species.context == "compound"
                ? $"{species.Formula}: stable in suitable compounds; isolated state is not stable."
                : $"{species.Formula} · {atom.id}";
            destination.Add(card);
        }
    }

    private void RefreshCards()
    {
        cards.Clear();
        cards.scrollOffset = Vector2.zero;

        List<VisualElement> source = activeTab == "Particles" ? particleCards
            : activeTab == "Atom" ? atomCards
            : activeTab == "Cation" ? cationCards
            : activeTab == "Anion" ? anionCards
            : activeTab == "Molecule" ? moleculeCards : null;
        if (source == null)
        {
            count.text = "EMPTY";
            return;
        }

        int shown = 0;
        foreach (var card in source)
        {
            string title = card.Q<Label>(className: "title")?.text ?? card.name;
            if (!string.IsNullOrEmpty(searchQuery)
                && title.IndexOf(searchQuery, StringComparison.OrdinalIgnoreCase) < 0
                && card.name.IndexOf(searchQuery, StringComparison.OrdinalIgnoreCase) < 0)
                continue;

            cards.Add(card);
            shown++;
        }

        string category = activeTab == "Particles" ? "PARTICLES" : activeTab.ToUpperInvariant() + "S";
        count.text = shown == 0 ? "EMPTY" : $"{shown:00} {category}";
    }

    private static VisualElement CreateCard(VisualElement card, string title, string imageName)
    {
        card.AddToClassList("card");

        var icon = Add(card, "icon");
        // Ảnh đặt trong Assets/Resources, không ghi đuôi file
        var texture = string.IsNullOrEmpty(imageName) ? null : Resources.Load<Texture2D>(imageName);
        if (texture != null)
        {
            var image = new Image { image = texture, scaleMode = ScaleMode.ScaleToFit };
            image.AddToClassList("element-image");
            icon.Add(image);
        }
        else if (!string.IsNullOrEmpty(imageName))
        {
            Debug.LogWarning($"Avatar not found at Resources/{imageName}.png");
        }

        AddText(card, title, "title");
        return card;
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
