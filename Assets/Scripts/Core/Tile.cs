using System;
using System.Collections.Generic;

namespace ChuanYue.Mahjong
{
    /// <summary>Tile encoding: 0-8 万, 9-17 条, 18-26 筒. 108 tiles, no winds/flowers.</summary>
    public static class Tile
    {
        public const int Suits = 3;
        public const int Ranks = 9;
        public const int Kinds = 27;
        public const int Copies = 4;
        public static int Suit(int t) { return t / 9; }
        public static int Rank(int t) { return t % 9 + 1; }
        public static int Make(int suit, int rank) { return suit * 9 + (rank - 1); }
        public static bool IsSuit(int t, int suit) { return Suit(t) == suit; }
        public static string Name(int t)
        {
            string[] s = { "万", "条", "筒" };
            string[] n = { "一", "二", "三", "四", "五", "六", "七", "八", "九" };
            return n[Rank(t) - 1] + s[Suit(t)];
        }
        public static string FaceText(int t)
        {
            if (Suit(t) == 0) return Rank(t).ToString() + "\n萬";
            if (Suit(t) == 1) return Rank(t).ToString() + "\n条";
            return Rank(t).ToString() + "\n筒";
        }
    }

    public enum GangKind { None, ZhiGang, WanGang, AnGang }

    /// <summary>Pure Sichuan 血战到底 rules. No Unity dependency: testable.</summary>
    public static class MahjongRules
    {
        public const int MaxFan = 8;

        public static int[] NewWall(Random rng)
        {
            var wall = new List<int>(108);
            for (int t = 0; t < Tile.Kinds; t++)
                for (int i = 0; i < Tile.Copies; i++) wall.Add(t);
            for (int i = wall.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                int tmp = wall[i]; wall[i] = wall[j]; wall[j] = tmp;
            }
            return wall.ToArray();
        }

        /// <summary>打缺门: hand must contain no tile of the missing suit.</summary>
        public static bool RespectsMissingSuit(int[] counts, int missingSuit)
        {
            for (int t = missingSuit * 9; t < missingSuit * 9 + 9; t++)
                if (counts[t] > 0) return false;
            return true;
        }

        public static bool CanPeng(int[] counts, int tile) { return counts[tile] >= 2; }
        public static bool CanAnGang(int[] counts, int tile) { return counts[tile] == 4; }
        public static bool CanWanGang(int[] pengTiles, int tile)
        {
            foreach (int p in pengTiles) if (p == tile) return true;
            return false;
        }

        /// <summary>Standard 4 sets + 1 pair decomposition (hand counts must sum to 3n+2).</summary>
        public static bool IsHu(int[] counts)
        {
            int total = 0;
            foreach (int n in counts) total += n;
            if (total % 3 != 2 || total == 0) return false;
            int[] c = (int[])counts.Clone();
            for (int t = 0; t < Tile.Kinds; t++)
            {
                if (c[t] < 2) continue;
                c[t] -= 2;
                if (Decompose(c)) return true;
                c[t] += 2;
            }
            return false;
        }

        private static bool Decompose(int[] c)
        {
            int t = -1;
            for (int i = 0; i < Tile.Kinds; i++) if (c[i] > 0) { t = i; break; }
            if (t < 0) return true;
            if (c[t] >= 3) { c[t] -= 3; if (Decompose(c)) return true; c[t] += 3; }
            int suit = Tile.Suit(t), rank = Tile.Rank(t);
            if (rank <= 7)
            {
                int a = Tile.Make(suit, rank + 1), b = Tile.Make(suit, rank + 2);
                if (c[a] > 0 && c[b] > 0)
                {
                    c[t]--; c[a]--; c[b]--;
                    if (Decompose(c)) return true;
                    c[t]++; c[a]++; c[b]++;
                }
            }
            return false;
        }

        public static bool IsSevenPairs(int[] counts)
        {
            int pairs = 0;
            foreach (int c in counts)
            {
                if (c == 2) pairs++;
                else if (c == 4) pairs += 2;
                else if (c != 0) return false;
            }
            return pairs == 7;
        }

