using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own effect textures, generated procedurally by
    /// hidden_files/gen_effects.py (batch 1, fixed seed 20261205),
    /// gen_effects2.py (batch 2, same seed) and gen_effects3.py
    /// (batch 3, seed 20261206). No original
    /// assets are used. 60 + 60 + 75 RGBA 512x512 glow textures: hu glow, gang
    /// impact, peng flash, coin rain, combo streaks, halos, particles,
    /// victory ribbons, failure fog.
    /// Loaded at runtime from Resources/Art/Effects; every accessor
    /// returns null when its file is missing.</summary>
    public static class EffectsArt
    {
        private const string Root = "Art/Effects/";

        private static readonly string[] HuGlowNames =
        {
            "fx_hu_glow_00_gold",
            "fx_hu_glow_01_red",
            "fx_hu_glow_02_cyan",
            "fx_hu_glow_03_purple",
            "fx_hu_glow_04_green",
            "fx_hu_glow_05_orange",
            "fx_hu_glow_06_pink",
            "fx_hu_glow_07_blue",
            "fx_hu_glow_08_jade",
            "fx_hu_glow_09_silver",
            "fx_hu_glow_10_amber",
            "fx_hu_glow_11_violet",
        };

        /// <summary>Hu win glow, 12 colour variants (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite HuGlow(int index)
        {
            if (index < 0 || index >= HuGlowNames.Length) return null;
            return Sprite(HuGlowNames[index]);
        }

        private static readonly string[] GangImpactNames =
        {
            "fx_gang_impact_00",
            "fx_gang_impact_01",
            "fx_gang_impact_02",
            "fx_gang_impact_03",
            "fx_gang_impact_04",
            "fx_gang_impact_05",
            "fx_gang_impact_06",
            "fx_gang_impact_07",
        };

        /// <summary>Gang shockwave rings + shards, 8 variants (0-7). Null out of range or when the file is missing.</summary>
        public static Sprite GangImpact(int index)
        {
            if (index < 0 || index >= GangImpactNames.Length) return null;
            return Sprite(GangImpactNames[index]);
        }

        private static readonly string[] PengFlashNames =
        {
            "fx_peng_flash_00",
            "fx_peng_flash_01",
            "fx_peng_flash_02",
            "fx_peng_flash_03",
            "fx_peng_flash_04",
            "fx_peng_flash_05",
            "fx_peng_flash_06",
            "fx_peng_flash_07",
        };

        /// <summary>Peng star burst, 8 variants (0-7). Null out of range or when the file is missing.</summary>
        public static Sprite PengFlash(int index)
        {
            if (index < 0 || index >= PengFlashNames.Length) return null;
            return Sprite(PengFlashNames[index]);
        }

        private static readonly string[] CoinRainNames =
        {
            "fx_coin_rain_00",
            "fx_coin_rain_01",
            "fx_coin_rain_02",
            "fx_coin_rain_03",
            "fx_coin_rain_04",
            "fx_coin_rain_05",
            "fx_coin_rain_06",
            "fx_coin_rain_07",
        };

        /// <summary>Falling gold coins, 8 variants (0-7). Null out of range or when the file is missing.</summary>
        public static Sprite CoinRain(int index)
        {
            if (index < 0 || index >= CoinRainNames.Length) return null;
            return Sprite(CoinRainNames[index]);
        }

        private static readonly string[] ComboNames =
        {
            "fx_combo_00",
            "fx_combo_01",
            "fx_combo_02",
            "fx_combo_03",
            "fx_combo_04",
            "fx_combo_05",
            "fx_combo_06",
            "fx_combo_07",
        };

        /// <summary>Combo flame streaks, 8 variants (0-7). Null out of range or when the file is missing.</summary>
        public static Sprite Combo(int index)
        {
            if (index < 0 || index >= ComboNames.Length) return null;
            return Sprite(ComboNames[index]);
        }

        private static readonly string[] HaloNames =
        {
            "fx_halo_00",
            "fx_halo_01",
            "fx_halo_02",
            "fx_halo_03",
            "fx_halo_04",
            "fx_halo_05",
            "fx_halo_06",
            "fx_halo_07",
        };

        /// <summary>Soft radial halo + ring, 8 variants (0-7). Null out of range or when the file is missing.</summary>
        public static Sprite Halo(int index)
        {
            if (index < 0 || index >= HaloNames.Length) return null;
            return Sprite(HaloNames[index]);
        }

        private static readonly string[] ParticleNames =
        {
            "fx_particle_00",
            "fx_particle_01",
            "fx_particle_02",
            "fx_particle_03",
            "fx_particle_04",
            "fx_particle_05",
            "fx_particle_06",
            "fx_particle_07",
        };

        /// <summary>Glowing particle patches, 8 variants (0-7). Null out of range or when the file is missing.</summary>
        public static Sprite Particle(int index)
        {
            if (index < 0 || index >= ParticleNames.Length) return null;
            return Sprite(ParticleNames[index]);
        }

        private static readonly string[] HuGlow2Names =
        {
            "fx2_hu_glow_00_crimson",
            "fx2_hu_glow_01_teal",
            "fx2_hu_glow_02_lime",
            "fx2_hu_glow_03_magenta",
            "fx2_hu_glow_04_navy",
            "fx2_hu_glow_05_bronze",
            "fx2_hu_glow_06_white",
            "fx2_hu_glow_07_sky",
            "fx2_hu_glow_08_forest",
            "fx2_hu_glow_09_rose",
        };

        /// <summary>Batch-2 hu win glow, 10 new colour variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite HuGlow2(int index)
        {
            if (index < 0 || index >= HuGlow2Names.Length) return null;
            return Sprite(HuGlow2Names[index]);
        }

        private static readonly string[] GangImpact2Names =
        {
            "fx2_gang_impact_00",
            "fx2_gang_impact_01",
            "fx2_gang_impact_02",
            "fx2_gang_impact_03",
            "fx2_gang_impact_04",
            "fx2_gang_impact_05",
            "fx2_gang_impact_06",
            "fx2_gang_impact_07",
        };

        /// <summary>Batch-2 gang shockwave rings + shards, 8 variants (0-7). Null out of range or when the file is missing.</summary>
        public static Sprite GangImpact2(int index)
        {
            if (index < 0 || index >= GangImpact2Names.Length) return null;
            return Sprite(GangImpact2Names[index]);
        }

        private static readonly string[] PengFlash2Names =
        {
            "fx2_peng_flash_00",
            "fx2_peng_flash_01",
            "fx2_peng_flash_02",
            "fx2_peng_flash_03",
            "fx2_peng_flash_04",
            "fx2_peng_flash_05",
            "fx2_peng_flash_06",
            "fx2_peng_flash_07",
        };

        /// <summary>Batch-2 peng star burst, 8 variants (0-7). Null out of range or when the file is missing.</summary>
        public static Sprite PengFlash2(int index)
        {
            if (index < 0 || index >= PengFlash2Names.Length) return null;
            return Sprite(PengFlash2Names[index]);
        }

        private static readonly string[] CoinRain2Names =
        {
            "fx2_coin_rain_00",
            "fx2_coin_rain_01",
            "fx2_coin_rain_02",
            "fx2_coin_rain_03",
            "fx2_coin_rain_04",
            "fx2_coin_rain_05",
            "fx2_coin_rain_06",
            "fx2_coin_rain_07",
        };

        /// <summary>Batch-2 falling gold coins, 8 variants (0-7). Null out of range or when the file is missing.</summary>
        public static Sprite CoinRain2(int index)
        {
            if (index < 0 || index >= CoinRain2Names.Length) return null;
            return Sprite(CoinRain2Names[index]);
        }

        private static readonly string[] Combo2Names =
        {
            "fx2_combo_00",
            "fx2_combo_01",
            "fx2_combo_02",
            "fx2_combo_03",
            "fx2_combo_04",
            "fx2_combo_05",
            "fx2_combo_06",
            "fx2_combo_07",
        };

        /// <summary>Batch-2 combo flame streaks, 8 variants (0-7). Null out of range or when the file is missing.</summary>
        public static Sprite Combo2(int index)
        {
            if (index < 0 || index >= Combo2Names.Length) return null;
            return Sprite(Combo2Names[index]);
        }

        private static readonly string[] RibbonNames =
        {
            "fx2_ribbon_00",
            "fx2_ribbon_01",
            "fx2_ribbon_02",
            "fx2_ribbon_03",
            "fx2_ribbon_04",
            "fx2_ribbon_05",
            "fx2_ribbon_06",
            "fx2_ribbon_07",
            "fx2_ribbon_08",
            "fx2_ribbon_09",
        };

        /// <summary>Victory confetti ribbons, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Ribbon(int index)
        {
            if (index < 0 || index >= RibbonNames.Length) return null;
            return Sprite(RibbonNames[index]);
        }

        private static readonly string[] FogNames =
        {
            "fx2_fog_00",
            "fx2_fog_01",
            "fx2_fog_02",
            "fx2_fog_03",
            "fx2_fog_04",
            "fx2_fog_05",
            "fx2_fog_06",
            "fx2_fog_07",
        };

        /// <summary>Failure grey fog, 8 desaturated variants (0-7). Null out of range or when the file is missing.</summary>
        public static Sprite Fog(int index)
        {
            if (index < 0 || index >= FogNames.Length) return null;
            return Sprite(FogNames[index]);
        }

        private static readonly string[] HuGlow3Names =
        {
            "fx3_hu_glow_00_coral",
            "fx3_hu_glow_01_aqua",
            "fx3_hu_glow_02_chartreuse",
            "fx3_hu_glow_03_fuchsia",
            "fx3_hu_glow_04_indigo",
            "fx3_hu_glow_05_copper",
            "fx3_hu_glow_06_ivory",
            "fx3_hu_glow_07_azure",
            "fx3_hu_glow_08_olive",
            "fx3_hu_glow_09_salmon",
            "fx3_hu_glow_10_lilac",
            "fx3_hu_glow_11_turquoise",
        };

        /// <summary>Batch-3 hu win glow, 12 new colour variants (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite HuGlow3(int index)
        {
            if (index < 0 || index >= HuGlow3Names.Length) return null;
            return Sprite(HuGlow3Names[index]);
        }

        private static readonly string[] GangImpact3Names =
        {
            "fx3_gang_impact_00",
            "fx3_gang_impact_01",
            "fx3_gang_impact_02",
            "fx3_gang_impact_03",
            "fx3_gang_impact_04",
            "fx3_gang_impact_05",
            "fx3_gang_impact_06",
            "fx3_gang_impact_07",
            "fx3_gang_impact_08",
            "fx3_gang_impact_09",
        };

        /// <summary>Batch-3 gang shockwave rings + shards, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite GangImpact3(int index)
        {
            if (index < 0 || index >= GangImpact3Names.Length) return null;
            return Sprite(GangImpact3Names[index]);
        }

        private static readonly string[] PengFlash3Names =
        {
            "fx3_peng_flash_00",
            "fx3_peng_flash_01",
            "fx3_peng_flash_02",
            "fx3_peng_flash_03",
            "fx3_peng_flash_04",
            "fx3_peng_flash_05",
            "fx3_peng_flash_06",
            "fx3_peng_flash_07",
            "fx3_peng_flash_08",
            "fx3_peng_flash_09",
        };

        /// <summary>Batch-3 peng star burst, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite PengFlash3(int index)
        {
            if (index < 0 || index >= PengFlash3Names.Length) return null;
            return Sprite(PengFlash3Names[index]);
        }

        private static readonly string[] CoinRain3Names =
        {
            "fx3_coin_rain_00",
            "fx3_coin_rain_01",
            "fx3_coin_rain_02",
            "fx3_coin_rain_03",
            "fx3_coin_rain_04",
            "fx3_coin_rain_05",
            "fx3_coin_rain_06",
            "fx3_coin_rain_07",
            "fx3_coin_rain_08",
            "fx3_coin_rain_09",
        };

        /// <summary>Batch-3 falling gold coins, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite CoinRain3(int index)
        {
            if (index < 0 || index >= CoinRain3Names.Length) return null;
            return Sprite(CoinRain3Names[index]);
        }

        private static readonly string[] Combo3Names =
        {
            "fx3_combo_00",
            "fx3_combo_01",
            "fx3_combo_02",
            "fx3_combo_03",
            "fx3_combo_04",
            "fx3_combo_05",
            "fx3_combo_06",
            "fx3_combo_07",
            "fx3_combo_08",
            "fx3_combo_09",
        };

        /// <summary>Batch-3 combo flame streaks, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Combo3(int index)
        {
            if (index < 0 || index >= Combo3Names.Length) return null;
            return Sprite(Combo3Names[index]);
        }

        private static readonly string[] Ribbon3Names =
        {
            "fx3_ribbon_00",
            "fx3_ribbon_01",
            "fx3_ribbon_02",
            "fx3_ribbon_03",
            "fx3_ribbon_04",
            "fx3_ribbon_05",
            "fx3_ribbon_06",
            "fx3_ribbon_07",
            "fx3_ribbon_08",
            "fx3_ribbon_09",
            "fx3_ribbon_10",
            "fx3_ribbon_11",
        };

        /// <summary>Batch-3 victory confetti ribbons, 12 variants (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite Ribbon3(int index)
        {
            if (index < 0 || index >= Ribbon3Names.Length) return null;
            return Sprite(Ribbon3Names[index]);
        }

        private static readonly string[] Fog3Names =
        {
            "fx3_fog_00",
            "fx3_fog_01",
            "fx3_fog_02",
            "fx3_fog_03",
            "fx3_fog_04",
            "fx3_fog_05",
            "fx3_fog_06",
            "fx3_fog_07",
            "fx3_fog_08",
            "fx3_fog_09",
            "fx3_fog_10",
        };

        /// <summary>Batch-3 failure grey fog, 11 desaturated variants (0-10). Null out of range or when the file is missing.</summary>
        public static Sprite Fog3(int index)
        {
            if (index < 0 || index >= Fog3Names.Length) return null;
            return Sprite(Fog3Names[index]);
        }


        private static readonly string[] HuGlow4Names =
        {
            "fx4_hu_glow_00_gold",
            "fx4_hu_glow_01_silver",
            "fx4_hu_glow_02_pink",
            "fx4_hu_glow_03_violet",
            "fx4_hu_glow_04_emerald",
            "fx4_hu_glow_05_amber",
            "fx4_hu_glow_06_scarlet",
            "fx4_hu_glow_07_cyan",
            "fx4_hu_glow_08_peach",
            "fx4_hu_glow_09_mint",
            "fx4_hu_glow_10_ruby",
            "fx4_hu_glow_11_sapphire"
        };

        /// <summary>Batch-4 hu win glow, 12 new colour variants (gold, silver, pink, violet, emerald, amber, scarlet, cyan, peach, mint, ruby, sapphire) (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite HuGlow4(int index)
        {
            if (index < 0 || index >= HuGlow4Names.Length) return null;
            return Sprite(HuGlow4Names[index]);
        }

        private static readonly string[] GangImpact4Names =
        {
            "fx4_gang_impact_00",
            "fx4_gang_impact_01",
            "fx4_gang_impact_02",
            "fx4_gang_impact_03",
            "fx4_gang_impact_04",
            "fx4_gang_impact_05",
            "fx4_gang_impact_06",
            "fx4_gang_impact_07",
            "fx4_gang_impact_08",
            "fx4_gang_impact_09"
        };

        /// <summary>Batch-4 gang shockwave rings + shards, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite GangImpact4(int index)
        {
            if (index < 0 || index >= GangImpact4Names.Length) return null;
            return Sprite(GangImpact4Names[index]);
        }

        private static readonly string[] PengFlash4Names =
        {
            "fx4_peng_flash_00",
            "fx4_peng_flash_01",
            "fx4_peng_flash_02",
            "fx4_peng_flash_03",
            "fx4_peng_flash_04",
            "fx4_peng_flash_05",
            "fx4_peng_flash_06",
            "fx4_peng_flash_07",
            "fx4_peng_flash_08",
            "fx4_peng_flash_09"
        };

        /// <summary>Batch-4 peng star burst, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite PengFlash4(int index)
        {
            if (index < 0 || index >= PengFlash4Names.Length) return null;
            return Sprite(PengFlash4Names[index]);
        }

        private static readonly string[] CoinRain4Names =
        {
            "fx4_coin_rain_00",
            "fx4_coin_rain_01",
            "fx4_coin_rain_02",
            "fx4_coin_rain_03",
            "fx4_coin_rain_04",
            "fx4_coin_rain_05",
            "fx4_coin_rain_06",
            "fx4_coin_rain_07",
            "fx4_coin_rain_08",
            "fx4_coin_rain_09"
        };

        /// <summary>Batch-4 falling gold coins, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite CoinRain4(int index)
        {
            if (index < 0 || index >= CoinRain4Names.Length) return null;
            return Sprite(CoinRain4Names[index]);
        }

        private static readonly string[] Combo4Names =
        {
            "fx4_combo_00",
            "fx4_combo_01",
            "fx4_combo_02",
            "fx4_combo_03",
            "fx4_combo_04",
            "fx4_combo_05",
            "fx4_combo_06",
            "fx4_combo_07",
            "fx4_combo_08",
            "fx4_combo_09"
        };

        /// <summary>Batch-4 combo flame streaks, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Combo4(int index)
        {
            if (index < 0 || index >= Combo4Names.Length) return null;
            return Sprite(Combo4Names[index]);
        }

        private static readonly string[] Ribbon4Names =
        {
            "fx4_ribbon_00",
            "fx4_ribbon_01",
            "fx4_ribbon_02",
            "fx4_ribbon_03",
            "fx4_ribbon_04",
            "fx4_ribbon_05",
            "fx4_ribbon_06",
            "fx4_ribbon_07",
            "fx4_ribbon_08",
            "fx4_ribbon_09",
            "fx4_ribbon_10",
            "fx4_ribbon_11"
        };

        /// <summary>Batch-4 victory confetti ribbons, 12 variants (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite Ribbon4(int index)
        {
            if (index < 0 || index >= Ribbon4Names.Length) return null;
            return Sprite(Ribbon4Names[index]);
        }

        private static readonly string[] Fog4Names =
        {
            "fx4_fog_00",
            "fx4_fog_01",
            "fx4_fog_02",
            "fx4_fog_03",
            "fx4_fog_04",
            "fx4_fog_05",
            "fx4_fog_06",
            "fx4_fog_07",
            "fx4_fog_08",
            "fx4_fog_09",
            "fx4_fog_10"
        };

        /// <summary>Batch-4 failure grey fog, 11 desaturated variants (0-10). Null out of range or when the file is missing.</summary>
        public static Sprite Fog4(int index)
        {
            if (index < 0 || index >= Fog4Names.Length) return null;
            return Sprite(Fog4Names[index]);
        }

        private static readonly string[] HuGlow5Names =
        {
            "fx5_hu_glow_00_crimson",
            "fx5_hu_glow_01_teal",
            "fx5_hu_glow_02_lime",
            "fx5_hu_glow_03_magenta",
            "fx5_hu_glow_04_navy",
            "fx5_hu_glow_05_bronze",
            "fx5_hu_glow_06_white",
            "fx5_hu_glow_07_sky",
            "fx5_hu_glow_08_forest",
            "fx5_hu_glow_09_rose",
            "fx5_hu_glow_10_coral",
            "fx5_hu_glow_11_aqua"
        };

        /// <summary>Batch-5 hu win glow, 12 new colour variants (crimson, teal, lime, magenta, navy, bronze, white, sky, forest, rose, coral, aqua) (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite HuGlow5(int index)
        {
            if (index < 0 || index >= HuGlow5Names.Length) return null;
            return Sprite(HuGlow5Names[index]);
        }

        private static readonly string[] GangImpact5Names =
        {
            "fx5_gang_impact_00",
            "fx5_gang_impact_01",
            "fx5_gang_impact_02",
            "fx5_gang_impact_03",
            "fx5_gang_impact_04",
            "fx5_gang_impact_05",
            "fx5_gang_impact_06",
            "fx5_gang_impact_07",
            "fx5_gang_impact_08",
            "fx5_gang_impact_09"
        };

        /// <summary>Batch-5 gang shockwave rings + shards, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite GangImpact5(int index)
        {
            if (index < 0 || index >= GangImpact5Names.Length) return null;
            return Sprite(GangImpact5Names[index]);
        }

        private static readonly string[] PengFlash5Names =
        {
            "fx5_peng_flash_00",
            "fx5_peng_flash_01",
            "fx5_peng_flash_02",
            "fx5_peng_flash_03",
            "fx5_peng_flash_04",
            "fx5_peng_flash_05",
            "fx5_peng_flash_06",
            "fx5_peng_flash_07",
            "fx5_peng_flash_08",
            "fx5_peng_flash_09"
        };

        /// <summary>Batch-5 peng star burst, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite PengFlash5(int index)
        {
            if (index < 0 || index >= PengFlash5Names.Length) return null;
            return Sprite(PengFlash5Names[index]);
        }

        private static readonly string[] CoinRain5Names =
        {
            "fx5_coin_rain_00",
            "fx5_coin_rain_01",
            "fx5_coin_rain_02",
            "fx5_coin_rain_03",
            "fx5_coin_rain_04",
            "fx5_coin_rain_05",
            "fx5_coin_rain_06",
            "fx5_coin_rain_07",
            "fx5_coin_rain_08",
            "fx5_coin_rain_09"
        };

        /// <summary>Batch-5 falling gold coins, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite CoinRain5(int index)
        {
            if (index < 0 || index >= CoinRain5Names.Length) return null;
            return Sprite(CoinRain5Names[index]);
        }

        private static readonly string[] Combo5Names =
        {
            "fx5_combo_00",
            "fx5_combo_01",
            "fx5_combo_02",
            "fx5_combo_03",
            "fx5_combo_04",
            "fx5_combo_05",
            "fx5_combo_06",
            "fx5_combo_07",
            "fx5_combo_08",
            "fx5_combo_09"
        };

        /// <summary>Batch-5 combo flame streaks, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Combo5(int index)
        {
            if (index < 0 || index >= Combo5Names.Length) return null;
            return Sprite(Combo5Names[index]);
        }

        private static readonly string[] Ribbon5Names =
        {
            "fx5_ribbon_00",
            "fx5_ribbon_01",
            "fx5_ribbon_02",
            "fx5_ribbon_03",
            "fx5_ribbon_04",
            "fx5_ribbon_05",
            "fx5_ribbon_06",
            "fx5_ribbon_07",
            "fx5_ribbon_08",
            "fx5_ribbon_09",
            "fx5_ribbon_10",
            "fx5_ribbon_11"
        };

        /// <summary>Batch-5 victory confetti ribbons, 12 variants (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite Ribbon5(int index)
        {
            if (index < 0 || index >= Ribbon5Names.Length) return null;
            return Sprite(Ribbon5Names[index]);
        }

        private static readonly string[] Fog5Names =
        {
            "fx5_fog_00",
            "fx5_fog_01",
            "fx5_fog_02",
            "fx5_fog_03",
            "fx5_fog_04",
            "fx5_fog_05",
            "fx5_fog_06",
            "fx5_fog_07",
            "fx5_fog_08",
            "fx5_fog_09",
            "fx5_fog_10"
        };

        /// <summary>Batch-5 failure grey fog, 11 desaturated variants (0-10). Null out of range or when the file is missing.</summary>
        public static Sprite Fog5(int index)
        {
            if (index < 0 || index >= Fog5Names.Length) return null;
            return Sprite(Fog5Names[index]);
        }

        private static readonly string[] HuGlow6Names =
        {
            "fx6_hu_glow_00_gold",
            "fx6_hu_glow_01_silver",
            "fx6_hu_glow_02_emerald",
            "fx6_hu_glow_03_sapphire",
            "fx6_hu_glow_04_ruby",
            "fx6_hu_glow_05_amethyst",
            "fx6_hu_glow_06_amber",
            "fx6_hu_glow_07_jade",
            "fx6_hu_glow_08_topaz",
            "fx6_hu_glow_09_onyx",
            "fx6_hu_glow_10_pearl",
            "fx6_hu_glow_11_garnet"
        };

        /// <summary>Batch-6 hu win glow, 12 new colour variants (gold, silver, emerald, sapphire, ruby, amethyst, amber, jade, topaz, onyx, pearl, garnet) (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite HuGlow6(int index)
        {
            if (index < 0 || index >= HuGlow6Names.Length) return null;
            return Sprite(HuGlow6Names[index]);
        }

        private static readonly string[] GangImpact6Names =
        {
            "fx6_gang_impact_00",
            "fx6_gang_impact_01",
            "fx6_gang_impact_02",
            "fx6_gang_impact_03",
            "fx6_gang_impact_04",
            "fx6_gang_impact_05",
            "fx6_gang_impact_06",
            "fx6_gang_impact_07",
            "fx6_gang_impact_08",
            "fx6_gang_impact_09"
        };

        /// <summary>Batch-6 gang shockwave rings + shards, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite GangImpact6(int index)
        {
            if (index < 0 || index >= GangImpact6Names.Length) return null;
            return Sprite(GangImpact6Names[index]);
        }

        private static readonly string[] PengFlash6Names =
        {
            "fx6_peng_flash_00",
            "fx6_peng_flash_01",
            "fx6_peng_flash_02",
            "fx6_peng_flash_03",
            "fx6_peng_flash_04",
            "fx6_peng_flash_05",
            "fx6_peng_flash_06",
            "fx6_peng_flash_07",
            "fx6_peng_flash_08",
            "fx6_peng_flash_09"
        };

        /// <summary>Batch-6 peng star burst, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite PengFlash6(int index)
        {
            if (index < 0 || index >= PengFlash6Names.Length) return null;
            return Sprite(PengFlash6Names[index]);
        }

        private static readonly string[] CoinRain6Names =
        {
            "fx6_coin_rain_00",
            "fx6_coin_rain_01",
            "fx6_coin_rain_02",
            "fx6_coin_rain_03",
            "fx6_coin_rain_04",
            "fx6_coin_rain_05",
            "fx6_coin_rain_06",
            "fx6_coin_rain_07",
            "fx6_coin_rain_08",
            "fx6_coin_rain_09"
        };

        /// <summary>Batch-6 falling gold coins, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite CoinRain6(int index)
        {
            if (index < 0 || index >= CoinRain6Names.Length) return null;
            return Sprite(CoinRain6Names[index]);
        }

        private static readonly string[] Combo6Names =
        {
            "fx6_combo_00",
            "fx6_combo_01",
            "fx6_combo_02",
            "fx6_combo_03",
            "fx6_combo_04",
            "fx6_combo_05",
            "fx6_combo_06",
            "fx6_combo_07",
            "fx6_combo_08",
            "fx6_combo_09"
        };

        /// <summary>Batch-6 combo flame streaks, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Combo6(int index)
        {
            if (index < 0 || index >= Combo6Names.Length) return null;
            return Sprite(Combo6Names[index]);
        }

        private static readonly string[] Ribbon6Names =
        {
            "fx6_ribbon_00",
            "fx6_ribbon_01",
            "fx6_ribbon_02",
            "fx6_ribbon_03",
            "fx6_ribbon_04",
            "fx6_ribbon_05",
            "fx6_ribbon_06",
            "fx6_ribbon_07",
            "fx6_ribbon_08",
            "fx6_ribbon_09",
            "fx6_ribbon_10",
            "fx6_ribbon_11"
        };

        /// <summary>Batch-6 victory confetti ribbons, 12 variants (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite Ribbon6(int index)
        {
            if (index < 0 || index >= Ribbon6Names.Length) return null;
            return Sprite(Ribbon6Names[index]);
        }

        private static readonly string[] Fog6Names =
        {
            "fx6_fog_00",
            "fx6_fog_01",
            "fx6_fog_02",
            "fx6_fog_03",
            "fx6_fog_04",
            "fx6_fog_05",
            "fx6_fog_06",
            "fx6_fog_07",
            "fx6_fog_08",
            "fx6_fog_09",
            "fx6_fog_10"
        };

        /// <summary>Batch-6 failure grey fog, 11 desaturated variants (0-10). Null out of range or when the file is missing.</summary>
        public static Sprite Fog6(int index)
        {
            if (index < 0 || index >= Fog6Names.Length) return null;
            return Sprite(Fog6Names[index]);
        }

        private static readonly string[] HuGlow7Names =
        {
            "fx7_hu_glow_00_citrine",
            "fx7_hu_glow_01_aquamarine",
            "fx7_hu_glow_02_peridot",
            "fx7_hu_glow_03_tanzanite",
            "fx7_hu_glow_04_tourmaline",
            "fx7_hu_glow_05_opal",
            "fx7_hu_glow_06_zircon",
            "fx7_hu_glow_07_spinel",
            "fx7_hu_glow_08_beryl",
            "fx7_hu_glow_09_coral",
            "fx7_hu_glow_10_ivory",
            "fx7_hu_glow_11_obsidian"
        };

        /// <summary>Batch-7 hu win glow, 12 new colour variants (citrine, aquamarine, peridot, tanzanite, tourmaline, opal, zircon, spinel, beryl, coral, ivory, obsidian) (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite HuGlow7(int index)
        {
            if (index < 0 || index >= HuGlow7Names.Length) return null;
            return Sprite(HuGlow7Names[index]);
        }

        private static readonly string[] GangImpact7Names =
        {
            "fx7_gang_impact_00",
            "fx7_gang_impact_01",
            "fx7_gang_impact_02",
            "fx7_gang_impact_03",
            "fx7_gang_impact_04",
            "fx7_gang_impact_05",
            "fx7_gang_impact_06",
            "fx7_gang_impact_07",
            "fx7_gang_impact_08",
            "fx7_gang_impact_09"
        };

        /// <summary>Batch-7 gang shockwave rings + shards, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite GangImpact7(int index)
        {
            if (index < 0 || index >= GangImpact7Names.Length) return null;
            return Sprite(GangImpact7Names[index]);
        }

        private static readonly string[] PengFlash7Names =
        {
            "fx7_peng_flash_00",
            "fx7_peng_flash_01",
            "fx7_peng_flash_02",
            "fx7_peng_flash_03",
            "fx7_peng_flash_04",
            "fx7_peng_flash_05",
            "fx7_peng_flash_06",
            "fx7_peng_flash_07",
            "fx7_peng_flash_08",
            "fx7_peng_flash_09"
        };

        /// <summary>Batch-7 peng star burst, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite PengFlash7(int index)
        {
            if (index < 0 || index >= PengFlash7Names.Length) return null;
            return Sprite(PengFlash7Names[index]);
        }

        private static readonly string[] CoinRain7Names =
        {
            "fx7_coin_rain_00",
            "fx7_coin_rain_01",
            "fx7_coin_rain_02",
            "fx7_coin_rain_03",
            "fx7_coin_rain_04",
            "fx7_coin_rain_05",
            "fx7_coin_rain_06",
            "fx7_coin_rain_07",
            "fx7_coin_rain_08",
            "fx7_coin_rain_09"
        };

        /// <summary>Batch-7 falling gold coins, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite CoinRain7(int index)
        {
            if (index < 0 || index >= CoinRain7Names.Length) return null;
            return Sprite(CoinRain7Names[index]);
        }

        private static readonly string[] Combo7Names =
        {
            "fx7_combo_00",
            "fx7_combo_01",
            "fx7_combo_02",
            "fx7_combo_03",
            "fx7_combo_04",
            "fx7_combo_05",
            "fx7_combo_06",
            "fx7_combo_07",
            "fx7_combo_08",
            "fx7_combo_09"
        };

        /// <summary>Batch-7 combo flame streaks, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Combo7(int index)
        {
            if (index < 0 || index >= Combo7Names.Length) return null;
            return Sprite(Combo7Names[index]);
        }

        private static readonly string[] Ribbon7Names =
        {
            "fx7_ribbon_00",
            "fx7_ribbon_01",
            "fx7_ribbon_02",
            "fx7_ribbon_03",
            "fx7_ribbon_04",
            "fx7_ribbon_05",
            "fx7_ribbon_06",
            "fx7_ribbon_07",
            "fx7_ribbon_08",
            "fx7_ribbon_09",
            "fx7_ribbon_10",
            "fx7_ribbon_11"
        };

        /// <summary>Batch-7 victory confetti ribbons, 12 variants (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite Ribbon7(int index)
        {
            if (index < 0 || index >= Ribbon7Names.Length) return null;
            return Sprite(Ribbon7Names[index]);
        }

        private static readonly string[] Fog7Names =
        {
            "fx7_fog_00",
            "fx7_fog_01",
            "fx7_fog_02",
            "fx7_fog_03",
            "fx7_fog_04",
            "fx7_fog_05",
            "fx7_fog_06",
            "fx7_fog_07",
            "fx7_fog_08",
            "fx7_fog_09",
            "fx7_fog_10"
        };

        /// <summary>Batch-7 failure grey fog, 11 desaturated variants (0-10). Null out of range or when the file is missing.</summary>
        public static Sprite Fog7(int index)
        {
            if (index < 0 || index >= Fog7Names.Length) return null;
            return Sprite(Fog7Names[index]);
        }

        private static readonly string[] HuGlow8Names =
        {
            "fx8_hu_glow_00_garnet",
            "fx8_hu_glow_01_topaz",
            "fx8_hu_glow_02_jadeite",
            "fx8_hu_glow_03_amethyst",
            "fx8_hu_glow_04_moonstone",
            "fx8_hu_glow_05_lapis",
            "fx8_hu_glow_06_turquoise",
            "fx8_hu_glow_07_ruby",
            "fx8_hu_glow_08_sapphire",
            "fx8_hu_glow_09_emerald",
            "fx8_hu_glow_10_amber",
            "fx8_hu_glow_11_pearl"
        };

        /// <summary>Batch-8 hu win glow, 12 new colour variants (garnet, topaz, jadeite, amethyst, moonstone, lapis, turquoise, ruby, sapphire, emerald, amber, pearl) (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite HuGlow8(int index)
        {
            if (index < 0 || index >= HuGlow8Names.Length) return null;
            return Sprite(HuGlow8Names[index]);
        }

        private static readonly string[] GangImpact8Names =
        {
            "fx8_gang_impact_00",
            "fx8_gang_impact_01",
            "fx8_gang_impact_02",
            "fx8_gang_impact_03",
            "fx8_gang_impact_04",
            "fx8_gang_impact_05",
            "fx8_gang_impact_06",
            "fx8_gang_impact_07",
            "fx8_gang_impact_08",
            "fx8_gang_impact_09"
        };

        /// <summary>Batch-8 gang shockwave rings + shards, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite GangImpact8(int index)
        {
            if (index < 0 || index >= GangImpact8Names.Length) return null;
            return Sprite(GangImpact8Names[index]);
        }

        private static readonly string[] PengFlash8Names =
        {
            "fx8_peng_flash_00",
            "fx8_peng_flash_01",
            "fx8_peng_flash_02",
            "fx8_peng_flash_03",
            "fx8_peng_flash_04",
            "fx8_peng_flash_05",
            "fx8_peng_flash_06",
            "fx8_peng_flash_07",
            "fx8_peng_flash_08",
            "fx8_peng_flash_09"
        };

        /// <summary>Batch-8 peng star burst, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite PengFlash8(int index)
        {
            if (index < 0 || index >= PengFlash8Names.Length) return null;
            return Sprite(PengFlash8Names[index]);
        }

        private static readonly string[] CoinRain8Names =
        {
            "fx8_coin_rain_00",
            "fx8_coin_rain_01",
            "fx8_coin_rain_02",
            "fx8_coin_rain_03",
            "fx8_coin_rain_04",
            "fx8_coin_rain_05",
            "fx8_coin_rain_06",
            "fx8_coin_rain_07",
            "fx8_coin_rain_08",
            "fx8_coin_rain_09"
        };

        /// <summary>Batch-8 falling gold coins, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite CoinRain8(int index)
        {
            if (index < 0 || index >= CoinRain8Names.Length) return null;
            return Sprite(CoinRain8Names[index]);
        }

        private static readonly string[] Combo8Names =
        {
            "fx8_combo_00",
            "fx8_combo_01",
            "fx8_combo_02",
            "fx8_combo_03",
            "fx8_combo_04",
            "fx8_combo_05",
            "fx8_combo_06",
            "fx8_combo_07",
            "fx8_combo_08",
            "fx8_combo_09"
        };

        /// <summary>Batch-8 combo flame streaks, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Combo8(int index)
        {
            if (index < 0 || index >= Combo8Names.Length) return null;
            return Sprite(Combo8Names[index]);
        }

        private static readonly string[] Ribbon8Names =
        {
            "fx8_ribbon_00",
            "fx8_ribbon_01",
            "fx8_ribbon_02",
            "fx8_ribbon_03",
            "fx8_ribbon_04",
            "fx8_ribbon_05",
            "fx8_ribbon_06",
            "fx8_ribbon_07",
            "fx8_ribbon_08",
            "fx8_ribbon_09",
            "fx8_ribbon_10",
            "fx8_ribbon_11"
        };

        /// <summary>Batch-8 victory confetti ribbons, 12 variants (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite Ribbon8(int index)
        {
            if (index < 0 || index >= Ribbon8Names.Length) return null;
            return Sprite(Ribbon8Names[index]);
        }

        private static readonly string[] Fog8Names =
        {
            "fx8_fog_00",
            "fx8_fog_01",
            "fx8_fog_02",
            "fx8_fog_03",
            "fx8_fog_04",
            "fx8_fog_05",
            "fx8_fog_06",
            "fx8_fog_07",
            "fx8_fog_08",
            "fx8_fog_09",
            "fx8_fog_10"
        };

        /// <summary>Batch-8 failure grey fog, 11 desaturated variants (0-10). Null out of range or when the file is missing.</summary>
        public static Sprite Fog8(int index)
        {
            if (index < 0 || index >= Fog8Names.Length) return null;
            return Sprite(Fog8Names[index]);
        }

        private static readonly string[] HuGlow9Names =
        {
            "fx9_hu_glow_00_gold",
            "fx9_hu_glow_01_silver",
            "fx9_hu_glow_02_bronze",
            "fx9_hu_glow_03_copper",
            "fx9_hu_glow_04_champagne",
            "fx9_hu_glow_05_brass",
            "fx9_hu_glow_06_platinum",
            "fx9_hu_glow_07_pewter",
            "fx9_hu_glow_08_rosegold",
            "fx9_hu_glow_09_antiquegold",
            "fx9_hu_glow_10_gunmetal",
            "fx9_hu_glow_11_ink"
        };

        /// <summary>Batch-9 hu win glow, 12 new colour variants (gold, silver, bronze, copper, champagne, brass, platinum, pewter, rosegold, antiquegold, gunmetal, ink) (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite HuGlow9(int index)
        {
            if (index < 0 || index >= HuGlow9Names.Length) return null;
            return Sprite(HuGlow9Names[index]);
        }

        private static readonly string[] GangImpact9Names =
        {
            "fx9_gang_impact_00",
            "fx9_gang_impact_01",
            "fx9_gang_impact_02",
            "fx9_gang_impact_03",
            "fx9_gang_impact_04",
            "fx9_gang_impact_05",
            "fx9_gang_impact_06",
            "fx9_gang_impact_07",
            "fx9_gang_impact_08",
            "fx9_gang_impact_09"
        };

        /// <summary>Batch-9 gang shockwave rings + shards, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite GangImpact9(int index)
        {
            if (index < 0 || index >= GangImpact9Names.Length) return null;
            return Sprite(GangImpact9Names[index]);
        }

        private static readonly string[] PengFlash9Names =
        {
            "fx9_peng_flash_00",
            "fx9_peng_flash_01",
            "fx9_peng_flash_02",
            "fx9_peng_flash_03",
            "fx9_peng_flash_04",
            "fx9_peng_flash_05",
            "fx9_peng_flash_06",
            "fx9_peng_flash_07",
            "fx9_peng_flash_08",
            "fx9_peng_flash_09"
        };

        /// <summary>Batch-9 peng star burst, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite PengFlash9(int index)
        {
            if (index < 0 || index >= PengFlash9Names.Length) return null;
            return Sprite(PengFlash9Names[index]);
        }

        private static readonly string[] CoinRain9Names =
        {
            "fx9_coin_rain_00",
            "fx9_coin_rain_01",
            "fx9_coin_rain_02",
            "fx9_coin_rain_03",
            "fx9_coin_rain_04",
            "fx9_coin_rain_05",
            "fx9_coin_rain_06",
            "fx9_coin_rain_07",
            "fx9_coin_rain_08",
            "fx9_coin_rain_09"
        };

        /// <summary>Batch-9 falling gold coins, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite CoinRain9(int index)
        {
            if (index < 0 || index >= CoinRain9Names.Length) return null;
            return Sprite(CoinRain9Names[index]);
        }

        private static readonly string[] Combo9Names =
        {
            "fx9_combo_00",
            "fx9_combo_01",
            "fx9_combo_02",
            "fx9_combo_03",
            "fx9_combo_04",
            "fx9_combo_05",
            "fx9_combo_06",
            "fx9_combo_07",
            "fx9_combo_08",
            "fx9_combo_09"
        };

        /// <summary>Batch-9 combo flame streaks, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Combo9(int index)
        {
            if (index < 0 || index >= Combo9Names.Length) return null;
            return Sprite(Combo9Names[index]);
        }

        private static readonly string[] Ribbon9Names =
        {
            "fx9_ribbon_00",
            "fx9_ribbon_01",
            "fx9_ribbon_02",
            "fx9_ribbon_03",
            "fx9_ribbon_04",
            "fx9_ribbon_05",
            "fx9_ribbon_06",
            "fx9_ribbon_07",
            "fx9_ribbon_08",
            "fx9_ribbon_09",
            "fx9_ribbon_10",
            "fx9_ribbon_11"
        };

        /// <summary>Batch-9 victory confetti ribbons, 12 variants (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite Ribbon9(int index)
        {
            if (index < 0 || index >= Ribbon9Names.Length) return null;
            return Sprite(Ribbon9Names[index]);
        }

        private static readonly string[] Fog9Names =
        {
            "fx9_fog_00",
            "fx9_fog_01",
            "fx9_fog_02",
            "fx9_fog_03",
            "fx9_fog_04",
            "fx9_fog_05",
            "fx9_fog_06",
            "fx9_fog_07",
            "fx9_fog_08",
            "fx9_fog_09",
            "fx9_fog_10"
        };

        /// <summary>Batch-9 failure grey fog, 11 desaturated variants (0-10). Null out of range or when the file is missing.</summary>
        public static Sprite Fog9(int index)
        {
            if (index < 0 || index >= Fog9Names.Length) return null;
            return Sprite(Fog9Names[index]);
        }

        private static readonly string[] HuGlow10Names =
        {
            "fx10_hu_glow_00_amber",
            "fx10_hu_glow_01_jade",
            "fx10_hu_glow_02_sapphire",
            "fx10_hu_glow_03_ruby",
            "fx10_hu_glow_04_amethyst",
            "fx10_hu_glow_05_emerald",
            "fx10_hu_glow_06_topaz",
            "fx10_hu_glow_07_garnet",
            "fx10_hu_glow_08_moonstone",
            "fx10_hu_glow_09_sunstone",
            "fx10_hu_glow_10_fluorite",
            "fx10_hu_glow_11_hematite"
        };

        /// <summary>Batch-10 hu win glow, 12 new colour variants (amber, jade, sapphire, ruby, amethyst, emerald, topaz, garnet, moonstone, sunstone, fluorite, hematite) (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite HuGlow10(int index)
        {
            if (index < 0 || index >= HuGlow10Names.Length) return null;
            return Sprite(HuGlow10Names[index]);
        }

        private static readonly string[] GangImpact10Names =
        {
            "fx10_gang_impact_00",
            "fx10_gang_impact_01",
            "fx10_gang_impact_02",
            "fx10_gang_impact_03",
            "fx10_gang_impact_04",
            "fx10_gang_impact_05",
            "fx10_gang_impact_06",
            "fx10_gang_impact_07",
            "fx10_gang_impact_08",
            "fx10_gang_impact_09"
        };

        /// <summary>Batch-10 gang shockwave rings + shards, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite GangImpact10(int index)
        {
            if (index < 0 || index >= GangImpact10Names.Length) return null;
            return Sprite(GangImpact10Names[index]);
        }

        private static readonly string[] PengFlash10Names =
        {
            "fx10_peng_flash_00",
            "fx10_peng_flash_01",
            "fx10_peng_flash_02",
            "fx10_peng_flash_03",
            "fx10_peng_flash_04",
            "fx10_peng_flash_05",
            "fx10_peng_flash_06",
            "fx10_peng_flash_07",
            "fx10_peng_flash_08",
            "fx10_peng_flash_09"
        };

        /// <summary>Batch-10 peng star burst, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite PengFlash10(int index)
        {
            if (index < 0 || index >= PengFlash10Names.Length) return null;
            return Sprite(PengFlash10Names[index]);
        }

        private static readonly string[] CoinRain10Names =
        {
            "fx10_coin_rain_00",
            "fx10_coin_rain_01",
            "fx10_coin_rain_02",
            "fx10_coin_rain_03",
            "fx10_coin_rain_04",
            "fx10_coin_rain_05",
            "fx10_coin_rain_06",
            "fx10_coin_rain_07",
            "fx10_coin_rain_08",
            "fx10_coin_rain_09"
        };

        /// <summary>Batch-10 falling gold coins, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite CoinRain10(int index)
        {
            if (index < 0 || index >= CoinRain10Names.Length) return null;
            return Sprite(CoinRain10Names[index]);
        }

        private static readonly string[] Combo10Names =
        {
            "fx10_combo_00",
            "fx10_combo_01",
            "fx10_combo_02",
            "fx10_combo_03",
            "fx10_combo_04",
            "fx10_combo_05",
            "fx10_combo_06",
            "fx10_combo_07",
            "fx10_combo_08",
            "fx10_combo_09"
        };

        /// <summary>Batch-10 combo flame streaks, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Combo10(int index)
        {
            if (index < 0 || index >= Combo10Names.Length) return null;
            return Sprite(Combo10Names[index]);
        }

        private static readonly string[] Ribbon10Names =
        {
            "fx10_ribbon_00",
            "fx10_ribbon_01",
            "fx10_ribbon_02",
            "fx10_ribbon_03",
            "fx10_ribbon_04",
            "fx10_ribbon_05",
            "fx10_ribbon_06",
            "fx10_ribbon_07",
            "fx10_ribbon_08",
            "fx10_ribbon_09",
            "fx10_ribbon_10",
            "fx10_ribbon_11"
        };

        /// <summary>Batch-10 victory confetti ribbons, 12 variants (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite Ribbon10(int index)
        {
            if (index < 0 || index >= Ribbon10Names.Length) return null;
            return Sprite(Ribbon10Names[index]);
        }

        private static readonly string[] Fog10Names =
        {
            "fx10_fog_00",
            "fx10_fog_01",
            "fx10_fog_02",
            "fx10_fog_03",
            "fx10_fog_04",
            "fx10_fog_05",
            "fx10_fog_06",
            "fx10_fog_07",
            "fx10_fog_08",
            "fx10_fog_09",
            "fx10_fog_10"
        };

        /// <summary>Batch-10 failure grey fog, 11 desaturated variants (0-10). Null out of range or when the file is missing.</summary>
        public static Sprite Fog10(int index)
        {
            if (index < 0 || index >= Fog10Names.Length) return null;
            return Sprite(Fog10Names[index]);
        }

        private static readonly string[] HuGlow11Names =
        {
            "fx11_hu_glow_00_tianqing",
            "fx11_hu_glow_01_meiziqing",
            "fx11_hu_glow_02_fenqing",
            "fx11_hu_glow_03_douqing",
            "fx11_hu_glow_04_jihong",
            "fx11_hu_glow_05_jiaohuang",
            "fx11_hu_glow_06_yuebai",
            "fx11_hu_glow_07_qinghua",
            "fx11_hu_glow_08_mise",
            "fx11_hu_glow_09_tianbai",
            "fx11_hu_glow_10_zijin",
            "fx11_hu_glow_11_langyao"
        };

        /// <summary>Batch-11 hu win glow, 12 new colour variants (tianqing, meiziqing, fenqing, douqing, jihong, jiaohuang, yuebai, qinghua, mise, tianbai, zijin, langyao) (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite HuGlow11(int index)
        {
            if (index < 0 || index >= HuGlow11Names.Length) return null;
            return Sprite(HuGlow11Names[index]);
        }

        private static readonly string[] GangImpact11Names =
        {
            "fx11_gang_impact_00",
            "fx11_gang_impact_01",
            "fx11_gang_impact_02",
            "fx11_gang_impact_03",
            "fx11_gang_impact_04",
            "fx11_gang_impact_05",
            "fx11_gang_impact_06",
            "fx11_gang_impact_07",
            "fx11_gang_impact_08",
            "fx11_gang_impact_09"
        };

        /// <summary>Batch-11 gang shockwave rings + shards, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite GangImpact11(int index)
        {
            if (index < 0 || index >= GangImpact11Names.Length) return null;
            return Sprite(GangImpact11Names[index]);
        }

        private static readonly string[] PengFlash11Names =
        {
            "fx11_peng_flash_00",
            "fx11_peng_flash_01",
            "fx11_peng_flash_02",
            "fx11_peng_flash_03",
            "fx11_peng_flash_04",
            "fx11_peng_flash_05",
            "fx11_peng_flash_06",
            "fx11_peng_flash_07",
            "fx11_peng_flash_08",
            "fx11_peng_flash_09"
        };

        /// <summary>Batch-11 peng star burst, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite PengFlash11(int index)
        {
            if (index < 0 || index >= PengFlash11Names.Length) return null;
            return Sprite(PengFlash11Names[index]);
        }

        private static readonly string[] CoinRain11Names =
        {
            "fx11_coin_rain_00",
            "fx11_coin_rain_01",
            "fx11_coin_rain_02",
            "fx11_coin_rain_03",
            "fx11_coin_rain_04",
            "fx11_coin_rain_05",
            "fx11_coin_rain_06",
            "fx11_coin_rain_07",
            "fx11_coin_rain_08",
            "fx11_coin_rain_09"
        };

        /// <summary>Batch-11 falling gold coins, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite CoinRain11(int index)
        {
            if (index < 0 || index >= CoinRain11Names.Length) return null;
            return Sprite(CoinRain11Names[index]);
        }

        private static readonly string[] Combo11Names =
        {
            "fx11_combo_00",
            "fx11_combo_01",
            "fx11_combo_02",
            "fx11_combo_03",
            "fx11_combo_04",
            "fx11_combo_05",
            "fx11_combo_06",
            "fx11_combo_07",
            "fx11_combo_08",
            "fx11_combo_09"
        };

        /// <summary>Batch-11 combo flame streaks, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Combo11(int index)
        {
            if (index < 0 || index >= Combo11Names.Length) return null;
            return Sprite(Combo11Names[index]);
        }

        private static readonly string[] Ribbon11Names =
        {
            "fx11_ribbon_00",
            "fx11_ribbon_01",
            "fx11_ribbon_02",
            "fx11_ribbon_03",
            "fx11_ribbon_04",
            "fx11_ribbon_05",
            "fx11_ribbon_06",
            "fx11_ribbon_07",
            "fx11_ribbon_08",
            "fx11_ribbon_09",
            "fx11_ribbon_10",
            "fx11_ribbon_11"
        };

        /// <summary>Batch-11 victory confetti ribbons, 12 variants (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite Ribbon11(int index)
        {
            if (index < 0 || index >= Ribbon11Names.Length) return null;
            return Sprite(Ribbon11Names[index]);
        }

        private static readonly string[] Fog11Names =
        {
            "fx11_fog_00",
            "fx11_fog_01",
            "fx11_fog_02",
            "fx11_fog_03",
            "fx11_fog_04",
            "fx11_fog_05",
            "fx11_fog_06",
            "fx11_fog_07",
            "fx11_fog_08",
            "fx11_fog_09",
            "fx11_fog_10"
        };

        /// <summary>Batch-11 failure grey fog, 11 desaturated variants (0-10). Null out of range or when the file is missing.</summary>
        public static Sprite Fog11(int index)
        {
            if (index < 0 || index >= Fog11Names.Length) return null;
            return Sprite(Fog11Names[index]);
        }

        private static readonly string[] HuGlow12Names =
        {
            "fx12_hu_glow_00_azurite",
            "fx12_hu_glow_01_malachite",
            "fx12_hu_glow_02_cinnabar",
            "fx12_hu_glow_03_ochre",
            "fx12_hu_glow_04_gamboge",
            "fx12_hu_glow_05_clam",
            "fx12_hu_glow_06_indigo",
            "fx12_hu_glow_07_rouge",
            "fx12_hu_glow_08_coral",
            "fx12_hu_glow_09_mudgold",
            "fx12_hu_glow_10_silver",
            "fx12_hu_glow_11_ink"
        };

        /// <summary>Batch-12 hu win glow, 12 new colour variants (azurite, malachite, cinnabar, ochre, gamboge, clam, indigo, rouge, coral, mudgold, silver, ink) (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite HuGlow12(int index)
        {
            if (index < 0 || index >= HuGlow12Names.Length) return null;
            return Sprite(HuGlow12Names[index]);
        }

        private static readonly string[] GangImpact12Names =
        {
            "fx12_gang_impact_00",
            "fx12_gang_impact_01",
            "fx12_gang_impact_02",
            "fx12_gang_impact_03",
            "fx12_gang_impact_04",
            "fx12_gang_impact_05",
            "fx12_gang_impact_06",
            "fx12_gang_impact_07",
            "fx12_gang_impact_08",
            "fx12_gang_impact_09"
        };

        /// <summary>Batch-12 gang shockwave rings + shards, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite GangImpact12(int index)
        {
            if (index < 0 || index >= GangImpact12Names.Length) return null;
            return Sprite(GangImpact12Names[index]);
        }

        private static readonly string[] PengFlash12Names =
        {
            "fx12_peng_flash_00",
            "fx12_peng_flash_01",
            "fx12_peng_flash_02",
            "fx12_peng_flash_03",
            "fx12_peng_flash_04",
            "fx12_peng_flash_05",
            "fx12_peng_flash_06",
            "fx12_peng_flash_07",
            "fx12_peng_flash_08",
            "fx12_peng_flash_09"
        };

        /// <summary>Batch-12 peng star burst, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite PengFlash12(int index)
        {
            if (index < 0 || index >= PengFlash12Names.Length) return null;
            return Sprite(PengFlash12Names[index]);
        }

        private static readonly string[] CoinRain12Names =
        {
            "fx12_coin_rain_00",
            "fx12_coin_rain_01",
            "fx12_coin_rain_02",
            "fx12_coin_rain_03",
            "fx12_coin_rain_04",
            "fx12_coin_rain_05",
            "fx12_coin_rain_06",
            "fx12_coin_rain_07",
            "fx12_coin_rain_08",
            "fx12_coin_rain_09"
        };

        /// <summary>Batch-12 falling gold coins, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite CoinRain12(int index)
        {
            if (index < 0 || index >= CoinRain12Names.Length) return null;
            return Sprite(CoinRain12Names[index]);
        }

        private static readonly string[] Combo12Names =
        {
            "fx12_combo_00",
            "fx12_combo_01",
            "fx12_combo_02",
            "fx12_combo_03",
            "fx12_combo_04",
            "fx12_combo_05",
            "fx12_combo_06",
            "fx12_combo_07",
            "fx12_combo_08",
            "fx12_combo_09"
        };

        /// <summary>Batch-12 combo flame streaks, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Combo12(int index)
        {
            if (index < 0 || index >= Combo12Names.Length) return null;
            return Sprite(Combo12Names[index]);
        }

        private static readonly string[] Ribbon12Names =
        {
            "fx12_ribbon_00",
            "fx12_ribbon_01",
            "fx12_ribbon_02",
            "fx12_ribbon_03",
            "fx12_ribbon_04",
            "fx12_ribbon_05",
            "fx12_ribbon_06",
            "fx12_ribbon_07",
            "fx12_ribbon_08",
            "fx12_ribbon_09",
            "fx12_ribbon_10",
            "fx12_ribbon_11"
        };

        /// <summary>Batch-12 victory confetti ribbons, 12 variants (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite Ribbon12(int index)
        {
            if (index < 0 || index >= Ribbon12Names.Length) return null;
            return Sprite(Ribbon12Names[index]);
        }

        private static readonly string[] Fog12Names =
        {
            "fx12_fog_00",
            "fx12_fog_01",
            "fx12_fog_02",
            "fx12_fog_03",
            "fx12_fog_04",
            "fx12_fog_05",
            "fx12_fog_06",
            "fx12_fog_07",
            "fx12_fog_08",
            "fx12_fog_09",
            "fx12_fog_10"
        };

        /// <summary>Batch-12 failure grey fog, 11 desaturated variants (0-10). Null out of range or when the file is missing.</summary>
        public static Sprite Fog12(int index)
        {
            if (index < 0 || index >= Fog12Names.Length) return null;
            return Sprite(Fog12Names[index]);
        }

        private static readonly string[] HuGlow13Names =
        {
            "fx13_hu_glow_00_peach",
            "fx13_hu_glow_01_apricot",
            "fx13_hu_glow_02_grape",
            "fx13_hu_glow_03_greenplum",
            "fx13_hu_glow_04_persimmon",
            "fx13_hu_glow_05_jujube",
            "fx13_hu_glow_06_lemon",
            "fx13_hu_glow_07_melon",
            "fx13_hu_glow_08_bayberry",
            "fx13_hu_glow_09_loquat",
            "fx13_hu_glow_10_strawberry",
            "fx13_hu_glow_11_kiwi"
        };

        /// <summary>Batch-13 hu win glow, 12 new colour variants (peach, apricot, grape, greenplum, persimmon, jujube, lemon, melon, bayberry, loquat, strawberry, kiwi) (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite HuGlow13(int index)
        {
            if (index < 0 || index >= HuGlow13Names.Length) return null;
            return Sprite(HuGlow13Names[index]);
        }

        private static readonly string[] GangImpact13Names =
        {
            "fx13_gang_impact_00",
            "fx13_gang_impact_01",
            "fx13_gang_impact_02",
            "fx13_gang_impact_03",
            "fx13_gang_impact_04",
            "fx13_gang_impact_05",
            "fx13_gang_impact_06",
            "fx13_gang_impact_07",
            "fx13_gang_impact_08",
            "fx13_gang_impact_09"
        };

        /// <summary>Batch-13 gang shockwave rings + shards, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite GangImpact13(int index)
        {
            if (index < 0 || index >= GangImpact13Names.Length) return null;
            return Sprite(GangImpact13Names[index]);
        }

        private static readonly string[] PengFlash13Names =
        {
            "fx13_peng_flash_00",
            "fx13_peng_flash_01",
            "fx13_peng_flash_02",
            "fx13_peng_flash_03",
            "fx13_peng_flash_04",
            "fx13_peng_flash_05",
            "fx13_peng_flash_06",
            "fx13_peng_flash_07",
            "fx13_peng_flash_08",
            "fx13_peng_flash_09"
        };

        /// <summary>Batch-13 peng star burst, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite PengFlash13(int index)
        {
            if (index < 0 || index >= PengFlash13Names.Length) return null;
            return Sprite(PengFlash13Names[index]);
        }

        private static readonly string[] CoinRain13Names =
        {
            "fx13_coin_rain_00",
            "fx13_coin_rain_01",
            "fx13_coin_rain_02",
            "fx13_coin_rain_03",
            "fx13_coin_rain_04",
            "fx13_coin_rain_05",
            "fx13_coin_rain_06",
            "fx13_coin_rain_07",
            "fx13_coin_rain_08",
            "fx13_coin_rain_09"
        };

        /// <summary>Batch-13 falling gold coins, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite CoinRain13(int index)
        {
            if (index < 0 || index >= CoinRain13Names.Length) return null;
            return Sprite(CoinRain13Names[index]);
        }

        private static readonly string[] Combo13Names =
        {
            "fx13_combo_00",
            "fx13_combo_01",
            "fx13_combo_02",
            "fx13_combo_03",
            "fx13_combo_04",
            "fx13_combo_05",
            "fx13_combo_06",
            "fx13_combo_07",
            "fx13_combo_08",
            "fx13_combo_09"
        };

        /// <summary>Batch-13 combo flame streaks, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Combo13(int index)
        {
            if (index < 0 || index >= Combo13Names.Length) return null;
            return Sprite(Combo13Names[index]);
        }

        private static readonly string[] Ribbon13Names =
        {
            "fx13_ribbon_00",
            "fx13_ribbon_01",
            "fx13_ribbon_02",
            "fx13_ribbon_03",
            "fx13_ribbon_04",
            "fx13_ribbon_05",
            "fx13_ribbon_06",
            "fx13_ribbon_07",
            "fx13_ribbon_08",
            "fx13_ribbon_09",
            "fx13_ribbon_10",
            "fx13_ribbon_11"
        };

        /// <summary>Batch-13 victory confetti ribbons, 12 variants (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite Ribbon13(int index)
        {
            if (index < 0 || index >= Ribbon13Names.Length) return null;
            return Sprite(Ribbon13Names[index]);
        }

        private static readonly string[] Fog13Names =
        {
            "fx13_fog_00",
            "fx13_fog_01",
            "fx13_fog_02",
            "fx13_fog_03",
            "fx13_fog_04",
            "fx13_fog_05",
            "fx13_fog_06",
            "fx13_fog_07",
            "fx13_fog_08",
            "fx13_fog_09",
            "fx13_fog_10"
        };

        /// <summary>Batch-13 failure grey fog, 11 desaturated variants (0-10). Null out of range or when the file is missing.</summary>
        public static Sprite Fog13(int index)
        {
            if (index < 0 || index >= Fog13Names.Length) return null;
            return Sprite(Fog13Names[index]);
        }

        private static readonly string[] HuGlow14Names =
        {
            "fx14_hu_glow_00_champagne",
            "fx14_hu_glow_01_rosegold",
            "fx14_hu_glow_02_platinum",
            "fx14_hu_glow_03_bronze",
            "fx14_hu_glow_04_ironblue",
            "fx14_hu_glow_05_inkgreen",
            "fx14_hu_glow_06_goldlacquer",
            "fx14_hu_glow_07_roselacquer",
            "fx14_hu_glow_08_silverlacquer",
            "fx14_hu_glow_09_copperlacquer",
            "fx14_hu_glow_10_steellacquer",
            "fx14_hu_glow_11_jadelacquer"
        };

        /// <summary>Batch-14 hu win glow, 12 new colour variants (champagne, rosegold, platinum, bronze, ironblue, inkgreen, goldlacquer, roselacquer, silverlacquer, copperlacquer, steellacquer, jadelacquer) (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite HuGlow14(int index)
        {
            if (index < 0 || index >= HuGlow14Names.Length) return null;
            return Sprite(HuGlow14Names[index]);
        }

        private static readonly string[] GangImpact14Names =
        {
            "fx14_gang_impact_00",
            "fx14_gang_impact_01",
            "fx14_gang_impact_02",
            "fx14_gang_impact_03",
            "fx14_gang_impact_04",
            "fx14_gang_impact_05",
            "fx14_gang_impact_06",
            "fx14_gang_impact_07",
            "fx14_gang_impact_08",
            "fx14_gang_impact_09"
        };

        /// <summary>Batch-14 gang shockwave rings + shards, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite GangImpact14(int index)
        {
            if (index < 0 || index >= GangImpact14Names.Length) return null;
            return Sprite(GangImpact14Names[index]);
        }

        private static readonly string[] PengFlash14Names =
        {
            "fx14_peng_flash_00",
            "fx14_peng_flash_01",
            "fx14_peng_flash_02",
            "fx14_peng_flash_03",
            "fx14_peng_flash_04",
            "fx14_peng_flash_05",
            "fx14_peng_flash_06",
            "fx14_peng_flash_07",
            "fx14_peng_flash_08",
            "fx14_peng_flash_09"
        };

        /// <summary>Batch-14 peng star burst, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite PengFlash14(int index)
        {
            if (index < 0 || index >= PengFlash14Names.Length) return null;
            return Sprite(PengFlash14Names[index]);
        }

        private static readonly string[] CoinRain14Names =
        {
            "fx14_coin_rain_00",
            "fx14_coin_rain_01",
            "fx14_coin_rain_02",
            "fx14_coin_rain_03",
            "fx14_coin_rain_04",
            "fx14_coin_rain_05",
            "fx14_coin_rain_06",
            "fx14_coin_rain_07",
            "fx14_coin_rain_08",
            "fx14_coin_rain_09"
        };

        /// <summary>Batch-14 falling gold coins, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite CoinRain14(int index)
        {
            if (index < 0 || index >= CoinRain14Names.Length) return null;
            return Sprite(CoinRain14Names[index]);
        }

        private static readonly string[] Combo14Names =
        {
            "fx14_combo_00",
            "fx14_combo_01",
            "fx14_combo_02",
            "fx14_combo_03",
            "fx14_combo_04",
            "fx14_combo_05",
            "fx14_combo_06",
            "fx14_combo_07",
            "fx14_combo_08",
            "fx14_combo_09"
        };

        /// <summary>Batch-14 combo flame streaks, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Combo14(int index)
        {
            if (index < 0 || index >= Combo14Names.Length) return null;
            return Sprite(Combo14Names[index]);
        }

        private static readonly string[] Ribbon14Names =
        {
            "fx14_ribbon_00",
            "fx14_ribbon_01",
            "fx14_ribbon_02",
            "fx14_ribbon_03",
            "fx14_ribbon_04",
            "fx14_ribbon_05",
            "fx14_ribbon_06",
            "fx14_ribbon_07",
            "fx14_ribbon_08",
            "fx14_ribbon_09",
            "fx14_ribbon_10",
            "fx14_ribbon_11"
        };

        /// <summary>Batch-14 victory confetti ribbons, 12 variants (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite Ribbon14(int index)
        {
            if (index < 0 || index >= Ribbon14Names.Length) return null;
            return Sprite(Ribbon14Names[index]);
        }

        private static readonly string[] Fog14Names =
        {
            "fx14_fog_00",
            "fx14_fog_01",
            "fx14_fog_02",
            "fx14_fog_03",
            "fx14_fog_04",
            "fx14_fog_05",
            "fx14_fog_06",
            "fx14_fog_07",
            "fx14_fog_08",
            "fx14_fog_09",
            "fx14_fog_10"
        };

        /// <summary>Batch-14 failure grey fog, 11 desaturated variants (0-10). Null out of range or when the file is missing.</summary>
        public static Sprite Fog14(int index)
        {
            if (index < 0 || index >= Fog14Names.Length) return null;
            return Sprite(Fog14Names[index]);
        }

        private static readonly string[] HuGlow15Names =
        {
            "fx15_hu_glow_00_midnight",
            "fx15_hu_glow_01_aurora",
            "fx15_hu_glow_02_nebula",
            "fx15_hu_glow_03_comet",
            "fx15_hu_glow_04_meteor",
            "fx15_hu_glow_05_moonlight",
            "fx15_hu_glow_06_polaris",
            "fx15_hu_glow_07_twilight",
            "fx15_hu_glow_08_deepsea",
            "fx15_hu_glow_09_stardust",
            "fx15_hu_glow_10_frost",
            "fx15_hu_glow_11_opal"
        };

        /// <summary>Batch-15 hu win glow, 12 new colour variants (midnight, aurora, nebula, comet, meteor, moonlight, polaris, twilight, deepsea, stardust, frost, opal) (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite HuGlow15(int index)
        {
            if (index < 0 || index >= HuGlow15Names.Length) return null;
            return Sprite(HuGlow15Names[index]);
        }

        private static readonly string[] GangImpact15Names =
        {
            "fx15_gang_impact_00",
            "fx15_gang_impact_01",
            "fx15_gang_impact_02",
            "fx15_gang_impact_03",
            "fx15_gang_impact_04",
            "fx15_gang_impact_05",
            "fx15_gang_impact_06",
            "fx15_gang_impact_07",
            "fx15_gang_impact_08",
            "fx15_gang_impact_09"
        };

        /// <summary>Batch-15 gang shockwave rings + shards, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite GangImpact15(int index)
        {
            if (index < 0 || index >= GangImpact15Names.Length) return null;
            return Sprite(GangImpact15Names[index]);
        }

        private static readonly string[] PengFlash15Names =
        {
            "fx15_peng_flash_00",
            "fx15_peng_flash_01",
            "fx15_peng_flash_02",
            "fx15_peng_flash_03",
            "fx15_peng_flash_04",
            "fx15_peng_flash_05",
            "fx15_peng_flash_06",
            "fx15_peng_flash_07",
            "fx15_peng_flash_08",
            "fx15_peng_flash_09"
        };

        /// <summary>Batch-15 peng star burst, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite PengFlash15(int index)
        {
            if (index < 0 || index >= PengFlash15Names.Length) return null;
            return Sprite(PengFlash15Names[index]);
        }

        private static readonly string[] CoinRain15Names =
        {
            "fx15_coin_rain_00",
            "fx15_coin_rain_01",
            "fx15_coin_rain_02",
            "fx15_coin_rain_03",
            "fx15_coin_rain_04",
            "fx15_coin_rain_05",
            "fx15_coin_rain_06",
            "fx15_coin_rain_07",
            "fx15_coin_rain_08",
            "fx15_coin_rain_09"
        };

        /// <summary>Batch-15 falling gold coins, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite CoinRain15(int index)
        {
            if (index < 0 || index >= CoinRain15Names.Length) return null;
            return Sprite(CoinRain15Names[index]);
        }

        private static readonly string[] Combo15Names =
        {
            "fx15_combo_00",
            "fx15_combo_01",
            "fx15_combo_02",
            "fx15_combo_03",
            "fx15_combo_04",
            "fx15_combo_05",
            "fx15_combo_06",
            "fx15_combo_07",
            "fx15_combo_08",
            "fx15_combo_09"
        };

        /// <summary>Batch-15 combo flame streaks, 10 variants (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Combo15(int index)
        {
            if (index < 0 || index >= Combo15Names.Length) return null;
            return Sprite(Combo15Names[index]);
        }

        private static readonly string[] Ribbon15Names =
        {
            "fx15_ribbon_00",
            "fx15_ribbon_01",
            "fx15_ribbon_02",
            "fx15_ribbon_03",
            "fx15_ribbon_04",
            "fx15_ribbon_05",
            "fx15_ribbon_06",
            "fx15_ribbon_07",
            "fx15_ribbon_08",
            "fx15_ribbon_09",
            "fx15_ribbon_10",
            "fx15_ribbon_11"
        };

        /// <summary>Batch-15 victory confetti ribbons, 12 variants (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite Ribbon15(int index)
        {
            if (index < 0 || index >= Ribbon15Names.Length) return null;
            return Sprite(Ribbon15Names[index]);
        }

        private static readonly string[] Fog15Names =
        {
            "fx15_fog_00",
            "fx15_fog_01",
            "fx15_fog_02",
            "fx15_fog_03",
            "fx15_fog_04",
            "fx15_fog_05",
            "fx15_fog_06",
            "fx15_fog_07",
            "fx15_fog_08",
            "fx15_fog_09",
            "fx15_fog_10"
        };

        /// <summary>Batch-15 failure grey fog, 11 desaturated variants (0-10). Null out of range or when the file is missing.</summary>
        public static Sprite Fog15(int index)
        {
            if (index < 0 || index >= Fog15Names.Length) return null;
            return Sprite(Fog15Names[index]);
        }

        private static Sprite Sprite(string name)
        {
            return Resources.Load<Sprite>(Root + name);
        }
    }
}
