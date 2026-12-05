using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own effect textures, generated procedurally by
    /// hidden_files/gen_effects.py (batch 1, fixed seed 20261205) and
    /// gen_effects2.py (batch 2, same seed). No original
    /// assets are used. 60 + 60 RGBA 512x512 glow textures: hu glow, gang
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

        private static Sprite Sprite(string name)
        {
            return Resources.Load<Sprite>(Root + name);
        }
    }
}
