using System;
using System.Collections.Generic;

namespace ChuanYue.Mahjong
{
    /// <summary>
    /// 分控 (retention governor), virtual-currency only.
    /// v2（按原版设计）：
    /// - 前 5 局发接近大牌型的强手牌（DealStrongHand）：三对 + 顺子方向、
    ///   清一色方向、或直接听牌（3 副面子 + 1 对 + 两张搭子），让玩家前期赢得爽；
    ///   只换手牌与未发牌墙之间的牌，不凭空造牌，且绝不直接给成胡的手牌。
    /// - 5 局后进入豆子均衡：以首次进游戏的豆子数为基线，豆子偏离基线越远，
    ///   Bias 越往反方向走，把长期胜率拉回 50% 附近，豆子在基线上下波动，
    ///   玩家长期卡在赢一把输一把附近，体验一直强。
    /// - 连败/连胜的基础 Bias 与豆子均衡走同一个 Bias（相加后钳制在 [-2,+2]），
    ///   不另起一套系数。BotAggression、摸牌期影响、新手 bot -10% 全部保留。
    /// - 第三段（引导）只提供只读查询 ShouldSuggestAd / ShouldSuggestRecharge：
    ///   豆子明显低于基线或连败时返回 true，供 UI 决定是否弹“看广告领豆” /
    ///   “充值钻石”引导。本类不弹任何 UI、不改任何状态。
    /// Bounds are small and capped; there is no real money anywhere in the game,
    /// no cash-out, and no hidden charge. All tuning is logged to the profile.
    /// </summary>
    public class FenKong
    {
        public const int StrongHandGames = 5;   // 前 5 局发强手牌
        public const int EquilibriumGames = 5;  // 5 局后启动豆子均衡

        public int ConsecutiveWins { get; private set; }
        public int ConsecutiveLosses { get; private set; }
        public int GamesPlayed { get; private set; }

        // 豆子均衡修正（-2..+2）：由 SetBeansState 每局开局算出，与基础 Bias 相加。
        private int _beansAdjust;
        private bool _beansAdjustActive;
        private bool _beansRatioKnown;   // SetBeansState 调用过后 BeansRatio 才有意义（此前默认 0 不可用）
        public double BeansRatio { get; private set; }
        public int BeansAdjust { get { return _beansAdjustActive ? _beansAdjust : 0; } }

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

        /// <summary>
        /// -2 (hard) .. +2 (gentle). 0 = neutral.
        /// 基础 Bias（连败/连胜/新手）+ 豆子均衡修正，相加后钳制在 [-2,+2]。
        /// （v2 修正：之前连胜 &gt;=5 的分支写在 &gt;=3 之后，永远不可达，已调换顺序。）
        /// </summary>
        public int Bias
        {
            get
            {
                int b;
                if (GamesPlayed < 3) b = 2;                 // gentle start
                else if (ConsecutiveLosses >= 3) b = 2;
                else if (ConsecutiveLosses == 2) b = 1;
                else if (ConsecutiveWins >= 5) b = -2;
                else if (ConsecutiveWins >= 3) b = -1;
                else b = 0;
                if (_beansAdjustActive) b = Math.Max(-2, Math.Min(2, b + _beansAdjust));
                return b;
            }
        }

        public void RecordResult(bool won, long netBeans)
        {
            GamesPlayed++;
            if (won) { ConsecutiveWins++; ConsecutiveLosses = 0; }
            else { ConsecutiveLosses++; ConsecutiveWins = 0; }
        }

        /// <summary>破产补助（原版 ResReliefPayment，REA 报告 §3.4/§4.4）：
        /// 豆子 6 档 500/355/100/30/10/5，按“万”为单位理解：
        /// 500万 / 355万 / 100万 / 30万 / 10万 / 5万，分享后翻倍。
        /// 权重相等，随机抽一档。</summary>
        public static readonly long[] ReliefTiers = new long[]
        {
            5000000L, 3550000L, 1000000L, 300000L, 100000L, 50000L,
        };

