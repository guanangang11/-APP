using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own Hall art, generated procedurally by hidden_files/gen_hall_art.py.
    /// No original assets are used: every texture is drawn by that script in the
    /// confirmed v4 style family (bright blue, gold, ice-blue white, marble).
    /// Loaded at runtime from Resources/Art/Hall so no scene holds references,
    /// matching the project's runtime-built architecture.</summary>
    public static class HallArt
    {
        private const string Root = "Art/Hall/";

        public static Sprite BtnCyan     { get { return Sprite("btn_cyan"); } }
        public static Sprite BtnGold     { get { return Sprite("btn_gold"); } }
        public static Sprite BtnBlue     { get { return Sprite("btn_blue"); } }
        public static Sprite BtnCardGold { get { return Sprite("btn_card_gold"); } }
        public static Sprite BtnCardBlue { get { return Sprite("btn_card_blue"); } }
        public static Sprite PanelBg     { get { return Sprite("panel_bg"); } }
        public static Sprite PanelHead   { get { return Sprite("panel_head"); } }
        public static Sprite AvatarFrame { get { return Sprite("avatar_frame"); } }
        public static Sprite IconGift    { get { return Sprite("icon_gift"); } }
        public static Sprite IconBook    { get { return Sprite("icon_book"); } }
        public static Sprite IconTrophy  { get { return Sprite("icon_trophy"); } }
        public static Sprite IconHeadset { get { return Sprite("icon_headset"); } }
        public static Sprite IconGrid    { get { return Sprite("icon_grid"); } }

        public static Texture2D MarbleFloor { get { return Tex("marble_floor"); } }
        public static Texture2D HallSky     { get { return Tex("hall_sky"); } }

        /// <summary>Map a palette button colour to its textured sprite.
        /// Returns null for colours without a sprite (they stay solid).</summary>
        public static Sprite ForColor(Color c)
        {
            if (c == Palette.GoldBtn) return BtnGold;
            if (c == Palette.BlueBtn) return BtnBlue;
            if (c == Palette.CyanBtn) return BtnCyan;
            if (c == Palette.PopupTop) return BtnBlue;
            return null;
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
