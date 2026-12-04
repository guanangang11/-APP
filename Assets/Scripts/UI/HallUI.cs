using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChuanYue.App
{
    /// <summary>Lobby (Hall). Landscape. Layout mirrors the confirmed v4 recording:
    /// avatar+currency top-left, 3D character centre, mode cards right,
    /// small entries around, bottom bar. NO 主播 section (removed per user).</summary>
    public class HallUI : MonoBehaviour
    {
        private ProfileStore _profile = new ProfileStore();
        private TaskStore _tasks = new TaskStore();
        private MailStore _mail = new MailStore();
        private UnityEngine.UI.Text _beansText;
        private UnityEngine.UI.Text _diamondsText;
        private GameObject _panelRoot;

        void Start()
        {
            var canvas = UiFactory.MakeCanvas(gameObject, "HallCanvas");
            BuildTopBar(canvas.gameObject);
            BuildModeCards(canvas.gameObject);
            BuildSideEntries(canvas.gameObject);
            BuildBottomBar(canvas.gameObject);
            BuildLeftColumn(canvas.gameObject);
            _panelRoot = new GameObject("Panels");
            _panelRoot.transform.SetParent(canvas.transform, false);
            RefreshCurrency();
        }

        void BuildTopBar(GameObject canvas)
        {
            var avatar = UiFactory.MakeButton(canvas, "BtnAvatar", "头像", Palette.BlueBtn, OpenProfile,
                HallArt.AvatarFrame);
            UiFactory.Place(avatar.GetComponent<RectTransform>(), -1050, 480, 120, 120);
            // Rank badge overlapping the avatar's bottom-right corner.
            ImgIcon(canvas, "ImgRank", HallArt.RankGold, -990, 420, 64, 64);
            // Currency icons next to the beans / diamonds labels.
            ImgIcon(canvas, "ImgCoin", HallArt.IconCoin, -800, 450, 44, 44);
            ImgIcon(canvas, "ImgDiamond", HallArt.IconDiamond, 585, 500, 44, 44);
            var name = UiFactory.MakeText(canvas, "TxtName", _profile.PlayerName + "  Lv" + _profile.Level, 30, Color.white);
            UiFactory.Place(name.GetComponent<RectTransform>(), -900, 500, 260, 50);
            _beansText = UiFactory.MakeText(canvas, "TxtBeans", "豆 0", 30, Palette.GoldBtn);
            UiFactory.Place(_beansText.GetComponent<RectTransform>(), -900, 450, 260, 50);
            var addBeans = UiFactory.MakeButton(canvas, "BtnAddBeans", "＋", Palette.GoldBtn, OpenShopPrompt);
            UiFactory.Place(addBeans.GetComponent<RectTransform>(), -740, 450, 60, 60);
            // 激励视频广告入口：看广告领金币（分控 v2），放豆子旁边。
            var watchAd = UiFactory.MakeButton(canvas, "BtnWatchAd", "看广告领金币", Palette.GoldBtn, OpenWatchAd);
            UiFactory.Place(watchAd.GetComponent<RectTransform>(), -480, 450, 240, 60);
            _diamondsText = UiFactory.MakeText(canvas, "TxtDiamonds", "钻 0", 30, Palette.BlueBtn);
            UiFactory.Place(_diamondsText.GetComponent<RectTransform>(), 700, 500, 200, 50);
            var mail = UiFactory.MakeButton(canvas, "BtnMail", "邮件(" + _mail.Unread + ")", Palette.BlueBtn, OpenMail);
            UiFactory.Place(mail.GetComponent<RectTransform>(), 850, 500, 160, 70);
            var member = UiFactory.MakeButton(canvas, "BtnMember", "会员", Palette.GoldBtn, OpenMember);
            UiFactory.Place(member.GetComponent<RectTransform>(), 1020, 500, 130, 70);
            var bag = UiFactory.MakeButton(canvas, "BtnBag", "背包", Palette.BlueBtn, OpenBag);
            UiFactory.Place(bag.GetComponent<RectTransform>(), 1150, 500, 130, 70);
        }

        void BuildModeCards(GameObject canvas)
        {
            // Right side mode cards. 主播 is deliberately absent.
            string[] modes = { "红中血流", "花话红颜", "血战到底", "长春麻将", "残局" };
            for (int i = 0; i < modes.Length; i++)
            {
                string m = modes[i];
                var b = UiFactory.MakeButton(canvas, "Mode_" + m, m + (m == "血战到底" || m == "长春麻将" ? "\n排位" : "\n娱乐"),
                    m == "血战到底" ? Palette.GoldBtn : Palette.BlueBtn,
                    () => StartMode(m),
                    ModeCardSprite(m));
                UiFactory.Place(b.GetComponent<RectTransform>(), 750 + (i % 2) * 320, 220 - (i / 2) * 260, 300, 220);
            }
            var more = UiFactory.MakeButton(canvas, "BtnMoreModes", "+ 更多玩法", Palette.PopupTop, OpenModeSelect);
            UiFactory.Place(more.GetComponent<RectTransform>(), 750, -300, 300, 90);
        }

        void BuildSideEntries(GameObject canvas)
        {
            var entries = new Dictionary<string, System.Action>
            {
                { "福利", OpenTasks }, { "排行", OpenRank }, { "设置", OpenSettings },
                { "成就", OpenTasks }, { "客服", OpenSupport }, { "图鉴", OpenAtlas },
            };
            int i = 0;
            foreach (var kv in entries)
            {
                var b = UiFactory.MakeButton(canvas, "Entry_" + kv.Key, kv.Key, Palette.BlueBtn, kv.Value,
                    EntrySprite(kv.Key));
                UiFactory.Place(b.GetComponent<RectTransform>(), 1080, 380 - i * 110, 150, 80);
                i++;
            }
        }

        void BuildBottomBar(GameObject canvas)
        {
            // (label, action, icon) in display order.
            var items = new (string, System.Action, Sprite)[]
            {
                ("福利", OpenTasks, HallArt.IconGift),
                ("图鉴", OpenAtlas, HallArt.IconBook),
                ("排行", OpenRank, HallArt.IconTrophy),
                ("客服", OpenSupport, HallArt.IconHeadset),
                ("更多", OpenMore, HallArt.IconGrid),
            };
            for (int i = 0; i < items.Length; i++)
            {
                var b = UiFactory.MakeButton(canvas, "Bottom_" + items[i].Item1, items[i].Item1,
                    Palette.PopupTop, items[i].Item2, null, items[i].Item3);
                UiFactory.Place(b.GetComponent<RectTransform>(), -400 + i * 200, -480, 170, 70);
            }
        }

        void BuildLeftColumn(GameObject canvas)
        {
            string[] items = { "典藏寻访", "赛季手册", "活动", "月卡", "商城", "特惠" };
            System.Action[] acts = { OpenCollection, OpenSeason, OpenActivity, OpenMonthCard, OpenShop, OpenShop };
            for (int i = 0; i < items.Length; i++)
            {
                var b = UiFactory.MakeButton(canvas, "Left_" + items[i], items[i],
                    i % 2 == 0 ? Palette.GoldBtn : Palette.BlueBtn, acts[i],
                    items[i] == "商城" ? HallArt.BtnShop : null);
                UiFactory.Place(b.GetComponent<RectTransform>(), -1080, 300 - i * 110, 200, 80);
            }
        }

        void RefreshCurrency()
        {
            if (_beansText != null) _beansText.text = "豆 " + BeansFormat.Format(_profile.Beans);
            if (_diamondsText != null) _diamondsText.text = "钻 " + _profile.Diamonds;
        }

        /// <summary>Plain image (no button) for icons/badges. Null sprite = skip.</summary>
        void ImgIcon(GameObject canvas, string name, Sprite sprite, float x, float y, float w, float h)
        {
            if (sprite == null) return;
            var go = new GameObject(name);
            go.transform.SetParent(canvas.transform, false);
            var img = go.AddComponent<UnityEngine.UI.Image>();
            img.sprite = sprite;
            img.color = Color.white;
            UiFactory.Place(img.GetComponent<RectTransform>(), x, y, w, h);
        }

        Sprite ModeCardSprite(string mode)
        {
            switch (mode)
            {
                case "血战到底": return HallArt.CardBlood;
                case "红中血流": return HallArt.CardXueliu;
                case "花话红颜": return HallArt.CardHuahua;
                case "长春麻将": return HallArt.CardChangchun;
                case "残局": return HallArt.CardCanju;
                default: return HallArt.BtnCardBlue;
            }
        }

        Sprite EntrySprite(string entry)
        {
            switch (entry)
            {
                case "福利": return HallArt.BtnTasks;
                case "排行": return HallArt.BtnRank;
                case "设置": return HallArt.BtnSettings;
                case "成就": return HallArt.BtnRecord;
                case "客服": return HallArt.BtnMail;
                case "图鉴": return HallArt.BtnBag;
                default: return null;
            }
        }

        void StartMode(string mode)
        {
            PlayerPrefs.SetString("cy_mode", mode);
            PlayerPrefs.Save();
            SceneManager.LoadScene("Table");
        }

        void OpenProfile() { Panels.ShowProfile(_panelRoot, _profile, RefreshCurrency); }
        void OpenMail() { Panels.ShowMail(_panelRoot, _mail, _profile, RefreshCurrency); }
        void OpenMember() { Panels.ShowMember(_panelRoot, _profile, RefreshCurrency); }
        void OpenBag() { Panels.ShowBag(_panelRoot, _profile, RefreshCurrency); }
        void OpenShop() { RechargePanel.Show(_panelRoot, _profile, RefreshCurrency); }
        void OpenShopPrompt() { RechargePanel.ShopPrompt(_panelRoot, _profile, RefreshCurrency, "豆子不足，去充值补充。"); }
        void OpenWatchAd()
        {
            RewardedAdService.WatchAd(_panelRoot, _profile, (ok, msg) =>
            {
                RefreshCurrency();
                RechargePanel.ShowAdReward(_panelRoot, msg);
            });
        }
        void OpenTasks() { Panels.ShowTasks(_panelRoot, _tasks, _profile, RefreshCurrency); }
        void OpenRank() { Panels.ShowRank(_panelRoot); }
        void OpenSettings() { Panels.ShowSettings(_panelRoot); }
        void OpenSupport() { Panels.ShowSupport(_panelRoot); }
        void OpenAtlas() { Panels.ShowAtlas(_panelRoot); }
        void OpenMore() { Panels.ShowMore(_panelRoot); }
        void OpenModeSelect() { Panels.ShowModeSelect(_panelRoot, StartMode); }
        void OpenCollection() { Panels.ShowCollection(_panelRoot); }
        void OpenSeason() { Panels.ShowSeason(_panelRoot, _tasks, _profile); }
        void OpenActivity() { Panels.ShowActivity(_panelRoot, _profile, RefreshCurrency); }
        void OpenMonthCard() { Panels.ShowMonthCard(_panelRoot, _profile, RefreshCurrency); }
    }
}