        /// <summary>抽一档破产补助。share=true（分享）时翻倍。</summary>
        public static long ReliefBeans(Random rng, bool share)
        {
            if (rng == null) rng = new Random();
            long v = ReliefTiers[rng.Next(ReliefTiers.Length)];
            return share ? v * 2 : v;
        }

        /// <summary>
        /// 豆子均衡：根据当前豆子相对基线的偏离算出 Bias 修正。
        /// 目标是让玩家长期胜率回到 50% 附近、豆子在基线上下波动：
        /// 赢太多（豆子远高于基线）→ 修正为负（bot 变强、好牌变少）；
        /// 输太多（豆子远低于基线）→ 修正为正（好牌变多、bot 变弱）。
        /// 仅 GamesPlayed &gt;= 5 后生效，前 5 局是强手牌期，不参与均衡。
        /// 豆子与基线都是 long（原版量级：基线 1 亿），比值阈值不变。
        /// </summary>
        public void SetBeansState(long beans, long baseline)
        {
            _beansAdjust = 0;
            _beansAdjustActive = false;
            BeansRatio = baseline > 0 ? (double)beans / baseline : 1.0;
            _beansRatioKnown = true;
            if (GamesPlayed < EquilibriumGames) return;
            if (baseline <= 0) return;
            if (BeansRatio >= 2.0) _beansAdjust = -2;
            else if (BeansRatio >= 1.5) _beansAdjust = -1;
            else if (BeansRatio <= 0.5) _beansAdjust = 2;
            else if (BeansRatio <= 0.75) _beansAdjust = 1;
            else _beansAdjust = 0;
            _beansAdjustActive = true;
        }

        // ================= 第三段：引导查询（只读，不弹窗、不改状态） =================

        // 引导阈值（依据：全部复用本文件已有的分界线，不另设新口径）：
        // - 广告线 0.5：SetBeansState 里 BeansRatio <= 0.5 就是“输太多”档（修正 +2），
        //   豆子掉到基线一半以下，说明免费补给（看广告领豆）该出场了；
        //   连败 3 与 Bias 里“连败 >= 3 给 +2 放水”是同一条线。
        // - 充值线 0.25 / 连败 5：比广告线严一倍。原版顺序是先引导免费广告、
        //   再引导充值，所以充值只在豆子接近见底（基线四分之一）或长连败时才建议；
        //   连败 5 与 Bias 里“连胜 >= 5 收紧到 -2”对称，是本文件的极端档。
        // - 两条查询都要求 GamesPlayed >= EquilibriumGames：前 5 局是强手牌期，
        //   只让玩家赢得爽，绝不在这个阶段弹任何引导（与均衡同口径）。
        public const double SuggestAdBeansRatio = 0.5;
        public const int SuggestAdLossStreak = 3;
        public const double SuggestRechargeBeansRatio = 0.25;
        public const int SuggestRechargeLossStreak = 5;

        /// <summary>
        /// 是否建议弹“看广告领豆”引导：豆子低于基线一半，或连败 3 局以上。
        /// 只读查询，UI（Panels 等）拿当前豆子与基线来问；弹不弹、怎么弹归 UI。
        /// </summary>
        public bool ShouldSuggestAd(long beans, long baseline)
        {
            if (GamesPlayed < EquilibriumGames) return false;
            double ratio = baseline > 0 ? (double)beans / baseline : 1.0;
            return ratio <= SuggestAdBeansRatio || ConsecutiveLosses >= SuggestAdLossStreak;
        }

        /// <summary>同上，但用 SetBeansState 已记录的 BeansRatio（未调用过时只看连败）。</summary>
        public bool ShouldSuggestAd()
        {
            if (GamesPlayed < EquilibriumGames) return false;
            return ConsecutiveLosses >= SuggestAdLossStreak
                || (_beansRatioKnown && BeansRatio <= SuggestAdBeansRatio);
        }

        /// <summary>
        /// 是否建议弹“充值钻石”引导：豆子低于基线四分之一，或连败 5 局以上。
        /// 门槛比广告严：先免费广告、后充值，豆子没到见底不推充值。
        /// </summary>
        public bool ShouldSuggestRecharge(long beans, long baseline)
        {
            if (GamesPlayed < EquilibriumGames) return false;
            double ratio = baseline > 0 ? (double)beans / baseline : 1.0;
            return ratio <= SuggestRechargeBeansRatio || ConsecutiveLosses >= SuggestRechargeLossStreak;
        }

