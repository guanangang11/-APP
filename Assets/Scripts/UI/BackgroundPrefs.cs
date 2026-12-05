using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChuanYue.App
{
    /// <summary>Background / music preferences for the round-3 + round-4
    /// + round-5 resources (long BGM + large background art). Keys, all
    /// with safe defaults:
    /// cy_lobby_bg = lobby panorama 0-75 (default 0 蓝天金杏),
    /// cy_table_cloth = table cloth 0-75 (default 0 绿绒),
    /// cy_night_mode = night BGM on/off (default 0 关),
    /// cy_lobby_mood = hall atmosphere 0-3 (0 默认 / 1 节日 / 2 雨夜 / 3 茶馆),
    /// cy_match_focus = match-focus BGM at the table on/off (default 0 关),
    /// cy_bgm_turn = games played, BGM rotation counter (default 0).
    /// cy_lobby_bg_page / cy_table_cloth_page = settings page 0-6
    /// (default 0), 12 choices per page, 7 pages for the 76 choices.
    /// PlaySceneBgm picks the BGM for the current scene: night track when
    /// night mode is on; in the hall the selected mood track, or the lobby
    /// rotation pool (30 tracks, PlayLobbyRotationBgm, BgmTurn % 30)
    /// rotating with the game counter when mood is default; at the table
    /// the focus track when match focus is on, otherwise the table
    /// rotation pool (30 tracks, PlayTableRotationBgm, BgmTurn % 30)
    /// rotating with the game counter. The counter advances once per table entry
    /// (NextBgmTurn, called by Table3D.Start), so the track changes every
    /// game. ApplyLobbyPanorama / ApplyTableCloth swap the live scene
    /// texture so a settings change takes effect at once. Every accessor
    /// is null-safe: a missing file leaves the old texture / colour in
    /// place, never a crash.</summary>
    public static class BackgroundPrefs
    {
        public const string LobbyBgKey = "cy_lobby_bg";
        public const string TableClothKey = "cy_table_cloth";
        public const string NightModeKey = "cy_night_mode";
        public const string LobbyMoodKey = "cy_lobby_mood";
        public const string BgmTurnKey = "cy_bgm_turn";
        public const string MatchFocusKey = "cy_match_focus";
        public const string LobbyBgPageKey = "cy_lobby_bg_page";
        public const string TableClothPageKey = "cy_table_cloth_page";
        public const int BgPageSize = 12;

        // 76 choices, 6 per row in the settings panel, paged 12 per
        // page (see LobbyBgPage). Indices 0-11 are the original 12;
        // 12-15 are the batch-1-4 panoramas (snow mountain, bamboo
        // forest, ancient town, lotus pond); 16-35 are batches 5-9;
        // 36-39 are batch 10 (sakura park, tea house, old bridge,
        // lotus lake); 40-43 are batch 11 (rose garden, olive grove,
        // pine ridge, maple court); 44-47 are batch 12 (vineyard,
        // cherry orchard, lotus pond 2, stone garden); 48-51 are
        // batch 13 (lavender hill, sunflower field, bamboo grove 2,
        // lakeside); 52-55 are batch 14 (waterfall 2, cliff, desert
        // oasis 2, snowfield); 56-75 are batches 15-19 (rose garden 2,
        // tea garden 2, waterwheel, cliff temple, observatory,
        // aquarium, greenhouse, windmill, hot spring, snow cabin,
        // treehouse, lighthouse, coral beach, mushroom forest,
        // crystal cave, paper town, kite hill, firefly marsh,
        // salt lake 2, bamboo sea 2), matching BackgroundArt.
        public static readonly string[] LobbyBgNames =
        {
            "蓝天金杏", "河岸清新", "日落金", "夜色", "春日樱花", "夏夜萤火",
            "秋叶枫树", "冬雪红梅", "江南水乡", "巴蜀山城", "敦煌飞天", "海滨日出",
            "雪山", "竹林", "古镇", "荷塘", "樱花", "沙漠",
            "草原", "瀑布", "落日海", "烟雨", "桃花谷", "冰雪世界",
            "樱花园", "茶山", "老街", "湖畔荷花", "竹海", "茶园",
            "古宫", "渔村", "雪乡", "沙漠绿洲", "海崖", "云海",
            "樱花公园", "茶馆", "古桥", "荷花湖",
            "玫瑰园", "橄榄林", "松岭", "枫庭",
            "葡萄园", "樱桃园", "荷塘二", "石庭",
            "薰衣草山丘", "向日葵花田", "竹林二", "湖畔",
            "瀑布二", "悬崖", "绿洲二", "雪原",
            "玫瑰园二", "茶园二", "水车", "悬崖寺", "天文台", "水族馆",
            "温室", "风车", "温泉", "雪屋", "树屋", "灯塔",
            "珊瑚滩", "蘑菇林", "水晶洞", "纸艺镇", "风筝山", "萤火沼泽",
            "盐湖二", "竹海二",
        };
        // 76 choices, 6 per row in the settings panel, paged 12 per
        // page (see TableClothPage). Indices 0-11 are the original 12;
        // 12-15 are the batch-1-4 cloths (emerald, crimson, sky, gold);
        // 16-35 are batches 5-9; 36-39 are batch 10 (purple 3, azure 3,
        // crimson 4, emerald 4); 40-43 are batch 11 (olive, burgundy,
        // teal 2, gold 3); 44-47 are batch 12 (royal, sunset, ocean,
        // forest 2); 48-51 are batch 13 (midnight, crimson 5, jade 4,
        // sand); 52-55 are batch 14 (wave 2, cloud 2, bamboo 2,
        // plum 2); 56-75 are batches 15-19 (pearl, bronze 3, indigo,
        // cream, garnet, topaz, opal, onyx, velvet 2, satin, linen,
        // denim, aurora 2, galaxy 2, ember 2, frost 2, wine 2, teal,
        // mauve, charcoal), matching BackgroundArt. Index 41 is the
        // burgundy cloth, named 勃艮第酒红 to stay distinct from the
        // wine cloth at index 10 (酒红绒).
        public static readonly string[] TableClothNames =
        {
            "绿绒", "红绒", "蓝绒", "木纹", "紫绒", "黑金",
            "青花瓷", "竹编", "翡翠绿绒", "墨绿绒", "酒红绒", "藏青绒",
            "祖母绿绒", "绯红绒", "天蓝绒", "鎏金绒", "银丝绒", "古铜绒",
            "象牙绒", "玫瑰红绒", "翠玉绒", "墨绒", "雪绒", "绿宝石绒",
            "紫罗兰绒", "蔚蓝绒", "丹红绒", "翠绿绒", "朱红绒", "天青绒",
            "金丝绒", "玉石绒", "银灰绒", "青铜绒", "月白绒", "粉红绒",
            "紫绒三", "蔚蓝绒三", "绯红绒四", "翠绿绒四",
            "橄榄绒", "勃艮第酒红", "青瓷绒二", "鎏金绒三",
            "皇家紫绒", "落日橙绒", "海洋蓝绒", "森林绒二",
            "午夜绒", "绯红绒五", "翡翠绒四", "流沙绒",
            "海浪绒二", "云纹绒二", "竹青绒二", "梅红绒二",
            "珍珠绒", "青铜绒三", "靛蓝绒", "奶油绒", "石榴绒", "黄玉绒",
            "欧泊绒", "玛瑙绒", "天鹅绒二", "缎面绒", "亚麻绒", "丹宁绒",
            "极光绒二", "星河绒二", "余烬绒二", "霜白绒二", "酒红绒二", "青碧绒",
            "藕荷绒", "炭灰绒",
        };
        public static readonly string[] LobbyMoodNames = { "默认", "节日", "雨夜", "茶馆" };

        public static int LobbyBgIndex
        {
            get { return Mathf.Clamp(PlayerPrefs.GetInt(LobbyBgKey, 0), 0, 75); }
        }

        public static int TableClothIndex
        {
            get { return Mathf.Clamp(PlayerPrefs.GetInt(TableClothKey, 0), 0, 75); }
        }

        public static int LobbyMoodIndex
        {
            get { return Mathf.Clamp(PlayerPrefs.GetInt(LobbyMoodKey, 0), 0, 3); }
        }

        /// <summary>Games played (rotation counter). Read-only here;
        /// advanced once per table entry by NextBgmTurn.</summary>
        public static int BgmTurn
        {
            get { return PlayerPrefs.GetInt(BgmTurnKey, 0); }
        }

        public static bool NightMode
        {
            get { return PlayerPrefs.GetInt(NightModeKey, 0) == 1; }
        }

        public static bool MatchFocus
        {
            get { return PlayerPrefs.GetInt(MatchFocusKey, 0) == 1; }
        }

        public static void SetLobbyBg(int index)
        {
            PlayerPrefs.SetInt(LobbyBgKey, Mathf.Clamp(index, 0, 75));
            PlayerPrefs.Save();
        }

        public static void SetTableCloth(int index)
        {
            PlayerPrefs.SetInt(TableClothKey, Mathf.Clamp(index, 0, 75));
            PlayerPrefs.Save();
        }

        /// <summary>Settings pages for the 76 background choices, 12 per
        /// page (7 pages). The settings panel shows one page at a time and
        /// flips with 上一页 / 下一页; the panel code (Panels.ShowSettings)
        /// still loops the first 12 until it reads these pages — see
        /// hidden_files/BACKGROUND_WIRING2.md for the exact follow-up edit.
        /// A saved choice (cy_lobby_bg / cy_table_cloth) is an absolute
        /// index 0-75, so paging never changes a stored value.</summary>
        public static int LobbyBgPageCount
        {
            get { return (LobbyBgNames.Length + BgPageSize - 1) / BgPageSize; }
        }

        public static int LobbyBgPage
        {
            get { return Mathf.Clamp(PlayerPrefs.GetInt(LobbyBgPageKey, 0), 0, LobbyBgPageCount - 1); }
        }

        public static void SetLobbyBgPage(int page)
        {
            PlayerPrefs.SetInt(LobbyBgPageKey, Mathf.Clamp(page, 0, LobbyBgPageCount - 1));
            PlayerPrefs.Save();
        }

        public static int TableClothPageCount
        {
            get { return (TableClothNames.Length + BgPageSize - 1) / BgPageSize; }
        }

        public static int TableClothPage
        {
            get { return Mathf.Clamp(PlayerPrefs.GetInt(TableClothPageKey, 0), 0, TableClothPageCount - 1); }
        }

        public static void SetTableClothPage(int page)
        {
            PlayerPrefs.SetInt(TableClothPageKey, Mathf.Clamp(page, 0, TableClothPageCount - 1));
            PlayerPrefs.Save();
        }

        public static void SetLobbyMood(int index)
        {
            PlayerPrefs.SetInt(LobbyMoodKey, Mathf.Clamp(index, 0, 3));
            PlayerPrefs.Save();
        }

        public static void SetNightMode(bool on)
        {
            PlayerPrefs.SetInt(NightModeKey, on ? 1 : 0);
            PlayerPrefs.Save();
        }

        public static void SetMatchFocus(bool on)
        {
            PlayerPrefs.SetInt(MatchFocusKey, on ? 1 : 0);
            PlayerPrefs.Save();
        }

        /// <summary>Advance the BGM rotation counter by one game. Called
        /// once per table entry (Table3D.Start), never by PlaySceneBgm, so
        /// closing a panel or toggling a setting never skips a track.</summary>
        public static void NextBgmTurn()
        {
            PlayerPrefs.SetInt(BgmTurnKey, BgmTurn + 1);
            PlayerPrefs.Save();
        }

        /// <summary>Play the BGM for the current scene: night track when
        /// night mode is on, otherwise the lobby / table track (see
        /// PlayLobbyBgm / PlayTableBgm). Respects cy_music through
        /// AudioManager (muted stays silent).</summary>
        public static void PlaySceneBgm()
        {
            if (NightMode)
            {
                AudioManager.PlayBgmNightLong();
                return;
            }
            if (SceneManager.GetActiveScene().name == "Table") PlayTableBgm();
            else PlayLobbyBgm();
        }

        /// <summary>Play the hall BGM right now (mood track, or the
        /// rotating lobby track when mood is default). Used by the settings
        /// mood buttons so a tap takes effect at once. Night mode still
        /// wins, same as PlaySceneBgm.</summary>
        public static void PlayLobbyMood()
        {
            if (NightMode)
            {
                AudioManager.PlayBgmNightLong();
                return;
            }
            PlayLobbyBgm();
        }

        /// <summary>Hall BGM: the selected mood track (festival / rain
        /// night / teahouse), or the lobby rotation pool
        /// (PlayLobbyRotationBgm, 30 tracks, BgmTurn % 30) rotating with
        /// the game counter when mood is default.</summary>
        private static void PlayLobbyBgm()
        {
            switch (LobbyMoodIndex)
            {
                case 1:
                    AudioManager.PlayBgmFestival();
                    return;
                case 2:
                    AudioManager.PlayBgmRainNight();
                    return;
                case 3:
                    AudioManager.PlayBgmTeahouse();
                    return;
                default:
                                        AudioManager.PlayLobbyRotationBgm();
                    return;
            }
        }

        /// <summary>Table BGM: the focus track when match focus is on,
        /// otherwise the table rotation pool (PlayTableRotationBgm,
        /// 30 tracks, BgmTurn % 30) rotating with the game counter.</summary>
        private static void PlayTableBgm()
        {
            if (MatchFocus)
            {
                AudioManager.PlayBgmMatchFocus();
                return;
            }
                        AudioManager.PlayTableRotationBgm();
            return;
        }

        /// <summary>Swap the hall sky backdrop to the selected panorama,
        /// if the hall scene is loaded. No-op elsewhere / on a missing file.</summary>
        public static void ApplyLobbyPanorama()
        {
            var quad = GameObject.Find("SkyBackdrop");
            if (quad == null) return;
            var r = quad.GetComponent<Renderer>();
            if (r == null) return;
            var pano = BackgroundArt.LobbyPanorama(LobbyBgIndex);
            if (pano != null) r.material.mainTexture = pano.texture;
        }

        /// <summary>Swap the table felt to the selected cloth, if the table
        /// scene is loaded. No-op elsewhere / on a missing file.</summary>
        public static void ApplyTableCloth()
        {
            var felt = GameObject.Find("FeltCentre");
            if (felt == null) return;
            var r = felt.GetComponent<Renderer>();
            if (r == null) return;
            var cloth = BackgroundArt.TableCloth(TableClothIndex);
            if (cloth != null) r.material.mainTexture = cloth.texture;
        }
    }
}
