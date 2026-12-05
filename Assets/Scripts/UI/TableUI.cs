using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ChuanYue.Mahjong;

namespace ChuanYue.App
{
    /// <summary>Table scene: 3D table, 4 seats, hand at bottom, action buttons right.
    /// 双模式：
    /// - 本地模式（Local）：原有 GameManager 本地逻辑，全部保留；
    /// - 联网模式（Online）：ServerGame 发操作、服务器算牌算分，客户端只渲染快照。
    /// 目标模式存在 PlayerPrefs "cy_game_mode"（大厅定）；连不上服务器时自动
    /// 回落本地模式并提示，绝不卡死、绝不报错退出。</summary>
    public class TableUI : MonoBehaviour
    {
        private GameManager _game;
        private ServerGame _server;
        private bool _online;
        private bool _disconnectHandled; // 中途断线重连耗尽的回落只处理一次
        private bool _onlineResultShown;
        private Text _statusText;
        private GameObject _handRoot;
        // Hand tile pool (audit M3): BuildHand used to destroy and
        // rebuild every hand tile on every refresh. Slots are created
        // once through UiFactory.MakeButton and then reused; a refresh
        // only swaps face/label/position/click and hides extra slots.
        // Parallel lists, one entry per pooled slot.
        private readonly List<Button> _handPool = new List<Button>();
        private readonly List<Image> _handPoolImages = new List<Image>();
        private readonly List<Text> _handPoolLabels = new List<Text>();
        private readonly List<ButtonGlow> _handPoolGlows = new List<ButtonGlow>();
        private bool _rechargePromptShown;
        private Text[] _seatLabels = new Text[4];
        private Button _missingBtn;
        private Button _btnHu;
        private Button _btnPeng;
        private Button _btnGang;
        private Button _btnGuo;
        // Bot seat portraits (seat 1..3; human seat 0 has none) + emote bubbles.
        private Image[] _botPortraits = new Image[4];
        private GameObject[] _emoteBubbles = new GameObject[4];
        private Text[] _emoteTexts = new Text[4];
        private float[] _emoteHideAt = new float[4];
        private float[] _portraitRevertAt = new float[4];
        private int _lastDiscardSeat = -1;
        private int _lastDiscardTile = -1;
        // Online trackers: snapshot-driven, reset on a new game.
        private bool _onlineDiscardSeen;
        private int _lastOnlineDiscardSeat = -2;
        private bool[] _onlineHuShown = new bool[4];
        private int[] _onlineGangCounts = new int[4];
        // SFX / effect wiring state (sound + display only; never game logic).
        private GameObject _canvas;
        private static readonly Dictionary<int, Sprite> _faceCache = new Dictionary<int, Sprite>();
        private readonly Dictionary<string, Sprite> _emoteSpriteCache = new Dictionary<string, Sprite>();
        private int _lastHandCount = -1;
        private int _lastOnlineHandCount = -1;
        private int[] _discardCounts = new int[4];
        private int[] _pengCounts = new int[4];
        private bool _onlineDiscardSfxSeen;
        private int _sfxOnlineDiscardSeat = -2;
        private int _comboGangSeat = -1;
        private int _comboGangCount;
        private bool _actWasNeeded;
        private float _turnStartAt;
        private int _turnCueStage;
        private bool _settlementReactionShown;
        // Emote pool rotation (CharacterArt batches 1-9) + effect
        // batch rotation (EffectsArt batches 1-15): every bot emote
        // event advances the emote batch, every new game advances
        // the effect batch. The game counter is static so the
        // rotation survives the scene reload of a local rematch.
        private int _emoteRotation;
        private static int _fxGameCount;
        // Online mode has no client-side FenKong: mirror the human's
        // win/lose streak locally (static, so it survives scene reloads).
        private static int _onlineWinStreak;
        private static int _onlineLoseStreak;

        void Start()
        {
            // 本地 GameManager 一直挂着（本地模式用）；联网模式不调 NewGame。
            _game = gameObject.AddComponent<GameManager>();
            _game.OnStateChanged += Refresh;
            _game.OnLog += m => { if (_statusText != null) _statusText.text = m; };
            _game.OnHu += (seat, fan) => { Effects.PlayHuBeam(gameObject); ShowTableEffect(FxHuGlow((seat + _fxGameCount) % 10), seat, 300f, 1.2f); ShowBotHu(seat, fan); };
            _game.OnGang += (seat, kind) => ShowBotGang(seat);
            _game.OnHu += OnHuSfx;
            _game.OnGang += OnGangSfx;
            _server = new ServerGame();
            _server.OnStateChanged += Refresh;
            _server.OnLog += m => { if (_statusText != null) _statusText.text = m; };
            _server.OnSettlement += ShowOnlineResult;
            _server.OnError += m => { if (_statusText != null) _statusText.text = m; };
            // 联网中途断线提示：重连中 / 已恢复走状态栏，重连耗尽走
            // OnNetError 弹窗真回落（NetworkClient.OnError 此前无人订阅，
            // 断线时玩家看不到任何提示、还会卡在死掉的联网牌桌上）。
            NetworkClient.Instance.OnConnectionChanged += OnNetConnectionChanged;
            NetworkClient.Instance.OnRoomResumed += OnNetRoomResumed;
            NetworkClient.Instance.OnError += OnNetError;
            var canvas = UiFactory.MakeCanvas(gameObject, "TableCanvas");
            _canvas = canvas.gameObject;
            BuildTopBar(canvas.gameObject);
            BuildActions(canvas.gameObject);
            BuildHandArea(canvas.gameObject);
            BuildSeatLabels(canvas.gameObject);
            BuildBotPortraits(canvas.gameObject);
            SfxManager.PlayAmbience("teahouse");
            StartCoroutine(StartGameFlow());
        }

        void OnDestroy()
        {
            SfxManager.StopAmbience();
            try
            {
                NetworkClient.Instance.OnConnectionChanged -= OnNetConnectionChanged;
                NetworkClient.Instance.OnRoomResumed -= OnNetRoomResumed;
                NetworkClient.Instance.OnError -= OnNetError;
            }
            catch { }
            if (_server != null) _server.Dispose();
        }

