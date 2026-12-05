using UnityEngine;
using UnityEngine.UI;

namespace ChuanYue.App
{
    /// <summary>New-player tutorial: a four-step basic overlay shown once
    /// the first time the player enters the hall (PlayerPrefs
    /// "cy_tutorial_done"), and replayable any time from the hall's
    /// 「新手教程」 button. Steps: 认识手牌 (TileDemo), 碰牌 (PengDemo),
    /// 胡牌 (HuDemo), 定缺 (MissingDemo), using the TutorialArt sprites.
    /// A separate six-step advanced course （明杠/暗杠/番型/七小对/看懂
    /// 结算/逛商城， the tut2_ sprites) has its own entry, ShowAdvanced,
    /// and its own done flag ("cy_tutorial_adv_done"); the basic flow
    /// never force-chains into it — the last basic step only offers a
    /// 「继续进阶」 button. Built entirely in code with UiFactory, like
    /// Panels; every button does real work (step navigation, skip,
    /// finish). Finishing or skipping sets the done flag so the
    /// auto-show never repeats.</summary>
    public class Tutorial : MonoBehaviour
    {
        public const string DoneKey = "cy_tutorial_done";
        public const string AdvDoneKey = "cy_tutorial_adv_done";

        private struct StepDef
        {
            public string Title;
            public string Body;
            public System.Func<Sprite> Demo;
        }

        private static readonly StepDef[] StepDefs =
        {
            new StepDef
            {
                Title = "认识手牌",
                Body = "这就是你的手牌。麻将的目标是把手牌凑成四组牌加一对将：三张一样的叫刻子，三张连着的叫顺子，剩下两张相同的就是将。",
                Demo = () => TutorialArt.TileDemo,
            },
            new StepDef
            {
                Title = "碰牌",
                Body = "别人打出的牌，正好和你手里的一对相同，就能碰。碰完亮出三张，成型更快；碰牌之后要立刻打出一张。",
                Demo = () => TutorialArt.PengDemo,
            },
            new StepDef
            {
                Title = "胡牌",
                Body = "四组牌加一对将，就是胡牌。血战到底里一家胡牌不停局，接着往下打，直到三家胡牌或者牌墙摸完为止。",
                Demo = () => TutorialArt.HuDemo,
            },
            new StepDef
            {
                Title = "定缺",
                Body = "开局要先定缺：从万、筒、条里选一门打缺。手里绝不能留缺门的牌，把缺门打完，才有资格胡牌。",
                Demo = () => TutorialArt.MissingDemo,
            },
        };

        private static readonly StepDef[] AdvStepDefs =
        {
            new StepDef
            {
                Title = "明杠",
                Body = "别人打出的牌，正好和你手里的三张相同，就能杠，叫明杠；自己摸到第四张，也能把碰过的牌补成杠。杠牌立刻得分，还能再摸一张补牌。",
                Demo = () => TutorialArt.GangDemo,
            },
            new StepDef
            {
                Title = "暗杠",
                Body = "四张一样的牌全在自己手里，可以暗杠：扣着放下不亮出来，对手看不到你杠了什么。暗杠得分比明杠高，杠完同样补摸一张。",
                Demo = () => TutorialArt.AngangDemo,
            },
            new StepDef
            {
                Title = "认识番型",
                Body = "胡牌的牌型越整齐，番数越高：清一色只留一门花色，碰碰胡全是三张的组合。番数翻着倍算分，封顶八番。做牌前先想好奔哪个大牌型去。",
                Demo = () => TutorialArt.FanDemo,
            },
            new StepDef
            {
                Title = "七小对",
                Body = "七小对不用凑顺子和刻子，手里七个对子就是胡牌。对子多的时候先别急着碰，留着走七小对，往往比拆开做平胡更划算。",
                Demo = () => TutorialArt.QiduiDemo,
            },
            new StepDef
            {
                Title = "看懂结算",
                Body = "一局打完看结算面板：每一笔杠分、胡分都列得清清楚楚，没听牌的查叫、留着缺门的花猪，赔付也在这里算。输赢多少豆一目了然。",
                Demo = () => TutorialArt.SettleDemo,
            },
            new StepDef
            {
                Title = "逛商城",
                Body = "豆子不够了别慌，去商城看看：豆子和钻石都能买，还有礼包可以领。在大厅点商城按钮就能进去，缺豆的时候系统也会提醒你。",
                Demo = () => TutorialArt.ShopDemo,
            },
        };

