using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChuanYue.App
{
    /// <summary>Background / music preferences for the round-3 + round-4
    /// resources (long BGM + large background art). Keys, all with safe defaults:
    /// cy_lobby_bg = lobby panorama 0-7 (default 0 蓝天金杏),
    /// cy_table_cloth = table cloth 0-7 (default 0 绿绒),
    /// cy_night_mode = night BGM on/off (default 0 关),
    /// cy_lobby_mood = hall atmosphere 0-3 (0 默认 / 1 节日 / 2 雨夜 / 3 茶馆),
    /// cy_bgm_turn = games played, BGM rotation counter (default 0).
    /// PlaySceneBgm picks the BGM for the current scene: night track when
    /// night mode is on; in the hall the selected mood track, or the lobby
    /// long BGM rotating with the game counter when mood is default; at the
    /// table the table long BGM rotating with the game counter. The counter
    /// advances once per table entry (NextBgmTurn, called by Table3D.Start),
    /// so the lobby / table tracks alternate every game. ApplyLobbyPanorama /
    /// ApplyTableCloth swap the live scene texture so a settings change takes
    /// effect at once. Every accessor is null-safe: a missing file leaves the
    /// old texture / colour in place, never a crash.</summary>
    public static class BackgroundPrefs
    {
        public const string LobbyBgKey = "cy_lobby_bg";
        public const string TableClothKey = "cy_table_cloth";
        public const string NightModeKey = "cy_night_mode";
        public const string LobbyMoodKey = "cy_lobby_mood";
        public const string BgmTurnKey = "cy_bgm_turn";

        public static readonly string[] LobbyBgNames = { "蓝天金杏", "河岸清新", "日落金", "夜色", "春日樱花", "夏夜萤火", "秋叶枫树", "冬雪红梅" };
        public static readonly string[] TableClothNames = { "绿绒", "红绒", "蓝绒", "木纹", "紫绒", "黑金", "青花瓷", "竹编" };
        public static readonly string[] LobbyMoodNames = { "默认", "节日", "雨夜", "茶馆" };

        public static int LobbyBgIndex
        {
            get { return Mathf.Clamp(PlayerPrefs.GetInt(LobbyBgKey, 0), 0, 7); }
        }

        public static int TableClothIndex
        {
            get { return Mathf.Clamp(PlayerPrefs.GetInt(TableClothKey, 0), 0, 7); }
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

        public static void SetLobbyBg(int index)
        {
            PlayerPrefs.SetInt(LobbyBgKey, Mathf.Clamp(index, 0, 7));
            PlayerPrefs.Save();
        }

        public static void SetTableCloth(int index)
        {
            PlayerPrefs.SetInt(TableClothKey, Mathf.Clamp(index, 0, 7));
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
        /// night / teahouse), or the lobby long BGM rotating with the game
        /// counter when mood is default (even turn: bgm_lobby_long, odd
        /// turn: bgm_lobby2_cheerful).</summary>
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
                    if (BgmTurn % 2 == 1) AudioManager.PlayBgmLobby2Cheerful();
                    else AudioManager.PlayBgmLobbyLong();
                    return;
            }
        }

        /// <summary>Table BGM, rotating with the game counter (even turn:
        /// bgm_table_long, odd turn: bgm_table2_tense).</summary>
        private static void PlayTableBgm()
        {
            if (BgmTurn % 2 == 1) AudioManager.PlayBgmTable2Tense();
            else AudioManager.PlayBgmTableLong();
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
