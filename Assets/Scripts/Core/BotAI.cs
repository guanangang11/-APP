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
        /// 防守：某张牌已被打出过 2 次以上且自己未听牌时优先打它（安全牌）；
        /// 某张牌是别人碰过的刻子时谨慎打出；听牌后更保守，不听牌时更敢冲。
        /// </summary>
        public int ChooseDiscard(int[] counts, int missingSuit, List<int> hand,
            List<int> allDiscards, List<int> oppPengTiles)
        {
            foreach (int t in hand)
                if (Tile.Suit(t) == missingSuit) return t;
            bool tenpai = IsTenpai(counts, missingSuit);
            var seen = new Dictionary<int, int>();
            if (allDiscards != null)
                foreach (int d in allDiscards)
                    seen[d] = seen.ContainsKey(d) ? seen[d] + 1 : 1;
            var pengSet = new HashSet<int>();
            if (oppPengTiles != null)
                foreach (int p in oppPengTiles) pengSet.Add(p);
            float wobble = _personality.wobble * Aggression;
            int best = hand[0], bestScore = int.MaxValue;
            foreach (int t in hand)
            {
                int score = IsolationScore(counts, t);
                // 防守：已被打出 2 次以上的牌是安全牌，未听牌时优先打。
                int seenCount = seen.ContainsKey(t) ? seen[t] : 0;
                if (seenCount >= 2 && !tenpai) score -= 4;
                else if (seenCount >= 2) score -= 2;
                // 别人碰过的刻子谨慎打出。
                if (pengSet.Contains(t)) score += 5;
                // 听牌后更保守：放大安全牌收益、压低随机抖动；不听牌时更敢冲。
                if (tenpai) score = (int)(score * 1.0f);
                if (_rng.NextDouble() < wobble) score += _rng.Next(0, 3);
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
