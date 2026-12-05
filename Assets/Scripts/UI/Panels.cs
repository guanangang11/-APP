using UnityEngine;
using UnityEngine.UI;

namespace ChuanYue.App
{
    /// <summary>Every panel does real work against real stores. No dead buttons:
    /// each action mutates state, persists it, and refreshes the caller.</summary>
    public static class Panels
    {
        /// <summary>onClose runs when the panel's top-right × is tapped,
        /// before the panel is destroyed (e.g. settlement switches the win
        /// BGM back to the scene BGM). Buttons that load a scene don't
        /// call it; scene loads play the scene BGM on their own.
        /// popupStyle picks a round-5 popup background (MJCommonArt
        /// Popup2Bg 0-7) for the box; -1 keeps the default HallArt panel
        /// background. A missing file also falls back to the default.</summary>
        public static GameObject OpenPanel(GameObject parent, string title, System.Action onClose = null, int popupStyle = -1)
        {
            var root = new GameObject("Panel_" + title);
            root.transform.SetParent(parent.transform, false);
            var bg = root.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.55f);
            var rt = bg.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var box = new GameObject("Box");
            box.transform.SetParent(root.transform, false);
            var bi = box.AddComponent<Image>();
            Sprite panelBg = popupStyle >= 0 ? MJCommonArt.Popup2Bg(popupStyle) : null;
            if (panelBg == null) panelBg = HallArt.PanelBg;
            if (panelBg != null)
            {
                bi.sprite = panelBg;
                bi.type = Image.Type.Sliced;
                bi.color = Color.white;
            }
            else
            {
                bi.color = Palette.PopupBg;
            }
            var brt = bi.GetComponent<RectTransform>();
            UiFactory.Place(brt, 0, 0, 1200, 700);
            var head = new GameObject("Head");
            head.transform.SetParent(box.transform, false);
            var hi = head.AddComponent<Image>();
            var panelHead = HallArt.PanelHead;
            if (panelHead != null)
            {
                hi.sprite = panelHead;
                hi.color = Color.white;
            }
            else
            {
                hi.color = Palette.PopupTop;
            }
            var hrt = hi.GetComponent<RectTransform>();
            hrt.anchorMin = new Vector2(0, 1); hrt.anchorMax = new Vector2(1, 1);
            hrt.offsetMin = new Vector2(0, -80); hrt.offsetMax = new Vector2(0, 0);
            var tt = UiFactory.MakeText(head, "Title", title, 34, Color.white);
            var trt = tt.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;
            var close = UiFactory.MakeButton(box, "BtnClose", "×", Palette.AccentRed, () => {
                SfxManager.PlayClose();
                if (onClose != null) onClose();
                Object.Destroy(root);
            });
            UiFactory.Place(close.GetComponent<RectTransform>(), 540, 310, 70, 70);
            SfxManager.PlayOpen();
            return box;
        }

        private static Text Body(GameObject box, string text)
        {
            var t = UiFactory.MakeText(box, "Body", text, 26, Palette.Ink);
            UiFactory.Place(t.GetComponent<RectTransform>(), 0, 0, 1100, 500);
            return t;
        }

        /// <summary>Paint a panel box with a generic background (round-4
        /// wiring: plum / orchid / chrysanthemum / lotus / cloud sea /
        /// starry sky). A missing file keeps the default panel background;
        /// never a crash. Same pattern as ShowModeSelect's cloud bg.</summary>
        private static void ApplyPanelBg(GameObject box, int index)
        {
            var bg = BackgroundArt.GenericBg(index);
            if (bg == null) return;
            var img = box.GetComponent<Image>();
            if (img == null) return;
            img.sprite = bg;
            img.color = Color.white;
        }

        /// <summary>Overlay a translucent image behind panel text
        /// (round-5 wiring: HuGlow2 / Ribbon / CoinRain2 / GangImpact2 /
        /// Fog effects, Decor2 dividers, Frame2 decorations). Added before
        /// Body / buttons so text and buttons render on top; a missing
        /// file is a no-op.</summary>
        private static void AddOverlay(GameObject box, Sprite sprite, float x, float y, float w, float h)
        {
            if (sprite == null) return;
            var go = new GameObject("Overlay");
            go.transform.SetParent(box.transform, false);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = Color.white;
            UiFactory.Place(img.GetComponent<RectTransform>(), x, y, w, h);
        }

        // ---- Panel art (Assets/Resources/Art/Panels/, eight batches) ----
        // Backgrounds are 1024x1536: batch 1 (0-7)
        // panel_task_*/panel_mail_*/panel_rank_*, batch 2 (8-15)
        // panel2_task_*/panel2_mail_*/panel2_rank_*, batch 3 (16-23)
        // panel3_task_*/panel3_mail_*/panel3_rank_*, batch 4 (24-31)
        // panel4_task_*/panel4_mail_*/panel4_rank_*, batch 5 (32-39)
        // panel5_task_*/panel5_mail_*/panel5_rank_*, batch 6 (40-47)
        // panel6_task_*/panel6_mail_*/panel6_rank_*, batch 7 (48-55)
        // panel7_task_*/panel7_mail_*/panel7_rank_*, batch 8 (56-63)
        // panel8_task_*/panel8_mail_*/panel8_rank_*. Icons are 256x256 RGBA:
        // batch 1 panel_icon_* (task/mail/rank/achievement/event/notice),
        // batch 2 panel2_icon_* (checkin/rank/team/shop2/settings2/help),
        // batch 3 panel3_icon_* (weekly/achievement/mail_system/
        // mail_reward/season/master), batch 4 panel4_icon_*
        // (novice/growth/update/birthday/beans/streak), batch 5
        // panel5_icon_* (guild_war/penalty/charm/popularity/activity/
        // contribution), batch 6 panel6_icon_* (season/peak/double/
        // comeback/novice/festival), batch 7 panel7_icon_*
        // (achievement2/milestone/level2/checkin2/winback/first_charge),
        // batch 8 panel8_icon_* (riverlake/sect/wulin/hero/master/
        // grandmaster).
        // NOTE: PanelArtPostprocessor.cs marks these as Sprite on
        // import; PanelArtSprite still tries Load<Sprite> first and
        // falls back to Load<Texture2D> + Sprite.Create, cached per
        // path, so a checkout whose .meta files were never imported
        // also works; a missing file returns null either way.
        private const string PanelArtRoot = "Art/Panels/";

        private static readonly System.Collections.Generic.Dictionary<string, Sprite> PanelSpriteCache =
            new System.Collections.Generic.Dictionary<string, Sprite>();

        // ---- Table decor selection (settings) ----
        // 牌桌中心 56 / 桌框 42, drawn by TableDecorArt (Centre / Frame,
        // indices in its batch order 1-7). The chosen indices persist
        // under cy_table_centre / cy_table_frame (default 0); World
        // reads them when it builds the table. The centre selector
        // pages 8 at a time and the frame selector 12 at a time (both
        // session-only page state, same prev/next pattern as the
        // background selectors above them).
        private const string TableCentreKey = "cy_table_centre";
        private const string TableFrameKey = "cy_table_frame";
        // 每日签到（活动页登录领取）的按天判定键：存上次成功领取的本地日期
        // yyyy-MM-dd；与今天相同即视为今日已领，重复点不重复发奖、不重复计签到天数。
        private const string ActivityClaimDateKey = "cy_activity_claim_date";
        private const int TableCentrePageSize = 8;
        private static int TableCentrePage;
        private static int TableCentrePageCount
        {
            get { return (TableCentreNames.Length + TableCentrePageSize - 1) / TableCentrePageSize; }
        }
        private const int TableFramePageSize = 12;
        private static int TableFramePage;
        private static int TableFramePageCount
        {
            get { return (TableFrameNames.Length + TableFramePageSize - 1) / TableFramePageSize; }
        }

        private static readonly string[] TableCentreNames =
        {
            "莲花", "太极", "游龙", "凤凰", "福字", "牌背", "山水", "祥云",
            "牡丹", "菊花", "梅花", "青竹", "松柏", "兰花", "荷花", "桃花",
            "银杏", "仙鹤", "游龙2", "竹节", "祥云2", "海浪", "如意", "宝相花",
            "荷花2", "牡丹2", "菊花2", "兰花2", "梅花2", "松柏2", "明月", "星辰",
            "鲤鱼", "鸳鸯", "仙鹤2", "孔雀", "蝴蝶", "蜻蜓", "喜鹊", "金鱼",
            "春桃", "夏荷", "秋枫", "冬梅", "日月", "山水2", "云纹", "回纹",
            "八卦", "太极2", "福字2", "禄字", "寿字", "喜字", "招财", "进宝",
        };