        public static bool IsAllOneSuit(int[] counts)
        {
            int suit = -1;
            for (int t = 0; t < Tile.Kinds; t++)
            {
                if (counts[t] == 0) continue;
                if (suit < 0) suit = Tile.Suit(t);
                else if (Tile.Suit(t) != suit) return false;
            }
            return suit >= 0;
        }

        public static bool IsPengPengHu(int[] counts)
        {
            int total = 0;
            foreach (int c in counts)
            {
                total += c;
                if (c == 1 || c == 4) return false;
            }
            return total == 14;
        }

        /// <summary>
        /// 带幺九：每一组牌（刻子/顺子/将）都含 1 或 9。
        /// 顺子只有 1-2-3 或 7-8-9 含幺九；刻子/将只有 1 或 9 才含幺九。
        /// </summary>
        public static bool IsDaiYaoJiu(int[] counts)
        {
            int total = 0;
            foreach (int n in counts) total += n;
            if (total % 3 != 2 || total == 0) return false;
            int[] c = (int[])counts.Clone();
            for (int t = 0; t < Tile.Kinds; t++)
            {
                if (c[t] < 2) continue;
                int rank = Tile.Rank(t);
                if (rank != 1 && rank != 9) continue;
                c[t] -= 2;
                if (DecomposeTerminals(c)) return true;
                c[t] += 2;
            }
            return false;
        }

        private static bool DecomposeTerminals(int[] c)
        {
            int t = -1;
            for (int i = 0; i < Tile.Kinds; i++) if (c[i] > 0) { t = i; break; }
            if (t < 0) return true;
            int rank = Tile.Rank(t);
            if (c[t] >= 3 && (rank == 1 || rank == 9))
            {
                c[t] -= 3;
                if (DecomposeTerminals(c)) return true;
                c[t] += 3;
            }
            if (rank == 1 || rank == 7)
            {
                int suit = Tile.Suit(t);
                int a = Tile.Make(suit, rank + 1), b = Tile.Make(suit, rank + 2);
                if (c[a] > 0 && c[b] > 0)
                {
                    c[t]--; c[a]--; c[b]--;
                    if (DecomposeTerminals(c)) return true;
                    c[t]++; c[a]++; c[b]++;
                }
            }
            return false;
        }

        /// <summary>
        /// 单钓将（金钩钓）：胡牌那张凑成将（对子），其余全是刻子/顺子。
        /// winningTile 为胡的那张牌；若该牌不是将（counts 为 2），返回 false。
        /// </summary>
        public static bool IsSingleWait(int[] counts, int winningTile)
        {
            if (winningTile < 0 || winningTile >= Tile.Kinds) return false;
            if (counts[winningTile] != 2) return false;
            int[] c = (int[])counts.Clone();
            c[winningTile] -= 2;
            return Decompose(c);
        }

        /// <summary>听牌：手牌（13 张）加任意一张非定缺花色的牌能胡。</summary>
        public static bool IsTenpai(int[] counts, int missingSuit)
        {
            for (int t = 0; t < Tile.Kinds; t++)
            {
                if (Tile.Suit(t) == missingSuit) continue;
                if (counts[t] >= 4) continue;
                int[] c = (int[])counts.Clone();
                c[t]++;
                if (IsHu(c)) return true;
            }
            return false;
        }

        /// <summary>花猪：手里还剩定缺花色的牌。</summary>
        public static bool IsHuaZhu(int[] counts, int missingSuit)
        {
            for (int t = missingSuit * 9; t < missingSuit * 9 + 9; t++)
                if (counts[t] > 0) return true;
            return false;
        }

        /// <summary>这手牌听牌时能胡到的最高番（用于查叫/查花猪按最高番赔付）。</summary>
        public static int BestFan(int[] counts, int missingSuit)
        {
            int best = 1;
            for (int t = 0; t < Tile.Kinds; t++)
            {
                if (Tile.Suit(t) == missingSuit) continue;
                if (counts[t] >= 4) continue;
                int[] c = (int[])counts.Clone();
                c[t]++;
                if (IsHu(c))
                {
                    int f = Fan(c, false, GangKind.None, t, false);
                    if (f > best) best = f;
                }
            }
            return best;
        }

