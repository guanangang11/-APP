using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ChuanYue.Mahjong;

namespace ChuanYue.App
{
    /// <summary>Table scene: 3D table, 4 seats, hand at bottom, action buttons right.
    /// All action buttons call the real GameManager.</summary>
    public class TableUI : MonoBehaviour
    {
        private GameManager _game;
        private Text _statusText;
        private GameObject _handRoot;
        private bool _rechargePromptShown;

        void Start()
        {
            _game = gameObject.AddComponent<GameManager>();
            _game.OnStateChanged += Refresh;
            _game.OnLog += m => { if (_statusText != null) _statusText.text = m; };
            _game.OnHu += (seat, fan) => Effects.PlayHuBeam(gameObject);
            var canvas = UiFactory.MakeCanvas(gameObject, "TableCanvas");
            BuildTopBar(canvas.gameObject);
            BuildActions(canvas.gameObject);
            BuildHandArea(canvas.gameObject);
            BuildSeatLabels(canvas.gameObject);
            _game.NewGame(PlayerPrefs.GetString("cy_mode", "血战到底"));
            Refresh();
        }

        void BuildTopBar(GameObject canvas)
        {
            var menu = UiFactory.MakeButton(canvas, "BtnMenu", "菜单", Palette.PopupTop, OpenMenu);
            UiFactory.Place(menu.GetComponent<RectTransform>(), -1080, 480, 120, 70);
            var timer = UiFactory.MakeText(canvas, "TxtTimer", "18:20", 28, Color.white);
            UiFactory.Place(timer.GetComponent<RectTransform>(), -950, 480, 140, 50);
            var again = UiFactory.MakeButton(canvas, "BtnAgain", "再来一局", Palette.GoldBtn, Restart);
            UiFactory.Place(again.GetComponent<RectTransform>(), 1000, 480, 200, 70);
            _statusText = UiFactory.MakeText(canvas, "TxtStatus", "", 26, Color.white);
            UiFactory.Place(_statusText.GetComponent<RectTransform>(), 0, 480, 800, 50);
            var tileType = UiFactory.MakeButton(canvas, "BtnTileType", "牌型", Palette.BlueBtn, ShowTileTypes);
            UiFactory.Place(tileType.GetComponent<RectTransform>(), 850, 380, 130, 70);
        }

        void BuildActions(GameObject canvas)
        {
            var root = new GameObject("Actions");
            root.transform.SetParent(canvas.transform, false);
            // Action buttons use TableArt sprites with the glyph baked in
            // (Unity's built-in Arial has no CJK glyphs), so the label is
            // empty to avoid drawing the character twice. Sprites are
            // circular, so the rects are square; a missing texture falls
            // back to the solid palette colour via MakeButton.
            var hu = UiFactory.MakeButton(root, "BtnHu", "", Palette.AccentRed, () => { if (_game.HumanHu()) Refresh(); }, TableArt.BtnHu);
            UiFactory.Place(hu.GetComponent<RectTransform>(), 950, -200, 160, 160);
            var guo = UiFactory.MakeButton(root, "BtnGuo", "", Palette.CyanBtn, () => { _game.HumanPass(); Refresh(); }, TableArt.BtnGuo);
            UiFactory.Place(guo.GetComponent<RectTransform>(), 1120, -200, 160, 160);
            var peng = UiFactory.MakeButton(root, "BtnPeng", "", Palette.GoldBtn, () => { if (_game.HumanPeng()) Refresh(); }, TableArt.BtnPeng);
            UiFactory.Place(peng.GetComponent<RectTransform>(), 950, -20, 150, 150);
            var gang = UiFactory.MakeButton(root, "BtnGang", "", Palette.BlueBtn, () => { TryHumanGang(); Refresh(); }, TableArt.BtnGang);
            UiFactory.Place(gang.GetComponent<RectTransform>(), 1120, -20, 150, 150);
            var chat = UiFactory.MakeButton(root, "BtnChat", "聊天", Palette.PopupTop, OpenChat);
            UiFactory.Place(chat.GetComponent<RectTransform>(), 1120, 120, 130, 70);
            var emoji = UiFactory.MakeButton(root, "BtnEmoji", "表情", Palette.PopupTop, OpenChat);
            UiFactory.Place(emoji.GetComponent<RectTransform>(), 1120, 200, 130, 70);
        }