        /// <summary>Emote bubble auto-hide + portrait mood revert timers.</summary>
        void Update()
        {
            for (int i = 1; i < 4; i++)
            {
                if (_emoteBubbles[i] != null && _emoteBubbles[i].activeSelf && Time.time >= _emoteHideAt[i])
                    _emoteBubbles[i].SetActive(false);
                if (_botPortraits[i] != null && _portraitRevertAt[i] > 0f && Time.time >= _portraitRevertAt[i])
                {
                    _portraitRevertAt[i] = 0f;
                    var front = BotCharacter.SeatPortrait(i, 0);
                    if (front != null) _botPortraits[i].sprite = front;
                }
            }
            // Turn cues (audio only — nothing here ever acts for the
            // player): the rising edge of "human must act" plays the
            // turn sound once; a nominal 15 s thinking window plays
            // the countdown cue in its last 3 seconds. TableUI has no
            // real turn timer, so this never forces an action.
            bool act = ComputeActNeeded();
            if (act && !_actWasNeeded)
            {
                SfxManager.PlayTurn();
                _turnStartAt = Time.time;
                _turnCueStage = 0;
            }
            if (!act) _turnCueStage = 0;
            _actWasNeeded = act;
            if (act)
            {
                float el = Time.time - _turnStartAt;
                int stage = el >= 14f ? 3 : el >= 13f ? 2 : el >= 12f ? 1 : 0;
                if (stage > _turnCueStage)
                {
                    _turnCueStage = stage;
                    SfxManager.PlayCountdown();
                }
            }
        }

        /// <summary>开局流程：目标 Online 且已鉴权 → 直接联网；目标 Online 但未连上 →
        /// 4 秒内尝试连接登录，成功走联网，失败回落本地并提示；目标 Local → 直接本地。</summary>
        private System.Collections.IEnumerator StartGameFlow()
        {
            GameModeManager.RestoreTargetMode();
            string modeName = PlayerPrefs.GetString("cy_mode", "血战到底");
            if (GameModeManager.TargetMode == GameMode.Local)
            {
                StartLocal(modeName);
                yield break;
            }
            if (NetworkClient.Instance.IsAuthed)
            {
                StartOnline();
                yield break;
            }
            if (_statusText != null) _statusText.text = Localization.Get("正在连接服务器…");
            bool done = false;
            bool ok = false;
            NetworkClient.Instance.EnsureConnectedAndLogin((success, msg) =>
            {
                ok = success;
                done = true;
            });
            float waited = 0f;
            while (!done && waited < 4f)
            {
                waited += Time.deltaTime;
                yield return null;
            }
            if (ok && NetworkClient.Instance.IsAuthed) StartOnline();
            else
            {
                if (_statusText != null) _statusText.text = Localization.Get("服务器连接失败，已切换本地模式");
                StartLocal(modeName);
            }
        }

        private void StartLocal(string modeName)
        {
            _online = false;
            _lastHandCount = -1;
            System.Array.Clear(_discardCounts, 0, 4);
            System.Array.Clear(_pengCounts, 0, 4);
            _comboGangSeat = -1; _comboGangCount = 0;
            _settlementReactionShown = false;
            _emoteRotation = 0;
            _fxGameCount++;
            _game.NewGame(modeName);
            PlayGameStartSounds();
            Refresh();
        }

        private void StartOnline()
        {
            _online = true;
            _disconnectHandled = false;
            _onlineResultShown = false;
            _server.Join((ok, msg) =>
            {
                if (this == null) return;
                if (!ok)
                {
                    if (_statusText != null) _statusText.text = Localization.Get(msg) + Localization.Get("，已切换本地模式");
                    _online = false;
                    StartLocal(PlayerPrefs.GetString("cy_mode", "血战到底"));
                }
                else
                {
                    _lastOnlineHandCount = -1;
                    _onlineDiscardSfxSeen = false;
                    _sfxOnlineDiscardSeat = -2;
                    _comboGangSeat = -1; _comboGangCount = 0;
                    _settlementReactionShown = false;
                    _emoteRotation = 0;
                    _fxGameCount++;
                    PlayGameStartSounds();
                    Refresh();
                }
            });
        }

        /// <summary>联网对局中途断线：状态变化时在状态栏如实提示正在
        /// 重连（双语词条）。本地模式不提示。随后的 Refresh 会按对局状态
        /// 正常覆写状态栏，不额外处理。</summary>
        private void OnNetConnectionChanged(ConnectionState state)
        {
            if (!_online) return;
            if (state == ConnectionState.Disconnected || state == ConnectionState.Reconnecting || state == ConnectionState.Connecting)
            {
                if (_statusText != null) _statusText.text = Localization.Get("连接已断开，正在重连…");
            }
        }

        /// <summary>重连成功接回原房间（服务端 120 秒保留 + 全量快照
        /// 恢复）：状态栏提示一句对局继续。</summary>
        private void OnNetRoomResumed()
        {
            if (!_online) return;
            if (_statusText != null) _statusText.text = Localization.Get("已重新连接，对局继续");
        }

        /// <summary>重连次数耗尽（NetworkClient 已停自动重连并发
        /// OnError）：真回落——目标模式落盘 Local，弹窗说明（与大厅开局
        /// 失败同款文案），点「开始本地游戏」或关弹窗都以本地模式重开
        /// 本局，不再把玩家卡在死掉的联网牌桌上。</summary>
        private void OnNetError(string msg)
        {
            if (!_online || _disconnectHandled) return;
            _disconnectHandled = true;
            _online = false;
            GameModeManager.SetTargetMode(GameMode.Local);
            var box = Panels.OpenPanel(gameObject, Localization.Get("提示"), () => StartLocalAfterDisconnect(null));
            var body = UiFactory.MakeText(box, "Body", Localization.Get("服务器连接失败，已切换本地模式。\n本地模式照常开局，豆子与战绩只保存在本机。"), 26, Palette.Ink);
            UiFactory.Place(body.GetComponent<RectTransform>(), 0, 60, 1000, 200);
            var go = UiFactory.MakeButton(box, "BtnGoLocal", Localization.Get("开始本地游戏"), Palette.GoldBtn, () => StartLocalAfterDisconnect(box));
            UiFactory.Place(go.GetComponent<RectTransform>(), 0, -180, 320, 80);
        }

        private void StartLocalAfterDisconnect(GameObject box)
        {
            if (box != null && box.transform.parent != null) UnityEngine.Object.Destroy(box.transform.parent.gameObject);
            StartLocal(PlayerPrefs.GetString("cy_mode", "血战到底"));
        }

        void BuildTopBar(GameObject canvas)
        {
            var menu = UiFactory.MakeButton(canvas, "BtnMenu", Localization.Get("菜单"), Palette.PopupTop, OpenMenu);
            UiFactory.Place(menu.GetComponent<RectTransform>(), -1080, 480, 120, 70);
            var timer = UiFactory.MakeText(canvas, "TxtTimer", "18:20", 28, Color.white);
            UiFactory.Place(timer.GetComponent<RectTransform>(), -950, 480, 140, 50);
            var again = UiFactory.MakeButton(canvas, "BtnAgain", Localization.Get("再来一局"), Palette.GoldBtn, Restart);
            UiFactory.Place(again.GetComponent<RectTransform>(), 1000, 480, 200, 70);
            _statusText = UiFactory.MakeText(canvas, "TxtStatus", "", 26, Color.white);
            UiFactory.Place(_statusText.GetComponent<RectTransform>(), 0, 480, 800, 50);
            var tileType = UiFactory.MakeButton(canvas, "BtnTileType", Localization.Get("牌型"), Palette.BlueBtn, ShowTileTypes);
            UiFactory.Place(tileType.GetComponent<RectTransform>(), 850, 380, 130, 70);
        }

