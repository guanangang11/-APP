using UnityEngine;
using UnityEngine.UI;

namespace ChuanYue.App
{
    /// <summary>Builds all UI in code so every button is created with a real handler.
    /// No placeholder buttons: a button is only created if its action exists.</summary>
    public static class UiFactory
    {
        public static Canvas MakeCanvas(GameObject parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(2340, 1080); // landscape, from analysis
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<UnityEngine.EventSystems.EventSystem>();
                es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
            return canvas;
        }

        private static Font _enRegular;
        private static Font _enBold;
        private static bool _enTriedLoad;

        /// <summary>English mode uses the bundled Inter subset (Resources/Fonts,
        /// SIL OFL) so Latin glyphs and symbols such as ✓ ● → ★ render the same
        /// on every device instead of depending on OS fallback fonts. The Bold
        /// weight is a real font file, not synthesis. Any load failure falls
        /// back to the builtin Arial, so text is never left fontless.</summary>
        private static Font EnglishFont(bool bold)
        {
            if (!_enTriedLoad)
            {
                _enTriedLoad = true;
                _enRegular = Resources.Load<Font>("Fonts/font_en_regular");
                _enBold = Resources.Load<Font>("Fonts/font_en_bold");
            }
            Font f = bold ? _enBold : _enRegular;
            if (f == null) f = _enRegular;
            return f != null ? f : Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        public static Text MakeText(GameObject parent, string name, string content, int size, Color color, bool bold = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var t = go.AddComponent<Text>();
            t.text = content;
            if (Localization.IsEnglish)
            {
                // Real Bold weight file; fontStyle stays Normal so Unity does
                // not synthesise a second bold pass on top of it.
                t.font = EnglishFont(bold);
            }
            else
            {
                // Chinese mode unchanged: builtin Arial + OS CJK fallback.
                t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
                if (bold) t.fontStyle = FontStyle.Bold;
            }
            t.fontSize = size;
            t.color = color;
            t.alignment = TextAnchor.MiddleCenter;
            return t;
        }

        public static Button MakeButton(GameObject parent, string name, string label,
            Color bg, System.Action onClick, Sprite sprite = null, Sprite icon = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var img = go.AddComponent<Image>();
            if (sprite == null) sprite = HallArt.ForColor(bg);
            if (sprite != null)
            {
                // Textured button: show the sprite's own colours. Sliced keeps the
                // rounded corners crisp when the button is not the sprite's size;
                // with a zero border (import not run yet) Sliced falls back to Simple.
                img.sprite = sprite;
                img.type = Image.Type.Sliced;
                img.color = Color.white;
            }
            else
            {
                img.color = bg;
            }
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            var txt = MakeText(go, "Label", label, 28, Color.white);
            var rt = txt.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            if (icon != null)
            {
                // Small glyph at the left; the label keeps the remaining width.
                var ic = new GameObject("Icon");
                ic.transform.SetParent(go.transform, false);
                var ii = ic.AddComponent<Image>();
                ii.sprite = icon;
                ii.color = Color.white;
                var irt = ii.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0, 0.5f); irt.anchorMax = new Vector2(0, 0.5f);
                irt.anchoredPosition = new Vector2(30, 0);
                irt.sizeDelta = new Vector2(44, 44);
                rt.offsetMin = new Vector2(56, 0);
            }
            var glow = go.AddComponent<ButtonGlow>();
            glow.baseColor = sprite != null ? Color.white : bg;
            btn.onClick.AddListener(() => onClick?.Invoke());
            return btn;
        }

        public static RectTransform Place(RectTransform rt, float x, float y, float w, float h,
            float anchorX = 0.5f, float anchorY = 0.5f)
        {
            rt.anchorMin = new Vector2(anchorX, anchorY);
            rt.anchorMax = new Vector2(anchorX, anchorY);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }
    }

    /// <summary>Button glow sweep (own effect, replaces the original's glow).
    /// The pulse value is quantised to 0.01 steps and every button reads the
    /// same shared clock (Time.time), so all buttons change colour on the same
    /// frames and only when the step actually changes. Writing Image.color
    /// every frame would dirty every button's Canvas every frame and force a
    /// full canvas vertex rebuild 60 times a second; quantised, most frames
    /// write nothing at all. Pulse range (0.92 +/- 0.08) and speed are
    /// unchanged, so the breathing look is the same.</summary>
    public class ButtonGlow : MonoBehaviour
    {
        public Color baseColor = Color.white;
        private const float Step = 0.01f;
        private Image _img;
        private Color _applied;
        private bool _hasApplied;

        void Awake() { _img = GetComponent<Image>(); }
        void Update()
        {
            if (_img == null) return;
            float pulse = 0.92f + 0.08f * Mathf.Sin(Time.time * 2.0f);
            pulse = Mathf.Round(pulse / Step) * Step;
            Color c = baseColor * pulse;
            if (_hasApplied && c == _applied) return;
            _img.color = c;
            _applied = c;
            _hasApplied = true;
        }
    }
}