        private static readonly string[] TableFrameNames =
        {
            "金雕", "原木", "翡翠", "白银", "瓷白", "竹编",
            "红木", "翠绿", "蔚蓝", "紫檀", "鎏金", "胡桃",
            "檀香", "乌木", "竹编2", "石纹", "漆器", "铜钉",
            "胡桃木", "樱桃木", "橡木", "柚木", "鸡翅木", "斑马木",
            "竹编3", "藤编", "皮革", "金属拉丝", "漆器2", "珐琅",
            "红木2", "酸枝", "花梨2", "鸡翅2", "楠木", "杉木",
            "大理石纹", "玉石纹", "琉璃", "陶瓷", "贝母", "玳瑁",
        };

        private static Sprite PanelArtSprite(string name)
        {
            string path = PanelArtRoot + name;
            Sprite cached;
            if (PanelSpriteCache.TryGetValue(path, out cached)) return cached;
            Sprite sprite = Resources.Load<Sprite>(path);
            if (sprite == null)
            {
                var tex = Resources.Load<Texture2D>(path);
                if (tex != null)
                    sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
            }
            PanelSpriteCache[path] = sprite;
            return sprite;
        }

        private static readonly string[] TaskBgNames =
        {
            "panel_task_daily", "panel_task_weekly", "panel_task_achievement", "panel_task_checkin",
            "panel_task_event", "panel_task_growth", "panel_task_newbie", "panel_task_limited",
            "panel2_task_checkin2", "panel2_task_streak", "panel2_task_rank", "panel2_task_friend",
            "panel2_task_recharge", "panel2_task_activity", "panel2_task_hidden", "panel2_task_main",
            "panel3_task_weekly", "panel3_task_monthly", "panel3_task_achievement", "panel3_task_checkin_makeup",
            "panel3_task_invite", "panel3_task_share", "panel3_task_comeback", "panel3_task_festival",
            "panel4_task_novice", "panel4_task_growth", "panel4_task_mentor", "panel4_task_guild",
            "panel4_task_limited", "panel4_task_challenge", "panel4_task_collect", "panel4_task_login",
            "panel5_task_weekend", "panel5_task_festival2", "panel5_task_guild_war", "panel5_task_cross_server",
            "panel5_task_story", "panel5_task_explore", "panel5_task_craft", "panel5_task_rescue",
            "panel6_task_season", "panel6_task_peak", "panel6_task_mentor2", "panel6_task_guild3",
            "panel6_task_double", "panel6_task_comeback2", "panel6_task_novice2", "panel6_task_festival3",
            "panel7_task_weekly2", "panel7_task_monthly2", "panel7_task_yearly", "panel7_task_achievement2",
            "panel7_task_collect2", "panel7_task_explore2", "panel7_task_craft2", "panel7_task_rescue2",
            "panel8_task_teahouse", "panel8_task_chess", "panel8_task_riverlake", "panel8_task_sect",
            "panel8_task_tournament", "panel8_task_huashan", "panel8_task_library", "panel8_task_arena",
        };

        /// <summary>Task panel background 0-63 (batch 1 daily / weekly /
        /// achievement / checkin / event / growth / newbie / limited,
        /// batch 2 checkin2 / streak / rank / friend / recharge /
        /// activity / hidden / main, batch 3 weekly / monthly /
        /// achievement / checkin_makeup / invite / share / comeback /
        /// festival, batch 4 novice / growth / mentor / guild / limited /
        /// challenge / collect / login, batch 5 weekend / festival2 /
        /// guild_war / cross_server / story / explore / craft / rescue,
        /// batch 6 season / peak / mentor2 / guild3 / double /
        /// comeback2 / novice2 / festival3, batch 7 weekly2 / monthly2 /
        /// yearly / achievement2 / collect2 / explore2 / craft2 /
        /// rescue2, batch 8 teahouse / chess / riverlake / sect /
        /// tournament / huashan / library / arena).
        /// Null out of range or when the file is missing.</summary>
        public static Sprite TaskBg(int index)
        {
            if (index < 0 || index >= TaskBgNames.Length) return null;
            return PanelArtSprite(TaskBgNames[index]);
        }

        private static readonly string[] MailBgNames =
        {
            "panel_mail_system", "panel_mail_reward", "panel_mail_event", "panel_mail_friend",
            "panel_mail_notice", "panel_mail_compensation", "panel_mail_support", "panel_mail_festival",
            "panel2_mail_system2", "panel2_mail_reward2", "panel2_mail_announce2", "panel2_mail_friendreq",
            "panel2_mail_team", "panel2_mail_shop", "panel2_mail_update", "panel2_mail_festival2",
            "panel3_mail_system", "panel3_mail_reward", "panel3_mail_event", "panel3_mail_compensation",
            "panel3_mail_friend", "panel3_mail_notice", "panel3_mail_festival", "panel3_mail_vip",
            "panel4_mail_update", "panel4_mail_maintenance", "panel4_mail_festival_blessing", "panel4_mail_birthday",
            "panel4_mail_comeback_gift", "panel4_mail_invite_reward", "panel4_mail_survey", "panel4_mail_appeal",
            "panel5_mail_announce2", "panel5_mail_penalty", "panel5_mail_verify", "panel5_mail_bind_reward",
            "panel5_mail_download_reward", "panel5_mail_reserve_reward", "panel5_mail_beta_thanks", "panel5_mail_partner",
            "panel6_mail_season_reward", "panel6_mail_peak_reward", "panel6_mail_compensation2", "panel6_mail_event2",
            "panel6_mail_birthday2", "panel6_mail_system3", "panel6_mail_invite2", "panel6_mail_survey2",
            "panel7_mail_achievement_reward", "panel7_mail_milestone", "panel7_mail_level_reward", "panel7_mail_checkin_reward",
            "panel7_mail_first_charge", "panel7_mail_topup", "panel7_mail_winback", "panel7_mail_festival4",
            "panel8_mail_riverlake", "panel8_mail_sectorder", "panel8_mail_wulin", "panel8_mail_master",
            "panel8_mail_elder", "panel8_mail_disciple", "panel8_mail_alliance", "panel8_mail_pigeon",
        };

        /// <summary>Mail panel background 0-63 (batch 1 system / reward /
        /// event / friend / notice / compensation / support / festival,
        /// batch 2 system2 / reward2 / announce2 / friendreq / team /
        /// shop / update / festival2, batch 3 system / reward / event /
        /// compensation / friend / notice / festival / vip, batch 4
        /// update / maintenance / festival_blessing / birthday /
        /// comeback_gift / invite_reward / survey / appeal, batch 5
        /// announce2 / penalty / verify / bind_reward / download_reward /
        /// reserve_reward / beta_thanks / partner, batch 6 season_reward /
        /// peak_reward / compensation2 / event2 / birthday2 / system3 /
        /// invite2 / survey2, batch 7 achievement_reward / milestone /
        /// level_reward / checkin_reward / first_charge / topup /
        /// winback / festival4, batch 8 riverlake / sectorder / wulin /
        /// master / elder / disciple / alliance / pigeon). Null out of
        /// range or when the file is missing.</summary>
        public static Sprite MailBg(int index)
        {
            if (index < 0 || index >= MailBgNames.Length) return null;
            return PanelArtSprite(MailBgNames[index]);
        }

        private static readonly string[] RankBgNames =
        {
            "panel_rank_wealth", "panel_rank_winrate", "panel_rank_streak", "panel_rank_level",
            "panel_rank_task", "panel_rank_friend", "panel_rank_region", "panel_rank_overall",
            "panel2_rank_weekly", "panel2_rank_monthly", "panel2_rank_season", "panel2_rank_region2",
            "panel2_rank_friend2", "panel2_rank_team", "panel2_rank_whale", "panel2_rank_skill",
            "panel3_rank_weekly", "panel3_rank_monthly", "panel3_rank_season", "panel3_rank_friend",
            "panel3_rank_region", "panel3_rank_club", "panel3_rank_master", "panel3_rank_rising",
            "panel4_rank_daily", "panel4_rank_overall", "panel4_rank_beans", "panel4_rank_wins",
            "panel4_rank_streak", "panel4_rank_gang", "panel4_rank_hu", "panel4_rank_rookie",
            "panel5_rank_guild", "panel5_rank_mentor", "panel5_rank_region2", "panel5_rank_wealth2",
            "panel5_rank_charm", "panel5_rank_popularity", "panel5_rank_activity", "panel5_rank_contribution",
            "panel6_rank_season", "panel6_rank_peak", "panel6_rank_mentor2", "panel6_rank_guild2",
            "panel6_rank_region3", "panel6_rank_wealth3", "panel6_rank_charm2", "panel6_rank_popularity2",
            "panel7_rank_achievement", "panel7_rank_milestone", "panel7_rank_level", "panel7_rank_checkin",
            "panel7_rank_activity2", "panel7_rank_contribution2", "panel7_rank_rookie2", "panel7_rank_master2",
            "panel8_rank_skill", "panel8_rank_sect", "panel8_rank_riverlake", "panel8_rank_hero",
            "panel8_rank_master", "panel8_rank_elder", "panel8_rank_rising", "panel8_rank_grandmaster",
        };

