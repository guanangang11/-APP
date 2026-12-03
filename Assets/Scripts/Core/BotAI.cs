using System;
using System.Collections.Generic;

namespace ChuanYue.Mahjong
{
    /// <summary>Simulated-human bot: discards like a casual player, with human-like
    /// timing handled by the caller. All opponents in every match are bots.</summary>
    public class BotBrain
    {
        private readonly Random _rng;
        public BotBrain(int seed) { _rng = new Random(seed); }

        /// <summary>Pick a discard. Missing suit first, then most isolated tile.</summary>
        public int ChooseDiscard(int[] counts, int missingSuit, List<int> hand)
        {
            foreach (int t in hand)
                if (Tile.Suit(t) == missingSuit) return t;
            int best = hand[0], bestScore = int.MaxValue;
            foreach (int t in hand)
            {
                int score = IsolationScore(counts, t);
                if (_rng.NextDouble() < 0.08) score += _rng.Next(0, 3); // human wobble
                if (score < bestScore) { bestScore = score; best = t; }
            }
            return best;
        }

        private int IsolationScore(int[] counts, int t)
        {
            int score = 0;
            int suit = Tile.Suit(t), rank = Tile.Rank(t);
            if (counts[t] >= 2) score -= 6;               // keep pairs
            for (int d = -2; d <= 2; d++)
            {
                if (d == 0) continue;
                int r = rank + d;
                if (r < 1 || r > 9) continue;
                int n = Tile.Make(suit, r);
                if (counts[n] > 0) score -= (d == -1 || d == 1) ? 3 : 1;
            }
            if (rank == 1 || rank == 9) score += 1;       // terminals slightly worse
            return score;
        }

        public bool WantPeng(int[] counts, int tile, int missingSuit)
        {
            if (Tile.Suit(tile) == missingSuit) return false;
            if (!MahjongRules.CanPeng(counts, tile)) return false;
            return _rng.NextDouble() < 0.85;
        }

        public bool WantGang(GangKind kind, int missingSuit, int tile)
        {
            if (kind == GangKind.None) return false;
            if (Tile.Suit(tile) == missingSuit) return false;
            return _rng.NextDouble() < 0.9;
        }

        public bool WantHu() { return true; }

        /// <summary>Human-like think delay in seconds, 0.6 - 2.2s.</summary>
        public float ThinkDelay() { return 0.6f + (float)_rng.NextDouble() * 1.6f; }

        public string PickEmote()
        {
            string[] e = { "快点呀~", "这牌有点意思", "哈哈，手气不错", "再想想", "打错了打错了", "好牌！" };
            return e[_rng.Next(e.Length)];
        }
    }
}
