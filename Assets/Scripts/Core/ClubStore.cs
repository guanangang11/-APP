using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>俱乐部成员角色。数值按权限从低到高排，方便用 &gt;= 比较
    /// （如 role &gt;= Admin 表示有管理权限）。</summary>
    public enum ClubRole
    {
        Guest = 0,   // 嘉宾：刚加入/观摩，无发言外权限
        Member = 1,  // 成员
        Admin = 2,   // 管理：可改公告
        Owner = 3,   // 会长：可改公告、任免角色、转让会长
    }

    /// <summary>俱乐部成员（JsonUtility 序列化，只用公共字段）。</summary>
    [Serializable]
    public class ClubMember
    {
        public string name;
        public int role;            // ClubRole 的 int 值
        public long contribution;   // 贡献值（对局/活动累积，long 防溢出，与豆子量级惯例一致）
        public bool isSelf;         // 是否玩家本人（本地模型里有且只有一个 true）
    }

    /// <summary>一个俱乐部（JsonUtility 序列化，只用公共字段）。</summary>
    [Serializable]
    public class ClubData
    {
        public string id;           // 本地 id：自建为 "my"，示例 NPC 为 "npc_*"；联网后换服务端 id
        public string name;
        public string ownerName;    // 会长名字，与 members 里 role==Owner 的成员保持一致
        public int level;           // 俱乐部等级，从 1 起
        public string notice;       // 公告
        public List<ClubMember> members = new List<ClubMember>();
    }

    /// <summary>本地俱乐部数据模型（纯本地，不联网）。
    /// 玩家当前所属俱乐部整体用 JsonUtility 序列化成一个字符串存 PlayerPrefs
    /// （键 cy_club_json），跟 ProfileStore 的 cy_ 前缀惯例一致；每次变更后 Save()。
    /// 示例 NPC 俱乐部是代码内常量（仿 TaskStore/MailStore 的内置数据写法），
    /// 只供大厅展示，不落盘；加入时深拷贝一份成为玩家自己的存档，NPC 列表保持原样。
    /// 联网接法见 hidden_files/CLUB_CORE.md。</summary>
    public class ClubStore
    {
        public const string ClubKey = "cy_club_json";
        public const int MaxMembers = 50;

        /// <summary>玩家当前所属俱乐部；未加入任何俱乐部时为 null。</summary>
        public ClubData MyClub { get; private set; }
        public bool HasClub { get { return MyClub != null; } }

        public ClubStore() { Load(); }

        // ---------- 查询 ----------

        /// <summary>玩家本人在当前俱乐部里的成员记录；未加入时为 null。</summary>
        public ClubMember Self
        {
            get
            {
                if (MyClub == null) return null;
                foreach (var m in MyClub.members) if (m.isSelf) return m;
                return null;
            }
        }

        public ClubRole SelfRole
        {
            get { var s = Self; return s == null ? ClubRole.Guest : (ClubRole)s.role; }
        }

        public bool IsOwner { get { return SelfRole == ClubRole.Owner; } }
        public int MemberCount { get { return MyClub == null ? 0 : MyClub.members.Count; } }

        public ClubMember FindMember(string memberName)
        {
            if (MyClub == null || string.IsNullOrEmpty(memberName)) return null;
            foreach (var m in MyClub.members) if (m.name == memberName) return m;
            return null;
        }

        // ---------- 变更（成功后自动 Save，失败返回 false 且不改数据） ----------

        /// <summary>创建俱乐部，玩家当会长。已在俱乐部里时失败（先 Leave）。</summary>
        public bool CreateClub(string clubName, string playerName)
        {
            if (MyClub != null) return false;
            if (string.IsNullOrEmpty(clubName) || string.IsNullOrEmpty(playerName)) return false;
            MyClub = new ClubData
            {
                id = "my",
                name = clubName,
                ownerName = playerName,
                level = 1,
                notice = Localization.Get("欢迎加入") + clubName + Localization.Get("，祝大家把把胡牌！"),
                members = new List<ClubMember>
                {
                    new ClubMember { name = playerName, role = (int)ClubRole.Owner, contribution = 0, isSelf = true },
                },
            };
            Save();
            return true;
        }

        /// <summary>加入一个已有俱乐部（通常是 SampleClubs() 里的 NPC 俱乐部）。
        /// 传入对象会被深拷贝，改动不影响原对象。已在俱乐部里、人数已满时失败。</summary>
        public bool JoinClub(ClubData club, string playerName)
        {
            if (MyClub != null || club == null) return false;
            if (string.IsNullOrEmpty(playerName)) return false;
            if (club.members != null && club.members.Count >= MaxMembers) return false;
            MyClub = Clone(club);
            if (MyClub.members == null) MyClub.members = new List<ClubMember>();
            MyClub.members.Add(new ClubMember
            {
                name = playerName,
                role = (int)ClubRole.Member,
                contribution = 0,
                isSelf = true,
            });
            Save();
            return true;
        }

        /// <summary>按示例俱乐部 id 加入（大厅列表点进来走这个重载）。</summary>
        public bool JoinSampleClub(string sampleId, string playerName)
        {
            foreach (var c in SampleClubs()) if (c.id == sampleId) return JoinClub(c, playerName);
            return false;
        }

        /// <summary>退出当前俱乐部。本地模型只保留「我所属的俱乐部」一份记录，
        /// 退出即整份丢弃并清存档（HasClub 变 false）；会长退出后的顺位接任
        /// 是联网版服务端的职责，本地不保留已退出的俱乐部。未加入时返回 false。</summary>
        public bool LeaveClub()
        {
            if (MyClub == null) return false;
            MyClub = null;
            Save();
            return true;
        }

        /// <summary>任免成员角色。只有会长能操作；把别人设为 Owner 即转让会长
        /// （原会长降为 Admin）。不能改不存在的成员。</summary>
        public bool SetRole(string memberName, ClubRole role)
        {
            if (MyClub == null || !IsOwner) return false;
            var target = FindMember(memberName);
            if (target == null) return false;
            if (target.isSelf && role == ClubRole.Owner) return true; // 已经是会长，无操作
            if (role == ClubRole.Owner)
            {
                var self = Self;
                if (self != null && !target.isSelf) self.role = (int)ClubRole.Admin;
                target.role = (int)ClubRole.Owner;
                MyClub.ownerName = target.name;
            }
            else
            {
                if (target.isSelf) return false; // 会长不能给自己降职（先转让）
                target.role = (int)role;
            }
            Save();
            return true;
        }

        /// <summary>修改公告。需要管理以上权限（会长/管理）。</summary>
        public bool SetNotice(string notice)
        {
            if (MyClub == null) return false;
            if (SelfRole < ClubRole.Admin) return false;
            MyClub.notice = notice ?? "";
            Save();
            return true;
        }

        /// <summary>给成员加贡献值（结算/活动钩子调用；负数即扣减，不低于 0）。</summary>
        public bool AddContribution(string memberName, long amount)
        {
            var m = FindMember(memberName);
            if (m == null) return false;
            m.contribution = Math.Max(0L, m.contribution + amount);
            Save();
            return true;
        }

        // ---------- 存档 ----------

        /// <summary>把当前俱乐部写入 PlayerPrefs；未加入时清除该键。</summary>
        public void Save()
        {
            if (MyClub == null)
            {
                PlayerPrefs.DeleteKey(ClubKey);
            }
            else
            {
                PlayerPrefs.SetString(ClubKey, JsonUtility.ToJson(MyClub));
            }
            PlayerPrefs.Save();
        }

        /// <summary>从 PlayerPrefs 读回；无存档或存档损坏时 MyClub 为 null。</summary>
        public void Load()
        {
            MyClub = null;
            string s = PlayerPrefs.GetString(ClubKey, "");
            if (string.IsNullOrEmpty(s)) return;
            try
            {
                var c = JsonUtility.FromJson<ClubData>(s);
                if (c != null && c.members != null) MyClub = c;
            }
            catch (Exception)
            {
                MyClub = null; // 存档损坏不崩溃，按未加入处理
            }
        }

        private static ClubData Clone(ClubData src)
        {
            // 走 JsonUtility 往返做深拷贝，保证与存档格式完全一致。
            return JsonUtility.FromJson<ClubData>(JsonUtility.ToJson(src));
        }

        // ---------- 示例 NPC 俱乐部（大厅展示用，不落盘） ----------

        /// <summary>3 个示例 NPC 俱乐部，每次调用新建一份（调用方可安全改动返回值，
        /// JoinClub 内部还会再深拷贝一次）。成员复用项目既有机器人名字
        /// 川妹子/老茶客/幺鸡哥，其余为陪衬 NPC 名。</summary>
        public static List<ClubData> SampleClubs()
        {
            return new List<ClubData>
            {
                new ClubData
                {
                    id = "npc_tea",
                    name = "锦江茶社",
                    ownerName = "老茶客",
                    level = 5,
                    notice = "每日下午茶局准时开打，进社先喝茶后上桌。",
                    members = new List<ClubMember>
                    {
                        new ClubMember { name = "老茶客", role = (int)ClubRole.Owner, contribution = 98600 },
                        new ClubMember { name = "川妹子", role = (int)ClubRole.Admin, contribution = 75200 },
                        new ClubMember { name = "麻友老李", role = (int)ClubRole.Member, contribution = 41800 },
                        new ClubMember { name = "清一色阿芳", role = (int)ClubRole.Member, contribution = 36500 },
                        new ClubMember { name = "盖碗茶生", role = (int)ClubRole.Guest, contribution = 3200 },
                    },
                },
                new ClubData
                {
                    id = "npc_panda",
                    name = "熊猫麻将馆",
                    ownerName = "川妹子",
                    level = 3,
                    notice = "新手友好局，输赢都是欢乐豆，开心最重要。",
                    members = new List<ClubMember>
                    {
                        new ClubMember { name = "川妹子", role = (int)ClubRole.Owner, contribution = 66400 },
                        new ClubMember { name = "幺鸡哥", role = (int)ClubRole.Admin, contribution = 52100 },
                        new ClubMember { name = "滚滚团团", role = (int)ClubRole.Member, contribution = 28900 },
                        new ClubMember { name = "竹影青青", role = (int)ClubRole.Member, contribution = 19750 },
                    },
                },
                new ClubData
                {
                    id = "npc_night",
                    name = "夜猫子俱乐部",
                    ownerName = "幺鸡哥",
                    level = 2,
                    notice = "夜里十二点后最热闹，夜猫子们集合。",
                    members = new List<ClubMember>
                    {
                        new ClubMember { name = "幺鸡哥", role = (int)ClubRole.Owner, contribution = 47300 },
                        new ClubMember { name = "老茶客", role = (int)ClubRole.Guest, contribution = 8800 },
                        new ClubMember { name = "月下听牌", role = (int)ClubRole.Member, contribution = 15400 },
                    },
                },
            };
        }
    }
}
