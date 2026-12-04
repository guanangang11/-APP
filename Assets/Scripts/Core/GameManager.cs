using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ChuanYue.Mahjong;

namespace ChuanYue.App
{
    public enum SeatState { Playing, Hu, Done }
    public class Seat
    {
        public string name; public bool isBot; public bool isHuman;
        public List<int> hand = new List<int>();
        public int[] counts = new int[Tile.Kinds];
        public List<int> peng = new List<int>();
        public List<int> gang = new List<int>();
        public List<int> discards = new List<int>();
        public int missingSuit;
        public SeatState state = SeatState.Playing;
        public int gangScore;
        public int huFan;
        public long beans;
        public BotBrain brain;
        // 杠分明细（刮风下雨）：直杠/弯杠/暗杠分开记。
        public int gangZhiScore;
        public int gangWanScore;
        public int gangAnScore;
        // 杠赔付：替别人杠付出的番数（直杠由点杠者付，弯杠/暗杠由其余三家各付）。
        public int gangPaid;
        // 查叫/查花猪净得（番，正=收入，负=赔付），仅牌墙摸完时产生。
        public int chaJiaoDelta;
        public int huaZhuDelta;
        // 番型明细与特殊胡牌标记。
        public List<string> fanTypes = new List<string>();
        public bool isGangFlower;
        public bool isQiangGang;
        // 本局豆子净增减（结算时算出）。long：底分 200万，单局输赢可达上千万。
        public long netBeans;
        public void AddTile(int t) { hand.Add(t); counts[t]++; }
        public void RemoveTile(int t) { hand.Remove(t); counts[t]--; }
        public void SortHand() { hand.Sort(); }
    }

    /// <summary>单家结算明细（结构化，供结算面板分项列出）。</summary>
    public class SeatSettlement
    {
        public string name;
        public bool isHu;
        public List<string> fanTypes = new List<string>();
        public int huFan;
        public int gangZhi;
        public int gangWan;
        public int gangAn;
        public int gangScore;
        public int gangPaid;
        public int chaJiao;
        public int huaZhu;
        public long beansDelta;
        public bool isGangFlower;
        public bool isQiangGang;
    }

    /// <summary>整局结构化结算数据。</summary>
    public class SettlementResult
    {
        public SeatSettlement[] seats = new SeatSettlement[GameManager.MaxPlayers];
        public bool wallExhausted;
        public bool bankruptProtected;
        public long reliefBeans;
        public int maxFan;
    }

    /// <summary>血战到底 game session. One human + three bots, always.</summary>
    public class GameManager : MonoBehaviour
    {
        public const long BaseScore = 2000000L;   // 普通场底分 200万（原版量级，×10000 放大前是 200）
        public const int MaxPlayers = 4;

        public Seat[] seats = new Seat[MaxPlayers];
        public int[] wall;
        public int wallPos;
        public int currentSeat;
        public int huCount;
        public bool gameOver;
        public int lastDiscardTile = -1;
        public int lastDiscardSeat = -1;
        public bool awaitingHumanClaim;

        public FenKong fenKong = new FenKong();
        public ProfileStore profile = new ProfileStore();
        public TaskStore tasks = new TaskStore();

        public event Action OnStateChanged;
        public event Action<string> OnLog;
        public event Action<int, int> OnHu;
        public event Action<int, GangKind> OnGang;

        private System.Random _rng = new System.Random();
        private int[] _lastDrawnTile = new int[MaxPlayers];
        private bool _dealing;
        // 杠上花：杠后补到的牌（未打出前有效）。
        private bool _gangFlowerPending;
        private int _gangFlowerTile = -1;
        // 抢杠：待人类决定的弯杠（被抢的牌、杠牌者、待恢复的杠）。
        private bool _awaitingRobGang;
        private int _robGangTile = -1;
        private int _robGangSeat = -1;
        private int _pendingGangSeat = -1;
        private int _pendingGangTile = -1;
        private GangKind _pendingGangKind = GangKind.None;
        private bool _resolvingRobGang;

