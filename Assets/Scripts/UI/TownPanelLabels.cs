using TMPro;
using UnityEngine;

// Writes the town name, year and section titles onto the blue banners of the Town Panel background.
// Labels are created the first time the panel opens, so nothing needs to be set up in the scene.
public static class TownPanelLabels
{
    private const string RootName = "BannerLabels";

    // centre x, centre y (pixels from the top-left of a 1920x1080 screen), width, font size, text
    private static readonly (float x, float y, float w, float size, string text)[] Headers =
    {
        (545f, 112f, 270f, 30f, "Buildings"),
        (1520f, 112f, 270f, 30f, "Colony Land"),
        (205f, 676f, 190f, 28f, "Port"),
        (1025f, 677f, 150f, 28f, "Info"),
        (1495f, 677f, 270f, 28f, "Outside Colony"),
        (200f, 898f, 190f, 28f, "Warehouse"),
    };

    private static readonly Color Ink = new Color(1f, 0.9f, 0.62f);

    public static void Refresh(GameObject townPanel, TMP_FontAsset font, Town town, int year)
    {
        if (townPanel == null)
            return;

        Transform root = townPanel.transform.Find(RootName);
        if (root == null)
            root = Build(townPanel.transform, font);

        root.Find("TownName").GetComponent<TMP_Text>().text = town != null ? town.TownName : "";
        root.Find("Year").GetComponent<TMP_Text>().text = $"Year {year}";
    }

    private static Transform Build(Transform townPanel, TMP_FontAsset font)
    {
        GameObject rootObj = new GameObject(RootName, typeof(RectTransform));
        RectTransform root = rootObj.GetComponent<RectTransform>();
        root.SetParent(townPanel, false);
        root.anchorMin = Vector2.zero;
        root.anchorMax = Vector2.one;
        root.offsetMin = Vector2.zero;
        root.offsetMax = Vector2.zero;
        root.SetSiblingIndex(0); // just above the background, under every panel and popup

        MakeLabel(root, "TownName", 332f, 43f, 310f, 32f, "", font);
        MakeLabel(root, "Year", 688f, 43f, 290f, 30f, "", font);
        foreach (var h in Headers)
            MakeLabel(root, h.text, h.x, h.y, h.w, h.size, h.text, font);

        return root;
    }

    private static void MakeLabel(Transform parent, string name, float x, float y, float w, float size, string text, TMP_FontAsset font)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x - 960f, 540f - y);
        rt.sizeDelta = new Vector2(w, 50f);

        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        if (font != null)
            tmp.font = font;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 14f;
        tmp.fontSizeMax = size;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Ink;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
    }
}
