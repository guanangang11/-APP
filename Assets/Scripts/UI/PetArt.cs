using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own pet companion art, generated procedurally by
    /// hidden_files/gen_pets.py (seed 20262201). No original assets
    /// are used. Loaded at runtime from Resources/Art/Pets so no scene
    /// holds references, matching the project's runtime-built
    /// architecture and the MedalArt / ProfileArt style.
    ///
    /// All 30 pets are flat-style 512x512 transparent portraits named
    /// pet_*, grouped below by category: cats (6), dogs (5), birds
    /// (5), small pets (7) and young mythical beasts (7). The cats,
    /// dogs and birds carry their group in the file name
    /// (pet_cat_*, pet_dog_*, pet_bird_*); the small pets and mythical
    /// beasts are named directly (pet_hamster, pet_pixiu, ...). The
    /// Pet(int) master table lists every pet in group order: cats
    /// first, then dogs, birds, small pets and mythical beasts, so
    /// Pet(0) is the orange cat and Pet(29) is the nian cub.
    ///
    /// NOTE: the PNGs in Art/Pets are marked Sprite
    /// (TextureImporterType.Sprite, Single) on import by
    /// Assets/Editor/PetArtPostprocessor.cs, so
    /// Resources.Load&lt;Sprite&gt; returns them on a fresh import.
    /// Every accessor returns null when the index is out of range or
    /// the file is missing.</summary>
    public static class PetArt
    {
        private const string Root = "Art/Pets/";

        public const int CatCount = 6;
        public const int DogCount = 5;
        public const int BirdCount = 5;
        public const int SmallCount = 7;
        public const int MythicCount = 7;
        public const int TotalCount = 30;

        // Cats （猫）, index order: orange, tabby, cow, ragdoll,
        // british, panda.
        private static readonly string[] CatSlugs = new string[]
        {
            "pet_cat_orange", "pet_cat_tabby", "pet_cat_cow",
            "pet_cat_ragdoll", "pet_cat_british", "pet_cat_panda"
        };

        // Dogs （狗）, index order: shiba, corgi, poodle, golden,
        // husky.
        private static readonly string[] DogSlugs = new string[]
        {
            "pet_dog_shiba", "pet_dog_corgi", "pet_dog_poodle",
            "pet_dog_golden", "pet_dog_husky"
        };

        // Birds （鸟）, index order: parrot, sparrow, owl, penguin,
        // peacock.
        private static readonly string[] BirdSlugs = new string[]
        {
            "pet_bird_parrot", "pet_bird_sparrow", "pet_bird_owl",
            "pet_bird_penguin", "pet_bird_peacock"
        };

        // Small pets （小宠）, index order: hamster, rabbit, hedgehog,
        // turtle, goldfish, frog, squirrel.
        private static readonly string[] SmallSlugs = new string[]
        {
            "pet_hamster", "pet_rabbit", "pet_hedgehog",
            "pet_turtle", "pet_goldfish", "pet_frog",
            "pet_squirrel"
        };

        // Mythical beasts （神兽）, index order: maneki2, pixiu,
        // qilin, dragon, phoenix, baize, nian.
        private static readonly string[] MythicSlugs = new string[]
        {
            "pet_maneki2", "pet_pixiu", "pet_qilin",
            "pet_dragon", "pet_phoenix", "pet_baize",
            "pet_nian"
        };

        // Master table: every pet in group order (cats, dogs, birds,
        // small pets, mythical beasts).
        private static readonly string[] AllSlugs = new string[]
        {
            "pet_cat_orange", "pet_cat_tabby", "pet_cat_cow",
            "pet_cat_ragdoll", "pet_cat_british", "pet_cat_panda",
            "pet_dog_shiba", "pet_dog_corgi", "pet_dog_poodle",
            "pet_dog_golden", "pet_dog_husky",
            "pet_bird_parrot", "pet_bird_sparrow", "pet_bird_owl",
            "pet_bird_penguin", "pet_bird_peacock",
            "pet_hamster", "pet_rabbit", "pet_hedgehog",
            "pet_turtle", "pet_goldfish", "pet_frog",
            "pet_squirrel",
            "pet_maneki2", "pet_pixiu", "pet_qilin",
            "pet_dragon", "pet_phoenix", "pet_baize",
            "pet_nian"
        };

        /// <summary>Any pet by master index, 0-29 (see AllSlugs
        /// order: cats 0-5, dogs 6-10, birds 11-15, small pets 16-22,
        /// mythical beasts 23-29). Out of range or a missing file
        /// returns null.</summary>
        public static Sprite Pet(int index)
        {
            return At(AllSlugs, index);
        }

        /// <summary>Cat by index, 0-5 (see CatSlugs order). Out of
        /// range or a missing file returns null.</summary>
        public static Sprite Cat(int index)
        {
            return At(CatSlugs, index);
        }

        /// <summary>Dog by index, 0-4 (see DogSlugs order). Out of
        /// range or a missing file returns null.</summary>
        public static Sprite Dog(int index)
        {
            return At(DogSlugs, index);
        }

        /// <summary>Bird by index, 0-4 (see BirdSlugs order). Out of
        /// range or a missing file returns null.</summary>
        public static Sprite Bird(int index)
        {
            return At(BirdSlugs, index);
        }

        /// <summary>Small pet by index, 0-6 (see SmallSlugs order).
        /// Out of range or a missing file returns null.</summary>
        public static Sprite Small(int index)
        {
            return At(SmallSlugs, index);
        }

        /// <summary>Mythical beast by index, 0-6 (see MythicSlugs
        /// order). Out of range or a missing file returns null.</summary>
        public static Sprite Mythic(int index)
        {
            return At(MythicSlugs, index);
        }

        private static Sprite At(string[] slugs, int index)
        {
            if (index < 0 || index >= slugs.Length) return null;
            return Sprite(slugs[index]);
        }

        private static Sprite Sprite(string name)
        {
            return Resources.Load<Sprite>(Root + name);
        }
    }
}
