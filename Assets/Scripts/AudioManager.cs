using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChuanYue.App
{
    /// <summary>Audio for the clone: sound effects + looping BGM, all
    /// procedurally generated WAVs under Resources/Audio (no original
    /// audio copied). Singleton, created lazily on first use, survives
    /// scene loads. Every clip load has a null fallback: missing audio is
    /// silent, never an error, so audio can never break the build.
    /// Preferences (keys already used by the settings panel):
    /// cy_sfx = sound effects on/off (default 1),
    /// cy_music = music on/off (default 1).
    /// The scenes ship no AudioListener, so this manager adds one when
    /// none exists and yields it if a later scene brings its own.</summary>
    public class AudioManager : MonoBehaviour
    {
        public const string SfxKey = "cy_sfx";
        public const string BgmKey = "cy_music";

        public const string LobbyBgm = "lobby_bgm";
        public const string TableBgm = "table_bgm";

        private static AudioManager _instance;
        private static bool _quitting;

        private AudioSource _sfx;
        private AudioSource _bgm;
        private AudioListener _ownListener;
        private string _wantedBgm;
        private float _bgmVolume = 0.5f;

        public static bool SfxEnabled => PlayerPrefs.GetInt(SfxKey, 1) == 1;
        public static bool BgmEnabled => PlayerPrefs.GetInt(BgmKey, 1) == 1;

        public static AudioManager Instance
        {
            get
            {
                if (_instance == null && !_quitting)
                {
                    var go = new GameObject("AudioManager");
                    _instance = go.AddComponent<AudioManager>();
                }
                return _instance;
            }
        }

        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
            _sfx = gameObject.AddComponent<AudioSource>();
            _sfx.playOnAwake = false;
            _bgm = gameObject.AddComponent<AudioSource>();
            _bgm.playOnAwake = false;
            _bgm.loop = true;
            EnsureListener();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        void OnApplicationQuit()
        {
            _quitting = true;
        }

        // The Hall / Table scenes ship no AudioListener; without one nothing
        // is heard. Prefer a listener the scene already has; only add our
        // own when none exists, and yield it if a later scene brings one.
        private void EnsureListener()
        {
            if (FindObjectOfType<AudioListener>() != null) return;
            _ownListener = gameObject.AddComponent<AudioListener>();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            var listeners = FindObjectsOfType<AudioListener>();
            if (_ownListener != null && listeners.Length > 1)
            {
                Destroy(_ownListener);
                _ownListener = null;
            }
            else if (listeners.Length == 0)
            {
                EnsureListener();
            }
        }

        private static AudioClip LoadClip(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            return Resources.Load<AudioClip>("Audio/" + name);
        }

        private void PlaySfx(string name, float volume = 1f)
        {
            if (!SfxEnabled || _sfx == null) return;
            var clip = LoadClip(name);
            if (clip == null) return; // missing clip: stay silent
            _sfx.PlayOneShot(clip, volume);
        }

        private void PlayBgm(string name, float volume)
        {
            _wantedBgm = name;
            _bgmVolume = volume;
            if (_bgm == null) return;
            if (!BgmEnabled || string.IsNullOrEmpty(name))
            {
                _bgm.Stop();
                return;
            }
            if (_bgm.isPlaying && _bgm.clip != null && _bgm.clip.name == name)
                return;
            var clip = LoadClip(name);
            if (clip == null)
            {
                _bgm.Stop();
                return; // missing clip: stay silent
            }
            _bgm.clip = clip;
            _bgm.volume = volume;
            _bgm.Play();
        }

        // ---- sound effects (static API for UI / game code) ----
        public static void PlayClick() => Instance?.PlaySfx("button_click", 0.9f);
        public static void PlayTile() => Instance?.PlaySfx("tile_click", 1f);
        public static void PlayTilePick() => Instance?.PlaySfx("tile_pick", 1f);
        public static void PlayPeng() => Instance?.PlaySfx("peng", 1f);
        public static void PlayGang() => Instance?.PlaySfx("gang", 1f);
        public static void PlayHu() => Instance?.PlaySfx("hu", 1f);
        public static void PlayWin() => Instance?.PlaySfx("win", 1f);
        public static void PlayLose() => Instance?.PlaySfx("lose", 1f);
        public static void PlayDeal() => Instance?.PlaySfx("deal", 1f);
        public static void PlayCountdown() => Instance?.PlaySfx("countdown", 1f);
        public static void PlayCoin() => Instance?.PlaySfx("coin", 1f);
        public static void PlayChatPop() => Instance?.PlaySfx("chat_pop", 0.9f);

        // ---- second-batch sound effects (gen_audio2.py) ----
        public static void PlayDeal2() => Instance?.PlaySfx("deal2", 1f);
        public static void PlayDraw() => Instance?.PlaySfx("draw", 1f);
        public static void PlayDiscard() => Instance?.PlaySfx("discard", 1f);
        public static void PlayChi() => Instance?.PlaySfx("chi", 1f);
        public static void PlayPeng2() => Instance?.PlaySfx("peng2", 1f);
        public static void PlayGang2() => Instance?.PlaySfx("gang2", 1f);
        public static void PlayHu2() => Instance?.PlaySfx("hu2", 1f);
        public static void PlayWin2() => Instance?.PlaySfx("win2", 1f);
        public static void PlayLose2() => Instance?.PlaySfx("lose2", 1f);
        public static void PlayButton2() => Instance?.PlaySfx("button2", 0.9f);
        public static void PlayLevelUp() => Instance?.PlaySfx("levelup", 1f);
        public static void PlayTaskComplete() => Instance?.PlaySfx("task_complete", 1f);

        // ---- background music ----
        public static void PlayBgmLobby() => Instance?.PlayBgm(LobbyBgm, 0.5f);
        public static void PlayBgmTable() => Instance?.PlayBgm(TableBgm, 0.4f);

        // ---- long background music (gen_bgm.py, 6-10 min each) ----
        public const string BgmLobbyLong = "bgm_lobby_long";
        public const string BgmTableLong = "bgm_table_long";
        public const string BgmWinLong = "bgm_win_long";
        public const string BgmNightLong = "bgm_night_long";

        public static void PlayBgmLobbyLong() => Instance?.PlayBgm(BgmLobbyLong, 0.5f);
        public static void PlayBgmTableLong() => Instance?.PlayBgm(BgmTableLong, 0.4f);
        public static void PlayBgmWinLong() => Instance?.PlayBgm(BgmWinLong, 0.5f);
        public static void PlayBgmNightLong() => Instance?.PlayBgm(BgmNightLong, 0.35f);

        // ---- long background music, batch 2 (gen_bgm2.py, 8-10 min each, OGG) ----
        public const string BgmLobby2Cheerful = "bgm_lobby2_cheerful";
        public const string BgmTable2Tense = "bgm_table2_tense";
        public const string BgmFestival = "bgm_festival";
        public const string BgmRainNight = "bgm_rain_night";
        public const string BgmTeahouse = "bgm_teahouse";
        public const string BgmMatchFocus = "bgm_match_focus";

        public static void PlayBgmLobby2Cheerful() => Instance?.PlayBgm(BgmLobby2Cheerful, 0.5f);
        public static void PlayBgmTable2Tense() => Instance?.PlayBgm(BgmTable2Tense, 0.4f);
        public static void PlayBgmFestival() => Instance?.PlayBgm(BgmFestival, 0.5f);
        public static void PlayBgmRainNight() => Instance?.PlayBgm(BgmRainNight, 0.35f);
        public static void PlayBgmTeahouse() => Instance?.PlayBgm(BgmTeahouse, 0.45f);
        public static void PlayBgmMatchFocus() => Instance?.PlayBgm(BgmMatchFocus, 0.4f);

        // ---- long background music, batch 3 (gen_bgm3.py, 8-10 min each, OGG) ----
        public const string BgmMorningLight = "bgm_morning_light";
        public const string BgmAfternoon = "bgm_afternoon";
        public const string BgmMoonNight = "bgm_moon_night";
        public const string BgmLandscape = "bgm_landscape";
        public const string BgmRiver = "bgm_river";
        public const string BgmCelebration2 = "bgm_celebration2";
        public const string BgmClassic = "bgm_classic";
        public const string BgmModern = "bgm_modern";

        public static void PlayBgmMorningLight() => Instance?.PlayBgm(BgmMorningLight, 0.5f);
        public static void PlayBgmAfternoon() => Instance?.PlayBgm(BgmAfternoon, 0.45f);
        public static void PlayBgmMoonNight() => Instance?.PlayBgm(BgmMoonNight, 0.35f);
        public static void PlayBgmLandscape() => Instance?.PlayBgm(BgmLandscape, 0.5f);
        public static void PlayBgmRiver() => Instance?.PlayBgm(BgmRiver, 0.5f);
        public static void PlayBgmCelebration2() => Instance?.PlayBgm(BgmCelebration2, 0.5f);
        public static void PlayBgmClassic() => Instance?.PlayBgm(BgmClassic, 0.45f);
        public static void PlayBgmModern() => Instance?.PlayBgm(BgmModern, 0.45f);

        public static void StopBgm()
        {
            var m = Instance;
            if (m == null) return;
            m._wantedBgm = null;
            if (m._bgm != null) m._bgm.Stop();
        }

        /// <summary>Re-apply the music preference to the wanted track, e.g.
        /// after the settings panel toggles cy_music.</summary>
        public static void RefreshBgm()
        {
            var m = Instance;
            if (m == null || string.IsNullOrEmpty(m._wantedBgm)) return;
            m.PlayBgm(m._wantedBgm, m._bgmVolume);
        }

        public static void SetSfxEnabled(bool on)
        {
            PlayerPrefs.SetInt(SfxKey, on ? 1 : 0);
            PlayerPrefs.Save();
        }

        public static void SetBgmEnabled(bool on)
        {
            PlayerPrefs.SetInt(BgmKey, on ? 1 : 0);
            PlayerPrefs.Save();
            RefreshBgm();
        }
    }
}
