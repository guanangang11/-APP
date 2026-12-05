using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>联网对局控制器：客户端只发操作、只收状态，牌、bot、分控、结算
    /// 全由服务端算。本地 GameManager 的逻辑原样保留，走本地模式时用；
    /// 联网模式走这里，两套不互相干扰。
    /// 协议见 server/README.md：WS /ws，JSON 消息。
    /// 注意：本类不是 MonoBehaviour，协程（join 超时）借 PaymentCoroutineHost 跑；
    /// 场景销毁时必须调 Dispose() 取消订阅，否则旧实例会继续收消息。</summary>
    public class ServerGame
    {
        public event Action OnStateChanged;
        public event Action<string> OnLog;
        public event Action<SettlementResult> OnSettlement;
        public event Action<string> OnError;

        public bool InRoom { get; private set; }
        public string RoomId { get; private set; }
        public GameStateDto State { get; private set; }
        /// <summary>最近一次结算时服务端的豆子余额（结算后低豆提示用）。</summary>
        public long LastMyBeans { get; private set; }

        public bool IsMyTurn
        {
            get { return State != null && State.phase == "playing" && State.currentSeat == 0; }
        }

        public List<int> MyHand
        {
            get
            {
                if (State == null || State.myHand == null) return new List<int>();
                return new List<int>(State.myHand);
            }
        }

        public int MyMissingSuit
        {
            get
            {
                if (State == null || State.seats == null || State.seats.Length == 0) return 0;
                return State.seats[0].missingSuit;
            }
        }

        public bool GameOver
        {
            get { return State != null && State.phase == "over"; }
        }

        public GameOptions Options
        {
            get
            {
                var o = new GameOptions();
                if (State == null || State.options == null) return o;
                o.CanHu = State.options.canHu;
                o.CanPeng = State.options.canPeng;
                o.CanRobGang = State.options.canRobGang;
                o.AwaitingMissing = State.options.awaitingMissing;
                if (State.options.canGang != null)
                    foreach (var g in State.options.canGang) o.CanGangTiles.Add(g.tile);
                return o;
            }
        }

        private bool _joinWaiting;
        private Action<bool, string> _joinCallback;
        private bool _joinRetried;
        private bool _disposed;
        private int _lastHuCount = -1;
        /// <summary>累计统计防重复：已记过统计的房间号。settlement 一局只下发一次，
        /// 但断线重连/恢复可能重发，同一 roomId 只记一次；Rematch 时清空。</summary>
        private string _statsRecordedRoomId;
        /// <summary>刚收到 joined（新进房或断线重连恢复）时置位：紧随其后的第一份
        /// state 是服务端给的完整快照（开局 emitState / resume 重发），不是增量变化，
        /// ApplyState 要按“重建”处理：只同步基线，不补播胡牌特效。</summary>
        private bool _resyncPending;

        public ServerGame()
        {
            NetworkClient.Instance.OnMessage += HandleMessage;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _joinWaiting = false;
            _joinCallback = null;
            try { NetworkClient.Instance.OnMessage -= HandleMessage; } catch { }
        }

        /// <summary>匹配进房：发 join，等服务端 joined。10 秒超时回调失败。
        /// 若服务端报 already_in_room（旧房间 30 秒内未回收），先全新重连一次再 join。</summary>
        public void Join(Action<bool, string> cb)
        {
            if (_disposed) { cb(false, Localization.Get("对局已结束")); return; }
            if (!NetworkClient.Instance.IsAuthed)
            {
                cb(false, Localization.Get("未连接服务器"));
                return;
            }
            _joinCallback = cb;
            _joinWaiting = true;
            _joinRetried = false;
            NetworkClient.Instance.SendRaw("{\"type\":\"join\"}");
            PaymentCoroutineHost.Instance.StartCoroutine(JoinTimeoutCo());
        }

        private IEnumerator JoinTimeoutCo()
        {
            float waited = 0f;
            while (_joinWaiting && waited < 10f)
            {
                waited += Time.deltaTime;
                yield return null;
            }
            if (_joinWaiting)
            {
                _joinWaiting = false;
                var cb = _joinCallback;
                _joinCallback = null;
                cb?.Invoke(false, Localization.Get("匹配超时，请重试"));
            }
        }

        /// <summary>“再来一局”：旧房间由服务端 30 秒后回收，直接 join 会报
        /// already_in_room；这里先全新重连（清掉旧房间号）再 join。</summary>
        public void Rematch(Action<bool, string> cb)
        {
            if (_disposed) { cb(false, Localization.Get("对局已结束")); return; }
            InRoom = false;
            RoomId = null;
            State = null;
            _statsRecordedRoomId = null;
            NetworkClient.Instance.ReconnectFresh((ok) =>
            {
                if (!ok) { cb(false, Localization.Get("连接服务器失败")); return; }
                Join(cb);
            });
        }

        // ---------- 发操作（只转发，校验与算分全在服务端） ----------

        public void SendSetMissing(int suit)
        {
            NetworkClient.Instance.SendRaw("{\"type\":\"set_missing\",\"suit\":" + suit + "}");
        }

        public void SendDiscard(int tile)
        {
            NetworkClient.Instance.SendRaw("{\"type\":\"discard\",\"tile\":" + tile + "}");
        }

        public void SendPeng()
        {
            NetworkClient.Instance.SendRaw("{\"type\":\"peng\"}");
        }

        public void SendGang(int tile)
        {
            NetworkClient.Instance.SendRaw("{\"type\":\"gang\",\"tile\":" + tile + "}");
        }

        public void SendHu()
        {
            NetworkClient.Instance.SendRaw("{\"type\":\"hu\"}");
        }

        public void SendPass()
        {
            NetworkClient.Instance.SendRaw("{\"type\":\"pass\"}");
        }

        // ---------- 收消息 ----------

        private void HandleMessage(string json)
        {
            if (_disposed || string.IsNullOrEmpty(json)) return;
            MsgTypeDto head = null;
            try { head = JsonUtility.FromJson<MsgTypeDto>(json); } catch { return; }
            if (head == null || string.IsNullOrEmpty(head.type)) return;
            switch (head.type)
            {
                case "joined":
                    try
                    {
                        var j = JsonUtility.FromJson<JoinedDto>(json);
                        if (j != null && !string.IsNullOrEmpty(j.roomId))
                        {
                            RoomId = j.roomId;
                            InRoom = true;
                            // 无论新房还是 resumed 恢复房，下一份 state 都是完整快照。
                            _resyncPending = true;
                            // 成就统计：记一个活跃日（同一天只记一次，与本地 NewGame 同口径）。
                            new ProfileStore().RecordActiveDay();
                        }
                    }
                    catch { }
                    if (_joinWaiting)
                    {
                        _joinWaiting = false;
                        var cb = _joinCallback;
                        _joinCallback = null;
                        cb?.Invoke(true, Localization.Get("已进房"));
                    }
                    break;
                case "state":
                    try
                    {
                        var s = JsonUtility.FromJson<GameStateDto>(json);
                        if (s != null) ApplyState(s);
                    }
                    catch (Exception e) { Debug.LogWarning("[ServerGame] state 解析失败：" + e.Message); }
                    break;
                case "settlement":
                    try
                    {
                        var s = JsonUtility.FromJson<SettlementDto>(json);
                        if (s != null) ApplySettlement(s);
                    }
                    catch (Exception e) { Debug.LogWarning("[ServerGame] settlement 解析失败：" + e.Message); }
                    break;
                case "log":
                    try
                    {
                        var l = JsonUtility.FromJson<LogDto>(json);
                        if (l != null && !string.IsNullOrEmpty(l.message)) OnLog?.Invoke(FormatLog(l.message, l.code, l.args));
                    }
                    catch { }
                    break;
                case "error":
                    try
                    {
                        var e = JsonUtility.FromJson<ErrorMsgDto>(json);
                        string err = e != null ? e.error ?? "" : "";
                        HandleError(err);
                    }
                    catch { }
                    break;
            }
        }

        private void HandleError(string err)
        {
            // already_in_room：旧房间未回收，全新重连一次再 join（只重试一次）。
            if (err == "already_in_room" && _joinWaiting && !_joinRetried)
            {
                _joinRetried = true;
                NetworkClient.Instance.ReconnectFresh((ok) =>
                {
                    if (_disposed) return;
                    if (!ok)
                    {
                        _joinWaiting = false;
                        var cb = _joinCallback;
                        _joinCallback = null;
                        cb?.Invoke(false, Localization.Get("连接服务器失败"));
                        return;
                    }
                    NetworkClient.Instance.SendRaw("{\"type\":\"join\"}");
                });
                return;
            }
            OnError?.Invoke(ServerErrorText(err));
        }

        // L7 消息代码制：code → 中文模板（与服务器 game.js 的中文模板逐字一致，
        // 占位符 {0}{1}… 对应 args 顺序）。模板本身走 Localization.Get 取译文，
        // args 里的人名/牌名/番型名逐个查表翻译；豆子金额类日志的 args 是
        // 原始数字，走 BeansFormat 按当前语言格式化（万/亿 ↔ K/M/B）。
        private static readonly Dictionary<string, string> LogTemplates = new Dictionary<string, string>
        {
            { "log_fenkong_strong_hand", "分控：前期强手牌已发放" },
            { "log_game_start", "开局：血战到底，底分 {0}" },
            { "log_set_missing", "你定缺：{0}" },
            { "log_timeout_auto_discard", "你超时未操作，系统自动出牌" },
            { "log_rob_gang_hu", "{0} 抢杠胡！" },
            { "log_discard", "{0} 打出 {1}" },
            { "log_peng", "{0} 碰 {1}" },
            { "log_rob_gang_chance", "有人弯杠 {0}，你可以抢杠胡！" },
            { "log_gang", "{0} 杠 {1}（刮风下雨 +{2} 番）" },
            { "log_hu", "{0} {1}{2} 番（{3}）" },
            { "log_huazhu", "{0} 花猪 {1} 番" },
            { "log_chajiao", "{0} 查叫 {1} 番" },
            { "log_bankrupt_relief", "破产保护触发：补助 {0} 豆" },
            { "log_game_end", "对局结束，本局收益 {0} 豆" },
        };

        private static string FormatLog(string message, string code, string[] args)
        {
            string template;
            if (string.IsNullOrEmpty(code) || !LogTemplates.TryGetValue(code, out template))
                return Localization.Get(message);
            try
            {
                var fmtArgs = new object[args != null ? args.Length : 0];
                bool beansArg = code == "log_bankrupt_relief" || code == "log_game_end";
                for (int i = 0; i < fmtArgs.Length; i++)
                {
                    string a = args[i] ?? "";
                    long beans;
                    if (beansArg && i == 0 && long.TryParse(a, out beans))
                        fmtArgs[i] = BeansFormat.Format(beans);
                    else
                        fmtArgs[i] = TranslateLogArg(a);
                }
                return string.Format(System.Globalization.CultureInfo.InvariantCulture,
                    Localization.Get(template), fmtArgs);
            }
            catch { return Localization.Get(message); }
        }

        // 番型列表 arg 以「、」拼接：拆开逐个翻译再用本地化分隔符拼回；
        // 其余 arg 走 GetName（人名本体/机器人名查表，默认昵称带数字后缀也能译）。
        private static string TranslateLogArg(string a)
        {
            if (a != null && a.IndexOf('、') >= 0)
            {
                var parts = a.Split('、');
                for (int i = 0; i < parts.Length; i++) parts[i] = Localization.GetName(parts[i]);
                return string.Join(Localization.Get("、"), parts);
            }
            return Localization.GetName(a);
        }

        private void ApplyState(GameStateDto s)
        {
            // 完整快照重建判定：刚 joined 待同步、本实例还没状态、或房间号变了
            // （再来一局 Rematch 已把 State 清空，也走第一条）。重建时快照里的
            // huCount 是历史累计值：只更新基线，绝不能因为它比旧计数大就补播
            // 胡牌特效，否则断线重连一恢复就会对着早已胡过的牌再播一次光束。
            bool rebuild = _resyncPending || State == null
                || !string.Equals(s.roomId, State.roomId);
            int prevHu = _lastHuCount;
            State = s;
            if (s.huCount >= 0) _lastHuCount = s.huCount;
            // 胡牌数增加时 TableUI 播胡牌特效（用 OnStateChanged 触发方判断）。
            _huCountIncreased = !rebuild && prevHu >= 0 && s.huCount > prevHu;
            _resyncPending = false;
            if (s.logEntries != null && s.logEntries.Length > 0)
            {
                var le = s.logEntries[s.logEntries.Length - 1];
                if (le != null && !string.IsNullOrEmpty(le.message)) OnLog?.Invoke(FormatLog(le.message, le.code, le.args));
            }
            else if (s.log != null && s.log.Length > 0)
            {
                string last = s.log[s.log.Length - 1];
                if (!string.IsNullOrEmpty(last)) OnLog?.Invoke(Localization.Get(last));
            }
            OnStateChanged?.Invoke();
        }

        private bool _huCountIncreased;
        public bool HuCountIncreased { get { return _huCountIncreased; } }

        private void ApplySettlement(SettlementDto s)
        {
            LastMyBeans = s.myBeans;
            var r = new SettlementResult();
            r.wallExhausted = s.wallExhausted;
            r.bankruptProtected = s.bankruptProtected;
            r.reliefBeans = s.reliefBeans;
            r.maxFan = s.maxFan;
            if (s.seats != null)
            {
                for (int i = 0; i < s.seats.Length && i < GameManager.MaxPlayers; i++)
                {
                    var src = s.seats[i];
                    r.seats[i] = new SeatSettlement
                    {
                        name = src.name,
                        isHu = src.isHu,
                        fanTypes = src.fanTypes != null ? new List<string>(src.fanTypes) : new List<string>(),
                        huFan = src.huFan,
                        gangZhi = src.gangZhi,
                        gangWan = src.gangWan,
                        gangAn = src.gangAn,
                        gangScore = src.gangScore,
                        gangPaid = src.gangPaid,
                        chaJiao = src.chaJiao,
                        huaZhu = src.huaZhu,
                        beansDelta = src.beansDelta,
                        isGangFlower = src.isGangFlower,
                        isQiangGang = src.isQiangGang,
                    };
                }
            }
            // 累计统计（联网口径与本地 GameManager 一致，只记真人座位 seats[0]）：
            // 同一 roomId 只记一次，防 settlement 重发重复累加；本地与联网是两条
            // 互斥路径（TableUI 按模式二选一），同一局不会两边都记。
            if (s.seats != null && s.seats.Length > 0 && s.seats[0] != null
                && !string.Equals(_statsRecordedRoomId, s.roomId))
            {
                _statsRecordedRoomId = s.roomId;
                var me = s.seats[0];
                var store = new ProfileStore();
                if (me.isHu)
                {
                    store.AddHu();
                    // 自摸判定：番型含「自摸」且不是抢杠胡（与本地 DoHu 口径一致）。
                    bool zimo = !me.isQiangGang && me.fanTypes != null
                        && Array.IndexOf(me.fanTypes, "自摸") >= 0;
                    if (zimo) store.AddZimo();
                }
                // 结算 DTO 只给分项杠分（每杠固定番：直 2 / 弯 6 / 暗 6，与
                // MahjongRules.GangScore 及服务端 rules.js 一致），按番数反推杠数一次记完。
                int gangs = me.gangZhi / 2 + me.gangWan / 6 + me.gangAn / 6;
                if (gangs > 0) store.AddGang(gangs);
                // 一局一次；RecordGameWin 对净输/零无副作用。
                store.RecordGameWin(s.myNetBeans);
                // 成就补全统计（ACH_FULL_98）：联网只有结算快照、没有局内过程，
                // hasProcessData=false——能从终局判的（胜场/番型字符串类牌型/
                // 绝地反击/节流/按天聚合）照常落账，过程类（断幺/门清/海底捞/
                // 天听/逆风/完美/妙手）不落账，口径见 ACH_FULL_98.md。
                bool serverFirst = true;
                int serverOthersHu = 0;
                for (int i = 1; i < s.seats.Length && i < GameManager.MaxPlayers; i++)
                {
                    if (s.seats[i] == null) continue;
                    if (s.seats[i].beansDelta > me.beansDelta) serverFirst = false;
                    if (s.seats[i].isHu) serverOthersHu++;
                }
                store.RecordGameSummary(new GameStatSummary
                {
                    humanHu = me.isHu,
                    humanFan = me.huFan,
                    fanTypes = me.fanTypes != null ? new List<string>(me.fanTypes) : null,
                    isGangFlower = me.isGangFlower,
                    isQiangGang = me.isQiangGang,
                    zimoThisGame = (me.isHu && !me.isQiangGang && me.fanTypes != null
                        && Array.IndexOf(me.fanTypes, "自摸") >= 0) ? 1 : 0,
                    humanNetBeans = s.myNetBeans,
                    humanFirst = serverFirst,
                    othersHuCount = serverOthersHu,
                    hasProcessData = false,
                });
            }
            // 结算面板显示的“本局收益”以服务端 myNetBeans 为准（与 seats[0] 一致）。
            OnSettlement?.Invoke(r);
            OnStateChanged?.Invoke();
        }

        /// <summary>服务端错误码 → 中文提示。未知码原样返回，不闪退。</summary>
        public static string ServerErrorText(string code)
        {
            switch (code)
            {
                case "must_discard_missing_suit_first": return Localization.Get("定缺的牌要先打出去");
                case "not_your_turn": return Localization.Get("还没轮到你出牌");
                case "tile_not_in_hand": return Localization.Get("手里没有这张牌");
                case "not_in_room": return Localization.Get("还没进房间，请重新匹配");
                case "already_in_room": return Localization.Get("已在房间中");
                case "game_over": return Localization.Get("本局已结束");
                case "auth_required": return Localization.Get("请先登录");
                case "unauthorized": return Localization.Get("登录已过期，请重新进大厅");
                case "invalid_missing_suit": return Localization.Get("定缺选择无效");
                case "invalid_state": return Localization.Get("当前状态不能进行此操作");
                case "no_claim_window": return Localization.Get("当前没有待认领的牌");
                case "cannot_peng": return Localization.Get("现在不能碰");
                case "cannot_gang": return Localization.Get("现在不能杠");
                case "cannot_hu": return Localization.Get("现在不能胡");
                case "unknown_type": return Localization.Get("未知消息类型");
                case "bad_json": return Localization.Get("消息格式错误");
                case "bad_message": return Localization.Get("消息格式错误");
                default: return string.IsNullOrEmpty(code) ? Localization.Get("操作失败") : code;
            }
        }
    }

    /// <summary>服务端下发的操作选项（快照 options 字段的客户端视图）。</summary>
    public class GameOptions
    {
        public bool CanHu;
        public bool CanPeng;
        public bool CanRobGang;
        public bool AwaitingMissing;
        public List<int> CanGangTiles = new List<int>();
        public bool HasClaim { get { return CanHu || CanPeng || CanRobGang; } }
    }
}
