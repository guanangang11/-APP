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

        public static Text MakeText(GameObject parent, string name, string content, int size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var t = go.AddComponent<Text>();
            t.text = content;
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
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

    /// <summary>Button glow sweep (own effect, replaces the original's glow).</summary>
    public class ButtonGlow : MonoBehaviour
    {
        public Color baseColor = Color.white;
        private Image _img;
        private float _t;
        void Awake() { _img = GetComponent<Image>(); }
        void Update()
        {
            if (_img == null) return;
            _t += Time.deltaTime;
            float pulse = 0.92f + 0.08f * Mathf.Sin(_t * 2.0f);
            _img.color = baseColor * pulse;
        }
    }
}
