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

        // Batch 3 (gen_hall_mode2.py): hall decorations, full-frame images.
        public static Sprite HallDecor2LanternString { get { return Sprite("hall2_lantern_string"); } }
        public static Sprite HallDecor2FuSticker     { get { return Sprite("hall2_fu_sticker"); } }
        public static Sprite HallDecor2WindowFlower  { get { return Sprite("hall2_window_flower"); } }
        public static Sprite HallDecor2Redpack       { get { return Sprite("hall2_redpack"); } }
        public static Sprite HallDecor2TeaSet        { get { return Sprite("hall2_tea_set"); } }
        public static Sprite HallDecor2Fan           { get { return Sprite("hall2_fan"); } }
        public static Sprite HallDecor2Screen        { get { return Sprite("hall2_screen"); } }
        public static Sprite HallDecor2Vase          { get { return Sprite("hall2_vase"); } }
        public static Sprite HallDecor2Painting      { get { return Sprite("hall2_painting"); } }
        public static Sprite HallDecor2Carpet        { get { return Sprite("hall2_carpet"); } }
        public static Sprite HallDecor2Chandelier    { get { return Sprite("hall2_chandelier"); } }
        public static Sprite HallDecor2DoorGod       { get { return Sprite("hall2_door_god"); } }

        /// <summary>Hall decoration (batch 3) by index: 0 lantern string,
        /// 1 fu sticker, 2 window flower, 3 redpack, 4 tea set, 5 fan,
        /// 6 screen, 7 vase, 8 painting, 9 carpet, 10 chandelier, 11 door god.
        /// Null out of range.</summary>
        public static Sprite HallDecor2(int index)
        {
            switch (index)
            {
                case 0: return HallDecor2LanternString;
                case 1: return HallDecor2FuSticker;
                case 2: return HallDecor2WindowFlower;
                case 3: return HallDecor2Redpack;
                case 4: return HallDecor2TeaSet;
                case 5: return HallDecor2Fan;
                case 6: return HallDecor2Screen;
                case 7: return HallDecor2Vase;
                case 8: return HallDecor2Painting;
                case 9: return HallDecor2Carpet;
                case 10: return HallDecor2Chandelier;
                case 11: return HallDecor2DoorGod;
                default: return null;
            }
        }

        // Batch 4 (gen_hall_mode3.py): hall decorations, full-frame images.
        public static Sprite HallDecor3WindChime     { get { return Sprite("hall3_wind_chime"); } }
        public static Sprite HallDecor3IncenseBurner { get { return Sprite("hall3_incense_burner"); } }
        public static Sprite HallDecor3Inkstone      { get { return Sprite("hall3_inkstone"); } }
        public static Sprite HallDecor3Brush         { get { return Sprite("hall3_brush"); } }
        public static Sprite HallDecor3ScrollPainting { get { return Sprite("hall3_scroll_painting"); } }
        public static Sprite HallDecor3Chessboard    { get { return Sprite("hall3_chessboard"); } }
        public static Sprite HallDecor3WinePot       { get { return Sprite("hall3_wine_pot"); } }
        public static Sprite HallDecor3TeaCup        { get { return Sprite("hall3_tea_cup"); } }
        public static Sprite HallDecor3Cushion       { get { return Sprite("hall3_cushion"); } }
        public static Sprite HallDecor3Lantern2      { get { return Sprite("hall3_lantern2"); } }
        public static Sprite HallDecor3DoorCurtain   { get { return Sprite("hall3_door_curtain"); } }
        public static Sprite HallDecor3Screen2       { get { return Sprite("hall3_screen2"); } }

        /// <summary>Hall decoration (batch 4) by index: 0 wind chime,
        /// 1 incense burner, 2 inkstone, 3 brush, 4 scroll painting,
        /// 5 chessboard, 6 wine pot, 7 tea cup, 8 cushion, 9 lantern 2,
        /// 10 door curtain, 11 screen 2. Null out of range.</summary>
        public static Sprite HallDecor3(int index)
        {
            switch (index)
            {
                case 0: return HallDecor3WindChime;
                case 1: return HallDecor3IncenseBurner;
                case 2: return HallDecor3Inkstone;
                case 3: return HallDecor3Brush;
                case 4: return HallDecor3ScrollPainting;
                case 5: return HallDecor3Chessboard;
                case 6: return HallDecor3WinePot;
                case 7: return HallDecor3TeaCup;
                case 8: return HallDecor3Cushion;
                case 9: return HallDecor3Lantern2;
                case 10: return HallDecor3DoorCurtain;
                case 11: return HallDecor3Screen2;
                default: return null;
            }
        }

        // Batch 5 (gen_hall_mode4.py): hall decorations, full-frame images.
        public static Sprite HallDecor4BambooCurtain      { get { return Sprite("hall4_bamboo_curtain"); } }
        public static Sprite HallDecor4BronzeMirror       { get { return Sprite("hall4_bronze_mirror"); } }
        public static Sprite HallDecor4CurioShelf         { get { return Sprite("hall4_curio_shelf"); } }
        public static Sprite HallDecor4EightImmortalsTable { get { return Sprite("hall4_eight_immortals_table"); } }
        public static Sprite HallDecor4GrandChair         { get { return Sprite("hall4_grand_chair"); } }
        public static Sprite HallDecor4KoiPond            { get { return Sprite("hall4_koi_pond"); } }
        public static Sprite HallDecor4LongTable          { get { return Sprite("hall4_long_table"); } }
        public static Sprite HallDecor4MemorialArch       { get { return Sprite("hall4_memorial_arch"); } }
        public static Sprite HallDecor4PalaceLantern      { get { return Sprite("hall4_palace_lantern"); } }
        public static Sprite HallDecor4Rockery            { get { return Sprite("hall4_rockery"); } }
        public static Sprite HallDecor4StoneLion          { get { return Sprite("hall4_stone_lion"); } }
        public static Sprite HallDecor4TableScreen        { get { return Sprite("hall4_table_screen"); } }

        /// <summary>Hall decoration (batch 5) by index: 0 bamboo curtain,
        /// 1 bronze mirror, 2 curio shelf, 3 eight immortals table,
        /// 4 grand chair, 5 koi pond, 6 long table, 7 memorial arch,
        /// 8 palace lantern, 9 rockery, 10 stone lion, 11 table screen.
        /// Null out of range.</summary>
        public static Sprite HallDecor4(int index)
        {
            switch (index)
            {
                case 0: return HallDecor4BambooCurtain;
                case 1: return HallDecor4BronzeMirror;
                case 2: return HallDecor4CurioShelf;
                case 3: return HallDecor4EightImmortalsTable;
                case 4: return HallDecor4GrandChair;
                case 5: return HallDecor4KoiPond;
                case 6: return HallDecor4LongTable;
                case 7: return HallDecor4MemorialArch;
                case 8: return HallDecor4PalaceLantern;
                case 9: return HallDecor4Rockery;
                case 10: return HallDecor4StoneLion;
                case 11: return HallDecor4TableScreen;
                default: return null;
            }
        }

        // Batch 6 (gen_hall_mode5.py): hall decorations, full-frame images.
        public static Sprite HallDecor5Screen         { get { return Sprite("hall5_screen"); } }
        public static Sprite HallDecor5HangingPainting { get { return Sprite("hall5_hanging_painting"); } }
        public static Sprite HallDecor5Vase           { get { return Sprite("hall5_vase"); } }
        public static Sprite HallDecor5Bonsai         { get { return Sprite("hall5_bonsai"); } }
        public static Sprite HallDecor5Bookshelf      { get { return Sprite("hall5_bookshelf"); } }
        public static Sprite HallDecor5Chessboard     { get { return Sprite("hall5_chessboard"); } }
        public static Sprite HallDecor5TeaPet         { get { return Sprite("hall5_tea_pet"); } }
        public static Sprite HallDecor5Incense        { get { return Sprite("hall5_incense"); } }
        public static Sprite HallDecor5Lantern2       { get { return Sprite("hall5_lantern2"); } }
        public static Sprite HallDecor5FishTank       { get { return Sprite("hall5_fish_tank"); } }
        public static Sprite HallDecor5WindowLattice  { get { return Sprite("hall5_window_lattice"); } }
        public static Sprite HallDecor5DoorRing       { get { return Sprite("hall5_door_ring"); } }

        /// <summary>Hall decoration (batch 6) by index: 0 screen,
        /// 1 hanging painting, 2 vase, 3 bonsai, 4 bookshelf, 5 chessboard,
        /// 6 tea pet, 7 incense, 8 lantern 2, 9 fish tank,
        /// 10 window lattice, 11 door ring. Null out of range.</summary>
        public static Sprite HallDecor5(int index)
        {
            switch (index)
            {
                case 0: return HallDecor5Screen;
                case 1: return HallDecor5HangingPainting;
                case 2: return HallDecor5Vase;
                case 3: return HallDecor5Bonsai;
                case 4: return HallDecor5Bookshelf;
                case 5: return HallDecor5Chessboard;
                case 6: return HallDecor5TeaPet;
                case 7: return HallDecor5Incense;
                case 8: return HallDecor5Lantern2;
                case 9: return HallDecor5FishTank;
                case 10: return HallDecor5WindowLattice;
                case 11: return HallDecor5DoorRing;
                default: return null;
            }
        }

        // Batch 7 (gen_hall_mode6.py): hall decorations, full-frame images.
        public static Sprite HallDecor6TeaRoom    { get { return Sprite("hall6_tea_room"); } }
        public static Sprite HallDecor6Study      { get { return Sprite("hall6_study"); } }
        public static Sprite HallDecor6MusicRoom  { get { return Sprite("hall6_music_room"); } }
        public static Sprite HallDecor6FlowerRoom { get { return Sprite("hall6_flower_room"); } }
        public static Sprite HallDecor6WineCellar { get { return Sprite("hall6_wine_cellar"); } }
        public static Sprite HallDecor6ScreenWall { get { return Sprite("hall6_screen_wall"); } }
        public static Sprite HallDecor6Corridor   { get { return Sprite("hall6_corridor"); } }
        public static Sprite HallDecor6Courtyard  { get { return Sprite("hall6_courtyard"); } }
        public static Sprite HallDecor6Terrace    { get { return Sprite("hall6_terrace"); } }
        public static Sprite HallDecor6Pond       { get { return Sprite("hall6_pond"); } }
        public static Sprite HallDecor6Rockery2   { get { return Sprite("hall6_rockery2"); } }
        public static Sprite HallDecor6Archway    { get { return Sprite("hall6_archway"); } }

        /// <summary>Hall decoration (batch 7) by index: 0 tea room,
        /// 1 study, 2 music room, 3 flower room, 4 wine cellar,
        /// 5 screen wall, 6 corridor, 7 courtyard, 8 terrace, 9 pond,
        /// 10 rockery 2, 11 archway. Null out of range.</summary>
        public static Sprite HallDecor6(int index)
        {
            switch (index)
            {
                case 0: return HallDecor6TeaRoom;
                case 1: return HallDecor6Study;
                case 2: return HallDecor6MusicRoom;
                case 3: return HallDecor6FlowerRoom;
                case 4: return HallDecor6WineCellar;
                case 5: return HallDecor6ScreenWall;
                case 6: return HallDecor6Corridor;
                case 7: return HallDecor6Courtyard;
                case 8: return HallDecor6Terrace;
                case 9: return HallDecor6Pond;
                case 10: return HallDecor6Rockery2;
                case 11: return HallDecor6Archway;
                default: return null;
            }
        }

        // Batch 8 (gen_hall_mode7.py): hall decorations, full-frame images.
        public static Sprite HallDecor7Stage           { get { return Sprite("hall7_stage"); } }
        public static Sprite HallDecor7TeaStall       { get { return Sprite("hall7_tea_stall"); } }
        public static Sprite HallDecor7Dock            { get { return Sprite("hall7_dock"); } }
        public static Sprite HallDecor7Market          { get { return Sprite("hall7_market"); } }
        public static Sprite HallDecor7TempleFair      { get { return Sprite("hall7_temple_fair"); } }
        public static Sprite HallDecor7LanternFestival { get { return Sprite("hall7_lantern_festival"); } }
        public static Sprite HallDecor7Snow            { get { return Sprite("hall7_snow"); } }
        public static Sprite HallDecor7Rain            { get { return Sprite("hall7_rain"); } }
        public static Sprite HallDecor7MorningMist     { get { return Sprite("hall7_morning_mist"); } }
        public static Sprite HallDecor7Dusk            { get { return Sprite("hall7_dusk"); } }
        public static Sprite HallDecor7StarNight       { get { return Sprite("hall7_star_night"); } }
        public static Sprite HallDecor7MoonNight       { get { return Sprite("hall7_moon_night"); } }

        /// <summary>Hall decoration (batch 8) by index: 0 stage,
        /// 1 tea stall, 2 dock, 3 market, 4 temple fair,
        /// 5 lantern festival, 6 snow scene, 7 rain scene, 8 morning mist,
        /// 9 dusk, 10 star night, 11 moon night. Null out of range.</summary>
        public static Sprite HallDecor7(int index)
        {
            switch (index)
            {
                case 0: return HallDecor7Stage;
                case 1: return HallDecor7TeaStall;
                case 2: return HallDecor7Dock;
                case 3: return HallDecor7Market;
                case 4: return HallDecor7TempleFair;
                case 5: return HallDecor7LanternFestival;
                case 6: return HallDecor7Snow;
                case 7: return HallDecor7Rain;
                case 8: return HallDecor7MorningMist;
                case 9: return HallDecor7Dusk;
                case 10: return HallDecor7StarNight;
                case 11: return HallDecor7MoonNight;
                default: return null;
            }
        }

        // Batch 9 (gen_hall_mode8.py): hall decorations, full-frame images.
        public static Sprite HallDecor8BambooGrove2    { get { return Sprite("hall8_bamboo_grove2"); } }
        public static Sprite HallDecor8PlumGarden      { get { return Sprite("hall8_plum_garden"); } }
        public static Sprite HallDecor8ChrysanthemumPlot { get { return Sprite("hall8_chrysanthemum_plot"); } }
        public static Sprite HallDecor8OrchidRoom      { get { return Sprite("hall8_orchid_room"); } }
        public static Sprite HallDecor8LotusPond2      { get { return Sprite("hall8_lotus_pond2"); } }
        public static Sprite HallDecor8MapleGrove2     { get { return Sprite("hall8_maple_grove2"); } }
        public static Sprite HallDecor8PineWind        { get { return Sprite("hall8_pine_wind"); } }
        public static Sprite HallDecor8OsmanthusRain   { get { return Sprite("hall8_osmanthus_rain"); } }
        public static Sprite HallDecor8PeachSpring     { get { return Sprite("hall8_peach_spring"); } }
        public static Sprite HallDecor8WillowBank      { get { return Sprite("hall8_willow_bank"); } }
        public static Sprite HallDecor8ReedMarsh       { get { return Sprite("hall8_reed_marsh"); } }
        public static Sprite HallDecor8Snowfield2      { get { return Sprite("hall8_snowfield2"); } }

        /// <summary>Hall decoration (batch 9) by index: 0 bamboo grove 2,
        /// 1 plum garden, 2 chrysanthemum plot, 3 orchid room,
        /// 4 lotus pond 2, 5 maple grove 2, 6 pine wind, 7 osmanthus rain,
        /// 8 peach spring, 9 willow bank, 10 reed marsh, 11 snowfield 2.
        /// Null out of range.</summary>
        public static Sprite HallDecor8(int index)
        {
            switch (index)
            {
                case 0: return HallDecor8BambooGrove2;
                case 1: return HallDecor8PlumGarden;
                case 2: return HallDecor8ChrysanthemumPlot;
                case 3: return HallDecor8OrchidRoom;
                case 4: return HallDecor8LotusPond2;
                case 5: return HallDecor8MapleGrove2;
                case 6: return HallDecor8PineWind;
                case 7: return HallDecor8OsmanthusRain;
                case 8: return HallDecor8PeachSpring;
                case 9: return HallDecor8WillowBank;
                case 10: return HallDecor8ReedMarsh;
                case 11: return HallDecor8Snowfield2;
                default: return null;
            }
        }

        // Seasons (gen_seasons.py): seasonal hall decorations, full-frame images.
        public static Sprite SeasonSpringSakura { get { return Sprite("season_spring_sakura"); } }
        public static Sprite SeasonSpringKite   { get { return Sprite("season_spring_kite"); } }
        public static Sprite SeasonSummerLotus { get { return Sprite("season_summer_lotus"); } }
        public static Sprite SeasonSummerFan   { get { return Sprite("season_summer_fan"); } }
        public static Sprite SeasonAutumnMaple { get { return Sprite("season_autumn_maple"); } }
        public static Sprite SeasonAutumnMoon  { get { return Sprite("season_autumn_moon"); } }
        public static Sprite SeasonWinterPlum     { get { return Sprite("season_winter_plum"); } }
        public static Sprite SeasonWinterLantern { get { return Sprite("season_winter_lantern"); } }

        /// <summary>Seasonal hall decoration by index: 0 spring sakura,
        /// 1 spring kite, 2 summer lotus, 3 summer fan, 4 autumn maple,
        /// 5 autumn moon, 6 winter plum, 7 winter lantern.
        /// Null out of range.</summary>
        public static Sprite SeasonDecor(int index)
        {
            switch (index)
            {
                case 0: return SeasonSpringSakura;
                case 1: return SeasonSpringKite;
                case 2: return SeasonSummerLotus;
                case 3: return SeasonSummerFan;
                case 4: return SeasonAutumnMaple;
                case 5: return SeasonAutumnMoon;
                case 6: return SeasonWinterPlum;
                case 7: return SeasonWinterLantern;
                default: return null;
            }
        }

        // Seasons: full hall panoramas, one per season.
        public static Sprite SeasonSpringBg { get { return Sprite("season_spring_bg"); } }
        public static Sprite SeasonSummerBg { get { return Sprite("season_summer_bg"); } }
        public static Sprite SeasonAutumnBg { get { return Sprite("season_autumn_bg"); } }
        public static Sprite SeasonWinterBg { get { return Sprite("season_winter_bg"); } }

        /// <summary>Seasonal hall panorama by index: 0 spring, 1 summer,
        /// 2 autumn, 3 winter. Null out of range.</summary>
        public static Sprite SeasonBg(int index)
        {
            switch (index)
            {
                case 0: return SeasonSpringBg;
                case 1: return SeasonSummerBg;
                case 2: return SeasonAutumnBg;
                case 3: return SeasonWinterBg;
                default: return null;
            }
        }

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
            // 走 ArtLocalized：大厅的模式卡插图是整幅图、可能带
            // 标题字，英文模式优先同名 _en 图，缺图回退原图；
            // 按钮底/图标不做 _en 就原样。Tex 的大理石地板与
            // 天空是纯纹理、无字，不切。
            return ArtLocalized.LoadSprite(Root + name);
        }

        private static Texture2D Tex(string name)
        {
            return Resources.Load<Texture2D>(Root + name);
        }
    }
}