        void BuildActions(GameObject canvas)
        {
            var root = new GameObject("Actions");
            root.transform.SetParent(canvas.transform, false);
            // Action buttons use TableArt sprites with the glyph baked in
            // (Unity's built-in Arial has no CJK glyphs), so the label is
            // empty to avoid drawing the character twice. Sprites are
            // circular, so the rects are square; a missing texture falls
            // back to the solid palette colour via MakeButton.
            _btnHu = UiFactory.MakeButton(root, "BtnHu", "", Palette.AccentRed, OnHu, TableArt.BtnHu);
            UiFactory.Place(_btnHu.GetComponent<RectTransform>(), 950, -200, 160, 160);
            _btnGuo = UiFactory.MakeButton(root, "BtnGuo", "", Palette.CyanBtn, OnPass, TableArt.BtnGuo);
            UiFactory.Place(_btnGuo.GetComponent<RectTransform>(), 1120, -200, 160, 160);
            _btnPeng = UiFactory.MakeButton(root, "BtnPeng", "", Palette.GoldBtn, OnPeng, TableArt.BtnPeng);
            UiFactory.Place(_btnPeng.GetComponent<RectTransform>(), 950, -20, 150, 150);
            _btnGang = UiFactory.MakeButton(root, "BtnGang", "", Palette.BlueBtn, OnGang, TableArt.BtnGang);
            UiFactory.Place(_btnGang.GetComponent<RectTransform>(), 1120, -20, 150, 150);
            var chat = UiFactory.MakeButton(canvas, "BtnChat", Localization.Get("聊天"), Palette.PopupTop, OpenChat);
            UiFactory.Place(chat.GetComponent<RectTransform>(), 1120, 120, 130, 70);
            var emoji = UiFactory.MakeButton(canvas, "BtnEmoji", Localization.Get("表情"), Palette.PopupTop, OpenChat);
            UiFactory.Place(emoji.GetComponent<RectTransform>(), 1120, 200, 130, 70);
        }

        void OnHu()
        {
            if (_online) { _server.SendHu(); SfxManager.PlayHu(); return; }
            if (_game.HumanHu()) Refresh();
        }

        void OnPass()
        {
            if (_online) { _server.SendPass(); return; }
            _game.HumanPass();
            Refresh();
        }

        void OnPeng()
        {
            if (_online)
            {
                _server.SendPeng();
                SfxManager.PlayPeng();
                ShowTableEffect(FxPengFlash(0), 0, 220f, 0.9f);
                return;
            }
            if (_game.HumanPeng()) Refresh();
        }

        void OnGang()
        {
            if (_online)
            {
                var tiles = _server.Options.CanGangTiles;
                if (tiles.Count > 0)
                {
                    _server.SendGang(tiles[0]);
                    SfxManager.PlayGang();
                    TrackGangCombo(0);
                }
                return;
            }
            TryHumanGang();
            Refresh();
        }

        void TryHumanGang()
        {
            var me = _game.seats[0];
            foreach (int t in new List<int>(me.hand))
                if (_game.HumanGang(t)) return;
        }

        void BuildHandArea(GameObject canvas)
        {
            _handRoot = new GameObject("Hand");
            _handRoot.transform.SetParent(canvas.transform, false);
            _missingBtn = UiFactory.MakeButton(canvas, "BtnMissing", Localization.Get("定缺：万"), Palette.GoldBtn, CycleMissing);
            UiFactory.Place(_missingBtn.GetComponent<RectTransform>(), -900, -420, 200, 70);
        }

        void CycleMissing()
        {
            if (_online)
            {
                int next = (_server.MyMissingSuit + 1) % 3;
                _server.SendSetMissing(next);
                return;
            }
            int n = (_game.seats[0].missingSuit + 1) % 3;
            _game.SetMissingSuit(n);
            Refresh();
        }

        void BuildSeatLabels(GameObject canvas)
        {
            string[] pos = { Localization.Get("本家"), Localization.Get("下家"), Localization.Get("对家"), Localization.Get("上家") };
            for (int i = 0; i < 4; i++)
            {
                var t = UiFactory.MakeText(canvas, "Seat_" + i, pos[i], 26, Color.white);
                float x = i == 0 ? 0 : i == 1 ? 1000 : i == 2 ? 0 : -1000;
                float y = i == 0 ? -480 : i == 1 ? 0 : i == 2 ? 420 : 0;
                UiFactory.Place(t.GetComponent<RectTransform>(), x, y, 160, 50);
                _seatLabels[i] = t;
            }
        }

        /// <summary>Bot seat portraits next to the existing seat labels.
        /// Seat 1 (下家/川妹子) right, seat 2 (对家/老茶客) top, seat 3
        /// (上家/幺鸡哥) left; the human seat has no portrait. A missing
        /// portrait file skips that seat silently (never crashes).</summary>
        void BuildBotPortraits(GameObject canvas)
        {
            float[] px = { 830, 0, -830 };
            float[] py = { 0, 300, 0 };
            for (int seat = 1; seat < 4; seat++)
            {
                var sprite = BotCharacter.SeatPortrait(seat, 0);
                if (sprite == null) continue;
                var go = new GameObject("BotPortrait_" + seat);
                go.transform.SetParent(canvas.transform, false);
                var img = go.AddComponent<Image>();
                img.sprite = sprite;
                img.color = Color.white;
                UiFactory.Place(img.GetComponent<RectTransform>(), px[seat - 1], py[seat - 1], 130, 195);
                _botPortraits[seat] = img;
                BuildEmoteBubble(canvas, seat);
            }
        }

        /// <summary>Speech bubble hidden next to a bot portrait; shown by
        /// ShowBotEmote and auto-hidden by Update. Plain text + solid
        /// background (existing UI primitives only, no animation system).</summary>
        void BuildEmoteBubble(GameObject canvas, int seat)
        {
            float[] bx = { 830, 210, -830 };
            float[] by = { 150, 300, 150 };
            var go = new GameObject("BotEmote_" + seat);
            go.transform.SetParent(canvas.transform, false);
            var img = go.AddComponent<Image>();
            img.color = Palette.PopupTop;
            UiFactory.Place(img.GetComponent<RectTransform>(), bx[seat - 1], by[seat - 1], 280, 60);
            var t = UiFactory.MakeText(go, "Text", "", 24, Palette.Ink);
            var rt = t.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            go.SetActive(false);
            _emoteBubbles[seat] = go;
            _emoteTexts[seat] = t;
        }

        void ShowBotEmote(int seat, string text)
        {
            if (seat < 1 || seat > 3) return;
            if (_emoteBubbles[seat] == null || _emoteTexts[seat] == null) return;
            _emoteTexts[seat].text = Localization.Get(text);
            SfxManager.PlayEmote();
            _emoteBubbles[seat].SetActive(true);
            _emoteHideAt[seat] = Time.time + 2.5f;
        }

