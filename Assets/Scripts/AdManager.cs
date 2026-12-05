using System;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>激励视频广告看一次的结果状态。失败原因直接可读，UI 按状态给提示。</summary>
    public enum AdWatchStatus
    {
        Success,            // 看完并发奖成功
        DailyLimitReached,  // 今日次数已用完（每日 5 次）
        CooldownNotElapsed, // 距上次领奖不到 30 秒
        AdNotLoaded,        // 没有可用广告（未配置广告位、SDK 未初始化、无库存）
        PlayFailed,         // 播放失败（SDK 报错、网络问题等）
        Cancelled           // 用户中途取消，未发奖、不扣次数
    }

    /// <summary>看一次激励广告的结果。成功时 grantedBeans 为到账豆数。</summary>
    [Serializable]
    public class AdWatchOutcome
    {
        public AdWatchStatus status;
        public long grantedBeans;
        public int remainingToday;
        public int retryAfterSec;   // CooldownNotElapsed 时：还需再等几秒
        public string message;
        public bool IsSuccess { get { return status == AdWatchStatus.Success; } }
    }

    /// <summary>
    /// 激励视频广告管理器（本地模式的唯一入口）。
    /// 完整流程：查今日剩余次数（PlayerPrefs 记数，日期后缀键，每天零点自然重置）
    /// → 查 30 秒间隔（距上次成功领奖不到 30 秒不让看，与服务端 ads.js 的
    /// last_claim_at 语义一致）→ 调 IRewardedAdProvider 播广告
    /// → 成功才发 2000万豆（ProfileStore.AddBeans）并记数、记领奖时间。
    /// 失败不发奖、不扣次数、不记领奖时间。
    ///
    /// 联网模式：次数与间隔由服务端强制，本管理器只做本地间隔预检后直接
    /// 交给 RewardedAdService.WatchAd（走 /api/ads/start → /api/ads/complete，
    /// 服务端发奖），本地不再二次发奖，避免两边重复到账。
    ///
    /// 分控引导（见 hidden_files/FENKONG_V2.md §3/§4）：豆子不足时大厅
    /// “看广告领金币”按钮与充值引导双选项里的“看广告”都应调
    /// AdManager.WatchAd；成功后 UI 按 outcome.remainingToday 刷新剩余次数。
    ///
    /// 合规红线：奖励只发虚拟豆，不可提现；每日上限 5 次；模拟广告仅在
    /// 编辑器/调试包出现，正式包不展示假广告（见下文 Fallback 规则）。
    /// </summary>
    public static class AdManager
    {
        public const long RewardBeans = RewardedAdService.RewardBeans; // 2000万豆/次
        public const int DailyMax = RewardedAdService.DailyMax;         // 每日 5 次
        public const int MinIntervalSec = 30;                           // 两次领奖至少间隔 30 秒

        // ---- PlayerPrefs 键 ----
        // 次数键沿用 RewardedAdService 的 cy_ad_count_yyyyMMdd（同一份记数，
        // 两条入口不会各记各的；日期后缀使每天零点自动归零，无需定时器）。
        public const string LastGrantKey = "cy_ad_last_grant_unix";       // 上次成功领奖的 Unix 秒
        public const string AdMobAdUnitKey = "cy_admob_rewarded_adunit";  // AdMob 激励广告位 ID（空=未配置）
        public const string UnityAdsGameIdKey = "cy_unityads_gameid";     // Unity Ads Game ID（空=未配置）
        public const string UnityAdsPlacementKey = "cy_unityads_rewarded_placement"; // Unity Ads 激励广告位 ID
        public const string PreferredProviderKey = "cy_ad_provider";      // 首选渠道：auto / admob / unityads / simulated

        // ---- 渠道选择 ----
        public const string ProviderAuto = "auto";
        public const string ProviderAdMob = "admob";
        public const string ProviderUnityAds = "unityads";
        public const string ProviderSimulated = "simulated";

        public static string PreferredProvider
        {
            get { return PlayerPrefs.GetString(PreferredProviderKey, ProviderAuto); }
            set { PlayerPrefs.SetString(PreferredProviderKey, value); PlayerPrefs.Save(); }
        }

        // ---- 配置（只存占位/用户填的 ID，代码里不写死任何真实广告位 ID）----
        public static void SetAdMobAdUnitId(string adUnitId)
        {
            PlayerPrefs.SetString(AdMobAdUnitKey, adUnitId ?? "");
            PlayerPrefs.Save();
        }

        public static void SetUnityAdsIds(string gameId, string placementId)
        {
            PlayerPrefs.SetString(UnityAdsGameIdKey, gameId ?? "");
            PlayerPrefs.SetString(UnityAdsPlacementKey, placementId ?? "");
            PlayerPrefs.Save();
        }

        public static bool HasAdMobConfig() { return !string.IsNullOrEmpty(PlayerPrefs.GetString(AdMobAdUnitKey, "")); }
        public static bool HasUnityAdsConfig()
        {
            return !string.IsNullOrEmpty(PlayerPrefs.GetString(UnityAdsGameIdKey, "")) &&
                   !string.IsNullOrEmpty(PlayerPrefs.GetString(UnityAdsPlacementKey, ""));
        }

        /// <summary>清掉广告配置（测试用）。清掉后按缺配置规则走。</summary>
        public static void ClearAdConfig()
        {
            PlayerPrefs.DeleteKey(AdMobAdUnitKey);
            PlayerPrefs.DeleteKey(UnityAdsGameIdKey);
            PlayerPrefs.DeleteKey(UnityAdsPlacementKey);
            PlayerPrefs.Save();
        }

        // ---- 次数与间隔（只读查询，UI 可先调这两个决定按钮状态）----
        public static int WatchedToday() { return RewardedAdService.WatchedToday(); }
        public static int RemainingToday() { return RewardedAdService.RemainingToday(); }

        /// <summary>距下次可领奖还差几秒；0 表示间隔已过。</summary>
        public static int CooldownRemainingSec()
        {
            long last = GetLastGrantUnix();
            if (last <= 0) return 0;
            long wait = MinIntervalSec - (NowUnixSec() - last);
            return wait > 0 ? (int)wait : 0;
        }

        /// <summary>
        /// 预检（无副作用）：次数 + 间隔。返回 Success 表示可以播；
        /// 否则 status 即失败原因，message 可直接展示给玩家。
        /// </summary>
        public static AdWatchOutcome CheckCanWatch()
        {
            if (!RewardedAdService.CanWatchToday())
            {
                return new AdWatchOutcome
                {
                    status = AdWatchStatus.DailyLimitReached,
                    remainingToday = 0,
                    message = Localization.Get("今日看广告次数已用完（每日 ") + DailyMax + Localization.Get(" 次），明天再来或充值钻石。")
                };
            }
            int wait = CooldownRemainingSec();
            if (wait > 0)
            {
                return new AdWatchOutcome
                {
                    status = AdWatchStatus.CooldownNotElapsed,
                    remainingToday = RemainingToday(),
                    retryAfterSec = wait,
                    message = Localization.Get("广告领得太快了，请 ") + wait + Localization.Get(" 秒后再来。")
                };
            }
            return new AdWatchOutcome { status = AdWatchStatus.Success, remainingToday = RemainingToday(), message = Localization.Get("可以观看广告") };
        }

        // ---- 主入口 ----
        /// <summary>
        /// 看一次激励广告（本地模式完整流程）。onDone 一定会被调一次。
        /// 联网模式：本地只做间隔预检，其余交给 RewardedAdService.WatchAd
        /// （服务端强制次数与间隔、服务端发奖），本地不再发奖。
        /// </summary>
        public static void WatchAd(GameObject uiRoot, ProfileStore profile, Action<AdWatchOutcome> onDone)
        {
            if (onDone == null) return;
            if (profile == null)
            {
                onDone(new AdWatchOutcome { status = AdWatchStatus.PlayFailed, message = Localization.Get("玩家数据未加载，请稍后再试。") });
                return;
            }
            if (GameModeManager.IsOnline)
            {
                // 联网：服务端是唯一发奖方；本地只拦 30 秒内的重复请求，
                // 其余（次数、发奖）全部以服务端返回为准。remainingToday 填 -1
                // 表示“本地未知，以服务端返回的 message 为准”（服务端记数，
                // 本地计数器在联网模式下不递增）。
                int wait = CooldownRemainingSec();
                if (wait > 0)
                {
                    onDone(new AdWatchOutcome
                    {
                        status = AdWatchStatus.CooldownNotElapsed,
                        remainingToday = -1,
                        retryAfterSec = wait,
                        message = Localization.Get("广告领得太快了，请 ") + wait + Localization.Get(" 秒后再来。")
                    });
                    return;
                }
                RewardedAdService.WatchAd(uiRoot, profile, (ok, msg) =>
                {
                    // 联网成功领奖才计累计看广告数（失败/取消不进这个分支）
                    if (ok) { RecordGrantTime(); profile.AddAdsWatched(); }
                    onDone(new AdWatchOutcome
                    {
                        status = ok ? AdWatchStatus.Success : AdWatchStatus.PlayFailed,
                        grantedBeans = ok ? RewardBeans : 0,
                        remainingToday = -1,
                        message = Localization.Get(msg)
                    });
                });
                return;
            }

            var pre = CheckCanWatch();
            if (!pre.IsSuccess)
            {
                onDone(pre);
                return;
            }
            IRewardedAdProvider provider = ResolveProvider();
            if (provider == null)
            {
                onDone(new AdWatchOutcome
                {
                    status = AdWatchStatus.AdNotLoaded,
                    remainingToday = RemainingToday(),
                    message = Localization.Get("暂无可用广告，请稍后再试或充值钻石。")
                });
                return;
            }
            provider.ShowRewardedAd(uiRoot, result =>
            {
                if (result == null)
                {
                    onDone(new AdWatchOutcome { status = AdWatchStatus.PlayFailed, remainingToday = RemainingToday(), message = Localization.Get("广告播放失败，请稍后再试。") });
                    return;
                }
                if (result.status == RewardedAdStatus.Cancelled)
                {
                    onDone(new AdWatchOutcome { status = AdWatchStatus.Cancelled, remainingToday = RemainingToday(), message = Localization.Get("已取消观看广告，未扣次数。") });
                    return;
                }
                if (!result.IsSuccess)
                {
                    onDone(new AdWatchOutcome { status = AdWatchStatus.PlayFailed, remainingToday = RemainingToday(), message = Localization.Get(result.message) });
                    return;
                }
                GrantReward(profile, result.rewardBeans > 0 ? result.rewardBeans : RewardBeans, onDone);
            });
        }

        // ---- 两个真实渠道的接入点（UI 可直接点名调某一家）----
        /// <summary>
        /// AdMob 接入点。当前 AdMobRewardedAdProvider 是 stub：
        /// 已配广告位 ID 但 SDK 未接通时返回 AdNotLoaded；未配 ID 时按缺配置规则走。
        ///
        /// 接入 Google Mobile Ads SDK 后替换以下几行（AdMobRewardedAdProvider.cs 内）：
        ///   1. 顶部加 using GoogleMobileAds.Api;（需装 com.google.ads.mobile 包）
        ///   2. IsReady 改为 _rewardedAd != null && _rewardedAd.CanShowAd()
        ///   3. ShowRewardedAd 内改调 RewardedAd.Load(adUnitId, request) 预加载，
        ///      Show 时在 OnUserEarnedReward 回调里确认用户完整看完再回 Success，
        ///      未看完回 Cancelled；加载失败回 Failed。
        ///   4. AdMob 应用 ID 配进 AndroidManifest / Info.plist。
        /// 替换完后把下面 ResolveProvider 里的 AdMob 分支改成直接 new 出来的实例即可，
        /// 本文件其余逻辑（次数、间隔、发奖）不用动。
        /// </summary>
        public static void ShowAdMob(GameObject uiRoot, ProfileStore profile, Action<AdWatchOutcome> onDone)
        {
            if (onDone == null) return;
            if (!HasAdMobConfig())
            {
                WatchWithFallback(new SimulatedRewardedAdProvider(), uiRoot, profile, onDone, "AdMob 广告位 ID 未配置");
                return;
            }
            WatchWithFallback(new AdMobRewardedAdProvider(), uiRoot, profile, onDone, "AdMob 尚未接通");
        }

        /// <summary>
        /// Unity Ads 接入点。当前 UnityAdsRewardedAdProvider 是 stub：
        /// 已配 Game ID/广告位 ID 但 SDK 未接通时返回 AdNotLoaded；未配 ID 时按缺配置规则走。
        ///
        /// 接入 Unity Ads SDK 后替换以下几行（UnityAdsRewardedAdProvider.cs 内）：
        ///   1. 顶部加 using UnityEngine.Advertisements;（需装 com.unity.ads 包）
        ///   2. 先调 Advertisement.Initialize(gameId, testMode) 初始化
        ///   3. ShowRewardedAd 内改调 Advertisement.Load(placementId) 预加载，
        ///      Show 时在 OnUnityAdsShowComplete 里确认用户完整看完再回 Success，
        ///      未看完回 Cancelled；加载失败回 Failed。
        ///   4. Game ID 与 Placement ID 在 Unity Dashboard 建好后填进 SetUnityAdsIds。
        /// 替换完后把下面 ResolveProvider 里的 Unity Ads 分支改成直接 new 出来的实例即可，
        /// 本文件其余逻辑（次数、间隔、发奖）不用动。
        /// </summary>
        public static void ShowUnityAds(GameObject uiRoot, ProfileStore profile, Action<AdWatchOutcome> onDone)
        {
            if (onDone == null) return;
            if (!HasUnityAdsConfig())
            {
                WatchWithFallback(new SimulatedRewardedAdProvider(), uiRoot, profile, onDone, "Unity Ads Game ID / 广告位 ID 未配置");
                return;
            }
            WatchWithFallback(new UnityAdsRewardedAdProvider(), uiRoot, profile, onDone, "Unity Ads 尚未接通");
        }

        // ---- 渠道解析与缺配置兜底 ----
        /// <summary>
        /// 按 PreferredProvider 选渠道。auto 时沿用 RewardedAdFactory.Default()
        /// （真实渠道优先于模拟）；指定某一家时直接 new 对应 provider。
        ///
        /// 缺配置兜底规则（不崩）：
        /// - 编辑器/调试包：广告位 ID 为空 → 走 Simulated，流程照常跑通。
        /// - 正式包：模拟广告按 IRewardedAdProvider.cs 的合规要求不展示，
        ///   此时返回 null，调用方收到 AdNotLoaded（“暂无可用广告”），
        ///   绝不在正式包里弹假广告。正式上架前必须配好真实广告位 ID。
        /// </summary>
        public static IRewardedAdProvider ResolveProvider()
        {
            string pref = PreferredProvider;
            if (pref == ProviderAdMob)
                return HasAdMobConfig() ? (IRewardedAdProvider)new AdMobRewardedAdProvider() : FallbackOrNull();
            if (pref == ProviderUnityAds)
                return HasUnityAdsConfig() ? (IRewardedAdProvider)new UnityAdsRewardedAdProvider() : FallbackOrNull();
            if (pref == ProviderSimulated)
                return FallbackOrNull() ?? new SimulatedRewardedAdProvider();
            return RewardedAdFactory.Default() ?? FallbackOrNull();
        }

        private static IRewardedAdProvider FallbackOrNull()
        {
            if (Debug.isDebugBuild || Application.isEditor) return new SimulatedRewardedAdProvider();
            return null;
        }

        /// <summary>点名某一家时的共用流程：预检 → 播 → 成功发奖；stub 未接通时直接报 AdNotLoaded。</summary>
        private static void WatchWithFallback(IRewardedAdProvider provider, GameObject uiRoot, ProfileStore profile, Action<AdWatchOutcome> onDone, string notReadyHint)
        {
            if (profile == null)
            {
                onDone(new AdWatchOutcome { status = AdWatchStatus.PlayFailed, message = Localization.Get("玩家数据未加载，请稍后再试。") });
                return;
            }
            var pre = CheckCanWatch();
            if (!pre.IsSuccess)
            {
                onDone(pre);
                return;
            }
            if (provider == null || !provider.IsReady)
            {
                onDone(new AdWatchOutcome
                {
                    status = AdWatchStatus.AdNotLoaded,
                    remainingToday = RemainingToday(),
                    message = Localization.Get(notReadyHint) + Localization.Get("：需配置广告位 ID 并接入对应 SDK，真机测试通过后才可用。")
                });
                return;
            }
            provider.ShowRewardedAd(uiRoot, result =>
            {
                if (result == null || !result.IsSuccess)
                {
                    if (result != null && result.status == RewardedAdStatus.Cancelled)
                    {
                        onDone(new AdWatchOutcome { status = AdWatchStatus.Cancelled, remainingToday = RemainingToday(), message = Localization.Get("已取消观看广告，未扣次数。") });
                        return;
                    }
                    onDone(new AdWatchOutcome { status = AdWatchStatus.PlayFailed, remainingToday = RemainingToday(), message = result != null ? Localization.Get(result.message) : Localization.Get("广告播放失败，请稍后再试。") });
                    return;
                }
                GrantReward(profile, result.rewardBeans > 0 ? result.rewardBeans : RewardBeans, onDone);
            });
        }

        // ---- 发奖（唯一发奖点：成功回调后才执行）----
        private static void GrantReward(ProfileStore profile, long beans, Action<AdWatchOutcome> onDone)
        {
            profile.AddBeans(beans);
            profile.AddAdsWatched(); // 累计统计：本地发奖成功才 +1（失败/取消/冷却都走不到这里）
            PlayerPrefs.SetInt(RewardedAdService.TodayKey(), RewardedAdService.WatchedToday() + 1);
            RecordGrantTime();
            PlayerPrefs.Save();
            onDone(new AdWatchOutcome
            {
                status = AdWatchStatus.Success,
                grantedBeans = beans,
                remainingToday = RemainingToday(),
                message = Localization.Get("已领取 ") + BeansFormat.Format(beans) + Localization.Get(" 豆（今日还可看 ") + RemainingToday() + Localization.Get(" 次）。")
            });
        }

        // ---- 时间（Unix 秒；PlayerPrefs 没有 GetLong，用字符串存 long）----
        private static long NowUnixSec() { return DateTimeOffset.UtcNow.ToUnixTimeSeconds(); }

        private static long GetLastGrantUnix()
        {
            long v;
            if (long.TryParse(PlayerPrefs.GetString(LastGrantKey, "0"), out v)) return v;
            return 0;
        }

        private static void RecordGrantTime()
        {
            PlayerPrefs.SetString(LastGrantKey, NowUnixSec().ToString());
        }
    }
}
