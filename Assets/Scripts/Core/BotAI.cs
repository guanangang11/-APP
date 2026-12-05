using System;
using System.Collections.Generic;

namespace ChuanYue.Mahjong
{
    /// <summary>
    /// Bot personality: base desire to Peng/Gang, think-time window, and how much
    /// random wobble the bot shows. Three named presets, one per bot.
    /// </summary>
    public class BotPersonality
    {
        public string name;
        public float pengBase;      // WantPeng base probability
        public float gangBase;      // WantGang base probability
        public float thinkMin;      // think delay range (seconds)
        public float thinkMax;
        public float wobble;        // random-discard wobble probability (base 0.08)
        public float risk;          // >1 = chases big hands / discards boldly, <1 = plays safe

        public BotPersonality(string name, float pengBase, float gangBase,
            float thinkMin, float thinkMax, float wobble, float risk)
        {
            this.name = name;
            this.pengBase = pengBase;
            this.gangBase = gangBase;
            this.thinkMin = thinkMin;
            this.thinkMax = thinkMax;
            this.wobble = wobble;
            this.risk = risk;
        }

        /// <summary>川妹子：激进。碰杠欲望高、爱做大牌、思考快。</summary>
        public static BotPersonality Aggressive
        {
            get { return new BotPersonality("激进", 0.95f, 0.95f, 0.6f, 1.2f, 0.06f, 1.3f); }
        }

        /// <summary>老茶客：稳健。碰杠谨慎、优先保听牌、思考慢。</summary>
        public static BotPersonality Steady
        {
            get { return new BotPersonality("稳健", 0.70f, 0.70f, 1.0f, 2.0f, 0.04f, 0.7f); }
        }

        /// <summary>幺鸡哥：随意。随机性大、偶尔放炮、思考时间飘。</summary>
        public static BotPersonality Casual
        {
            get { return new BotPersonality("随意", 0.80f, 0.80f, 0.8f, 2.2f, 0.14f, 1.0f); }
        }

        /// <summary>Neutral fallback (old default behaviour).</summary>
        public static BotPersonality Neutral
        {
            get { return new BotPersonality("均衡", 0.85f, 0.90f, 0.6f, 2.2f, 0.08f, 1.0f); }
        }

        public static BotPersonality ForName(string botName)
        {
            if (botName == "川妹子") return Aggressive;
            if (botName == "老茶客") return Steady;
            if (botName == "幺鸡哥") return Casual;
            return Neutral;
        }
    }

    /// <summary>
    /// One seat's public information: that seat's discards, meld group count,
    /// hand size and hu state. Built from table state only — never hand contents.
    /// </summary>
    public class BotSeatInfo
    {
        public List<int> discards = new List<int>();
        public int meldGroups;   // peng + gang groups (public melds)
        public int handCount;    // tiles left in hand (count only, never contents)
        public bool hasHu;       // already hu'd: out of the hand, no longer a threat
    }

    /// <summary>
    /// Per-seat public-information snapshot of the table, indexed by seat.
    /// Built by the caller (GameManager) at discard time.
    /// </summary>
    public class BotTableSnapshot
    {
        public BotSeatInfo[] seats = new BotSeatInfo[0];
        public int wallRemaining;
    }

    /// <summary>Simulated-human bot: discards like a casual player, with human-like
    /// timing handled by the caller. All opponents in every match are bots.</summary>
    public class BotBrain
    {
        private readonly Random _rng;
        private readonly BotPersonality _personality;

        /// <summary>
        /// 分控攻击系数（FenKong.BotAggression() 接入）：0.75 新手/连败温和，
        /// 1.0 中性，1.15 连胜强势。乘在碰杠概率上，也影响打牌随机抖动。
        /// </summary>
        public float Aggression { get; private set; }

        public BotBrain(int seed) : this(seed, BotPersonality.Neutral) { }

        public BotBrain(int seed, BotPersonality personality)
        {
            _rng = new Random(seed);
            _personality = personality ?? BotPersonality.Neutral;
            Aggression = 1.0f;
        }

        public void SetAggression(float aggression)
        {
            Aggression = Math.Max(0.5f, Math.Min(1.5f, aggression));
        }

        public BotPersonality Personality { get { return _personality; } }

        /// <summary>Pick a discard. Missing suit first, then most isolated tile.</summary>
        public int ChooseDiscard(int[] counts, int missingSuit, List<int> hand)
        {
            return ChooseDiscard(counts, missingSuit, hand, null, null);
        }

        /// <summary>
        /// Pick a discard with defensive awareness.
        /// allDiscards: every tile discarded by anyone this game (for safety reads).
        /// oppPengTiles: tiles opponents have Peng'd (discard with caution).
        /// 防守：某张牌已被打出过 2 次以上时优先打它（安全牌），听牌后更保守
        /// （安全收益 −4）、未听牌更敢冲（安全收益 −2）；某张牌是别人碰过的刻子
        /// 时谨慎打出（惩罚 +5）。防守权重按人格 risk 缩放（系数 2 − risk）：
        /// risk 低的老茶客防守更重，risk 高的川妹子防守更轻、打得更敢。
        /// </summary>
        public int ChooseDiscard(int[] counts, int missingSuit, List<int> hand,
            List<int> allDiscards, List<int> oppPengTiles)
        {
            return ChooseDiscard(counts, missingSuit, hand, allDiscards, oppPengTiles, null, -1);
        }