        /// <summary>Swap a bot portrait to a mood variant (1=side, 2=laugh)
        /// for a few seconds, then Update reverts it to the front portrait.</summary>
        void SetBotMood(int seat, int variant, float seconds)
        {
            if (seat < 1 || seat > 3 || _botPortraits[seat] == null) return;
            var sprite = BotCharacter.SeatPortrait(seat, variant);
            if (sprite == null) return;
            _botPortraits[seat].sprite = sprite;
            _portraitRevertAt[seat] = Time.time + seconds;
        }

        void ShowBotHu(int seat, int fan)
        {
            if (seat < 1 || seat > 3) return;
            SetBotMood(seat, 2, 3f);
            ShowBotEmote(seat, Localization.Get("胡了！") + (fan > 0 ? fan + Localization.Get("番") : ""));
            ShowBotEmoteRotating(seat, HuEmoteKeys, 3f);
        }

        void ShowBotGang(int seat)
        {
            if (seat < 1 || seat > 3) return;
            SetBotMood(seat, 1, 2f);
            ShowBotEmote(seat, Localization.Get("杠！"));
            ShowBotEmoteRotating(seat, GangEmoteKeys, 2f);
        }

        void Refresh()
        {
            if (_online && _server != null && _server.State != null)
            {
                RefreshOnline();
                return;
            }
            RefreshLocal();
        }

        void RefreshLocal()
        {
            if (_game == null || _game.seats[0] == null) return;
            BuildHand(_game.seats[0].hand, tile => { if (_game.HumanDiscard(tile)) Refresh(); });
            // SFX trackers (sound + peng flash only; nothing here
            // changes play). Counts are monotonic within a game, so a
            // strict increase fires exactly once per event even when
            // OnStateChanged arrives twice for one action.
            int handCount = _game.seats[0].hand.Count;
            if (_lastHandCount >= 0 && handCount > _lastHandCount) SfxManager.PlayDrawTile();
            _lastHandCount = handCount;
            for (int i = 0; i < 4; i++)
            {
                int dc = _game.seats[i].discards.Count;
                if (dc > _discardCounts[i]) SfxManager.PlayDiscardTile();
                _discardCounts[i] = dc;
                int pc = _game.seats[i].peng.Count;
                if (pc > _pengCounts[i])
                {
                    SfxManager.PlayPeng();
                    ShowTableEffect(FxPengFlash(pc % 8), i, 220f, 0.9f);
                }
                _pengCounts[i] = pc;
            }
            // Bot discard emote: lastDiscardSeat changes once per discard.
            // The cache stops the same discard from emoting twice (DoDiscard
            // fires OnStateChanged twice when the human can claim it).
            int ds = _game.lastDiscardSeat;
            int dt = _game.lastDiscardTile;
            if (ds >= 1 && ds <= 3 && (ds != _lastDiscardSeat || dt != _lastDiscardTile))
            {
                _lastDiscardSeat = ds; _lastDiscardTile = dt;
                var brain = _game.seats[ds].brain;
                // PickEmote 按人格 emoteRate 门控，未触发返回 null → 不弹气泡
                // （川妹子表情多、老茶客表情少）；联网模式无本地 brain，照旧随机。
                string emote = brain != null ? brain.PickEmote() : BotCharacter.RandomEmote();
                if (!string.IsNullOrEmpty(emote)) ShowBotEmote(ds, Localization.Get(emote));
                ShowBotEmoteRotating(ds, null, 2.5f);
            }
            if (_game.gameOver) ShowResult();
        }

        /// <summary>联网渲染：全部以服务端快照为准（只含自己手牌，bot 只有张数）。
        /// 按钮可用性直接由快照 options 决定；服务端会推新快照，不用本地刷新。</summary>
        void RefreshOnline()
        {
            var st = _server.State;
            if (st == null) return;
            BuildHand(_server.MyHand, tile => _server.SendDiscard(tile));
            // Draw sound: my hand grew since the last snapshot.
            int myCount = _server.MyHand.Count;
            if (_lastOnlineHandCount >= 0 && myCount > _lastOnlineHandCount) SfxManager.PlayDrawTile();
            _lastOnlineHandCount = myCount;
            if (_missingBtn != null)
            {
                var t = _missingBtn.GetComponentInChildren<Text>();
                if (t != null)
                    t.text = _server.Options.AwaitingMissing ? Localization.Get("请选择定缺") : Localization.Get("定缺：") + Localization.Get(SuitName(_server.MyMissingSuit));
                _missingBtn.interactable = _server.Options.AwaitingMissing;
            }
            if (st.seats != null)
            {
                for (int i = 0; i < 4 && i < st.seats.Length; i++)
                {
                    if (_seatLabels[i] == null) continue;
                    _seatLabels[i].text = i == 0 ? Localization.Get("本家") : Localization.GetName(st.seats[i].name) + " ×" + st.seats[i].handCount;
                }
            }
            // Online bot emotes, driven by the server snapshot: discard
            // (lastDiscardSeat), Hu (seat state "hu") and gang (gang array
            // growth). Trackers reset on a new game (awaiting_missing).
            if (st.phase == "awaiting_missing")
            {
                _onlineDiscardSeen = false;
                _lastOnlineDiscardSeat = -2;
                _onlineDiscardSfxSeen = false;
                _sfxOnlineDiscardSeat = -2;
                _lastOnlineHandCount = -1;
                for (int i = 1; i < 4; i++)
                {
                    _onlineHuShown[i] = false;
                    _onlineGangCounts[i] = -1;
                    var front = BotCharacter.SeatPortrait(i, 0);
                    if (_botPortraits[i] != null && front != null) _botPortraits[i].sprite = front;
                }
            }
            else
            {
                // Discard sound for any seat (the snapshot carries no
                // per-seat discard counts, so seat changes are the cue).
                if (st.lastDiscardSeat >= 0 && st.lastDiscardSeat <= 3 && _onlineDiscardSfxSeen
                    && st.lastDiscardSeat != _sfxOnlineDiscardSeat)
                    SfxManager.PlayDiscardTile();
                if (st.lastDiscardSeat >= 0 && st.lastDiscardSeat <= 3)
                {
                    _onlineDiscardSfxSeen = true;
                    _sfxOnlineDiscardSeat = st.lastDiscardSeat;
                }
                if (st.lastDiscardSeat >= 1 && st.lastDiscardSeat <= 3 && _onlineDiscardSeen
                    && st.lastDiscardSeat != _lastOnlineDiscardSeat)
                {
                    ShowBotEmote(st.lastDiscardSeat, Localization.Get(BotCharacter.RandomEmote()));
                    ShowBotEmoteRotating(st.lastDiscardSeat, null, 2.5f);
                }
                _onlineDiscardSeen = true;
                _lastOnlineDiscardSeat = st.lastDiscardSeat;
                if (st.seats != null)
                {
                    for (int i = 1; i < 4 && i < st.seats.Length; i++)
                    {
                        var sd = st.seats[i];
                        if (sd == null) continue;
                        if (sd.state == "hu" && !_onlineHuShown[i])
                        {
                            _onlineHuShown[i] = true;
                            SfxManager.PlayHu();
                            SetBotMood(i, 2, 3f);
                            ShowBotEmote(i, Localization.Get("胡了！") + (sd.huFan > 0 ? sd.huFan + Localization.Get("番") : ""));
                            ShowBotEmoteRotating(i, HuEmoteKeys, 3f);
                            ShowTableEffect(FxHuGlow((i + _fxGameCount) % 10), i, 300f, 1.2f);
                        }
                        int gc = sd.gang != null ? sd.gang.Length : 0;
                        if (_onlineGangCounts[i] < 0) _onlineGangCounts[i] = gc;
                        else if (gc > _onlineGangCounts[i])
                        {
                            _onlineGangCounts[i] = gc;
                            SfxManager.PlayGang();
                            TrackGangCombo(i);
                            SetBotMood(i, 1, 2f);
                            ShowBotEmote(i, Localization.Get("杠！"));
                            ShowBotEmoteRotating(i, GangEmoteKeys, 2f);
                            ShowTableEffect(FxGangImpact((i + _fxGameCount) % 8), i, 260f, 1.0f);
                        }
                        else if (gc < _onlineGangCounts[i]) _onlineGangCounts[i] = gc;
                    }
                }
            }
            if (_statusText != null)
            {
                if (st.phase == "awaiting_missing") _statusText.text = Localization.Get("请定缺（万 / 条 / 筒）");
                else if (st.phase == "over") _statusText.text = "";
                else if (_server.IsMyTurn) _statusText.text = Localization.Get("轮到你出牌");
                else if (st.currentSeat >= 0 && st.seats != null && st.currentSeat < st.seats.Length)
                    _statusText.text = Localization.Get("等待") + Localization.GetName(st.seats[st.currentSeat].name) + Localization.Get("出牌");
            }
            var o = _server.Options;
            if (_btnHu != null) _btnHu.interactable = o.CanHu;
            if (_btnPeng != null) _btnPeng.interactable = o.CanPeng;
            if (_btnGang != null) _btnGang.interactable = o.CanGangTiles.Count > 0;
            if (_btnGuo != null) _btnGuo.interactable = o.HasClaim;
            if (_server.HuCountIncreased) Effects.PlayHuBeam(gameObject);
        }

