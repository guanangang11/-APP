using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>成就类别，与 MEDAL_ART.md 的分组一一对应。</summary>
    public enum AchievementCategory
    {
        Match,   // 对局类
        Wealth,  // 财富类
        Social,  // 社交类
        Rank,    // 等级类
        Special  // 特殊
    }

    /// <summary>成就等级，与勋章配色对应（铜/银/金/钻）。</summary>
    public enum AchievementTier
    {
        Bronze, // 铜
        Silver, // 银
        Gold,   // 金
        Diamond // 钻
    }

    /// <summary>判定指标来源。
    /// 除 Virtual 外都是 ProfileStore 现有统计，能真实判定（累计统计为
    /// STATS_158 补的 cy_stat_* 键，经 ProfileStore 的 Total* 属性读取）；
    /// Virtual 表示该指标目前没有任何现成统计在记，Evaluate() 一律跳过、
    /// 绝不解锁，等后续补上对应统计后再把指标切到真实来源（见文末说明）。</summary>
    public enum AchievementMetric
    {
        GamesPlayed,      // 累计对局：PlayerPrefs[ProfileStore.FenKongGamesKey]（FenKong.GamesPlayed 的持久化值）
        CurrentWinStreak, // 当前连胜：PlayerPrefs[ProfileStore.FenKongWinsKey]（存的是 FenKong.ConsecutiveWins，不是累计胜场）
        CurrentBeans,     // 当前持有豆子：ProfileStore.Beans
        AccountLevel,     // 账号等级：ProfileStore.Level
        TotalHu,          // 累计胡牌：ProfileStore.TotalHu（cy_stat_hu）
        TotalGang,        // 累计杠牌：ProfileStore.TotalGang（cy_stat_gang）
        TotalZimo,        // 累计自摸：ProfileStore.TotalZimo（cy_stat_zimo）
        TotalBeansEarned, // 累计赢豆：ProfileStore.TotalBeansEarned（cy_stat_beans_earned，long）
        TotalCheckinDays, // 累计签到天数：ProfileStore.TotalCheckinDays（cy_stat_checkin_days）
        TotalAdsWatched,  // 累计看广告：ProfileStore.TotalAdsWatched（cy_stat_ads）
        TotalShares,      // 累计分享：ProfileStore.TotalShares（cy_stat_shares）
        TotalRechargeCents, // 累计充值（美分）：ProfileStore.TotalRechargeCents（cy_stat_recharge_cents，long）
        VeteranComposite, // 复合：注册满 365 天（ProfileStore.AccountAgeDays）且累计对局 >= 1000（FenKongGamesKey），满足返回 1 否则 0
        // —— ACH_FULL_98 补全的指标（数据源见 ProfileStore 的 RecordGameSummary / RecordActiveDay）——
        TotalWins,        // 累计胜场（结算豆子变化第一名）：ProfileStore.TotalWins（cy_stat_wins）
        HuQixiaodui,      // 七小对胡牌次数：ProfileStore.HuQixiaodui
        HuQingyise,       // 清一色胡牌次数（含清七对）：ProfileStore.HuQingyise
        HuDuanyao,        // 断幺九胡牌次数（本地对局）：ProfileStore.HuDuanyao
        HuMenqing,        // 门清胡牌次数（本地对局）：ProfileStore.HuMenqing
        HuPengpeng,       // 碰碰胡胡牌次数：ProfileStore.HuPengpeng
        HuQianggang,      // 抢杠胡次数：ProfileStore.HuQianggang
        HuGangshang,      // 杠上开花次数：ProfileStore.HuGangshang
        HuHaidilao,       // 海底捞次数（本地对局）：ProfileStore.HuHaidilao
        ComebackWins,     // 逆风翻盘局数：ProfileStore.ComebackWins
        PerfectGames,     // 完美一局数：ProfileStore.PerfectGames
        MiaoshouWins,     // 妙手回春局数：ProfileStore.MiaoshouWins
        Comeback2Wins,    // 绝地反击局数：ProfileStore.Comeback2Wins
        GamesWith2PlusZimo, // 单局自摸 ≥2 次的局数：ProfileStore.GamesWith2PlusZimo（血战到底一局至多胡一次，阈值结构性不可达，见 ACH_FULL_98.md）
        TianxuanWins,     // 天听/地听胡牌次数：ProfileStore.TianxuanWins
        TotalLoginDays,   // 累计活跃天数（按天去重）：ProfileStore.TotalLoginDays
        LoginPlayStreak,  // 当前连续登录+对局天数：ProfileStore.LoginPlayStreak
        JieliuStreak,     // 当前连续小输局数：ProfileStore.JieliuStreak
        BestDayNetBeans,  // 历史单日最大净赢豆（long）：ProfileStore.BestDayNetBeans
        TotalChatSent,    // 累计快捷语发送：ProfileStore.TotalChatSent
        NewbieComposite,  // 复合：教程完成（cy_tutorial_done）且累计对局 >= 10，满足返回 1 否则 0
        Virtual           // 暂无现成统计，不参与判定
    }

    /// <summary>一条成就定义。id 与勋章文件名一一对应：
    /// 第一组勋章文件 medal_&lt;id&gt;.png（如 id=games_bronze 对应 medal_games_bronze.png），
    /// 第二组勋章文件 medal2_&lt;id&gt;.png（如 id=duanyao_bronze 对应 medal2_duanyao_bronze.png），
    /// 组别由 medalPrefix 区分。</summary>
    [Serializable]
    public class AchievementDef
    {
        public string id;                       // 如 "games_bronze"，解锁键为 cy_ach_<id>
        public string name;                     // 中文名（文案原文，后续本地化时再走 Localization）
        public string desc;                     // 中文条件说明
        public AchievementCategory category;
        public AchievementTier tier;
        public AchievementMetric metric;        // 判定指标
        public string metricKey;                // 指标键名：真实指标写现成统计键，virtual 写将来要补的统计键名
        public long threshold;                  // 阈值（含）：指标值 >= threshold 即达成
        public string medalPrefix;              // 勋章文件名前缀：第一组 "medal_"、第二组 "medal2_"；为空按 "medal_" 处理
        public bool IsVirtual { get { return metric == AchievementMetric.Virtual; } }
        public string MedalFile { get { return (string.IsNullOrEmpty(medalPrefix) ? "medal_" : medalPrefix) + id; } } // 对应 Art/Medals/<medalPrefix><id>.png（不含扩展名）
    }

    /// <summary>成就系统核心：成就表 + 解锁跟踪（不含 UI）。
    /// 共 60 条定义：第一组 30 条与 hidden_files/MEDAL_ART.md 的 30 枚勋章逐一对应，
    /// 第二组 30 条与 hidden_files/MEDAL_ART2.md 的 30 枚 medal2_ 勋章逐一对应，
    /// 阈值用勋章文档的建议值。
    /// 可判定数：STATS_158 后 6 条 → ACH_EVAL_68 补到 19 条 → ACH_FULL_98（本轮）
    /// 再补 21 条 = 40/60 接到真实指标。其中 lucky_bronze 的数据源已接通但
    /// 血战到底一局至多胡一次、单局自摸 ≥2 的阈值结构性不可达，实际能解锁 39 条。
    /// 其余 20 条仍标 virtual（好友/表情/送礼/俱乐部/师徒/点赞无系统，VIP/赛季/
    /// 全服排行无系统，混一色在本玩法无字牌、牌型不存在），Evaluate() 跳过不判，
    /// 逐条清单见 hidden_files/ACH_FULL_98.md。
    /// 解锁状态存 PlayerPrefs：cy_ach_&lt;id&gt; == 1 表示已解锁，解锁后不回退。
    /// 数据来源：累计对局/连胜读 FenKong 持久化键；胡/杠/自摸/赢豆/签到/广告/
    /// 分享/充值读 STATS_158 的 Total* 属性；胜场/牌型分项/单局事件/按天聚合
    /// 读 ACH_FULL_98 新增统计（ProfileStore.RecordGameSummary 在本地 EndGame 与
    /// 联网 ApplySettlement 落账，过程类指标只有本地对局有数据）；活跃天数读
    /// RecordActiveDay 的按天去重计数；教程完成读 cy_tutorial_done（Tutorial 写）。</summary>
    public static class Achievements
    {
        /// <summary>解锁状态键前缀：cy_ach_&lt;id&gt;。</summary>
        public const string UnlockKeyPrefix = "cy_ach_";

        private static readonly AchievementDef[] Defs =
        {
            // ---------- 对局类（8） ----------
            new AchievementDef { id = "games_bronze", name = "局数", desc = "累计完成对局 100 局",
                category = AchievementCategory.Match, tier = AchievementTier.Bronze,
                metric = AchievementMetric.GamesPlayed, metricKey = ProfileStore.FenKongGamesKey, threshold = 100L },
            new AchievementDef { id = "hu_bronze", name = "胡牌", desc = "累计胡牌 50 次",
                category = AchievementCategory.Match, tier = AchievementTier.Bronze,
                metric = AchievementMetric.TotalHu, metricKey = ProfileStore.StatTotalHuKey, threshold = 50L },
            new AchievementDef { id = "wins_silver", name = "胜场", desc = "累计胜场（第一名）100 场",
                category = AchievementCategory.Match, tier = AchievementTier.Silver,
                metric = AchievementMetric.TotalWins, metricKey = ProfileStore.StatTotalWinsKey, threshold = 100L },
            new AchievementDef { id = "gang_silver", name = "杠牌", desc = "累计杠牌 100 次",
                category = AchievementCategory.Match, tier = AchievementTier.Silver,
                metric = AchievementMetric.TotalGang, metricKey = ProfileStore.StatTotalGangKey, threshold = 100L },
            new AchievementDef { id = "streak_gold", name = "连胜", desc = "达成 5 连胜",
                category = AchievementCategory.Match, tier = AchievementTier.Gold,
                metric = AchievementMetric.CurrentWinStreak, metricKey = ProfileStore.FenKongWinsKey, threshold = 5L },
            new AchievementDef { id = "zimo_gold", name = "自摸", desc = "累计自摸 30 次",
                category = AchievementCategory.Match, tier = AchievementTier.Gold,
                metric = AchievementMetric.TotalZimo, metricKey = ProfileStore.StatTotalZimoKey, threshold = 30L },
            new AchievementDef { id = "qixiaodui_diamond", name = "七小对", desc = "累计七小对胡牌 10 次",
                category = AchievementCategory.Match, tier = AchievementTier.Diamond,
                metric = AchievementMetric.HuQixiaodui, metricKey = ProfileStore.StatHuQixiaoduiKey, threshold = 10L },
            new AchievementDef { id = "qingyise_diamond", name = "清一色", desc = "累计清一色胡牌 10 次",
                category = AchievementCategory.Match, tier = AchievementTier.Diamond,
                metric = AchievementMetric.HuQingyise, metricKey = ProfileStore.StatHuQingyiseKey, threshold = 10L },

            // ---------- 财富类（6） ----------
            new AchievementDef { id = "beans_bronze", name = "豆子", desc = "累计赢得欢乐豆 1 亿",
                category = AchievementCategory.Wealth, tier = AchievementTier.Bronze,
                metric = AchievementMetric.TotalBeansEarned, metricKey = ProfileStore.StatTotalBeansEarnedKey, threshold = 100000000L },
            new AchievementDef { id = "checkin_bronze", name = "签到达人", desc = "累计签到 30 天",
                category = AchievementCategory.Wealth, tier = AchievementTier.Bronze,
                metric = AchievementMetric.TotalCheckinDays, metricKey = ProfileStore.StatTotalCheckinKey, threshold = 30L },
            new AchievementDef { id = "ad_silver", name = "广告达人", desc = "累计观看激励广告 50 次",
                category = AchievementCategory.Wealth, tier = AchievementTier.Silver,
                metric = AchievementMetric.TotalAdsWatched, metricKey = ProfileStore.StatTotalAdsKey, threshold = 50L },
            new AchievementDef { id = "share_silver", name = "分享达人", desc = "累计分享 20 次",
                category = AchievementCategory.Wealth, tier = AchievementTier.Silver,
                metric = AchievementMetric.TotalShares, metricKey = ProfileStore.StatTotalSharesKey, threshold = 20L },
            new AchievementDef { id = "rich_gold", name = "富翁", desc = "持有欢乐豆达到 10 亿",
                category = AchievementCategory.Wealth, tier = AchievementTier.Gold,
                metric = AchievementMetric.CurrentBeans, metricKey = ProfileStore.BeansKey, threshold = 1000000000L },
            new AchievementDef { id = "recharge_gold", name = "充值", desc = "累计充值满 $9.99",
                category = AchievementCategory.Wealth, tier = AchievementTier.Gold,
                metric = AchievementMetric.TotalRechargeCents, metricKey = ProfileStore.StatTotalRechargeCentsKey, threshold = 999L },

            // ---------- 社交类（6） ----------
            new AchievementDef { id = "friends_bronze", name = "好友", desc = "好友数量达到 10 人",
                category = AchievementCategory.Social, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatFriendCountKey, threshold = 10L },
            new AchievementDef { id = "chat_bronze", name = "话痨", desc = "累计发送聊天/快捷语 500 条",
                category = AchievementCategory.Social, tier = AchievementTier.Bronze,
                metric = AchievementMetric.TotalChatSent, metricKey = ProfileStore.StatTotalChatKey, threshold = 500L },
            new AchievementDef { id = "emote_silver", name = "表情包", desc = "累计发送表情 200 次",
                category = AchievementCategory.Social, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatTotalEmotesKey, threshold = 200L },
            new AchievementDef { id = "gift_silver", name = "送礼", desc = "累计赠送礼物 50 次",
                category = AchievementCategory.Social, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatTotalGiftsKey, threshold = 50L },
            new AchievementDef { id = "club_gold", name = "俱乐部", desc = "加入俱乐部并累计活跃 30 天",
                category = AchievementCategory.Social, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatClubActiveDaysKey, threshold = 30L },
            new AchievementDef { id = "master_diamond", name = "师父", desc = "累计带 10 名徒弟各完成 10 局",
                category = AchievementCategory.Social, tier = AchievementTier.Diamond,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatApprenticesKey, threshold = 10L },

            // ---------- 等级类（6） ----------
            new AchievementDef { id = "newbie_bronze", name = "新秀毕业", desc = "完成新手引导并打满 10 局",
                category = AchievementCategory.Rank, tier = AchievementTier.Bronze,
                metric = AchievementMetric.NewbieComposite, metricKey = ProfileStore.TutorialDoneKey + "+" + ProfileStore.FenKongGamesKey, threshold = 1L },
            new AchievementDef { id = "level_silver", name = "等级", desc = "账号等级达到 20 级",
                category = AchievementCategory.Rank, tier = AchievementTier.Silver,
                metric = AchievementMetric.AccountLevel, metricKey = ProfileStore.LevelKey, threshold = 20L },
            new AchievementDef { id = "vip_gold", name = "VIP", desc = "达到 VIP 5",
                category = AchievementCategory.Rank, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatVipLevelKey, threshold = 5L },
            new AchievementDef { id = "season_gold", name = "赛季", desc = "任意赛季段位达到黄金",
                category = AchievementCategory.Rank, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatSeasonRankTierKey, threshold = 1L },
            new AchievementDef { id = "rank_diamond", name = "排行", desc = "排行榜进入全服前 100 名",
                category = AchievementCategory.Rank, tier = AchievementTier.Diamond,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatBestRankingKey, threshold = 1L },
            new AchievementDef { id = "veteran_diamond", name = "老玩家", desc = "注册满 365 天且累计对局 1000 局",
                category = AchievementCategory.Rank, tier = AchievementTier.Diamond,
                metric = AchievementMetric.VeteranComposite, metricKey = ProfileStore.RegisterDateKey + "+" + ProfileStore.FenKongGamesKey, threshold = 1L },

            // ---------- 特殊（4） ----------
            new AchievementDef { id = "first_hu_bronze", name = "首胡", desc = "第一次胡牌",
                category = AchievementCategory.Special, tier = AchievementTier.Bronze,
                metric = AchievementMetric.TotalHu, metricKey = ProfileStore.StatTotalHuKey, threshold = 1L },
            new AchievementDef { id = "first_gang_silver", name = "首杠", desc = "第一次杠牌",
                category = AchievementCategory.Special, tier = AchievementTier.Silver,
                metric = AchievementMetric.TotalGang, metricKey = ProfileStore.StatTotalGangKey, threshold = 1L },
            new AchievementDef { id = "comeback_gold", name = "逆风翻盘", desc = "单局一度净负、最终以第一名胡牌结束",
                category = AchievementCategory.Special, tier = AchievementTier.Gold,
                metric = AchievementMetric.ComebackWins, metricKey = ProfileStore.StatComebackWinsKey, threshold = 1L },
            new AchievementDef { id = "perfect_diamond", name = "完美一局", desc = "单局打出封顶 8 番且第一名、全程未点炮",
                category = AchievementCategory.Special, tier = AchievementTier.Diamond,
                metric = AchievementMetric.PerfectGames, metricKey = ProfileStore.StatPerfectGamesKey, threshold = 1L },

            // ================= 第二组（30 条，对应 MEDAL_ART2.md 的 medal2_ 勋章） =================
            // 判定口径与第一组一致：能用真实统计判的用真实指标，其余一律 Virtual。
            // ACH_EVAL_68：kaiyuan_bronze（累计充值）与 dianshi_diamond（累计赢豆）切到真实指标。
            // ACH_FULL_98：牌型分项（断幺/门清/碰碰胡/抢杠/杠上开花/海底捞）、单局事件
            // （妙手回春/绝地反击/天选之人/幸运儿）、时间聚合（节流/和气生财/日进斗金/
            // 常青树）全部切到真实指标；社交类与赛季类继续 Virtual（无对应系统）。
            // 段位阶梯统一用一个数值键 ProfileStore.StatSeasonRankTierKey（待赛季系统写入）：
            // 0 未定级 / 1 青铜 / 2 白银 / 3 黄金 / 4 铂金 / 5 钻石 / 6 大师 / 7 宗师 / 8 王者。

            // ---------- 第二组·对局类（8） ----------
            new AchievementDef { id = "duanyao_bronze", name = "断幺", desc = "以断幺九胡牌 5 次",
                category = AchievementCategory.Match, tier = AchievementTier.Bronze,
                metric = AchievementMetric.HuDuanyao, metricKey = ProfileStore.StatHuDuanyaoKey, threshold = 5L, medalPrefix = "medal2_" },
            new AchievementDef { id = "menqing_silver", name = "门清", desc = "门清胡牌 10 次",
                category = AchievementCategory.Match, tier = AchievementTier.Silver,
                metric = AchievementMetric.HuMenqing, metricKey = ProfileStore.StatHuMenqingKey, threshold = 10L, medalPrefix = "medal2_" },
            new AchievementDef { id = "pengpeng_silver", name = "碰碰胡", desc = "碰碰胡胡牌 10 次",
                category = AchievementCategory.Match, tier = AchievementTier.Silver,
                metric = AchievementMetric.HuPengpeng, metricKey = ProfileStore.StatHuPengpengKey, threshold = 10L, medalPrefix = "medal2_" },
            new AchievementDef { id = "qianggang_silver", name = "抢杠", desc = "抢杠胡牌 3 次",
                category = AchievementCategory.Match, tier = AchievementTier.Silver,
                metric = AchievementMetric.HuQianggang, metricKey = ProfileStore.StatHuQianggangKey, threshold = 3L, medalPrefix = "medal2_" },
            new AchievementDef { id = "hunyise_gold", name = "混一色", desc = "混一色胡牌 5 次",
                category = AchievementCategory.Match, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_hunyise_hu", threshold = 5L, medalPrefix = "medal2_" },
            new AchievementDef { id = "gangshang_gold", name = "杠上开花", desc = "杠上开花胡牌 3 次",
                category = AchievementCategory.Match, tier = AchievementTier.Gold,
                metric = AchievementMetric.HuGangshang, metricKey = ProfileStore.StatHuGangshangKey, threshold = 3L, medalPrefix = "medal2_" },
            new AchievementDef { id = "haidilao_gold", name = "海底捞", desc = "海底捞月胡牌 2 次",
                category = AchievementCategory.Match, tier = AchievementTier.Gold,
                metric = AchievementMetric.HuHaidilao, metricKey = ProfileStore.StatHuHaidilaoKey, threshold = 2L, medalPrefix = "medal2_" },
            new AchievementDef { id = "miaoshou_diamond", name = "妙手回春", desc = "单局一度落后第 2 名 3000 万豆以上、最终以第一名获胜 1 次",
                category = AchievementCategory.Match, tier = AchievementTier.Diamond,
                metric = AchievementMetric.MiaoshouWins, metricKey = ProfileStore.StatMiaoshouWinsKey, threshold = 1L, medalPrefix = "medal2_" },

            // ---------- 第二组·财富类（6） ----------
            new AchievementDef { id = "kaiyuan_bronze", name = "开源", desc = "首次完成任意一笔充值",
                category = AchievementCategory.Wealth, tier = AchievementTier.Bronze,
                metric = AchievementMetric.TotalRechargeCents, metricKey = ProfileStore.StatTotalRechargeCentsKey, threshold = 1L, medalPrefix = "medal2_" },
            new AchievementDef { id = "jieliu_bronze", name = "节流", desc = "连续 10 局单局输豆不超过底分 ×2",
                category = AchievementCategory.Wealth, tier = AchievementTier.Bronze,
                metric = AchievementMetric.JieliuStreak, metricKey = ProfileStore.StatJieliuStreakKey, threshold = 10L, medalPrefix = "medal2_" },
            new AchievementDef { id = "heqi_silver", name = "和气生财", desc = "连续 7 天登录且每天至少完成 1 局",
                category = AchievementCategory.Wealth, tier = AchievementTier.Silver,
                metric = AchievementMetric.LoginPlayStreak, metricKey = ProfileStore.StatLoginPlayStreakKey, threshold = 7L, medalPrefix = "medal2_" },
            new AchievementDef { id = "rijin_gold", name = "日进斗金", desc = "单日净赢 1000 万豆",
                category = AchievementCategory.Wealth, tier = AchievementTier.Gold,
                metric = AchievementMetric.BestDayNetBeans, metricKey = ProfileStore.StatBestDayNetKey, threshold = 10000000L, medalPrefix = "medal2_" },
            new AchievementDef { id = "yaochan_gold", name = "腰缠万贯", desc = "持有欢乐豆达到 10 亿",
                category = AchievementCategory.Wealth, tier = AchievementTier.Gold,
                metric = AchievementMetric.CurrentBeans, metricKey = ProfileStore.BeansKey, threshold = 1000000000L, medalPrefix = "medal2_" },
            new AchievementDef { id = "dianshi_diamond", name = "点石成金", desc = "累计赢得欢乐豆 100 亿",
                category = AchievementCategory.Wealth, tier = AchievementTier.Diamond,
                metric = AchievementMetric.TotalBeansEarned, metricKey = ProfileStore.StatTotalBeansEarnedKey, threshold = 10000000000L, medalPrefix = "medal2_" },

            // ---------- 第二组·社交类（6） ----------
            new AchievementDef { id = "guangjie_bronze", name = "广结善缘", desc = "好友数量达到 10 人",
                category = AchievementCategory.Social, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatFriendCountKey, threshold = 10L, medalPrefix = "medal2_" },
            new AchievementDef { id = "chahua_bronze", name = "茶话会", desc = "在俱乐部房间完成 20 局",
                category = AchievementCategory.Social, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatClubRoomGamesKey, threshold = 20L, medalPrefix = "medal2_" },
            new AchievementDef { id = "rexinchang_bronze", name = "热心肠", desc = "累计赠送礼物 50 次",
                category = AchievementCategory.Social, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatTotalGiftsKey, threshold = 50L, medalPrefix = "medal2_" },
            new AchievementDef { id = "shitu_silver", name = "师徒情深", desc = "与师父/徒弟共同完成 10 局",
                category = AchievementCategory.Social, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatMasterGamesKey, threshold = 10L, medalPrefix = "medal2_" },
            new AchievementDef { id = "clubstar_silver", name = "俱乐部之星", desc = "俱乐部周贡献第一名 1 次",
                category = AchievementCategory.Social, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatClubWeeklyTopKey, threshold = 1L, medalPrefix = "medal2_" },
            new AchievementDef { id = "renqi_gold", name = "人气王", desc = "累计收到点赞 100 次",
                category = AchievementCategory.Social, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatTotalLikesKey, threshold = 100L, medalPrefix = "medal2_" },

            // ---------- 第二组·等级类（6） ----------
            new AchievementDef { id = "zhanlu_bronze", name = "崭露头角", desc = "赛季段位达到黄金",
                category = AchievementCategory.Rank, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatSeasonRankTierKey, threshold = 3L, medalPrefix = "medal2_" },
            new AchievementDef { id = "luhuo_silver", name = "炉火纯青", desc = "赛季段位达到铂金",
                category = AchievementCategory.Rank, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatSeasonRankTierKey, threshold = 4L, medalPrefix = "medal2_" },
            new AchievementDef { id = "dengfeng_gold", name = "登峰造极", desc = "赛季段位达到大师",
                category = AchievementCategory.Rank, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatSeasonRankTierKey, threshold = 6L, medalPrefix = "medal2_" },
            new AchievementDef { id = "chushen_diamond", name = "出神入化", desc = "赛季段位达到宗师",
                category = AchievementCategory.Rank, tier = AchievementTier.Diamond,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatSeasonRankTierKey, threshold = 7L, medalPrefix = "medal2_" },
            new AchievementDef { id = "fanpu_diamond", name = "返璞归真", desc = "累计完成对局 5000 局",
                category = AchievementCategory.Rank, tier = AchievementTier.Diamond,
                metric = AchievementMetric.GamesPlayed, metricKey = ProfileStore.FenKongGamesKey, threshold = 5000L, medalPrefix = "medal2_" },
            new AchievementDef { id = "zongshi_diamond", name = "麻将宗师", desc = "赛季段位达到王者并保持 7 天",
                category = AchievementCategory.Rank, tier = AchievementTier.Diamond,
                metric = AchievementMetric.Virtual, metricKey = ProfileStore.StatSeasonKingDaysKey, threshold = 7L, medalPrefix = "medal2_" },

            // ---------- 第二组·特殊（4） ----------
            new AchievementDef { id = "lucky_bronze", name = "幸运儿", desc = "单局自摸 2 次",
                category = AchievementCategory.Special, tier = AchievementTier.Bronze,
                metric = AchievementMetric.GamesWith2PlusZimo, metricKey = ProfileStore.StatGames2ZimoKey, threshold = 1L, medalPrefix = "medal2_" },
            new AchievementDef { id = "evergreen_silver", name = "常青树", desc = "累计登录 365 天",
                category = AchievementCategory.Special, tier = AchievementTier.Silver,
                metric = AchievementMetric.TotalLoginDays, metricKey = ProfileStore.StatLoginDaysKey, threshold = 365L, medalPrefix = "medal2_" },
            new AchievementDef { id = "comeback2_gold", name = "绝地反击", desc = "单局先被胡 2 次、最终仍以第一名获胜",
                category = AchievementCategory.Special, tier = AchievementTier.Gold,
                metric = AchievementMetric.Comeback2Wins, metricKey = ProfileStore.StatComeback2WinsKey, threshold = 1L, medalPrefix = "medal2_" },
            new AchievementDef { id = "tianxuan_diamond", name = "天选之人", desc = "起手听牌并胡牌（天听/地听）1 次",
                category = AchievementCategory.Special, tier = AchievementTier.Diamond,
                metric = AchievementMetric.TianxuanWins, metricKey = ProfileStore.StatTianxuanWinsKey, threshold = 1L, medalPrefix = "medal2_" },
        };

        /// <summary>全部成就定义（只读，共 60 条：前 30 条顺序与 MEDAL_ART.md 一致，后 30 条与 MEDAL_ART2.md 一致）。</summary>
        public static IReadOnlyList<AchievementDef> All { get { return Defs; } }

        /// <summary>成就总数。</summary>
        public static int TotalCount { get { return Defs.Length; } }

        /// <summary>按 id 查定义，未知 id 返回 null。</summary>
        public static AchievementDef Find(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < Defs.Length; i++)
                if (Defs[i].id == id) return Defs[i];
            return null;
        }

        /// <summary>该成就是否已解锁（未知 id 返回 false）。</summary>
        public static bool IsUnlocked(string id)
        {
            if (Find(id) == null) return false;
            return PlayerPrefs.GetInt(UnlockKeyPrefix + id, 0) == 1;
        }

        /// <summary>已解锁成就数。</summary>
        public static int UnlockedCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < Defs.Length; i++)
                    if (PlayerPrefs.GetInt(UnlockKeyPrefix + Defs[i].id, 0) == 1) n++;
                return n;
            }
        }

        /// <summary>取某条成就当前指标值；virtual 指标没有现成统计，返回 -1。
        /// profile 为 null 时用一个新的 ProfileStore（只读属性，安全）。</summary>
        public static long CurrentValue(AchievementDef def, ProfileStore profile)
        {
            if (def == null) return -1L;
            if (profile == null) profile = new ProfileStore();
            switch (def.metric)
            {
                case AchievementMetric.GamesPlayed:
                    return PlayerPrefs.GetInt(ProfileStore.FenKongGamesKey, 0);
                case AchievementMetric.CurrentWinStreak:
                    return PlayerPrefs.GetInt(ProfileStore.FenKongWinsKey, 0);
                case AchievementMetric.CurrentBeans:
                    return profile.Beans;
                case AchievementMetric.AccountLevel:
                    return profile.Level;
                case AchievementMetric.TotalHu:
                    return profile.TotalHu;
                case AchievementMetric.TotalGang:
                    return profile.TotalGang;
                case AchievementMetric.TotalZimo:
                    return profile.TotalZimo;
                case AchievementMetric.TotalBeansEarned:
                    return profile.TotalBeansEarned;
                case AchievementMetric.TotalCheckinDays:
                    return profile.TotalCheckinDays;
                case AchievementMetric.TotalAdsWatched:
                    return profile.TotalAdsWatched;
                case AchievementMetric.TotalShares:
                    return profile.TotalShares;
                case AchievementMetric.TotalRechargeCents:
                    return profile.TotalRechargeCents;
                case AchievementMetric.VeteranComposite:
                    // 注册满 365 天且累计对局 >= 1000 才算达成（返回 1），否则 0。
                    return (profile.AccountAgeDays >= 365
                        && PlayerPrefs.GetInt(ProfileStore.FenKongGamesKey, 0) >= 1000) ? 1L : 0L;
                case AchievementMetric.TotalWins:
                    return profile.TotalWins;
                case AchievementMetric.HuQixiaodui:
                    return profile.HuQixiaodui;
                case AchievementMetric.HuQingyise:
                    return profile.HuQingyise;
                case AchievementMetric.HuDuanyao:
                    return profile.HuDuanyao;
                case AchievementMetric.HuMenqing:
                    return profile.HuMenqing;
                case AchievementMetric.HuPengpeng:
                    return profile.HuPengpeng;
                case AchievementMetric.HuQianggang:
                    return profile.HuQianggang;
                case AchievementMetric.HuGangshang:
                    return profile.HuGangshang;
                case AchievementMetric.HuHaidilao:
                    return profile.HuHaidilao;
                case AchievementMetric.ComebackWins:
                    return profile.ComebackWins;
                case AchievementMetric.PerfectGames:
                    return profile.PerfectGames;
                case AchievementMetric.MiaoshouWins:
                    return profile.MiaoshouWins;
                case AchievementMetric.Comeback2Wins:
                    return profile.Comeback2Wins;
                case AchievementMetric.GamesWith2PlusZimo:
                    return profile.GamesWith2PlusZimo;
                case AchievementMetric.TianxuanWins:
                    return profile.TianxuanWins;
                case AchievementMetric.TotalLoginDays:
                    return profile.TotalLoginDays;
                case AchievementMetric.LoginPlayStreak:
                    return profile.LoginPlayStreak;
                case AchievementMetric.JieliuStreak:
                    return profile.JieliuStreak;
                case AchievementMetric.BestDayNetBeans:
                    return profile.BestDayNetBeans;
                case AchievementMetric.TotalChatSent:
                    return profile.TotalChatSent;
                case AchievementMetric.NewbieComposite:
                    // 教程完成（cy_tutorial_done，Tutorial.Finish 写）且累计对局 >= 10。
                    return (profile.TutorialDone
                        && PlayerPrefs.GetInt(ProfileStore.FenKongGamesKey, 0) >= 10) ? 1L : 0L;
                default:
                    return -1L; // Virtual：暂无现成统计
            }
        }

        /// <summary>评估全部成就：把新达成的真实指标成就标记为已解锁，
        /// 返回本次新解锁的定义列表（没有新解锁时返回空列表）。
        /// virtual 指标一律跳过，绝不凭空解锁。已解锁的不重复返回、不回退。
        /// 建议在每局结算后（ProfileStore.SaveFenKong 之后）调用一次。</summary>
        public static List<AchievementDef> Evaluate(ProfileStore profile)
        {
            var newly = new List<AchievementDef>();
            if (profile == null) profile = new ProfileStore();
            for (int i = 0; i < Defs.Length; i++)
            {
                var def = Defs[i];
                if (def.IsVirtual) continue;
                if (IsUnlocked(def.id)) continue;
                if (CurrentValue(def, profile) >= def.threshold)
                {
                    PlayerPrefs.SetInt(UnlockKeyPrefix + def.id, 1);
                    newly.Add(def);
                }
            }
            if (newly.Count > 0) PlayerPrefs.Save();
            return newly;
        }

        /// <summary>无参版 Evaluate：内部新建 ProfileStore 读取当前档案。</summary>
        public static List<AchievementDef> Evaluate()
        {
            return Evaluate(new ProfileStore());
        }
    }
}