        private StepDef[] _defs = StepDefs;
        private bool _advanced;
        private int _step;
        private Text _stepCount;
        private Text _title;
        private Text _body;
        private Image _demo;
        private Button _prevBtn;
        private Button _advBtn;
        private Text _nextLabel;

        public static bool IsDone
        {
            get { return PlayerPrefs.GetInt(DoneKey, 0) == 1; }
        }

        public static bool IsAdvDone
        {
            get { return PlayerPrefs.GetInt(AdvDoneKey, 0) == 1; }
        }

        /// <summary>Auto-show entry for HallUI.Start: pops the tutorial
        /// only when the player has never finished or skipped it.</summary>
        public static void ShowIfFirstTime(GameObject parent)
        {
            if (parent == null || IsDone) return;
            Show(parent);
        }

        public static void Show(GameObject parent)
        {
            Show(parent, false);
        }

        /// <summary>Advanced-course entry: opens the tutorial overlay
        /// directly on the six advanced steps, independent of the basic
        /// flow (its completion flag is AdvDoneKey, not DoneKey).</summary>
        public static void ShowAdvanced(GameObject parent)
        {
            Show(parent, true);
        }

        private static void Show(GameObject parent, bool advanced)
        {
            if (parent == null) return;
            var root = new GameObject("Tutorial");
            root.transform.SetParent(parent.transform, false);
            var view = root.AddComponent<Tutorial>();
            view._advanced = advanced;
            view._defs = advanced ? AdvStepDefs : StepDefs;
            view.Build(root);
        }

        private void Build(GameObject root)
        {
            // Full-screen dimmer; the Image also blocks taps to the hall.
            var dim = root.AddComponent<Image>();
            dim.color = new Color(0, 0, 0, 0.5f);
            var drt = dim.GetComponent<RectTransform>();
            drt.anchorMin = Vector2.zero; drt.anchorMax = Vector2.one;
            drt.offsetMin = Vector2.zero; drt.offsetMax = Vector2.zero;

            // Step bubble on the tutorial step-panel art (ribbon tab on
            // top carries the step count). Simple type keeps the drawn
            // ribbon undistorted.
            var bubble = new GameObject("StepBubble");
            bubble.transform.SetParent(root.transform, false);
            var bi = bubble.AddComponent<Image>();
            var stepBg = TutorialArt.StepBg;
            if (stepBg != null) { bi.sprite = stepBg; bi.type = Image.Type.Simple; bi.color = Color.white; }
            else bi.color = Palette.PopupBg;
            UiFactory.Place(bi.GetComponent<RectTransform>(), 0, 30, 1150, 575);

            _stepCount = UiFactory.MakeText(bubble, "StepCount", "", 26, Palette.GoldBtn);
            UiFactory.Place(_stepCount.GetComponent<RectTransform>(), 0, 245, 220, 46);

            _title = UiFactory.MakeText(bubble, "StepTitle", "", 38, Color.white);
            UiFactory.Place(_title.GetComponent<RectTransform>(), 0, 182, 900, 58);

            // Demo picture in a fixed frame; preserveAspect fits both the
            // square tile close-up and the wide demo strips. The gold
            // highlight rect rings the frame, the guiding hand bobs at
            // its bottom-right corner.
            _demo = PlainImage(bubble, "DemoImg", null);
            _demo.preserveAspect = true;
            UiFactory.Place(_demo.GetComponent<RectTransform>(), 0, 45, 560, 250);
            var ring = PlainImage(bubble, "Highlight", TutorialArt.HighlightRect);
            if (ring != null)
            {
                UiFactory.Place(ring.GetComponent<RectTransform>(), 0, 45, 610, 300);
                ring.gameObject.AddComponent<TutorialPulse>().ScaleMode = true;
            }
            var hand = PlainImage(bubble, "Hand", TutorialArt.HandPoint);
            if (hand != null)
            {
                UiFactory.Place(hand.GetComponent<RectTransform>(), 330, -85, 130, 130);
                hand.gameObject.AddComponent<TutorialPulse>();
            }

            _body = UiFactory.MakeText(bubble, "StepBody", "", 27, Color.white);
            UiFactory.Place(_body.GetComponent<RectTransform>(), 0, -140, 980, 110);

            var skip = UiFactory.MakeButton(bubble, "BtnSkipTutorial", Localization.Get("跳过"), Palette.BlueBtn, Finish);
            UiFactory.Place(skip.GetComponent<RectTransform>(), -440, -225, 150, 60);
            _prevBtn = UiFactory.MakeButton(bubble, "BtnPrevStep", Localization.Get("上一步"), Palette.BlueBtn, PrevStep);
            UiFactory.Place(_prevBtn.GetComponent<RectTransform>(), -140, -225, 180, 60);
            var next = UiFactory.MakeButton(bubble, "BtnNextStep", Localization.Get("下一步"), Palette.GoldBtn, NextStep);
            UiFactory.Place(next.GetComponent<RectTransform>(), 250, -225, 260, 60);
            _nextLabel = next.GetComponentInChildren<Text>();
            // Only on the last basic step (ShowStep toggles visibility):
            // offers the advanced course without forcing it.
            _advBtn = UiFactory.MakeButton(bubble, "BtnGoAdvanced", Localization.Get("继续进阶"), Palette.GoldBtn, GoAdvanced);
            UiFactory.Place(_advBtn.GetComponent<RectTransform>(), 475, -225, 180, 60);
            _advBtn.gameObject.SetActive(false);

            SfxManager.PlayOpen();
            ShowStep(0);
        }

