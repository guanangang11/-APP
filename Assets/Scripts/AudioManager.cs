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
            var oldClip = _bgm.clip;
            if (oldClip == clip || (oldClip != null && oldClip.name == name))
            {
                // Same track already loaded (e.g. stopped, not playing):
                // just restart it; never unload the clip we are about
                // to play.
                _bgm.clip = clip;
                _bgm.volume = volume;
                _bgm.Play();
                return;
            }
            // Real track switch: stop the old clip before unloading it,
            // then release it so long BGM tracks do not pile up in
            // memory (audit M2). Only _bgm.clip is ever unloaded here;
            // SFX clips are loaded and played separately (PlayOneShot
            // above, SfxManager's own sources) and are never the BGM
            // source's clip, so they cannot be unloaded by this path.
            if (_bgm.isPlaying) _bgm.Stop();
            _bgm.clip = clip;
            _bgm.volume = volume;
            _bgm.Play();
            if (oldClip != null) Resources.UnloadAsset(oldClip);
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

        // ---- long background music, batch 4 (gen_bgm4.py, 8-10 min each, OGG) ----
        public const string BgmSpringBreeze = "bgm_spring_breeze";
        public const string BgmSummerRain = "bgm_summer_rain";
        public const string BgmAutumnMoon = "bgm_autumn_moon";
        public const string BgmWinterSnow = "bgm_winter_snow";
        public const string BgmTeahouse2 = "bgm_teahouse2";
        public const string BgmFestival2 = "bgm_festival2";
        public const string BgmDawn = "bgm_dawn";
        public const string BgmDusk = "bgm_dusk";
        public const string BgmRiverside = "bgm_riverside";
        public const string BgmBamboo = "bgm_bamboo";

        public static void PlayBgmSpringBreeze() => Instance?.PlayBgm(BgmSpringBreeze, 0.5f);
        public static void PlayBgmSummerRain() => Instance?.PlayBgm(BgmSummerRain, 0.45f);
        public static void PlayBgmAutumnMoon() => Instance?.PlayBgm(BgmAutumnMoon, 0.4f);
        public static void PlayBgmWinterSnow() => Instance?.PlayBgm(BgmWinterSnow, 0.35f);
        public static void PlayBgmTeahouse2() => Instance?.PlayBgm(BgmTeahouse2, 0.45f);
        public static void PlayBgmFestival2() => Instance?.PlayBgm(BgmFestival2, 0.5f);
        public static void PlayBgmDawn() => Instance?.PlayBgm(BgmDawn, 0.45f);
        public static void PlayBgmDusk() => Instance?.PlayBgm(BgmDusk, 0.45f);
        public static void PlayBgmRiverside() => Instance?.PlayBgm(BgmRiverside, 0.5f);
        public static void PlayBgmBamboo() => Instance?.PlayBgm(BgmBamboo, 0.5f);

        // ---- long background music, batch 5 (gen_bgm5.py, 8-10 min each, OGG) ----
        // Lobby rotation pool slots 10-19 (see PlayLobbyRotationBgm).
        public const string BgmMorningDew = "bgm_morning_dew";
        public const string BgmEveningGlow = "bgm_evening_glow";
        public const string BgmMountainMist = "bgm_mountain_mist";
        public const string BgmSeaWave = "bgm_sea_wave";
        public const string BgmForest = "bgm_forest";
        public const string BgmSnowfall = "bgm_snowfall";
        public const string BgmHarvest = "bgm_harvest";
        public const string BgmReunion = "bgm_reunion";
        public const string BgmWandering = "bgm_wandering";
        public const string BgmSerenity = "bgm_serenity";

        public static void PlayBgmMorningDew() => Instance?.PlayBgm(BgmMorningDew, 0.5f);
        public static void PlayBgmEveningGlow() => Instance?.PlayBgm(BgmEveningGlow, 0.45f);
        public static void PlayBgmMountainMist() => Instance?.PlayBgm(BgmMountainMist, 0.4f);
        public static void PlayBgmSeaWave() => Instance?.PlayBgm(BgmSeaWave, 0.5f);
        public static void PlayBgmForest() => Instance?.PlayBgm(BgmForest, 0.5f);
        public static void PlayBgmSnowfall() => Instance?.PlayBgm(BgmSnowfall, 0.35f);
        public static void PlayBgmHarvest() => Instance?.PlayBgm(BgmHarvest, 0.5f);
        public static void PlayBgmReunion() => Instance?.PlayBgm(BgmReunion, 0.5f);
        public static void PlayBgmWandering() => Instance?.PlayBgm(BgmWandering, 0.45f);
        public static void PlayBgmSerenity() => Instance?.PlayBgm(BgmSerenity, 0.35f);

        // ---- long background music, batch 6 (gen_bgm6.py, 8-10 min each, OGG) ----
        // Lobby rotation pool slots 20-29 (see PlayLobbyRotationBgm).
        public const string BgmSpringDawn = "bgm_spring_dawn";
        public const string BgmSummerNight = "bgm_summer_night";
        public const string BgmAutumnWind = "bgm_autumn_wind";
        public const string BgmWinterPlum = "bgm_winter_plum";
        public const string BgmLanternFestival = "bgm_lantern_festival";
        public const string BgmDragonBoat = "bgm_dragon_boat";
        public const string BgmMidAutumn = "bgm_mid_autumn";
        public const string BgmSpringFestival = "bgm_spring_festival";
        public const string BgmQingming = "bgm_qingming";
        public const string BgmDoubleNinth = "bgm_double_ninth";

        public static void PlayBgmSpringDawn() => Instance?.PlayBgm(BgmSpringDawn, 0.5f);
        public static void PlayBgmSummerNight() => Instance?.PlayBgm(BgmSummerNight, 0.45f);
        public static void PlayBgmAutumnWind() => Instance?.PlayBgm(BgmAutumnWind, 0.45f);
        public static void PlayBgmWinterPlum() => Instance?.PlayBgm(BgmWinterPlum, 0.45f);
        public static void PlayBgmLanternFestival() => Instance?.PlayBgm(BgmLanternFestival, 0.5f);
        public static void PlayBgmDragonBoat() => Instance?.PlayBgm(BgmDragonBoat, 0.5f);
        public static void PlayBgmMidAutumn() => Instance?.PlayBgm(BgmMidAutumn, 0.5f);
        public static void PlayBgmSpringFestival() => Instance?.PlayBgm(BgmSpringFestival, 0.5f);
        public static void PlayBgmQingming() => Instance?.PlayBgm(BgmQingming, 0.4f);
        public static void PlayBgmDoubleNinth() => Instance?.PlayBgm(BgmDoubleNinth, 0.45f);

        // ---- long background music, batch 7 (gen_bgm7.py, 8-10 min each, OGG) ----
        // Table rotation pool slots 10-19 (see PlayTableRotationBgm).
        public const string BgmAutumnRain = "bgm_autumn_rain";
        public const string BgmWinterWind = "bgm_winter_wind";
        public const string BgmSpringRain = "bgm_spring_rain";
        public const string BgmSummerBreeze = "bgm_summer_breeze";
        public const string BgmMoonlight = "bgm_moonlight";
        public const string BgmStarlight = "bgm_starlight";
        public const string BgmMorningMist = "bgm_morning_mist";
        public const string BgmEveningBreeze = "bgm_evening_breeze";
        public const string BgmRiverFlow = "bgm_river_flow";
        public const string BgmMountainSong = "bgm_mountain_song";

        public static void PlayBgmAutumnRain() => Instance?.PlayBgm(BgmAutumnRain, 0.45f);
        public static void PlayBgmWinterWind() => Instance?.PlayBgm(BgmWinterWind, 0.4f);
        public static void PlayBgmSpringRain() => Instance?.PlayBgm(BgmSpringRain, 0.5f);
        public static void PlayBgmSummerBreeze() => Instance?.PlayBgm(BgmSummerBreeze, 0.5f);
        public static void PlayBgmMoonlight() => Instance?.PlayBgm(BgmMoonlight, 0.4f);
        public static void PlayBgmStarlight() => Instance?.PlayBgm(BgmStarlight, 0.45f);
        public static void PlayBgmMorningMist() => Instance?.PlayBgm(BgmMorningMist, 0.4f);
        public static void PlayBgmEveningBreeze() => Instance?.PlayBgm(BgmEveningBreeze, 0.45f);
        public static void PlayBgmRiverFlow() => Instance?.PlayBgm(BgmRiverFlow, 0.5f);
        public static void PlayBgmMountainSong() => Instance?.PlayBgm(BgmMountainSong, 0.5f);

        // ---- long background music, batch 8 (gen_bgm8.py, 8-10 min each, OGG) ----
        // Table rotation pool slots 20-29 (see PlayTableRotationBgm).
        public const string BgmSpringSong = "bgm_spring_song";
        public const string BgmSummerSong = "bgm_summer_song";
        public const string BgmAutumnSong = "bgm_autumn_song";
        public const string BgmWinterSong = "bgm_winter_song";
        public const string BgmTeaCeremony = "bgm_tea_ceremony";
        public const string BgmCalligraphy = "bgm_calligraphy";
        public const string BgmPainting = "bgm_painting";
        public const string BgmChess = "bgm_chess";
        public const string BgmPoetry = "bgm_poetry";
        public const string BgmSword = "bgm_sword";

        public static void PlayBgmSpringSong() => Instance?.PlayBgm(BgmSpringSong, 0.5f);
        public static void PlayBgmSummerSong() => Instance?.PlayBgm(BgmSummerSong, 0.5f);
        public static void PlayBgmAutumnSong() => Instance?.PlayBgm(BgmAutumnSong, 0.45f);
        public static void PlayBgmWinterSong() => Instance?.PlayBgm(BgmWinterSong, 0.4f);
        public static void PlayBgmTeaCeremony() => Instance?.PlayBgm(BgmTeaCeremony, 0.4f);
        public static void PlayBgmCalligraphy() => Instance?.PlayBgm(BgmCalligraphy, 0.45f);
        public static void PlayBgmPainting() => Instance?.PlayBgm(BgmPainting, 0.45f);
        public static void PlayBgmChess() => Instance?.PlayBgm(BgmChess, 0.45f);
        public static void PlayBgmPoetry() => Instance?.PlayBgm(BgmPoetry, 0.45f);
        public static void PlayBgmSword() => Instance?.PlayBgm(BgmSword, 0.5f);

        // ---- long background music, batch 9 (gen_bgm9.py, 8-10 min each, OGG) ----
        // Direct-call only for now: not in either rotation pool (each pool
        // is exactly 30 slots). Swap in later by replacing a pool slot.
        public const string BgmFishing = "bgm_fishing";
        public const string BgmHiking = "bgm_hiking";
        public const string BgmGarden = "bgm_garden";
        public const string BgmPalace = "bgm_palace";
        public const string BgmTemple = "bgm_temple";
        public const string BgmMarket = "bgm_market";
        public const string BgmRiverTown = "bgm_river_town";
        public const string BgmBambooGrove2 = "bgm_bamboo_grove2";
        public const string BgmPlumGarden = "bgm_plum_garden";
        public const string BgmPeachGarden = "bgm_peach_garden";

        public static void PlayBgmFishing() => Instance?.PlayBgm(BgmFishing, 0.45f);
        public static void PlayBgmHiking() => Instance?.PlayBgm(BgmHiking, 0.5f);
        public static void PlayBgmGarden() => Instance?.PlayBgm(BgmGarden, 0.5f);
        public static void PlayBgmPalace() => Instance?.PlayBgm(BgmPalace, 0.5f);
        public static void PlayBgmTemple() => Instance?.PlayBgm(BgmTemple, 0.4f);
        public static void PlayBgmMarket() => Instance?.PlayBgm(BgmMarket, 0.5f);
        public static void PlayBgmRiverTown() => Instance?.PlayBgm(BgmRiverTown, 0.5f);
        public static void PlayBgmBambooGrove2() => Instance?.PlayBgm(BgmBambooGrove2, 0.45f);
        public static void PlayBgmPlumGarden() => Instance?.PlayBgm(BgmPlumGarden, 0.45f);
        public static void PlayBgmPeachGarden() => Instance?.PlayBgm(BgmPeachGarden, 0.5f);

        // ---- long background music, batch 10 (gen_bgm10.py, 8-10 min each, OGG) ----
        // Festival themes, second versions. Five tracks join the lobby
        // rotation pool at slots 30-34 (spring festival 2, lantern 2,
        // mid autumn 2, reunion 2, serenity 2) and five join the table
        // rotation pool at slots 30-34 (dragon boat 2, harvest 2,
        // wandering 2, qingming 2, double ninth 2); see
        // PlayLobbyRotationBgm / PlayTableRotationBgm. Volumes mirror the
        // first-version counterparts in batches 5 and 6.
        public const string BgmSpringFestival2 = "bgm_spring_festival2";
        public const string BgmLantern2 = "bgm_lantern2";
        public const string BgmDragonBoat2 = "bgm_dragon_boat2";
        public const string BgmMidAutumn2 = "bgm_mid_autumn2";
        public const string BgmQingming2 = "bgm_qingming2";
        public const string BgmDoubleNinth2 = "bgm_double_ninth2";
        public const string BgmHarvest2 = "bgm_harvest2";
        public const string BgmReunion2 = "bgm_reunion2";
        public const string BgmWandering2 = "bgm_wandering2";
        public const string BgmSerenity2 = "bgm_serenity2";

        public static void PlayBgmSpringFestival2() => Instance?.PlayBgm(BgmSpringFestival2, 0.5f);
        public static void PlayBgmLantern2() => Instance?.PlayBgm(BgmLantern2, 0.5f);
        public static void PlayBgmDragonBoat2() => Instance?.PlayBgm(BgmDragonBoat2, 0.5f);
        public static void PlayBgmMidAutumn2() => Instance?.PlayBgm(BgmMidAutumn2, 0.5f);
        public static void PlayBgmQingming2() => Instance?.PlayBgm(BgmQingming2, 0.4f);
        public static void PlayBgmDoubleNinth2() => Instance?.PlayBgm(BgmDoubleNinth2, 0.45f);
        public static void PlayBgmHarvest2() => Instance?.PlayBgm(BgmHarvest2, 0.5f);
        public static void PlayBgmReunion2() => Instance?.PlayBgm(BgmReunion2, 0.5f);
        public static void PlayBgmWandering2() => Instance?.PlayBgm(BgmWandering2, 0.45f);
        public static void PlayBgmSerenity2() => Instance?.PlayBgm(BgmSerenity2, 0.35f);

        // ---- long background music, batch 11 (gen_bgm11.py, 8-10 min each, OGG) ----
        // Landscape themes. Five tracks join the lobby rotation pool at
        // slots 35-39 (meadow, cascade, aurora, coastal, river delta)
        // and five join the table rotation pool at slots 35-39
        // (highland, desert night, volcano, glacier, canyon); see
        // PlayLobbyRotationBgm / PlayTableRotationBgm.
        public const string BgmRiverDelta = "bgm_river_delta";
        public const string BgmHighland = "bgm_highland";
        public const string BgmDesertNight = "bgm_desert_night";
        public const string BgmCoastal = "bgm_coastal";
        public const string BgmVolcano = "bgm_volcano";
        public const string BgmGlacier = "bgm_glacier";
        public const string BgmCanyon = "bgm_canyon";
        public const string BgmMeadow = "bgm_meadow";
        public const string BgmCascade = "bgm_cascade";
        public const string BgmAurora = "bgm_aurora";

        public static void PlayBgmRiverDelta() => Instance?.PlayBgm(BgmRiverDelta, 0.5f);
        public static void PlayBgmHighland() => Instance?.PlayBgm(BgmHighland, 0.45f);
        public static void PlayBgmDesertNight() => Instance?.PlayBgm(BgmDesertNight, 0.35f);
        public static void PlayBgmCoastal() => Instance?.PlayBgm(BgmCoastal, 0.5f);
        public static void PlayBgmVolcano() => Instance?.PlayBgm(BgmVolcano, 0.45f);
        public static void PlayBgmGlacier() => Instance?.PlayBgm(BgmGlacier, 0.4f);
        public static void PlayBgmCanyon() => Instance?.PlayBgm(BgmCanyon, 0.45f);
        public static void PlayBgmMeadow() => Instance?.PlayBgm(BgmMeadow, 0.5f);
        public static void PlayBgmCascade() => Instance?.PlayBgm(BgmCascade, 0.5f);
        public static void PlayBgmAurora() => Instance?.PlayBgm(BgmAurora, 0.35f);

        // ---- long background music, batch 12 (gen_bgm12.py, 8-10 min each, OGG) ----
        // Landscape themes, third series. First five join the lobby
        // rotation pool at slots 40-44 (coral reef, oasis, bamboo sea,
        // salt lake, lavender field) and last five join the table
        // rotation pool at slots 40-44 (maple valley, starry steppe,
        // thunder plains, misty fjord, ember forest); see
        // PlayLobbyRotationBgm / PlayTableRotationBgm.
        public const string BgmCoralReef = "bgm_coral_reef";
        public const string BgmOasis = "bgm_oasis";
        public const string BgmBambooSea = "bgm_bamboo_sea";
        public const string BgmSaltLake = "bgm_salt_lake";
        public const string BgmLavenderField = "bgm_lavender_field";
        public const string BgmMapleValley = "bgm_maple_valley";
        public const string BgmStarrySteppe = "bgm_starry_steppe";
        public const string BgmThunderPlains = "bgm_thunder_plains";
        public const string BgmMistyFjord = "bgm_misty_fjord";
        public const string BgmEmberForest = "bgm_ember_forest";

        public static void PlayBgmCoralReef() => Instance?.PlayBgm(BgmCoralReef, 0.5f);
        public static void PlayBgmOasis() => Instance?.PlayBgm(BgmOasis, 0.45f);
        public static void PlayBgmBambooSea() => Instance?.PlayBgm(BgmBambooSea, 0.5f);
        public static void PlayBgmSaltLake() => Instance?.PlayBgm(BgmSaltLake, 0.4f);
        public static void PlayBgmLavenderField() => Instance?.PlayBgm(BgmLavenderField, 0.45f);
        public static void PlayBgmMapleValley() => Instance?.PlayBgm(BgmMapleValley, 0.45f);
        public static void PlayBgmStarrySteppe() => Instance?.PlayBgm(BgmStarrySteppe, 0.4f);
        public static void PlayBgmThunderPlains() => Instance?.PlayBgm(BgmThunderPlains, 0.5f);
        public static void PlayBgmMistyFjord() => Instance?.PlayBgm(BgmMistyFjord, 0.35f);
        public static void PlayBgmEmberForest() => Instance?.PlayBgm(BgmEmberForest, 0.45f);

        // ---- long background music, batch 13 (gen_bgm13.py, 8-10 min each, OGG) ----
        // Landscape themes, fourth series. First five join the lobby
        // rotation pool at slots 45-49 (tea mountain, silk road, jade
        // lake, pearl coast, amber forest) and last five join the table
        // rotation pool at slots 45-49 (cloud sea, moon bay, sun field,
        // wind valley, frost lake); see PlayLobbyRotationBgm /
        // PlayTableRotationBgm.
        public const string BgmTeaMountain = "bgm_tea_mountain";
        public const string BgmSilkRoad = "bgm_silk_road";
        public const string BgmJadeLake = "bgm_jade_lake";
        public const string BgmPearlCoast = "bgm_pearl_coast";
        public const string BgmAmberForest = "bgm_amber_forest";
        public const string BgmCloudSea = "bgm_cloud_sea";
        public const string BgmMoonBay = "bgm_moon_bay";
        public const string BgmSunField = "bgm_sun_field";
        public const string BgmWindValley = "bgm_wind_valley";
        public const string BgmFrostLake = "bgm_frost_lake";

        public static void PlayBgmTeaMountain() => Instance?.PlayBgm(BgmTeaMountain, 0.45f);
        public static void PlayBgmSilkRoad() => Instance?.PlayBgm(BgmSilkRoad, 0.5f);
        public static void PlayBgmJadeLake() => Instance?.PlayBgm(BgmJadeLake, 0.5f);
        public static void PlayBgmPearlCoast() => Instance?.PlayBgm(BgmPearlCoast, 0.5f);
        public static void PlayBgmAmberForest() => Instance?.PlayBgm(BgmAmberForest, 0.45f);
        public static void PlayBgmCloudSea() => Instance?.PlayBgm(BgmCloudSea, 0.4f);
        public static void PlayBgmMoonBay() => Instance?.PlayBgm(BgmMoonBay, 0.4f);
        public static void PlayBgmSunField() => Instance?.PlayBgm(BgmSunField, 0.5f);
        public static void PlayBgmWindValley() => Instance?.PlayBgm(BgmWindValley, 0.45f);
        public static void PlayBgmFrostLake() => Instance?.PlayBgm(BgmFrostLake, 0.35f);

        // ---- long background music, batch 14 (gen_bgm14.py, 8-10 min each, OGG) ----
        // Garden and grove themes. First five join the lobby rotation
        // pool at slots 50-54 (willow pond, heron lake, cypress hill,
        // quince garden, walnut grove) and last five join the table
        // rotation pool at slots 50-54 (chestnut woods, mulberry field,
        // apricot spring, plum rain, cedar snow); see
        // PlayLobbyRotationBgm / PlayTableRotationBgm.
        public const string BgmWillowPond = "bgm_willow_pond";
        public const string BgmHeronLake = "bgm_heron_lake";
        public const string BgmCypressHill = "bgm_cypress_hill";
        public const string BgmQuinceGarden = "bgm_quince_garden";
        public const string BgmWalnutGrove = "bgm_walnut_grove";
        public const string BgmChestnutWoods = "bgm_chestnut_woods";
        public const string BgmMulberryField = "bgm_mulberry_field";
        public const string BgmApricotSpring = "bgm_apricot_spring";
        public const string BgmPlumRain = "bgm_plum_rain";
        public const string BgmCedarSnow = "bgm_cedar_snow";

        public static void PlayBgmWillowPond() => Instance?.PlayBgm(BgmWillowPond, 0.45f);
        public static void PlayBgmHeronLake() => Instance?.PlayBgm(BgmHeronLake, 0.5f);
        public static void PlayBgmCypressHill() => Instance?.PlayBgm(BgmCypressHill, 0.45f);
        public static void PlayBgmQuinceGarden() => Instance?.PlayBgm(BgmQuinceGarden, 0.5f);
        public static void PlayBgmWalnutGrove() => Instance?.PlayBgm(BgmWalnutGrove, 0.45f);
        public static void PlayBgmChestnutWoods() => Instance?.PlayBgm(BgmChestnutWoods, 0.45f);
        public static void PlayBgmMulberryField() => Instance?.PlayBgm(BgmMulberryField, 0.5f);
        public static void PlayBgmApricotSpring() => Instance?.PlayBgm(BgmApricotSpring, 0.5f);
        public static void PlayBgmPlumRain() => Instance?.PlayBgm(BgmPlumRain, 0.4f);
        public static void PlayBgmCedarSnow() => Instance?.PlayBgm(BgmCedarSnow, 0.35f);

        // ---- long background music, batch 15 (gen_bgm15.py, OGG) ----
        // Landscape themes, fifth series. All 10 scripted tracks are
        // now on disk (coral garden, deep sea, crane marsh, fern
        // gully, lotus rain, moon lake, orchid valley, pine slope,
        // quartz cave, velvet night). Direct-call only (batch 9
        // precedent): the rotation pools stay 55 + 55.
        public const string BgmCoralGarden = "bgm_coral_garden";
        public const string BgmDeepSea = "bgm_deep_sea";
        public const string BgmCraneMarsh = "bgm_crane_marsh";
        public const string BgmFernGully = "bgm_fern_gully";
        public const string BgmLotusRain = "bgm_lotus_rain";
        public const string BgmMoonLake = "bgm_moon_lake";
        public const string BgmOrchidValley = "bgm_orchid_valley";
        public const string BgmPineSlope = "bgm_pine_slope";
        public const string BgmQuartzCave = "bgm_quartz_cave";
        public const string BgmVelvetNight = "bgm_velvet_night";

        public static void PlayBgmCoralGarden() => Instance?.PlayBgm(BgmCoralGarden, 0.5f);
        public static void PlayBgmDeepSea() => Instance?.PlayBgm(BgmDeepSea, 0.35f);
        public static void PlayBgmCraneMarsh() => Instance?.PlayBgm(BgmCraneMarsh, 0.5f);
        public static void PlayBgmFernGully() => Instance?.PlayBgm(BgmFernGully, 0.45f);
        public static void PlayBgmLotusRain() => Instance?.PlayBgm(BgmLotusRain, 0.45f);
        public static void PlayBgmMoonLake() => Instance?.PlayBgm(BgmMoonLake, 0.4f);
        public static void PlayBgmOrchidValley() => Instance?.PlayBgm(BgmOrchidValley, 0.5f);
        public static void PlayBgmPineSlope() => Instance?.PlayBgm(BgmPineSlope, 0.45f);
        public static void PlayBgmQuartzCave() => Instance?.PlayBgm(BgmQuartzCave, 0.35f);
        public static void PlayBgmVelvetNight() => Instance?.PlayBgm(BgmVelvetNight, 0.35f);

        // ---- long background music, batch 16 (gen_bgm16.py, OGG) ----
        // Landscape themes, sixth series. All 10 scripted tracks are
        // now on disk (highland 2, salt flat, birch wood, fern hollow,
        // glacier lake, heather moor, mist ridge, poppy field, reed
        // bank, sand dune). Direct-call only.
        public const string BgmHighland2 = "bgm_highland2";
        public const string BgmSaltFlat = "bgm_salt_flat";
        public const string BgmBirchWood = "bgm_birch_wood";
        public const string BgmFernHollow = "bgm_fern_hollow";
        public const string BgmGlacierLake = "bgm_glacier_lake";
        public const string BgmHeatherMoor = "bgm_heather_moor";
        public const string BgmMistRidge = "bgm_mist_ridge";
        public const string BgmPoppyField = "bgm_poppy_field";
        public const string BgmReedBank = "bgm_reed_bank";
        public const string BgmSandDune = "bgm_sand_dune";

        public static void PlayBgmHighland2() => Instance?.PlayBgm(BgmHighland2, 0.45f);
        public static void PlayBgmSaltFlat() => Instance?.PlayBgm(BgmSaltFlat, 0.4f);
        public static void PlayBgmBirchWood() => Instance?.PlayBgm(BgmBirchWood, 0.5f);
        public static void PlayBgmFernHollow() => Instance?.PlayBgm(BgmFernHollow, 0.45f);
        public static void PlayBgmGlacierLake() => Instance?.PlayBgm(BgmGlacierLake, 0.4f);
        public static void PlayBgmHeatherMoor() => Instance?.PlayBgm(BgmHeatherMoor, 0.45f);
        public static void PlayBgmMistRidge() => Instance?.PlayBgm(BgmMistRidge, 0.35f);
        public static void PlayBgmPoppyField() => Instance?.PlayBgm(BgmPoppyField, 0.5f);
        public static void PlayBgmReedBank() => Instance?.PlayBgm(BgmReedBank, 0.45f);
        public static void PlayBgmSandDune() => Instance?.PlayBgm(BgmSandDune, 0.4f);

        // ---- long background music, batch 17 (gen_bgm17.py, OGG) ----
        // Festival special. All 6 new tracks are on disk (harvest
        // moon, new year eve, qixi, spring festival 3, temple fair,
        // winter solstice). The script also names four older festival
        // tracks (double ninth, dragon boat 2, lantern festival, mid
        // autumn 2) that were already wired in batches 6 and 10; they
        // are not redeclared here. Direct-call only for now.
        public const string BgmHarvestMoon = "bgm_harvest_moon";
        public const string BgmNewYearEve = "bgm_new_year_eve";
        public const string BgmQixi = "bgm_qixi";
        public const string BgmSpringFestival3 = "bgm_spring_festival3";
        public const string BgmTempleFair = "bgm_temple_fair";
        public const string BgmWinterSolstice = "bgm_winter_solstice";

        public static void PlayBgmHarvestMoon() => Instance?.PlayBgm(BgmHarvestMoon, 0.5f);
        public static void PlayBgmNewYearEve() => Instance?.PlayBgm(BgmNewYearEve, 0.5f);
        public static void PlayBgmQixi() => Instance?.PlayBgm(BgmQixi, 0.45f);
        public static void PlayBgmSpringFestival3() => Instance?.PlayBgm(BgmSpringFestival3, 0.5f);
        public static void PlayBgmTempleFair() => Instance?.PlayBgm(BgmTempleFair, 0.5f);
        public static void PlayBgmWinterSolstice() => Instance?.PlayBgm(BgmWinterSolstice, 0.4f);

        // ---- long background music, batch 18 (gen_bgm18.py, OGG) ----
        // Landscape themes, seventh series. All 10 scripted tracks are
        // now on disk (savanna, tundra, bamboo rain 2, cloud forest,
        // delta, fjord light, heron bay, monsoon, oasis night, plum
        // snow). Direct-call only.
        public const string BgmSavanna = "bgm_savanna";
        public const string BgmTundra = "bgm_tundra";
        public const string BgmBambooRain2 = "bgm_bamboo_rain2";
        public const string BgmCloudForest = "bgm_cloud_forest";
        public const string BgmDelta = "bgm_delta";
        public const string BgmFjordLight = "bgm_fjord_light";
        public const string BgmHeronBay = "bgm_heron_bay";
        public const string BgmMonsoon = "bgm_monsoon";
        public const string BgmOasisNight = "bgm_oasis_night";
        public const string BgmPlumSnow = "bgm_plum_snow";

        public static void PlayBgmSavanna() => Instance?.PlayBgm(BgmSavanna, 0.5f);
        public static void PlayBgmTundra() => Instance?.PlayBgm(BgmTundra, 0.35f);
        public static void PlayBgmBambooRain2() => Instance?.PlayBgm(BgmBambooRain2, 0.45f);
        public static void PlayBgmCloudForest() => Instance?.PlayBgm(BgmCloudForest, 0.4f);
        public static void PlayBgmDelta() => Instance?.PlayBgm(BgmDelta, 0.5f);
        public static void PlayBgmFjordLight() => Instance?.PlayBgm(BgmFjordLight, 0.45f);
        public static void PlayBgmHeronBay() => Instance?.PlayBgm(BgmHeronBay, 0.5f);
        public static void PlayBgmMonsoon() => Instance?.PlayBgm(BgmMonsoon, 0.5f);
        public static void PlayBgmOasisNight() => Instance?.PlayBgm(BgmOasisNight, 0.35f);
        public static void PlayBgmPlumSnow() => Instance?.PlayBgm(BgmPlumSnow, 0.4f);

        // ---- long background music, batch 19 (gen_bgm19.py, OGG) ----
        // City-life themes. All 10 scripted tracks are now on disk
        // (old street, teahouse dawn, bookstore, harbor lights,
        // morning market, night market 2, rainy cafe, river port,
        // rooftop garden, tram ride). Direct-call only.
        public const string BgmOldStreet = "bgm_old_street";
        public const string BgmTeahouseDawn = "bgm_teahouse_dawn";
        public const string BgmBookstore = "bgm_bookstore";
        public const string BgmHarborLights = "bgm_harbor_lights";
        public const string BgmMorningMarket = "bgm_morning_market";
        public const string BgmNightMarket2 = "bgm_night_market2";
        public const string BgmRainyCafe = "bgm_rainy_cafe";
        public const string BgmRiverPort = "bgm_river_port";
        public const string BgmRooftopGarden = "bgm_rooftop_garden";
        public const string BgmTramRide = "bgm_tram_ride";

        public static void PlayBgmOldStreet() => Instance?.PlayBgm(BgmOldStreet, 0.45f);
        public static void PlayBgmTeahouseDawn() => Instance?.PlayBgm(BgmTeahouseDawn, 0.45f);
        public static void PlayBgmBookstore() => Instance?.PlayBgm(BgmBookstore, 0.35f);
        public static void PlayBgmHarborLights() => Instance?.PlayBgm(BgmHarborLights, 0.4f);
        public static void PlayBgmMorningMarket() => Instance?.PlayBgm(BgmMorningMarket, 0.5f);
        public static void PlayBgmNightMarket2() => Instance?.PlayBgm(BgmNightMarket2, 0.5f);
        public static void PlayBgmRainyCafe() => Instance?.PlayBgm(BgmRainyCafe, 0.4f);
        public static void PlayBgmRiverPort() => Instance?.PlayBgm(BgmRiverPort, 0.5f);
        public static void PlayBgmRooftopGarden() => Instance?.PlayBgm(BgmRooftopGarden, 0.5f);
        public static void PlayBgmTramRide() => Instance?.PlayBgm(BgmTramRide, 0.45f);

        // ---- short loop BGM pool (Audio/Loops/loop_*.ogg) ----
        // Short seamless loops cut from the long tracks (the original
        // game's style: a ~45 s loop instead of a 9-minute piece, and
        // under 1.2 MB each instead of ~11 MB). Two lists of 10:
        // lobby (bright / festive) and table (calm), grouped exactly
        // as in BGM_LOOPS.md; all 20 loop files are on disk. The
        // long-track pools above are untouched; callers choose loops
        // or long tracks.
        // Note: loop names carry the "Loops/" prefix because PlayBgm
        // loads "Audio/" + name. A side effect is that the same-track
        // early return in PlayBgm (which compares clip.name, the bare
        // file name) does not fire for loops; a repeated call reloads
        // the cached clip and restarts it instead of unloading
        // anything, which is harmless.
        public static readonly string[] LobbyLoopTracks =
        {
            "Loops/loop_lobby2_cheerful",
            "Loops/loop_festival",
            "Loops/loop_celebration2",
            "Loops/loop_market",
            "Loops/loop_spring_festival",
            "Loops/loop_harvest",
            "Loops/loop_spring_breeze",
            "Loops/loop_morning_light",
            "Loops/loop_teahouse",
            "Loops/loop_peach_garden",
        };

        public static readonly string[] TableLoopTracks =
        {
            "Loops/loop_serenity",
            "Loops/loop_bamboo",
            "Loops/loop_tea_ceremony",
            "Loops/loop_river",
            "Loops/loop_moonlight",
            "Loops/loop_chess",
            "Loops/loop_calligraphy",
            "Loops/loop_landscape",
            "Loops/loop_painting",
            "Loops/loop_evening_breeze",
        };

        public static int LoopPoolSize => LobbyLoopTracks.Length + TableLoopTracks.Length;

        /// <summary>Play a short loop from the combined loop pool
        /// (lobby list first, then the table list), index modulo the
        /// pool size, negative-safe. Volume 0.45.</summary>
        public static void PlayBgmLoop(int index)
        {
            int size = LoopPoolSize;
            if (size <= 0) return;
            int slot = index % size;
            if (slot < 0) slot += size;
            string name = slot < LobbyLoopTracks.Length
                ? LobbyLoopTracks[slot]
                : TableLoopTracks[slot - LobbyLoopTracks.Length];
            Instance?.PlayBgm(name, 0.45f);
        }

        /// <summary>Play a short loop from the lobby loop list,
        /// index modulo the list size, negative-safe. Volume 0.5,
        /// matching the lobby long tracks.</summary>
        public static void PlayLobbyLoopBgm(int index)
        {
            if (LobbyLoopTracks.Length <= 0) return;
            int slot = index % LobbyLoopTracks.Length;
            if (slot < 0) slot += LobbyLoopTracks.Length;
            Instance?.PlayBgm(LobbyLoopTracks[slot], 0.5f);
        }

        /// <summary>Play a short loop from the table loop list,
        /// index modulo the list size, negative-safe. Volume 0.4,
        /// matching the table long tracks.</summary>
        public static void PlayTableLoopBgm(int index)
        {
            if (TableLoopTracks.Length <= 0) return;
            int slot = index % TableLoopTracks.Length;
            if (slot < 0) slot += TableLoopTracks.Length;
            Instance?.PlayBgm(TableLoopTracks[slot], 0.4f);
        }

        // ---- BGM rotation pools (110 rotation tracks: lobby 55 + table 55) ----
        // Each pool is 55 slots, keyed on BackgroundPrefs.BgmTurn
        // (cy_bgm_turn, +1 per game) modulo the pool size. Slots 0-9 of
        // each pool are the previous 10-track pools, in the old order, so
        // turns 0-9 still play exactly the same tracks as before; slots
        // 10-29 are the batch 5-8 additions, slots 30-34 are batch 10,
        // slots 35-39 are batch 11, and slots 40-54 are batches 12-14
        // (five per batch, in list order; see the batch sections above).
        // BackgroundPrefs now calls PlayLobbyRotationBgm /
        // PlayTableRotationBgm directly (the old `BgmTurn % 10`
        // switches are gone); night mode and match focus
        // (PlayBgmNightLong / PlayBgmMatchFocus) are untouched and keep
        // winning over rotation, as before.
        public const int LobbyRotationPoolSize = 55;
        public const int TableRotationPoolSize = 55;

        /// <summary>Lobby pool, 55 tracks: slots 0-9 the old lobby pool
        /// (lobby long, lobby cheerful, morning light, afternoon, moon
        /// night, landscape, river, celebration 2, classic, modern),
        /// slots 10-19 batch 5, slots 20-29 batch 6, slots 30-34 batch
        /// 10 (spring festival 2, lantern 2, mid autumn 2, reunion 2,
        /// serenity 2), slots 35-39 batch 11 (meadow, cascade, aurora,
        /// coastal, river delta), slots 40-44 batch 12 first five
        /// (coral reef, oasis, bamboo sea, salt lake, lavender field),
        /// slots 45-49 batch 13 first five (tea mountain, silk road,
        /// jade lake, pearl coast, amber forest), slots 50-54 batch 14
        /// first five (willow pond, heron lake, cypress hill, quince
        /// garden, walnut grove).</summary>
        public static void PlayLobbyRotationBgm()
        {
            int slot = BackgroundPrefs.BgmTurn % LobbyRotationPoolSize;
            if (slot < 0) slot += LobbyRotationPoolSize;
            switch (slot)
            {
                case 1: PlayBgmLobby2Cheerful(); return;
                case 2: PlayBgmMorningLight(); return;
                case 3: PlayBgmAfternoon(); return;
                case 4: PlayBgmMoonNight(); return;
                case 5: PlayBgmLandscape(); return;
                case 6: PlayBgmRiver(); return;
                case 7: PlayBgmCelebration2(); return;
                case 8: PlayBgmClassic(); return;
                case 9: PlayBgmModern(); return;
                case 10: PlayBgmMorningDew(); return;
                case 11: PlayBgmEveningGlow(); return;
                case 12: PlayBgmMountainMist(); return;
                case 13: PlayBgmSeaWave(); return;
                case 14: PlayBgmForest(); return;
                case 15: PlayBgmSnowfall(); return;
                case 16: PlayBgmHarvest(); return;
                case 17: PlayBgmReunion(); return;
                case 18: PlayBgmWandering(); return;
                case 19: PlayBgmSerenity(); return;
                case 20: PlayBgmSpringDawn(); return;
                case 21: PlayBgmSummerNight(); return;
                case 22: PlayBgmAutumnWind(); return;
                case 23: PlayBgmWinterPlum(); return;
                case 24: PlayBgmLanternFestival(); return;
                case 25: PlayBgmDragonBoat(); return;
                case 26: PlayBgmMidAutumn(); return;
                case 27: PlayBgmSpringFestival(); return;
                case 28: PlayBgmQingming(); return;
                case 29: PlayBgmDoubleNinth(); return;
                case 30: PlayBgmSpringFestival2(); return;
                case 31: PlayBgmLantern2(); return;
                case 32: PlayBgmMidAutumn2(); return;
                case 33: PlayBgmReunion2(); return;
                case 34: PlayBgmSerenity2(); return;
                case 35: PlayBgmMeadow(); return;
                case 36: PlayBgmCascade(); return;
                case 37: PlayBgmAurora(); return;
                case 38: PlayBgmCoastal(); return;
                case 39: PlayBgmRiverDelta(); return;
                case 40: PlayBgmCoralReef(); return;
                case 41: PlayBgmOasis(); return;
                case 42: PlayBgmBambooSea(); return;
                case 43: PlayBgmSaltLake(); return;
                case 44: PlayBgmLavenderField(); return;
                case 45: PlayBgmTeaMountain(); return;
                case 46: PlayBgmSilkRoad(); return;
                case 47: PlayBgmJadeLake(); return;
                case 48: PlayBgmPearlCoast(); return;
                case 49: PlayBgmAmberForest(); return;
                case 50: PlayBgmWillowPond(); return;
                case 51: PlayBgmHeronLake(); return;
                case 52: PlayBgmCypressHill(); return;
                case 53: PlayBgmQuinceGarden(); return;
                case 54: PlayBgmWalnutGrove(); return;
                default: PlayBgmLobbyLong(); return;
            }
        }

        /// <summary>Table pool, 55 tracks: slots 0-9 the old table pool
        /// (table long, table tense, modern, river, landscape, morning
        /// light, classic, afternoon, celebration 2, moon night), slots
        /// 10-19 batch 7, slots 20-29 batch 8, slots 30-34 batch 10
        /// (dragon boat 2, harvest 2, wandering 2, qingming 2, double
        /// ninth 2), slots 35-39 batch 11 (highland, desert night,
        /// volcano, glacier, canyon), slots 40-44 batch 12 last five
        /// (maple valley, starry steppe, thunder plains, misty fjord,
        /// ember forest), slots 45-49 batch 13 last five (cloud sea,
        /// moon bay, sun field, wind valley, frost lake), slots 50-54
        /// batch 14 last five (chestnut woods, mulberry field, apricot
        /// spring, plum rain, cedar snow). Match focus still plays
        /// bgm_match_focus instead of this pool (BackgroundPrefs).</summary>
        public static void PlayTableRotationBgm()
        {
            int slot = BackgroundPrefs.BgmTurn % TableRotationPoolSize;
            if (slot < 0) slot += TableRotationPoolSize;
            switch (slot)
            {
                case 1: PlayBgmTable2Tense(); return;
                case 2: PlayBgmModern(); return;
                case 3: PlayBgmRiver(); return;
                case 4: PlayBgmLandscape(); return;
                case 5: PlayBgmMorningLight(); return;
                case 6: PlayBgmClassic(); return;
                case 7: PlayBgmAfternoon(); return;
                case 8: PlayBgmCelebration2(); return;
                case 9: PlayBgmMoonNight(); return;
                case 10: PlayBgmAutumnRain(); return;
                case 11: PlayBgmWinterWind(); return;
                case 12: PlayBgmSpringRain(); return;
                case 13: PlayBgmSummerBreeze(); return;
                case 14: PlayBgmMoonlight(); return;
                case 15: PlayBgmStarlight(); return;
                case 16: PlayBgmMorningMist(); return;
                case 17: PlayBgmEveningBreeze(); return;
                case 18: PlayBgmRiverFlow(); return;
                case 19: PlayBgmMountainSong(); return;
                case 20: PlayBgmSpringSong(); return;
                case 21: PlayBgmSummerSong(); return;
                case 22: PlayBgmAutumnSong(); return;
                case 23: PlayBgmWinterSong(); return;
                case 24: PlayBgmTeaCeremony(); return;
                case 25: PlayBgmCalligraphy(); return;
                case 26: PlayBgmPainting(); return;
                case 27: PlayBgmChess(); return;
                case 28: PlayBgmPoetry(); return;
                case 29: PlayBgmSword(); return;
                case 30: PlayBgmDragonBoat2(); return;
                case 31: PlayBgmHarvest2(); return;
                case 32: PlayBgmWandering2(); return;
                case 33: PlayBgmQingming2(); return;
                case 34: PlayBgmDoubleNinth2(); return;
                case 35: PlayBgmHighland(); return;
                case 36: PlayBgmDesertNight(); return;
                case 37: PlayBgmVolcano(); return;
                case 38: PlayBgmGlacier(); return;
                case 39: PlayBgmCanyon(); return;
                case 40: PlayBgmMapleValley(); return;
                case 41: PlayBgmStarrySteppe(); return;
                case 42: PlayBgmThunderPlains(); return;
                case 43: PlayBgmMistyFjord(); return;
                case 44: PlayBgmEmberForest(); return;
                case 45: PlayBgmCloudSea(); return;
                case 46: PlayBgmMoonBay(); return;
                case 47: PlayBgmSunField(); return;
                case 48: PlayBgmWindValley(); return;
                case 49: PlayBgmFrostLake(); return;
                case 50: PlayBgmChestnutWoods(); return;
                case 51: PlayBgmMulberryField(); return;
                case 52: PlayBgmApricotSpring(); return;
                case 53: PlayBgmPlumRain(); return;
                case 54: PlayBgmCedarSnow(); return;
                default: PlayBgmTableLong(); return;
            }
        }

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
