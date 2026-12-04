using System;

namespace ChuanYue.Mahjong
{
    /// <summary>
    /// 分控 (retention governor), virtual-currency only.
    /// Transparent difficulty pacing for a simulated-currency social game:
    /// - new players get a gentle start (slightly better opening hands, calmer bots);
    /// - after a losing streak, the next starting hand is nudged toward a pair /
    ///   sequence and bot aggression drops a notch;
    /// - after a winning streak, the nudge reverses a notch so games stay tense.
    /// Bounds are small and capped; there is no real money anywhere in the game,
    /// no cash-out, and no hidden charge. All tuning is logged to the profile.
    /// </summary>
    public class FenKong
    {
        public int ConsecutiveWins { get; private set; }
        public int ConsecutiveLosses { get; private set; }
        public int GamesPlayed { get; private set; }

        /// <summary>
        /// 从持久化存储恢复计数（ProfileStore.LoadFenKong 调用）。
        /// FenKong 本身保持纯 C#，不直接碰 PlayerPrefs。
        /// </summary>
        public void Restore(int gamesPlayed, int consecutiveWins, int consecutiveLosses)
        {
            GamesPlayed = Math.Max(0, gamesPlayed);
            ConsecutiveWins = Math.Max(0, consecutiveWins);
            ConsecutiveLosses = Math.Max(0, consecutiveLosses);
        }

        /// <summary>-2 (hard) .. +2 (gentle). 0 = neutral.</summary>
        public int Bias
        {
            get
            {
                if (GamesPlayed < 3) return 2;                 // gentle start
                if (ConsecutiveLosses >= 3) return 2;
                if (ConsecutiveLosses == 2) return 1;
                if (ConsecutiveWins >= 3) return -1;
                if (ConsecutiveWins >= 5) return -2;
                return 0;
            }
        }

        public void RecordResult(bool won, int netBeans)
        {
            GamesPlayed++;
            if (won) { ConsecutiveWins++; ConsecutiveLosses = 0; }
            else { ConsecutiveLosses++; ConsecutiveWins = 0; }
        }

        /// <summary>Apply the bias to a freshly dealt hand: swap in a pair when gentle.</summary>
        public void NudgeOpeningHand(System.Collections.Generic.List<int> hand, Random rng)
        {
            if (Bias <= 0 || hand.Count < 13) return;
            bool hasPair = false;
            var seen = new System.Collections.Generic.HashSet<int>();
            foreach (int t in hand) if (!seen.Add(t)) { hasPair = true; break; }
            if (hasPair) return;
            int pick = rng.Next(hand.Count);
            hand[pick] = hand[(pick + 3) % hand.Count];
        }

        public float BotAggression()
        {
            return Bias >= 2 ? 0.75f : Bias == 1 ? 0.9f : Bias <= -2 ? 1.15f : 1.0f;
        }
    }
}
