using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own chat sticker art, generated procedurally by
    /// hidden_files/gen_stickers.py (seed 20262211). No original
    /// assets are used. Loaded at runtime from Resources/Art/Stickers
    /// so no scene holds references, matching the project's
    /// runtime-built architecture and the MedalArt style.
    ///
    /// All 30 stickers are 512x512 RGBA round-face expression images
    /// named sticker_&lt;slug&gt;, grouped below in picker order:
    /// greeting （问候， 8), game （牌局， 12) and emotion （情绪， 10).
    /// Sticker(int) walks the combined table 0-29 (greeting 0-7,
    /// game 8-19, emotion 20-29); the group accessors take
    /// group-local indices.
    ///
    /// IMPORTANT: every sticker already carries its caption baked
    /// into the artwork as a white-text banner along the bottom
    /// （你好 / 听牌了 / 我胡了 / 怒 ...). UI code that shows a sticker
    /// must NOT draw any additional text on top of it - send/display
    /// the sticker id only.
    ///
    /// NOTE: the PNGs in Art/Stickers are marked Sprite
    /// (TextureImporterType.Sprite, Single) on import by
    /// Assets/Editor/StickerArtPostprocessor.cs, so
    /// Resources.Load&lt;Sprite&gt; returns them on a fresh import.
    /// Every accessor returns null when the index is out of range or
    /// the file is missing.</summary>
    public static class StickerArt
    {
        private const string Root = "Art/Stickers/";

        public const int GreetingCount = 8;
        public const int GameCount = 12;
        public const int EmotionCount = 10;
        public const int TotalCount = 30;

        // Greeting stickers （问候）, index order: hello, arrived,
        // waiting, start, long_wait, tea, slowly, please.
        private static readonly string[] GreetingSlugs = new string[]
        {
            "sticker_hello", "sticker_arrived", "sticker_waiting",
            "sticker_start", "sticker_long_wait", "sticker_tea",
            "sticker_slowly", "sticker_please"
        };

        // Game stickers （牌局）, index order: good_hand, ting,
        // dont_gang, mercy, hu, zimo, gang, peng, pass, steady,
        // comeback, luck.
        private static readonly string[] GameSlugs = new string[]
        {
            "sticker_good_hand", "sticker_ting", "sticker_dont_gang",
            "sticker_mercy", "sticker_hu", "sticker_zimo",
            "sticker_gang", "sticker_peng", "sticker_pass",
            "sticker_steady", "sticker_comeback", "sticker_luck"
        };

        // Emotion stickers （情绪）, index order: haha, hehe,
        // speechless, sweat, cry, angry, praise, loved, sleepy,
        // hungry.
        private static readonly string[] EmotionSlugs = new string[]
        {
            "sticker_haha", "sticker_hehe", "sticker_speechless",
            "sticker_sweat", "sticker_cry", "sticker_angry",
            "sticker_praise", "sticker_loved", "sticker_sleepy",
            "sticker_hungry"
        };

        /// <summary>Sticker by combined index, 0-29: greeting 0-7,
        /// game 8-19, emotion 20-29 (see the group slug orders).
        /// Out of range or a missing file returns null.</summary>
        public static Sprite Sticker(int index)
        {
            if (index < 0 || index >= TotalCount) return null;
            if (index < GreetingCount) return At(GreetingSlugs, index);
            index -= GreetingCount;
            if (index < GameCount) return At(GameSlugs, index);
            index -= GameCount;
            return At(EmotionSlugs, index);
        }

        /// <summary>Greeting sticker by index, 0-7 (see
        /// GreetingSlugs order). Out of range or a missing file
        /// returns null.</summary>
        public static Sprite Greeting(int index)
        {
            return At(GreetingSlugs, index);
        }

        /// <summary>Game sticker by index, 0-11 (see GameSlugs
        /// order). Out of range or a missing file returns null.</summary>
        public static Sprite Game(int index)
        {
            return At(GameSlugs, index);
        }

        /// <summary>Emotion sticker by index, 0-9 (see EmotionSlugs
        /// order). Out of range or a missing file returns null.</summary>
        public static Sprite Emotion(int index)
        {
            return At(EmotionSlugs, index);
        }

        /// <summary>Sticker by slug name, e.g. "hu", "dont_gang" or
        /// "hello". A full slug ("sticker_hu") and a file name with
        /// extension ("sticker_hu.png") are also accepted. Unknown or
        /// empty names return null, as does a missing file.</summary>
        public static Sprite ByName(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            string key = name.Trim().ToLowerInvariant();
            if (key.Length == 0) return null;
            if (key.EndsWith(".png")) key = key.Substring(0, key.Length - 4);
            if (!key.StartsWith("sticker_")) key = "sticker_" + key;
            Sprite s = Search(GreetingSlugs, key);
            if (s != null) return s;
            s = Search(GameSlugs, key);
            if (s != null) return s;
            return Search(EmotionSlugs, key);
        }

        private static Sprite Search(string[] slugs, string fullSlug)
        {
            for (int i = 0; i < slugs.Length; i++)
            {
                if (slugs[i] == fullSlug) return Sprite(slugs[i]);
            }
            return null;
        }

        private static Sprite At(string[] slugs, int index)
        {
            if (index < 0 || index >= slugs.Length) return null;
            return Sprite(slugs[index]);
        }

        private static Sprite Sprite(string name)
        {
            // 走 ArtLocalized：每张表情底部画死了中文台词横幅，
            // 英文模式优先同名 _en 图，缺图回退原图。
            return ArtLocalized.LoadSprite(Root + name);
        }
    }
}
