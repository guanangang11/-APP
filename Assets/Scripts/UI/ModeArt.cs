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

        // Batch 2 (gen_hall_mode2.py): mode-select cards (1024x1024, baked title).
        public static Sprite Mode2Blood        { get { return Sprite("mode2_blood"); } }
        public static Sprite Mode2Xueliu       { get { return Sprite("mode2_xueliu"); } }
        public static Sprite Mode2Huansanzhang { get { return Sprite("mode2_huansanzhang"); } }
        public static Sprite Mode2Newbie       { get { return Sprite("mode2_newbie"); } }
        public static Sprite Mode2Advanced     { get { return Sprite("mode2_advanced"); } }
        public static Sprite Mode2Master       { get { return Sprite("mode2_master"); } }
        public static Sprite Mode2Friend       { get { return Sprite("mode2_friend"); } }
        public static Sprite Mode2Tournament   { get { return Sprite("mode2_tournament"); } }
        public static Sprite Mode2Practice     { get { return Sprite("mode2_practice"); } }
        public static Sprite Mode2Spectate     { get { return Sprite("mode2_spectate"); } }

        /// <summary>Mode card (batch 2) by index: 0 血战到底, 1 血流成河,
        /// 2 换三张 (image only, no gameplay), 3 新手场, 4 进阶场, 5 高手场,
        /// 6 好友房, 7 比赛场, 8 单机练习, 9 观战. Null out of range.</summary>
        public static Sprite Mode2(int index)
        {
            switch (index)
            {
                case 0: return Mode2Blood;
                case 1: return Mode2Xueliu;
                case 2: return Mode2Huansanzhang;
                case 3: return Mode2Newbie;
                case 4: return Mode2Advanced;
                case 5: return Mode2Master;
                case 6: return Mode2Friend;
                case 7: return Mode2Tournament;
                case 8: return Mode2Practice;
                case 9: return Mode2Spectate;
                default: return null;
            }
        }

        // Batch 3 (gen_hall_mode3.py): regional mode cards (1024x1024, baked title).
        public static Sprite Mode3Sichuan   { get { return Sprite("mode3_sichuan"); } }
        public static Sprite Mode3Guangdong { get { return Sprite("mode3_guangdong"); } }
        public static Sprite Mode3Changsha  { get { return Sprite("mode3_changsha"); } }
        public static Sprite Mode3Wuhan     { get { return Sprite("mode3_wuhan"); } }
        public static Sprite Mode3Shanghai  { get { return Sprite("mode3_shanghai"); } }
        public static Sprite Mode3Taiwan    { get { return Sprite("mode3_taiwan"); } }
        public static Sprite Mode3Japan     { get { return Sprite("mode3_japan"); } }
        public static Sprite Mode3America   { get { return Sprite("mode3_america"); } }
        public static Sprite Mode3Europe    { get { return Sprite("mode3_europe"); } }
        public static Sprite Mode3Tutorial  { get { return Sprite("mode3_tutorial"); } }

        /// <summary>Mode card (batch 3) by index: 0 四川血战, 1 广东推倒胡,
        /// 2 长沙麻将, 3 武汉麻将, 4 上海麻将, 5 台湾十六张, 6 日本立直,
        /// 7 美国麻将, 8 欧洲麻将, 9 教学模式. Images only for now; the
        /// regional rules are not yet implemented. Null out of range.</summary>
        public static Sprite Mode3(int index)
        {
            switch (index)
            {
                case 0: return Mode3Sichuan;
                case 1: return Mode3Guangdong;
                case 2: return Mode3Changsha;
                case 3: return Mode3Wuhan;
                case 4: return Mode3Shanghai;
                case 5: return Mode3Taiwan;
                case 6: return Mode3Japan;
                case 7: return Mode3America;
                case 8: return Mode3Europe;
                case 9: return Mode3Tutorial;
                default: return null;
            }
        }

        // Batch 4 (gen_hall_mode4.py): variant mode cards (1024x1024, baked title).
        public static Sprite Mode4BloodRiver  { get { return Sprite("mode4_blood_river"); } }
        public static Sprite Mode4Chongfengji { get { return Sprite("mode4_chongfengji"); } }
        public static Sprite Mode4Gandengyan  { get { return Sprite("mode4_gandengyan"); } }
        public static Sprite Mode4Hongzhong   { get { return Sprite("mode4_hongzhong"); } }
        public static Sprite Mode4Kaxinwu     { get { return Sprite("mode4_kaxinwu"); } }
        public static Sprite Mode4Laizi       { get { return Sprite("mode4_laizi"); } }
        public static Sprite Mode4ThreePlayer { get { return Sprite("mode4_three_player"); } }
        public static Sprite Mode4Tuidao      { get { return Sprite("mode4_tuidao"); } }
        public static Sprite Mode4TwoPlayer   { get { return Sprite("mode4_two_player"); } }
        public static Sprite Mode4Zhuoji      { get { return Sprite("mode4_zhuoji"); } }

        /// <summary>Mode card (batch 4) by index: 0 血流成河, 1 冲锋鸡,
        /// 2 干瞪眼, 3 红中, 4 卡心五, 5 赖子, 6 三人麻将, 7 推倒胡,
        /// 8 二人麻将, 9 捉鸡. Images only for now; these variant rules are
        /// not yet implemented. Null out of range.</summary>
        public static Sprite Mode4(int index)
        {
            switch (index)
            {
                case 0: return Mode4BloodRiver;
                case 1: return Mode4Chongfengji;
                case 2: return Mode4Gandengyan;
                case 3: return Mode4Hongzhong;
                case 4: return Mode4Kaxinwu;
                case 5: return Mode4Laizi;
                case 6: return Mode4ThreePlayer;
                case 7: return Mode4Tuidao;
                case 8: return Mode4TwoPlayer;
                case 9: return Mode4Zhuoji;
                default: return null;
            }
        }

        // Batch 2: splash / loading / login backgrounds (2048x2048).
        public static Sprite Loading2SplashA { get { return Sprite("loading2_splash_a"); } }
        public static Sprite Loading2SplashB { get { return Sprite("loading2_splash_b"); } }
        public static Sprite Loading2BgA     { get { return Sprite("loading2_bg_a"); } }
        public static Sprite Loading2BgB     { get { return Sprite("loading2_bg_b"); } }
        public static Sprite Loading2BgC     { get { return Sprite("loading2_bg_c"); } }
        public static Sprite Loading2LoginA  { get { return Sprite("loading2_login_a"); } }
        public static Sprite Loading2LoginB  { get { return Sprite("loading2_login_b"); } }
        public static Sprite Loading2Notice  { get { return Sprite("loading2_notice"); } }

        /// <summary>Loading / splash image (batch 2) by index: 0 splash A
        /// (day), 1 splash B (night festival), 2 loading bg A (day sky),
        /// 3 loading bg B (teahouse), 4 loading bg C (night river),
        /// 5 login bg A (day), 6 login bg B (festival), 7 maintenance notice.
        /// Null out of range.</summary>
        public static Sprite Loading2(int index)
        {
            switch (index)
            {
                case 0: return Loading2SplashA;
                case 1: return Loading2SplashB;
                case 2: return Loading2BgA;
                case 3: return Loading2BgB;
                case 4: return Loading2BgC;
                case 5: return Loading2LoginA;
                case 6: return Loading2LoginB;
                case 7: return Loading2Notice;
                default: return null;
            }
        }

        // Batch 3: splash / loading / login backgrounds (2048x2048).
        public static Sprite Loading3SplashA { get { return Sprite("loading3_splash_a"); } }
        public static Sprite Loading3SplashB { get { return Sprite("loading3_splash_b"); } }
        public static Sprite Loading3BgA     { get { return Sprite("loading3_bg_a"); } }
        public static Sprite Loading3BgB     { get { return Sprite("loading3_bg_b"); } }
        public static Sprite Loading3BgC     { get { return Sprite("loading3_bg_c"); } }
        public static Sprite Loading3LoginA  { get { return Sprite("loading3_login_a"); } }
        public static Sprite Loading3LoginB  { get { return Sprite("loading3_login_b"); } }
        public static Sprite Loading3Notice  { get { return Sprite("loading3_notice"); } }

        /// <summary>Loading / splash image (batch 3) by index: 0 splash A
        /// (day), 1 splash B (night festival), 2 loading bg A (gold hall),
        /// 3 loading bg B (table top-down), 4 loading bg C (matching),
        /// 5 login bg A (pink morning), 6 login bg B (bamboo night),
        /// 7 maintenance / notice bg. Null out of range.</summary>
        public static Sprite Loading3(int index)
        {
            switch (index)
            {
                case 0: return Loading3SplashA;
                case 1: return Loading3SplashB;
                case 2: return Loading3BgA;
                case 3: return Loading3BgB;
                case 4: return Loading3BgC;
                case 5: return Loading3LoginA;
                case 6: return Loading3LoginB;
                case 7: return Loading3Notice;
                default: return null;
            }
        }

        // Batch 4: splash / loading / login backgrounds (2048x2048).
        public static Sprite Loading4BgD     { get { return Sprite("loading4_bg_d"); } }
        public static Sprite Loading4BgE     { get { return Sprite("loading4_bg_e"); } }
        public static Sprite Loading4BgF     { get { return Sprite("loading4_bg_f"); } }
        public static Sprite Loading4Event   { get { return Sprite("loading4_event"); } }
        public static Sprite Loading4LoginC  { get { return Sprite("loading4_login_c"); } }
        public static Sprite Loading4NoticeB { get { return Sprite("loading4_notice_b"); } }
        public static Sprite Loading4SplashC { get { return Sprite("loading4_splash_c"); } }
        public static Sprite Loading4SplashD { get { return Sprite("loading4_splash_d"); } }

        /// <summary>Loading / splash image (batch 4) by index: 0 loading
        /// bg D, 1 loading bg E, 2 loading bg F, 3 event bg, 4 login bg C,
        /// 5 notice bg B, 6 splash C, 7 splash D. Null out of range.</summary>
        public static Sprite Loading4(int index)
        {
            switch (index)
            {
                case 0: return Loading4BgD;
                case 1: return Loading4BgE;
                case 2: return Loading4BgF;
                case 3: return Loading4Event;
                case 4: return Loading4LoginC;
                case 5: return Loading4NoticeB;
                case 6: return Loading4SplashC;
                case 7: return Loading4SplashD;
                default: return null;
            }
        }

        // Batch 5 (gen_hall_mode5.py): regional mode cards (1024x1024, baked title).
        public static Sprite Mode5Changsha { get { return Sprite("mode5_changsha"); } }
        public static Sprite Mode5Wuhan    { get { return Sprite("mode5_wuhan"); } }
        public static Sprite Mode5Hefei    { get { return Sprite("mode5_hefei"); } }
        public static Sprite Mode5Nanjing  { get { return Sprite("mode5_nanjing"); } }
        public static Sprite Mode5Nanchang { get { return Sprite("mode5_nanchang"); } }
        public static Sprite Mode5Guiyang  { get { return Sprite("mode5_guiyang"); } }
        public static Sprite Mode5Kunming  { get { return Sprite("mode5_kunming"); } }
        public static Sprite Mode5Xian     { get { return Sprite("mode5_xian"); } }
        public static Sprite Mode5Lanzhou  { get { return Sprite("mode5_lanzhou"); } }
        public static Sprite Mode5Taiyuan  { get { return Sprite("mode5_taiyuan"); } }

        /// <summary>Mode card (batch 5) by index: 0 长沙麻将, 1 武汉麻将,
        /// 2 合肥麻将, 3 南京麻将, 4 南昌麻将, 5 贵阳麻将, 6 昆明麻将,
        /// 7 西安麻将, 8 兰州麻将, 9 太原麻将. Images only for now; these
        /// regional rules are not yet implemented. Null out of range.</summary>
        public static Sprite Mode5(int index)
        {
            switch (index)
            {
                case 0: return Mode5Changsha;
                case 1: return Mode5Wuhan;
                case 2: return Mode5Hefei;
                case 3: return Mode5Nanjing;
                case 4: return Mode5Nanchang;
                case 5: return Mode5Guiyang;
                case 6: return Mode5Kunming;
                case 7: return Mode5Xian;
                case 8: return Mode5Lanzhou;
                case 9: return Mode5Taiyuan;
                default: return null;
            }
        }

        // Batch 5: splash / loading / login backgrounds (2048x2048).
        public static Sprite Loading5SplashA { get { return Sprite("loading5_splash_a"); } }
        public static Sprite Loading5SplashB { get { return Sprite("loading5_splash_b"); } }
        public static Sprite Loading5BgA     { get { return Sprite("loading5_bg_a"); } }
        public static Sprite Loading5BgB     { get { return Sprite("loading5_bg_b"); } }
        public static Sprite Loading5BgC     { get { return Sprite("loading5_bg_c"); } }
        public static Sprite Loading5LoginA  { get { return Sprite("loading5_login_a"); } }
        public static Sprite Loading5Notice  { get { return Sprite("loading5_notice"); } }
        public static Sprite Loading5Event   { get { return Sprite("loading5_event"); } }

        /// <summary>Loading / splash image (batch 5) by index: 0 splash A
        /// (river dawn), 1 splash B (night market), 2 loading bg A
        /// (courtyard moon gate), 3 loading bg B (sea of clouds sunrise),
        /// 4 loading bg C (summer lotus pond), 5 login bg A (red gold),
        /// 6 notice bg, 7 event bg. Null out of range.</summary>
        public static Sprite Loading5(int index)
        {
            switch (index)
            {
                case 0: return Loading5SplashA;
                case 1: return Loading5SplashB;
                case 2: return Loading5BgA;
                case 3: return Loading5BgB;
                case 4: return Loading5BgC;
                case 5: return Loading5LoginA;
                case 6: return Loading5Notice;
                case 7: return Loading5Event;
                default: return null;
            }
        }

        // Batch 6 (gen_hall_mode6.py): regional mode cards (1024x1024, baked title).
        public static Sprite Mode6Chengdu2   { get { return Sprite("mode6_chengdu2"); } }
        public static Sprite Mode6Chongqing2 { get { return Sprite("mode6_chongqing2"); } }
        public static Sprite Mode6Guiyang2   { get { return Sprite("mode6_guiyang2"); } }
        public static Sprite Mode6Kunming2   { get { return Sprite("mode6_kunming2"); } }
        public static Sprite Mode6Xian2      { get { return Sprite("mode6_xian2"); } }
        public static Sprite Mode6Changsha2  { get { return Sprite("mode6_changsha2"); } }
        public static Sprite Mode6Wuhan2     { get { return Sprite("mode6_wuhan2"); } }
        public static Sprite Mode6Hefei2     { get { return Sprite("mode6_hefei2"); } }
        public static Sprite Mode6Nanjing2   { get { return Sprite("mode6_nanjing2"); } }
        public static Sprite Mode6Nanchang2  { get { return Sprite("mode6_nanchang2"); } }

        /// <summary>Mode card (batch 6) by index: 0 成都麻将二, 1 重庆麻将二,
        /// 2 贵阳麻将二, 3 昆明麻将二, 4 西安麻将二, 5 长沙麻将二, 6 武汉麻将二,
        /// 7 合肥麻将二, 8 南京麻将二, 9 南昌麻将二. Images only for now; these
        /// regional rules are not yet implemented. Null out of range.</summary>
        public static Sprite Mode6(int index)
        {
            switch (index)
            {
                case 0: return Mode6Chengdu2;
                case 1: return Mode6Chongqing2;
                case 2: return Mode6Guiyang2;
                case 3: return Mode6Kunming2;
                case 4: return Mode6Xian2;
                case 5: return Mode6Changsha2;
                case 6: return Mode6Wuhan2;
                case 7: return Mode6Hefei2;
                case 8: return Mode6Nanjing2;
                case 9: return Mode6Nanchang2;
                default: return null;
            }
        }

        // Batch 6: splash / loading / login backgrounds (2048x2048).
        public static Sprite Loading6SplashA { get { return Sprite("loading6_splash_a"); } }
        public static Sprite Loading6SplashB { get { return Sprite("loading6_splash_b"); } }
        public static Sprite Loading6BgA     { get { return Sprite("loading6_bg_a"); } }
        public static Sprite Loading6BgB     { get { return Sprite("loading6_bg_b"); } }
        public static Sprite Loading6BgC     { get { return Sprite("loading6_bg_c"); } }
        public static Sprite Loading6LoginA  { get { return Sprite("loading6_login_a"); } }
        public static Sprite Loading6Notice  { get { return Sprite("loading6_notice"); } }
        public static Sprite Loading6Event   { get { return Sprite("loading6_event"); } }

        /// <summary>Loading / splash image (batch 6) by index: 0 splash A,
        /// 1 splash B, 2 loading bg A, 3 loading bg B, 4 loading bg C,
        /// 5 login bg A, 6 notice bg, 7 event bg. Null out of range.</summary>
        public static Sprite Loading6(int index)
        {
            switch (index)
            {
                case 0: return Loading6SplashA;
                case 1: return Loading6SplashB;
                case 2: return Loading6BgA;
                case 3: return Loading6BgB;
                case 4: return Loading6BgC;
                case 5: return Loading6LoginA;
                case 6: return Loading6Notice;
                case 7: return Loading6Event;
                default: return null;
            }
        }

        // Batch 7 (gen_hall_mode7.py): regional mode cards (1024x1024, baked title).
        public static Sprite Mode7Taiyuan2   { get { return Sprite("mode7_taiyuan2"); } }
        public static Sprite Mode7Lanzhou2   { get { return Sprite("mode7_lanzhou2"); } }
        public static Sprite Mode7Yinchuan   { get { return Sprite("mode7_yinchuan"); } }
        public static Sprite Mode7Xining     { get { return Sprite("mode7_xining"); } }
        public static Sprite Mode7Lasa       { get { return Sprite("mode7_lasa"); } }
        public static Sprite Mode7Wulumuqi   { get { return Sprite("mode7_wulumuqi"); } }
        public static Sprite Mode7Huhehaote  { get { return Sprite("mode7_huhehaote"); } }
        public static Sprite Mode7Haerbin    { get { return Sprite("mode7_haerbin"); } }
        public static Sprite Mode7Changchun  { get { return Sprite("mode7_changchun"); } }
        public static Sprite Mode7Shenyang   { get { return Sprite("mode7_shenyang"); } }

        /// <summary>Mode card (batch 7) by index: 0 太原麻将二, 1 兰州麻将二,
        /// 2 银川麻将, 3 西宁麻将, 4 拉萨麻将, 5 乌鲁木齐麻将, 6 呼和浩特麻将,
        /// 7 哈尔滨麻将, 8 长春麻将, 9 沈阳麻将. Images only for now; these
        /// regional rules are not yet implemented. Null out of range.</summary>
        public static Sprite Mode7(int index)
        {
            switch (index)
            {
                case 0: return Mode7Taiyuan2;
                case 1: return Mode7Lanzhou2;
                case 2: return Mode7Yinchuan;
                case 3: return Mode7Xining;
                case 4: return Mode7Lasa;
                case 5: return Mode7Wulumuqi;
                case 6: return Mode7Huhehaote;
                case 7: return Mode7Haerbin;
                case 8: return Mode7Changchun;
                case 9: return Mode7Shenyang;
                default: return null;
            }
        }

        // Batch 7: splash / loading / login backgrounds (2048x2048).
        public static Sprite Loading7SplashA { get { return Sprite("loading7_splash_a"); } }
        public static Sprite Loading7SplashB { get { return Sprite("loading7_splash_b"); } }
        public static Sprite Loading7BgA     { get { return Sprite("loading7_bg_a"); } }
        public static Sprite Loading7BgB     { get { return Sprite("loading7_bg_b"); } }
        public static Sprite Loading7BgC     { get { return Sprite("loading7_bg_c"); } }
        public static Sprite Loading7LoginA  { get { return Sprite("loading7_login_a"); } }
        public static Sprite Loading7Notice  { get { return Sprite("loading7_notice"); } }
        public static Sprite Loading7Event   { get { return Sprite("loading7_event"); } }

        /// <summary>Loading / splash image (batch 7) by index: 0 splash A,
        /// 1 splash B, 2 loading bg A, 3 loading bg B, 4 loading bg C,
        /// 5 login bg A, 6 notice bg, 7 event bg. Null out of range.</summary>
        public static Sprite Loading7(int index)
        {
            switch (index)
            {
                case 0: return Loading7SplashA;
                case 1: return Loading7SplashB;
                case 2: return Loading7BgA;
                case 3: return Loading7BgB;
                case 4: return Loading7BgC;
                case 5: return Loading7LoginA;
                case 6: return Loading7Notice;
                case 7: return Loading7Event;
                default: return null;
            }
        }

        // Batch 8 (gen_hall_mode8.py): regional mode cards (1024x1024, baked title).
        public static Sprite Mode8Dalian   { get { return Sprite("mode8_dalian"); } }
        public static Sprite Mode8Qingdao  { get { return Sprite("mode8_qingdao"); } }
        public static Sprite Mode8Xiamen   { get { return Sprite("mode8_xiamen"); } }
        public static Sprite Mode8Shenzhen { get { return Sprite("mode8_shenzhen"); } }
        public static Sprite Mode8Zhuhai   { get { return Sprite("mode8_zhuhai"); } }
        public static Sprite Mode8Haikou   { get { return Sprite("mode8_haikou"); } }
        public static Sprite Mode8Sanya    { get { return Sprite("mode8_sanya"); } }
        public static Sprite Mode8Guilin   { get { return Sprite("mode8_guilin"); } }
        public static Sprite Mode8Lijiang  { get { return Sprite("mode8_lijiang"); } }
        public static Sprite Mode8Dali     { get { return Sprite("mode8_dali"); } }

        /// <summary>Mode card (batch 8) by index: 0 大连麻将, 1 青岛麻将,
        /// 2 厦门麻将, 3 深圳麻将, 4 珠海麻将, 5 海口麻将, 6 三亚麻将,
        /// 7 桂林麻将, 8 丽江麻将, 9 大理麻将. Images only for now; these
        /// regional rules are not yet implemented. Null out of range.</summary>
        public static Sprite Mode8(int index)
        {
            switch (index)
            {
                case 0: return Mode8Dalian;
                case 1: return Mode8Qingdao;
                case 2: return Mode8Xiamen;
                case 3: return Mode8Shenzhen;
                case 4: return Mode8Zhuhai;
                case 5: return Mode8Haikou;
                case 6: return Mode8Sanya;
                case 7: return Mode8Guilin;
                case 8: return Mode8Lijiang;
                case 9: return Mode8Dali;
                default: return null;
            }
        }

        // Batch 8: splash / loading / login backgrounds (2048x2048).
        public static Sprite Loading8SplashA { get { return Sprite("loading8_splash_a"); } }
        public static Sprite Loading8SplashB { get { return Sprite("loading8_splash_b"); } }
        public static Sprite Loading8BgA     { get { return Sprite("loading8_bg_a"); } }
        public static Sprite Loading8BgB     { get { return Sprite("loading8_bg_b"); } }
        public static Sprite Loading8BgC     { get { return Sprite("loading8_bg_c"); } }
        public static Sprite Loading8LoginA  { get { return Sprite("loading8_login_a"); } }
        public static Sprite Loading8Notice  { get { return Sprite("loading8_notice"); } }
        public static Sprite Loading8Event   { get { return Sprite("loading8_event"); } }

        /// <summary>Loading / splash image (batch 8) by index: 0 splash A,
        /// 1 splash B, 2 loading bg A, 3 loading bg B, 4 loading bg C,
        /// 5 login bg A, 6 notice bg, 7 event bg. Null out of range.</summary>
        public static Sprite Loading8(int index)
        {
            switch (index)
            {
                case 0: return Loading8SplashA;
                case 1: return Loading8SplashB;
                case 2: return Loading8BgA;
                case 3: return Loading8BgB;
                case 4: return Loading8BgC;
                case 5: return Loading8LoginA;
                case 6: return Loading8Notice;
                case 7: return Loading8Event;
                default: return null;
            }
        }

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
            // 走 ArtLocalized：模式卡/图标/徽章画死了中文模式名，
            // 英文模式优先同名 _en 图，缺图回退原图。
            return ArtLocalized.LoadSprite(Root + name);
        }

        private static Texture2D Tex(string name)
        {
            // ModeBg 是整幅模式选择背景，同样走 ArtLocalized。
            return ArtLocalized.LoadTexture(Root + name);
        }
    }
}