        /// <summary>同上，但用 SetBeansState 已记录的 BeansRatio（未调用过时只看连败）。</summary>
        public bool ShouldSuggestRecharge()
        {
            if (GamesPlayed < EquilibriumGames) return false;
            return ConsecutiveLosses >= SuggestRechargeLossStreak
                || (_beansRatioKnown && BeansRatio <= SuggestRechargeBeansRatio);
        }

        /// <summary>Apply the bias to a freshly dealt hand: swap in a pair when gentle.</summary>
        public void NudgeOpeningHand(List<int> hand, Random rng)
        {
            if (Bias <= 0 || hand.Count < 13) return;
            bool hasPair = false;
            var seen = new HashSet<int>();
            foreach (int t in hand) if (!seen.Add(t)) { hasPair = true; break; }
            if (hasPair) return;
            int pick = rng.Next(hand.Count);
            hand[pick] = hand[(pick + 3) % hand.Count];
        }

        public float BotAggression()
        {
            return Bias >= 2 ? 0.75f : Bias == 1 ? 0.9f : Bias <= -2 ? 1.15f : 1.0f;
        }

        // ================= 前期强手牌 =================

        /// <summary>
        /// 前期强手牌：前 5 局（GamesPlayed &lt; 5）发牌后调用。
        /// 把玩家手牌换成“接近大牌”的牌型，三种随机选一：
        /// 0 三对 + 两副顺子 + 1 张散牌（碰碰胡/七对方向）；
        /// 1 清一色方向（主花色 10 张 + 另一花色 1 副顺子）；
        /// 2 直接听牌（3 副面子 + 1 对 + 两张搭子）。
        /// 只换手牌与未发牌墙之间的牌（不凭空造牌，牌墙总数不变，bot 手牌不受影响）；
        /// 14 张时若换完直接成胡，再换一张散牌破胡——“接近大牌”而不是“直接胡”。
        /// 返回建议的定缺花色（手里最少的花色，强手牌里已没有这花色的牌）；
        /// 不发强手牌时返回 -1。
        /// </summary>
        public int DealStrongHand(List<int> hand, int[] wall, int wallPos, Random rng)
        {
            if (GamesPlayed >= StrongHandGames) return -1;
            if (hand == null || hand.Count < 13) return -1;
            if (wall == null || wallPos < 0 || wallPos >= wall.Length) return -1;
            if (rng == null) rng = new Random();

            // 保留花色：手里最多的两种花色，第三种花色全部换出（自然成为定缺花色）。
            int[] suitCount = new int[3];
            foreach (int t in hand) suitCount[Tile.Suit(t)]++;
            int discardSuit = 0;
            for (int s = 1; s < 3; s++)
                if (suitCount[s] < suitCount[discardSuit]) discardSuit = s;
            int[] keep = new int[2];
            int k = 0;
            for (int s = 0; s < 3; s++)
                if (s != discardSuit) keep[k++] = s;

            // 手牌与未发牌墙的张数（目标牌型必须能从这两处凑出来才有效）。
            var have = new int[Tile.Kinds];
            foreach (int t in hand) have[t]++;
            var wallHave = new int[Tile.Kinds];
            for (int i = wallPos; i < wall.Length; i++) wallHave[wall[i]]++;

            var target = new int[Tile.Kinds];
            int pattern = rng.Next(3);
            if (pattern == 0) BuildPairsPattern(target, have, wallHave, keep, rng);
            else if (pattern == 1) BuildOneSuitPattern(target, have, wallHave, keep, rng);
            else BuildTenpaiPattern(target, have, wallHave, keep, rng);

            SwapHandTowardTarget(hand, target, have, wallHave, wall, wallPos, rng);
            GuardNotHu(hand, wall, wallPos, rng);
            return discardSuit;
        }

