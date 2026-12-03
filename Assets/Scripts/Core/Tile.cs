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
            foreach (int c in counts) total += c;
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

        /// <summary>Fan for a winning hand. 1 = 平胡 base.</summary>
        public static int Fan(int[] counts, bool selfDrawn, GangKind gangKind)
        {
            int fan = 1;
            if (IsSevenPairs(counts)) fan = System.Math.Max(fan, 2);
            if (IsPengPengHu(counts)) fan = System.Math.Max(fan, 2);
            if (IsAllOneSuit(counts)) fan = System.Math.Max(fan, 2);
            if (IsSevenPairs(counts) && IsAllOneSuit(counts)) fan = System.Math.Max(fan, 4);
            if (selfDrawn) fan += 1;
            return fan;
        }

        /// <summary>刮风下雨: gang scores immediately, in fan units (x base score).</summary>
        public static int GangScore(GangKind kind)
        {
            switch (kind)
            {
                case GangKind.ZhiGang: return 2;
                case GangKind.WanGang: return 2;
                case GangKind.AnGang: return 2;
                default: return 0;
            }
        }
    }
}
