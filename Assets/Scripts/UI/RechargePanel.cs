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
_box = Panels.OpenPanel(parent, Localization.Get("商城 · 充值"));
BuildTabs();
BuildContent();
}

/// <summary>余额不足引导：豆子不够时弹提示，两个选项并排——
/// 默认左“看广告领 2000万豆”（免费，走 AdManager.WatchAd 统一入口），右“充值钻石”（进充值面板，钻石可兑换豆子）。
/// 分控引导侧重（FenKong 第三段查询，只调顺序与样式，不改价格/奖励、不新增弹窗）：
/// ShouldSuggestAd 为真时广告按钮保持排前且金色、充值按钮降为蓝色；
/// ShouldSuggestRecharge 为真时充值按钮换到排前且金色、广告按钮降为蓝色
/// （充值线比广告线严，为真时广告线必然同真，以更严的充值线为准）；
/// 两者都假（含拿不到豆子基线）时保持默认布局：两按钮同为金色、广告在左。
/// TableUI（结算后）、HallUI（豆子旁的 + 号）调用。</summary>
public static void ShopPrompt(GameObject parent, ProfileStore profile, System.Action refresh, string reason)
{
var box = Panels.OpenPanel(parent, Localization.Get("豆子不足"));
var body = UiFactory.MakeText(box, "Body", reason + Localization.Get("\n当前豆子：") + BeansFormat.Format(profile.Beans) + Localization.Get("，领金币或充值后可继续游戏。\n虚拟货币，不可提现。"), 26, Palette.Ink);
UiFactory.Place(body.GetComponent<RectTransform>(), 0, 60, 1000, 260);
bool suggestAd, suggestRecharge;
bool hasGuidance = TryFenKongGuidance(profile, out suggestAd, out suggestRecharge);
bool rechargeFirst = hasGuidance && suggestRecharge;
bool adFirst = hasGuidance && suggestAd && !suggestRecharge;
float adX = rechargeFirst ? 260 : -260;
float rechargeX = rechargeFirst ? -260 : 260;
Color adColor = rechargeFirst ? Palette.BlueBtn : Palette.GoldBtn;
Color rechargeColor = adFirst ? Palette.BlueBtn : Palette.GoldBtn;
int remain = AdManager.RemainingToday();
string adLabel = remain > 0 ? Localization.Get("看广告领 ") + BeansFormat.Format(AdManager.RewardBeans) + Localization.Get(" 豆（剩 ") + remain + Localization.Get(" 次）") : Localization.Get("今日广告已领完");
var ad = UiFactory.MakeButton(box, "BtnWatchAd", adLabel, adColor, () =>
{
AdManager.WatchAd(parent, profile, outcome =>
{
string msg = outcome != null ? outcome.message : "";
if (outcome != null && outcome.IsSuccess)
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
UiFactory.Place(ad.GetComponent<RectTransform>(), adX, -220, 440, 80);
var go = UiFactory.MakeButton(box, "BtnGoRecharge", Localization.Get("充值钻石"), rechargeColor, () =>
{
Object.Destroy(box.transform.parent.gameObject);
Show(parent, profile, refresh);
});
UiFactory.Place(go.GetComponent<RectTransform>(), rechargeX, -220, 440, 80);
var later = UiFactory.MakeButton(box, "BtnLater", Localization.Get("以后再说"), Palette.BlueBtn, () =>
{
Object.Destroy(box.transform.parent.gameObject);
});
UiFactory.Place(later.GetComponent<RectTransform>(), 0, -310, 220, 56);
}

/// <summary>分控引导查询（只读）：ShopPrompt 没有现成的 FenKong 实例可拿
/// （本地模式的实例在 GameManager 里，联网模式客户端根本没有 FenKong），
/// 这里现建一个临时实例、用 ProfileStore 持久化计数恢复局数/连败
/// （LoadFenKong 读 cy_fk_games / cy_fk_wins / cy_fk_losses），
/// 再拿豆子数与基线调带参版 ShouldSuggestAd / ShouldSuggestRecharge。
/// 基线只读原始键 cy_beans_baseline（ProfileStore.BeansBaselineKey）：
/// 不走 BeansBaseline 属性——它缺失时会自动以当前豆子初始化并落盘，
/// 联网模式下不应由 UI 顺手造基线。拿不到基线（键缺失/解析失败/≤0）
/// 返回 false，两个建议都为假，ShopPrompt 保持默认布局。</summary>
private static bool TryFenKongGuidance(ProfileStore profile, out bool suggestAd, out bool suggestRecharge)
{
suggestAd = false;
suggestRecharge = false;
if (profile == null) return false;
long baseline;
if (!TryReadBeansBaseline(out baseline)) return false;
var fk = new Mahjong.FenKong();
profile.LoadFenKong(fk);
suggestAd = fk.ShouldSuggestAd(profile.Beans, baseline);
suggestRecharge = fk.ShouldSuggestRecharge(profile.Beans, baseline);
return suggestAd || suggestRecharge;
}

/// <summary>只读原始豆子基线键（cy_beans_baseline），不触发任何初始化/落盘。
/// 存储格式与 ProfileStore.GetLong 一致：优先字符串存的 long，
/// 其次旧版 int 键。读到正数才算拿到基线。</summary>
private static bool TryReadBeansBaseline(out long baseline)
{
baseline = 0;
string s = PlayerPrefs.GetString(ProfileStore.BeansBaselineKey, "");
long v;
if (!string.IsNullOrEmpty(s) && long.TryParse(s, out v) && v > 0)
{
baseline = v;
return true;
}
int old = PlayerPrefs.GetInt(ProfileStore.BeansBaselineKey, -1);
if (old > 0)
{
baseline = old;
return true;
}
return false;
}

/// <summary>看广告领奖后的结果提示（大厅广告按钮与 ShopPrompt 共用）。</summary>
public static void ShowAdReward(GameObject parent, string msg)
{
var box = Panels.OpenPanel(parent, Localization.Get("领取金币"));
var body = UiFactory.MakeText(box, "Body", Localization.Get(msg), 26, Palette.Ink);
UiFactory.Place(body.GetComponent<RectTransform>(), 0, 40, 1000, 260);
var ok = UiFactory.MakeButton(box, "BtnOk", Localization.Get("好的"), Palette.GoldBtn, () =>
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
string[] names = { Localization.Get("豆子"), Localization.Get("钻石"), Localization.Get("兑换"), Localization.Get("购买记录") };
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
_statusText = UiFactory.MakeText(_box, "TxtStatus", Localization.Get("虚拟货币，不可提现。"), 22, Palette.Ink);
UiFactory.Place(_statusText.GetComponent<RectTransform>(), 0, -300, 1000, 40);
RefreshBalance();
}

private static void RefreshBalance()
{
if (_balanceText!= null && _profile!= null)
_balanceText.text = Localization.Get("豆 ") + BeansFormat.Format(_profile.Beans) + Localization.Get(" 钻 ") + _profile.Diamonds;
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
var label = UiFactory.MakeText(_content, "LblChannel", Localization.Get("支付方式："), 24, Palette.Ink);
UiFactory.Place(label.GetComponent<RectTransform>(), -480, y, 160, 50);
var providers = PaymentProviderFactory.AvailableProviders();
for (int i = 0; i < providers.Length; i++)
{
var p = providers[i];
var b = UiFactory.MakeButton(_content, "Ch_" + p.Channel, Localization.Get(p.DisplayName),
_channel == p.Channel? Palette.GoldBtn: Palette.BlueBtn,
() => { _channel = p.Channel; RebuildContent();});
UiFactory.Place(b.GetComponent<RectTransform>(), -280 + i * 260, y, 240, 60);
}
if (providers.Length == 0)
{
var t = UiFactory.MakeText(_content, "NoChannel", Localization.Get("当前平台暂无可用支付渠道。"), 24, Palette.AccentRed);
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
var name = UiFactory.MakeText(_content, "P_" + p.id, Localization.Get(p.name) + badge, 26, Palette.Ink);
UiFactory.Place(name.GetComponent<RectTransform>(), -380, y, 380, 56);
string btnLabel = paid? Localization.Get("购买 ") + p.PriceText: p.diamondCost + Localization.Get(" 钻兑换");
var buy = UiFactory.MakeButton(_content, "Buy_" + p.id, btnLabel, Palette.GoldBtn, () => OnBuy(p));
UiFactory.Place(buy.GetComponent<RectTransform>(), 380, y, 300, 56);
}
}

private static void BuildExchange()
{
var hint = UiFactory.MakeText(_content, "HintEx", Localization.Get("用钻石兑换豆子（虚拟货币互换，不可提现）。"), 24, Palette.Ink);
UiFactory.Place(hint.GetComponent<RectTransform>(), 0, 150, 900, 50);
for (int i = 0; i < RechargeCatalog.ExchangePacks.Count; i++)
{
var p = RechargeCatalog.ExchangePacks[i];
int y = 60 - i * 62;
var name = UiFactory.MakeText(_content, "Ex_" + p.id, Localization.Get(p.name), 26, Palette.Ink);
UiFactory.Place(name.GetComponent<RectTransform>(), -380, y, 380, 56);
var buy = UiFactory.MakeButton(_content, "ExBuy_" + p.id, p.diamondCost + Localization.Get(" 钻兑换"), Palette.GoldBtn, () =>
{
if (GameModeManager.IsOnline)
{
SetStatus(Localization.Get("正在兑换…"));
RechargeService.ExchangeOnline(p, _profile, (ok, msg) =>
{
SetStatus(LocalizedStatus(msg, "兑换失败，请稍后重试。"));
_refresh?.Invoke();
if (_box!= null) RebuildContent();
});
return;
}
string exMsg;
if (RechargeService.Exchange(p, _profile, out exMsg))
{
SetStatus(Localization.Get(exMsg));
_refresh?.Invoke();
RebuildContent();
}
else SetStatus(Localization.Get(exMsg) + Localization.Get("，请先充值钻石。"));
});
UiFactory.Place(buy.GetComponent<RectTransform>(), 380, y, 300, 56);
}
}

private static void BuildOrders()
{
var orders = OrderStore.Load();
if (orders.Count == 0)
{
var t = UiFactory.MakeText(_content, "NoOrders", Localization.Get("暂无购买记录。"), 26, Palette.Ink);
UiFactory.Place(t.GetComponent<RectTransform>(), 0, 60, 600, 60);
return;
}
string lines = "";
foreach (var o in orders)
lines += o.time + " " + Localization.Get(o.productName) + " " + Localization.Get(o.channel) + " " +
(o.priceCents > 0? "$" + (o.priceCents / 100) + "." + (o.priceCents % 100).ToString("00"): Localization.Get("兑换")) +
" " + StatusText(o.status) + "\n";
var body = UiFactory.MakeText(_content, "Orders", lines, 24, Palette.Ink);
UiFactory.Place(body.GetComponent<RectTransform>(), 0, -40, 1080, 460);
}

private static string StatusText(string status)
{
switch (status)
{
case "success": return Localization.Get("已到账");
case "cancelled": return Localization.Get("已取消");
default: return Localization.Get("失败");
}
}

private static void OnBuy(RechargeProduct p)
{
SetStatus(Localization.Get("正在调起支付…"));
// 确认框挂在原始父节点下（而非充值面板自己的遮罩根节点），
// 避免用户在模拟支付 1.5 秒等待里关掉充值面板时确认框被一起销毁。
RechargeService.Buy(p, _channel, _parent, _profile, (ok, granted, msg) =>
{
SetStatus(LocalizedStatus(msg, "支付出错，请稍后重试。"));
_refresh?.Invoke();
if (_box!= null) RebuildContent();
});
}

/// <summary>状态文本净化：服务器 / 支付提供商回传的 msg 带动态内容
/// （如真实支付的 [UP_*] 错误码 + 中文说明、服务器中文原文），往往不是
/// 词条键，Localization.Get 查不到就原样返回，英文模式会把中文原文
/// 直出上屏。这里先按词条查；英文模式下若结果与原文相同（没命中词条）
/// 且原文含中文字符，则把原文记进日志、上屏改用兜底词条。
/// 只在英文模式净化：中文模式下命中词条时 Get 也返回中文原文，
/// 且已由本地拼好的成功文案（如“支付成功，已到账 … 豆”）同样查不到
/// 整句词条，无条件净化会把它们误换成兜底文案；中文模式显示中文
/// 原文本就是正确语言，不需要兜底。</summary>
private static string LocalizedStatus(string msg, string fallbackKey)
{
if (string.IsNullOrEmpty(msg)) return Localization.Get(fallbackKey);
string localized = Localization.Get(msg);
if (Localization.IsEnglish && localized == msg && ContainsChinese(msg))
{
Debug.Log("[RechargePanel] 状态原文未命中词条，改用兜底文案，原文：" + msg);
return Localization.Get(fallbackKey);
}
return localized;
}

/// <summary>是否含中文字符（CJK 统一表意文字基本区 U+4E00–U+9FFF）。</summary>
private static bool ContainsChinese(string s)
{
if (string.IsNullOrEmpty(s)) return false;
foreach (char c in s)
if (c >= '\u4e00' && c <= '\u9fff') return true;
return false;
}

private static void SetStatus(string msg)
{
if (_statusText!= null) _statusText.text = msg;
}
}
}
