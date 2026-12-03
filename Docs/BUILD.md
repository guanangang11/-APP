# 构建与上架指南

## 环境
- Unity 2022.3.38f1（LTS），Android 模块 + iOS 模块。
- Android：IL2CPP，Target API 34，Min API 24，ARM64。
- iOS：IL2CPP，Target iOS 13.0+，需 Mac + Xcode（用户 Mac 上 Xcode 已就绪）。

## 出包步骤
1. Unity Hub 打开 `project/`，等导入完成，Console 无红错。
2. Build Settings → 选择 Hall + Table 两个场景 → 平台切 Android/iOS → Build。
3. Android 产出 .aab（上架用）/ .apk（测试用）；iOS 产出 Xcode 工程，用 Xcode 签名后 Archive 上传。

## 上架前检查（见 Docs/STORE_CHECKLIST.md）
- 虚拟豆不可提现、不可兑换现金；无现金赌博内容。
- 隐私政策、用户协议、年龄分级、内购说明齐全。
- 包名、名字、Logo、音乐均为自有，不含原版商标。
- 人机对局需在商店描述中说明为模拟对局（避免误导）。

## 测试计划（用户已确认）
构建完成后通知用户，在 iPhone 与 Android 两台真机上安装测试，Xcode 已就绪。
先跑：启动 → 大厅各按钮 → 开局 → 打缺门 → 碰/杠/胡/过 → 结算 → 商城/任务/邮件 →
设置开关 → 再来一局 / 回大厅。全流程无测试菜单、无调试按钮。
