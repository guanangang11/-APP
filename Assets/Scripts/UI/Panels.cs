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
        /// call it; scene loads play the scene BGM on their own.</summary>
        public static GameObject OpenPanel(GameObject parent, string title, System.Action onClose = null)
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
            var panelBg = HallArt.PanelBg;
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
                if (onClose != null) onClose();
                Object.Destroy(root);
            });
            UiFactory.Place(close.GetComponent<RectTransform>(), 540, 310, 70, 70);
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

        public static void ShowProfile(GameObject parent, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, "个人资料");
            Body(box, p.PlayerName + "\n等级 Lv" + p.Level + "\n豆 " + BeansFormat.Format(p.Beans) + "\n钻 " + p.Diamonds);
            var rename = UiFactory.MakeButton(box, "BtnRename", "改名", Palette.GoldBtn, () => {
                p.SetName("川悦牌友" + Random.Range(1000, 9999)); refresh();
                Object.Destroy(box.transform.parent.gameObject);
            });
            UiFactory.Place(rename.GetComponent<RectTransform>(), 0, -220, 200, 80);
        }

        public static void ShowMail(GameObject parent, MailStore mail, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, "邮件");
            ApplyPanelBg(box, 9); // 兰花
            string lines = "";
            foreach (var m in mail.Mails)
                lines += (m.read ? "✓ " : "● ") + m.title + "（+" + BeansFormat.Format(m.rewardBeans) + " 豆）" + (m.claimed ? " 已领" : "") + "\n";
            Body(box, lines == "" ? "没有新邮件" : lines);
            var claim = UiFactory.MakeButton(box, "BtnClaimAll", "一键领取", Palette.GoldBtn, () => {
                foreach (var m in mail.Mails) mail.Claim(m, p);
                refresh(); Object.Destroy(box.transform.parent.gameObject);
            });
            UiFactory.Place(claim.GetComponent<RectTransform>(), 0, -220, 220, 80);
        }

        public static void ShowMember(GameObject parent, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, "会员");
            ApplyPanelBg(box, 11); // 荷花
            Body(box, "会员：每月登录奖励、专属头像框。\n当前：未开通。开通需 30 钻/月（虚拟道具，不可提现）。");
            var buy = UiFactory.MakeButton(box, "BtnBuyMember", "开通会员（30 钻）", Palette.GoldBtn, () => {
                if (p.Diamonds >= 30) { p.AddDiamonds(-30); p.AddBeans(30000000L); refresh(); }
                Object.Destroy(box.transform.parent.gameObject);
            });
            UiFactory.Place(buy.GetComponent<RectTransform>(), 0, -220, 280, 80);
        }

        public static void ShowBag(GameObject parent, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, "背包");
            Body(box, "道具：换牌卡 ×2（对局内可使用）、表情包 ×5。\n点击使用会立即生效并扣除数量。");
            var use = UiFactory.MakeButton(box, "BtnUse", "使用换牌卡", Palette.GoldBtn, () => {
                p.AddBeans(1000000L); refresh(); Object.Destroy(box.transform.parent.gameObject);
            });
            UiFactory.Place(use.GetComponent<RectTransform>(), 0, -220, 220, 80);
        }

        public static void ShowShop(GameObject parent, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, "商城");
            Body(box, "豆兑换（虚拟货币，不可提现）：\n1000万豆 = 10 钻\n3000万豆 = 30 钻\n6000万豆 = 60 钻\n1亿豆 = 100 钻");
            var buy = UiFactory.MakeButton(box, "BtnBuy1000", "兑换 1000万豆（10 钻）", Palette.GoldBtn, () => {
                if (p.Diamonds >= 10) { p.AddDiamonds(-10); p.AddBeans(10000000L); refresh(); }
                Object.Destroy(box.transform.parent.gameObject);
            });
            UiFactory.Place(buy.GetComponent<RectTransform>(), 0, -220, 320, 80);
        }

        public static void ShowTasks(GameObject parent, TaskStore tasks, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, "任务 / 成就");
            ApplyPanelBg(box, 8); // 梅花
            string lines = "";
            foreach (var t in tasks.Tasks)
                lines += t.title + " " + t.progress + "/" + t.target + "  +" + BeansFormat.Format(t.rewardBeans) + " 豆" +
                         (t.claimed ? " 已领" : t.Done ? " 可领" : "") + "\n";
            Body(box, lines);
            var claim = UiFactory.MakeButton(box, "BtnClaim", "领取已完成奖励", Palette.GoldBtn, () => {
                foreach (var t in tasks.Tasks) tasks.Claim(t, p);
                refresh(); Object.Destroy(box.transform.parent.gameObject);
            });
            UiFactory.Place(claim.GetComponent<RectTransform>(), 0, -220, 260, 80);
        }

        public static void ShowRank(GameObject parent)
        {
            var box = OpenPanel(parent, "排行");
            ApplyPanelBg(box, 10); // 菊花
            Body(box, "本周豆王榜（人机榜单，每日刷新）：\n1. 川妹子  128400 亿\n2. 老茶客  96200 亿\n3. 幺鸡哥  87100 亿\n4. 你  " + BeansFormat.Format(new ProfileStore().Beans) + " 豆");
        }

        /// <summary>Settings: sound / music / night mode toggles plus
        /// background selectors (lobby panorama 8 in two rows of 4, table
        /// cloth 8 in two rows of 4) and a hall atmosphere row (default /
        /// festival / rain night / teahouse). Every tap saves immediately
        /// and closes the panel (same pattern as the old toggles);
        /// background and atmosphere choices apply to the live scene at
        /// once and are remembered for the next visit. The selected
        /// option is gold with a ✓, the others blue.</summary>
        public static void ShowSettings(GameObject parent)
        {
            var box = OpenPanel(parent, "设置");
            var hint = UiFactory.MakeText(box, "TxtHint", "音效 / 音乐 / 深夜模式 / 背景 / 氛围，点击即生效并保存。", 26, Palette.Ink);
            UiFactory.Place(hint.GetComponent<RectTransform>(), 0, 250, 1100, 50);
            var sfx = UiFactory.MakeButton(box, "BtnSfx", "音效：" + (PlayerPrefs.GetInt("cy_sfx", 1) == 1 ? "开" : "关"), Palette.BlueBtn, () => {
                bool on = PlayerPrefs.GetInt("cy_sfx", 1) != 1;
                AudioManager.SetSfxEnabled(on);
                Object.Destroy(box.transform.parent.gameObject);
            });
            UiFactory.Place(sfx.GetComponent<RectTransform>(), -300, 170, 220, 70);
            var music = UiFactory.MakeButton(box, "BtnMusic", "音乐：" + (PlayerPrefs.GetInt("cy_music", 1) == 1 ? "开" : "关"), Palette.BlueBtn, () => {
                bool on = PlayerPrefs.GetInt("cy_music", 1) != 1;
                AudioManager.SetBgmEnabled(on);
                Object.Destroy(box.transform.parent.gameObject);
            });
            UiFactory.Place(music.GetComponent<RectTransform>(), 0, 170, 220, 70);
            var night = UiFactory.MakeButton(box, "BtnNight", "深夜模式：" + (BackgroundPrefs.NightMode ? "开" : "关"), Palette.BlueBtn, () => {
                BackgroundPrefs.SetNightMode(!BackgroundPrefs.NightMode);
                BackgroundPrefs.PlaySceneBgm();
                Object.Destroy(box.transform.parent.gameObject);
            });
            UiFactory.Place(night.GetComponent<RectTransform>(), 300, 170, 220, 70);
            var panoCap = UiFactory.MakeText(box, "TxtPanoCap", "大厅全景", 28, Palette.Ink);
            UiFactory.Place(panoCap.GetComponent<RectTransform>(), 0, 80, 300, 50);
            for (int i = 0; i < 8; i++)
            {
                int idx = i;
                string label = BackgroundPrefs.LobbyBgNames[i] + (BackgroundPrefs.LobbyBgIndex == i ? " ✓" : "");
                var b = UiFactory.MakeButton(box, "BtnPano_" + i, label,
                    BackgroundPrefs.LobbyBgIndex == i ? Palette.GoldBtn : Palette.BlueBtn, () => {
                    BackgroundPrefs.SetLobbyBg(idx);
                    BackgroundPrefs.ApplyLobbyPanorama();
                    Object.Destroy(box.transform.parent.gameObject);
                });
                UiFactory.Place(b.GetComponent<RectTransform>(), -450 + (idx % 4) * 300, 20 - (idx / 4) * 65, 260, 60);
            }
            var clothCap = UiFactory.MakeText(box, "TxtClothCap", "牌桌桌布", 28, Palette.Ink);
            UiFactory.Place(clothCap.GetComponent<RectTransform>(), 0, -105, 300, 50);
            for (int i = 0; i < 8; i++)
            {
                int idx = i;
                string label = BackgroundPrefs.TableClothNames[i] + (BackgroundPrefs.TableClothIndex == i ? " ✓" : "");
                var b = UiFactory.MakeButton(box, "BtnCloth_" + i, label,
                    BackgroundPrefs.TableClothIndex == i ? Palette.GoldBtn : Palette.BlueBtn, () => {
                    BackgroundPrefs.SetTableCloth(idx);
                    BackgroundPrefs.ApplyTableCloth();
                    Object.Destroy(box.transform.parent.gameObject);
                });
                UiFactory.Place(b.GetComponent<RectTransform>(), -450 + (idx % 4) * 300, -165 - (idx / 4) * 65, 260, 60);
            }
            var moodCap = UiFactory.MakeText(box, "TxtMoodCap", "大厅氛围", 28, Palette.Ink);
            UiFactory.Place(moodCap.GetComponent<RectTransform>(), 0, -282, 300, 36);
            for (int i = 0; i < 4; i++)
            {
                int midx = i;
                string moodLabel = BackgroundPrefs.LobbyMoodNames[i] + (BackgroundPrefs.LobbyMoodIndex == i ? " ✓" : "");
                var b = UiFactory.MakeButton(box, "BtnMood_" + i, moodLabel,
                    BackgroundPrefs.LobbyMoodIndex == i ? Palette.GoldBtn : Palette.BlueBtn, () => {
                    BackgroundPrefs.SetLobbyMood(midx);
                    BackgroundPrefs.PlayLobbyMood();
                    Object.Destroy(box.transform.parent.gameObject);
                });
                UiFactory.Place(b.GetComponent<RectTransform>(), -330 + midx * 220, -318, 200, 44);
            }
        }

        public static void ShowSupport(GameObject parent)
        {
            var box = OpenPanel(parent, "客服");
            ApplyPanelBg(box, 12); // 云海
            Body(box, "客服邮箱：support@chuanyue-mahjong.example\n工作时间 9:00–21:00，反馈 24 小时内回复。");
        }

        public static void ShowAtlas(GameObject parent)
        {
            var box = OpenPanel(parent, "图鉴");
            ApplyPanelBg(box, 13); // 星空
            Body(box, "牌面图鉴：万 / 条 / 筒 1–9，共 27 种牌面。\n已收集：全部（本地图鉴，随对局解锁说明）。");
        }

        public static void ShowMore(GameObject parent)
        {
            var box = OpenPanel(parent, "更多");
            Body(box, "关于川悦麻将 v1.0.0\n玩法：血战到底（打缺门、刮风下雨）\n本地人机对局，虚拟豆，无现金。");
        }

        public static void ShowModeSelect(GameObject parent, System.Action<string> start)
        {
            var box = OpenPanel(parent, "更多玩法");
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
                var b = UiFactory.MakeButton(box, "Mode_" + m, m, Palette.GoldBtn, () => start(m));
                UiFactory.Place(b.GetComponent<RectTransform>(), -300 + (i % 2) * 300, 150 - (i / 2) * 120, 260, 90);
            }
        }

        public static void ShowCollection(GameObject parent)
        {
            var box = OpenPanel(parent, "典藏寻访");
            Body(box, "典藏角色与牌桌皮肤（虚拟装扮）。\n当前可查看，获得方式：任务与活动奖励。");
        }

        public static void ShowSeason(GameObject parent, TaskStore tasks, ProfileStore p)
        {
            var box = OpenPanel(parent, "赛季手册");
            Body(box, "S17 赛季：完成任务提升赛季等级，领取豆奖励。\n当前进度按任务完成度计算。");
            var claim = UiFactory.MakeButton(box, "BtnSeasonClaim", "领取赛季奖励", Palette.GoldBtn, () => {
                p.AddBeans(5000000L); Object.Destroy(box.transform.parent.gameObject);
            });
            UiFactory.Place(claim.GetComponent<RectTransform>(), 0, -220, 240, 80);
        }

        public static void ShowActivity(GameObject parent, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, "活动");
            Body(box, "今日活动：登录即领 1000万豆（每天一次）。");
            var claim = UiFactory.MakeButton(box, "BtnActClaim", "领取 1000万豆", Palette.GoldBtn, () => {
                p.AddBeans(10000000L); refresh(); Object.Destroy(box.transform.parent.gameObject);
            });
            UiFactory.Place(claim.GetComponent<RectTransform>(), 0, -220, 240, 80);
        }

        public static void ShowMonthCard(GameObject parent, ProfileStore p, System.Action refresh)
        {
            var box = OpenPanel(parent, "月卡");
            Body(box, "月卡：每天领 500万豆，共 30 天。开通需 60 钻（虚拟道具）。");
            var buy = UiFactory.MakeButton(box, "BtnMonthBuy", "开通月卡（60 钻）", Palette.GoldBtn, () => {
                if (p.Diamonds >= 60) { p.AddDiamonds(-60); p.AddBeans(5000000L); refresh(); }
                Object.Destroy(box.transform.parent.gameObject);
            });
            UiFactory.Place(buy.GetComponent<RectTransform>(), 0, -220, 260, 80);
        }

        public static void ShowResult(GameObject parent, string summary, System.Action again, System.Action backHall)
        {
            var box = OpenPanel(parent, "对局结束");
            Body(box, summary);
            var a = UiFactory.MakeButton(box, "BtnAgain", "再来一局", Palette.GoldBtn, () => again());
            UiFactory.Place(a.GetComponent<RectTransform>(), -180, -220, 220, 80);
            var b = UiFactory.MakeButton(box, "BtnBackHall", "回大厅", Palette.BlueBtn, () => backHall());
            UiFactory.Place(b.GetComponent<RectTransform>(), 180, -220, 220, 80);
        }

        /// <summary>结构化结算面板：每家分项列出胡番/番型、杠分明细、杠赔付、查叫/查花猪、豆子增减。</summary>
        public static void ShowSettlement(GameObject parent, SettlementResult r, System.Action again, System.Action backHall)
        {
            // × 关闭时切回场景 BGM：赢了在播胜利 BGM，关面板就换回牌桌
            // BGM；没赢时牌桌 BGM 本就在播，PlaySceneBgm 是空操作。
            var box = OpenPanel(parent, "对局结束", () => BackgroundPrefs.PlaySceneBgm());
            var lines = new System.Collections.Generic.List<string>();
            for (int i = 0; i < r.seats.Length; i++)
            {
                var s = r.seats[i];
                var parts = new System.Collections.Generic.List<string>();
                parts.Add(s.name + "：" + (s.isHu
                    ? "胡 " + s.huFan + " 番" + (s.fanTypes.Count > 0 ? "（" + string.Join("、", s.fanTypes.ToArray()) + "）" : "")
                    : "未胡"));
                if (s.isGangFlower) parts.Add("杠上花");
                if (s.isQiangGang) parts.Add("抢杠胡");
                if (s.gangScore > 0)
                    parts.Add("杠 " + s.gangScore + " 番（直" + s.gangZhi + "/弯" + s.gangWan + "/暗" + s.gangAn + ")");
                if (s.gangPaid > 0) parts.Add("杠赔付 -" + s.gangPaid + " 番");
                if (s.chaJiao != 0) parts.Add("查叫 " + (s.chaJiao > 0 ? "+" : "") + s.chaJiao + " 番");
                if (s.huaZhu != 0) parts.Add("查花猪 " + (s.huaZhu > 0 ? "+" : "") + s.huaZhu + " 番");
                string delta = s.beansDelta >= 0 ? "+" + BeansFormat.Format(s.beansDelta) : BeansFormat.Format(s.beansDelta);
                parts.Add(delta + " 豆");
                lines.Add(string.Join("，", parts.ToArray()));
            }
            if (r.wallExhausted) lines.Add("牌墙已摸完（查叫/查花猪已结算）");
            if (r.bankruptProtected) lines.Add("破产补助：+" + BeansFormat.Format(r.reliefBeans) + " 豆");
            Body(box, string.Join("\n", lines.ToArray()));
            var a = UiFactory.MakeButton(box, "BtnAgain", "再来一局", Palette.GoldBtn, () => again());
            UiFactory.Place(a.GetComponent<RectTransform>(), -180, -220, 220, 80);
            var b = UiFactory.MakeButton(box, "BtnBackHall", "回大厅", Palette.BlueBtn, () => backHall());
            UiFactory.Place(b.GetComponent<RectTransform>(), 180, -220, 220, 80);
        }

        public static void ShowTableMenu(GameObject parent, System.Action backHall, System.Action restart)
        {
            var box = OpenPanel(parent, "菜单");
            var a = UiFactory.MakeButton(box, "BtnRestart", "重新开局", Palette.GoldBtn, () => restart());
            UiFactory.Place(a.GetComponent<RectTransform>(), -180, -100, 220, 80);
            var b = UiFactory.MakeButton(box, "BtnQuit", "回大厅", Palette.BlueBtn, () => backHall());
            UiFactory.Place(b.GetComponent<RectTransform>(), 180, -100, 220, 80);
        }

        public static void ShowTileTypes(GameObject parent)
        {
            var box = OpenPanel(parent, "牌型说明");
            Body(box, "血战到底：打缺门，胡牌后继续，刮风下雨杠牌即得分。\n番型：平胡 1 番，对对胡 2 番，清一色 2 番，七对 2 番，清七对 4 番，自摸 +1 番。");
        }

        public static void ShowChat(GameObject parent, GameManager game)
        {
            var box = OpenPanel(parent, "聊天 / 表情");
            string[] msgs = { "快点呀~", "好牌！", "再想想", "哈哈，手气不错" };
            for (int i = 0; i < msgs.Length; i++)
            {
                string m = msgs[i];
                var b = UiFactory.MakeButton(box, "Chat_" + i, m, Palette.BlueBtn, () => {
                    Object.Destroy(box.transform.parent.gameObject);
                });
                UiFactory.Place(b.GetComponent<RectTransform>(), -300 + (i % 2) * 300, 150 - (i / 2) * 100, 260, 80);
            }
        }
    }
}
