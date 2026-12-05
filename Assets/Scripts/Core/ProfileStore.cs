using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Local profile + virtual currency. Beans/diamonds are virtual only,
    /// no real-money purchase of gambling credit, no cash-out.
    /// 经济数量级（2026-12-04 用户纠正）：原版豆子以万/亿为单位
    /// （REA 报告 §4.3/§5.2：propId 15 以亿发放，商品奖励 10亿/300亿），
    /// 起始豆 1 亿。豆子余额用 long（Int64）：85 亿已超 int32 上限 21.47 亿。
    /// PlayerPrefs 没有 GetLong，豆子用字符串存 long（见 GetLong/SetLong）。</summary>
    public class ProfileStore
    {
        public const string BeansKey = "cy_beans";
        public const string DiamondsKey = "cy_diamonds";
        public const string LevelKey = "cy_level";
        public const string NameKey = "cy_name";

        // 分控持久化键名（FenKong 跨局计数，重启不丢失）。
        public const string FenKongGamesKey = "cy_fk_games";
        public const string FenKongWinsKey = "cy_fk_wins";
        public const string FenKongLossesKey = "cy_fk_losses";

        // 豆子基线键名（分控 v2：首次进游戏的豆子数，之后固定不变）。
        public const string BeansBaselineKey = "cy_beans_baseline";

        // 累计统计键名（成就系统铺路，2026-12-06）：只增不改，跨局累计，重启不丢失。
        // 计数类用 int 存；金额类（赢豆/充值分/单局最大赢豆）用 long 字符串存（见 GetLong/SetLong）。
        public const string StatTotalHuKey = "cy_stat_hu";                    // 总胡牌数
        public const string StatTotalGangKey = "cy_stat_gang";                // 总杠数（直/弯/暗杠都算）
        public const string StatTotalZimoKey = "cy_stat_zimo";                // 总自摸数
        public const string StatTotalBeansEarnedKey = "cy_stat_beans_earned"; // 累计赢豆（只加正收益，long）
        public const string StatTotalCheckinKey = "cy_stat_checkin_days";     // 总签到天数
        public const string StatTotalAdsKey = "cy_stat_ads";                  // 累计看广告数（成功领奖才计）
        public const string StatTotalSharesKey = "cy_stat_shares";            // 累计分享数
        public const string StatTotalRechargeCentsKey = "cy_stat_recharge_cents"; // 累计充值额（美分，long）
        public const string RegisterDateKey = "cy_register_date";             // 注册日期 yyyy-MM-dd，首次写入后固定
        public const string StatMaxGameWinKey = "cy_stat_max_game_win";       // 单局最大赢豆（long）

        /// <summary>起始豆子：1 亿（原版量级，×10000 放大前是 10000）。</summary>
        public const long DefaultBeans = 100000000L;

        /// <summary>PlayerPrefs 没有 GetLong：long 用字符串存。
        /// 读：先读字符串；为空时读旧 int 键（老版本）并迁移；都没有时返回默认值。</summary>
        private static long GetLong(string key, long def)
        {
            string s = PlayerPrefs.GetString(key, "");
            if (!string.IsNullOrEmpty(s))
            {
                long v;
                if (long.TryParse(s, out v)) return v;
            }
            int old = PlayerPrefs.GetInt(key, -1);
            if (old >= 0)
            {
                SetLong(key, old);
                return old;
            }
            return def;
        }

        private static void SetLong(string key, long v)
        {
            PlayerPrefs.SetString(key, v.ToString());
            PlayerPrefs.Save();
        }

        /// <summary>豆子基线：首次进游戏时的豆子数，之后固定不变。
        /// 分控 v2 用它衡量玩家豆子的偏离，做赢一局输一局的均衡调节。
        /// 首次读取时以当前豆子数初始化（豆子为 0 时按默认 1 亿计，避免基线为 0）。
        /// 老玩家升级后首次进游戏的豆子数即为基线。</summary>
        public long BeansBaseline
        {
            get
            {
                long v = GetLong(BeansBaselineKey, -1);
                if (v < 0)
                {
                    v = Beans > 0 ? Beans : DefaultBeans;
                    SetLong(BeansBaselineKey, v);
                }
                return v;
            }
        }

        public long Beans { get { return GetLong(BeansKey, DefaultBeans); } }
        public int Diamonds { get { return PlayerPrefs.GetInt(DiamondsKey, 0); } }
        public int Level { get { return PlayerPrefs.GetInt(LevelKey, 1); } }
        public string PlayerName { get { return PlayerPrefs.GetString(NameKey, "川悦牌友"); } }

        public void AddBeans(long n) { SetLong(BeansKey, Math.Max(0L, Beans + n)); }
        public void SetBeans(long v) { SetLong(BeansKey, Math.Max(0L, v)); }
        public void AddDiamonds(int n) { PlayerPrefs.SetInt(DiamondsKey, Math.Max(0, Diamonds + n)); PlayerPrefs.Save(); }
        public void SetName(string n) { PlayerPrefs.SetString(NameKey, n); PlayerPrefs.Save(); }

        /// <summary>联网模式：服务端是权威账本，本地 PlayerPrefs 只做缓存展示。
        /// 每次服务端返回最新余额后调这里同步（豆子/钻石/等级/昵称），
        /// 本地模式不走这条路，本地账本仍是唯一依据。</summary>
        public void SyncCurrency(long beans, int diamonds)
        {
            SetBeans(beans);
            PlayerPrefs.SetInt(DiamondsKey, Math.Max(0, diamonds));
            PlayerPrefs.Save();
        }

        public void SetLevel(int lv) { PlayerPrefs.SetInt(LevelKey, Math.Max(1, lv)); PlayerPrefs.Save(); }

        public void SyncFromServer(UserDto u)
        {
            if (u == null) return;
            SyncCurrency(u.beans, u.diamonds);
            SetLevel(u.level);
            if (!string.IsNullOrEmpty(u.nickname)) SetName(u.nickname);
        }

        public void AddExp(int xp)
        {
            int lv = Level + xp / 100;
            PlayerPrefs.SetInt(LevelKey, lv);
            PlayerPrefs.Save();
        }

        /// <summary>分控跨局持久化：构造/开局时读，结算后写。</summary>
        public void LoadFenKong(Mahjong.FenKong fk)
        {
            fk.Restore(
                PlayerPrefs.GetInt(FenKongGamesKey, 0),
                PlayerPrefs.GetInt(FenKongWinsKey, 0),
                PlayerPrefs.GetInt(FenKongLossesKey, 0));
        }

        public void SaveFenKong(Mahjong.FenKong fk)
        {
            PlayerPrefs.SetInt(FenKongGamesKey, fk.GamesPlayed);
            PlayerPrefs.SetInt(FenKongWinsKey, fk.ConsecutiveWins);
            PlayerPrefs.SetInt(FenKongLossesKey, fk.ConsecutiveLosses);
            PlayerPrefs.Save();
        }

        // ===== 累计统计（成就系统数据源，2026-12-06）=====
        // 本节只做存储层：各业务点在事件发生时调 Add*/Record* 累加，
        // 成就判定读 Get*/属性。本节不被任何现有逻辑调用，接入点清单见 STATS_158 记录。

        private static int GetStatInt(string key) { return PlayerPrefs.GetInt(key, 0); }

        private static void AddStatInt(string key, int n)
        {
            if (n == 0) return;
            PlayerPrefs.SetInt(key, Math.Max(0, GetStatInt(key) + n));
            PlayerPrefs.Save();
        }

        /// <summary>总胡牌数（点炮胡+自摸都算，自摸另在 TotalZimo 里再计一次）。</summary>
        public int TotalHu { get { return GetStatInt(StatTotalHuKey); } }
        public void AddHu(int n = 1) { AddStatInt(StatTotalHuKey, n); }

        /// <summary>总杠数（直杠/弯杠/暗杠都算，被抢杠的弯杠也已成杠，照计）。</summary>
        public int TotalGang { get { return GetStatInt(StatTotalGangKey); } }
        public void AddGang(int n = 1) { AddStatInt(StatTotalGangKey, n); }

        /// <summary>总自摸数。</summary>
        public int TotalZimo { get { return GetStatInt(StatTotalZimoKey); } }
        public void AddZimo(int n = 1) { AddStatInt(StatTotalZimoKey, n); }

        /// <summary>累计赢豆：只累加正收益（结算净赢、任务/邮件/广告等到账不算，
        /// 口径＝对局结算里赢到的豆子）。用当前余额代替会白送（起始豆就是 1 亿），所以单独记。</summary>
        public long TotalBeansEarned { get { return GetLong(StatTotalBeansEarnedKey, 0L); } }
        public void AddBeansEarned(long n) { if (n > 0) SetLong(StatTotalBeansEarnedKey, TotalBeansEarned + n); }

        /// <summary>总签到天数（每次成功签到 +1，补签也算）。</summary>
        public int TotalCheckinDays { get { return GetStatInt(StatTotalCheckinKey); } }
        public void AddCheckinDay(int n = 1) { AddStatInt(StatTotalCheckinKey, n); }

        /// <summary>累计看广告数：只计成功领奖的次数（与 AdManager 的每日计数 cy_ad_count_* 分开，
        /// 那个按天清零，这个终身累计）。</summary>
        public int TotalAdsWatched { get { return GetStatInt(StatTotalAdsKey); } }
        public void AddAdsWatched(int n = 1) { AddStatInt(StatTotalAdsKey, n); }

        /// <summary>累计分享数（每次成功调起/完成分享 +1，口径由接入点定）。</summary>
        public int TotalShares { get { return GetStatInt(StatTotalSharesKey); } }
        public void AddShares(int n = 1) { AddStatInt(StatTotalSharesKey, n); }

        /// <summary>累计充值额（美分，long）：只计验单成功真正到账的订单金额。</summary>
        public long TotalRechargeCents { get { return GetLong(StatTotalRechargeCentsKey, 0L); } }
        public void AddRechargeCents(long cents) { if (cents > 0) SetLong(StatTotalRechargeCentsKey, TotalRechargeCents + cents); }

        /// <summary>注册日期（本地日期 yyyy-MM-dd）：首次读取时以今天写入，之后固定不变，
        /// 与 BeansBaseline 同样的懒初始化口径。老玩家升级后首次读取的那天即为注册日。</summary>
        public string RegisterDate
        {
            get
            {
                string s = PlayerPrefs.GetString(RegisterDateKey, "");
                if (string.IsNullOrEmpty(s))
                {
                    s = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                    PlayerPrefs.SetString(RegisterDateKey, s);
                    PlayerPrefs.Save();
                }
                return s;
            }
        }

        /// <summary>账号年龄（天）：今天减注册日期，自然日口径；解析失败或日期在未来时返回 0。</summary>
        public int AccountAgeDays
        {
            get
            {
                DateTime d;
                if (!DateTime.TryParseExact(RegisterDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                    return 0;
                int days = (DateTime.Now.Date - d.Date).Days;
                return Math.Max(0, days);
            }
        }

        /// <summary>单局最大赢豆：一局结算里真人玩家的最大净赢（long）。</summary>
        public long MaxSingleGameWinBeans { get { return GetLong(StatMaxGameWinKey, 0L); } }

        /// <summary>记录一局的赢豆：正数才参与——累计赢豆 += 本局赢豆，
        /// 且本局赢豆超过历史最大时刷新单局最大赢豆。一局只调一次（结算时）。</summary>
        public void RecordGameWin(long beans)
        {
            if (beans <= 0) return;
            AddBeansEarned(beans);
            if (beans > MaxSingleGameWinBeans) SetLong(StatMaxGameWinKey, beans);
        }
    }

    [Serializable]
    public class TaskDef
    {
        public string id; public string title; public string desc;
        public int target; public long rewardBeans; public int progress;
        public bool claimed;
        public bool Done { get { return progress >= target; } }
    }

    /// <summary>Daily tasks + achievements, driven by real gameplay events.
    /// 奖励已按原版量级 ×10000 放大（500 豆 → 500万豆，以此类推）。</summary>
    public class TaskStore
    {
        public List<TaskDef> Tasks { get; private set; }
        public TaskStore()
        {
            Tasks = new List<TaskDef>
            {
                new TaskDef { id="play1", title="对局达人", desc="完成 1 局血战到底", target=1, rewardBeans=5000000L },
                new TaskDef { id="play3", title="连战三局", desc="完成 3 局对局", target=3, rewardBeans=12000000L },
                new TaskDef { id="hu1", title="胡牌高手", desc="胡牌 1 次", target=1, rewardBeans=8000000L },
                new TaskDef { id="gang1", title="杠上开花", desc="杠牌 1 次", target=1, rewardBeans=8000000L },
                new TaskDef { id="win1", title="首胜", desc="赢下 1 局", target=1, rewardBeans=10000000L },
                new TaskDef { id="chajiao1", title="查叫高手", desc="查叫/查花猪赔付 1 次", target=1, rewardBeans=8000000L },
                new TaskDef { id="bankrupt1", title="东山再起", desc="触发 1 次破产保护", target=1, rewardBeans=20000000L },
            };
            Load();
        }
        public void Record(string evt)
        {
            foreach (var t in Tasks)
            {
                if (t.Done) continue;
                if (evt == "game" && (t.id == "play1" || t.id == "play3")) t.progress++;
                if (evt == "hu" && t.id == "hu1") t.progress++;
                if (evt == "gang" && t.id == "gang1") t.progress++;
                if (evt == "win" && t.id == "win1") t.progress++;
                if (evt == "chajiao" && t.id == "chajiao1") t.progress++;
                if (evt == "bankrupt" && t.id == "bankrupt1") t.progress++;
            }
            Save();
        }
        public bool Claim(TaskDef t, ProfileStore p)
        {
            if (!t.Done || t.claimed) return false;
            t.claimed = true; p.AddBeans(t.rewardBeans); Save(); return true;
        }
        private void Load()
        {
            foreach (var t in Tasks)
            {
                t.progress = PlayerPrefs.GetInt("task_" + t.id + "_p", 0);
                t.claimed = PlayerPrefs.GetInt("task_" + t.id + "_c", 0) == 1;
            }
        }
        private void Save()
        {
            foreach (var t in Tasks)
            {
                PlayerPrefs.SetInt("task_" + t.id + "_p", t.progress);
                PlayerPrefs.SetInt("task_" + t.id + "_c", t.claimed ? 1 : 0);
            }
            PlayerPrefs.Save();
        }
    }

    [Serializable]
    public class MailItem
    {
        public string id; public string title; public string body;
        public long rewardBeans; public bool read; public bool claimed;
    }

    public class MailStore
    {
        public List<MailItem> Mails { get; private set; }
        public MailStore()
        {
            Mails = new List<MailItem>
            {
                new MailItem { id="welcome", title="欢迎来到川悦麻将", body="新人见面礼，祝你把把胡牌！", rewardBeans=20000000L },
                new MailItem { id="daily", title="每日登录奖励", body="今日登录奖励已到账，请查收。", rewardBeans=10000000L },
            };
        }
        public int Unread { get { int n = 0; foreach (var m in Mails) if (!m.read) n++; return n; } }
        public bool Claim(MailItem m, ProfileStore p)
        {
            if (m.claimed) return false;
            m.claimed = true; m.read = true; p.AddBeans(m.rewardBeans); return true;
        }
    }
}