        public void NewGame(string modeName)
        {
            _rng = new System.Random((int)DateTime.Now.Ticks);
            wall = MahjongRules.NewWall(_rng);
            wallPos = 0;
            huCount = 0; gameOver = false;
            awaitingHumanClaim = false;
            lastDiscardTile = -1; lastDiscardSeat = -1;
            _gangFlowerPending = false; _gangFlowerTile = -1;
            _awaitingRobGang = false; _robGangTile = -1; _robGangSeat = -1;
            _resolvingRobGang = false;
            for (int i = 0; i < 4; i++) _lastDrawnTile[i] = -1;
            // 分控：读持久化计数（重启不丢失）。
            profile.LoadFenKong(fenKong);
            // 分控 v2：豆子均衡基线（首次进游戏的豆子数，之后固定）。
            fenKong.SetBeansState(profile.Beans, profile.BeansBaseline);
            string[] botNames = { "川妹子", "老茶客", "幺鸡哥" };
            seats[0] = MakeSeat(profile.PlayerName, false, 0);
            for (int i = 1; i < 4; i++) seats[i] = MakeSeat(botNames[i - 1], true, i);
            // 分控：BotAggression 接入。Bias>=2 时 0.75，=1 时 0.9，<=-2 时 1.15，
            // 其余 1.0；新手前 3 局再降 10%。
            float agg = fenKong.BotAggression();
            if (fenKong.GamesPlayed < 3) agg *= 0.9f;
            for (int i = 1; i < 4; i++) seats[i].brain.SetAggression(agg);
            _dealing = true;
            for (int r = 0; r < 13; r++)
                for (int s = 0; s < 4; s++) DrawTo(s);
            DrawTo(0);
            _dealing = false;
            seats[0].missingSuit = 0;
            for (int s = 1; s < 4; s++) seats[s].missingSuit = WeakestSuit(seats[s]);
            // 分控 v2：前 5 局发强手牌（返回定缺花色建议，玩家仍可在牌桌改定缺）。
            int strongSuit = fenKong.DealStrongHand(seats[0].hand, wall, wallPos, _rng);
            if (strongSuit >= 0) seats[0].missingSuit = strongSuit;
            fenKong.NudgeOpeningHand(seats[0].hand, _rng);
            // 换牌后重算张数：DealStrongHand / NudgeOpeningHand 直接改手牌列表，
            // 发牌时累计的 counts 会过期（Nudge 之前也有此问题）。
            RebuildCounts(seats[0]);
            for (int s = 0; s < 4; s++) seats[s].SortHand();
            currentSeat = 0;
            Log("开局：" + modeName + "，底分 " + BeansFormat.Format(BaseScore) + "，分控 Bias " + fenKong.Bias);
            OnStateChanged?.Invoke();
        }

        /// <summary>按手牌列表重算 counts（换牌/微调后调用）。</summary>
        private void RebuildCounts(Seat s)
        {
            System.Array.Clear(s.counts, 0, s.counts.Length);
            foreach (int t in s.hand) s.counts[t]++;
        }

        private Seat MakeSeat(string name, bool bot, int idx)
        {
            var s = new Seat { name = name, isBot = bot, isHuman = !bot, beans = bot ? ProfileStore.DefaultBeans : profile.Beans };
            if (bot) s.brain = new BotBrain(1000 + idx * 77, BotPersonality.ForName(name));
            return s;
        }

        private int WeakestSuit(Seat s)
        {
            int best = 0, bestCount = int.MaxValue;
            for (int suit = 0; suit < 3; suit++)
            {
                int n = 0;
                for (int t = suit * 9; t < suit * 9 + 9; t++) n += s.counts[t];
                if (n < bestCount) { bestCount = n; best = suit; }
            }
            return best;
        }

