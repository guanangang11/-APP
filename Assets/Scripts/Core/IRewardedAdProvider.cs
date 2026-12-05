using System;
using System.Collections;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>激励视频广告（可插拔，面向全球市场）。
    /// 分控 v2 的一部分：豆子不足时引导玩家看广告领金币，或充值钻石。
    /// 合规红线：
    /// - 奖励只发虚拟豆，不可提现、不可兑换现金；每日上限 5 次。
    /// - 真实广告未接通前，模拟广告仅在编辑器/调试包出现，用于跑通全流程，
    ///   正式包不展示，避免误上架。
    /// - SimulatedRewardedAdProvider 仅供开发测试，上架前必须替换为真实渠道。</summary>
    public enum RewardedAdStatus { Success, Cancelled, Failed, NotReady }

    [Serializable]
    public class RewardedAdResult
    {
        public RewardedAdStatus status;
        public long rewardBeans;
        public string message;
        public bool IsSuccess { get { return status == RewardedAdStatus.Success; } }
    }

    /// <summary>激励视频广告渠道接口。所有真实渠道都必须实现：展示 → 奖励回调。
    /// 发奖不在这里做，由 RewardedAdService 在回调成功后统一处理。</summary>
    public interface IRewardedAdProvider
    {
        string ProviderName { get; }
        /// <summary>当前是否可展示广告（SDK 已初始化且有广告库存）。</summary>
        bool IsReady { get; }
        /// <summary>展示激励视频，结果通过 onResult 回调（成功/取消/失败）。uiRoot 用于弹确认框等界面。</summary>
        void ShowRewardedAd(GameObject uiRoot, Action<RewardedAdResult> onResult);
    }

    /// <summary>模拟广告（仅测试）：点看广告后 2 秒弹确认框，确认即发奖、取消即取消。
    /// 用于跑通“点按钮 → 播广告 → 发奖 → 记数”全流程，不产生真实广告展示。</summary>
    public class SimulatedRewardedAdProvider : IRewardedAdProvider
    {
        public string ProviderName { get { return "模拟广告（测试）"; } }
        // 只在编辑器 / 调试包里出现，正式包不展示，避免误上架。
        public bool IsReady { get { return Debug.isDebugBuild || Application.isEditor; } }

        public void ShowRewardedAd(GameObject uiRoot, Action<RewardedAdResult> onResult)
        {
            PaymentCoroutineHost.Instance.StartCoroutine(AdFlow(uiRoot, onResult));
        }

        private IEnumerator AdFlow(GameObject uiRoot, Action<RewardedAdResult> onResult)
        {
            yield return new WaitForSeconds(2f);
            if (uiRoot == null)
            {
                onResult(new RewardedAdResult { status = RewardedAdStatus.Success, rewardBeans = RewardedAdService.RewardBeans, message = "模拟广告完成" });
                yield break;
            }
            var box = Panels.OpenPanel(uiRoot, Localization.Get("观看广告"));
            var body = UiFactory.MakeText(box, "Body", Localization.Get("模拟广告（测试）\n观看 15 秒广告可领取 ") + BeansFormat.Format(RewardedAdService.RewardBeans) + Localization.Get(" 豆。\n真实广告接通前不产生真实广告展示。"), 26, Palette.Ink);
            UiFactory.Place(body.GetComponent<RectTransform>(), 0, 60, 1000, 260);
            var ok = UiFactory.MakeButton(box, "BtnWatchAd", Localization.Get("观看并领取 ") + BeansFormat.Format(RewardedAdService.RewardBeans) + Localization.Get(" 豆"), Palette.GoldBtn, () =>
            {
                UnityEngine.Object.Destroy(box.transform.parent.gameObject);
                onResult(new RewardedAdResult { status = RewardedAdStatus.Success, rewardBeans = RewardedAdService.RewardBeans, message = "广告观看完成" });
            });
            UiFactory.Place(ok.GetComponent<RectTransform>(), -180, -220, 320, 80);
            var cancel = UiFactory.MakeButton(box, "BtnCancelAd", Localization.Get("取消"), Palette.BlueBtn, () =>
            {
                UnityEngine.Object.Destroy(box.transform.parent.gameObject);
                onResult(new RewardedAdResult { status = RewardedAdStatus.Cancelled, message = "用户取消观看广告" });
            });
            UiFactory.Place(cancel.GetComponent<RectTransform>(), 180, -220, 200, 80);
        }
    }

    /// <summary>AdMob 激励广告（空实现，占位）。
    /// TODO（接通真实广告时）：接入 Google Mobile Ads SDK（com.google.ads.mobile），
    /// 在 AdMob 后台建好应用与激励广告位（RewardedAd），App ID 配进
    /// AndroidManifest / Info.plist；调用 RewardedAd.Load 预加载，
    /// Show 时在 OnUserEarnedReward 回调里确认用户完整看完再发奖，
    /// 未看完不发奖。真机测试通过后才可用。</summary>
    public class AdMobRewardedAdProvider : IRewardedAdProvider
    {
        public string ProviderName { get { return "AdMob 激励广告"; } }
        public bool IsReady { get { return false; } }   // 未接通

        public void ShowRewardedAd(GameObject uiRoot, Action<RewardedAdResult> onResult)
        {
            // TODO: 接 Google Mobile Ads：RewardedAd.Load(adUnitId) → Show，
            // OnUserEarnedReward 里回调成功。未接通前直接返回失败，绝不假装发奖。
            onResult(new RewardedAdResult { status = RewardedAdStatus.Failed, message = "AdMob 尚未接通：需配置 AdMob 应用 ID 与激励广告位 ID 并接入 Google Mobile Ads SDK，真机测试通过后才可用。" });
        }
    }

    /// <summary>Unity Ads 激励广告（空实现，占位）。
    /// TODO（接通真实广告时）：接入 Unity Ads SDK（com.unity.ads），
    /// 在 Unity Dashboard 建好项目并拿到 Game ID，配置激励广告位
    /// Placement ID；调用 Advertisement.Load / Show，在 OnUnityAdsShowComplete
    /// 里确认用户完整看完再发奖，未看完不发奖。真机测试通过后才可用。</summary>
    public class UnityAdsRewardedAdProvider : IRewardedAdProvider
    {
        public string ProviderName { get { return "Unity Ads 激励广告"; } }
        public bool IsReady { get { return false; } }   // 未接通

        public void ShowRewardedAd(GameObject uiRoot, Action<RewardedAdResult> onResult)
        {
            // TODO: 接 Unity Ads：Advertisement.Initialize(gameId) → Load(placementId)
            // → Show，在 OnUnityAdsShowComplete 里回调成功。
            // 未接通前直接返回失败，绝不假装发奖。
            onResult(new RewardedAdResult { status = RewardedAdStatus.Failed, message = "Unity Ads 尚未接通：需配置 Unity Ads Game ID 与广告位 ID 并接入 Unity Ads SDK，真机测试通过后才可用。" });
        }
    }

    /// <summary>广告渠道工厂：给出当前可用的渠道。真实渠道接通后优先用真实渠道。</summary>
    public static class RewardedAdFactory
    {
        public static IRewardedAdProvider[] AvailableProviders()
        {
            var all = new IRewardedAdProvider[]
            {
                new AdMobRewardedAdProvider(),
                new UnityAdsRewardedAdProvider(),
                new SimulatedRewardedAdProvider(),
            };
            var list = new System.Collections.Generic.List<IRewardedAdProvider>();
            foreach (var p in all) if (p.IsReady) list.Add(p);
            return list.ToArray();
        }

        /// <summary>默认渠道：第一个可用的（真实渠道优先于模拟）。无可用渠道返回 null。</summary>
        public static IRewardedAdProvider Default()
        {
            var available = AvailableProviders();
            return available.Length > 0 ? available[0] : null;
        }
    }

    /// <summary>激励视频广告服务：每日上限、发奖、记数。
    /// 奖励：每次看完广告得 2000万豆，每日上限 5 次（PlayerPrefs 记 cy_ad_count_yyyyMMdd）。
    /// 原版量级 ×10000（放大前是 2000 豆）。发奖只在广告回调成功后做；
    /// 次数用完或无可用广告时直接失败，不扣次数。</summary>
    public static class RewardedAdService
    {
        public const long RewardBeans = 20000000L;
        public const int DailyMax = 5;
        public const string CountKeyPrefix = "cy_ad_count_";

        public static string TodayKey() { return CountKeyPrefix + DateTime.Now.ToString("yyyyMMdd"); }
        public static int WatchedToday() { return PlayerPrefs.GetInt(TodayKey(), 0); }
        public static int RemainingToday() { return Math.Max(0, DailyMax - WatchedToday()); }
        public static bool CanWatchToday() { return RemainingToday() > 0; }

        /// <summary>看一次激励广告。成功发奖后调用 onDone(true, 到账提示)。
        /// 联网模式：先拿服务端 token（/api/ads/start），播完广告再上报
        ///（/api/ads/complete），由服务端发奖；每日上限与 30 秒间隔由服务端强制。
        /// 本地模式：走原来的本地记数与本地发奖。</summary>
        public static void WatchAd(GameObject uiRoot, ProfileStore profile, Action<bool, string> onDone)
        {
            if (GameModeManager.IsOnline)
            {
                WatchAdOnline(uiRoot, profile, onDone);
                return;
            }
            if (!CanWatchToday())
            {
                onDone(false, Localization.Get("今日看广告次数已用完（每日 ") + DailyMax + Localization.Get(" 次），明天再来或充值钻石。"));
                return;
            }
            var provider = RewardedAdFactory.Default();
            if (provider == null)
            {
                onDone(false, "暂无可用广告，请稍后再试或充值钻石。");
                return;
            }
            provider.ShowRewardedAd(uiRoot, result =>
            {
                if (result == null || !result.IsSuccess)
                {
                    onDone(false, result != null ? result.message : "广告播放失败");
                    return;
                }
                long granted = result.rewardBeans > 0 ? result.rewardBeans : RewardBeans;
                profile.AddBeans(granted);
                PlayerPrefs.SetInt(TodayKey(), WatchedToday() + 1);
                PlayerPrefs.Save();
                onDone(true, Localization.Get("已领取 ") + BeansFormat.Format(granted) + Localization.Get(" 豆（今日还可看 ") + RemainingToday() + Localization.Get(" 次）。"));
            });
        }

        /// <summary>联网看广告：start 拿 token（不扣次数）→ 播广告 → complete 上报发奖。
        /// 取消/失败不调 complete，token 10 分钟后作废，不扣次数；次数与间隔由服务端强制。</summary>
        public static void WatchAdOnline(GameObject uiRoot, ProfileStore profile, Action<bool, string> onDone)
        {
            ApiClient.AdsStart((ok, start) =>
            {
                if (!ok || start == null || string.IsNullOrEmpty(start.adToken))
                {
                    string err = start != null ? start.error ?? "" : "";
                    if (err == "daily_limit") onDone(false, Localization.Get("今日看广告次数已用完（每日 ") + DailyMax + Localization.Get(" 次），明天再来或充值钻石。"));
                    else onDone(false, "领广告失败，请检查网络后重试");
                    return;
                }
                var provider = RewardedAdFactory.Default();
                if (provider == null)
                {
                    onDone(false, "暂无可用广告，请稍后再试或充值钻石。");
                    return;
                }
                provider.ShowRewardedAd(uiRoot, result =>
                {
                    if (result == null || !result.IsSuccess)
                    {
                        onDone(false, result != null ? result.message : "广告播放失败");
                        return;
                    }
                    ApiClient.AdsComplete(start.adToken, (ok2, done) =>
                    {
                        if (!ok2 || done == null)
                        {
                            onDone(false, "广告奖励发放失败，请稍后在邮件中查看");
                            return;
                        }
                        profile.SyncCurrency(done.beans, profile.Diamonds);
                        onDone(true, Localization.Get("已领取 ") + BeansFormat.Format(done.grantedBeans) + Localization.Get(" 豆（今日还可看 ") + done.remaining + Localization.Get(" 次）。"));
                    });
                });
            });
        }
    }
}