        /// <summary>Rank panel background 0-63 (batch 1 wealth / winrate /
        /// streak / level / task / friend / region / overall, batch 2
        /// weekly / monthly / season / region2 / friend2 / team / whale /
        /// skill, batch 3 weekly / monthly / season / friend / region /
        /// club / master / rising, batch 4 daily / overall / beans /
        /// wins / streak / gang / hu / rookie, batch 5 guild / mentor /
        /// region2 / wealth2 / charm / popularity / activity /
        /// contribution, batch 6 season / peak / mentor2 / guild2 /
        /// region3 / wealth3 / charm2 / popularity2, batch 7 achievement /
        /// milestone / level / checkin / activity2 / contribution2 /
        /// rookie2 / master2, batch 8 skill / sect / riverlake / hero /
        /// master / elder / rising / grandmaster). Null out of range or
        /// when the file is missing.</summary>
        public static Sprite RankBg(int index)
        {
            if (index < 0 || index >= RankBgNames.Length) return null;
            return PanelArtSprite(RankBgNames[index]);
        }

        /// <summary>Panel icon by key: "task" / "mail" / "rank" /
        /// "achievement" / "event" / "notice" (batch 1), "checkin" /
        /// "team" / "shop2" / "settings2" / "help" (batch 2, via
        /// fallback), "weekly" / "mail_system" / "mail_reward" /
        /// "season" / "master" (batch 3, via fallback), "novice" /
        /// "growth" / "update" / "birthday" / "beans" / "streak"
        /// (batch 4, via fallback), "guild_war" / "penalty" / "charm" /
        /// "popularity" / "activity" / "contribution" (batch 5, via
        /// fallback), "season" / "peak" / "double" / "comeback" /
        /// "novice" / "festival" (batch 6, via fallback; "season" and
        /// "novice" already resolve in earlier batches, which keep
        /// priority), "milestone" / "winback" / "first_charge"
        /// (batch 7, via fallback), "riverlake" / "sect" / "wulin" /
        /// "hero" / "grandmaster" (batch 8, via fallback). "2_x" /
        /// "3_x" / "4_x" / "5_x" / "6_x" / "7_x" / "8_x" address
        /// batches 2-8 directly, e.g. "2_rank", "3_weekly", "4_beans",
        /// "5_charm", "6_peak", "7_milestone", "8_wulin". Null for an
        /// empty key or a missing file.</summary>
        public static Sprite PanelIcon(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            if (key.StartsWith("2_")) return PanelArtSprite("panel2_icon_" + key.Substring(2));
            if (key.StartsWith("3_")) return PanelArtSprite("panel3_icon_" + key.Substring(2));
            if (key.StartsWith("4_")) return PanelArtSprite("panel4_icon_" + key.Substring(2));
            if (key.StartsWith("5_")) return PanelArtSprite("panel5_icon_" + key.Substring(2));
            if (key.StartsWith("6_")) return PanelArtSprite("panel6_icon_" + key.Substring(2));
            if (key.StartsWith("7_")) return PanelArtSprite("panel7_icon_" + key.Substring(2));
            if (key.StartsWith("8_")) return PanelArtSprite("panel8_icon_" + key.Substring(2));
            return PanelArtSprite("panel_icon_" + key) ?? PanelArtSprite("panel2_icon_" + key) ?? PanelArtSprite("panel3_icon_" + key)
                ?? PanelArtSprite("panel4_icon_" + key) ?? PanelArtSprite("panel5_icon_" + key) ?? PanelArtSprite("panel6_icon_" + key)
                ?? PanelArtSprite("panel7_icon_" + key) ?? PanelArtSprite("panel8_icon_" + key);
        }

        /// <summary>Paint a panel box with a panel-art background sprite
        /// (same box-image swap as ApplyPanelBg, but takes the sprite
        /// directly). A null sprite is a no-op.</summary>
        private static void ApplyPanelArtBg(GameObject box, Sprite bg)
        {
            if (bg == null) return;
            var img = box.GetComponent<Image>();
            if (img == null) return;
            img.sprite = bg;
            img.color = Color.white;
        }

        private static readonly string[] TaskTabLabels =
        {
            "日常", "周任务", "成就", "签到", "活动", "成长", "新手", "限时",
            "签到2", "连登", "段位", "好友", "充值", "活动2", "隐藏", "主线",
            "周任务3", "月任务", "成就3", "补签", "邀请", "分享", "回归", "节日活动",
            "新手4", "成长4", "师徒", "公会", "限时4", "挑战", "收集", "登录",
            "周末", "佳节", "公会战", "跨服", "剧情", "探索", "合成", "救援",
            "赛季", "巅峰", "师徒2", "公会3", "双倍", "回归2", "新人2", "节日3",
            "周常", "月常", "年常", "成就4", "收集2", "探索2", "合成2", "救援2",
            "茶馆", "棋局", "江湖", "门派", "武林大会", "华山论剑", "藏经阁", "演武场",
        };

        private static readonly string[] MailTabLabels =
        {
            "系统", "奖励", "活动", "好友", "公告", "补偿", "客服", "节日",
            "系统2", "奖励2", "公告2", "好友申请", "战队", "商城", "更新", "节日2",
            "系统3", "奖励3", "活动3", "补偿3", "好友3", "公告3", "节日3", "VIP",
            "更新2", "维护", "节日祝福", "生日", "回归礼", "邀请奖励", "问卷", "申诉",
            "公告4", "处罚", "验证", "绑定奖励", "下载奖励", "预约奖励", "内测感谢", "合作伙伴",
            "赛季奖励", "巅峰奖励", "补偿4", "活动4", "生日2", "系统4", "邀请2", "问卷2",
            "成就奖励", "里程碑", "等级奖励", "签到奖励", "首充奖励", "续充奖励", "流失召回", "节日4",
            "江湖帖", "门派令", "武林帖", "掌门信", "长老信", "弟子信", "盟主令", "飞鸽传书",
        };

        private static readonly string[] RankTabLabels =
        {
            "财富", "胜率", "连胜", "等级", "任务", "好友", "地区", "总榜",
            "周榜", "月榜", "赛季", "地区2", "好友2", "战队", "土豪", "技术",
            "周榜3", "月榜3", "赛季3", "好友3", "地区3", "俱乐部", "大师", "新星",
            "日榜", "总榜2", "豆榜", "胜场", "连胜2", "杠榜", "胡榜", "新秀",
            "公会榜", "师徒榜", "地区4", "财富2", "魅力", "人气", "活跃", "贡献",
            "赛季榜", "巅峰榜", "师徒榜2", "公会榜2", "地区5", "财富3", "魅力2", "人气2",
            "成就榜", "里程碑榜", "等级榜", "签到榜", "活跃2", "贡献2", "新人榜", "大师榜",
            "武功榜", "门派榜", "江湖榜", "侠客榜", "掌门榜", "长老榜", "新锐榜", "宗师榜",
        };

