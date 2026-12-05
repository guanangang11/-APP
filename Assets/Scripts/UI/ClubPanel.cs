using UnityEngine;
using UnityEngine.UI;

namespace ChuanYue.App
{
/// <summary>俱乐部面板：列表（3 个内置 NPC 俱乐部 + 玩家已加入的）
/// 与详情（公告 / 成员数 / 贡献）两个视图，创建 / 加入 / 退出 /
/// 改公告全部走 ClubStore 的本地 API 并即时存档。构建模式与
/// Panels.OpenPanel 一致：OpenPanel 拿到 box 后往里摆控件，视图
/// 切换靠销毁旧 root 重开（同 Panels.ShowSettings 的 reopen 写法）。
/// 背景用 ClubArt.Background 换掉默认面板底，徽记用 ClubArt.Emblem，
/// 本人角色框用 ClubArt.MemberFrame。入口：HallUI 调
/// ClubPanel.Show()（自建画布）或 ClubPanel.Show(parent)。</summary>
public static class ClubPanel
{
private static readonly ClubStore Store = new ClubStore();

private static Canvas HostCanvas; // Show() 无参版自建的画布
private static GameObject ParentGo; // 当前面板挂载的父物体
private static GameObject Root; // 当前面板 root（box 的父物体）
private static bool LeaveArm; // 退出按钮二次确认已武装

/// <summary>无参入口：自建一个全屏画布宿主再打开面板，
/// 面板关闭时宿主一并销毁。</summary>
public static void Show()
{
if (HostCanvas == null)
{
var host = new GameObject("ClubPanelHost");
HostCanvas = UiFactory.MakeCanvas(host, "ClubCanvas");
}
Show(HostCanvas.gameObject);
}

/// <summary>带父物体的入口（HallUI 有现成画布时用这个）。</summary>
public static void Show(GameObject parent)
{
if (parent == null) { Show(); return;}
ParentGo = parent;
BuildList();
}

// ---------- 视图构建 ----------

private static void Rebuild(System.Action<GameObject> build)
{
if (Root!= null) Object.Destroy(Root);
var box = Panels.OpenPanel(ParentGo, Localization.Get("俱乐部"), OnClosed);
Root = box.transform.parent.gameObject;
build(box);
}

private static void OnClosed()
{
Root = null;
LeaveArm = false;
if (HostCanvas!= null && ParentGo == HostCanvas.gameObject)
{
Object.Destroy(HostCanvas.transform.parent.gameObject);
HostCanvas = null;
}
}

/// <summary>从外部导航进详情（查看 / 进入 / 加入 / 创建成功）走
/// 这个入口：先复位退出二次确认，再构建详情。</summary>
private static void ShowDetail(ClubData club, bool isMine)
{
LeaveArm = false;
BuildDetail(club, isMine);
}

private static void BuildList()
{
LeaveArm = false;
Rebuild(box =>
{
ApplyClubBg(box, 0);
float y = 218f;
if (Store.HasClub)
{
var mine = Store.MyClub;
AddEmblem(box, ClubArt.Emblem(EmblemIndexFor(mine)), -505, y, 64);
MakeLabel(box, "TxtMine", Localization.Get("我的俱乐部：") + Localization.Get(mine.name) +
" Lv" + mine.level + Localization.Get(" · 成员 ") + Store.MemberCount + "/" + ClubStore.MaxMembers,
27, -80, y, 720, 44);
var enter = UiFactory.MakeButton(box, "BtnEnterMine", Localization.Get("进入"), Palette.GoldBtn, () => {
SfxManager.PlayUiTap();
ShowDetail(Store.MyClub, true);
});
UiFactory.Place(enter.GetComponent<RectTransform>(), 455, y, 150, 60);
y -= 92f;
}
var samples = ClubStore.SampleClubs();
for (int i = 0; i < samples.Count; i++)
{
var club = samples[i];
int idx = i;
float rowY = y;
AddEmblem(box, ClubArt.Emblem(idx), -505, rowY, 64);
bool joinedThis = Store.HasClub && Store.MyClub.id == club.id;
string info = Localization.Get(club.name) + " Lv" + club.level +
Localization.Get(" · 会长 ") + Localization.GetName(club.ownerName) +
Localization.Get(" · 成员 ") + club.members.Count + "/" + ClubStore.MaxMembers;
MakeLabel(box, "TxtClub_" + idx, info, 27, -80, rowY, 720, 44);
var view = UiFactory.MakeButton(box, "BtnView_" + idx, Localization.Get("查看"), Palette.BlueBtn, () => {
SfxManager.PlayUiTap();
ShowDetail(club, false);
});
UiFactory.Place(view.GetComponent<RectTransform>(), 330, rowY, 120, 60);
if (joinedThis)
{
MakeLabel(box, "TxtJoined_" + idx, Localization.Get("已加入"), 26, 478, rowY, 110, 44);
}
else if (!Store.HasClub)
{
var join = UiFactory.MakeButton(box, "BtnJoin_" + idx, Localization.Get("加入"), Palette.GoldBtn, () => {
JoinSample(club);
});
UiFactory.Place(join.GetComponent<RectTransform>(), 478, rowY, 120, 60);
}
y -= 92f;
}
if (!Store.HasClub)
{
var input = MakeInput(box, "InputClubName", "", Localization.Get("请输入俱乐部名称"));
UiFactory.Place(input.GetComponent<RectTransform>(), -215, -272, 520, 64);
var create = UiFactory.MakeButton(box, "BtnCreate", Localization.Get("创建俱乐部"), Palette.GoldBtn, () => {
CreateFrom(input);
});
UiFactory.Place(create.GetComponent<RectTransform>(), 330, -272, 240, 64);
}
else
{
MakeLabel(box, "TxtHasClubHint", Localization.Get("已加入俱乐部，退出后才能创建或加入新的俱乐部。"),
24, 0, -272, 1000, 40);
}
});
}

private static void BuildDetail(ClubData club, bool isMine)
{
Rebuild(box =>
{
ApplyClubBg(box, BgIndexFor(club));
AddEmblem(box, ClubArt.Emblem(EmblemIndexFor(club)), -490, 195, 110);
MakeLabel(box, "TxtClubName", Localization.Get(club.name) + " Lv" + club.level, 34, -120, 218, 640, 48);
string info = Localization.Get("会长 ") + Localization.GetName(club.ownerName) +
Localization.Get(" · 成员 ") + club.members.Count + "/" + ClubStore.MaxMembers;
if (isMine && Store.Self!= null)
info += Localization.Get(" · 我的贡献 ") + Store.Self.contribution;
MakeLabel(box, "TxtClubInfo", info, 26, -120, 168, 640, 40);
if (isMine && Store.Self!= null)
{
var frame = ClubArt.MemberFrame(3 - (int)Store.SelfRole);
if (frame!= null)
{
var fgo = new GameObject("ImgMyFrame");
fgo.transform.SetParent(box.transform, false);
var fimg = fgo.AddComponent<Image>();
fimg.sprite = frame;
fimg.color = Color.white;
UiFactory.Place(fimg.GetComponent<RectTransform>(), 385, 190, 84, 84);
}
MakeLabel(box, "TxtMyRole", RoleName(Store.Self.role), 22, 385, 138, 120, 32);
}
MakeLabel(box, "TxtNoticeCap", Localization.Get("公告"), 26, -505, 108, 120, 36);
var notice = MakeLabel(box, "TxtNotice", Localization.Get(club.notice?? ""), 25, 30, 100, 980, 64);
notice.alignment = TextAnchor.MiddleLeft;
string lines = "";
int shown = 0;
foreach (var m in club.members)
{
if (shown >= 8) break;
lines += "" + Localization.GetName(m.name) +
Localization.Get(" · 贡献 ") + m.contribution +
(m.isSelf? Localization.Get("（我）"): "") + "\n";
shown++;
}
if (club.members.Count > shown)
lines += Localization.Get("……共 ") + club.members.Count + Localization.Get(" 名成员");
var members = MakeLabel(box, "TxtMembers", lines, 24, 0, -55, 1040, 240);
members.alignment = TextAnchor.UpperCenter;
if (isMine && Store.SelfRole >= ClubRole.Admin)
{
var input = MakeInput(box, "InputNotice", club.notice?? "", Localization.Get("请输入新公告"));
UiFactory.Place(input.GetComponent<RectTransform>(), -215, -218, 520, 56);
var save = UiFactory.MakeButton(box, "BtnSaveNotice", Localization.Get("保存公告"), Palette.BlueBtn, () => {
if (Store.SetNotice(input.text)) SfxManager.PlaySuccess();
else SfxManager.PlayError();
ShowDetail(Store.MyClub, true);
});
UiFactory.Place(save.GetComponent<RectTransform>(), 330, -218, 240, 56);
}
var back = UiFactory.MakeButton(box, "BtnBack", Localization.Get("返回"), Palette.BlueBtn, () => {
SfxManager.PlayUiFlip();
BuildList();
});
UiFactory.Place(back.GetComponent<RectTransform>(), -360, -292, 200, 62);
if (!isMine &&!Store.HasClub)
{
var join = UiFactory.MakeButton(box, "BtnJoinDetail", Localization.Get("加入俱乐部"), Palette.GoldBtn, () => {
JoinSample(club);
});
UiFactory.Place(join.GetComponent<RectTransform>(), 360, -292, 240, 62);
}
if (!isMine && Store.HasClub && Store.MyClub.id!= club.id)
{
MakeLabel(box, "TxtDetailHint", Localization.Get("已加入其他俱乐部，先退出才能加入新的俱乐部。"),
24, 300, -292, 560, 40);
}
if (isMine)
{
var leave = UiFactory.MakeButton(box, "BtnLeave",
LeaveArm? Localization.Get("确认退出？"): Localization.Get("退出俱乐部"),
Palette.AccentRed, () => {
if (!LeaveArm)
{
LeaveArm = true;
SfxManager.PlayUiTap();
BuildDetail(Store.MyClub, true); // 直调 BuildDetail 保留武装状态，按钮重建后显示「确认退出？」
return;
}
LeaveArm = false;
if (Store.LeaveClub())
{
SfxManager.PlaySuccess();
BuildList();
}
else
{
SfxManager.PlayError();
BuildDetail(Store.MyClub, true);
}
});
UiFactory.Place(leave.GetComponent<RectTransform>(), 360, -292, 240, 62);
}
});
}

// ---------- 动作 ----------

private static void JoinSample(ClubData club)
{
if (Store.JoinSampleClub(club.id, PlayerName()))
{
SfxManager.PlaySuccess();
ShowDetail(Store.MyClub, true);
}
else
{
SfxManager.PlayError();
}
}

private static void CreateFrom(InputField input)
{
string name = input!= null? input.text.Trim(): "";
if (name.Length == 0) name = Localization.GetName(PlayerName()) + Localization.Get("的俱乐部");
if (Store.CreateClub(name, PlayerName()))
{
SfxManager.PlaySuccess();
ShowDetail(Store.MyClub, true);
}
else
{
SfxManager.PlayError();
}
}

// ---------- 小工具 ----------

private static string PlayerName()
{
return new ProfileStore().PlayerName;
}

private static string RoleName(int role)
{
switch ((ClubRole)role)
{
case ClubRole.Owner: return Localization.Get("会长");
case ClubRole.Admin: return Localization.Get("管理");
case ClubRole.Member: return Localization.Get("成员");
default: return Localization.Get("嘉宾");
}
}

/// <summary>把面板 box 的底图换成俱乐部背景（ClubArt.Background）：
/// 0 大厅（列表）/ 1 私人房（自建）/ 2 茶室 / 3 庭院 / 4 夜景。
/// 取不到图时保留 OpenPanel 的默认面板底，不崩。</summary>
private static void ApplyClubBg(GameObject box, int index)
{
var bg = ClubArt.Background(index);
if (bg == null) return;
var img = box.GetComponent<Image>();
if (img == null) return;
img.sprite = bg;
img.type = Image.Type.Sliced;
img.color = Color.white;
}

private static void AddEmblem(GameObject box, Sprite sprite, float x, float y, float size)
{
if (sprite == null) return;
var go = new GameObject("ImgEmblem");
go.transform.SetParent(box.transform, false);
var img = go.AddComponent<Image>();
img.sprite = sprite;
img.color = Color.white;
UiFactory.Place(img.GetComponent<RectTransform>(), x, y, size, size);
}

private static Text MakeLabel(GameObject parent, string name, string content, int size,
float x, float y, float w, float h)
{
var t = UiFactory.MakeText(parent, name, content, size, Palette.Ink);
UiFactory.Place(t.GetComponent<RectTransform>(), x, y, w, h);
return t;
}

/// <summary>代码构建的输入框（UiFactory 没有现成的）：白底 Image +
/// InputField + 占位文本 + 正文文本，仿 Panels 的代码建 UI 风格。</summary>
private static InputField MakeInput(GameObject parent, string name, string text, string placeholder)
{
var go = new GameObject(name);
go.transform.SetParent(parent.transform, false);
var img = go.AddComponent<Image>();
img.color = Color.white;
var input = go.AddComponent<InputField>();
input.targetGraphic = img;
if (!string.IsNullOrEmpty(placeholder))
{
var ph = UiFactory.MakeText(go, "Placeholder", placeholder, 25, new Color(0.55f, 0.55f, 0.55f));
var prt = ph.GetComponent<RectTransform>();
prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one;
prt.offsetMin = new Vector2(16, 0); prt.offsetMax = new Vector2(-16, 0);
ph.alignment = TextAnchor.MiddleLeft;
input.placeholder = ph;
}
var txt = UiFactory.MakeText(go, "Text", text?? "", 25, Palette.Ink);
var trt = txt.GetComponent<RectTransform>();
trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
trt.offsetMin = new Vector2(16, 0); trt.offsetMax = new Vector2(-16, 0);
txt.alignment = TextAnchor.MiddleLeft;
input.textComponent = txt;
input.text = text?? "";
return input;
}

/// <summary>俱乐部对应的徽记序号：NPC 三家按列表顺序 0/1/2，
/// 自建俱乐部用 0（金徽）。</summary>
private static int EmblemIndexFor(ClubData club)
{
if (club == null) return 0;
var samples = ClubStore.SampleClubs();
for (int i = 0; i < samples.Count; i++)
if (samples[i].id == club.id) return i;
return 0;
}

/// <summary>俱乐部对应的背景序号：茶社 2 茶室 / 熊猫馆 3 庭院 /
/// 夜猫子 4 夜景 / 自建 1 私人房。</summary>
private static int BgIndexFor(ClubData club)
{
if (club == null) return 1;
if (club.id == "npc_tea") return 2;
if (club.id == "npc_panda") return 3;
if (club.id == "npc_night") return 4;
return 1;
}
}
}