        void BuildHand(List<int> hand, Action<int> onTap)
        {
            // Pooled (audit M3): the hand is refreshed on every state
            // change, so slots are reused instead of destroyed and
            // rebuilt. A refresh only re-points each slot at its tile:
            // face sprite, fallback label, position and click binding
            // are re-applied exactly as a fresh MakeButton would set
            // them, and slots past the current hand size are hidden.
            for (int i = 0; i < hand.Count; i++)
            {
                int tile = hand[i];
                // Own tile face when it imported; otherwise keep the old
                // text face so a missing sprite never leaves a blank tile.
                // The face comes from a cache: each tile kind is loaded
                // once per app run instead of once per tile per refresh.
                var face = CachedFace(tile);
                if (i >= _handPool.Count) CreateHandSlot(i, tile, face, onTap);
                var b = _handPool[i];
                b.gameObject.SetActive(true);
                b.name = "Tile_" + i;
                ApplyHandFace(i, face);
                _handPoolLabels[i].text = face == null ? Tile.FaceText(tile) : "";
                _handPoolLabels[i].color = Palette.Ink;
                b.onClick.RemoveAllListeners();
                b.onClick.AddListener(() => { SfxManager.PlayTileClick(); onTap(tile); });
                UiFactory.Place(b.GetComponent<RectTransform>(), -560 + i * 86, -480, 80, 110);
            }
            for (int i = hand.Count; i < _handPool.Count; i++)
                _handPool[i].gameObject.SetActive(false);
        }

        /// <summary>Creates one pooled hand slot through the exact
        /// MakeButton call BuildHand always used; later refreshes reuse
        /// the slot instead of creating a new button.</summary>
        private void CreateHandSlot(int index, int tile, Sprite face, Action<int> onTap)
        {
            var b = UiFactory.MakeButton(_handRoot, "Tile_" + index,
                face == null ? Tile.FaceText(tile) : "",
                Palette.TileFace,
                () => { SfxManager.PlayTileClick(); onTap(tile); }, face);
            _handPool.Add(b);
            _handPoolImages.Add(b.GetComponent<Image>());
            _handPoolLabels.Add(b.GetComponentInChildren<Text>());
            _handPoolGlows.Add(b.GetComponent<ButtonGlow>());
        }

        /// <summary>Points a pooled slot at a new face, mirroring
        /// UiFactory.MakeButton's sprite handling exactly: with a face
        /// sprite the button shows it sliced in white and the glow base
        /// is white; without one, MakeButton substitutes the colour
        /// placeholder from HallArt.ForColor (same white/sliced setup),
        /// or the solid palette colour when even that is missing.</summary>
        private void ApplyHandFace(int slot, Sprite face)
        {
            var img = _handPoolImages[slot];
            Sprite sprite = face;
            if (sprite == null) sprite = HallArt.ForColor(Palette.TileFace);
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = Image.Type.Sliced;
                img.color = Color.white;
                _handPoolGlows[slot].baseColor = Color.white;
            }
            else
            {
                img.sprite = null;
                img.type = Image.Type.Simple;
                img.color = Palette.TileFace;
                _handPoolGlows[slot].baseColor = Palette.TileFace;
            }
        }

        static string SuitName(int suit)
        {
            return suit == 0 ? Localization.Get("万") : suit == 1 ? Localization.Get("条") : Localization.Get("筒");
        }

        void ShowResult()
        {
            var r = _game.GetSettlement();
            // 人类赢了（胡牌或豆子净增）才播胜利长 BGM；输了继续牌桌 BGM。
            // 结算面板的“再来一局 / 回大厅”会重载场景，场景 BGM 随之切回。
            if (r != null && r.seats != null && r.seats.Length > 0
                && (r.seats[0].isHu || r.seats[0].beansDelta > 0))
                AudioManager.PlayBgmWinLong();
            Panels.ShowSettlement(gameObject, r,
                () => { SceneLoader.LoadTable(); },
                () => { SceneLoader.LoadHall(); });
            // 结算表情反应（第二批 Emote2）：每局只触发一次。
            if (!_settlementReactionShown)
            {
                _settlementReactionShown = true;
                ShowSettlementEmotes(r, _game.fenKong.ConsecutiveWins, _game.fenKong.ConsecutiveLosses);
            }
            // 结算后豆子不足（低于一局底分 5 倍 = 1000万）时提示充值，只弹一次。
            if (!_rechargePromptShown)
            {
                var profile = new ProfileStore();
                long lowThreshold = GameManager.BaseScore * 5;
                if (profile.Beans < lowThreshold)
                {
                    _rechargePromptShown = true;
                    RechargePanel.ShopPrompt(gameObject, profile, null, Localization.Get("本局结束，豆子不足 ") + BeansFormat.Format(lowThreshold) + Localization.Get("。"));
                }
            }
        }

