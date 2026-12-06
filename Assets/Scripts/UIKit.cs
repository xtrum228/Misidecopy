using UnityEngine;
using UnityEngine.UI;

// Весь интерфейс строится кодом, сцену настраивать не нужно
public static class UIKit
{
    static Font font;
    public static Font Font { get { if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); return font; } }

    public static Transform MakeCanvas()
    {
        var go = new GameObject("Canvas");
        var c = go.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        var s = go.AddComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1280, 720);
        s.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        return go.transform;
    }

    public static RectTransform Panel(Transform p, string n, Color c, Vector2 amin, Vector2 amax, Vector2 omin, Vector2 omax)
    {
        var go = new GameObject(n, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(p, false);
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = amin; r.anchorMax = amax; r.offsetMin = omin; r.offsetMax = omax;
        go.GetComponent<Image>().color = c;
        return r;
    }

    public static Text Label(Transform p, string n, int size, TextAnchor a, Vector2 amin, Vector2 amax, Vector2 omin, Vector2 omax)
    {
        var go = new GameObject(n, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(p, false);
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = amin; r.anchorMax = amax; r.offsetMin = omin; r.offsetMax = omax;
        var t = go.GetComponent<Text>();
        t.font = Font; t.fontSize = size; t.alignment = a; t.color = Color.white; t.raycastTarget = false;
        return t;
    }

    public static Button Btn(Transform p, string label, Vector2 amin, Vector2 amax, Vector2 omin, Vector2 omax)
    {
        var r = Panel(p, label, new Color(0.35f, 0.2f, 0.5f, 0.92f), amin, amax, omin, omax);
        var b = r.gameObject.AddComponent<Button>();
        b.targetGraphic = r.GetComponent<Image>();
        var t = Label(r, "Text", 26, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Vector2(8, 0), new Vector2(-8, 0));
        t.text = label;
        return b;
    }
}
