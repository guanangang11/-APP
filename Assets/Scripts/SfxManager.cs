using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Second-generation sound effects: the 329 short OGGs under
    /// Resources/Audio/Sfx (gen_sfx.py batch 1 + gen_sfx2.py batch 2
    /// + gen_sfx3.py batch 3 + gen_sfx4.py batch 4 + gen_sfx5.py
    /// batch 5 + gen_sfx6.py batch 6 + gen_sfx7.py batch 7
    /// + gen_sfx8.py batch 8 + gen_sfx9.py batch 9 + gen_sfx10.py
    /// batch 10 + gen_sfx11.py batch 11, all procedurally
    /// synthesized, no original audio copied). Every one of the 329
    /// files on disk has exactly one Play method below.
    /// Static API, in the same style as AudioManager: one static method
    /// per clip, Resources.Load + AudioSource.PlayOneShot, gated by the
    /// cy_sfx switch (default on when the key does not exist).
    /// Ambience (sfx_amb_*) also gets a looping API: PlayAmbience /
    /// StopAmbience run on a dedicated AudioSource, so a looping
    /// ambience never cuts off one-shot effects.
    /// Every clip load has a null fallback: a missing file is silent,
    /// never an exception, so audio can never break the build.</summary>
    public static class SfxManager
    {
        public const string SfxKey = "cy_sfx";

        private const string SfxPath = "Audio/Sfx/";
        private const string AmbPrefix = "sfx_amb_";
        private const float AmbienceVolume = 0.35f;

        private static GameObject _host;
        private static AudioSource _sfx;
        private static AudioSource _amb;
        private static AudioListener _ownListener;
        private static bool _quitting;
        private static string _ambienceName;

        public static bool SfxEnabled => PlayerPrefs.GetInt(SfxKey, 1) == 1;

        /// <summary>File name of the ambience currently looping, or null.</summary>
        public static string CurrentAmbience => _ambienceName;

        public static bool IsAmbiencePlaying => _amb != null && _amb.isPlaying;

        private static void EnsureSources()
        {
            if (_host != null) return;
            _host = new GameObject("SfxManager");
            _host.AddComponent<Hook>();
            Object.DontDestroyOnLoad(_host);
            _sfx = _host.AddComponent<AudioSource>();
            _sfx.playOnAwake = false;
            _amb = _host.AddComponent<AudioSource>();
            _amb.playOnAwake = false;
            _amb.loop = true;
            if (Object.FindObjectOfType<AudioListener>() == null)
                _ownListener = _host.AddComponent<AudioListener>();
        }

        private static AudioClip LoadClip(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return null;
            return Resources.Load<AudioClip>(SfxPath + fileName);
        }

        private static void Play(string fileName)
        {
            if (!SfxEnabled || _quitting) return;
            EnsureSources();
            if (_sfx == null) return;
            var clip = LoadClip(fileName);
            if (clip == null) return; // missing clip: stay silent
            _sfx.PlayOneShot(clip, 1f);
        }

        // ---- batch 1: table / game effects (gen_sfx.py, 30) ----
        public static void PlayDrawTile() => Play("sfx_draw_tile");
        public static void PlayDiscardTile() => Play("sfx_discard_tile");
        public static void PlayTileClick() => Play("sfx_tile_click");
        public static void PlayTileSlide() => Play("sfx_tile_slide");
        public static void PlayPeng() => Play("sfx_peng");
        public static void PlayGang() => Play("sfx_gang");
        public static void PlayHu() => Play("sfx_hu");
        public static void PlayZimo() => Play("sfx_zimo");
        public static void PlayChi() => Play("sfx_chi");
        public static void PlayWin() => Play("sfx_win");
        public static void PlayLose() => Play("sfx_lose");
        public static void PlayDraw() => Play("sfx_draw");
        public static void PlayBigWin() => Play("sfx_bigwin");
        public static void PlayCombo() => Play("sfx_combo");
        public static void PlayCoin() => Play("sfx_coin");
        public static void PlayCoinsMany() => Play("sfx_coins_many");
        public static void PlayDiamond() => Play("sfx_diamond");
        public static void PlayChest() => Play("sfx_chest");
        public static void PlayOpen() => Play("sfx_open");
        public static void PlayClose() => Play("sfx_close");
        public static void PlaySuccess() => Play("sfx_success");
        public static void PlayError() => Play("sfx_error");
        public static void PlayNotify() => Play("sfx_notify");
        public static void PlayCountdown() => Play("sfx_countdown");
        public static void PlayTurn() => Play("sfx_turn");
        public static void PlayChat() => Play("sfx_chat");
        public static void PlayEmote() => Play("sfx_emote");
        public static void PlayLevelUp() => Play("sfx_levelup");
        public static void PlayTask() => Play("sfx_task");
        public static void PlayShuffle() => Play("sfx_shuffle");

        // ---- batch 2: ambience, one-shot versions (gen_sfx2.py, 10) ----
        // For looping ambience use PlayAmbience / StopAmbience below.
        public static void PlayAmbWind() => Play("sfx_amb_wind");
        public static void PlayAmbRain() => Play("sfx_amb_rain");
        public static void PlayAmbBirds() => Play("sfx_amb_birds");
        public static void PlayAmbCrowd() => Play("sfx_amb_crowd");
        public static void PlayAmbTeahouse() => Play("sfx_amb_teahouse");
        public static void PlayAmbNight() => Play("sfx_amb_night");
        public static void PlayAmbMorning() => Play("sfx_amb_morning");
        public static void PlayAmbFestival() => Play("sfx_amb_festival");
        public static void PlayAmbRiver() => Play("sfx_amb_river");
        public static void PlayAmbForest() => Play("sfx_amb_forest");

        // ---- batch 2: UI sounds (gen_sfx2.py, 10) ----
        public static void PlayUiSwipe() => Play("sfx_ui_swipe");
        public static void PlayUiTap() => Play("sfx_ui_tap");
        public static void PlayUiPop() => Play("sfx_ui_pop");
        public static void PlayUiSlide() => Play("sfx_ui_slide");
        public static void PlayUiFlip() => Play("sfx_ui_flip");
        public static void PlayUiSpin() => Play("sfx_ui_spin");
        public static void PlayUiTick() => Play("sfx_ui_tick");
        public static void PlayUiDing() => Play("sfx_ui_ding");
        public static void PlayUiWhoosh() => Play("sfx_ui_whoosh");
        public static void PlayUiMagic() => Play("sfx_ui_magic");

        // ---- batch 2: game sounds (gen_sfx2.py, 10) ----
        public static void PlayGameStart() => Play("sfx_game_start");
        public static void PlayGameShuffle2() => Play("sfx_game_shuffle2");
        public static void PlayGameDeal() => Play("sfx_game_deal");
        public static void PlayGameTimer() => Play("sfx_game_timer");
        public static void PlayGameWarning() => Play("sfx_game_warning");
        public static void PlayGameApplause() => Play("sfx_game_applause");
        public static void PlayGameFanfare() => Play("sfx_game_fanfare");
        public static void PlayGameCheer() => Play("sfx_game_cheer");
        public static void PlayGameSigh() => Play("sfx_game_sigh");
        public static void PlayGameLaugh() => Play("sfx_game_laugh");

        // ---- batch 3: table feedback (gen_sfx3.py, 12) ----
        public static void PlayTileFlip() => Play("sfx_tile_flip");
        public static void PlayTileStack() => Play("sfx_tile_stack");
        public static void PlayTileKnock() => Play("sfx_tile_knock");
        public static void PlayDice() => Play("sfx_dice");
        public static void PlayChipStack() => Play("sfx_chip_stack");
        public static void PlayDealFast() => Play("sfx_deal_fast");
        public static void PlayWinStreak() => Play("sfx_win_streak");
        public static void PlayLoseStreak() => Play("sfx_lose_streak");
        public static void PlayJackpot() => Play("sfx_jackpot");
        public static void PlayAlmost() => Play("sfx_almost");
        public static void PlayTimeout() => Play("sfx_timeout");
        public static void PlayReady() => Play("sfx_ready");

        // ---- batch 3: instruments & celebration (gen_sfx3.py, 10) ----
        public static void PlayGong() => Play("sfx_gong");
        public static void PlayDrum() => Play("sfx_drum");
        public static void PlayBell2() => Play("sfx_bell2");
        public static void PlayChime2() => Play("sfx_chime2");
        public static void PlayFlute() => Play("sfx_flute");
        public static void PlayPipa() => Play("sfx_pipa");
        public static void PlayGuqin() => Play("sfx_guqin");
        public static void PlayErhu() => Play("sfx_erhu");
        public static void PlayFirework() => Play("sfx_firework");
        public static void PlayWater() => Play("sfx_water");

        // ---- batch 3: UI sounds (gen_sfx3.py, 8) ----
        public static void PlayUiToggle() => Play("sfx_ui_toggle");
        public static void PlayUiPage() => Play("sfx_ui_page");
        public static void PlayUiCoinClick() => Play("sfx_ui_coin_click");
        public static void PlayUiGem() => Play("sfx_ui_gem");
        public static void PlayUiStamp() => Play("sfx_ui_stamp");
        public static void PlayUiScroll() => Play("sfx_ui_scroll");
        public static void PlayUiUnlock() => Play("sfx_ui_unlock");
        public static void PlayUiGift() => Play("sfx_ui_gift");

        // ---- batch 4: table extras (gen_sfx4.py, 9 new) ----
        // sfx_tile_slide needs no new method: PlayTileSlide (batch 1)
        // already plays it.
        public static void PlayTileSnap() => Play("sfx_tile_snap");
        public static void PlayWallBuild() => Play("sfx_wall_build");
        public static void PlayDealerButton() => Play("sfx_dealer_button");
        public static void PlayCompass() => Play("sfx_compass");
        public static void PlayTimerTick() => Play("sfx_timer_tick");
        public static void PlayWinBig() => Play("sfx_win_big");
        public static void PlayWinSmall() => Play("sfx_win_small");
        public static void PlayLoseSoft() => Play("sfx_lose_soft");
        public static void PlayDrawGame() => Play("sfx_draw_game");

        // ---- batch 4: instruments (gen_sfx4.py, 10) ----
        public static void PlayXiao() => Play("sfx_xiao");
        public static void PlayYangqin() => Play("sfx_yangqin");
        public static void PlayZhong() => Play("sfx_zhong");
        public static void PlayGuzheng2() => Play("sfx_guzheng2");
        public static void PlaySuona() => Play("sfx_suona");
        public static void PlayHulusi() => Play("sfx_hulusi");
        public static void PlayDizi2() => Play("sfx_dizi2");
        public static void PlaySheng() => Play("sfx_sheng");
        public static void PlayBanzi() => Play("sfx_banzi");
        public static void PlayMuyu() => Play("sfx_muyu");

        // ---- batch 4: UI sounds (gen_sfx4.py, 10) ----
        public static void PlayPopupOpen() => Play("sfx_popup_open");
        public static void PlayPopupClose() => Play("sfx_popup_close");
        public static void PlayTabSwitch() => Play("sfx_tab_switch");
        public static void PlayRewardFanfare() => Play("sfx_reward_fanfare");
        // Three different level-up clips, three different methods:
        // PlayLevelUp (batch 1) = sfx_levelup, PlayLevelUp4 (batch 4)
        // = sfx_level_up, PlayLevelup2 (batch 6) = sfx_levelup2.
        public static void PlayLevelUp4() => Play("sfx_level_up");
        public static void PlayAchievement() => Play("sfx_achievement");
        public static void PlayDailyBonus() => Play("sfx_daily_bonus");
        public static void PlayMailNew() => Play("sfx_mail_new");
        public static void PlayFriendAdd() => Play("sfx_friend_add");
        public static void PlaySettingsSave() => Play("sfx_settings_save");

        // ---- batch 5: seasons & weather, one-shot versions ----
        // (gen_sfx5.py, 10; short accents, not seamless loops)
        public static void PlaySpringRain() => Play("sfx_spring_rain");
        public static void PlaySummerCicada() => Play("sfx_summer_cicada");
        public static void PlayAutumnLeaves() => Play("sfx_autumn_leaves");
        public static void PlayWinterWind() => Play("sfx_winter_wind");
        public static void PlayThunderSoft() => Play("sfx_thunder_soft");
        public static void PlayStream() => Play("sfx_stream");
        public static void PlayBirdsong() => Play("sfx_birdsong");
        public static void PlayCricket() => Play("sfx_cricket");
        public static void PlayFireplace() => Play("sfx_fireplace");
        public static void PlayTeaPour() => Play("sfx_tea_pour");

        // ---- batch 5: table extras (gen_sfx5.py, 20) ----
        public static void PlayTileRiffle() => Play("sfx_tile_riffle");
        public static void PlayTileDomino() => Play("sfx_tile_domino");
        public static void PlayDiceCup() => Play("sfx_dice_cup");
        public static void PlayChipSingle() => Play("sfx_chip_single");
        public static void PlayChipRain() => Play("sfx_chip_rain");
        public static void PlayCardDeal2() => Play("sfx_card_deal2");
        public static void PlayTurnBell() => Play("sfx_turn_bell");
        public static void PlayClaimOpen() => Play("sfx_claim_open");
        public static void PlayHuSmall() => Play("sfx_hu_small");
        public static void PlayHuBig() => Play("sfx_hu_big");
        public static void PlayGangBig() => Play("sfx_gang_big");
        public static void PlayPengSoft() => Play("sfx_peng_soft");
        public static void PlayPass() => Play("sfx_pass");
        public static void PlayMissingSuit() => Play("sfx_missing_suit");
        public static void PlaySettlement() => Play("sfx_settlement");
        public static void PlayRankUp() => Play("sfx_rank_up");
        public static void PlayRankDown() => Play("sfx_rank_down");
        public static void PlayVipUpgrade() => Play("sfx_vip_upgrade");
        public static void PlayGiftOpen() => Play("sfx_gift_open");
        public static void PlayEnvelope() => Play("sfx_envelope");

        // ---- batch 6: interactive props & social (gen_sfx6.py, 18) ----
        public static void PlayRoseThrow() => Play("sfx_rose_throw");
        public static void PlayEggSplat() => Play("sfx_egg_splat");
        public static void PlaySlipperHit() => Play("sfx_slipper_hit");
        public static void PlayBombBoom() => Play("sfx_bomb_boom");
        public static void PlayThumbsupPop() => Play("sfx_thumbsup_pop");
        public static void PlayCrownShine() => Play("sfx_crown_shine");
        public static void PlayHorn() => Play("sfx_horn");
        public static void PlayApplause() => Play("sfx_applause");
        public static void PlayLaughTrack() => Play("sfx_laugh_track");
        public static void PlayCryTrack() => Play("sfx_cry_track");
        public static void PlayCheerCrowd() => Play("sfx_cheer_crowd");
        public static void PlayBooCrowd() => Play("sfx_boo_crowd");
        public static void PlayWhistle() => Play("sfx_whistle");
        public static void PlayCamera() => Play("sfx_camera");
        public static void PlayHeartPop() => Play("sfx_heart_pop");
        public static void PlayStarTwinkle() => Play("sfx_star_twinkle");
        public static void PlayMagicWand() => Play("sfx_magic_wand");
        public static void PlayCurtain() => Play("sfx_curtain");

        // ---- batch 6: system & daily (gen_sfx6.py, 12) ----
        public static void PlayLevelup2() => Play("sfx_levelup2");
        public static void PlayQuestDone() => Play("sfx_quest_done");
        public static void PlayDailyLogin() => Play("sfx_daily_login");
        public static void PlaySpinWheel() => Play("sfx_spin_wheel");
        public static void PlaySlotWin() => Play("sfx_slot_win");
        public static void PlayScratch() => Play("sfx_scratch");
        public static void PlayEnvelopeOpen() => Play("sfx_envelope_open");
        public static void PlayStamp2() => Play("sfx_stamp2");
        public static void PlaySignPaper() => Play("sfx_sign_paper");
        public static void PlayAbacus() => Play("sfx_abacus");
        public static void PlayTeacupClink() => Play("sfx_teacup_clink");
        public static void PlayDoorBell() => Play("sfx_door_bell");

        // ---- batch 7: world instruments (gen_sfx7.py, 10) ----
        public static void PlayShakuhachi() => Play("sfx_shakuhachi");
        // sfx_dongxiao2 is a second dongxiao clip; PlayXiao (batch 4)
        // plays sfx_xiao, a different file.
        public static void PlayDongxiao2() => Play("sfx_dongxiao2");
        public static void PlayShamisen() => Play("sfx_shamisen");
        public static void PlayKalimba() => Play("sfx_kalimba");
        public static void PlayBanjo() => Play("sfx_banjo");
        public static void PlayHarmonica() => Play("sfx_harmonica");
        public static void PlayHandpan() => Play("sfx_handpan");
        public static void PlayRainstick() => Play("sfx_rainstick");
        public static void PlayXylophone() => Play("sfx_xylophone");
        public static void PlayCelesta() => Play("sfx_celesta");

        // ---- batch 7: nature (gen_sfx7.py, 10) ----
        public static void PlayOceanWaves() => Play("sfx_ocean_waves");
        public static void PlayForestRain() => Play("sfx_forest_rain");
        public static void PlaySnowfall() => Play("sfx_snowfall");
        public static void PlayStreamStones() => Play("sfx_stream_stones");
        // sfx_wind_chime2 is not sfx_chime2: PlayChime2 (batch 3) is
        // the other wind-chime clip.
        public static void PlayWindChime2() => Play("sfx_wind_chime2");
        // sfx_campfire2 is not sfx_fireplace (PlayFireplace, batch 5).
        public static void PlayCampfire2() => Play("sfx_campfire2");
        public static void PlayFrogCroak() => Play("sfx_frog_croak");
        public static void PlayCicadaMolt() => Play("sfx_cicada_molt");
        public static void PlayDeerCall() => Play("sfx_deer_call");
        public static void PlayCraneCry() => Play("sfx_crane_cry");

        // ---- batch 7: table (gen_sfx7.py, 10) ----
        // sfx_tile_draw2 is a second draw clip; PlayDrawTile (batch 1)
        // plays sfx_draw_tile.
        public static void PlayTileDraw2() => Play("sfx_tile_draw2");
        public static void PlayTileSort() => Play("sfx_tile_sort");
        public static void PlayTileFacedown() => Play("sfx_tile_facedown");
        public static void PlayTilePush() => Play("sfx_tile_push");
        public static void PlayGang2() => Play("sfx_gang2");
        public static void PlayTingHint() => Play("sfx_ting_hint");
        public static void PlayZimo2() => Play("sfx_zimo2");
        public static void PlayDianpao() => Play("sfx_dianpao");
        public static void PlayChajiao() => Play("sfx_chajiao");
        public static void PlayGameFinal() => Play("sfx_game_final");

        // ---- batch 8: festival (gen_sfx8.py, 12) ----
        public static void PlayFirecracker() => Play("sfx_firecracker");
        public static void PlayGongDrum() => Play("sfx_gong_drum");
        public static void PlayLionGong() => Play("sfx_lion_gong");
        // Launch and burst are separate clips here; PlayFirework
        // (batch 3) plays the combined sfx_firework.
        public static void PlayFireworkLaunch() => Play("sfx_firework_launch");
        public static void PlayFireworkBurst() => Play("sfx_firework_burst");
        public static void PlayTempleFair() => Play("sfx_temple_fair");
        public static void PlayNewyearBell() => Play("sfx_newyear_bell");
        public static void PlayLanternRiddle() => Play("sfx_lantern_riddle");
        public static void PlayDragonboatDrum() => Play("sfx_dragonboat_drum");
        public static void PlayZongziLeaf() => Play("sfx_zongzi_leaf");
        public static void PlayMidautumn() => Play("sfx_midautumn");
        public static void PlayLabaPorridge() => Play("sfx_laba_porridge");

        // ---- batch 8: daily life (gen_sfx8.py, 9) ----
        public static void PlayBottleOpen() => Play("sfx_bottle_open");
        public static void PlayWinePour() => Play("sfx_wine_pour");
        // Glass clink, not the teacup: PlayTeacupClink (batch 6)
        // plays sfx_teacup_clink.
        public static void PlayGlassClink2() => Play("sfx_glass_clink2");
        public static void PlayChopVeg() => Play("sfx_chop_veg");
        public static void PlayStirFry() => Play("sfx_stir_fry");
        public static void PlayKettleBoil() => Play("sfx_kettle_boil");
        // Wall clock, not the game timer: PlayTimerTick (batch 4)
        // plays sfx_timer_tick.
        public static void PlayClockTick() => Play("sfx_clock_tick");
        // Slow abacus (counting money); PlayAbacus (batch 6) plays
        // the fast sfx_abacus.
        public static void PlayAbacus2() => Play("sfx_abacus2");
        public static void PlayDoorHinge() => Play("sfx_door_hinge");

        // ---- batch 8: emotions (gen_sfx8.py, 9) ----
        public static void PlaySurprise() => Play("sfx_surprise");
        public static void PlayProud() => Play("sfx_proud");
        public static void PlayWronged() => Play("sfx_wronged");
        public static void PlayCheerUp() => Play("sfx_cheer_up");
        public static void PlayComfort() => Play("sfx_comfort");
        // Brass victory horn; PlayHorn (batch 6) plays sfx_horn.
        public static void PlayVictoryHorn2() => Play("sfx_victory_horn2");
        public static void PlayFailLow() => Play("sfx_fail_low");
        public static void PlayAnticipate() => Play("sfx_anticipate");
        public static void PlayMystery() => Play("sfx_mystery");

        // ---- batch 9: animals (gen_sfx9.py, 10) ----
        public static void PlayCatMeow() => Play("sfx_cat_meow");
        public static void PlayDogBark() => Play("sfx_dog_bark");
        public static void PlayBirdsChirp() => Play("sfx_birds_chirp");
        public static void PlayRooster2() => Play("sfx_rooster2");
        public static void PlayDuckQuack() => Play("sfx_duck_quack");
        public static void PlayFrog2() => Play("sfx_frog2");
        public static void PlayHorseNeigh() => Play("sfx_horse_neigh");
        public static void PlaySheepBaa() => Play("sfx_sheep_baa");
        public static void PlayPigOink() => Play("sfx_pig_oink");
        public static void PlayPandaRoll() => Play("sfx_panda_roll");

        // ---- batch 9: machines & electronics (gen_sfx9.py, 10) ----
        public static void PlayPhoneOld() => Play("sfx_phone_old");
        public static void PlayTypewriter() => Play("sfx_typewriter");
        // Two-stage shutter + film advance; PlayCamera (batch 6)
        // plays the single-shutter sfx_camera.
        public static void PlayCamera2() => Play("sfx_camera2");
        public static void PlayConsoleBoot() => Play("sfx_console_boot");
        public static void PlayCoinSlot() => Play("sfx_coin_slot");
        public static void PlayPrinter() => Play("sfx_printer");
        public static void PlayElevatorDing() => Play("sfx_elevator_ding");
        public static void PlayDoorLock() => Play("sfx_door_lock");
        public static void PlaySteamWhistle() => Play("sfx_steam_whistle");
        public static void PlayFan() => Play("sfx_fan");

        // ---- batch 9: actions (gen_sfx9.py, 10) ----
        public static void PlayFootsteps() => Play("sfx_footsteps");
        public static void PlayRunning() => Play("sfx_running");
        public static void PlayJump() => Play("sfx_jump");
        // One person clapping four times; PlayApplause (batch 6) is
        // the crowd version.
        public static void PlayClap2() => Play("sfx_clap2");
        public static void PlayFingerSnap() => Play("sfx_finger_snap");
        public static void PlayBlow() => Play("sfx_blow");
        public static void PlayPaperTear() => Play("sfx_paper_tear");
        public static void PlayBookFlip() => Play("sfx_book_flip");
        public static void PlayWriting() => Play("sfx_writing");
        public static void PlayHighFive() => Play("sfx_high_five");

        // ---- batch 10: water (gen_sfx10.py, 10) ----
        public static void PlayDrip() => Play("sfx_drip");
        public static void PlaySplash() => Play("sfx_splash");
        public static void PlayDiveBubbles() => Play("sfx_dive_bubbles");
        public static void PlayRainLeaf() => Play("sfx_rain_leaf");
        public static void PlayWaterfall() => Play("sfx_waterfall");
        public static void PlayHotSpring() => Play("sfx_hot_spring");
        public static void PlayIceCrack() => Play("sfx_ice_crack");
        public static void PlayDewDrop() => Play("sfx_dew_drop");
        public static void PlayTide() => Play("sfx_tide");
        public static void PlayFountain() => Play("sfx_fountain");

        // ---- batch 10: instruments, second set (gen_sfx10.py, 10) ----
        // Erhu / pipa / guqin here are new melodies; the batch 3
        // methods play the first set.
        public static void PlayErhu2() => Play("sfx_erhu2");
        public static void PlayPipa2() => Play("sfx_pipa2");
        public static void PlayGuqin2() => Play("sfx_guqin2");
        public static void PlayRuan() => Play("sfx_ruan");
        public static void PlayLiuqin() => Play("sfx_liuqin");
        public static void PlayKonghou() => Play("sfx_konghou");
        public static void PlayQing() => Play("sfx_qing");
        // Hand bell. There is no PlayBell for sfx_bell: sfx_bell2
        // (batch 3) is PlayBell2, and this batch's bell was renamed
        // to sfx_hand_bell because sfx_bell2 was already taken.
        public static void PlayHandBell() => Play("sfx_hand_bell");
        public static void PlayDrum2() => Play("sfx_drum2");
        public static void PlayBan() => Play("sfx_ban");

        // ---- batch 10: UI & gacha (gen_sfx10.py, 10) ----
        public static void PlayChestOpen() => Play("sfx_chest_open");
        public static void PlayCraftSuccess() => Play("sfx_craft_success");
        public static void PlayCraftFail() => Play("sfx_craft_fail");
        public static void PlayForge() => Play("sfx_forge");
        public static void PlayEnchant() => Play("sfx_enchant");
        public static void PlayCheckin2() => Play("sfx_checkin2");
        public static void PlayGachaRoll() => Play("sfx_gacha_roll");
        public static void PlayGachaTen() => Play("sfx_gacha_ten");
        public static void PlayGachaGold() => Play("sfx_gacha_gold");
        public static void PlaySeasonSettle() => Play("sfx_season_settle");

        // ---- batch 11: weather (gen_sfx11.py, 8) ----
        // Second birdsong clip; PlayBirdsong (batch 5) plays
        // sfx_birdsong.
        public static void PlayBirdsong2() => Play("sfx_birdsong2");
        public static void PlayOvercast() => Play("sfx_overcast");
        public static void PlayRainstorm() => Play("sfx_rainstorm");
        public static void PlayHail() => Play("sfx_hail");
        public static void PlaySnowBranch() => Play("sfx_snow_branch");
        public static void PlayFoghorn() => Play("sfx_foghorn");
        public static void PlayRainbowBirds() => Play("sfx_rainbow_birds");
        public static void PlayTyphoonFar() => Play("sfx_typhoon_far");

        // ---- batch 11: transport (gen_sfx11.py, 8) ----
        public static void PlayBikeBell() => Play("sfx_bike_bell");
        public static void PlayCarriage() => Play("sfx_carriage");
        public static void PlayTrainFar() => Play("sfx_train_far");
        // Ship horn; PlayHorn (batch 6) plays sfx_horn and
        // PlaySteamWhistle (batch 9) is the steam whistle.
        public static void PlayShipHorn2() => Play("sfx_ship_horn2");
        public static void PlayPlaneFar() => Play("sfx_plane_far");
        public static void PlayHoofbeats() => Play("sfx_hoofbeats");
        public static void PlaySubwayArrive() => Play("sfx_subway_arrive");
        public static void PlayRaftOar() => Play("sfx_raft_oar");

        // ---- batch 11: cooking (gen_sfx11.py, 8) ----
        public static void PlaySteam() => Play("sfx_steam");
        public static void PlayOilSizzle() => Play("sfx_oil_sizzle");
        public static void PlaySoupBoil() => Play("sfx_soup_boil");
        public static void PlayBeanGrind() => Play("sfx_bean_grind");
        public static void PlayRicePound() => Play("sfx_rice_pound");
        public static void PlayJarOpen() => Play("sfx_jar_open");
        public static void PlaySoupTaste() => Play("sfx_soup_taste");
        public static void PlayPlating() => Play("sfx_plating");

        // ---- batch 11: quiet closers (gen_sfx11.py, 6) ----
        public static void PlayGoodnightBell() => Play("sfx_goodnight_bell");
        public static void PlayMorningBell() => Play("sfx_morning_bell");
        public static void PlayTempleBellFar() => Play("sfx_temple_bell_far");
        public static void PlaySpringEcho() => Play("sfx_spring_echo");
        public static void PlayValleySteps() => Play("sfx_valley_steps");
        public static void PlayStarlitNight() => Play("sfx_starlit_night");

        // ---- looping ambience (sfx_amb_*, dedicated source) ----
        /// <summary>Start looping an ambience clip. Accepts either the
        /// full file name ("sfx_amb_wind") or the short key ("wind").
        /// Replaying the ambience that is already looping is a no-op.
        /// Missing file: stops any current ambience and stays silent.</summary>
        public static void PlayAmbience(string name)
        {
            if (string.IsNullOrEmpty(name)) return;
            if (!name.StartsWith(AmbPrefix)) name = AmbPrefix + name;
            if (_ambienceName == name && _amb != null && _amb.isPlaying) return;
            if (!SfxEnabled || _quitting)
            {
                StopAmbience();
                return;
            }
            EnsureSources();
            if (_amb == null) return;
            var clip = LoadClip(name);
            if (clip == null)
            {
                StopAmbience();
                return; // missing clip: stay silent
            }
            if (_amb.isPlaying) _amb.Stop();
            _amb.clip = clip;
            _amb.volume = AmbienceVolume;
            _amb.loop = true;
            _amb.Play();
            _ambienceName = name;
        }

        /// <summary>Stop the looping ambience, if any.</summary>
        public static void StopAmbience()
        {
            _ambienceName = null;
            if (_amb == null) return;
            _amb.Stop();
            _amb.clip = null;
        }

        // Tiny hook so the static class knows when the app quits and
        // stops creating its host GameObject (same pattern as
        // AudioManager._quitting).
        private sealed class Hook : MonoBehaviour
        {
            void OnApplicationQuit()
            {
                _quitting = true;
            }
        }
    }
}
