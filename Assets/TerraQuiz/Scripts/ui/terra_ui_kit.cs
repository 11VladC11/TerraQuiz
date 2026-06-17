using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

// Atlas-themed UI toolkit. Pure code, zero editor assets:
//  - warm "parchment / map" palette
//  - procedurally generated rounded sprites (9-sliced)
//  - a TextMeshPro (SDF) font built at runtime from a system serif -> razor-sharp + diacritics
//  - shared Canvas resolution + one-time wipe of the old legacy UI
//  - tiny build helpers used by ui_manager / hud_manager / selector_teritoriu
public static class terra_ui_kit
{
    // ---- palette (warm atlas / parchment) ----
    public static readonly Color parchment   = new Color(0.94f, 0.89f, 0.78f, 1f);
    public static readonly Color parchment_2 = new Color(0.89f, 0.82f, 0.67f, 1f);
    public static readonly Color sepia        = new Color(0.40f, 0.29f, 0.18f, 1f);
    public static readonly Color sepia_soft   = new Color(0.58f, 0.45f, 0.30f, 1f);
    public static readonly Color ink          = new Color(0.20f, 0.14f, 0.08f, 1f);
    public static readonly Color gold         = new Color(0.78f, 0.59f, 0.20f, 1f);
    public static readonly Color verde        = new Color(0.29f, 0.52f, 0.26f, 1f);
    public static readonly Color amber        = new Color(0.86f, 0.61f, 0.16f, 1f);
    public static readonly Color rosu         = new Color(0.66f, 0.21f, 0.17f, 1f);
    public static readonly Color dim          = new Color(0.05f, 0.04f, 0.03f, 0.55f);

    // ---- TextMeshPro font, built at runtime from an installed system serif (SDF -> crisp at any scale) ----
    static TMP_FontAsset _font;
    public static TMP_FontAsset font
    {
        get
        {
            if (_font != null) return _font;

            string[] prefer = { "Georgia", "Cambria", "Constantia", "Palatino Linotype", "Book Antiqua", "Times New Roman", "Segoe UI", "Tahoma", "Arial" };
            HashSet<string> installed = new HashSet<string>(Font.GetOSInstalledFontNames());
            foreach (string name in prefer)
            {
                if (!installed.Contains(name)) continue;
                _font = TMP_FontAsset.CreateFontAsset(name, "Regular", 90);
                if (_font != null) break;
            }
            if (_font == null && TMP_Settings.defaultFontAsset != null) _font = TMP_Settings.defaultFontAsset;
            return _font;
        }
    }

    static TextAlignmentOptions Map(TextAnchor a)
    {
        switch (a)
        {
            case TextAnchor.MiddleLeft: return TextAlignmentOptions.Left;
            case TextAnchor.MiddleRight: return TextAlignmentOptions.Right;
            case TextAnchor.UpperCenter: return TextAlignmentOptions.Top;
            case TextAnchor.UpperLeft: return TextAlignmentOptions.TopLeft;
            case TextAnchor.LowerCenter: return TextAlignmentOptions.Bottom;
            default: return TextAlignmentOptions.Center;
        }
    }

    // ---- procedural rounded sprite (a circle 9-sliced -> scalable rounded rectangle) ----
    static readonly Dictionary<int, Sprite> _round = new Dictionary<int, Sprite>();
    public static Sprite Rounded(int radius = 26)
    {
        if (_round.TryGetValue(radius, out Sprite cached) && cached != null) return cached;

        int size = radius * 2;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x + 0.5f - radius;
                float dy = y + 0.5f - radius;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(radius - d + 0.5f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();

        Sprite s = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f),
            100f, 0, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
        _round[radius] = s;
        return s;
    }

    // ---- shared canvas root (reuses the scene Canvas, wipes the old ugly UI on each acquisition) ----
    public static Canvas canvas;
    public static RectTransform Root()
    {
        if (canvas == null)
        {
            canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject go = new GameObject("canvas_terra");
                canvas = go.AddComponent<Canvas>();
            }

            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            if (canvas.GetComponent<GraphicRaycaster>() == null) canvas.gameObject.AddComponent<GraphicRaycaster>();

            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler == null) scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvas.sortingOrder = 50;