        /// <summary>
        /// Pick a discard with a per-seat public-information snapshot.
        /// snapshot 只含桌面公开信息（各家弃牌、副露组数、手牌张数、是否已胡），
        /// 不含任何手牌内容。某家明显听牌（仍在局内且副露 ≥4 组，或副露 ≥3 组
        /// 且全场弃牌 ≥30 张）时触发威胁规避：优先打该家的现物（其打出过的牌）；
        /// 非现物按可见张数加危险惩罚（自己手牌 + 全部弃牌 + 对手碰牌能数出的
        /// 已见张数越多越安全）。已胡的家已离场、不构成威胁，跳过。
        /// </summary>
        public int ChooseDiscard(int[] counts, int missingSuit, List<int> hand,
            List<int> allDiscards, List<int> oppPengTiles,
            BotTableSnapshot snapshot, int selfSeat)
        {
            foreach (int t in hand)
                if (Tile.Suit(t) == missingSuit) return t;
            bool tenpai = IsTenpai(counts, missingSuit);
            var seen = new Dictionary<int, int>();
            if (allDiscards != null)
                foreach (int d in allDiscards)
                    seen[d] = seen.ContainsKey(d) ? seen[d] + 1 : 1;
            var pengSet = new HashSet<int>();
            var pengCount = new Dictionary<int, int>();
            if (oppPengTiles != null)
                foreach (int p in oppPengTiles)
                {
                    pengSet.Add(p);
                    pengCount[p] = pengCount.ContainsKey(p) ? pengCount[p] + 1 : 1;
                }
            // 防守缩放系数 2 − risk：老茶客 0.7 → 1.3（防守更重），
            // 川妹子 1.3 → 0.7（防守更轻），幺鸡哥/均衡 1.0 → 1.0（与原权重一致）。
            float defScale = 2.0f - _personality.risk;
            // 明显听牌的威胁家：收集其现物（该家自己打出过的牌）。
            var genbutsu = new HashSet<int>();
            bool anyThreat = false;
            if (snapshot != null && snapshot.seats != null)
            {
                int totalDiscards = allDiscards != null ? allDiscards.Count : 0;
                for (int i = 0; i < snapshot.seats.Length; i++)
                {
                    if (i == selfSeat) continue;
                    var info = snapshot.seats[i];
                    if (info == null || info.hasHu) continue;
                    bool threat = info.meldGroups >= 4
                        || (info.meldGroups >= 3 && totalDiscards >= 30);
                    if (!threat) continue;
                    anyThreat = true;
                    if (info.discards != null)
                        foreach (int d in info.discards) genbutsu.Add(d);
                }
            }
            float wobble = _personality.wobble * Aggression;
            int best = hand[0], bestScore = int.MaxValue;
            foreach (int t in hand)
            {
                int score = IsolationScore(counts, t);
                int seenCount = seen.ContainsKey(t) ? seen[t] : 0;
                // 防守：已被打出 2 次以上的牌是安全牌。听牌后更保守（收益 −4）、
                // 未听牌更敢冲（收益 −2），再按 risk 缩放。
                if (seenCount >= 2) score -= ScaleDef(tenpai ? 4 : 2, defScale);
                // 别人碰过的刻子谨慎打出，按 risk 缩放。
                if (pengSet.Contains(t)) score += ScaleDef(5, defScale);
                // 威胁规避：现物给最大安全收益；非现物按未见张数加危险惩罚。
                if (anyThreat)
                {
                    if (genbutsu.Contains(t)) score -= ScaleDef(8, defScale);
                    else
                    {
                        int pc = pengCount.ContainsKey(t) ? pengCount[t] : 0;
                        int visible = counts[t] + seenCount + 3 * pc;
                        int unseen = 4 - visible;
                        if (unseen < 0) unseen = 0;
                        score += ScaleDef(unseen * 2, defScale);
                    }
                }
                // 听牌后更保守：随机抖动减半；未听牌保持人格抖动。
                float w = tenpai ? wobble * 0.5f : wobble;
                if (_rng.NextDouble() < w) score += _rng.Next(0, 3);
                if (score < bestScore) { bestScore = score; best = t; }
            }
            return best;
        }

        /// <summary>防守权重按 risk 系数缩放后取整（四舍五入，0.5 进位）。</summary>
        private static int ScaleDef(int baseValue, float defScale)
        {
            return (int)Math.Round(baseValue * defScale, MidpointRounding.AwayFromZero);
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

        /// <summary>听牌判断：手牌是否只差一张就能胡（定缺花色除外）。</summary>
        public bool IsTenpai(int[] counts, int missingSuit)
        {
            return MahjongRules.IsTenpai(counts, missingSuit);
        }

        public bool WantPeng(int[] counts, int tile, int missingSuit)
        {
            if (Tile.Suit(tile) == missingSuit) return false;
            if (!MahjongRules.CanPeng(counts, tile)) return false;
            double p = _personality.pengBase * Aggression;
            if (p > 0.98) p = 0.98;
            return _rng.NextDouble() < p;
        }

        public bool WantGang(GangKind kind, int missingSuit, int tile)
        {
            if (kind == GangKind.None) return false;
            if (Tile.Suit(tile) == missingSuit) return false;
            double p = _personality.gangBase * Aggression;
            if (p > 0.98) p = 0.98;
            return _rng.NextDouble() < p;
        }

        public bool WantHu() { return true; }

        /// <summary>Human-like think delay in seconds, per personality window.</summary>
        public float ThinkDelay()
        {
            float span = _personality.thinkMax - _personality.thinkMin;
            return _personality.thinkMin + (float)_rng.NextDouble() * span;
        }

        public string PickEmote()
        {
            string[] e = { "快点呀~", "这牌有点意思", "哈哈，手气不错", "再想想", "打错了打错了", "好牌！" };
            return e[_rng.Next(e.Length)];
        }
    }
}
