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
        public int beans;
        public BotBrain brain;
        public void AddTile(int t) { hand.Add(t); counts[t]++; }
        public void RemoveTile(int t) { hand.Remove(t); counts[t]--; }
        public void SortHand() { hand.Sort(); }
    }

    /// <summary>血战到底 game session. One human + three bots, always.</summary>
    public class GameManager : MonoBehaviour
    {
        public const int BaseScore = 200;   // 普通场底分 200 (from the recording)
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

        public void NewGame(string modeName)
        {
            _rng = new System.Random((int)DateTime.Now.Ticks);
            wall = MahjongRules.NewWall(_rng);
            wallPos = 0;
            huCount = 0; gameOver = false;
            awaitingHumanClaim = false;
            lastDiscardTile = -1; lastDiscardSeat = -1;
            string[] botNames = { "川妹子", "老茶客", "幺鸡哥" };
            seats[0] = MakeSeat(profile.PlayerName, false, 0);
            for (int i = 1; i < 4; i++) seats[i] = MakeSeat(botNames[i - 1], true, i);
            for (int r = 0; r < 13; r++)
                for (int s = 0; s < 4; s++) DrawTo(s);
            DrawTo(0);
            seats[0].missingSuit = 0;
            for (int s = 1; s < 4; s++) seats[s].missingSuit = WeakestSuit(seats[s]);
            fenKong.NudgeOpeningHand(seats[0].hand, _rng);
            for (int s = 0; s < 4; s++) seats[s].SortHand();
            currentSeat = 0;
            Log("开局：" + modeName + "，底分 " + BaseScore);
            OnStateChanged?.Invoke();
        }

        private Seat MakeSeat(string name, bool bot, int idx)
        {
            var s = new Seat { name = name, isBot = bot, isHuman = !bot, beans = 10000 };
            if (bot) s.brain = new BotBrain(1000 + idx * 77);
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

        private void DrawTo(int seat)
        {
            if (wallPos >= wall.Length) return;
            seats[seat].AddTile(wall[wallPos++]);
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

        private bool DoGang(int seat, GangKind kind, int tile, bool fromDiscard)
        {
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
            Log(s.name + " 杠 " + Tile.Name(tile) + "（刮风下雨 +" + score + " 番）");
            tasks.Record("gang");
            OnGang?.Invoke(seat, kind);
            DrawTo(seat);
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
            int[] c = (int[])me.counts.Clone();
            if (MahjongRules.IsHu(c)) return DoHu(0, true, GangKind.None);
            if (lastDiscardTile >= 0 && MahjongRules.IsHu(AddTileCopy(me, lastDiscardTile)))
                return DoHu(0, false, GangKind.None);
            return false;
        }

        private bool DoHu(int seat, bool selfDrawn, GangKind kind)
        {
            var s = seats[seat];
            s.state = SeatState.Hu;
            int[] c = (int[])s.counts.Clone();
            if (!selfDrawn && lastDiscardTile >= 0) c[lastDiscardTile]++;
            s.huFan = MahjongRules.Fan(c, selfDrawn, kind);
            awaitingHumanClaim = false;
            huCount++;
            Log(s.name + " 胡牌！" + s.huFan + " 番");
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
            int discard = s.brain.ChooseDiscard(s.counts, s.missingSuit, s.hand);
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
            int discard = s.brain.ChooseDiscard(s.counts, s.missingSuit, s.hand);
            DoDiscard(seat, discard);
        }

        private void EndGame()
        {
            gameOver = true;
            int humanScore = seats[0].gangScore * BaseScore + (seats[0].state == SeatState.Hu ? seats[0].huFan * BaseScore : 0);
            profile.AddBeans(humanScore);
            profile.AddExp(20);
            tasks.Record("game");
            if (seats[0].state == SeatState.Hu) tasks.Record("win");
            fenKong.RecordResult(seats[0].state == SeatState.Hu, humanScore);
            Log("对局结束，本局收益 " + humanScore + " 豆");
            OnStateChanged?.Invoke();
        }

        public string ResultSummary()
        {
            var lines = new List<string>();
            for (int i = 0; i < 4; i++)
            {
                var s = seats[i];
                int score = s.gangScore * BaseScore + (s.state == SeatState.Hu ? s.huFan * BaseScore : 0);
                lines.Add(s.name + "：" + (s.state == SeatState.Hu ? "胡 " + s.huFan + " 番" : "未胡") +
                          "，杠 " + s.gangScore + " 番，+" + score + " 豆");
            }
            return string.Join("\n", lines.ToArray());
        }
    }
}