        public void SetMissingSuit(int suit)
        {
            seats[0].missingSuit = suit;
            Log("你定缺：" + (suit == 0 ? "万" : suit == 1 ? "条" : "筒"));
            OnStateChanged?.Invoke();
        }

        /// <summary>摸牌，返回摸到的牌（牌墙空时 -1）。分控摸牌期影响只在对局中生效。</summary>
        private int DrawTo(int seat)
        {
            if (wallPos >= wall.Length) return -1;
            int drawn = wall[wallPos++];
            if (!_dealing)
            {
                int bias = fenKong.Bias;
                if (bias > 0 && seat == 0)
                {
                    // 新手/连败：玩家摸牌小概率换一张更靠向听牌的牌。
                    float chance = bias >= 2 ? 0.12f : 0.06f;
                    if (_rng.NextDouble() < chance) drawn = TryNudgeDraw(seats[seat], drawn);
                }
                else if (bias < 0 && seat != 0)
                {
                    // 连胜：bot 摸牌同理小幅受益。
                    float chance = bias <= -2 ? 0.12f : 0.06f;
                    if (_rng.NextDouble() < chance) drawn = TryNudgeDraw(seats[seat], drawn);
                }
            }
            seats[seat].AddTile(drawn);
            _lastDrawnTile[seat] = drawn;
            return drawn;
        }

        /// <summary>
        /// 摸牌微调：手牌无对子时，把摸到的牌换成手里已有的某张（凑成对子），
        /// 换入的牌不取定缺花色；摸到的牌本身能凑对时不换。只换一张，幅度小。
        /// </summary>
        private int TryNudgeDraw(Seat s, int drawn)
        {
            if (s.counts[drawn] >= 1) return drawn;
            bool hasPair = false;
            foreach (int t in s.hand) if (s.counts[t] >= 2) { hasPair = true; break; }
            if (hasPair) return drawn;
            var candidates = new List<int>();
            foreach (int t in s.hand)
                if (Tile.Suit(t) != s.missingSuit && !candidates.Contains(t)) candidates.Add(t);
            if (candidates.Count == 0) return drawn;
            return candidates[_rng.Next(candidates.Count)];
        }

        private void Log(string m) { OnLog?.Invoke(m); }

        /// <summary>Human discards. Returns false if the tile may not be discarded.</summary>
        public bool HumanDiscard(int tile)
        {
            var me = seats[0];
            if (gameOver || currentSeat != 0 || me.state != SeatState.Playing) return false;
            if (!me.hand.Contains(tile)) return false;
            foreach (int t in me.hand)
                if (Tile.Suit(t) == me.missingSuit && Tile.Suit(tile) != me.missingSuit)
                {
                    Log("定缺的牌要先打出去");
                    return false;
                }
            return DoDiscard(0, tile);
        }

        private bool DoDiscard(int seat, int tile)
        {
            var s = seats[seat];
            // 打出牌后杠上花窗口关闭（补牌已打出，不再算杠上花）。
            _gangFlowerPending = false;
            _gangFlowerTile = -1;
            s.RemoveTile(tile);
            s.discards.Add(tile);
            lastDiscardTile = tile; lastDiscardSeat = seat;
            Log(s.name + " 打出 " + Tile.Name(tile));
            OnStateChanged?.Invoke();
            // Human claim window: pause so the human can Peng / Hu on this discard.
            if (seat != 0 && seats[0].state == SeatState.Playing && HumanCanClaim(lastDiscardTile))
            {
                awaitingHumanClaim = true;
                OnStateChanged?.Invoke();
                return true;
            }
            for (int i = 1; i < 4; i++)
            {
                int o = (seat + i) % 4;
                if (o == 0) continue;
                if (TryClaimDiscard(o)) return true;
            }
            AdvanceTurn();
            return true;
        }

