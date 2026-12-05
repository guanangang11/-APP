using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ChuanYue.App
{
    /// <summary>Asynchronous scene loading with a real loading screen
    /// (fixes audit M5: all scene switches were synchronous LoadScene calls
    /// that froze the main thread for seconds on low-end phones).
    ///
    /// Usage: SceneLoader.LoadTable(); / SceneLoader.LoadHall(); /
    /// SceneLoader.LoadScene("Table"); — optionally pass
    /// onProgress (0..1) and onComplete callbacks.
    ///
    /// The overlay shows a loading background picked for the target scene
    /// plus a REAL progress bar driven by AsyncOperation.progress.
    /// The bar baked into the bottom of every LoadingArt image is decorative
    /// only (see LoadingArt.cs) and is never used as progress.
    ///
    /// Background picking (see PickBackground): an active festival
    /// (FestivalEvent.Current) with a matching LoadingArt.FestivalBg image
    /// wins first. Otherwise the art rotates inside a per-scene group of
    /// LoadingArt.SceneBg indices — hall variants for the hall, table
    /// variants for the table, and a general pool for everything else —
    /// seeded by the calendar date so the pick is stable for the whole day
    /// and changes overnight. The general pool also folds in the splash
    /// rotation: LoadingArt.Splash plus the ModeArt Loading5/6/7/8 splash
    /// entries. The explicit-index LoadScene overload bypasses all of this
    /// and always shows exactly the SceneBg index it was given.
    ///
    /// The overlay lives on a DontDestroyOnLoad host so it survives the
    /// scene swap, blocks input while loading, and hides itself when the
    /// new scene is active. Existing synchronous call sites are NOT changed
    /// by this class; migration is listed in hidden_files/SCENE_LOADER.md.</summary>
    public static class SceneLoader
    {
        /// <summary>True while an async load is in flight. Extra Load calls
        /// made during a load are ignored.</summary>
        public static bool IsLoading { get; private set; }

        /// <summary>Normalised progress of the current (or last) load, 0..1.
        /// AsyncOperation.progress caps at 0.9 before activation, so this is
        /// progress / 0.9 while loading and exactly 1 when done.</summary>
        public static float CurrentProgress { get; private set; }

        private static SceneLoaderHost _host;
        private static GameObject _overlay;
        private static Image _fill;
        private static Text _percentText;
        private static Action<float> _onProgress;
        private static Action _onComplete;

        // LoadingArt.SceneBg rotation groups (see LoadingArt.cs). Hall and
        // table each rotate over their four scene variants; every other
        // SceneBg index forms the general group.
        private static readonly int[] HallBgPool = { 0, 13, 21, 29 };
        private static readonly int[] TableBgPool = { 1, 14, 22, 30 };
        private static readonly int[] GeneralBgPool =
        {
            2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 15,
            16, 17, 18, 19, 20, 23, 24, 25, 26, 27, 28, 31,
        };

        // Splash rotation pool size: LoadingArt.Splash (SplashCount
        // entries) followed by the two splash entries (indices 0 and 1)
        // of each ModeArt Loading5/6/7/8 group.
        private const int SplashPoolCount = 16 + 8;

        /// <summary>Load the hall scene, showing the picked loading art.</summary>
        public static void LoadHall(Action<float> onProgress = null, Action onComplete = null)
        {
            LoadScene("Hall", onProgress, onComplete);
        }

        /// <summary>Load the table scene, showing the picked loading art.</summary>
        public static void LoadTable(Action<float> onProgress = null, Action onComplete = null)
        {
            LoadScene("Table", onProgress, onComplete);
        }

        /// <summary>Load a scene by name. The loading background is picked
        /// by PickBackground (festival art first, then the per-scene
        /// rotation group); use the overload with an explicit background
        /// index to pin a specific SceneBg image instead.</summary>
        public static void LoadScene(string sceneName, Action<float> onProgress = null, Action onComplete = null)
        {
            LoadScene(sceneName, PickBackground(sceneName), onProgress, onComplete);
        }

        /// <summary>Load a scene by name with an explicit LoadingArt.SceneBg
        /// index (0 hall, 1 table, 2 match, 3 result, 4 login, 5 shop,
        /// 6 rank, 7 task, … 31). The explicit index always wins: no
        /// festival override and no rotation are applied.</summary>
        public static void LoadScene(string sceneName, int backgroundIndex, Action<float> onProgress = null, Action onComplete = null)
        {
            LoadScene(sceneName, LoadingArt.SceneBg(backgroundIndex), onProgress, onComplete);
        }

        private static void LoadScene(string sceneName, Sprite background, Action<float> onProgress, Action onComplete)
        {
            if (IsLoading || string.IsNullOrEmpty(sceneName)) return;
            EnsureHost();
            _onProgress = onProgress;
            _onComplete = onComplete;
            _host.StartCoroutine(LoadRoutine(sceneName, background));
        }

        /// <summary>Calendar-day seed for every rotation below: same value
        /// all day, so the loading art is stable within a day and rotates
        /// overnight.</summary>
        private static int DaySeed()
        {
            DateTime now = DateTime.Now;
            return now.Year * 1000 + now.DayOfYear;
        }

        /// <summary>Pick the loading background for a scene.
        /// 1) Festival first: when FestivalEvent.Current() reports an
        /// active festival and FestivalEvent.LoadingBgIndex maps it to a
        /// LoadingArt.FestivalBg image that actually loads, that image is
        /// used. 2) Otherwise rotate inside the scene's SceneBg group
        /// (hall / table) by day seed. 3) Any other scene rotates over the
        /// general pool: the SceneBg general group followed by the splash
        /// pool (LoadingArt.Splash + ModeArt Loading5/6/7/8 splashes).
        /// Returns null when nothing loads; the overlay then falls back to
        /// its solid colour.</summary>
        private static Sprite PickBackground(string sceneName)
        {
            Festival festival = FestivalEvent.Current();
            if (festival != Festival.None)
            {
                int festIndex = FestivalEvent.LoadingBgIndex(festival);
                if (festIndex >= 0)
                {
                    Sprite festSprite = LoadingArt.FestivalBg(festIndex);
                    if (festSprite != null) return festSprite;
                }
            }

            int seed = DaySeed();
            if (sceneName == "Table")
                return LoadingArt.SceneBg(TableBgPool[seed % TableBgPool.Length]);
            if (sceneName == "Hall")
                return LoadingArt.SceneBg(HallBgPool[seed % HallBgPool.Length]);

            int pick = seed % (GeneralBgPool.Length + SplashPoolCount);
            Sprite general = pick < GeneralBgPool.Length
                ? LoadingArt.SceneBg(GeneralBgPool[pick])
                : SplashByIndex(pick - GeneralBgPool.Length);
            if (general != null) return general;
            return LoadingArt.SceneBg(HallBgPool[seed % HallBgPool.Length]);
        }

        /// <summary>Splash rotation entry by index: 0..15 are
        /// LoadingArt.Splash, 16..23 are the splash A/B entries (indices
        /// 0 and 1) of the ModeArt Loading5, Loading6, Loading7 and
        /// Loading8 groups in that order.</summary>
        private static Sprite SplashByIndex(int index)
        {
            if (index < LoadingArt.SplashCount) return LoadingArt.Splash(index);
            int j = index - LoadingArt.SplashCount; // 0..7
            int within = j % 2;
            switch (j / 2)
            {
                case 0: return ModeArt.Loading5(within);
                case 1: return ModeArt.Loading6(within);
                case 2: return ModeArt.Loading7(within);
                default: return ModeArt.Loading8(within);
            }
        }

        private static void EnsureHost()
        {
            if (_host != null) return;
            var go = new GameObject("SceneLoaderHost");
            UnityEngine.Object.DontDestroyOnLoad(go);
            _host = go.AddComponent<SceneLoaderHost>();
            BuildOverlay(go);
        }

        private static void BuildOverlay(GameObject host)
        {
            var canvas = UiFactory.MakeCanvas(host, "LoadingCanvas");
            canvas.sortingOrder = 999; // above every scene canvas
            _overlay = canvas.gameObject;
            _overlay.SetActive(false);

            // Full-screen background art. The art is square (2048x2048) and
            // the screen is landscape, so EnvelopeParent crops top/bottom
            // instead of stretching the picture out of shape.
            var bgGo = new GameObject("LoadingBg");
            bgGo.transform.SetParent(_overlay.transform, false);
            var bg = bgGo.AddComponent<Image>();
            bg.color = Palette.SkyTop; // solid fallback if the sprite is missing
            bg.raycastTarget = true;    // swallow clicks during the load
            var brt = bg.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.5f, 0.5f);
            brt.anchorMax = new Vector2(0.5f, 0.5f);
            brt.anchoredPosition = Vector2.zero;
            var fitter = bgGo.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = 1f;

            // Real progress track + fill, anchored to the bottom centre,
            // clear of the decorative bar baked into the art's bottom edge.
            var trackGo = new GameObject("ProgressTrack");
            trackGo.transform.SetParent(_overlay.transform, false);
            var track = trackGo.AddComponent<Image>();
            track.color = new Color(0f, 0f, 0f, 0.45f);
            track.raycastTarget = false;
            var trt = track.GetComponent<RectTransform>();
            trt.anchorMin = new Vector2(0.5f, 0f);
            trt.anchorMax = new Vector2(0.5f, 0f);
            trt.anchoredPosition = new Vector2(0f, 120f);
            trt.sizeDelta = new Vector2(1100f, 36f);

            var fillGo = new GameObject("ProgressFill");
            fillGo.transform.SetParent(trackGo.transform, false);
            _fill = fillGo.AddComponent<Image>();
            _fill.color = Palette.GoldBtn;
            _fill.type = Image.Type.Filled;
            _fill.fillMethod = Image.FillMethod.Horizontal;
            _fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            _fill.fillAmount = 0f;
            _fill.raycastTarget = false;
            var frt = _fill.GetComponent<RectTransform>();
            frt.anchorMin = Vector2.zero;
            frt.anchorMax = Vector2.one;
            frt.offsetMin = Vector2.zero;
            frt.offsetMax = Vector2.zero;

            // Percentage readout above the bar (numbers only, no localisation
            // needed). White text with a dark outline so it stays readable
            // over the bright loading art.
            _percentText = UiFactory.MakeText(_overlay, "ProgressPct", "0%", 44, Palette.White);
            _percentText.raycastTarget = false;
            var outline = _percentText.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.6f);
            outline.effectDistance = new Vector2(2f, -2f);
            var prt = _percentText.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.5f, 0f);
            prt.anchorMax = new Vector2(0.5f, 0f);
            prt.anchoredPosition = new Vector2(0f, 175f);
            prt.sizeDelta = new Vector2(400f, 70f);
        }

        private static IEnumerator LoadRoutine(string sceneName, Sprite background)
        {
            IsLoading = true;
            CurrentProgress = 0f;

            // Show the art picked for the target scene; keep the solid
            // colour fallback when the file is missing from Resources.
            var bg = _overlay.transform.Find("LoadingBg").GetComponent<Image>();
            var sprite = background;
            bg.sprite = sprite;
            bg.color = sprite != null ? Color.white : Palette.SkyTop;

            _overlay.SetActive(true);
            SetProgress(0f);
            // One frame with the overlay up before the load starts, so the
            // loading screen is actually seen instead of flashing past.
            yield return null;

            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            if (op == null)
            {
                Debug.LogWarning("[SceneLoader] LoadSceneAsync returned null for scene: " + sceneName);
                FinishLoad();
                yield break;
            }
            op.allowSceneActivation = false;

            // progress caps at 0.9 while activation is disallowed; normalise
            // so the bar and callbacks run a clean 0..1.
            while (op.progress < 0.9f)
            {
                SetProgress(op.progress / 0.9f);
                yield return null;
            }
            SetProgress(1f);
            // Brief hold at 100% so the completed bar registers visually.
            yield return new WaitForSeconds(0.15f);

            op.allowSceneActivation = true;
            while (!op.isDone) yield return null;

            FinishLoad();
        }

        private static void SetProgress(float value)
        {
            CurrentProgress = Mathf.Clamp01(value);
            if (_fill != null) _fill.fillAmount = CurrentProgress;
            if (_percentText != null)
                _percentText.text = Mathf.RoundToInt(CurrentProgress * 100f) + "%";
            if (_onProgress != null) _onProgress(CurrentProgress);
        }

        private static void FinishLoad()
        {
            if (_overlay != null) _overlay.SetActive(false);
            IsLoading = false;
            var done = _onComplete;
            _onProgress = null;
            _onComplete = null;
            if (done != null) done();
        }
    }

    /// <summary>Coroutine host for SceneLoader. Lives on a DontDestroyOnLoad
    /// GameObject created on first use; holds no state of its own.</summary>
    internal sealed class SceneLoaderHost : MonoBehaviour
    {
    }
}
