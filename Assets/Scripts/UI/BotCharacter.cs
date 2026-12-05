using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Maps bot seats to their character art. Seat 1 = 川妹子,
    /// seat 2 = 老茶客, seat 3 = 幺鸡哥 — the same order as GameManager
    /// botNames and the server BOT_NAMES, in both local and online mode.
    /// Every accessor is null-safe: a missing file returns null and callers
    /// hide the portrait instead of crashing.</summary>
    public static class BotCharacter
    {
        public static readonly string[] Names = { "川妹子", "老茶客", "幺鸡哥" };

        // Same emote lines as BotAI.PickEmote, for online mode where the
        // client has no local BotBrain to ask.
        private static readonly string[] Emotes =
        {
            "快点呀~", "这牌有点意思", "哈哈，手气不错", "再想想", "打错了打错了", "好牌！"
        };

        public static string RandomEmote()
        {
            return Emotes[UnityEngine.Random.Range(0, Emotes.Length)];
        }

        /// <summary>Portrait for bot index 0..2 (0=川妹子, 1=老茶客, 2=幺鸡哥),
        /// variant 0=front, 1=side, 2=laugh. Null when the file is missing.</summary>
        public static Sprite Portrait(int botIndex, int variant)
        {
            switch (botIndex)
            {
                case 0: return CharacterArt.ChuanmeiziPortrait(variant);
                case 1: return CharacterArt.LaochakePortrait(variant);
                case 2: return CharacterArt.YaojigePortrait(variant);
                default: return null;
            }
        }

        /// <summary>Portrait for table seat 1..3. Seat 0 (human) has none.</summary>
        public static Sprite SeatPortrait(int seat, int variant)
        {
            if (seat < 1 || seat > 3) return null;
            return Portrait(seat - 1, variant);
        }
    }
}