        /// <summary>Sub-tab buttons across the top of a panel-art panel
        /// (the emblem sits at the left end, x -552); tapping tab i
        /// paints the box with bgFor(i), so the tab index is the
        /// background index. A missing file keeps the current
        /// background. Layout: two rows of 8 per page (the original
        /// 16-tab arrangement); with 64 labels a ‹ / › pair at the right
        /// end of the two rows flips between the four pages (tabs 0-15,
        /// 16-31, 32-47, 48-63), wrapping around, so every background
        /// 0-63 (batches 1-8) is reachable from the tabs as well as by
        /// index through TaskBg / MailBg / RankBg directly.</summary>
        private static void AddPanelArtTabs(GameObject box, string[] labels, System.Func<int, Sprite> bgFor)
        {
            const int perPage = 16;
            int pageCount = (labels.Length + perPage - 1) / perPage;
            if (pageCount <= 1)
            {
                for (int i = 0; i < labels.Length; i++)
                {
                    int idx = i;
                    var b = UiFactory.MakeButton(box, "Tab_" + idx, Localization.Get(labels[idx]), Palette.BlueBtn, () => {
                        SfxManager.PlayUiFlip();
                        ApplyPanelArtBg(box, bgFor(idx));
                    });
                    UiFactory.Place(b.GetComponent<RectTransform>(), -410 + (idx % 8) * 125, 235 - (idx / 8) * 50, 120, 44);
                }
                return;
            }
            var created = new System.Collections.Generic.List<GameObject>();
            int page = 0;
            System.Action draw = null;
            draw = () =>
            {
                foreach (var go in created) Object.Destroy(go);
                created.Clear();
                int start = page * perPage;
                int end = Mathf.Min(start + perPage, labels.Length);
                for (int i = start; i < end; i++)
                {
                    int idx = i;
                    int slot = idx - start;
                    var b = UiFactory.MakeButton(box, "Tab_" + idx, Localization.Get(labels[idx]), Palette.BlueBtn, () => {
                        SfxManager.PlayUiFlip();
                        ApplyPanelArtBg(box, bgFor(idx));
                    });
                    UiFactory.Place(b.GetComponent<RectTransform>(), -410 + (slot % 8) * 125, 235 - (slot / 8) * 50, 120, 44);
                    created.Add(b.gameObject);
                }
                var prev = UiFactory.MakeButton(box, "TabPrev", "‹", Palette.BlueBtn, () => {
                    SfxManager.PlayUiFlip();
                    page = (page + pageCount - 1) % pageCount;
                    draw();
                });
                UiFactory.Place(prev.GetComponent<RectTransform>(), 545, 235, 40, 44);
                created.Add(prev.gameObject);
                var next = UiFactory.MakeButton(box, "TabNext", "›", Palette.BlueBtn, () => {
                    SfxManager.PlayUiFlip();
                    page = (page + 1) % pageCount;
                    draw();
                });
                UiFactory.Place(next.GetComponent<RectTransform>(), 545, 185, 40, 44);
                created.Add(next.gameObject);
            };
            draw();
        }

        /// <summary>Small panel-type emblem at the left end of the tab row
        /// (marks which art set the tabs belong to). Null icon is a
        /// no-op.</summary>
        private static void AddPanelArtEmblem(GameObject box, Sprite icon)
        {
            if (icon == null) return;
            var go = new GameObject("PanelArtEmblem");
            go.transform.SetParent(box.transform, false);
            var img = go.AddComponent<Image>();
            img.sprite = icon;
            img.color = Color.white;
            UiFactory.Place(img.GetComponent<RectTransform>(), -552, 235, 44, 44);
        }

