using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ChuanYue.App
{
/// <summary>充值 / 商城面板（全球市场）。
/// 页签：豆子 / 钻石 / 兑换 / 购买记录。支付方式按平台显示：
/// iOS 只显示 Apple 内购，Android 只显示 Google Play 结算；
/// 模拟支付仅在编辑器/调试包出现，用于跑通全流程。
/// 合规：虚拟货币不可提现；真实渠道未接通前，购买走模拟支付不产生真实扣款。</summary>
public static class RechargePanel
{
private enum Tab { Beans, Diamonds, Exchange, Orders}

private static GameObject _box;
private static GameObject _content;
private static GameObject _parent;
private static ProfileStore _profile;
private static System.Action _refresh;
private static Tab _tab = Tab.Beans;
private static PaymentChannel _channel = PaymentChannel.Simulated;
private static Text _balanceText;
private static Text _statusText;

/// <summary>大厅商城入口：打开充值面板。</summary>
public static void Show(GameObject parent, ProfileStore profile, System.Action refresh)
{
_parent = parent;
_profile = profile;
_refresh = refresh;
_tab = Tab.Beans;
_channel = DefaultChannel();
_box = Panels.OpenPanel(parent, "商城 · 充值");
BuildTabs();
BuildContent();
}

/// <summary>余额不足引导：豆子不够时弹提示，两个选项并排——
/// 左“看广告领 2000万豆”（免费，调激励广告），右“充值钻石”（进充值面板，钻石可兑换豆子）。
/// TableUI（结算后）、HallUI（豆子旁的 + 号）调用。</summary>
public static void ShopPrompt(GameObject parent, ProfileStore profile, System.Action refresh, string reason)
{
var box = Panels.OpenPanel(parent, "豆子不足");
var body = UiFactory.MakeText(box, "Body", reason + "\n当前豆子：" + BeansFormat.Format(profile.Beans) + "，领金币或充值后可继续游戏。\n虚拟货币，不可提现。", 26, Palette.Ink);
UiFactory.Place(body.GetComponent<RectTransform>(), 0, 60, 1000, 260);
int remain = RewardedAdService.RemainingToday();
string adLabel = remain > 0 ? "看广告领 " + BeansFormat.Format(RewardedAdService.RewardBeans) + " 豆（剩 " + remain + " 次）" : "今日广告已领完";
var ad = UiFactory.MakeButton(box, "BtnWatchAd", adLabel, Palette.GoldBtn, () =>
{
RewardedAdService.WatchAd(parent, profile, (ok, msg) =>
{
if (ok)
{
Object.Destroy(box.transform.parent.gameObject);
refresh?.Invoke();
ShowAdReward(parent, msg);
}
else
{
ShowAdReward(parent, msg);
}
});
});
UiFactory.Place(ad.GetComponent<RectTransform>(), -260, -220, 440, 80);
var go = UiFactory.MakeButton(box, "BtnGoRecharge", "充值钻石", Palette.GoldBtn, () =>
{
Object.Destroy(box.transform.parent.gameObject);
Show(parent, profile, refresh);
});
UiFactory.Place(go.GetComponent<RectTransform>(), 260, -220, 440, 80);
var later = UiFactory.MakeButton(box, "BtnLater", "以后再说", Palette.BlueBtn, () =>
{
Object.Destroy(box.transform.parent.gameObject);
});
UiFactory.Place(later.GetComponent<RectTransform>(), 0, -310, 220, 56);
}

/// <summary>看广告领奖后的结果提示（大厅广告按钮与 ShopPrompt 共用）。</summary>
public static void ShowAdReward(GameObject parent, string msg)
{
var box = Panels.OpenPanel(parent, "领取金币");
var body = UiFactory.MakeText(box, "Body", msg, 26, Palette.Ink);
UiFactory.Place(body.GetComponent<RectTransform>(), 0, 40, 1000, 260);
var ok = UiFactory.MakeButton(box, "BtnOk", "好的", Palette.GoldBtn, () =>
{
Object.Destroy(box.transform.parent.gameObject);
});
UiFactory.Place(ok.GetComponent<RectTransform>(), 0, -220, 220, 80);
}

private static PaymentChannel DefaultChannel()
{
var available = PaymentProviderFactory.AvailableProviders();
foreach (var p in available)
if (p.Channel!= PaymentChannel.Simulated) return p.Channel;
return PaymentChannel.Simulated;
}

private static void BuildTabs()
{
string[] names = { "豆子", "钻石", "兑换", "购买记录"};
for (int i = 0; i < names.Length; i++)
{
int idx = i;
var b = UiFactory.MakeButton(_box, "Tab_" + i, names[i],
_tab == (Tab)i? Palette.GoldBtn: Palette.BlueBtn,
() => { _tab = (Tab)idx; Rebuild();});
UiFactory.Place(b.GetComponent<RectTransform>(), -450 + i * 230, 280, 200, 70);
}
_balanceText = UiFactory.MakeText(_box, "TxtBalance", "", 28, Palette.Ink);
UiFactory.Place(_balanceText.GetComponent<RectTransform>(), 0, 210, 900, 50);
_statusText = UiFactory.MakeText(_box, "TxtStatus", "虚拟货币，不可提现。", 22, Palette.Ink);
UiFactory.Place(_statusText.GetComponent<RectTransform>(), 0, -300, 1000, 40);
RefreshBalance();
}

private static void RefreshBalance()
{
if (_balanceText!= null && _profile!= null)
_balanceText.text = "豆 " + BeansFormat.Format(_profile.Beans) + " 钻 " + _profile.Diamonds;
}

private static void BuildContent()
{
_content = new GameObject("Content");
_content.transform.SetParent(_box.transform, false);
RebuildContent();
}

private static void Rebuild()
{
// 重建页签颜色 + 内容区。
for (int i = 0; i < 4; i++)
{
var t = _box.transform.Find("Tab_" + i);
if (t == null) continue;
var img = t.GetComponent<Image>();
if (img!= null) img.color = _tab == (Tab)i? Palette.GoldBtn: Palette.BlueBtn;
}
RebuildContent();
}

private static void ClearContent()
{
if (_content == null) return;
foreach (Transform c in _content.transform) Object.Destroy(c.gameObject);
}

private static void RebuildContent()
{
if (_box == null || _content == null) return;
ClearContent();
RefreshBalance();
switch (_tab)
{
case Tab.Beans: BuildProducts(RechargeCatalog.BeanPacks, true); break;
case Tab.Diamonds: BuildProducts(RechargeCatalog.DiamondPacks, true); break;
case Tab.Exchange: BuildExchange(); break;
case Tab.Orders: BuildOrders(); break;
}
}

private static void BuildChannels(int y)
{
var label = UiFactory.MakeText(_content, "LblChannel", "支付方式：", 24, Palette.Ink);
UiFactory.Place(label.GetComponent<RectTransform>(), -480, y, 160, 50);
var providers = PaymentProviderFactory.AvailableProviders();
for (int i = 0; i < providers.Length; i++)
{
var p = providers[i];
var b = UiFactory.MakeButton(_content, "Ch_" + p.Channel, p.DisplayName,
_channel == p.Channel? Palette.GoldBtn: Palette.BlueBtn,
() => { _channel = p.Channel; RebuildContent();});
UiFactory.Place(b.GetComponent<RectTransform>(), -280 + i * 260, y, 240, 60);
}
if (providers.Length == 0)
{
var t = UiFactory.MakeText(_content, "NoChannel", "当前平台暂无可用支付渠道。", 24, Palette.AccentRed);
UiFactory.Place(t.GetComponent<RectTransform>(), 0, y, 600, 50);
}
}

private static void BuildProducts(List<RechargeProduct> packs, bool paid)
{
BuildChannels(150);
for (int i = 0; i < packs.Count; i++)
{
var p = packs[i];
int y = 60 - i * 62;
string badge = "";
if (paid &&!string.IsNullOrEmpty(p.tag) && RechargeCatalog.CanFirstDouble(p.id)) badge = "";
else if (!string.IsNullOrEmpty(p.tag)) badge = "";
var name = UiFactory.MakeText(_content, "P_" + p.id, p.name + badge, 26, Palette.Ink);
UiFactory.Place(name.GetComponent<RectTransform>(), -380, y, 380, 56);
string btnLabel = paid? "购买 " + p.PriceText: p.diamondCost + " 钻兑换";
var buy = UiFactory.MakeButton(_content, "Buy_" + p.id, btnLabel, Palette.GoldBtn, () => OnBuy(p));
UiFactory.Place(buy.GetComponent<RectTransform>(), 380, y, 300, 56);
}
}

private static void BuildExchange()
{
var hint = UiFactory.MakeText(_content, "HintEx", "用钻石兑换豆子（虚拟货币互换，不可提现）。", 24, Palette.Ink);
UiFactory.Place(hint.GetComponent<RectTransform>(), 0, 150, 900, 50);
for (int i = 0; i < RechargeCatalog.ExchangePacks.Count; i++)
{
var p = RechargeCatalog.ExchangePacks[i];
int y = 60 - i * 62;
var name = UiFactory.MakeText(_content, "Ex_" + p.id, p.name, 26, Palette.Ink);
UiFactory.Place(name.GetComponent<RectTransform>(), -380, y, 380, 56);
var buy = UiFactory.MakeButton(_content, "ExBuy_" + p.id, p.diamondCost + " 钻兑换", Palette.GoldBtn, () =>
{
if (GameModeManager.IsOnline)
{
SetStatus("正在兑换…");
RechargeService.ExchangeOnline(p, _profile, (ok, msg) =>
{
SetStatus(msg);
_refresh?.Invoke();
if (_box!= null) RebuildContent();
});
return;
}
string msg;
if (RechargeService.Exchange(p, _profile, out msg))
{
SetStatus(msg);
_refresh?.Invoke();
RebuildContent();
}
else SetStatus(msg + "，请先充值钻石。");
});
UiFactory.Place(buy.GetComponent<RectTransform>(), 380, y, 300, 56);
}
}

private static void BuildOrders()
{
var orders = OrderStore.Load();
if (orders.Count == 0)
{
var t = UiFactory.MakeText(_content, "NoOrders", "暂无购买记录。", 26, Palette.Ink);
UiFactory.Place(t.GetComponent<RectTransform>(), 0, 60, 600, 60);
return;
}
string lines = "";
foreach (var o in orders)
lines += o.time + " " + o.productName + " " + o.channel + " " +
(o.priceCents > 0? "$" + (o.priceCents / 100) + "." + (o.priceCents % 100).ToString("00"): "兑换") +
" " + StatusText(o.status) + "\n";
var body = UiFactory.MakeText(_content, "Orders", lines, 24, Palette.Ink);
UiFactory.Place(body.GetComponent<RectTransform>(), 0, -40, 1080, 460);
}

private static string StatusText(string status)
{
switch (status)
{
case "success": return "已到账";
case "cancelled": return "已取消";
default: return "失败";
}
}

private static void OnBuy(RechargeProduct p)
{
SetStatus("正在调起支付…");
// 确认框挂在原始父节点下（而非充值面板自己的遮罩根节点），
// 避免用户在模拟支付 1.5 秒等待里关掉充值面板时确认框被一起销毁。
RechargeService.Buy(p, _channel, _parent, _profile, (ok, granted, msg) =>
{
SetStatus(msg);
_refresh?.Invoke();
if (_box!= null) RebuildContent();
});
}

private static void SetStatus(string msg)
{
if (_statusText!= null) _statusText.text = msg;
}
}
}
