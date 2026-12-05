using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChuanYue.App
{
    /// <summary>Background / music preferences for the round-3 resources
    /// (long BGM + large background art). Keys, all with safe defaults:
    /// cy_lobby_bg = lobby panorama 0-3 (default 0 蓝天金杏),
    /// cy_table_cloth = table cloth 0-3 (default 0 绿绒),
    /// cy_night_mode = night BGM on/off (default 0 关).
    /// PlaySceneBgm picks the long BGM for the current scene (night track
    /// when night mode is on); ApplyLobbyPanorama / ApplyTableCloth swap
    /// the live scene texture so a settings change takes effect at once.
    /// Every accessor is null-safe: a missing file leaves the old
    /// texture / colour in place, never a crash.</summary>
    public static class BackgroundPrefs
    {
        public const string LobbyBgKey = "cy_lobby_bg";
        public const string TableClothKey = "cy_table_cloth";
        public const string NightModeKey = "cy_night_mode";

        public static readonly string[] LobbyBgNames = { "蓝天金杏", "河岸清新", "日落金", "夜色" };
        public static readonly string[] TableClothNames = { "绿绒", "红绒", "蓝绒", "木纹" };

        public static int LobbyBgIndex
        {
            get { return Mathf.Clamp(PlayerPrefs.GetInt(LobbyBgKey, 0), 0, 3); }
        }

        public static int TableClothIndex
        {
            get { return Mathf.Clamp(PlayerPrefs.GetInt(TableClothKey, 0), 0, 3); }
        }

        public static bool NightMode
        {
            get { return PlayerPrefs.GetInt(NightModeKey, 0) == 1; }
        }

        public static void SetLobbyBg(int index)
        {
            PlayerPrefs.SetInt(LobbyBgKey, Mathf.Clamp(index, 0, 3));
            PlayerPrefs.Save();
        }

        public static void SetTableCloth(int index)
        {
            PlayerPrefs.SetInt(TableClothKey, Mathf.Clamp(index, 0, 3));
            PlayerPrefs.Save();
        }

        public static void SetNightMode(bool on)
        {
            PlayerPrefs.SetInt(NightModeKey, on ? 1 : 0);
            PlayerPrefs.Save();
        }

        /// <summary>Play the long BGM for the current scene: night track
        /// when night mode is on, otherwise lobby / table long BGM.
        /// Respects cy_music through AudioManager (muted stays silent).</summary>
        public static void PlaySceneBgm()
        {
            if (NightMode)
            {
                AudioManager.PlayBgmNightLong();
                return;
            }
            if (SceneManager.GetActiveScene().name == "Table") AudioManager.PlayBgmTableLong();
            else AudioManager.PlayBgmLobbyLong();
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
