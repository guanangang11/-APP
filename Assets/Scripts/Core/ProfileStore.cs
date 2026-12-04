using System;
using System.Collections.Generic;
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
