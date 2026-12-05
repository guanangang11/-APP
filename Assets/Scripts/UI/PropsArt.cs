using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own prop / gift art, generated procedurally by
    /// hidden_files/gen_props.py (seed 20261581). No original assets are
    /// used. Loaded at runtime from Resources/Art/Props so no scene holds
    /// references, matching the project's runtime-built architecture and
    /// the ProfileArt style. Shared by the shop, backpack, gifting and
    /// table-interaction UIs.
    ///
    /// The 30 icons are grouped by category: currency (8), gifts (10),
    /// function cards (5) and table-interaction items (7). Every accessor
    /// returns null when the index is out of range or the resource is
    /// missing, so callers can fall back gracefully.
    ///
    /// A second batch (gen_props2.py, seed 20262161) adds 30 more icons
    /// with the "prop2_" prefix, grouped the same way: currency (8),
    /// gifts (10) and function items (12, cards plus tickets and
    /// interaction props). A dice-and-coins set (gen_dice_coins.py,
    /// seed 20262241) adds 20 icons with "dice_" / "coin_" prefixes in
    /// their own DiceCoin group (8 dice, then 12 coins).
    ///
    /// NOTE: the PNGs in Art/Props are marked Sprite
    /// (TextureImporterType.Sprite, Single) on import by
    /// Assets/Editor/PropsArtPostprocessor.cs, so
    /// Resources.Load&lt;Sprite&gt; returns them on a fresh import.</summary>
    public static class PropsArt
    {
        private const string Root = "Art/Props/";

        public const int CurrencyCount = 8;
        public const int GiftCount = 10;
        public const int CardCount = 5;
        public const int InteractCount = 7;
        public const int TotalCount = 30;

        public const int Currency2Count = 8;
        public const int Gift2Count = 10;
        public const int Card2Count = 12;
        public const int Prop2Count = 30;
        public const int DiceCoinCount = 20;
        public const int GrandTotalCount = 80;

        // Currency, index order: bean bag, bean pile, diamond pouch,
        // single diamond, gold bar, coin string, jade coin, ticket.
        private static readonly string[] CurrencySlugs = new string[]
        {
            "prop_bean_bag", "prop_bean_pile", "prop_diamond_pouch",
            "prop_diamond_single", "prop_gold_bar", "prop_coin_string",
            "prop_jade_coin", "prop_ticket"
        };

        // Gifts, index order: small gift, big gift, flower bouquet, tea
        // gift, wine, cake, chocolate, fruit basket, fan, jade pendant.
        private static readonly string[] GiftSlugs = new string[]
        {
            "prop_gift_small", "prop_gift_big", "prop_flower_bouquet",
            "prop_tea_gift", "prop_wine", "prop_cake",
            "prop_chocolate", "prop_fruit_basket", "prop_fan",
            "prop_jade_pendant2"
        };

        // Function cards, index order: shield card, double card, rename
        // card, VIP trial card, bean-protect card.
        private static readonly string[] CardSlugs = new string[]
        {
            "prop_card_shield", "prop_card_double", "prop_card_change",
            "prop_card_vip_trial", "prop_card_bean_protect"
        };

        // Table-interaction items, index order: horn, rose, egg,
        // slipper, bomb, thumbs-up plaque, crown.
        private static readonly string[] InteractSlugs = new string[]
        {
            "prop_horn", "prop_rose", "prop_egg", "prop_slipper",
            "prop_bomb", "prop_thumbsup_item", "prop_crown_item"
        };

        // Second batch currency, index order: silver bean bag, bean
        // piles, diamond cluster, jade bar, pearl string, agate bowl,
        // gold brick, silver note.
        private static readonly string[] Currency2Slugs = new string[]
        {
            "prop2_silver_bean_bag", "prop2_bean_piles3",
            "prop2_diamond_cluster", "prop2_jade_bar",
            "prop2_pearl_string", "prop2_agate_bowl",
            "prop2_gold_brick", "prop2_silver_note"
        };

        // Second batch gifts, index order: tea cake, wine jar, cigar
        // box, bird's-nest box, cordyceps box, ginseng box, silk scarf,
        // jade bangle, scroll painting, potted plant.
        private static readonly string[] Gift2Slugs = new string[]
        {
            "prop2_tea_cake", "prop2_wine_jar", "prop2_cigar_box",
            "prop2_birdnest_box", "prop2_cordyceps_box",
            "prop2_ginseng_box", "prop2_silk_scarf",
            "prop2_jade_bangle", "prop2_scroll", "prop2_potted_plant2"
        };

        // Second batch function items, index order: rename card,
        // double card, shield card, revive card, spectate ticket, team
        // ticket, horn, flowers, cake, red packet, sparkler, applause
        // sign.
        private static readonly string[] Card2Slugs = new string[]
        {
            "prop2_card_change2", "prop2_card_double2",
            "prop2_card_shield2", "prop2_card_revive",
            "prop2_spectate_ticket", "prop2_team_ticket",
            "prop2_horn2", "prop2_flowers2", "prop2_cake2",
            "prop2_red_packet2", "prop2_sparkler",
            "prop2_applause_sign"
        };

        // Dice and coins, index order: white / gold / jade / crystal
        // dice, dice pair, dice cup, dice tower, dice net, then copper
        // coin, copper coin string, silver coin, gold coin, gold coin
        // stack, ancient spade coin, knife coin, silver ingot, gold
        // ingot, pearl coin, jade coin, lucky coin.
        private static readonly string[] DiceCoinSlugs = new string[]
        {
            "dice_white", "dice_gold", "dice_jade", "dice_crystal",
            "dice_pair", "dice_cup", "dice_tower", "dice_six",
            "coin_copper", "coin_copper_string2", "coin_silver",
            "coin_gold", "coin_gold_stack", "coin_ancient",
            "coin_knife", "coin_ingot_silver", "coin_ingot_gold",
            "coin_pearl", "coin_jade2", "coin_lucky"
        };

        /// <summary>Currency icon by index 0-7, or null out of range.</summary>
        public static Sprite Currency(int index)
        {
            if (index < 0 || index >= CurrencySlugs.Length) return null;
            return Load(CurrencySlugs[index]);
        }

        /// <summary>Gift icon by index 0-9, or null out of range.</summary>
        public static Sprite Gift(int index)
        {
            if (index < 0 || index >= GiftSlugs.Length) return null;
            return Load(GiftSlugs[index]);
        }

        /// <summary>Function-card icon by index 0-4, or null out of range.</summary>
        public static Sprite Card(int index)
        {
            if (index < 0 || index >= CardSlugs.Length) return null;
            return Load(CardSlugs[index]);
        }

        /// <summary>Interaction icon by index 0-6, or null out of range.</summary>
        public static Sprite Interact(int index)
        {
            if (index < 0 || index >= InteractSlugs.Length) return null;
            return Load(InteractSlugs[index]);
        }

        /// <summary>Second-batch currency icon by index 0-7, or null
        /// out of range.</summary>
        public static Sprite Currency2(int index)
        {
            if (index < 0 || index >= Currency2Slugs.Length) return null;
            return Load(Currency2Slugs[index]);
        }

        /// <summary>Second-batch gift icon by index 0-9, or null out of
        /// range.</summary>
        public static Sprite Gift2(int index)
        {
            if (index < 0 || index >= Gift2Slugs.Length) return null;
            return Load(Gift2Slugs[index]);
        }

        /// <summary>Second-batch function-item icon by index 0-11, or
        /// null out of range.</summary>
        public static Sprite Card2(int index)
        {
            if (index < 0 || index >= Card2Slugs.Length) return null;
            return Load(Card2Slugs[index]);
        }

        /// <summary>Dice-and-coins icon by index 0-19 (0-7 dice, 8-19
        /// coins), or null out of range.</summary>
        public static Sprite DiceCoin(int index)
        {
            if (index < 0 || index >= DiceCoinSlugs.Length) return null;
            return Load(DiceCoinSlugs[index]);
        }

        /// <summary>Load any prop icon by name. Accepts the full resource
        /// name ("prop_bean_bag", "prop2_tea_cake", "dice_white",
        /// "coin_gold") or a short name ("bean_bag", "tea_cake",
        /// "white", "gold"); short names are resolved against the
        /// "prop_", "prop2_", "dice_" and "coin_" prefixes in that
        /// order. Returns null for an empty or unknown name.</summary>
        public static Sprite ByName(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (name.StartsWith("prop_") || name.StartsWith("prop2_")
                || name.StartsWith("dice_") || name.StartsWith("coin_"))
                return Load(name);
            Sprite sprite = Load("prop_" + name);
            if (sprite != null) return sprite;
            sprite = Load("prop2_" + name);
            if (sprite != null) return sprite;
            sprite = Load("dice_" + name);
            if (sprite != null) return sprite;
            return Load("coin_" + name);
        }

        // ---- Currency shortcuts ----
        public static Sprite BeanBag => Load("prop_bean_bag");
        public static Sprite BeanPile => Load("prop_bean_pile");
        public static Sprite DiamondPouch => Load("prop_diamond_pouch");
        public static Sprite DiamondSingle => Load("prop_diamond_single");
        public static Sprite GoldBar => Load("prop_gold_bar");
        public static Sprite CoinString => Load("prop_coin_string");
        public static Sprite JadeCoin => Load("prop_jade_coin");
        public static Sprite Ticket => Load("prop_ticket");

        // ---- Gift shortcuts ----
        public static Sprite GiftSmall => Load("prop_gift_small");
        public static Sprite GiftBig => Load("prop_gift_big");
        public static Sprite FlowerBouquet => Load("prop_flower_bouquet");
        public static Sprite TeaGift => Load("prop_tea_gift");
        public static Sprite Wine => Load("prop_wine");
        public static Sprite Cake => Load("prop_cake");
        public static Sprite Chocolate => Load("prop_chocolate");
        public static Sprite FruitBasket => Load("prop_fruit_basket");
        public static Sprite Fan => Load("prop_fan");
        public static Sprite JadePendant => Load("prop_jade_pendant2");

        // ---- Function-card shortcuts ----
        public static Sprite CardShield => Load("prop_card_shield");
        public static Sprite CardDouble => Load("prop_card_double");
        public static Sprite CardChange => Load("prop_card_change");
        public static Sprite CardVipTrial => Load("prop_card_vip_trial");
        public static Sprite CardBeanProtect => Load("prop_card_bean_protect");

        // ---- Interaction shortcuts ----
        public static Sprite Horn => Load("prop_horn");
        public static Sprite Rose => Load("prop_rose");
        public static Sprite Egg => Load("prop_egg");
        public static Sprite Slipper => Load("prop_slipper");
        public static Sprite Bomb => Load("prop_bomb");
        public static Sprite ThumbsUp => Load("prop_thumbsup_item");
        public static Sprite CrownItem => Load("prop_crown_item");

        // ---- Second-batch currency shortcuts ----
        public static Sprite SilverBeanBag => Load("prop2_silver_bean_bag");
        public static Sprite BeanPiles3 => Load("prop2_bean_piles3");
        public static Sprite DiamondCluster => Load("prop2_diamond_cluster");
        public static Sprite JadeBar => Load("prop2_jade_bar");
        public static Sprite PearlString => Load("prop2_pearl_string");
        public static Sprite AgateBowl => Load("prop2_agate_bowl");
        public static Sprite GoldBrick => Load("prop2_gold_brick");
        public static Sprite SilverNote => Load("prop2_silver_note");

        // ---- Second-batch gift shortcuts ----
        public static Sprite TeaCake => Load("prop2_tea_cake");
        public static Sprite WineJar => Load("prop2_wine_jar");
        public static Sprite CigarBox => Load("prop2_cigar_box");
        public static Sprite BirdnestBox => Load("prop2_birdnest_box");
        public static Sprite CordycepsBox => Load("prop2_cordyceps_box");
        public static Sprite GinsengBox => Load("prop2_ginseng_box");
        public static Sprite SilkScarf => Load("prop2_silk_scarf");
        public static Sprite JadeBangle => Load("prop2_jade_bangle");
        public static Sprite Scroll => Load("prop2_scroll");
        public static Sprite PottedPlant2 => Load("prop2_potted_plant2");

        // ---- Second-batch function-item shortcuts ----
        public static Sprite CardChange2 => Load("prop2_card_change2");
        public static Sprite CardDouble2 => Load("prop2_card_double2");
        public static Sprite CardShield2 => Load("prop2_card_shield2");
        public static Sprite CardRevive => Load("prop2_card_revive");
        public static Sprite SpectateTicket => Load("prop2_spectate_ticket");
        public static Sprite TeamTicket => Load("prop2_team_ticket");
        public static Sprite Horn2 => Load("prop2_horn2");
        public static Sprite Flowers2 => Load("prop2_flowers2");
        public static Sprite Cake2 => Load("prop2_cake2");
        public static Sprite RedPacket2 => Load("prop2_red_packet2");
        public static Sprite Sparkler => Load("prop2_sparkler");
        public static Sprite ApplauseSign => Load("prop2_applause_sign");

        // ---- Dice-and-coins shortcuts ----
        public static Sprite DiceWhite => Load("dice_white");
        public static Sprite DiceGold => Load("dice_gold");
        public static Sprite DiceJade => Load("dice_jade");
        public static Sprite DiceCrystal => Load("dice_crystal");
        public static Sprite DicePair => Load("dice_pair");
        public static Sprite DiceCup => Load("dice_cup");
        public static Sprite DiceTower => Load("dice_tower");
        public static Sprite DiceSix => Load("dice_six");
        public static Sprite CoinCopper => Load("coin_copper");
        public static Sprite CoinCopperString2 => Load("coin_copper_string2");
        public static Sprite CoinSilver => Load("coin_silver");
        public static Sprite CoinGold => Load("coin_gold");
        public static Sprite CoinGoldStack => Load("coin_gold_stack");
        public static Sprite CoinAncient => Load("coin_ancient");
        public static Sprite CoinKnife => Load("coin_knife");
        public static Sprite CoinIngotSilver => Load("coin_ingot_silver");
        public static Sprite CoinIngotGold => Load("coin_ingot_gold");
        public static Sprite CoinPearl => Load("coin_pearl");
        public static Sprite CoinJade2 => Load("coin_jade2");
        public static Sprite CoinLucky => Load("coin_lucky");

        private static Sprite Load(string slug)
        {
            if (string.IsNullOrEmpty(slug)) return null;
            return Resources.Load<Sprite>(Root + slug);
        }
    }
}