        /// <summary>联网结算：服务端算好整局结算（SettlementResult 转换后复用同一结算面板）。
        /// 豆子余额以服务端 myBeans 为准（本地缓存已由服务端接口同步）。</summary>
        void ShowOnlineResult(SettlementResult r)
        {
            if (_onlineResultShown) return;
            _onlineResultShown = true;
            // 人类赢了（胡牌或豆子净增）才播胜利长 BGM；输了继续牌桌 BGM。
            // 结算面板的“再来一局 / 回大厅”会重载场景，场景 BGM 随之切回。
            if (r != null && r.seats != null && r.seats.Length > 0
                && (r.seats[0].isHu || r.seats[0].beansDelta > 0))
                AudioManager.PlayBgmWinLong();
            Panels.ShowSettlement(gameObject, r,
                () => { SceneLoader.LoadTable(); },
                () => { SceneLoader.LoadHall(); });
            // 结算表情反应（第二批 Emote2）：联网无客户端 FenKong，
            // 用本地静态连胜/连败计数（ShowOnlineResult 每局只进一次）。
            {
                bool humanWon = r != null && r.seats != null && r.seats.Length > 0
                    && (r.seats[0].isHu || r.seats[0].beansDelta > 0);
                bool humanLost = r != null && r.seats != null && r.seats.Length > 0
                    && !r.seats[0].isHu && r.seats[0].beansDelta < 0;
                if (humanWon) { _onlineWinStreak++; _onlineLoseStreak = 0; }
                else if (humanLost) { _onlineLoseStreak++; _onlineWinStreak = 0; }
                ShowSettlementEmotes(r, _onlineWinStreak, _onlineLoseStreak);
            }
            if (!_rechargePromptShown)
            {
                long lowThreshold = GameManager.BaseScore * 5;
                if (_server.LastMyBeans < lowThreshold)
                {
                    _rechargePromptShown = true;
                    var profile = new ProfileStore();
                    RechargePanel.ShopPrompt(gameObject, profile, null, Localization.Get("本局结束，豆子不足 ") + BeansFormat.Format(lowThreshold) + Localization.Get("。"));
                }
            }
        }

        void Restart()
        {
            if (_online)
            {
                // 联网“再来一局”：旧房间 30 秒后才回收，先全新重连再进房。
                _server.Rematch((ok, msg) =>
                {
                    if (this == null) return;
                    if (!ok)
                    {
                        if (_statusText != null) _statusText.text = Localization.Get(msg) + Localization.Get("，请返回大厅重试");
                    }
                    else
                    {
                        _onlineResultShown = false;
                        _rechargePromptShown = false;
                        _settlementReactionShown = false;
                        _emoteRotation = 0;
                        _fxGameCount++;
                        _lastOnlineHandCount = -1;
                        _onlineDiscardSfxSeen = false;
                        _sfxOnlineDiscardSeat = -2;
                        _comboGangSeat = -1; _comboGangCount = 0;
                        PlayGameStartSounds();
                        Refresh();
                    }
                });
                return;
            }
            SceneLoader.LoadTable();
        }

        void OpenMenu() { Panels.ShowTableMenu(gameObject, () => SceneLoader.LoadHall(), Restart); }
        void ShowTileTypes() { Panels.ShowTileTypes(gameObject); }
        void OpenChat() { Panels.ShowChat(gameObject, _game); }

        // ---- SFX / effect wiring helpers (sound + display only) ----

        private void PlayGameStartSounds()
        {
            SfxManager.PlayShuffle();
            SfxManager.PlayGameStart();
            SfxManager.PlayGameDeal();
        }

        /// <summary>True while the human has a decision to make: their
        /// own turn, or a claim window on someone else's discard. Online
        /// it is exactly ServerGame.IsMyTurn.</summary>
        private bool ComputeActNeeded()
        {
            if (_online)
                return _server != null && _server.State != null && _server.IsMyTurn;
            if (_game == null || _game.gameOver || _game.seats[0] == null) return false;
            if (_game.awaitingHumanClaim) return true;
            return _game.currentSeat == 0 && _game.seats[0].state == SeatState.Playing;
        }

        /// <summary>Hu sound (local, via GameManager.OnHu): a hu made on
        /// the seat's own turn is a self-draw (zimo / gang-flower) and
        /// plays the zimo clip; a discard claim or a rob-gang plays the
        /// plain hu clip.</summary>
        private void OnHuSfx(int seat, int fan)
        {
            bool zimo = seat == _game.currentSeat && !_game.seats[seat].isQiangGang;
            if (zimo) SfxManager.PlayZimo();
            else SfxManager.PlayHu();
        }

        private void OnGangSfx(int seat, GangKind kind)
        {
            SfxManager.PlayGang();
            ShowTableEffect(FxGangImpact((seat + _fxGameCount) % 8), seat, 260f, 1.0f);
            TrackGangCombo(seat);
        }

        /// <summary>Consecutive gangs by the same seat （连杠）: the
        /// second gang in a row plays the combo sound and shows the
        /// Combo2 flash at that seat. Any other seat's gang restarts
        /// the chain.</summary>
        private void TrackGangCombo(int seat)
        {
            if (seat == _comboGangSeat) _comboGangCount++;
            else { _comboGangSeat = seat; _comboGangCount = 1; }
            if (_comboGangCount >= 2)
            {
                SfxManager.PlayCombo();
                ShowTableEffect(FxCombo(_comboGangCount % 8), seat, 300f, 1.2f);
            }
        }

        /// <summary>EffectsArt batch for the current game: batches
        /// 1-15 rotate one per game (_fxGameCount advances in
        /// StartLocal / online join / online rematch). All four table
        /// effects fetch from the same batch, so one game has one
        /// coherent effect theme. Index ranges stay inside every
        /// batch's variant count (PengFlash/Combo >= 8, HuGlow >= 10,
        /// GangImpact >= 8), and an out-of-range fetch returns null,
        /// which ShowTableEffect treats as a no-op.</summary>
        private int FxGroup { get { return _fxGameCount % 15 + 1; } }

