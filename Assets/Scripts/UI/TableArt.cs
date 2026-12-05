using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own table (MJCommon) art, generated procedurally by
    /// hidden_files/gen_table_art.py. No original assets are used: every
    /// texture is drawn by that script. Loaded at runtime from
    /// Resources/Art/Table so no scene holds references, matching the
    /// project's runtime-built architecture. Chinese glyphs are baked
    /// into the action buttons / seat chips (Unity's built-in Arial has
    /// no CJK glyphs), so TableUI passes an empty label for those.</summary>
    public static class TableArt
    {
        private const string Root = "Art/Table/";

        // 3D table surfaces (plain textures, tiled by the material).
        public static Texture2D FeltGreen    { get { return Tex("felt_green"); } }
        public static Texture2D FeltDark     { get { return Tex("felt_dark"); } }
        public static Texture2D WoodFrame    { get { return Tex("wood_frame"); } }
        public static Texture2D WoodFrameDark { get { return Tex("wood_frame_dark"); } }

        // Round action buttons (glyph baked in).
        public static Sprite BtnHu   { get { return Sprite("btn_hu"); } }
        public static Sprite BtnGuo  { get { return Sprite("btn_guo"); } }
        public static Sprite BtnPeng { get { return Sprite("btn_peng"); } }
        public static Sprite BtnGang { get { return Sprite("btn_gang"); } }
        public static Sprite BtnChi  { get { return Sprite("btn_chi"); } }
        public static Sprite BtnTing { get { return Sprite("btn_ting"); } }

        // Seat / compass.
        public static Sprite Compass    { get { return Sprite("compass"); } }
        public static Sprite SeatE      { get { return Sprite("seat_e"); } }
        public static Sprite SeatS      { get { return Sprite("seat_s"); } }
        public static Sprite SeatW      { get { return Sprite("seat_w"); } }
        public static Sprite SeatN      { get { return Sprite("seat_n"); } }
        public static Sprite DealerMark { get { return Sprite("dealer_mark"); } }
        public static Sprite TurnRing   { get { return Sprite("turn_ring"); } }
        public static Sprite TurnRingGold { get { return Sprite("turn_ring_gold"); } }

        // Panels / chat.
        public static Sprite SettlePanel    { get { return Sprite("settle_panel"); } }
        public static Sprite SettleHead     { get { return Sprite("settle_head"); } }
        public static Sprite ChatBubble     { get { return Sprite("chat_bubble"); } }
        public static Sprite ChatBubbleBlue { get { return Sprite("chat_bubble_blue"); } }
        public static Sprite EmojiBubble    { get { return Sprite("emoji_bubble"); } }

        // Timer / money.
        public static Sprite TimerRing    { get { return Sprite("timer_ring"); } }
        public static Sprite TimerRingRed { get { return Sprite("timer_ring_red"); } }
        public static Sprite CoinGold     { get { return Sprite("coin_gold"); } }
        public static Sprite CoinStack    { get { return Sprite("coin_stack"); } }
        public static Sprite Bean         { get { return Sprite("bean"); } }
        // 注：原 ScoreChip（score_chip 筹码图入口）已于 2026-12-06 移除：
        // 原版牌桌无筹码，该入口从未被调用。

        // Avatar frames (one per seat colour).
        public static Sprite FrameGold  { get { return Sprite("frame_gold"); } }
        public static Sprite FrameBlue  { get { return Sprite("frame_blue"); } }
        public static Sprite FrameGreen { get { return Sprite("frame_green"); } }
        public static Sprite FrameRed   { get { return Sprite("frame_red"); } }

        // Effects / tiles / trim.
        public static Sprite HuGlow        { get { return Sprite("hu_glow"); } }
        public static Sprite HuGlowRed     { get { return Sprite("hu_glow_red"); } }
        public static Sprite WinBurst      { get { return Sprite("win_burst"); } }
        public static Sprite TileBack      { get { return Sprite("tile_back"); } }
        public static Sprite TileFaceBlank { get { return Sprite("tile_face_blank"); } }
        public static Sprite DiscardMat    { get { return Sprite("discard_mat"); } }
        public static Sprite WallSide      { get { return Sprite("wall_side"); } }
        public static Sprite GoldTrim      { get { return Sprite("gold_trim"); } }
        public static Sprite TableClothEdge { get { return Sprite("table_cloth_edge"); } }

        /// <summary>Action button sprite by action key ("hu","guo","peng",
        /// "gang","chi","ting"). Returns null for unknown keys.</summary>
        public static Sprite ActionSprite(string action)
        {
            switch (action)
            {
                case "hu":   return BtnHu;
                case "guo":  return BtnGuo;
                case "peng": return BtnPeng;
                case "gang": return BtnGang;
                case "chi":  return BtnChi;
                case "ting": return BtnTing;
                default:     return null;
            }
        }

        private static Sprite Sprite(string name)
        {
            // 走 ArtLocalized：行动按钮（胡/过/碰/杠/吃/听）和座位
            // 牌画死了汉字，英文模式优先同名 _en 图，缺图回退原图。
            return ArtLocalized.LoadSprite(Root + name);
        }

        private static Texture2D Tex(string name)
        {
            return Resources.Load<Texture2D>(Root + name);
        }
    }
}