        // 目标里再加 n 张 tile 是否可行：不超过 4 张同种，且手牌 + 未发墙里够数。
        private bool CanAdd(int[] target, int[] have, int[] wallHave, int tile, int n)
        {
            return target[tile] + n <= Tile.Copies
                && target[tile] + n <= have[tile] + wallHave[tile];
        }

        private bool AddTarget(int[] target, int[] have, int[] wallHave, int tile, int n)
        {
            if (!CanAdd(target, have, wallHave, tile, n)) return false;
            target[tile] += n;
            return true;
        }

        private int RandomKind(int suit, Random rng)
        {
            return suit * 9 + rng.Next(9);
        }

        // 目标不满 13 张时补满（保底，避免随机 guard 耗尽导致目标缺牌）。
        private void FillTarget(int[] target, int[] have, int[] wallHave, int[] keep, Random rng, int want)
        {
            int total = 0;
            foreach (int n in target) total += n;
            int guard = 0;
            while (total < want && guard++ < 100)
            {
                int t = RandomKind(keep[rng.Next(2)], rng);
                if (AddTarget(target, have, wallHave, t, 1)) total++;
            }
        }

        // 三对 + 两副顺子 + 1 张散牌 = 13 张（碰碰胡/七对方向）。
        private void BuildPairsPattern(int[] target, int[] have, int[] wallHave, int[] keep, Random rng)
        {
            int made = 0, guard = 0;
            while (made < 3 && guard++ < 50)
            {
                int t = RandomKind(keep[rng.Next(2)], rng);
                if (target[t] > 0) continue;
                if (AddTarget(target, have, wallHave, t, 2)) made++;
            }
            made = 0; guard = 0;
            while (made < 2 && guard++ < 50)
            {
                int suit = keep[rng.Next(2)];
                int start = rng.Next(7);   // 1..7 点起手
                int a = suit * 9 + start, b = a + 1, c = a + 2;
                if (!CanAdd(target, have, wallHave, a, 1)
                    || !CanAdd(target, have, wallHave, b, 1)
                    || !CanAdd(target, have, wallHave, c, 1)) continue;
                target[a]++; target[b]++; target[c]++;
                made++;
            }
            guard = 0;
            while (guard++ < 50)
            {
                int t = RandomKind(keep[rng.Next(2)], rng);
                if (AddTarget(target, have, wallHave, t, 1)) break;
            }
            FillTarget(target, have, wallHave, keep, rng, 13);
        }

        // 清一色方向：主花色 10 张（1 对 + 2 副顺子 + 2 张散牌）+ 另一花色 1 副顺子 = 13 张。
        private void BuildOneSuitPattern(int[] target, int[] have, int[] wallHave, int[] keep, Random rng)
        {
            int main = keep[rng.Next(2)];
            int other = main == keep[0] ? keep[1] : keep[0];
            int guard = 0;
            while (guard++ < 50)
            {
                int t = RandomKind(main, rng);
                if (target[t] == 0 && AddTarget(target, have, wallHave, t, 2)) break;
            }
            int made = 0; guard = 0;
            while (made < 2 && guard++ < 50)
            {
                int start = rng.Next(7);
                int a = main * 9 + start, b = a + 1, c = a + 2;
                if (!CanAdd(target, have, wallHave, a, 1)
                    || !CanAdd(target, have, wallHave, b, 1)
                    || !CanAdd(target, have, wallHave, c, 1)) continue;
                target[a]++; target[b]++; target[c]++;
                made++;
            }
            int singles = 0; guard = 0;
            while (singles < 2 && guard++ < 50)
            {
                int t = RandomKind(main, rng);
                if (AddTarget(target, have, wallHave, t, 1)) singles++;
            }
            made = 0; guard = 0;
            while (made < 1 && guard++ < 50)
            {
                int start = rng.Next(7);
                int a = other * 9 + start, b = a + 1, c = a + 2;
                if (!CanAdd(target, have, wallHave, a, 1)
                    || !CanAdd(target, have, wallHave, b, 1)
                    || !CanAdd(target, have, wallHave, c, 1)) continue;
                target[a]++; target[b]++; target[c]++;
                made++;
            }
            FillTarget(target, have, wallHave, keep, rng, 13);
        }

