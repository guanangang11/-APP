# 川悦麻将 (ChuanYue Mahjong) — Unity 2022.3.38f1 工程

直接可上架的正式版工程骨架（第一阶段）。自有品牌、自有代码、自有美术；
不复制原版代码、美术、音乐、名字、商标。

## 打开方式（必须在装有 Unity 的机器上）
1. 安装 Unity Hub + Unity 2022.3 LTS（2022.3.38f1），勾选 Android Build Support
   （含 IL2CPP + Android NDK）和 iOS Build Support（iOS 构建需在 Mac + Xcode 上进行）。
2. 用 Unity Hub 打开本目录 `project/`（不要直接双击场景文件）。
3. 首次打开 Unity 会自动生成 Library/ 并导入；确认 Console 无编译错误。
4. File → Build Settings：切到 Android（IL2CPP, ARM64）或 iOS，Scenes 里勾选
   `Assets/Scenes/Hall.unity`（0）和 `Assets/Scenes/Table.unity`（1）。
5. Player Settings 已预设：包名 `com.chuanyue.mahjong`，横屏，底分 200。

## 已做好的内容
- 血战到底：打缺门、刮风下雨计番、胡牌后继续战至三家胡或牌墙摸完。
- 人机：每局 1 名真人 + 3 名模拟真人人机（川妹子 / 老茶客 / 幺鸡哥），带思考延时与表情。
- 分控：见 `Docs/FENKONG.md`，新手温和开局、连败缓和、连胜收紧，均有上限，虚拟豆专用。
- 大厅 + 牌桌：横屏，亮蓝天 + 金银杏 + 浅色大理石大厅，青绿绒面 3D 实木牌桌。
  主播板块已按要求去掉。所有按钮都有真实功能，无摆设按钮，无测试/调试功能。
- 3D 与动画：大厅 3D 女角色（待机呼吸/眨眼）、3D 牌桌、发牌动画、胡牌光柱、按钮光晕。

## 本机状态（诚实说明）
本工程是在一台无 Unity 编辑器的 Linux 云 VM 上搭建的，未在本机实际编译、
未产出 .apk / .ipa。Unity 编辑器体积大、本机内存不足（约 466MB 可用），
装不下也跑不动。下一步必须在装有 Unity 2022.3 的 Mac/PC 上打开并构建出包，
再按测试计划在 iPhone + Android 真机上安装测试（两台手机与 Xcode 均已就绪）。

## 概念图
`Docs/ConceptArt/` 里是 v4 精修效果图，仅供美术参考，不参与构建。
