using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own chat skin art, generated procedurally by
    /// hidden_files/gen_chat.py (seed 20262221). No original assets are
    /// used. Loaded at runtime from Resources/Art/Chat so no scene holds
    /// references, matching the project's runtime-built architecture and
    /// the ClubArt/ProfileArt style.
    ///
    /// NOTE: the PNGs in Art/Chat are marked Sprite
    /// (TextureImporterType.Sprite, Single) on import by
    /// Assets/Editor/ChatArtPostprocessor.cs, which also bakes the
    /// 9-slice borders measured in hidden_files/CHAT_ART.md (bubbles:
    /// border (140, 68, 56, 56); bamboo input bar: (160, 32, 160, 32);
    /// other input bars: (64, 32, 64, 32)), so bubbles and input bars
    /// are meant to be drawn with Image.Type.Sliced and
    /// Resources.Load&lt;Sprite&gt; returns them on a fresh import.
    /// Pendants carry no border and are shown whole over avatars.</summary>
    public static class ChatArt
    {
        private const string Root = "Art/Chat/";

        public const int BubbleCount = 10;
        public const int PendantCount = 6;
        public const int InputBarCount = 4;

        // Speech bubble backgrounds, index order: 0 white, 1 pink,
        // 2 yellow, 3 green, 4 cyan, 5 blue, 6 purple, 7 gold, 8 ink
        // (dark bubble, pair with light text), 9 bamboo.
        private static readonly string[] BubbleSlugs = new string[]
        {
            "chat_bubble_white", "chat_bubble_pink", "chat_bubble_yellow",
            "chat_bubble_green", "chat_bubble_cyan", "chat_bubble_blue",
            "chat_bubble_purple", "chat_bubble_gold", "chat_bubble_ink",
            "chat_bubble_bamboo"
        };

        // Avatar pendants, index order: 0 wreath, 1 stars, 2 teacup,
        // 3 fan, 4 lantern, 5 crown. The centre is left empty so the
        // pendant can be layered over an avatar portrait.
        private static readonly string[] PendantSlugs = new string[]
        {
            "chat_pendant_wreath", "chat_pendant_stars",
            "chat_pendant_teacup", "chat_pendant_fan",
            "chat_pendant_lantern", "chat_pendant_crown"
        };

        // Input-bar backgrounds, index order: 0 light, 1 dark,
        // 2 gold, 3 bamboo.
        private static readonly string[] InputBarSlugs = new string[]
        {
            "chat_input_light", "chat_input_dark",
            "chat_input_gold", "chat_input_bamboo"
        };

        /// <summary>Speech bubble background by index, 0-9: 0 white,
        /// 1 pink, 2 yellow, 3 green, 4 cyan, 5 blue, 6 purple, 7 gold,
        /// 8 ink, 9 bamboo. Out of range is clamped to the nearest end;
        /// the file is loaded from Resources and null is returned when
        /// it is missing. Draw with Image.Type.Sliced so the 9-slice
        /// border keeps the tail in the bottom-left corner unstretched.
        /// </summary>
        public static Sprite Bubble(int index)
        {
            if (index < 0) index = 0;
            if (index >= BubbleSlugs.Length) index = BubbleSlugs.Length - 1;
            return Sprite(BubbleSlugs[index]);
        }

        /// <summary>Avatar pendant by index, 0-5: 0 wreath, 1 stars,
        /// 2 teacup, 3 fan, 4 lantern, 5 crown. Out of range is clamped
        /// to the nearest end; null when the file is missing.</summary>
        public static Sprite Pendant(int index)
        {
            if (index < 0) index = 0;
            if (index >= PendantSlugs.Length) index = PendantSlugs.Length - 1;
            return Sprite(PendantSlugs[index]);
        }

        /// <summary>Input-bar background by index, 0-3: 0 light,
        /// 1 dark, 2 gold, 3 bamboo. Out of range is clamped to the
        /// nearest end; null when the file is missing. Draw with
        /// Image.Type.Sliced.</summary>
        public static Sprite InputBar(int index)
        {
            if (index < 0) index = 0;
            if (index >= InputBarSlugs.Length) index = InputBarSlugs.Length - 1;
            return Sprite(InputBarSlugs[index]);
        }

        private static Sprite Sprite(string name)
        {
            return Resources.Load<Sprite>(Root + name);
        }
    }
}