        public static void ShowProfile(GameObject parent, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, Localization.Get("个人资料"), null, 0); // 珊瑚弹窗背景
            Body(box, p.PlayerName + Localization.Get("\n等级 Lv") + p.Level + Localization.Get("\n豆 ") + BeansFormat.Format(p.Beans) + Localization.Get("\n钻 ") + p.Diamonds);
            var rename = UiFactory.MakeButton(box, "BtnRename", Localization.Get("改名"), Palette.GoldBtn, () => {
                p.SetName(Localization.Get("川悦牌友") + Random.Range(1000, 9999)); SfxManager.PlaySuccess(); refresh();
                Object.Destroy(box.transform.parent.gameObject);
            });
            UiFactory.Place(rename.GetComponent<RectTransform>(), 0, -220, 200, 80);
        }

        public static void ShowMail(GameObject parent, MailStore mail, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, Localization.Get("邮件"));
            ApplyPanelBg(box, 9); // 兰花
            string lines = "";
            foreach (var m in mail.Mails)
                lines += (m.read ? "✓ " : "● ") + Localization.Get(m.title) + Localization.Get("（") + "+" + BeansFormat.Format(m.rewardBeans) + Localization.Get(" 豆）") + (m.claimed ? Localization.Get(" 已领") : "") + "\n";
            Body(box, lines == "" ? Localization.Get("没有新邮件") : lines);
            var claim = UiFactory.MakeButton(box, "BtnClaimAll", Localization.Get("一键领取"), Palette.GoldBtn, () => {
                foreach (var m in mail.Mails) mail.Claim(m, p);
                SfxManager.PlaySuccess(); SfxManager.PlayCoin();
                refresh(); Object.Destroy(box.transform.parent.gameObject);
            }, null, MJCommonArt.Icon2(0)); // 金币图标
            UiFactory.Place(claim.GetComponent<RectTransform>(), 0, -220, 220, 80);
        }

        public static void ShowMember(GameObject parent, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, Localization.Get("会员"));
            ApplyPanelBg(box, 11); // 荷花
            Body(box, Localization.Get("会员：每月登录奖励、专属头像框。\n当前：未开通。开通需 30 钻/月（虚拟道具，不可提现）。"));
            var buy = UiFactory.MakeButton(box, "BtnBuyMember", Localization.Get("开通会员（30 钻）"), Palette.GoldBtn, () => {
                if (p.Diamonds >= 30) { p.AddDiamonds(-30); p.AddBeans(30000000L); SfxManager.PlaySuccess(); refresh(); }
                else SfxManager.PlayError();
                Object.Destroy(box.transform.parent.gameObject);
            }, null, MJCommonArt.Icon2(1)); // 钻石图标
            UiFactory.Place(buy.GetComponent<RectTransform>(), 0, -220, 280, 80);
        }

        public static void ShowBag(GameObject parent, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, Localization.Get("背包"), null, 7); // 酒红弹窗背景
            Body(box, Localization.Get("道具：换牌卡 ×2（对局内可使用）、表情包 ×5。\n点击使用会立即生效并扣除数量。"));
            var use = UiFactory.MakeButton(box, "BtnUse", Localization.Get("使用换牌卡"), Palette.GoldBtn, () => {
                p.AddBeans(1000000L); SfxManager.PlaySuccess(); SfxManager.PlayCoin(); refresh(); Object.Destroy(box.transform.parent.gameObject);
            }, null, MJCommonArt.Icon2(3)); // 道具图标
            UiFactory.Place(use.GetComponent<RectTransform>(), 0, -220, 220, 80);
        }

        public static void ShowShop(GameObject parent, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, Localization.Get("商城"), null, 1); // 靛蓝弹窗背景
            Body(box, Localization.Get("豆兑换（虚拟货币，不可提现）：\n1000万豆 = 10 钻\n3000万豆 = 30 钻\n6000万豆 = 60 钻\n1亿豆 = 100 钻"));
            var buy = UiFactory.MakeButton(box, "BtnBuy1000", Localization.Get("兑换 1000万豆（10 钻）"), Palette.GoldBtn, () => {
                if (p.Diamonds >= 10) { p.AddDiamonds(-10); p.AddBeans(10000000L); SfxManager.PlaySuccess(); SfxManager.PlayCoin(); refresh(); }
                else SfxManager.PlayError();
                Object.Destroy(box.transform.parent.gameObject);
            }, null, MJCommonArt.Icon2(1)); // 钻石图标
            UiFactory.Place(buy.GetComponent<RectTransform>(), 0, -220, 320, 80);
        }

        public static void ShowTasks(GameObject parent, TaskStore tasks, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, Localization.Get("任务 / 成就"));
            ApplyPanelBg(box, 8); // 梅花
            string lines = "";
            foreach (var t in tasks.Tasks)
                lines += Localization.Get(t.title) + " " + t.progress + "/" + t.target + "  +" + BeansFormat.Format(t.rewardBeans) + Localization.Get(" 豆") +
                         (t.claimed ? Localization.Get(" 已领") : t.Done ? Localization.Get(" 可领") : "") + "\n";
            Body(box, lines);
            var claim = UiFactory.MakeButton(box, "BtnClaim", Localization.Get("领取已完成奖励"), Palette.GoldBtn, () => {
                foreach (var t in tasks.Tasks) tasks.Claim(t, p);
                SfxManager.PlaySuccess(); SfxManager.PlayCoin();
                refresh(); Object.Destroy(box.transform.parent.gameObject);
            }, null, MJCommonArt.Icon2(4)); // 任务图标
            UiFactory.Place(claim.GetComponent<RectTransform>(), 0, -220, 260, 80);
        }

        public static void ShowRank(GameObject parent)
        {
            var box = OpenPanel(parent, Localization.Get("排行"));
            ApplyPanelBg(box, 10); // 菊花
            AddOverlay(box, MJCommonArt.Frame2(6), 430, 250, 100, 100); // 皇冠框装饰
            Body(box, Localization.Get("本周豆王榜（人机榜单，每日刷新）：\n1. 川妹子  128400 亿\n2. 老茶客  96200 亿\n3. 幺鸡哥  87100 亿\n4. 你  ") + BeansFormat.Format(new ProfileStore().Beans) + Localization.Get(" 豆"));
        }

        /// <summary>Task / achievement panel with 64 sub-tabs (batch 1
        /// daily / weekly / achievement / checkin / event / growth /
        /// newbie / limited, batch 2 checkin2 / streak / rank / friend /
        /// recharge / activity / hidden / main, batch 3 weekly / monthly /
        /// achievement / checkin_makeup / invite / share / comeback /
        /// festival, batches 4-8 in TaskBgNames order; paged 16 x 4 by
        /// AddPanelArtTabs). Tapping a tab paints the
        /// matching TaskBg; the claim button keeps the original claim-all
        /// behaviour and carries the task icon. Tabs only switch the
        /// background: TaskStore has no category field to filter the list
        /// by. Old ShowTasks is untouched; HallUI still calls it until
        /// its call site is switched.</summary>
        public static void ShowTasksTabs(GameObject parent, TaskStore tasks, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, Localization.Get("任务 / 成就"));
            ApplyPanelArtBg(box, TaskBg(0)); // 日常任务
            string lines = "";
            foreach (var t in tasks.Tasks)
                lines += Localization.Get(t.title) + " " + t.progress + "/" + t.target + "  +" + BeansFormat.Format(t.rewardBeans) + Localization.Get(" 豆") +
                         (t.claimed ? Localization.Get(" 已领") : t.Done ? Localization.Get(" 可领") : "") + "\n";
            var body = Body(box, lines);
            UiFactory.Place(body.GetComponent<RectTransform>(), 0, -60, 1100, 380);
            AddPanelArtTabs(box, TaskTabLabels, TaskBg);
            var taskIcon = PanelIcon("task");
            AddPanelArtEmblem(box, taskIcon);
            var claim = UiFactory.MakeButton(box, "BtnClaim", Localization.Get("领取已完成奖励"), Palette.GoldBtn, () => {
                foreach (var t in tasks.Tasks) tasks.Claim(t, p);
                SfxManager.PlaySuccess(); SfxManager.PlayCoin();
                refresh(); Object.Destroy(box.transform.parent.gameObject);
            }, null, taskIcon); // 任务图标
            UiFactory.Place(claim.GetComponent<RectTransform>(), 0, -280, 260, 80);
        }

        /// <summary>Mail panel with 64 sub-tabs (batch 1 system / reward /
        /// event / friend / notice / compensation / support / festival,
        /// batch 2 system2 / reward2 / announce2 / friendreq / team /
        /// shop / update / festival2, batch 3 system / reward / event /
        /// compensation / friend / notice / festival / vip, batches 4-8
        /// in MailBgNames order; paged 16 x 4 by AddPanelArtTabs).
        /// Tapping a tab paints the matching
        /// MailBg; the claim-all button keeps the original behaviour and
        /// carries the mail icon. Old ShowMail is untouched; HallUI still
        /// calls it until its call site is switched.</summary>
        public static void ShowMailTabs(GameObject parent, MailStore mail, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, Localization.Get("邮件"));
            ApplyPanelArtBg(box, MailBg(0)); // 系统邮件
            string lines = "";
            foreach (var m in mail.Mails)
                lines += (m.read ? "✓ " : "● ") + Localization.Get(m.title) + Localization.Get("（") + "+" + BeansFormat.Format(m.rewardBeans) + Localization.Get(" 豆）") + (m.claimed ? Localization.Get(" 已领") : "") + "\n";
            var body = Body(box, lines == "" ? Localization.Get("没有新邮件") : lines);
            UiFactory.Place(body.GetComponent<RectTransform>(), 0, -60, 1100, 380);
            AddPanelArtTabs(box, MailTabLabels, MailBg);
            var mailIcon = PanelIcon("mail");
            AddPanelArtEmblem(box, mailIcon);
            var claim = UiFactory.MakeButton(box, "BtnClaimAll", Localization.Get("一键领取"), Palette.GoldBtn, () => {
                foreach (var m in mail.Mails) mail.Claim(m, p);
                SfxManager.PlaySuccess(); SfxManager.PlayCoin();
                refresh(); Object.Destroy(box.transform.parent.gameObject);
            }, null, mailIcon); // 邮件图标
            UiFactory.Place(claim.GetComponent<RectTransform>(), 0, -280, 220, 80);
        }

        /// <summary>Rank panel with 64 sub-tabs (batch 1 wealth / winrate /
        /// streak / level / task / friend / region / overall, batch 2
        /// weekly / monthly / season / region2 / friend2 / team / whale /
        /// skill, batch 3 weekly / monthly / season / friend / region /
        /// club / master / rising, batches 4-8 in RankBgNames order;
        /// paged 16 x 4 by AddPanelArtTabs).
        /// Tapping a tab paints the matching RankBg; the rank
        /// icon sits as the tab-row emblem (this panel has no action
        /// button to hang it on). The crown overlay of old ShowRank is
        /// dropped here: the tab rows occupy that corner. Old ShowRank is
        /// untouched; HallUI still calls it until its call site is
        /// switched.</summary>
        public static void ShowRankTabs(GameObject parent)
        {
            var box = OpenPanel(parent, Localization.Get("排行"));
            ApplyPanelArtBg(box, RankBg(0)); // 财富榜
            var body = Body(box, Localization.Get("本周豆王榜（人机榜单，每日刷新）：\n1. 川妹子  128400 亿\n2. 老茶客  96200 亿\n3. 幺鸡哥  87100 亿\n4. 你  ") + BeansFormat.Format(new ProfileStore().Beans) + Localization.Get(" 豆"));
            UiFactory.Place(body.GetComponent<RectTransform>(), 0, -60, 1100, 380);
            AddPanelArtTabs(box, RankTabLabels, RankBg);
            AddPanelArtEmblem(box, PanelIcon("rank"));
        }

        /// <summary>Settings: sound / music / night mode / match-focus
        /// toggles, paged background selectors (lobby panorama and table
        /// cloth, one page of 12 at a time with 上一页 / 下一页 beside the
        /// caption; page state lives in BackgroundPrefs), a hall
        /// atmosphere row (default / festival / rain night / teahouse),
        /// and table decor selectors (牌桌中心 56 in seven pages of 8,
        /// 桌框 42 in four pages of 12, both flipped with the same
        /// 上一页 / 下一页 reopen pattern; keys cy_table_centre /
        /// cy_table_frame),
        /// plus a language row (跟随系统 / 中文 / English, stored as
        /// Localization.LanguageMode; tapping reopens the panel in the
        /// new language).
        /// Every option tap saves immediately and closes the panel (same
        /// pattern as the old toggles); page flips reopen the panel on
        /// the new page instead. Background and atmosphere choices apply
        /// to the live scene at once and are remembered for the next
        /// visit. The selected option is gold with a ✓, the others blue.
        /// Rows are compressed so every group fits the fixed panel box;
        /// the old hint line is gone for the same reason.</summary>
        public static void ShowSettings(GameObject parent)
        {
            var box = OpenPanel(parent, Localization.Get("设置"), null, 3); // 品红弹窗背景
            // Page flips reopen the settings panel on the new page (the
            // old root is destroyed at end of frame, so the fresh panel
            // simply replaces it).
            System.Action reopen = () => {
                var p = box.transform.parent != null && box.transform.parent.parent != null
                    ? box.transform.parent.parent.gameObject : null;
                Object.Destroy(box.transform.parent.gameObject);
                if (p != null) ShowSettings(p);
            };
            var sfx = UiFactory.MakeButton(box, "BtnSfx", Localization.Get("音效：") + (PlayerPrefs.GetInt("cy_sfx", 1) == 1 ? Localization.Get("开") : Localization.Get("关")), Palette.BlueBtn, () => {
                SfxManager.PlayUiTap();
                bool on = PlayerPrefs.GetInt("cy_sfx", 1) != 1;
                AudioManager.SetSfxEnabled(on);
                if (!on) SfxManager.StopAmbience();
                Object.Destroy(box.transform.parent.gameObject);
            }, null, MJCommonArt.Icon2(18)); // 音效图标
            UiFactory.Place(sfx.GetComponent<RectTransform>(), -375, 228, 200, 56);
            var music = UiFactory.MakeButton(box, "BtnMusic", Localization.Get("音乐：") + (PlayerPrefs.GetInt("cy_music", 1) == 1 ? Localization.Get("开") : Localization.Get("关")), Palette.BlueBtn, () => {
                SfxManager.PlayUiTap();
                bool on = PlayerPrefs.GetInt("cy_music", 1) != 1;
                AudioManager.SetBgmEnabled(on);
                Object.Destroy(box.transform.parent.gameObject);
            });
            UiFactory.Place(music.GetComponent<RectTransform>(), -125, 228, 200, 56);
            var night = UiFactory.MakeButton(box, "BtnNight", Localization.Get("深夜模式：") + (BackgroundPrefs.NightMode ? Localization.Get("开") : Localization.Get("关")), Palette.BlueBtn, () => {
                SfxManager.PlayUiTap();
                BackgroundPrefs.SetNightMode(!BackgroundPrefs.NightMode);
                BackgroundPrefs.PlaySceneBgm();
                Object.Destroy(box.transform.parent.gameObject);
            });
            UiFactory.Place(night.GetComponent<RectTransform>(), 125, 228, 200, 56);
            var focus = UiFactory.MakeButton(box, "BtnFocus", Localization.Get("对局专注：") + (BackgroundPrefs.MatchFocus ? Localization.Get("开") : Localization.Get("关")), Palette.BlueBtn, () => {
                SfxManager.PlayUiTap();
                BackgroundPrefs.SetMatchFocus(!BackgroundPrefs.MatchFocus);
                BackgroundPrefs.PlaySceneBgm();
                Object.Destroy(box.transform.parent.gameObject);
            });
            UiFactory.Place(focus.GetComponent<RectTransform>(), 375, 228, 200, 56);
            var panoCap = UiFactory.MakeText(box, "TxtPanoCap", Localization.Get("大厅全景") + Localization.Get("（") + (BackgroundPrefs.LobbyBgPage + 1) + "/" + BackgroundPrefs.LobbyBgPageCount + Localization.Get("）"), 26, Palette.Ink);
            UiFactory.Place(panoCap.GetComponent<RectTransform>(), 0, 180, 400, 36);
            var panoPrev = UiFactory.MakeButton(box, "BtnPanoPrev", Localization.Get("上一页"), Palette.BlueBtn, () => {
                SfxManager.PlayUiFlip();
                BackgroundPrefs.SetLobbyBgPage(BackgroundPrefs.LobbyBgPage - 1);
                reopen();
            });
            UiFactory.Place(panoPrev.GetComponent<RectTransform>(), -470, 180, 130, 38);
            var panoNext = UiFactory.MakeButton(box, "BtnPanoNext", Localization.Get("下一页"), Palette.BlueBtn, () => {
                SfxManager.PlayUiFlip();
                BackgroundPrefs.SetLobbyBgPage(BackgroundPrefs.LobbyBgPage + 1);
                reopen();
            });
            UiFactory.Place(panoNext.GetComponent<RectTransform>(), 470, 180, 130, 38);
            for (int slot = 0; slot < BackgroundPrefs.BgPageSize; slot++)
            {
                int idx = BackgroundPrefs.LobbyBgPage * BackgroundPrefs.BgPageSize + slot;
                if (idx >= BackgroundPrefs.LobbyBgNames.Length) break;
                string label = Localization.Get(BackgroundPrefs.LobbyBgNames[idx]) + (BackgroundPrefs.LobbyBgIndex == idx ? " ✓" : "");
                var b = UiFactory.MakeButton(box, "BtnPano_" + idx, label,
                    BackgroundPrefs.LobbyBgIndex == idx ? Palette.GoldBtn : Palette.BlueBtn, () => {
                    SfxManager.PlayUiTap();
                    BackgroundPrefs.SetLobbyBg(idx);
                    BackgroundPrefs.ApplyLobbyPanorama();
                    Object.Destroy(box.transform.parent.gameObject);
                });
                UiFactory.Place(b.GetComponent<RectTransform>(), -450 + (slot % 6) * 180, 136 - (slot / 6) * 46, 180, 42);
            }
            var clothCap = UiFactory.MakeText(box, "TxtClothCap", Localization.Get("牌桌桌布") + Localization.Get("（") + (BackgroundPrefs.TableClothPage + 1) + "/" + BackgroundPrefs.TableClothPageCount + Localization.Get("）"), 26, Palette.Ink);
            UiFactory.Place(clothCap.GetComponent<RectTransform>(), 0, 48, 400, 36);
            var clothPrev = UiFactory.MakeButton(box, "BtnClothPrev", Localization.Get("上一页"), Palette.BlueBtn, () => {
                SfxManager.PlayUiFlip();
                BackgroundPrefs.SetTableClothPage(BackgroundPrefs.TableClothPage - 1);
                reopen();
            });
            UiFactory.Place(clothPrev.GetComponent<RectTransform>(), -470, 48, 130, 38);
            var clothNext = UiFactory.MakeButton(box, "BtnClothNext", Localization.Get("下一页"), Palette.BlueBtn, () => {
                SfxManager.PlayUiFlip();
                BackgroundPrefs.SetTableClothPage(BackgroundPrefs.TableClothPage + 1);
                reopen();
            });
            UiFactory.Place(clothNext.GetComponent<RectTransform>(), 470, 48, 130, 38);
            for (int slot = 0; slot < BackgroundPrefs.BgPageSize; slot++)
            {
                int idx = BackgroundPrefs.TableClothPage * BackgroundPrefs.BgPageSize + slot;
                if (idx >= BackgroundPrefs.TableClothNames.Length) break;
                string label = Localization.Get(BackgroundPrefs.TableClothNames[idx]) + (BackgroundPrefs.TableClothIndex == idx ? " ✓" : "");
                var b = UiFactory.MakeButton(box, "BtnCloth_" + idx, label,
                    BackgroundPrefs.TableClothIndex == idx ? Palette.GoldBtn : Palette.BlueBtn, () => {
                    SfxManager.PlayUiTap();
                    BackgroundPrefs.SetTableCloth(idx);
                    BackgroundPrefs.ApplyTableCloth();
                    Object.Destroy(box.transform.parent.gameObject);
                });
                UiFactory.Place(b.GetComponent<RectTransform>(), -450 + (slot % 6) * 180, 6 - (slot / 6) * 46, 180, 42);
            }
            var moodCap = UiFactory.MakeText(box, "TxtMoodCap", Localization.Get("大厅氛围"), 26, Palette.Ink);
            UiFactory.Place(moodCap.GetComponent<RectTransform>(), 0, -80, 300, 32);
            for (int i = 0; i < 4; i++)
            {
                int midx = i;
                string moodLabel = Localization.Get(BackgroundPrefs.LobbyMoodNames[i]) + (BackgroundPrefs.LobbyMoodIndex == i ? " ✓" : "");
                var b = UiFactory.MakeButton(box, "BtnMood_" + i, moodLabel,
                    BackgroundPrefs.LobbyMoodIndex == i ? Palette.GoldBtn : Palette.BlueBtn, () => {
                    SfxManager.PlayUiTap();
                    BackgroundPrefs.SetLobbyMood(midx);
                    BackgroundPrefs.PlayLobbyMood();
                    Object.Destroy(box.transform.parent.gameObject);
                });
                UiFactory.Place(b.GetComponent<RectTransform>(), -330 + midx * 220, -122, 200, 42);
            }
            var centreCap = UiFactory.MakeText(box, "TxtCentreCap", Localization.Get("牌桌中心") + Localization.Get("（") + (TableCentrePage + 1) + "/" + TableCentrePageCount + Localization.Get("）"), 26, Palette.Ink);
            UiFactory.Place(centreCap.GetComponent<RectTransform>(), 0, -162, 400, 36);
            var centrePrev = UiFactory.MakeButton(box, "BtnCentrePrev", Localization.Get("上一页"), Palette.BlueBtn, () => {
                SfxManager.PlayUiFlip();
                TableCentrePage = Mathf.Clamp(TableCentrePage - 1, 0, TableCentrePageCount - 1);
                reopen();
            });
            UiFactory.Place(centrePrev.GetComponent<RectTransform>(), -470, -162, 130, 38);
            var centreNext = UiFactory.MakeButton(box, "BtnCentreNext", Localization.Get("下一页"), Palette.BlueBtn, () => {
                SfxManager.PlayUiFlip();
                TableCentrePage = Mathf.Clamp(TableCentrePage + 1, 0, TableCentrePageCount - 1);
                reopen();
            });
            UiFactory.Place(centreNext.GetComponent<RectTransform>(), 470, -162, 130, 38);
            int centreSel = PlayerPrefs.GetInt(TableCentreKey, 0);
            for (int slot = 0; slot < TableCentrePageSize; slot++)
            {
                int idx = TableCentrePage * TableCentrePageSize + slot;
                if (idx >= TableCentreNames.Length) break;
                string label = Localization.Get(TableCentreNames[idx]) + (centreSel == idx ? " ✓" : "");
                var b = UiFactory.MakeButton(box, "BtnCentre_" + idx, label,
                    centreSel == idx ? Palette.GoldBtn : Palette.BlueBtn, () => {
                    SfxManager.PlayUiTap();
                    PlayerPrefs.SetInt(TableCentreKey, idx);
                    PlayerPrefs.Save();
                    Object.Destroy(box.transform.parent.gameObject);
                });
                UiFactory.Place(b.GetComponent<RectTransform>(), -462 + slot * 132, -206, 126, 42);
            }
            var frameCap = UiFactory.MakeText(box, "TxtFrameCap", Localization.Get("桌框") + Localization.Get("（") + (TableFramePage + 1) + "/" + TableFramePageCount + Localization.Get("）"), 26, Palette.Ink);
            UiFactory.Place(frameCap.GetComponent<RectTransform>(), 0, -244, 400, 36);
            var framePrev = UiFactory.MakeButton(box, "BtnFramePrev", Localization.Get("上一页"), Palette.BlueBtn, () => {
                SfxManager.PlayUiFlip();
                TableFramePage = Mathf.Clamp(TableFramePage - 1, 0, TableFramePageCount - 1);
                reopen();
            });
            UiFactory.Place(framePrev.GetComponent<RectTransform>(), -470, -244, 130, 38);
            var frameNext = UiFactory.MakeButton(box, "BtnFrameNext", Localization.Get("下一页"), Palette.BlueBtn, () => {
                SfxManager.PlayUiFlip();
                TableFramePage = Mathf.Clamp(TableFramePage + 1, 0, TableFramePageCount - 1);
                reopen();
            });
            UiFactory.Place(frameNext.GetComponent<RectTransform>(), 470, -244, 130, 38);
            int frameSel = PlayerPrefs.GetInt(TableFrameKey, 0);
            for (int slot = 0; slot < TableFramePageSize; slot++)
            {
                int idx = TableFramePage * TableFramePageSize + slot;
                if (idx >= TableFrameNames.Length) break;
                string label = Localization.Get(TableFrameNames[idx]) + (frameSel == idx ? " ✓" : "");
                var b = UiFactory.MakeButton(box, "BtnFrame_" + idx, label,
                    frameSel == idx ? Palette.GoldBtn : Palette.BlueBtn, () => {
                    SfxManager.PlayUiTap();
                    PlayerPrefs.SetInt(TableFrameKey, idx);
                    PlayerPrefs.Save();
                    Object.Destroy(box.transform.parent.gameObject);
                });
                UiFactory.Place(b.GetComponent<RectTransform>(), -528 + slot * 96, -286, 90, 42);
            }
            var langCap = UiFactory.MakeText(box, "TxtLangCap", Localization.Get("语言"), 26, Palette.Ink);
            UiFactory.Place(langCap.GetComponent<RectTransform>(), -500, -330, 160, 32);
            string[] langLabels = { Localization.Get("跟随系统"), Localization.Get("中文"), "English" };
            for (int i = 0; i < 3; i++)
            {
                int mode = i;
                string langLabel = langLabels[i] + (Localization.LanguageMode == mode ? " ✓" : "");
                var b = UiFactory.MakeButton(box, "BtnLang_" + mode, langLabel,
                    Localization.LanguageMode == mode ? Palette.GoldBtn : Palette.BlueBtn, () => {
                    SfxManager.PlayUiTap();
                    Localization.SetLanguageMode(mode);
                    reopen();
                });
                UiFactory.Place(b.GetComponent<RectTransform>(), -265 + mode * 270, -330, 260, 38);
            }
        }

        public static void ShowSupport(GameObject parent)
        {
            var box = OpenPanel(parent, Localization.Get("客服"));
            ApplyPanelBg(box, 12); // 云海
            Body(box, Localization.Get("客服邮箱：support@chuanyue-mahjong.example\n工作时间 9:00–21:00，反馈 24 小时内回复。"));
        }

        public static void ShowAtlas(GameObject parent)
        {
            var box = OpenPanel(parent, Localization.Get("图鉴"));
            ApplyPanelBg(box, 13); // 星空
            Body(box, Localization.Get("牌面图鉴：万 / 条 / 筒 1–9，共 27 种牌面。\n已收集：全部（本地图鉴，随对局解锁说明）。"));
        }

        public static void ShowMore(GameObject parent)
        {
            var box = OpenPanel(parent, Localization.Get("更多"));
            Body(box, Localization.Get("关于川悦麻将 v1.0.0\n玩法：血战到底（打缺门、刮风下雨）\n本地人机对局，虚拟豆，无现金。"));
        }

        public static void ShowModeSelect(GameObject parent, System.Action<string> start)
        {
            var box = OpenPanel(parent, Localization.Get("更多玩法"));
            // Round-3 cloud background for the mode-select panel; a
            // missing file keeps the default panel background.
            var cloudBg = BackgroundArt.GenericBg(0);
            if (cloudBg != null)
            {
                var img = box.GetComponent<Image>();
                if (img != null)
                {
                    img.sprite = cloudBg;
                    img.color = Color.white;
                }
            }
            string[] modes = { "血战到底", "红中血流", "二人麻将", "好友房" };
            for (int i = 0; i < modes.Length; i++)
            {
                string m = modes[i];
                var b = UiFactory.MakeButton(box, "Mode_" + m, Localization.Get(m), Palette.GoldBtn, () => { SfxManager.PlayUiTap(); start(m); });
                UiFactory.Place(b.GetComponent<RectTransform>(), -300 + (i % 2) * 300, 150 - (i / 2) * 120, 260, 90);
            }
        }

        public static void ShowCollection(GameObject parent)
        {
            var box = OpenPanel(parent, Localization.Get("典藏寻访"), null, 5); // 橄榄弹窗背景
            Body(box, Localization.Get("典藏角色与牌桌皮肤（虚拟装扮）。\n当前可查看，获得方式：任务与活动奖励。"));
        }

        public static void ShowSeason(GameObject parent, TaskStore tasks, ProfileStore p)
        {
            var box = OpenPanel(parent, Localization.Get("赛季手册"), null, 6); // 青绿弹窗背景
            Body(box, Localization.Get("S17 赛季：完成任务提升赛季等级，领取豆奖励。\n当前进度按任务完成度计算。"));
            var claim = UiFactory.MakeButton(box, "BtnSeasonClaim", Localization.Get("领取赛季奖励"), Palette.GoldBtn, () => {
                p.AddBeans(5000000L); SfxManager.PlaySuccess(); SfxManager.PlayCoin(); Object.Destroy(box.transform.parent.gameObject);
            }, null, MJCommonArt.Icon2(14)); // 成就图标
            UiFactory.Place(claim.GetComponent<RectTransform>(), 0, -220, 240, 80);
        }

        public static void ShowActivity(GameObject parent, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, Localization.Get("活动"), null, 2); // 柠檬弹窗背景
            bool claimedToday = PlayerPrefs.GetString(ActivityClaimDateKey, "") == System.DateTime.Now.ToString("yyyy-MM-dd");
            Body(box, claimedToday
                ? Localization.Get("今日活动：今天已领取，明天再来。")
                : Localization.Get("今日活动：登录即领 1000万豆（每天一次）。"));
            var claim = UiFactory.MakeButton(box, "BtnActClaim", claimedToday ? Localization.Get("今日已领取") : Localization.Get("领取 1000万豆"), Palette.GoldBtn, () => {
                // 按天判定成功的分支才发奖并计签到：同一天重复点直接拦下，
                // 不重复发豆、也不重复调 AddCheckinDay。
                string today = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (PlayerPrefs.GetString(ActivityClaimDateKey, "") == today) { SfxManager.PlayError(); return; }
                PlayerPrefs.SetString(ActivityClaimDateKey, today);
                p.AddBeans(10000000L);
                p.AddCheckinDay(); // 累计统计：每日签到成功 +1 天
                PlayerPrefs.Save();
                SfxManager.PlaySuccess(); SfxManager.PlayCoin(); refresh(); Object.Destroy(box.transform.parent.gameObject);
            }, null, MJCommonArt.Icon2(0)); // 金币图标
            UiFactory.Place(claim.GetComponent<RectTransform>(), 0, -220, 240, 80);
        }

        public static void ShowMonthCard(GameObject parent, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, Localization.Get("月卡"), null, 4); // 藏青弹窗背景
            Body(box, Localization.Get("月卡：每天领 500万豆，共 30 天。开通需 60 钻（虚拟道具）。"));
            var buy = UiFactory.MakeButton(box, "BtnMonthBuy", Localization.Get("开通月卡（60 钻）"), Palette.GoldBtn, () => {
                if (p.Diamonds >= 60) { p.AddDiamonds(-60); p.AddBeans(5000000L); SfxManager.PlaySuccess(); SfxManager.PlayCoin(); refresh(); }
                else SfxManager.PlayError();
                Object.Destroy(box.transform.parent.gameObject);
            }, null, MJCommonArt.Icon2(1)); // 钻石图标
            UiFactory.Place(buy.GetComponent<RectTransform>(), 0, -220, 260, 80);
        }

        public static void ShowResult(GameObject parent, string summary, System.Action again, System.Action backHall)
        {
            var box = OpenPanel(parent, Localization.Get("对局结束"));
            AddOverlay(box, EffectsArt.HuGlow2(5), 0, 40, 480, 480); // 胡牌光晕
            AddOverlay(box, MJCommonArt.Decor2(6), 0, -300, 900, 24); // 波浪分隔线
            Body(box, summary);
            var a = UiFactory.MakeButton(box, "BtnAgain", Localization.Get("再来一局"), Palette.GoldBtn, () => { SfxManager.PlayUiTap(); again(); }, MJCommonArt.Button2(2)); // 金大按钮
            UiFactory.Place(a.GetComponent<RectTransform>(), -180, -220, 220, 80);
            var b = UiFactory.MakeButton(box, "BtnBackHall", Localization.Get("回大厅"), Palette.BlueBtn, () => { SfxManager.PlayUiTap(); backHall(); }, MJCommonArt.Button2(4)); // 蓝中按钮
            UiFactory.Place(b.GetComponent<RectTransform>(), 180, -220, 220, 80);
        }

        /// <summary>结构化结算面板：每家分项列出胡番/番型、杠分明细、杠赔付、查叫/查花猪、豆子增减。</summary>
        public static void ShowSettlement(GameObject parent, SettlementResult r, System.Action again, System.Action backHall)
        {
            // × 关闭时切回场景 BGM：赢了在播胜利 BGM，关面板就换回牌桌
            // BGM；没赢时牌桌 BGM 本就在播，PlaySceneBgm 是空操作。
            var box = OpenPanel(parent, Localization.Get("对局结束"), () => BackgroundPrefs.PlaySceneBgm());
            var lines = new System.Collections.Generic.List<string>();
            bool anyHu = false; bool anyGang = false; bool anyGain = false; int maxFan = 0;
            for (int i = 0; i < r.seats.Length; i++)
            {
                var s = r.seats[i];
                if (s.isHu) { anyHu = true; if (s.huFan > maxFan) maxFan = s.huFan; }
                if (s.gangScore > 0) anyGang = true;
                if (s.beansDelta > 0) anyGain = true;
                var parts = new System.Collections.Generic.List<string>();
                parts.Add(s.name + Localization.Get("：") + (s.isHu
                    ? Localization.Get("胡 ") + s.huFan + Localization.Get(" 番") + (s.fanTypes.Count > 0 ? Localization.Get("（") + string.Join(Localization.Get("、"), s.fanTypes.ConvertAll(f => Localization.Get(f)).ToArray()) + Localization.Get("）") : "")
                    : Localization.Get("未胡")));
                if (s.isGangFlower) parts.Add(Localization.Get("杠上花"));
                if (s.isQiangGang) parts.Add(Localization.Get("抢杠胡"));
                if (s.gangScore > 0)
                    parts.Add(Localization.Get("杠 ") + s.gangScore + Localization.Get(" 番（直") + s.gangZhi + Localization.Get("/弯") + s.gangWan + Localization.Get("/暗") + s.gangAn + ")");
                if (s.gangPaid > 0) parts.Add(Localization.Get("杠赔付 -") + s.gangPaid + Localization.Get(" 番"));
                if (s.chaJiao != 0) parts.Add(Localization.Get("查叫 ") + (s.chaJiao > 0 ? "+" : "") + s.chaJiao + Localization.Get(" 番"));
                if (s.huaZhu != 0) parts.Add(Localization.Get("查花猪 ") + (s.huaZhu > 0 ? "+" : "") + s.huaZhu + Localization.Get(" 番"));
                string delta = s.beansDelta >= 0 ? "+" + BeansFormat.Format(s.beansDelta) : BeansFormat.Format(s.beansDelta);
                parts.Add(delta + Localization.Get(" 豆"));
                lines.Add(string.Join(Localization.Get("，"), parts.ToArray()));
            }
            if (r.wallExhausted) lines.Add(Localization.Get("牌墙已摸完（查叫/查花猪已结算）"));
            if (r.bankruptProtected) lines.Add(Localization.Get("破产补助：+") + BeansFormat.Format(r.reliefBeans) + Localization.Get(" 豆"));
            // 结算特效（在文字和按钮之下）：有人胡 → 胡牌光晕（按最大番数选色）
            // + 彩带；有人杠 → 杠冲击波；有人赢豆 → 金币雨；摸完没人胡 → 灰雾。
            if (anyHu)
            {
                AddOverlay(box, EffectsArt.HuGlow2(maxFan % 10), 0, 40, 520, 520);
                AddOverlay(box, EffectsArt.Ribbon(maxFan % 10), 0, 180, 700, 120);
            }
            if (anyGang) AddOverlay(box, EffectsArt.GangImpact2(0), 0, 0, 320, 320);
            if (anyGain) AddOverlay(box, EffectsArt.CoinRain2(0), 0, -180, 640, 180);
            if (r.wallExhausted && !anyHu) AddOverlay(box, EffectsArt.Fog(0), 0, 0, 760, 460);
            AddOverlay(box, MJCommonArt.Decor2(6), 0, -300, 900, 24); // 波浪分隔线
            Body(box, string.Join("\n", lines.ToArray()));
            var a = UiFactory.MakeButton(box, "BtnAgain", Localization.Get("再来一局"), Palette.GoldBtn, () => { SfxManager.PlayUiTap(); again(); }, MJCommonArt.Button2(2)); // 金大按钮
            UiFactory.Place(a.GetComponent<RectTransform>(), -180, -220, 220, 80);
            var b = UiFactory.MakeButton(box, "BtnBackHall", Localization.Get("回大厅"), Palette.BlueBtn, () => { SfxManager.PlayUiTap(); backHall(); }, MJCommonArt.Button2(4)); // 蓝中按钮
            UiFactory.Place(b.GetComponent<RectTransform>(), 180, -220, 220, 80);
        }

        public static void ShowTableMenu(GameObject parent, System.Action backHall, System.Action restart)
        {
            var box = OpenPanel(parent, Localization.Get("菜单"));
            var a = UiFactory.MakeButton(box, "BtnRestart", Localization.Get("重新开局"), Palette.GoldBtn, () => { SfxManager.PlayUiTap(); restart(); }, MJCommonArt.Button2(8)); // 绿大按钮
            UiFactory.Place(a.GetComponent<RectTransform>(), -180, -100, 220, 80);
            var b = UiFactory.MakeButton(box, "BtnQuit", Localization.Get("回大厅"), Palette.BlueBtn, () => { SfxManager.PlayUiTap(); backHall(); }, MJCommonArt.Button2(4)); // 蓝中按钮
            UiFactory.Place(b.GetComponent<RectTransform>(), 180, -100, 220, 80);
        }

        public static void ShowTileTypes(GameObject parent)
        {
            var box = OpenPanel(parent, Localization.Get("牌型说明"));
            Body(box, Localization.Get("血战到底：打缺门，胡牌后继续，刮风下雨杠牌即得分。\n番型：平胡 1 番，对对胡 2 番，清一色 2 番，七对 2 番，清七对 4 番，自摸 +1 番。"));
        }

        public static void ShowChat(GameObject parent, GameManager game)
        {
            var box = OpenPanel(parent, Localization.Get("聊天 / 表情"));
            string[] msgs = { "快点呀~", "好牌！", "再想想", "哈哈，手气不错" };
            for (int i = 0; i < msgs.Length; i++)
            {
                string m = msgs[i];
                var b = UiFactory.MakeButton(box, "Chat_" + i, Localization.Get(m), Palette.BlueBtn, () => {
                    SfxManager.PlayChat();
                    Object.Destroy(box.transform.parent.gameObject);
                });
                UiFactory.Place(b.GetComponent<RectTransform>(), -300 + (i % 2) * 300, 150 - (i / 2) * 100, 260, 80);
            }
        }
    }
}