        private Sprite FxPengFlash(int index)
        {
            switch (FxGroup)
            {
                case 1: return EffectsArt.PengFlash(index);
                case 2: return EffectsArt.PengFlash2(index);
                case 3: return EffectsArt.PengFlash3(index);
                case 4: return EffectsArt.PengFlash4(index);
                case 5: return EffectsArt.PengFlash5(index);
                case 6: return EffectsArt.PengFlash6(index);
                case 7: return EffectsArt.PengFlash7(index);
                case 8: return EffectsArt.PengFlash8(index);
                case 9: return EffectsArt.PengFlash9(index);
                case 10: return EffectsArt.PengFlash10(index);
                case 11: return EffectsArt.PengFlash11(index);
                case 12: return EffectsArt.PengFlash12(index);
                case 13: return EffectsArt.PengFlash13(index);
                case 14: return EffectsArt.PengFlash14(index);
                default: return EffectsArt.PengFlash15(index);
            }
        }

        private Sprite FxCombo(int index)
        {
            switch (FxGroup)
            {
                case 1: return EffectsArt.Combo(index);
                case 2: return EffectsArt.Combo2(index);
                case 3: return EffectsArt.Combo3(index);
                case 4: return EffectsArt.Combo4(index);
                case 5: return EffectsArt.Combo5(index);
                case 6: return EffectsArt.Combo6(index);
                case 7: return EffectsArt.Combo7(index);
                case 8: return EffectsArt.Combo8(index);
                case 9: return EffectsArt.Combo9(index);
                case 10: return EffectsArt.Combo10(index);
                case 11: return EffectsArt.Combo11(index);
                case 12: return EffectsArt.Combo12(index);
                case 13: return EffectsArt.Combo13(index);
                case 14: return EffectsArt.Combo14(index);
                default: return EffectsArt.Combo15(index);
            }
        }

        private Sprite FxHuGlow(int index)
        {
            switch (FxGroup)
            {
                case 1: return EffectsArt.HuGlow(index);
                case 2: return EffectsArt.HuGlow2(index);
                case 3: return EffectsArt.HuGlow3(index);
                case 4: return EffectsArt.HuGlow4(index);
                case 5: return EffectsArt.HuGlow5(index);
                case 6: return EffectsArt.HuGlow6(index);
                case 7: return EffectsArt.HuGlow7(index);
                case 8: return EffectsArt.HuGlow8(index);
                case 9: return EffectsArt.HuGlow9(index);
                case 10: return EffectsArt.HuGlow10(index);
                case 11: return EffectsArt.HuGlow11(index);
                case 12: return EffectsArt.HuGlow12(index);
                case 13: return EffectsArt.HuGlow13(index);
                case 14: return EffectsArt.HuGlow14(index);
                default: return EffectsArt.HuGlow15(index);
            }
        }

        private Sprite FxGangImpact(int index)
        {
            switch (FxGroup)
            {
                case 1: return EffectsArt.GangImpact(index);
                case 2: return EffectsArt.GangImpact2(index);
                case 3: return EffectsArt.GangImpact3(index);
                case 4: return EffectsArt.GangImpact4(index);
                case 5: return EffectsArt.GangImpact5(index);
                case 6: return EffectsArt.GangImpact6(index);
                case 7: return EffectsArt.GangImpact7(index);
                case 8: return EffectsArt.GangImpact8(index);
                case 9: return EffectsArt.GangImpact9(index);
                case 10: return EffectsArt.GangImpact10(index);
                case 11: return EffectsArt.GangImpact11(index);
                case 12: return EffectsArt.GangImpact12(index);
                case 13: return EffectsArt.GangImpact13(index);
                case 14: return EffectsArt.GangImpact14(index);
                default: return EffectsArt.GangImpact15(index);
            }
        }

        /// <summary>Transient UI effect sprite over the table, in the
        /// spirit of the 3D hu beam: created on the table canvas at the
        /// seat's side, destroyed after the given seconds. A missing
        /// sprite is a no-op; raycast is off so it never blocks taps.</summary>
        private void ShowTableEffect(Sprite sprite, int seat, float size, float seconds)
        {
            if (sprite == null || _canvas == null) return;
            var go = new GameObject("TableFx");
            go.transform.SetParent(_canvas.transform, false);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = Color.white;
            img.raycastTarget = false;
            float x = seat == 1 ? 830f : seat == 3 ? -830f : 0f;
            float y = seat == 2 ? 300f : seat == 0 ? -380f : 0f;
            UiFactory.Place(img.GetComponent<RectTransform>(), x, y, size, size);
            Destroy(go, seconds);
        }

        /// <summary>Tile face sprite cache (audit M3): TileArt.Face does
        /// a Resources.Load on every call and BuildHand rebuilds the
        /// whole hand on every refresh, so each kind is now loaded once
        /// per app run. Null results are cached too — a kind whose art
        /// is missing keeps falling back to the text face, exactly as
        /// before, just without the repeated Load.</summary>
        private static Sprite CachedFace(int tile)
        {
            Sprite face;
            if (_faceCache.TryGetValue(tile, out face)) return face;
            face = TileArt.Face(tile);
            _faceCache[tile] = face;
            return face;
        }

        private static string[] Emote2Keys(int character)
        {
            return character == 0 ? CharacterArt.ChuanmeiziEmotes2
                : character == 1 ? CharacterArt.LaochakeEmotes2
                : CharacterArt.YaojigeEmotes2;
        }

        // Preferred emote keys for the hu / gang triggers, in priority
        // order: the first one present in the current batch's key list
        // for that character wins. Every batch 1-9 has at least one
        // match for each list (batch 4 hu -> "money", batch 7 gang ->
        // "rush", batch 9 gang -> "cheer2"); the fallback in
        // ShowBotEmoteRotating covers any future gap.
        private static readonly string[] HuEmoteKeys =
        {
            "victory", "celebrate", "proud", "ecstatic_proud", "excited",
            "thrilled", "cheer", "cheers", "laugh_big", "beard_laugh",
            "hearty", "confident", "festive", "streak", "final",
            "congrats2", "cheer2", "starstruck", "money", "love",
        };

        private static readonly string[] GangEmoteKeys =
        {
            "excited", "fired", "confident", "proud", "determined",
            "cheer", "clap", "salute", "smug", "haughty",
            "serious", "focused", "allin", "money", "thumbsup",
            "hearty", "approving", "rush", "cheer2", "congrats2",
        };

