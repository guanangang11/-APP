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

        // Batch 2 (gen_hall_art2.py): mode card illustrations.
        public static Sprite CardBlood        { get { return Sprite("card_blood"); } }
        public static Sprite CardHuansanzhang { get { return Sprite("card_huansanzhang"); } }
        public static Sprite CardDingque      { get { return Sprite("card_dingque"); } }
        public static Sprite CardHongzhong    { get { return Sprite("card_hongzhong"); } }
        public static Sprite CardChangchun    { get { return Sprite("card_changchun"); } }
        public static Sprite CardCanju        { get { return Sprite("card_canju"); } }
        public static Sprite CardHuahua       { get { return Sprite("card_huahua"); } }
        public static Sprite CardXueliu       { get { return Sprite("card_xueliu"); } }

        // Batch 2: entry buttons with glyphs.
        public static Sprite BtnSettings { get { return Sprite("btn_settings"); } }
        public static Sprite BtnMail     { get { return Sprite("btn_mail"); } }
        public static Sprite BtnRank     { get { return Sprite("btn_rank"); } }
        public static Sprite BtnTasks    { get { return Sprite("btn_tasks"); } }
        public static Sprite BtnShop     { get { return Sprite("btn_shop"); } }
        public static Sprite BtnBag      { get { return Sprite("btn_bag"); } }
        public static Sprite BtnFriends  { get { return Sprite("btn_friends"); } }
        public static Sprite BtnRecord   { get { return Sprite("btn_record"); } }

        // Batch 2: avatar frames.
        public static Sprite FrameSilver   { get { return Sprite("frame_silver"); } }
        public static Sprite FrameBronze   { get { return Sprite("frame_bronze"); } }
        public static Sprite FrameJade     { get { return Sprite("frame_jade"); } }
        public static Sprite FrameRuby     { get { return Sprite("frame_ruby"); } }
        public static Sprite FrameSapphire { get { return Sprite("frame_sapphire"); } }
        public static Sprite FrameViolet   { get { return Sprite("frame_violet"); } }
        public static Sprite FramePearl    { get { return Sprite("frame_pearl"); } }
        public static Sprite FrameRainbow  { get { return Sprite("frame_rainbow"); } }

        // Batch 2: rank badges (bronze -> king).
        public static Sprite RankBronze      { get { return Sprite("rank_bronze"); } }
        public static Sprite RankSilver      { get { return Sprite("rank_silver"); } }
        public static Sprite RankGold        { get { return Sprite("rank_gold"); } }
        public static Sprite RankPlatinum    { get { return Sprite("rank_platinum"); } }
        public static Sprite RankDiamond     { get { return Sprite("rank_diamond"); } }
        public static Sprite RankMaster      { get { return Sprite("rank_master"); } }
        public static Sprite RankGrandmaster { get { return Sprite("rank_grandmaster"); } }
        public static Sprite RankLegend      { get { return Sprite("rank_legend"); } }
        public static Sprite RankMythic      { get { return Sprite("rank_mythic"); } }
        public static Sprite RankKing        { get { return Sprite("rank_king"); } }

        // Batch 2: promo banners.
        public static Sprite BannerFest    { get { return Sprite("banner_fest"); } }
        public static Sprite BannerTourney { get { return Sprite("banner_tourney"); } }
        public static Sprite BannerSale    { get { return Sprite("banner_sale"); } }
        public static Sprite BannerSeason  { get { return Sprite("banner_season"); } }
        public static Sprite BannerLucky   { get { return Sprite("banner_lucky"); } }

        // Batch 2: currency / gift icons.
        public static Sprite IconCoin     { get { return Sprite("icon_coin"); } }
        public static Sprite IconDiamond  { get { return Sprite("icon_diamond"); } }
        public static Sprite IconBean     { get { return Sprite("icon_bean"); } }
        public static Sprite IconRedpack  { get { return Sprite("icon_redpack"); } }
        public static Sprite IconChest    { get { return Sprite("icon_chest"); } }
        public static Sprite IconPresent  { get { return Sprite("icon_present"); } }

        // Batch 2: transparent decor overlays.
        public static Sprite DecorGinkgo  { get { return Sprite("decor_ginkgo"); } }
        public static Sprite DecorSparkle { get { return Sprite("decor_sparkle"); } }
        public static Sprite DecorCloud   { get { return Sprite("decor_cloud"); } }
        public static Sprite DecorPetal   { get { return Sprite("decor_petal"); } }
        public static Sprite DecorStars   { get { return Sprite("decor_stars"); } }
        public static Sprite DecorCoins   { get { return Sprite("decor_coins"); } }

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