        private bool HumanCanClaim(int tile)
        {
            var me = seats[0];
            if (Tile.Suit(tile) == me.missingSuit) return false;
            if (MahjongRules.IsHu(AddTileCopy(me, tile))) return true;
            if (MahjongRules.CanPeng(me.counts, tile)) return true;
            return false;
        }

        /// <summary>Human passes on the discard: close the claim window, move on.</summary>
        public void HumanPass()
        {
            if (_awaitingRobGang)
            {
                // 放弃抢杠：恢复待定的弯杠继续进行。
                _awaitingRobGang = false;
                awaitingHumanClaim = false;
                int gs = _pendingGangSeat, gt = _pendingGangTile;
                GangKind gk = _pendingGangKind;
                _pendingGangSeat = -1; _pendingGangTile = -1; _pendingGangKind = GangKind.None;
                _resolvingRobGang = true;
                DoGang(gs, gk, gt, false);
                _resolvingRobGang = false;
                return;
            }
            if (!awaitingHumanClaim) return;
            awaitingHumanClaim = false;
            AdvanceTurn();
        }

        private bool TryClaimDiscard(int seat)
        {
            var s = seats[seat];
            if (s.state != SeatState.Playing) return false;
            if (MahjongRules.IsHu(AddTileCopy(s, lastDiscardTile)))
                return DoHu(seat, false, GangKind.None);
            if (s.isBot)
            {
                if (s.brain.WantGang(GangKind.ZhiGang, s.missingSuit, lastDiscardTile) &&
                    s.counts[lastDiscardTile] == 3 && Tile.Suit(lastDiscardTile) != s.missingSuit)
                    return DoGang(seat, GangKind.ZhiGang, lastDiscardTile, true);
                if (s.brain.WantPeng(s.counts, lastDiscardTile, s.missingSuit))
                    return DoPeng(seat, lastDiscardTile);
            }
            return false;
        }

        private int[] AddTileCopy(Seat s, int tile)
        {
            var c = (int[])s.counts.Clone(); c[tile]++; return c;
        }

        private bool DoPeng(int seat, int tile)
        {
            var s = seats[seat];
            s.RemoveTile(tile); s.RemoveTile(tile);
            s.peng.Add(tile);
            Log(s.name + " 碰 " + Tile.Name(tile));
            awaitingHumanClaim = false;
            currentSeat = seat;
            OnStateChanged?.Invoke();
            if (s.isBot) StartCoroutine(BotDiscardOnly(seat));
            return true;
        }

        /// <summary>
        /// 抢杠：弯杠时，若有玩家能胡这张牌，可抢杠胡（番数按自摸计），杠牌者不补牌。
        /// 人类可抢时打开认领窗口等人类决定；bot 可抢时直接胡。返回 true 表示杠被拦截。
        /// </summary>
        private bool TryRobGang(int gangSeat, int tile)
        {
            // 人类优先：人类能胡时等人类决定。
            if (gangSeat != 0 && seats[0].state == SeatState.Playing
                && Tile.Suit(tile) != seats[0].missingSuit
                && MahjongRules.IsHu(AddTileCopy(seats[0], tile)))
            {
                _robGangTile = tile; _robGangSeat = gangSeat;
                _pendingGangSeat = gangSeat; _pendingGangTile = tile; _pendingGangKind = GangKind.WanGang;
                _awaitingRobGang = true;
                awaitingHumanClaim = true;
                Log("有人弯杠 " + Tile.Name(tile) + "，你可以抢杠胡！");
                OnStateChanged?.Invoke();
                return true;
            }
            // bot 按座位顺序抢杠。
            for (int i = 1; i < 4; i++)
            {
                int o = (gangSeat + i) % 4;
                if (o == 0 || o == gangSeat) continue;
                var s = seats[o];
                if (s.state != SeatState.Playing) continue;
                if (Tile.Suit(tile) == s.missingSuit) continue;
                if (MahjongRules.IsHu(AddTileCopy(s, tile)))
                {
                    Log(s.name + " 抢杠胡！");
                    DoHu(o, true, GangKind.None, tile, true);
                    return true;
                }
            }
            return false;
        }

