using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AtomColorEntry
{
    public string id;
    public string hex;
}

[Serializable]
public class AtomColorFile
{
    public AtomColorEntry[] colors;
}

public static class AtomColorCatalog
{
    static Dictionary<string, Color> colors;

    public static Color Get(string elementId)
    {
        Load();

        if (colors.TryGetValue(elementId, out Color color))
            return color;

        Debug.LogWarning($"No color mapping found for atom '{elementId}'. Using fallback color.");
        return new Color(0.2f, 0.75f, 1f);
    }

    static void Load()
    {
        if (colors != null) return;

        colors = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase);
        TextAsset file = Resources.Load<TextAsset>("color");
        if (file == null)
        {
            Debug.LogError("Missing Resources/color.json.");
            return;
        }

        AtomColorFile data = JsonUtility.FromJson<AtomColorFile>(file.text);
        if (data?.colors == null) return;

        foreach (AtomColorEntry entry in data.colors)
        {
            if (string.IsNullOrWhiteSpace(entry.id) ||
                !ColorUtility.TryParseHtmlString(entry.hex, out Color parsed))
            {
                Debug.LogWarning($"Invalid atom color mapping for '{entry.id}'.");
                continue;
            }

            colors[entry.id] = parsed;
        }
    }
}