        void TryHumanGang()
        {
            var me = _game.seats[0];
            foreach (int t in new System.Collections.Generic.List<int>(me.hand))
                if (_game.HumanGang(t)) return;
        }

        void BuildHandArea(GameObject canvas)
        {
            _handRoot = new GameObject("Hand");
            _handRoot.transform.SetParent(canvas.transform, false);
            var missing = UiFactory.MakeButton(canvas, "BtnMissing", "定缺：万", Palette.GoldBtn, CycleMissing);
            UiFactory.Place(missing.GetComponent<RectTransform>(), -900, -420, 200, 70);
        }

        void CycleMissing()
        {
            int next = (_game.seats[0].missingSuit + 1) % 3;
            _game.SetMissingSuit(next);
            Refresh();
        }

        void BuildSeatLabels(GameObject canvas)
        {
            string[] pos = { "本家", "下家", "对家", "上家" };
            for (int i = 0; i < 4; i++)
            {
                var t = UiFactory.MakeText(canvas, "Seat_" + i, pos[i], 26, Color.white);
                float x = i == 0 ? 0 : i == 1 ? 1000 : i == 2 ? 0 : -1000;
                float y = i == 0 ? -480 : i == 1 ? 0 : i == 2 ? 420 : 0;
                UiFactory.Place(t.GetComponent<RectTransform>(), x, y, 160, 50);
            }
        }

        void Refresh()
        {
            if (_game == null || _game.seats[0] == null) return;
            foreach (Transform c in _handRoot.transform) Destroy(c.gameObject);
            var me = _game.seats[0];
            for (int i = 0; i < me.hand.Count; i++)
            {
                int tile = me.hand[i];
                // Own tile face when it imported; otherwise keep the old
                // text face so a missing sprite never leaves a blank tile.
                var face = TileArt.Face(tile);
                var b = UiFactory.MakeButton(_handRoot, "Tile_" + i,
                    face == null ? Tile.FaceText(tile) : "",
                    Palette.TileFace,
                    () => { if (_game.HumanDiscard(tile)) Refresh(); }, face);
                var rt = b.GetComponent<RectTransform>();
                UiFactory.Place(rt, -560 + i * 86, -480, 80, 110);
                b.GetComponentInChildren<Text>().color = Palette.Ink;
            }
            if (_game.gameOver) ShowResult();
        }

        void ShowResult()
        {
            Panels.ShowSettlement(gameObject, _game.GetSettlement(),
                () => { SceneManager.LoadScene("Table"); },
                () => { SceneManager.LoadScene("Hall"); });
            // 结算后豆子不足（低于一局底分 5 倍 = 1000万）时提示充值，只弹一次。
            if (!_rechargePromptShown)
            {
                var profile = new ProfileStore();
                long lowThreshold = GameManager.BaseScore * 5;
                if (profile.Beans < lowThreshold)
                {
                    _rechargePromptShown = true;
                    RechargePanel.ShopPrompt(gameObject, profile, null, "本局结束，豆子不足 " + BeansFormat.Format(lowThreshold) + "。");
                }
            }
        }

        void Restart() { SceneManager.LoadScene("Table"); }
        void OpenMenu() { Panels.ShowTableMenu(gameObject, () => SceneManager.LoadScene("Hall"), Restart); }
        void ShowTileTypes() { Panels.ShowTileTypes(gameObject); }
        void OpenChat() { Panels.ShowChat(gameObject, _game); }
    }
}
