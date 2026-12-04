using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own effect textures, generated procedurally by
    /// hidden_files/gen_effects.py (fixed seed 20261205). No original
    /// assets are used. 60 RGBA 512x512 glow textures: hu glow, gang
    /// impact, peng flash, coin rain, combo streaks, halos, particles.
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

        private static Sprite Sprite(string name)
        {
            return Resources.Load<Sprite>(Root + name);
        }
    }
}