            Transform rt = canvas.transform;
            for (int i = rt.childCount - 1; i >= 0; i--)
            {
                Transform ch = rt.GetChild(i);
                ch.SetParent(null, false);
                Object.Destroy(ch.gameObject);
            }

            if (Object.FindObjectOfType<EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                Object.DontDestroyOnLoad(es);
            }
        }
        return (RectTransform)canvas.transform;
    }

    // ---- tiny build helpers ----
    public static RectTransform Rect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        return rt;
    }

    public static void Stretch(RectTransform rt, float margin = 0f)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(margin, margin);
        rt.offsetMax = new Vector2(-margin, -margin);
    }

    public static RectTransform Center(string name, Transform parent, float w, float h, float x = 0f, float y = 0f)
    {
        RectTransform rt = Rect(name, parent);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, y);
        return rt;
    }

    public static RectTransform Anchored(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        RectTransform rt = Rect(name, parent);
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;
        return rt;
    }

    public static Image Img(RectTransform rt, Color c, bool rounded = true)
    {
        Image im = rt.gameObject.AddComponent<Image>();
        im.color = c;
        if (rounded)
        {
            im.sprite = Rounded();
            im.type = Image.Type.Sliced;
            im.pixelsPerUnitMultiplier = 1f;
        }
        return im;
    }

    // A rounded card: sepia "frame" backing with an inset parchment face. Returns the inset face.
    public static RectTransform Card(string name, Transform parent, float w, float h, float x, float y, Color face, float frame = 6f)
    {
        RectTransform outer = Center(name, parent, w, h, x, y);
        Img(outer, sepia);
        RectTransform inner = Rect(name + "_face", outer);
        Stretch(inner, frame);
        Img(inner, face);
        return inner;
    }

    public static TMP_Text Label(RectTransform rt, string s, int size, Color c, TextAnchor anchor = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Normal, bool bestFit = false)
    {
        TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        if (font != null) t.font = font;
        t.text = s;
        t.fontSize = size;
        t.color = c;
        t.alignment = Map(anchor);
        if (style == FontStyle.Bold) t.fontStyle = FontStyles.Bold;
        t.richText = true;
        t.raycastTarget = false;
        if (bestFit)
        {
            t.enableAutoSizing = true;
            t.fontSizeMin = 14;
            t.fontSizeMax = size;
        }
        return t;
    }

    // Label placed on a stretched CHILD of an image-bearing rect (Image + a graphic cannot share a GameObject cleanly).
    public static TMP_Text LabelOver(RectTransform parent, string s, int size, Color c, TextAnchor anchor = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Normal, bool bestFit = false, float margin = 12f)
    {
        RectTransform child = Rect("text", parent);
        Stretch(child, margin);
        return Label(child, s, size, c, anchor, style, bestFit);
    }

    // Timer bar color: green (full) -> amber (mid) -> red (low).
    public static Color TimerColor(float f)
    {
        if (f > 0.5f) return Color.Lerp(amber, verde, (f - 0.5f) * 2f);
        return Color.Lerp(rosu, amber, Mathf.Clamp01(f * 2f));
    }
}

// Pointer hover "pop" + click sound for buttons. Added in code; runs on unscaled time.
public class ui_hover_pop : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    public float over = 1.05f;
    float target = 1f;

    public void OnPointerEnter(PointerEventData e) { target = over; }
    public void OnPointerExit(PointerEventData e) { target = 1f; }
    public void OnPointerDown(PointerEventData e) { terra_audio.Click(); }

    void OnDisable() { transform.localScale = Vector3.one; target = 1f; }

    void Update()
    {
        Vector3 want = Vector3.one * target;
        transform.localScale = Vector3.Lerp(transform.localScale, want, Time.unscaledDeltaTime * 12f);
    }
}