        /// <summary>Key list of one emote batch (1-9) for one
        /// character; batch 1 is the unsuffixed name arrays.</summary>
        private static string[] EmoteGroupKeys(int group, int character)
        {
            switch (group)
            {
                case 1:
                    return character == 0 ? CharacterArt.ChuanmeiziEmotes
                        : character == 1 ? CharacterArt.LaochakeEmotes
                        : CharacterArt.YaojigeEmotes;
                case 2:
                    return character == 0 ? CharacterArt.ChuanmeiziEmotes2
                        : character == 1 ? CharacterArt.LaochakeEmotes2
                        : CharacterArt.YaojigeEmotes2;
                case 3:
                    return character == 0 ? CharacterArt.ChuanmeiziEmotes3
                        : character == 1 ? CharacterArt.LaochakeEmotes3
                        : CharacterArt.YaojigeEmotes3;
                case 4:
                    return character == 0 ? CharacterArt.ChuanmeiziEmotes4
                        : character == 1 ? CharacterArt.LaochakeEmotes4
                        : CharacterArt.YaojigeEmotes4;
                case 5:
                    return character == 0 ? CharacterArt.ChuanmeiziEmotes5
                        : character == 1 ? CharacterArt.LaochakeEmotes5
                        : CharacterArt.YaojigeEmotes5;
                case 6:
                    return character == 0 ? CharacterArt.ChuanmeiziEmotes6
                        : character == 1 ? CharacterArt.LaochakeEmotes6
                        : CharacterArt.YaojigeEmotes6;
                case 7:
                    return character == 0 ? CharacterArt.ChuanmeiziEmotes7
                        : character == 1 ? CharacterArt.LaochakeEmotes7
                        : CharacterArt.YaojigeEmotes7;
                case 8:
                    return character == 0 ? CharacterArt.ChuanmeiziEmotes8
                        : character == 1 ? CharacterArt.LaochakeEmotes8
                        : CharacterArt.YaojigeEmotes8;
                default:
                    return character == 0 ? CharacterArt.ChuanmeiziEmotes9
                        : character == 1 ? CharacterArt.LaochakeEmotes9
                        : CharacterArt.YaojigeEmotes9;
            }
        }

        /// <summary>Emote texture of one batch (1-9); batch 1 is
        /// name-based, so its index goes through the key list first.
        /// Batches 2-9 clamp the index internally.</summary>
        private static Texture2D EmoteGroupTexture(int group, int character, int index)
        {
            switch (group)
            {
                case 1:
                    var keys = EmoteGroupKeys(1, character);
                    if (keys == null || keys.Length == 0) return null;
                    return CharacterArt.PortraitEmote(character,
                        keys[Mathf.Clamp(index, 0, keys.Length - 1)]);
                case 2: return CharacterArt.Emote2(character, index);
                case 3: return CharacterArt.Emote3(character, index);
                case 4: return CharacterArt.Emote4(character, index);
                case 5: return CharacterArt.Emote5(character, index);
                case 6: return CharacterArt.Emote6(character, index);
                case 7: return CharacterArt.Emote7(character, index);
                case 8: return CharacterArt.Emote8(character, index);
                default: return CharacterArt.Emote9(character, index);
            }
        }

        /// <summary>Portrait emote from the rotating nine-batch pool:
        /// each call advances _emoteRotation, so consecutive in-game
        /// events (discard / hu / gang, local and online) cycle
        /// batches 1-9 in order. With preferredKeys the pick is the
        /// first key of that list present in the batch (hu/gang keep
        /// their celebratory / bold faces in every batch); without
        /// one the index rotates through the whole batch (discard
        /// chatter). The portrait reverts through the same Update
        /// timer as the mood variants, after exactly the seconds the
        /// caller passes — the same durations the triggers always
        /// used (discard 2.5 s bubble, hu 3 s, gang 2 s). A missing
        /// texture is a silent no-op and leaves the mood variant the
        /// caller already set untouched.</summary>
        private void ShowBotEmoteRotating(int seat, string[] preferredKeys, float seconds)
        {
            if (seat < 1 || seat > 3 || _botPortraits[seat] == null) return;
            int character = seat - 1;
            int group = _emoteRotation % 9 + 1;
            _emoteRotation++;
            var keys = EmoteGroupKeys(group, character);
            if (keys == null || keys.Length == 0) return;
            int index = -1;
            if (preferredKeys != null)
            {
                foreach (var want in preferredKeys)
                {
                    index = System.Array.IndexOf(keys, want);
                    if (index >= 0) break;
                }
            }
            if (index < 0) index = (_emoteRotation + seat) % keys.Length;
            string cacheKey = "g" + group + ":" + character + ":" + index;
            Sprite sprite;
            if (!_emoteSpriteCache.TryGetValue(cacheKey, out sprite))
            {
                var tex = EmoteGroupTexture(group, character, index);
                sprite = tex == null ? null
                    : Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                _emoteSpriteCache[cacheKey] = sprite;
            }
            if (sprite == null) return;
            _botPortraits[seat].sprite = sprite;
            _portraitRevertAt[seat] = Time.time + seconds;
        }

        /// <summary>Swap a bot's portrait to a batch-2 emote for 3 s
        /// (the existing Update timer reverts it to the front portrait)
        /// and pop the text bubble with it. Missing art is a silent
        /// no-op. Emote textures are cached as sprites per character+key.</summary>
        private void ShowBotEmote2(int seat, string key, string bubbleText)
        {
            if (seat < 1 || seat > 3 || _botPortraits[seat] == null) return;
            int character = seat - 1;
            int index = System.Array.IndexOf(Emote2Keys(character), key);
            if (index < 0) return;
            string cacheKey = character + ":" + key;
            Sprite sprite;
            if (!_emoteSpriteCache.TryGetValue(cacheKey, out sprite))
            {
                var tex = CharacterArt.Emote2(character, index);
                sprite = tex == null ? null
                    : Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                _emoteSpriteCache[cacheKey] = sprite;
            }
            if (sprite == null) return;
            _botPortraits[seat].sprite = sprite;
            _portraitRevertAt[seat] = Time.time + 3f;
            if (!string.IsNullOrEmpty(bubbleText)) ShowBotEmote(seat, bubbleText);
        }

        /// <summary>Settlement emote reactions for the three bots using
        /// batch-2 emotes: a bot that hu'd celebrates, the others sulk;
        /// on a 3+ game human win streak the bots admire instead, and
        /// on a 3+ loss streak they comfort / tease. Keys follow
        /// CHARACTER_EMOTES_WIRING.md, resolved by name, never by
        /// hand-written indices.</summary>
        private void ShowSettlementEmotes(SettlementResult r, int winStreak, int loseStreak)
        {
            if (r == null || r.seats == null) return;
            for (int seat = 1; seat < 4 && seat < r.seats.Length; seat++)
            {
                int character = seat - 1;
                string key, text;
                if (r.seats[seat].isHu)
                {
                    key = character == 0 ? "proud" : character == 1 ? "hearty" : "confident";
                    text = Localization.Get("胡了！");
                }
                else if (winStreak >= 3)
                {
                    key = character == 0 ? "expect" : character == 1 ? "approving" : "admire";
                    text = Localization.Get("厉害！");
                }
                else if (loseStreak >= 3)
                {
                    key = character == 0 ? "touched" : character == 1 ? "calm" : "sly";
                    text = Localization.Get("别灰心");
                }
                else
                {
                    key = character == 0 ? "wronged" : character == 1 ? "wry" : "gloomy";
                    text = Localization.Get("唉");
                }
                ShowBotEmote2(seat, key, text);
            }
        }
    }
}