        private struct FanCalc { public int fan; public List<string> types; }

        /// <summary>
        /// 明牌折算：碰/杠的牌计入番型判定（杠按 3 张算，因杠后补牌、手牌仍按 14 张计）。
        /// 这样清一色/碰碰胡/带幺九在有明牌时也不会算错。
        /// </summary>
        public static int[] EffectiveCounts(int[] counts, int[] pengTiles, int[] gangTiles)
        {
            var c = (int[])counts.Clone();
            if (pengTiles != null) foreach (int p in pengTiles) c[p] += 3;
            if (gangTiles != null) foreach (int g in gangTiles) c[g] += 3;
            return c;
        }

        private static FanCalc CalcFan(int[] counts, bool selfDrawn, GangKind gangKind, int winningTile, bool gangFlower)
        {
            bool singleWait = IsSingleWait(counts, winningTile);
            return CalcFanCore(counts, selfDrawn, gangKind, singleWait, gangFlower);
        }

        private static FanCalc CalcFanCore(int[] counts, bool selfDrawn, GangKind gangKind, bool singleWait, bool gangFlower)
        {
            var types = new List<string>();
            int fan = 1;
            types.Add("平胡");
            bool seven = IsSevenPairs(counts);
            bool pengpeng = IsPengPengHu(counts);
            bool oneSuit = IsAllOneSuit(counts);
            if (seven && oneSuit)
            {
                fan = System.Math.Max(fan, 4);
                types.Add("清七对");
            }
            else
            {
                if (seven) { fan = System.Math.Max(fan, 2); types.Add("七对"); }
                if (pengpeng) { fan = System.Math.Max(fan, 2); types.Add("碰碰胡"); }
                if (oneSuit) { fan = System.Math.Max(fan, 2); types.Add("清一色"); }
            }
            if (IsDaiYaoJiu(counts)) { fan += 1; types.Add("带幺九"); }
            if (singleWait) { fan += 1; types.Add("金钩钓"); }
            if (pengpeng && singleWait) { fan += 1; types.Add("大单钓"); }
            if (selfDrawn) { fan += 1; types.Add("自摸"); }
            if (gangFlower) { fan += 1; types.Add("杠上花"); }
            if (fan > MaxFan) fan = MaxFan;
            return new FanCalc { fan = fan, types = types };
        }

        /// <summary>Fan for a winning hand. 1 = 平胡 base. Kept for compatibility.</summary>
        public static int Fan(int[] counts, bool selfDrawn, GangKind gangKind)
        {
            return CalcFan(counts, selfDrawn, gangKind, -1, false).fan;
        }

        /// <summary>
        /// Fan with full context: winningTile 为胡的那张牌（用于金钩钓/大单钓判定），
        /// gangFlower 为杠上花。番数上限 8 番封顶。
        /// </summary>
        public static int Fan(int[] counts, bool selfDrawn, GangKind gangKind, int winningTile, bool gangFlower)
        {
            return CalcFan(counts, selfDrawn, gangKind, winningTile, gangFlower).fan;
        }

        /// <summary>番型明细（与 Fan 同一套判定，用于结算面板分项列出）。</summary>
        public static List<string> FanTypes(int[] counts, bool selfDrawn, GangKind gangKind, int winningTile, bool gangFlower)
        {
            return CalcFan(counts, selfDrawn, gangKind, winningTile, gangFlower).types;
        }

        /// <summary>
        /// 明牌感知番数：碰/杠的牌计入番型判定。单钓仍按手牌判定（明牌已是完整刻子）。
        /// </summary>
        public static int Fan(int[] counts, bool selfDrawn, GangKind gangKind, int winningTile, bool gangFlower,
            int[] pengTiles, int[] gangTiles)
        {
            int[] eff = EffectiveCounts(counts, pengTiles, gangTiles);
            bool singleWait = IsSingleWait(counts, winningTile);
            return CalcFanCore(eff, selfDrawn, gangKind, singleWait, gangFlower).fan;
        }

