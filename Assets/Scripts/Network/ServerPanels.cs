using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChuanYue.App
{
    // ---------- 面板视图模型（UI 只认这一套，不直接碰 DTO / 本地 Store） ----------

    /// <summary>任务面板一行。在线时来自服务器（FromServer=true，进度/领取以服务器为准）；
    /// 离线或拉取失败时来自本地 TaskStore 或上次成功拉取的缓存快照。</summary>
    [Serializable]
    public class PanelTask
    {
        public string id;
        public string title;
        public string desc;
        public int target;
        public long rewardBeans;
        public int progress;
        public bool claimed;
        public bool FromServer;
        public bool Done { get { return progress >= target; } }
        public bool Claimable { get { return Done && !claimed; } }
    }

    /// <summary>邮件面板一行。服务器邮件 Id 形如 "srv_12"，ServerId 是 mails 表整数主键，
    /// 领取必须走强类型版 ClaimMailReward(long)；本地种子邮件 ServerId=0、FromServer=false。</summary>
    [Serializable]
    public class PanelMail
    {
        public string id;
        public long serverId;
        public string title;
        public string body;
        public long rewardBeans;
        public bool read;
        public bool claimed;
        public string createdAt;
        public bool FromServer;
        public bool Claimable { get { return !claimed && rewardBeans > 0; } }
    }

    /// <summary>排行榜一行。字段与 RankingRowDto 对齐（用户 id 字段在服务端叫 id）。</summary>
    [Serializable]
    public class PanelRankRow
    {
        public int rank;
        public string userId;
        public string nickname;
        public long beans;
        public int diamonds;
        public int level;
        public int games;
        public int wins;
    }

    /// <summary>本次返回数据的来源，面板可据此显示「离线数据」之类的小字。</summary>
    public enum PanelDataSource { Server, Cache, Local }

    /// <summary>任务 / 邮件 / 排行的数据层：在线走 ApiClient 强类型接口，
    /// 成功后写入内存缓存 + PlayerPrefs 快照；离线或失败时回退
    /// 「缓存快照与本地存档合并」（任务/邮件）或「缓存快照」（排行，本地无排行存档）。
    /// 合并规则：同一条目服务器版优先（进度、领取状态、奖励都以服务器为准），
    /// 只有本地有的条目（本地任务定义、欢迎/每日种子邮件）保留并排在服务器条目之后。
    /// 领取：服务器条目走服务器领取，成功后用响应里的 beans 直接对齐本地余额
    /// （服务器是权威账本）；本地条目走 TaskStore / MailStore 的原有领取路径。
    /// 所有回调都在主线程（ApiClient 的协程回调），可直接刷新 UI。
    /// 本类只管数据，不建任何 UI；Panels.cs 的对接点见 hidden_files/SERVERPANELS_158.md。</summary>
    public static class ServerPanels
    {
        private const string CacheTasksKey = "cy_serverpanels_tasks";
        private const string CacheMailsKey = "cy_serverpanels_mails";
        private const string CacheRanksBeansKey = "cy_serverpanels_ranks_beans";
        private const string CacheRanksWinsKey = "cy_serverpanels_ranks_wins";

        // 本地存档的共享实例：TaskStore 的 Claim 会把全部任务进度一起写回 PlayerPrefs，
        // 若 Panels 自己再 new 一个 TaskStore，两份内存副本互相覆盖进度。
        // 本地任务/邮件一律经这两个实例操作（记录里已注明 Panels 对接时要改走这里）。
        public static readonly TaskStore LocalTasks = new TaskStore();
        public static readonly MailStore LocalMails = new MailStore();

        private static List<PanelTask> _tasks;
        private static List<PanelMail> _mails;
        private static List<PanelRankRow> _ranksBeans;
        private static List<PanelRankRow> _ranksWins;

        public static PanelDataSource LastTasksSource { get; private set; }
        public static PanelDataSource LastMailsSource { get; private set; }
        public static PanelDataSource LastRanksSource { get; private set; }

        // ---------- 拉取：任务 ----------

        /// <summary>拉任务列表。在线先走服务器；失败/离线回退缓存+本地合并。回调必触发一次。</summary>
        public static void FetchTasks(Action<List<PanelTask>> cb)
        {
            if (GameModeManager.IsOnline)
            {
                ApiClient.GetTaskList((ok, dto) =>
                {
                    if (ok && dto != null && dto.tasks != null)
                    {
                        SaveDtoCache(CacheTasksKey, dto);
                        _tasks = MergeTasks(ServerTasks(dto), LocalTaskList());
                        LastTasksSource = PanelDataSource.Server;
                        cb(CopyTasks(_tasks));
                        return;
                    }
                    cb(FallbackTasks());
                });
            }
            else cb(FallbackTasks());
        }

        private static List<PanelTask> FallbackTasks()
        {
            var cached = LoadDtoCache<TaskListDto>(CacheTasksKey);
            if (cached != null && cached.tasks != null)
            {
                _tasks = MergeTasks(ServerTasks(cached), LocalTaskList());
                LastTasksSource = PanelDataSource.Cache;
            }
            else
            {
                _tasks = LocalTaskList();
                LastTasksSource = PanelDataSource.Local;
            }
            return CopyTasks(_tasks);
        }

        // ---------- 拉取：邮件 ----------

        /// <summary>拉邮件列表。在线先走服务器；失败/离线回退缓存+本地合并。回调必触发一次。</summary>
        public static void FetchMails(Action<List<PanelMail>> cb)
        {
            if (GameModeManager.IsOnline)
            {
                ApiClient.GetMailList((ok, dto) =>
                {
                    if (ok && dto != null && dto.mails != null)
                    {
                        SaveDtoCache(CacheMailsKey, dto);
                        _mails = MergeMails(ServerMails(dto), LocalMailList());
                        LastMailsSource = PanelDataSource.Server;
                        cb(CopyMails(_mails));
                        return;
                    }
                    cb(FallbackMails());
                });
            }
            else cb(FallbackMails());
        }

        private static List<PanelMail> FallbackMails()
        {
            var cached = LoadDtoCache<MailListDto>(CacheMailsKey);
            if (cached != null && cached.mails != null)
            {
                _mails = MergeMails(ServerMails(cached), LocalMailList());
                LastMailsSource = PanelDataSource.Cache;
            }
            else
            {
                _mails = LocalMailList();
                LastMailsSource = PanelDataSource.Local;
            }
            return CopyMails(_mails);
        }

        // ---------- 拉取：排行 ----------

        /// <summary>拉排行榜。by 只认 "wins"，其余一律按 "beans"（与 ApiClient 同口径）。
        /// 本地没有排行存档，回退只有缓存快照；无缓存时回调空表。回调必触发一次。</summary>
        public static void FetchRankings(string by, Action<List<PanelRankRow>> cb)
        {
            bool wins = by == "wins";
            if (GameModeManager.IsOnline)
            {
                ApiClient.GetRankingList(wins ? "wins" : "beans", (ok, dto) =>
                {
                    if (ok && dto != null && dto.rankings != null)
                    {
                        SaveDtoCache(wins ? CacheRanksWinsKey : CacheRanksBeansKey, dto);
                        var rows = ServerRanks(dto);
                        if (wins) _ranksWins = rows; else _ranksBeans = rows;
                        LastRanksSource = PanelDataSource.Server;
                        cb(CopyRanks(rows));
                        return;
                    }
                    cb(FallbackRanks(wins));
                });
            }
            else cb(FallbackRanks(wins));
        }

        private static List<PanelRankRow> FallbackRanks(bool wins)
        {
            var mem = wins ? _ranksWins : _ranksBeans;
            if (mem != null) { LastRanksSource = PanelDataSource.Cache; return CopyRanks(mem); }
            var cached = LoadDtoCache<RankingsDto>(wins ? CacheRanksWinsKey : CacheRanksBeansKey);
            if (cached != null && cached.rankings != null)
            {
                var rows = ServerRanks(cached);
                if (wins) _ranksWins = rows; else _ranksBeans = rows;
                LastRanksSource = PanelDataSource.Cache;
                return CopyRanks(rows);
            }
            LastRanksSource = PanelDataSource.Local;
            return new List<PanelRankRow>();
        }

        // ---------- 领取 ----------

        /// <summary>领取任务奖励。cb(ok, 实际到账豆子)。
        /// 服务器任务：ClaimTaskReward 成功后把缓存与内存里的该任务标为已领，
        /// 并用响应 beans 对齐 ProfileStore 余额（不再本地 AddBeans，避免双记账）。
        /// 本地任务：走 LocalTasks.Claim（内部 AddBeans + 存档）。</summary>
        public static void ClaimTask(PanelTask t, ProfileStore p, Action<bool, long> cb)
        {
            if (t == null || t.claimed || !t.Done) { cb(false, 0); return; }
            if (t.FromServer && GameModeManager.IsOnline)
            {
                ApiClient.ClaimTaskReward(t.id, (ok, dto) =>
                {
                    if (!ok || dto == null) { cb(false, 0); return; }
                    t.claimed = true;
                    MarkTaskClaimedInCache(t.id);
                    if (p != null && dto.beans > 0) p.SetBeans(dto.beans);
                    cb(true, dto.rewardBeans);
                });
                return;
            }
            var def = FindLocalTask(t.id);
            if (def == null) { cb(false, 0); return; }
            bool done = LocalTasks.Claim(def, p);
            if (done) { t.claimed = true; cb(true, def.rewardBeans); }
            else cb(false, 0);
        }

        /// <summary>领取邮件附件。cb(ok, 实际到账豆子)。
        /// 服务器邮件：ClaimMailReward(serverId) 强类型版（数字主键，Postgres 安全），
        /// 成功后同样用响应 beans 对齐余额。本地种子邮件走 LocalMails.Claim。</summary>
        public static void ClaimMail(PanelMail m, ProfileStore p, Action<bool, long> cb)
        {
            if (m == null || m.claimed) { cb(false, 0); return; }
            if (m.FromServer && GameModeManager.IsOnline)
            {
                ApiClient.ClaimMailReward(m.serverId, (ok, dto) =>
                {
                    if (!ok || dto == null) { cb(false, 0); return; }
                    m.claimed = true; m.read = true;
                    MarkMailClaimedInCache(m.serverId);
                    if (p != null && dto.beans > 0) p.SetBeans(dto.beans);
                    cb(true, dto.rewardBeans);
                });
                return;
            }
            var item = FindLocalMail(m.id);
            if (item == null) { cb(false, 0); return; }
            bool done = LocalMails.Claim(item, p);
            if (done) { m.claimed = true; m.read = true; cb(true, item.rewardBeans); }
            else cb(false, 0);
        }

        // ---------- 转换 ----------

        private static List<PanelTask> ServerTasks(TaskListDto dto)
        {
            var list = new List<PanelTask>();
            if (dto == null || dto.tasks == null) return list;
            foreach (var s in dto.tasks)
            {
                if (s == null) continue;
                list.Add(new PanelTask
                {
                    id = s.id, title = s.title, desc = s.desc, target = s.target,
                    rewardBeans = s.rewardBeans, progress = s.progress,
                    claimed = s.claimed, FromServer = true,
                });
            }
            return list;
        }

        private static List<PanelTask> LocalTaskList()
        {
            var list = new List<PanelTask>();
            foreach (var t in LocalTasks.Tasks)
            {
                list.Add(new PanelTask
                {
                    id = t.id, title = t.title, desc = t.desc, target = t.target,
                    rewardBeans = t.rewardBeans, progress = t.progress,
                    claimed = t.claimed, FromServer = false,
                });
            }
            return list;
        }

        private static List<PanelMail> ServerMails(MailListDto dto)
        {
            var list = new List<PanelMail>();
            if (dto == null || dto.mails == null) return list;
            foreach (var s in dto.mails)
            {
                if (s == null) continue;
                list.Add(new PanelMail
                {
                    id = "srv_" + s.id, serverId = s.id, title = s.title, body = s.body,
                    rewardBeans = s.reward_beans, read = s.is_read != 0,
                    claimed = s.claimed != 0, createdAt = s.created_at, FromServer = true,
                });
            }
            return list;
        }

        private static List<PanelMail> LocalMailList()
        {
            var list = new List<PanelMail>();
            foreach (var m in LocalMails.Mails)
            {
                list.Add(new PanelMail
                {
                    id = m.id, serverId = 0, title = m.title, body = m.body,
                    rewardBeans = m.rewardBeans, read = m.read,
                    claimed = m.claimed, createdAt = "", FromServer = false,
                });
            }
            return list;
        }

        private static List<PanelRankRow> ServerRanks(RankingsDto dto)
        {
            var list = new List<PanelRankRow>();
            if (dto == null || dto.rankings == null) return list;
            foreach (var r in dto.rankings)
            {
                if (r == null) continue;
                list.Add(new PanelRankRow
                {
                    rank = r.rank, userId = r.id, nickname = r.nickname, beans = r.beans,
                    diamonds = r.diamonds, level = r.level, games = r.games, wins = r.wins,
                });
            }
            return list;
        }

        // ---------- 合并（服务器优先，本地独有条目殿后） ----------

        private static List<PanelTask> MergeTasks(List<PanelTask> server, List<PanelTask> local)
        {
            var merged = new List<PanelTask>(server);
            var seen = new HashSet<string>();
            foreach (var t in server) seen.Add(t.id);
            foreach (var t in local) if (!seen.Contains(t.id)) merged.Add(t);
            return merged;
        }

        private static List<PanelMail> MergeMails(List<PanelMail> server, List<PanelMail> local)
        {
            var merged = new List<PanelMail>(server);
            var seen = new HashSet<string>();
            foreach (var m in server) seen.Add(m.id);
            foreach (var m in local) if (!seen.Contains(m.id)) merged.Add(m);
            return merged;
        }

        // ---------- 缓存快照（PlayerPrefs 存 DTO 原始 JSON，形状与服务端一致） ----------

        private static void SaveDtoCache<T>(string key, T dto)
        {
            try { PlayerPrefs.SetString(key, JsonUtility.ToJson(dto)); PlayerPrefs.Save(); }
            catch { /* 缓存失败不影响主流程 */ }
        }

        private static T LoadDtoCache<T>(string key) where T : class
        {
            try
            {
                string json = PlayerPrefs.GetString(key, "");
                if (string.IsNullOrEmpty(json)) return null;
                return JsonUtility.FromJson<T>(json);
            }
            catch { return null; }
        }

        private static void MarkTaskClaimedInCache(string taskId)
        {
            if (_tasks != null)
                foreach (var t in _tasks) if (t.id == taskId) t.claimed = true;
            var cached = LoadDtoCache<TaskListDto>(CacheTasksKey);
            if (cached != null && cached.tasks != null)
            {
                foreach (var s in cached.tasks) if (s.id == taskId) s.claimed = true;
                SaveDtoCache(CacheTasksKey, cached);
            }
        }

        private static void MarkMailClaimedInCache(long serverId)
        {
            if (_mails != null)
                foreach (var m in _mails) if (m.FromServer && m.serverId == serverId) { m.claimed = true; m.read = true; }
            var cached = LoadDtoCache<MailListDto>(CacheMailsKey);
            if (cached != null && cached.mails != null)
            {
                foreach (var s in cached.mails) if (s.id == serverId) { s.claimed = 1; s.is_read = 1; }
                SaveDtoCache(CacheMailsKey, cached);
            }
        }

        // ---------- 查找 / 拷贝（回调出去的都是副本，UI 改动不污染缓存） ----------

        private static TaskDef FindLocalTask(string id)
        {
            foreach (var t in LocalTasks.Tasks) if (t.id == id) return t;
            return null;
        }

        private static MailItem FindLocalMail(string id)
        {
            foreach (var m in LocalMails.Mails) if (m.id == id) return m;
            return null;
        }

        private static List<PanelTask> CopyTasks(List<PanelTask> src)
        {
            var list = new List<PanelTask>();
            if (src == null) return list;
            foreach (var t in src)
                list.Add(new PanelTask
                {
                    id = t.id, title = t.title, desc = t.desc, target = t.target,
                    rewardBeans = t.rewardBeans, progress = t.progress,
                    claimed = t.claimed, FromServer = t.FromServer,
                });
            return list;
        }

        private static List<PanelMail> CopyMails(List<PanelMail> src)
        {
            var list = new List<PanelMail>();
            if (src == null) return list;
            foreach (var m in src)
                list.Add(new PanelMail
                {
                    id = m.id, serverId = m.serverId, title = m.title, body = m.body,
                    rewardBeans = m.rewardBeans, read = m.read, claimed = m.claimed,
                    createdAt = m.createdAt, FromServer = m.FromServer,
                });
            return list;
        }

        private static List<PanelRankRow> CopyRanks(List<PanelRankRow> src)
        {
            var list = new List<PanelRankRow>();
            if (src == null) return list;
            foreach (var r in src)
                list.Add(new PanelRankRow
                {
                    rank = r.rank, userId = r.userId, nickname = r.nickname, beans = r.beans,
                    diamonds = r.diamonds, level = r.level, games = r.games, wins = r.wins,
                });
            return list;
        }
    }
}
