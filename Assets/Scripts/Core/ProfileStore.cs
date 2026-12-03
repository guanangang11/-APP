using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Local profile + virtual currency. Beans/diamonds are virtual only,
    /// no real-money purchase of gambling credit, no cash-out.</summary>
    public class ProfileStore
    {
        public const string BeansKey = "cy_beans";
        public const string DiamondsKey = "cy_diamonds";
        public const string LevelKey = "cy_level";
        public const string NameKey = "cy_name";

        public int Beans { get { return PlayerPrefs.GetInt(BeansKey, 10000); } }
        public int Diamonds { get { return PlayerPrefs.GetInt(DiamondsKey, 0); } }
        public int Level { get { return PlayerPrefs.GetInt(LevelKey, 1); } }
        public string PlayerName { get { return PlayerPrefs.GetString(NameKey, "川悦牌友"); } }

        public void AddBeans(int n) { PlayerPrefs.SetInt(BeansKey, Math.Max(0, Beans + n)); PlayerPrefs.Save(); }
        public void AddDiamonds(int n) { PlayerPrefs.SetInt(DiamondsKey, Math.Max(0, Diamonds + n)); PlayerPrefs.Save(); }
        public void SetName(string n) { PlayerPrefs.SetString(NameKey, n); PlayerPrefs.Save(); }

        public void AddExp(int xp)
        {
            int lv = Level + xp / 100;
            PlayerPrefs.SetInt(LevelKey, lv);
            PlayerPrefs.Save();
        }
    }

    [Serializable]
    public class TaskDef
    {
        public string id; public string title; public string desc;
        public int target; public int rewardBeans; public int progress;
        public bool claimed;
        public bool Done { get { return progress >= target; } }
    }

    /// <summary>Daily tasks + achievements, driven by real gameplay events.</summary>
    public class TaskStore
    {
        public List<TaskDef> Tasks { get; private set; }
        public TaskStore()
        {
            Tasks = new List<TaskDef>
            {
                new TaskDef { id="play1", title="对局达人", desc="完成 1 局血战到底", target=1, rewardBeans=500 },
                new TaskDef { id="play3", title="连战三局", desc="完成 3 局对局", target=3, rewardBeans=1200 },
                new TaskDef { id="hu1", title="胡牌高手", desc="胡牌 1 次", target=1, rewardBeans=800 },
                new TaskDef { id="gang1", title="杠上开花", desc="杠牌 1 次", target=1, rewardBeans=800 },
                new TaskDef { id="win1", title="首胜", desc="赢下 1 局", target=1, rewardBeans=1000 },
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
        public int rewardBeans; public bool read; public bool claimed;
    }

    public class MailStore
    {
        public List<MailItem> Mails { get; private set; }
        public MailStore()
        {
            Mails = new List<MailItem>
            {
                new MailItem { id="welcome", title="欢迎来到川悦麻将", body="新人见面礼，祝你把把胡牌！", rewardBeans=2000 },
                new MailItem { id="daily", title="每日登录奖励", body="今日登录奖励已到账，请查收。", rewardBeans=1000 },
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