        private bool DoGang(int seat, GangKind kind, int tile, bool fromDiscard)
        {
            // 抢杠只针对弯杠。
            if (kind == GangKind.WanGang && !_resolvingRobGang)
            {
                if (TryRobGang(seat, tile)) return true;
            }
            var s = seats[seat];
            if (kind == GangKind.ZhiGang)
            {
                for (int i = 0; i < 3; i++) s.RemoveTile(tile);
            }
            else if (kind == GangKind.WanGang)
            {
                s.peng.Remove(tile); s.RemoveTile(tile);
            }
            else
            {
                for (int i = 0; i < 4; i++) s.RemoveTile(tile);
            }
            s.gang.Add(tile);
            int score = MahjongRules.GangScore(kind);
            s.gangScore += score;
            if (kind == GangKind.ZhiGang) s.gangZhiScore += score;
            else if (kind == GangKind.WanGang) s.gangWanScore += score;
            else s.gangAnScore += score;
            // 杠的赔付：直杠由点杠者一人付 2 番；弯杠/暗杠由其余三家各付 2 番。
            int discarder = fromDiscard ? lastDiscardSeat : -1;
            int[] pays = MahjongRules.GangPayments(kind, seat, discarder);
            for (int i = 0; i < 4; i++)
                if (pays[i] > 0) seats[i].gangPaid += pays[i];
            Log(s.name + " 杠 " + Tile.Name(tile) + "（刮风下雨 +" + score + " 番）");
            tasks.Record("gang");
            OnGang?.Invoke(seat, kind);
            // 杠后补牌：记录补到的牌，用于杠上花判定。
            int drawn = DrawTo(seat);
            _gangFlowerTile = drawn;
            _gangFlowerPending = drawn >= 0;
            s.SortHand();
            awaitingHumanClaim = false;
            currentSeat = seat;
            OnStateChanged?.Invoke();
            if (s.isBot) StartCoroutine(BotDiscardOnly(seat));
            return true;
        }

        public bool HumanPeng()
        {
            if (lastDiscardTile >= 0 && lastDiscardSeat != 0)
            {
                var me = seats[0];
                if (me.state == SeatState.Playing && MahjongRules.CanPeng(me.counts, lastDiscardTile)
                    && Tile.Suit(lastDiscardTile) != me.missingSuit)
                    return DoPeng(0, lastDiscardTile);
            }
            return false;
        }

        public bool HumanGang(int tile)
        {
            var me = seats[0];
            if (me.state != SeatState.Playing) return false;
            if (MahjongRules.CanAnGang(me.counts, tile)) return DoGang(0, GangKind.AnGang, tile, false);
            if (MahjongRules.CanWanGang(me.peng.ToArray(), tile)) return DoGang(0, GangKind.WanGang, tile, false);
            return false;
        }

        public bool HumanHu()
        {
            var me = seats[0];
            if (me.state != SeatState.Playing) return false;
            // 抢杠胡：人类认领弯杠。
            if (_awaitingRobGang && _robGangTile >= 0
                && MahjongRules.IsHu(AddTileCopy(me, _robGangTile)))
            {
                int rt = _robGangTile;
                _awaitingRobGang = false;
                awaitingHumanClaim = false;
                _pendingGangSeat = -1; _pendingGangTile = -1; _pendingGangKind = GangKind.None;
                Log(me.name + " 抢杠胡！");
                return DoHu(0, true, GangKind.None, rt, true);
            }
            int[] c = (int[])me.counts.Clone();
            if (MahjongRules.IsHu(c)) return DoHu(0, true, GangKind.None);
            if (lastDiscardTile >= 0 && MahjongRules.IsHu(AddTileCopy(me, lastDiscardTile)))
                return DoHu(0, false, GangKind.None);
            return false;
        }

