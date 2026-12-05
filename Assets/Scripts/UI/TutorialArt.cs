using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own new-player tutorial art, generated procedurally by
    /// hidden_files/gen_tutorial.py (seed 20261561). No original assets
    /// are used: every texture is drawn by that script, and the demo
    /// cards use the generic ivory tile style shared by all mahjong
    /// games. Loaded at runtime from Resources/Art/Tutorial so no scene
    /// holds references, matching the project's runtime-built
    /// architecture. Every accessor returns null when its file is
    /// missing, so callers must null-check before assigning a sprite.
    ///
    /// Suggested use (see hidden_files/TUTORIAL_ART.md): lay MaskLeft
    /// over the full screen with its transparent window over the control
    /// being taught, put HandPoint inside the window for tap steps
    /// (HandSwipe for swipe steps), ring the target with
    /// HighlightCircle / HighlightRect, use StepBg as the guide bubble
    /// background with the step count on its ribbon tab, and show
    /// PengDemo / HuDemo / MissingDemo for the peng, hu and
    /// missing-suit teaching steps. The second batch
    /// (gen_tutorial2.py, seed 20262191) adds the advanced steps:
    /// gang, concealed gang, fan patterns and seven pairs, plus
    /// settlement / shop walkthrough cards, two more hands and
    /// arrows, a star highlight and a second step background.</summary>
    public static class TutorialArt
    {
        private const string Root = "Art/Tutorial/";

        // Guiding hands (512x512).
        public static Sprite HandPoint { get { return Sprite("tut_hand_point"); } }
        public static Sprite HandSwipe { get { return Sprite("tut_hand_swipe"); } }

        // Direction arrows.
        public static Sprite ArrowRight { get { return Sprite("tut_arrow_right"); } }
        public static Sprite ArrowDown  { get { return Sprite("tut_arrow_down"); } }

        // Highlight overlays (512x512, transparent centre).
        public static Sprite HighlightCircle { get { return Sprite("tut_highlight_circle"); } }
        public static Sprite HighlightRect   { get { return Sprite("tut_highlight_rect"); } }

        // Full-screen dimming mask with a transparent window on the
        // left (1024x1024).
        public static Sprite MaskLeft { get { return Sprite("tut_mask_left"); } }

        // Step-panel background (1024x512); the ribbon tab at the top
        // centre is where the "1/3" step count goes.
        public static Sprite StepBg { get { return Sprite("tut_step_bg"); } }

        // Demo cards: a single tile close-up, then the peng / hu /
        // missing-suit teaching pictures.
        public static Sprite TileDemo    { get { return Sprite("tut_tile_demo"); } }
        public static Sprite PengDemo    { get { return Sprite("tut_peng_demo"); } }
        public static Sprite HuDemo      { get { return Sprite("tut_hu_demo"); } }
        public static Sprite MissingDemo { get { return Sprite("tut_missing_demo"); } }

        // ---- Second batch (gen_tutorial2.py, seed 20262191): the
        // advanced steps. Gang / concealed-gang / fan-pattern /
        // seven-pairs teaching pictures, then the settlement and
        // shop walkthrough cards (all 1024x512). Use GangDemo ->
        // AngangDemo -> FanDemo -> QiduiDemo for the advanced play
        // steps, SettleDemo with StepBg2 as its guide bubble, and
        // ShopDemo with HandTap pointing at a price tag.
        public static Sprite GangDemo   { get { return Sprite("tut2_gang_demo"); } }
        public static Sprite AngangDemo { get { return Sprite("tut2_angang_demo"); } }
        public static Sprite FanDemo    { get { return Sprite("tut2_fan_demo"); } }
        public static Sprite QiduiDemo  { get { return Sprite("tut2_qidui_demo"); } }
        public static Sprite SettleDemo { get { return Sprite("tut2_settle_demo"); } }
        public static Sprite ShopDemo   { get { return Sprite("tut2_shop_demo"); } }

        // Second-batch guiding hands (512x512): HandTap for repeated
        // taps, HandDrag (with its dotted drag trail) for drags.
        public static Sprite HandTap  { get { return Sprite("tut2_hand_tap"); } }
        public static Sprite HandDrag { get { return Sprite("tut2_hand_drag"); } }

        // The remaining two direction arrows, completing the set
        // with ArrowRight / ArrowDown above.
        public static Sprite ArrowUp   { get { return Sprite("tut2_arrow_up"); } }
        public static Sprite ArrowLeft { get { return Sprite("tut2_arrow_left"); } }

        // Star-shaped highlight overlay (512x512, transparent
        // centre) for emphasising big wins / prizes; pairs well
        // with a gentle breathing scale.
        public static Sprite HighlightStar { get { return Sprite("tut2_highlight_star"); } }

        // Second step-panel background (1024x512, deep indigo); the
        // ribbon tab sits at the top left this time.
        public static Sprite StepBg2 { get { return Sprite("tut2_step_bg2"); } }

        private static Sprite Sprite(string name)
        {
            // 走 ArtLocalized：教程演示图带画死的文字，英文模式优先
            // 同名 _en 图，缺图回退原图。
            return ArtLocalized.LoadSprite(Root + name);
        }
    }
}
