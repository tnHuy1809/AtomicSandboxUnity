using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class EnergyChart : VisualElement
{
    const int Max = 200;
    static readonly string[] Names = { "Kinetic", "Potential", "Photon", "Total" };
    static readonly Color[] Colors =
        { new(1f, 0.45f, 0.35f), new(0.35f, 0.65f, 1f), new(1f, 0.9f, 0.3f), Color.white };

    readonly List<float[]> samples = new();
    readonly Label[] legend = new Label[4];
    readonly Label range = new();
    readonly VisualElement plot = new();

    float min, max = 1f;

    public EnergyChart()
    {
        plot.style.height = 120;
        plot.style.backgroundColor = new Color(0f, 0f, 0f, 0.4f);
        plot.generateVisualContent += Draw;
        Add(plot);

        range.style.fontSize = 9;
        range.style.color = Color.gray;
        Add(range);

        for (int i = 0; i < 4; i++)
        {
            legend[i] = new Label(Names[i]);
            legend[i].style.fontSize = 10;
            legend[i].style.color = Colors[i];
            Add(legend[i]);
        }
    }

    public void Push(float kinetic, float potential, float photon)
    {
        var s = new[] { kinetic, potential, photon, kinetic + potential + photon };
        samples.Add(s);
        if (samples.Count > Max) samples.RemoveAt(0);
        for (int i = 0; i < 4; i++) legend[i].text = $"{Names[i]}: {s[i]:0.00} eV";

        min = 0f; max = 1f;
        foreach (var sample in samples)
            foreach (var value in sample) { min = Mathf.Min(min, value); max = Mathf.Max(max, value); }
        range.text = $"{min:0.#} → {max:0.#} eV";

        plot.MarkDirtyRepaint();
    }

    public void Clear() // ẩn VisualElement.Clear một cách cố ý
    {
        samples.Clear();
        plot.MarkDirtyRepaint();
    }

    void Draw(MeshGenerationContext context)
    {
        if (samples.Count < 2) return;

        Rect rect = plot.contentRect;
        float Y(float value) => rect.height - (value - min) / (max - min) * rect.height;
        var pen = context.painter2D;

        void Line(Color color, float width, System.Func<int, float> value)
        {
            pen.strokeColor = color;
            pen.lineWidth = width;
            pen.BeginPath();
            pen.MoveTo(new Vector2(0, Y(value(0))));
            for (int i = 1; i < samples.Count; i++)
                pen.LineTo(new Vector2(rect.width * i / (Max - 1f), Y(value(i))));
            pen.Stroke();
        }

        Line(Color.gray, 0.5f, _ => 0f); // trục 0
        for (int k = 0; k < 4; k++) Line(Colors[k], 1.5f, i => samples[i][k]);
    }
}