        private bool DoHu(int seat, bool selfDrawn, GangKind kind)
        {
            return DoHu(seat, selfDrawn, kind, -1, false);
        }

        private bool DoHu(int seat, bool selfDrawn, GangKind kind, int winningTile, bool isQiangGang)
        {
            var s = seats[seat];
            s.state = SeatState.Hu;
            int[] c = (int[])s.counts.Clone();
            if (!selfDrawn && lastDiscardTile >= 0) c[lastDiscardTile]++;
            // 杠上花：杠后补牌即胡（自摸且补牌未打出）。
            bool isGangFlower = _gangFlowerPending && selfDrawn && !isQiangGang;
            if (winningTile < 0)
                winningTile = selfDrawn ? _lastDrawnTile[seat] : lastDiscardTile;
            // 明牌感知的番数与番型明细（碰/杠计入判定）。
            s.huFan = MahjongRules.Fan(c, selfDrawn, kind, winningTile, isGangFlower,
                s.peng.ToArray(), s.gang.ToArray());
            s.fanTypes = MahjongRules.FanTypes(c, selfDrawn, kind, winningTile, isGangFlower,
                s.peng.ToArray(), s.gang.ToArray());
            s.isGangFlower = isGangFlower;
            s.isQiangGang = isQiangGang;
            _gangFlowerPending = false;
            _gangFlowerTile = -1;
            awaitingHumanClaim = false;
            _awaitingRobGang = false;
            huCount++;
            string tag = isQiangGang ? "抢杠胡！" : isGangFlower ? "杠上花！" : "胡牌！";
            Log(s.name + " " + tag + s.huFan + " 番（" + string.Join("、", s.fanTypes.ToArray()) + "）");
            tasks.Record("hu");
            OnHu?.Invoke(seat, s.huFan);
            OnStateChanged?.Invoke();
            if (huCount >= 3 || wallPos >= wall.Length) EndGame();
            else AdvanceTurn();
            return true;
        }

        private void AdvanceTurn()
        {
            if (gameOver) return;
            for (int i = 1; i <= 4; i++)
            {
                int n = (currentSeat + i) % 4;
                if (seats[n].state == SeatState.Playing) { currentSeat = n; break; }
            }
            if (wallPos >= wall.Length) { EndGame(); return; }
            DrawTo(currentSeat);
            seats[currentSeat].SortHand();
            OnStateChanged?.Invoke();
            if (seats[currentSeat].isBot) StartCoroutine(BotTurn(currentSeat));
        }

        /// <summary>Bot discards without drawing (after Peng / Gang).</summary>
        private IEnumerator BotDiscardOnly(int seat)
        {
            var s = seats[seat];
            yield return new WaitForSeconds(s.brain.ThinkDelay());
            if (gameOver || s.state != SeatState.Playing) yield break;
            if (MahjongRules.IsHu(s.counts)) { DoHu(seat, true, GangKind.None); yield break; }
            int discard = s.brain.ChooseDiscard(s.counts, s.missingSuit, s.hand,
                AllDiscards(), OppPengTiles(seat));
            DoDiscard(seat, discard);
        }

        private IEnumerator BotTurn(int seat)
        {
            var s = seats[seat];
            yield return new WaitForSeconds(s.brain.ThinkDelay());
            if (gameOver || s.state != SeatState.Playing) yield break;
            if (MahjongRules.IsHu(s.counts)) { DoHu(seat, true, GangKind.None); yield break; }
            for (int t = 0; t < Tile.Kinds; t++)
            {
                if (MahjongRules.CanAnGang(s.counts, t) && Tile.Suit(t) != s.missingSuit
                    && s.brain.WantGang(GangKind.AnGang, s.missingSuit, t))
                { DoGang(seat, GangKind.AnGang, t, false); yield break; }
                if (MahjongRules.CanWanGang(s.peng.ToArray(), t) && s.brain.WantGang(GangKind.WanGang, s.missingSuit, t))
                { DoGang(seat, GangKind.WanGang, t, false); yield break; }
            }
            int discard = s.brain.ChooseDiscard(s.counts, s.missingSuit, s.hand,
                AllDiscards(), OppPengTiles(seat));
            DoDiscard(seat, discard);
        }