        /// <summary>明牌感知番型明细。</summary>
        public static List<string> FanTypes(int[] counts, bool selfDrawn, GangKind gangKind, int winningTile, bool gangFlower,
            int[] pengTiles, int[] gangTiles)
        {
            int[] eff = EffectiveCounts(counts, pengTiles, gangTiles);
            bool singleWait = IsSingleWait(counts, winningTile);
            return CalcFanCore(eff, selfDrawn, gangKind, singleWait, gangFlower).types;
        }

        /// <summary>
        /// 刮风下雨：杠分（番）。直杠 2（点杠者一人付 2）；弯杠/暗杠 6，
        /// 与 GangPayments 其余三家各付 2（共 6）对上，否则每杠凭空少 4 番。
        /// 与后端 rules.js 的 gangScore 完全一致。
        /// </summary>
        public static int GangScore(GangKind kind)
        {
            switch (kind)
            {
                case GangKind.ZhiGang: return 2;
                case GangKind.WanGang: return 6;
                case GangKind.AnGang: return 6;
                default: return 0;
            }
        }

        /// <summary>
        /// 杠的赔付：返回每家应付的番数（相对杠牌者）。
        /// 直杠：点杠者（discarderSeat）一人付 2 番；
        /// 弯杠/暗杠：其余三家各付 2 番。
        /// </summary>
        public static int[] GangPayments(GangKind kind, int gangSeat, int discarderSeat)
        {
            var pay = new int[4];
            if (kind == GangKind.ZhiGang)
            {
                if (discarderSeat >= 0 && discarderSeat < 4 && discarderSeat != gangSeat)
                    pay[discarderSeat] = 2;
            }
            else if (kind == GangKind.WanGang || kind == GangKind.AnGang)
            {
                for (int i = 0; i < 4; i++) if (i != gangSeat) pay[i] = 2;
            }
            return pay;
        }

        /// <summary>查叫/查花猪单家结算分量（番数，正=收入，负=赔付）。</summary>
        public struct EndWallDelta
        {
            public int chaJiao;
            public int huaZhu;
            public int total { get { return chaJiao + huaZhu; } }
        }

        /// <summary>
        /// 查叫/查花猪结算（牌墙摸完时调用）。
        /// allCounts/missingSuits/hasHu 按座位顺序（4 家）。
        /// 规则：花猪（未胡且手里有定缺花色）赔给所有未花猪、未胡的玩家；
        /// 未胡、未花猪、未听牌者赔给听牌者；一律按听牌者中最高番算（无听牌者时按 1 番）。
        /// 已胡牌者不参与查叫/查花猪。
        /// </summary>
        public static EndWallDelta[] SettleEndWall(int[][] allCounts, int[] missingSuits, bool[] hasHu)
        {
            int n = allCounts.Length;
            var result = new EndWallDelta[n];
            var isTenpai = new bool[n];
            var isHuaZhu = new bool[n];
            int maxFan = 1;
            for (int i = 0; i < n; i++)
            {
                if (hasHu[i]) continue;
                isHuaZhu[i] = IsHuaZhu(allCounts[i], missingSuits[i]);
                if (isHuaZhu[i]) continue;
                isTenpai[i] = IsTenpai(allCounts[i], missingSuits[i]);
                if (isTenpai[i])
                {
                    int bf = BestFan(allCounts[i], missingSuits[i]);
                    if (bf > maxFan) maxFan = bf;
                }
            }
            // 查花猪：花猪赔给所有未花猪、未胡的玩家。
            for (int i = 0; i < n; i++)
            {
                if (hasHu[i] || !isHuaZhu[i]) continue;
                for (int j = 0; j < n; j++)
                {
                    if (i == j || hasHu[j] || isHuaZhu[j]) continue;
                    result[i].huaZhu -= maxFan;
                    result[j].huaZhu += maxFan;
                }
            }
            // 查叫：未胡、未花猪、未听牌者赔给听牌者。
            for (int i = 0; i < n; i++)
            {
                if (hasHu[i] || isHuaZhu[i] || isTenpai[i]) continue;
                for (int j = 0; j < n; j++)
                {
                    if (i == j || hasHu[j] || isHuaZhu[j] || !isTenpai[j]) continue;
                    result[i].chaJiao -= maxFan;
                    result[j].chaJiao += maxFan;
                }
            }
            return result;
        }
    }
}
