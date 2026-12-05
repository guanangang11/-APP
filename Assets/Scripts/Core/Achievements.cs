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
    /// 前四项是 ProfileStore 现有统计，能真实判定；
    /// Virtual 表示该指标目前没有任何现成统计在记，Evaluate() 一律跳过、
    /// 绝不解锁，等后续补上对应统计后再把指标切到真实来源（见文末说明）。</summary>
    public enum AchievementMetric
    {
        GamesPlayed,      // 累计对局：PlayerPrefs[ProfileStore.FenKongGamesKey]（FenKong.GamesPlayed 的持久化值）
        CurrentWinStreak, // 当前连胜：PlayerPrefs[ProfileStore.FenKongWinsKey]（存的是 FenKong.ConsecutiveWins，不是累计胜场）
        CurrentBeans,     // 当前持有豆子：ProfileStore.Beans
        AccountLevel,     // 账号等级：ProfileStore.Level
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
    /// 阈值用勋章文档的建议值。第二组里只有 yaochan_gold（当前豆子）和
    /// fanpu_diamond（累计对局）能用现有统计真实判定，其余 28 条同样标 virtual；
    /// 两组合计可判定 6 条，其余 54 条等累计统计补齐后再切真实来源（见 ACH_DEF2_158.md）。
    /// 解锁状态存 PlayerPrefs：cy_ach_&lt;id&gt; == 1 表示已解锁，解锁后不回退。
    /// 只依赖 ProfileStore 已有 API 与它公开的统计键常量，不引入新统计：
    /// - 累计对局读 ProfileStore.FenKongGamesKey（SaveFenKong 写入的 GamesPlayed）；
    /// - 当前连胜读 ProfileStore.FenKongWinsKey（SaveFenKong 写入的 ConsecutiveWins）；
    ///   注意这个键存的不是累计胜场，所以「胜场」成就不能用它判定，已标 virtual；
    /// - 豆子/等级直接读 ProfileStore.Beans / ProfileStore.Level。
    /// 其余指标（胡牌/杠牌/自摸/特殊牌型次数、累计胜场、累计赢豆、签到、广告累计、
    /// 分享、好友、聊天、表情、送礼、俱乐部、师徒、VIP 等级、赛季段位、排行名次、
    /// 注册天数、累计充值、单局事件类）目前都没有现成统计，全部标 virtual，
    /// Evaluate() 跳过不判，清单见 hidden_files/ACHIEVEMENTS_CORE.md。</summary>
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
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_hu", threshold = 50L },
            new AchievementDef { id = "wins_silver", name = "胜场", desc = "累计胜场（第一名）100 场",
                category = AchievementCategory.Match, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_wins", threshold = 100L },
            new AchievementDef { id = "gang_silver", name = "杠牌", desc = "累计杠牌 100 次",
                category = AchievementCategory.Match, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_gang", threshold = 100L },
            new AchievementDef { id = "streak_gold", name = "连胜", desc = "达成 5 连胜",
                category = AchievementCategory.Match, tier = AchievementTier.Gold,
                metric = AchievementMetric.CurrentWinStreak, metricKey = ProfileStore.FenKongWinsKey, threshold = 5L },
            new AchievementDef { id = "zimo_gold", name = "自摸", desc = "累计自摸 30 次",
                category = AchievementCategory.Match, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_zimo", threshold = 30L },
            new AchievementDef { id = "qixiaodui_diamond", name = "七小对", desc = "累计七小对胡牌 10 次",
                category = AchievementCategory.Match, tier = AchievementTier.Diamond,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_qixiaodui", threshold = 10L },
            new AchievementDef { id = "qingyise_diamond", name = "清一色", desc = "累计清一色胡牌 10 次",
                category = AchievementCategory.Match, tier = AchievementTier.Diamond,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_qingyise", threshold = 10L },

            // ---------- 财富类（6） ----------
            new AchievementDef { id = "beans_bronze", name = "豆子", desc = "累计赢得欢乐豆 1 亿",
                category = AchievementCategory.Wealth, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_beans_earned", threshold = 100000000L },
            new AchievementDef { id = "checkin_bronze", name = "签到达人", desc = "累计签到 30 天",
                category = AchievementCategory.Wealth, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_checkin_days", threshold = 30L },
            new AchievementDef { id = "ad_silver", name = "广告达人", desc = "累计观看激励广告 50 次",
                category = AchievementCategory.Wealth, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_ads_watched", threshold = 50L },
            new AchievementDef { id = "share_silver", name = "分享达人", desc = "累计分享 20 次",
                category = AchievementCategory.Wealth, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_shares", threshold = 20L },
            new AchievementDef { id = "rich_gold", name = "富翁", desc = "持有欢乐豆达到 10 亿",
                category = AchievementCategory.Wealth, tier = AchievementTier.Gold,
                metric = AchievementMetric.CurrentBeans, metricKey = ProfileStore.BeansKey, threshold = 1000000000L },
            new AchievementDef { id = "recharge_gold", name = "充值", desc = "累计充值满 $9.99",
                category = AchievementCategory.Wealth, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_recharge_cents", threshold = 999L },

            // ---------- 社交类（6） ----------
            new AchievementDef { id = "friends_bronze", name = "好友", desc = "好友数量达到 10 人",
                category = AchievementCategory.Social, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = "virtual_friend_count", threshold = 10L },
            new AchievementDef { id = "chat_bronze", name = "话痨", desc = "累计发送聊天/快捷语 500 条",
                category = AchievementCategory.Social, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_chat_sent", threshold = 500L },
            new AchievementDef { id = "emote_silver", name = "表情包", desc = "累计发送表情 200 次",
                category = AchievementCategory.Social, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_emotes_sent", threshold = 200L },
            new AchievementDef { id = "gift_silver", name = "送礼", desc = "累计赠送礼物 50 次",
                category = AchievementCategory.Social, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_gifts_sent", threshold = 50L },
            new AchievementDef { id = "club_gold", name = "俱乐部", desc = "加入俱乐部并累计活跃 30 天",
                category = AchievementCategory.Social, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = "virtual_club_active_days", threshold = 30L },
            new AchievementDef { id = "master_diamond", name = "师父", desc = "累计带 10 名徒弟各完成 10 局",
                category = AchievementCategory.Social, tier = AchievementTier.Diamond,
                metric = AchievementMetric.Virtual, metricKey = "virtual_apprentices_graduated", threshold = 10L },

            // ---------- 等级类（6） ----------
            new AchievementDef { id = "newbie_bronze", name = "新秀毕业", desc = "完成新手引导并打满 10 局",
                category = AchievementCategory.Rank, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = "virtual_tutorial_done_and_games_10", threshold = 1L },
            new AchievementDef { id = "level_silver", name = "等级", desc = "账号等级达到 20 级",
                category = AchievementCategory.Rank, tier = AchievementTier.Silver,
                metric = AchievementMetric.AccountLevel, metricKey = ProfileStore.LevelKey, threshold = 20L },
            new AchievementDef { id = "vip_gold", name = "VIP", desc = "达到 VIP 5",
                category = AchievementCategory.Rank, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = "virtual_vip_level", threshold = 5L },
            new AchievementDef { id = "season_gold", name = "赛季", desc = "任意赛季段位达到黄金",
                category = AchievementCategory.Rank, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = "virtual_season_rank_gold", threshold = 1L },
            new AchievementDef { id = "rank_diamond", name = "排行", desc = "排行榜进入全服前 100 名",
                category = AchievementCategory.Rank, tier = AchievementTier.Diamond,
                metric = AchievementMetric.Virtual, metricKey = "virtual_best_ranking", threshold = 1L },
            new AchievementDef { id = "veteran_diamond", name = "老玩家", desc = "注册满 365 天且累计对局 1000 局",
                category = AchievementCategory.Rank, tier = AchievementTier.Diamond,
                metric = AchievementMetric.Virtual, metricKey = "virtual_account_age_days_and_games_1000", threshold = 1L },

            // ---------- 特殊（4） ----------
            new AchievementDef { id = "first_hu_bronze", name = "首胡", desc = "第一次胡牌",
                category = AchievementCategory.Special, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_hu", threshold = 1L },
            new AchievementDef { id = "first_gang_silver", name = "首杠", desc = "第一次杠牌",
                category = AchievementCategory.Special, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_gang", threshold = 1L },
            new AchievementDef { id = "comeback_gold", name = "逆风翻盘", desc = "单局一度净负、最终以第一名胡牌结束",
                category = AchievementCategory.Special, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = "virtual_comeback_wins", threshold = 1L },
            new AchievementDef { id = "perfect_diamond", name = "完美一局", desc = "单局打出封顶 8 番且第一名、全程未点炮",
                category = AchievementCategory.Special, tier = AchievementTier.Diamond,
                metric = AchievementMetric.Virtual, metricKey = "virtual_perfect_games", threshold = 1L },

            // ================= 第二组（30 条，对应 MEDAL_ART2.md 的 medal2_ 勋章） =================
            // 判定口径与第一组一致：能用现有统计（对局数/当前连胜/当前豆子/账号等级）判的用真实指标，
            // 其余一律 Virtual，metricKey 写将来要补的累计统计键名（命名沿用 ACHIEVEMENTS_CORE.md 的
            // virtual_* 口径；STATS_158.md 当时尚未产出，键名依赖见 hidden_files/ACH_DEF2_158.md）。
            // 段位阶梯统一用一个数值键 virtual_season_rank_tier：0 未定级 / 1 青铜 / 2 白银 /
            // 3 黄金 / 4 铂金 / 5 钻石 / 6 大师 / 7 宗师 / 8 王者。

            // ---------- 第二组·对局类（8） ----------
            new AchievementDef { id = "duanyao_bronze", name = "断幺", desc = "以断幺九胡牌 5 次",
                category = AchievementCategory.Match, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_duanyao_hu", threshold = 5L, medalPrefix = "medal2_" },
            new AchievementDef { id = "menqing_silver", name = "门清", desc = "门清胡牌 10 次",
                category = AchievementCategory.Match, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_menqing_hu", threshold = 10L, medalPrefix = "medal2_" },
            new AchievementDef { id = "pengpeng_silver", name = "碰碰胡", desc = "碰碰胡胡牌 10 次",
                category = AchievementCategory.Match, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_pengpeng_hu", threshold = 10L, medalPrefix = "medal2_" },
            new AchievementDef { id = "qianggang_silver", name = "抢杠", desc = "抢杠胡牌 3 次",
                category = AchievementCategory.Match, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_qianggang_hu", threshold = 3L, medalPrefix = "medal2_" },
            new AchievementDef { id = "hunyise_gold", name = "混一色", desc = "混一色胡牌 5 次",
                category = AchievementCategory.Match, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_hunyise_hu", threshold = 5L, medalPrefix = "medal2_" },
            new AchievementDef { id = "gangshang_gold", name = "杠上开花", desc = "杠上开花胡牌 3 次",
                category = AchievementCategory.Match, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_gangshang_hu", threshold = 3L, medalPrefix = "medal2_" },
            new AchievementDef { id = "haidilao_gold", name = "海底捞", desc = "海底捞月胡牌 2 次",
                category = AchievementCategory.Match, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_haidilao_hu", threshold = 2L, medalPrefix = "medal2_" },
            new AchievementDef { id = "miaoshou_diamond", name = "妙手回春", desc = "单局一度落后第 2 名 3000 万豆以上、最终以第一名获胜 1 次",
                category = AchievementCategory.Match, tier = AchievementTier.Diamond,
                metric = AchievementMetric.Virtual, metricKey = "virtual_miaoshou_wins", threshold = 1L, medalPrefix = "medal2_" },

            // ---------- 第二组·财富类（6） ----------
            new AchievementDef { id = "kaiyuan_bronze", name = "开源", desc = "首次完成任意一笔充值",
                category = AchievementCategory.Wealth, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_recharge_cents", threshold = 1L, medalPrefix = "medal2_" },
            new AchievementDef { id = "jieliu_bronze", name = "节流", desc = "连续 10 局单局输豆不超过底分 ×2",
                category = AchievementCategory.Wealth, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = "virtual_jieliu_streak_games", threshold = 10L, medalPrefix = "medal2_" },
            new AchievementDef { id = "heqi_silver", name = "和气生财", desc = "连续 7 天登录且每天至少完成 1 局",
                category = AchievementCategory.Wealth, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = "virtual_login_play_streak_days", threshold = 7L, medalPrefix = "medal2_" },
            new AchievementDef { id = "rijin_gold", name = "日进斗金", desc = "单日净赢 1000 万豆",
                category = AchievementCategory.Wealth, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = "virtual_best_day_net_beans", threshold = 10000000L, medalPrefix = "medal2_" },
            new AchievementDef { id = "yaochan_gold", name = "腰缠万贯", desc = "持有欢乐豆达到 10 亿",
                category = AchievementCategory.Wealth, tier = AchievementTier.Gold,
                metric = AchievementMetric.CurrentBeans, metricKey = ProfileStore.BeansKey, threshold = 1000000000L, medalPrefix = "medal2_" },
            new AchievementDef { id = "dianshi_diamond", name = "点石成金", desc = "累计赢得欢乐豆 100 亿",
                category = AchievementCategory.Wealth, tier = AchievementTier.Diamond,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_beans_earned", threshold = 10000000000L, medalPrefix = "medal2_" },

            // ---------- 第二组·社交类（6） ----------
            new AchievementDef { id = "guangjie_bronze", name = "广结善缘", desc = "好友数量达到 10 人",
                category = AchievementCategory.Social, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = "virtual_friend_count", threshold = 10L, medalPrefix = "medal2_" },
            new AchievementDef { id = "chahua_bronze", name = "茶话会", desc = "在俱乐部房间完成 20 局",
                category = AchievementCategory.Social, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = "virtual_club_room_games", threshold = 20L, medalPrefix = "medal2_" },
            new AchievementDef { id = "rexinchang_bronze", name = "热心肠", desc = "累计赠送礼物 50 次",
                category = AchievementCategory.Social, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_gifts_sent", threshold = 50L, medalPrefix = "medal2_" },
            new AchievementDef { id = "shitu_silver", name = "师徒情深", desc = "与师父/徒弟共同完成 10 局",
                category = AchievementCategory.Social, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = "virtual_master_games_together", threshold = 10L, medalPrefix = "medal2_" },
            new AchievementDef { id = "clubstar_silver", name = "俱乐部之星", desc = "俱乐部周贡献第一名 1 次",
                category = AchievementCategory.Social, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = "virtual_club_weekly_top_count", threshold = 1L, medalPrefix = "medal2_" },
            new AchievementDef { id = "renqi_gold", name = "人气王", desc = "累计收到点赞 100 次",
                category = AchievementCategory.Social, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_likes_received", threshold = 100L, medalPrefix = "medal2_" },

            // ---------- 第二组·等级类（6） ----------
            new AchievementDef { id = "zhanlu_bronze", name = "崭露头角", desc = "赛季段位达到黄金",
                category = AchievementCategory.Rank, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = "virtual_season_rank_tier", threshold = 3L, medalPrefix = "medal2_" },
            new AchievementDef { id = "luhuo_silver", name = "炉火纯青", desc = "赛季段位达到铂金",
                category = AchievementCategory.Rank, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = "virtual_season_rank_tier", threshold = 4L, medalPrefix = "medal2_" },
            new AchievementDef { id = "dengfeng_gold", name = "登峰造极", desc = "赛季段位达到大师",
                category = AchievementCategory.Rank, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = "virtual_season_rank_tier", threshold = 6L, medalPrefix = "medal2_" },
            new AchievementDef { id = "chushen_diamond", name = "出神入化", desc = "赛季段位达到宗师",
                category = AchievementCategory.Rank, tier = AchievementTier.Diamond,
                metric = AchievementMetric.Virtual, metricKey = "virtual_season_rank_tier", threshold = 7L, medalPrefix = "medal2_" },
            new AchievementDef { id = "fanpu_diamond", name = "返璞归真", desc = "累计完成对局 5000 局",
                category = AchievementCategory.Rank, tier = AchievementTier.Diamond,
                metric = AchievementMetric.GamesPlayed, metricKey = ProfileStore.FenKongGamesKey, threshold = 5000L, medalPrefix = "medal2_" },
            new AchievementDef { id = "zongshi_diamond", name = "麻将宗师", desc = "赛季段位达到王者并保持 7 天",
                category = AchievementCategory.Rank, tier = AchievementTier.Diamond,
                metric = AchievementMetric.Virtual, metricKey = "virtual_season_rank_king_days", threshold = 7L, medalPrefix = "medal2_" },

            // ---------- 第二组·特殊（4） ----------
            new AchievementDef { id = "lucky_bronze", name = "幸运儿", desc = "单局自摸 2 次",
                category = AchievementCategory.Special, tier = AchievementTier.Bronze,
                metric = AchievementMetric.Virtual, metricKey = "virtual_games_with_2plus_zimo", threshold = 1L, medalPrefix = "medal2_" },
            new AchievementDef { id = "evergreen_silver", name = "常青树", desc = "累计登录 365 天",
                category = AchievementCategory.Special, tier = AchievementTier.Silver,
                metric = AchievementMetric.Virtual, metricKey = "virtual_total_login_days", threshold = 365L, medalPrefix = "medal2_" },
            new AchievementDef { id = "comeback2_gold", name = "绝地反击", desc = "单局先被胡 2 次、最终仍以第一名获胜",
                category = AchievementCategory.Special, tier = AchievementTier.Gold,
                metric = AchievementMetric.Virtual, metricKey = "virtual_comeback2_wins", threshold = 1L, medalPrefix = "medal2_" },
            new AchievementDef { id = "tianxuan_diamond", name = "天选之人", desc = "起手听牌并胡牌（天听/地听）1 次",
                category = AchievementCategory.Special, tier = AchievementTier.Diamond,
                metric = AchievementMetric.Virtual, metricKey = "virtual_tianxuan_wins", threshold = 1L, medalPrefix = "medal2_" },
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