        private List<int> AllDiscards()
        {
            var all = new List<int>();
            foreach (var s in seats) all.AddRange(s.discards);
            return all;
        }

        private List<int> OppPengTiles(int seat)
        {
            var list = new List<int>();
            for (int i = 0; i < 4; i++)
            {
                if (i == seat) continue;
                list.AddRange(seats[i].peng);
            }
            return list;
        }

        private void EndGame()
        {
            gameOver = true;
            bool wallExhausted = wallPos >= wall.Length;
            // 查叫/查花猪：仅牌墙摸完时结算。
            if (wallExhausted)
            {
                var allCounts = new int[4][];
                var missing = new int[4];
                var hasHu = new bool[4];
                for (int i = 0; i < 4; i++)
                {
                    allCounts[i] = (int[])seats[i].counts.Clone();
                    missing[i] = seats[i].missingSuit;
                    hasHu[i] = seats[i].state == SeatState.Hu;
                }
                var deltas = MahjongRules.SettleEndWall(allCounts, missing, hasHu);
                int maxFan = 1;
                for (int i = 0; i < 4; i++)
                {
                    seats[i].chaJiaoDelta = deltas[i].chaJiao;
                    seats[i].huaZhuDelta = deltas[i].huaZhu;
                    if (deltas[i].chaJiao != 0 || deltas[i].huaZhu != 0)
                    {
                        if (seats[i].huaZhuDelta != 0)
                            Log(seats[i].name + " 花猪" + (seats[i].huaZhuDelta > 0 ? " +" : " ") + seats[i].huaZhuDelta + " 番");
                        if (seats[i].chaJiaoDelta != 0)
                            Log(seats[i].name + " 查叫" + (seats[i].chaJiaoDelta > 0 ? " +" : " ") + seats[i].chaJiaoDelta + " 番");
                    }
                }
                // 查叫/查花猪触发任务事件（任意一家发生赔付即记一次）。
                bool anyChaJiao = false;
                for (int i = 0; i < 4; i++)
                    if (deltas[i].chaJiao != 0 || deltas[i].huaZhu != 0) { anyChaJiao = true; break; }
                if (anyChaJiao) tasks.Record("chajiao");
                // 最高番（结算面板用）。
                for (int i = 0; i < 4; i++)
                    if (!hasHu[i] && !MahjongRules.IsHuaZhu(allCounts[i], missing[i])
                        && MahjongRules.IsTenpai(allCounts[i], missing[i]))
                    {
                        int bf = MahjongRules.BestFan(allCounts[i], missing[i]);
                        if (bf > maxFan) maxFan = bf;
                    }
                _lastMaxFan = maxFan;
            }
            // 每家净豆子：杠分 - 杠赔付 + 胡番 + 查叫/查花猪。
            bool bankrupt = false;
            long relief = 0;
            for (int i = 0; i < 4; i++)
            {
                var s = seats[i];
                s.netBeans = (long)(s.gangScore - s.gangPaid) * BaseScore
                    + (s.state == SeatState.Hu ? (long)s.huFan * BaseScore : 0)
                    + (long)(s.chaJiaoDelta + s.huaZhuDelta) * BaseScore;
            }
            long oldBeans = profile.Beans;
            long humanNet = seats[0].netBeans;
            if (oldBeans + humanNet < 0)
            {
                // 破产保护：按 ResReliefPayment 档位自动发补助豆
                // （500万/355万/100万/30万/10万/5万，随机一档），不再是扣到 0 就完事。
                bankrupt = true;
                relief = FenKong.ReliefBeans(_rng, false);
                profile.SetBeans(relief);
                seats[0].netBeans = relief - oldBeans;   // 结算面板显示实际豆子变化
                Log("破产保护触发：补助 " + BeansFormat.Format(relief) + " 豆");
                tasks.Record("bankrupt");
            }
            else
            {
                profile.AddBeans(humanNet);
            }
            profile.AddExp(20);
            tasks.Record("game");
            if (seats[0].state == SeatState.Hu) tasks.Record("win");
            fenKong.RecordResult(seats[0].state == SeatState.Hu, humanNet);
            // 分控：写持久化计数（重启不丢失）。
            profile.SaveFenKong(fenKong);
            _bankruptProtected = bankrupt;
            _reliefGranted = relief;
            Log("对局结束，本局收益 " + BeansFormat.Format(humanNet) + " 豆");
            OnStateChanged?.Invoke();
        }