        /// <summary>Decoration image that never blocks taps. A null
        /// sprite returns null (caller skips placement), except for the
        /// demo image, which is created empty and filled per step.</summary>
        private static Image PlainImage(GameObject parent, string name, Sprite sprite)
        {
            if (sprite == null && name != "DemoImg") return null;
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = Color.white;
            img.raycastTarget = false;
            return img;
        }

        private void ShowStep(int index)
        {
            _step = Mathf.Clamp(index, 0, _defs.Length - 1);
            var def = _defs[_step];
            _stepCount.text = (_step + 1) + " / " + _defs.Length;
            _title.text = Localization.Get(def.Title);
            _body.text = Localization.Get(def.Body);
            var demo = def.Demo();
            _demo.sprite = demo;
            _demo.enabled = demo != null;
            _prevBtn.interactable = _step > 0;
            if (_nextLabel != null)
                _nextLabel.text = Localization.Get(_step == _defs.Length - 1
                    ? (_advanced ? "完成" : "开始游戏") : "下一步");
            if (_advBtn != null)
                _advBtn.gameObject.SetActive(!_advanced && _step == _defs.Length - 1);
        }

        private void NextStep()
        {
            if (_step >= _defs.Length - 1) { Finish(); return; }
            SfxManager.PlayUiTap();
            ShowStep(_step + 1);
        }

        /// <summary>「继续进阶」 on the last basic step: the basic course
        /// is complete at this point, so its done flag is set, then the
        /// overlay switches in place to the advanced steps.</summary>
        private void GoAdvanced()
        {
            PlayerPrefs.SetInt(DoneKey, 1);
            PlayerPrefs.Save();
            SfxManager.PlayUiTap();
            _advanced = true;
            _defs = AdvStepDefs;
            ShowStep(0);
        }

        private void PrevStep()
        {
            if (_step <= 0) return;
            SfxManager.PlayUiTap();
            ShowStep(_step - 1);
        }

        /// <summary>Skip and finish share this path: mark the current
        /// course done (so the hall auto-show stays off) and close. The
        /// advanced course writes only its own flag — unless it was
        /// reached through the basic flow, whose flag GoAdvanced has
        /// already set.</summary>
        private void Finish()
        {
            if (_advanced) PlayerPrefs.SetInt(AdvDoneKey, 1);
            else PlayerPrefs.SetInt(DoneKey, 1);
            PlayerPrefs.Save();
            SfxManager.PlayClose();
            Destroy(gameObject);
        }
    }

    /// <summary>Gentle motion for the tutorial overlays: the highlight
    /// ring breathes (scale) and the guiding hand bobs (position), both
    /// on the same slow sine. Base position is captured in Start, after
    /// UiFactory.Place has run.</summary>
    internal class TutorialPulse : MonoBehaviour
    {
        public bool ScaleMode;
        private RectTransform _rt;
        private Vector2 _basePos;

        void Start()
        {
            _rt = GetComponent<RectTransform>();
            _basePos = _rt.anchoredPosition;
        }

        void Update()
        {
            if (_rt == null) return;
            float s = Mathf.Sin(Time.time * 2.2f);
            if (ScaleMode)
            {
                float k = 1f + 0.04f * s;
                _rt.localScale = new Vector3(k, k, 1f);
            }
            else
            {
                _rt.anchoredPosition = _basePos + new Vector2(0f, 8f * s);
            }
        }
    }
}
