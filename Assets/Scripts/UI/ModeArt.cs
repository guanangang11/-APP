using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own mode-select art, generated procedurally by
    /// hidden_files/gen_mode_art.py. No original assets are used: every
    /// texture is drawn by that script in the confirmed v4 style family
    /// (bright blue sky, gold, jade green, ivory). Chinese mode names are
    /// baked into the cards / icons / badges with Noto Serif CJK Bold
    /// (Unity's built-in Arial has no CJK glyphs). Loaded at runtime from
    /// Resources/Art/Mode so no scene holds references, matching the
    /// project's runtime-built architecture. Every accessor returns null
    /// when its file is missing; callers fall back to a solid colour.</summary>
    public static class ModeArt
    {
        private const string Root = "Art/Mode/";

        // Mode cards (600x400, baked Chinese title + subtitle).
        public static Sprite ModeBlood        { get { return Sprite("mode_blood"); } }
        public static Sprite ModeHuansanzhang { get { return Sprite("mode_huansanzhang"); } }
        public static Sprite ModeDingque      { get { return Sprite("mode_dingque"); } }
        public static Sprite ModeHongzhong    { get { return Sprite("mode_hongzhong"); } }
        public static Sprite ModeChangchun    { get { return Sprite("mode_changchun"); } }
        public static Sprite ModeCanju        { get { return Sprite("mode_canju"); } }
        public static Sprite ModeHuahua       { get { return Sprite("mode_huahua"); } }
        public static Sprite ModeXueliu       { get { return Sprite("mode_xueliu"); } }
        public static Sprite ModeLocked       { get { return Sprite("mode_locked"); } }

        // Mode icons (256x256 discs, one baked CJK character each).
        public static Sprite IconBlood        { get { return Sprite("icon_blood"); } }
        public static Sprite IconHuansanzhang { get { return Sprite("icon_huansanzhang"); } }
        public static Sprite IconDingque      { get { return Sprite("icon_dingque"); } }
        public static Sprite IconHongzhong    { get { return Sprite("icon_hongzhong"); } }
        public static Sprite IconChangchun    { get { return Sprite("icon_changchun"); } }
        public static Sprite IconCanju        { get { return Sprite("icon_canju"); } }
        public static Sprite IconHuahua       { get { return Sprite("icon_huahua"); } }
        public static Sprite IconXueliu       { get { return Sprite("icon_xueliu"); } }
        public static Sprite IconRandom       { get { return Sprite("icon_random"); } }

        // Room / difficulty badges (256x256 shields, baked 2-char label).
        public static Sprite BadgeNewbie   { get { return Sprite("badge_newbie"); } }
        public static Sprite BadgeCasual   { get { return Sprite("badge_casual"); } }
        public static Sprite BadgeAdvanced { get { return Sprite("badge_advanced"); } }
        public static Sprite BadgeMaster   { get { return Sprite("badge_master"); } }
        public static Sprite BadgeVip      { get { return Sprite("badge_vip"); } }
        public static Sprite BadgeKing     { get { return Sprite("badge_king"); } }
        public static Sprite BadgeFree     { get { return Sprite("badge_free"); } }

        // Promo tags.
        public static Sprite TagHot { get { return Sprite("tag_hot"); } }
        public static Sprite TagNew { get { return Sprite("tag_new"); } }

        // Panel and buttons.
        public static Sprite BtnPlay { get { return Sprite("btn_play"); } }
        public static Sprite BtnBack { get { return Sprite("btn_back"); } }
        public static Sprite ModePanel     { get { return Sprite("mode_panel"); } }
        public static Sprite ModePanelHead { get { return Sprite("mode_panel_head"); } }

        // Transparent decor overlays.
        public static Sprite DecorCoins    { get { return Sprite("decor_coins"); } }
        public static Sprite DecorRedpack  { get { return Sprite("decor_redpack"); } }
        public static Sprite DecorStar     { get { return Sprite("decor_star"); } }
        public static Sprite DecorGinkgo   { get { return Sprite("decor_ginkgo"); } }
        public static Sprite DecorSparkle  { get { return Sprite("decor_sparkle"); } }
        public static Sprite DecorCloud    { get { return Sprite("decor_cloud"); } }
        public static Sprite DecorFirework { get { return Sprite("decor_firework"); } }
        public static Sprite DecorLantern  { get { return Sprite("decor_lantern"); } }
        public static Sprite DecorBamboo   { get { return Sprite("decor_bamboo"); } }
        public static Sprite DecorPetal    { get { return Sprite("decor_petal"); } }

        // Full-screen mode-select backdrop (plain texture for a 3D / UI quad).
        public static Texture2D ModeBg { get { return Tex("mode_bg"); } }

        /// <summary>Mode card by index: 0 血战到底, 1 换三张, 2 定缺,
        /// 3 红中, 4 长春, 5 残局, 6 花花, 7 血流成河. Null out of range.</summary>
        public static Sprite Card(int index)
        {
            switch (index)
            {
                case 0: return ModeBlood;
                case 1: return ModeHuansanzhang;
                case 2: return ModeDingque;
                case 3: return ModeHongzhong;
                case 4: return ModeChangchun;
                case 5: return ModeCanju;
                case 6: return ModeHuahua;
                case 7: return ModeXueliu;
                default: return null;
            }
        }

        /// <summary>Mode icon by the same index as Card(). Null out of range.</summary>
        public static Sprite Icon(int index)
        {
            switch (index)
            {
                case 0: return IconBlood;
                case 1: return IconHuansanzhang;
                case 2: return IconDingque;
                case 3: return IconHongzhong;
                case 4: return IconChangchun;
                case 5: return IconCanju;
                case 6: return IconHuahua;
                case 7: return IconXueliu;
                default: return null;
            }
        }

        private static Sprite Sprite(string name)
        {
            return Resources.Load<Sprite>(Root + name);
        }

        private static Texture2D Tex(string name)
        {
            return Resources.Load<Texture2D>(Root + name);
        }
    }
}