        // 直接听牌：3 副面子 + 1 对 + 两张搭子（同花色相邻两张，等靠张）= 13 张。
        private void BuildTenpaiPattern(int[] target, int[] have, int[] wallHave, int[] keep, Random rng)
        {
            int made = 0, guard = 0;
            while (made < 3 && guard++ < 80)
            {
                int suit = keep[rng.Next(2)];
                if (rng.Next(2) == 0)
                {
                    int t = RandomKind(suit, rng);
                    if (target[t] > 0) continue;
                    if (AddTarget(target, have, wallHave, t, 3)) made++;
                }
                else
                {
                    int start = rng.Next(7);
                    int a = suit * 9 + start, b = a + 1, c = a + 2;
                    if (!CanAdd(target, have, wallHave, a, 1)
                        || !CanAdd(target, have, wallHave, b, 1)
                        || !CanAdd(target, have, wallHave, c, 1)) continue;
                    target[a]++; target[b]++; target[c]++;
                    made++;
                }
            }
            guard = 0;
            while (guard++ < 50)
            {
                int t = RandomKind(keep[rng.Next(2)], rng);
                if (target[t] == 0 && AddTarget(target, have, wallHave, t, 2)) break;
            }
            guard = 0;
            while (guard++ < 50)
            {
                int suit = keep[rng.Next(2)];
                int start = rng.Next(8);   // 1..8 点起手，相邻两张
                int a = suit * 9 + start, b = a + 1;
                if (!CanAdd(target, have, wallHave, a, 1)
                    || !CanAdd(target, have, wallHave, b, 1)) continue;
                target[a]++; target[b]++;
                break;
            }
            FillTarget(target, have, wallHave, keep, rng, 13);
        }

        /// <summary>
        /// 把手牌往目标牌型换：多余的牌换出去，从未发牌墙里换回目标缺的牌。
        /// 牌墙总数不变（1 换 1），bot 的手牌不受影响。
        /// </summary>
        private void SwapHandTowardTarget(List<int> hand, int[] target, int[] have, int[] wallHave,
            int[] wall, int wallPos, Random rng)
        {
            for (int i = 0; i < hand.Count; i++)
            {
                int t = hand[i];
                if (have[t] <= target[t]) continue;   // 这张牌在目标内，保留
                // 找一张目标缺的牌（优先墙里有的；从随机位置开始扫，避免总偏向万）。
                int need = -1;
                int start = rng.Next(Tile.Kinds);
                for (int o = 0; o < Tile.Kinds; o++)
                {
                    int k = (start + o) % Tile.Kinds;
                    if (have[k] < target[k] && wallHave[k] > 0) { need = k; break; }
                }
                if (need < 0) continue;
                int wi = -1;
                for (int j = wallPos; j < wall.Length; j++)
                    if (wall[j] == need) { wi = j; break; }
                if (wi < 0) continue;
                wall[wi] = t;
                hand[i] = need;
                have[t]--; have[need]++;
                wallHave[t]++; wallHave[need]--;
            }
        }

        /// <summary>
        /// 防天胡：14 张时若换完直接成胡，把某张手牌换成墙里的散牌破胡。
        /// 13 张不可能成胡（缺 1 张），只处理 14 张。
        /// </summary>
        private void GuardNotHu(List<int> hand, int[] wall, int wallPos, Random rng)
        {
            if (hand.Count != 14) return;
            var counts = new int[Tile.Kinds];
            foreach (int t in hand) counts[t]++;
            if (!MahjongRules.IsHu(counts)) return;
            for (int pos = hand.Count - 1; pos >= 0; pos--)
            {
                int old = hand[pos];
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    int wi = wallPos + rng.Next(wall.Length - wallPos);
                    int w = wall[wi];
                    if (w == old) continue;
                    hand[pos] = w;
                    counts[old]--; counts[w]++;
                    if (!MahjongRules.IsHu(counts))
                    {
                        wall[wi] = old;
                        return;
                    }
                    hand[pos] = old;
                    counts[old]++; counts[w]--;
                }
            }
            // 极小概率仍成胡（墙里几乎全是胡牌张）：接受现状，不再折腾。
        }
    }
}