        private int _lastMaxFan = 1;
        private bool _bankruptProtected;
        private long _reliefGranted;

        /// <summary>结构化结算数据（供结算面板分项列出）。</summary>
        public SettlementResult GetSettlement()
        {
            var r = new SettlementResult();
            r.wallExhausted = wallPos >= wall.Length;
            r.bankruptProtected = _bankruptProtected;
            r.reliefBeans = _reliefGranted;
            r.maxFan = _lastMaxFan;
            for (int i = 0; i < 4; i++)
            {
                var s = seats[i];
                r.seats[i] = new SeatSettlement
                {
                    name = s.name,
                    isHu = s.state == SeatState.Hu,
                    fanTypes = new List<string>(s.fanTypes),
                    huFan = s.huFan,
                    gangZhi = s.gangZhiScore,
                    gangWan = s.gangWanScore,
                    gangAn = s.gangAnScore,
                    gangScore = s.gangScore,
                    gangPaid = s.gangPaid,
                    chaJiao = s.chaJiaoDelta,
                    huaZhu = s.huaZhuDelta,
                    beansDelta = s.netBeans,
                    isGangFlower = s.isGangFlower,
                    isQiangGang = s.isQiangGang,
                };
            }
            return r;
        }

        /// <summary>结算文本摘要（由 GetSettlement 生成，与结构化数据一致）。</summary>
        public string ResultSummary()
        {
            var r = GetSettlement();
            var lines = new List<string>();
            for (int i = 0; i < 4; i++)
            {
                var s = r.seats[i];
                var parts = new List<string>();
                parts.Add(s.name + "：" + (s.isHu
                    ? "胡 " + s.huFan + " 番" + (s.fanTypes.Count > 0 ? "（" + string.Join("、", s.fanTypes.ToArray()) + "）" : "")
                    : "未胡"));
                if (s.isGangFlower) parts.Add("杠上花");
                if (s.isQiangGang) parts.Add("抢杠胡");
                if (s.gangScore > 0)
                    parts.Add("杠 " + s.gangScore + " 番（直" + s.gangZhi + "/弯" + s.gangWan + "/暗" + s.gangAn + ")");
                if (s.gangPaid > 0) parts.Add("杠赔付 -" + s.gangPaid + " 番");
                if (s.chaJiao != 0) parts.Add("查叫 " + (s.chaJiao > 0 ? "+" : "") + s.chaJiao + " 番");
                if (s.huaZhu != 0) parts.Add("查花猪 " + (s.huaZhu > 0 ? "+" : "") + s.huaZhu + " 番");
                string delta = s.beansDelta >= 0 ? "+" + BeansFormat.Format(s.beansDelta) : BeansFormat.Format(s.beansDelta);
                parts.Add(delta + " 豆");
                lines.Add(string.Join("，", parts.ToArray()));
            }
            if (r.bankruptProtected) lines.Add("破产补助：+" + BeansFormat.Format(r.reliefBeans) + " 豆");
            return string.Join("\n", lines.ToArray());
        }
    }
}
