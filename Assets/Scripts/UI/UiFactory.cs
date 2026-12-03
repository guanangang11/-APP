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
            Color bg, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var img = go.AddComponent<Image>();
            img.color = bg;
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            var txt = MakeText(go, "Label", label, 28, Color.white);
            var rt = txt.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var glow = go.AddComponent<ButtonGlow>();
            glow.baseColor = bg;
            btn.onClick.AddListener(onClick);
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
