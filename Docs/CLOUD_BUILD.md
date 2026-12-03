# 云上自动编译验证说明 (CLOUD_BUILD.md)

> 目标: 用户不用在 Mac 上手工一步一步验证, 代码推到 GitHub 就自动在云上
> 用 Unity 2022.3.38f1 编译一次, 能不能编过、编出什么, 在 Actions 里直接看。
>
> **诚实状态 (2026-12-03): 工作流已搭好, 本地静态检查已做完, 但还没有真正跑过一次构建。**
> 第一次构建需要下面“需要用户提供什么”里的东西齐了才能触发, 在那之前
> 不能说“编译通过”。本机没有 Unity 编辑器, 也跑不了 Unity 编译。

## 1. 已搭好的东西

| 文件 | 说明 |
|---|---|
| `.github/workflows/unity-build.yml` | 主工作流: Android APK 自动构建 (push/PR 到 main、手动触发); iOS Xcode 工程只手动触发 |
| `.github/workflows/activate.yml` | 一次性: 申请 Unity 手动激活文件 `.alf`, 用来换 `.ulf` 许可 |
| `.gitignore` | 只提交工程源码, 不提交 `Library/`、`Temp/`、构建产物 |
| `ProjectSettings/EditorBuildSettings.asset` | **本次新补的**: 把 `Hall.unity` (0) 和 `Table.unity` (1) 注册进 Build Settings。之前缺这个文件, 云构建会打出没有场景的包 |
| `../build_project.py` (已补) | 生成器已同步: 以后重新跑 `build_project.py` 也会生成 `EditorBuildSettings.asset`, 不会丢 |

构建配置: Unity **2022.3.38f1**, IL2CPP, Android (MinSdk 24 / TargetSdk 34 /
ARM64 / versionCode 1) + iOS (目标 iOS 13.0+), 横屏, 包名 `com.chuanyue.mahjong`,
版本 1.0.0, 品牌川悦麻将。首次 Android 构建产物是**未签名调试 APK**
(`build/Android/ChuanYueMahjong.apk`), 保留 14 天, 只用来验证“能编过、
能装上、能启动”, 不是上架用的包。

## 2. 需要用户提供什么

目前还没有 GitHub 仓库, 也没有 Unity 许可, 这两样缺一不可, 都需要用户给:

### (1) 一个 GitHub 仓库地址
- 在 GitHub 上新建一个**空仓库** (建议私有, 名字如 `chuanyue-mahjong`), 不要勾选
  README/.gitignore/license (避免和本地文件冲突)。
- 把新建好的仓库地址 (形如 `https://github.com/<用户名>/chuanyue-mahjong.git`)
  发给 Muse, 由 Muse 把工程推上去。用户自己推也可以, 见第 3 节。
- 注意: 本机没有配 GitHub 账号, Muse 不能凭空建仓库, 必须先有这个地址。

### (2) Unity 账号 + 三个 Secrets (缺一不可, 不要把密钥写进代码里)
在仓库 `Settings -> Secrets and variables -> Actions -> New repository secret`
里加下面三个, 名字必须一字不差:

| Secret 名 | 内容 | 怎么拿到 |
|---|---|---|
| `UNITY_LICENSE` | 整个 `.ulf` 文件的内容 (Unity 许可文件全文) | 见下面“换 .ulf 的 5 步” |
| `UNITY_EMAIL` | Unity 账号邮箱 | 用户自己的 Unity 账号 |
| `UNITY_PASSWORD` | Unity 账号密码 | 用户自己的 Unity 账号 |

换 `.ulf` 的 5 步 (只做一次):
1. 工程推到 GitHub 后, 在仓库 `Actions -> Request Unity activation file -> Run workflow`,
   跑 `activate.yml`, 下载产物里的 `.alf` 文件。
2. 打开 https://license.unity3d.com/manual , 用 Unity 账号登录, 上传 `.alf`。
3. 下载得到的 `.ulf` 文件。
4. 把 `.ulf` **全文** (用记事本打开全选复制) 存进 secret `UNITY_LICENSE`。
5. 再加 `UNITY_EMAIL` 和 `UNITY_PASSWORD` 两个 secret。

注意事项:
- 用 **Unity Personal 免费许可**就可以, 不用买 Plus/Pro。
- 账号如果开了两步验证, 密码登录激活可能失败, 建议用没有两步验证的专用
  Unity 账号; 如果是 Plus/Pro 许可, 改用 `UNITY_SERIAL` + 邮箱密码, 不用 `.ulf`。
- 三个 secret 只存在 GitHub 仓库里, 不进代码, 不要发在聊天里, 不要贴给别人。

### (3) 暂时不需要的东西 (第一次验证不用准备)
- Android 签名 keystore (`ANDROID_KEYSTORE_BASE64` 等 4 个 secret): 只有出上架用
  AAB 时才需要, 第一次 APK 验证不需要。
- Apple 开发者证书: iOS 在云上只出**未签名 Xcode 工程**, 签名和上传回用户
  Mac 上用 Xcode 做 (Xcode 已就绪)。
- 不需要用户在 Mac 上装 Unity、不用手工一步一步跟着跑。

## 3. 怎么推送到 GitHub、怎么触发构建

```bash
# 在装有 git 的电脑上 (或由 Muse 操作), 以 project/ 为仓库根:
cd project/
git init
git add .
git commit -m "chore: first commit, Unity 2022.3.38f1 project + cloud build"
git branch -M main
git remote add origin https://github.com/<用户名>/chuanyue-mahjong.git
git push -u origin main
```

- 推到 `main` 就自动触发 Android 构建; 也可以在仓库 `Actions -> Unity Build ->
  Run workflow` 手动触发。
- iOS 构建只在手动触发时跑 (Actions 里选 `Unity Build` -> Run workflow,
  会同时跑 Android + iOS 两个任务)。
- 看结果: 仓库 `Actions` 页点进某次运行, 绿色 √ 是编过了, 红色 × 点进
  `Build Android APK` 那一步看日志, 产物在页面底部的 Artifacts 里下载。

## 4. 本地静态检查结果 (2026-12-03, 已做完的)

| 检查项 | 结果 |
|---|---|
| 11 个 C# 文件括号/圆括号/方括号平衡 | 全部通过 (差值均为 0) |
| `TODO` / `FIXME` / `Debug.Log` | 无 |
| 已废弃 API (`WWW`、`Application.LoadLevel` 等) | 无 |
| `Random` 二义性 (`System.Random` vs `UnityEngine.Random`) | 无, 逐文件核对过: BotAI/FenKong/Tile 只用 `System`, Panels/World 只用 `UnityEngine`, GameManager 用全限定 `System.Random` |
| 跨命名空间引用 | 通过, 只有两处 `using ChuanYue.Mahjong;`, 声明都在 |
| `.meta` 文件 GUID | 14 个文件, 无重复 |
| `Packages/manifest.json` | 只有 `com.unity.ide.visualstudio 2.0.22`, 无缺失的第三方包; UGUI 是 Unity 内置模块, 不用额外包 |
| `ProjectSettings` | 包名 `com.chuanyue.mahjong` (Android/iOS 一致)、版本 1.0.0、versionCode 1、MinSdk 24、TargetSdk 34、IL2CPP (Android/iOS 均为 1)、横屏、iOS 目标 13.0, 均与 BUILD.md 一致 |
| `EditorBuildSettings.asset` | **之前缺失, 本次已补上** (Hall 0 + Table 1, GUID 与 .meta 一致, 生成器已同步, 临时目录重跑生成器比对过, 字节一致) |
| 两个工作流 YAML 语法 | 解析通过, 任务与触发条件正确 |
| 真正的 C# 编译 | **没法在本机做**: 本机无 dotnet/mono、无 Unity 编辑器, 只能等云构建跑 |

## 5. 可能导致编译失败的风险点 (按可能性排序)

1. **许可问题 (最常见)**: `UNITY_LICENSE` 内容不对、过期、或账号密码错,
   报错多为 `Failed to activate license` / `License is not valid`。
   对照: 重新跑 `activate.yml` 换一份新的 `.ulf`, 检查 secret 名一字不差。
2. **首次构建超时 / 磁盘满**: Android IL2CPP 首次导入 + 编译约 30-60 分钟,
   工作流里已加清磁盘步骤和 `Library/` 缓存, 第二次会快很多。
   若报 `No space left`, 先清缓存 (Actions -> Caches 里删掉旧的) 再跑。
3. **Unity 版本漂移**: 工作流固定 `2022.3.38f1`, 与 `ProjectVersion.txt` 一致;
   不要在 Unity Hub 里手滑升级工程版本, 否则 `ProjectVersion.txt` 会变。
4. **场景是运行时动态搭建的**: 两个场景里只有 Main Camera, 界面/3D 都是
   `Bootstrap` 在运行时用代码加上去的。编译能过不等于运行正常, 必须在真机
   上跑一遍启动 -> 大厅 -> 开局 -> 结算才算验完 (见第 6 节)。
5. **IL2CPP 裁剪**: `stripEngineCode: 1` 已开, 但 UI/EventSystem 都有代码直接
   引用, 一般不会被裁掉; 若真机上按钮点不了、界面空白, 优先查这个。
6. **`Shader.Find("Standard")`**: Standard 着色器是内置的, 构建里一定在,
   风险低。
7. **iOS 任务**: macOS runner 构建 iOS 需要较长时间, 且产物未签名, 不能直接
   装机, 必须回 Mac 用 Xcode 打开签名, 这是正常的, 不是构建失败。

## 6. 构建通过之后还不能算完 (仍需真机验证)

云构建只证明“编得过、包打得出来”。下面这些云构建验不了, 必须出包后
在 iPhone + Android 两台真机上装了跑 (两台手机已就绪, 计划已确认):
启动 -> 大厅各按钮 -> 开局 -> 定缺 -> 碰/杠/胡/过 -> 结算 ->
商城/任务/邮件 -> 设置开关 -> 再来一局 / 回大厅。
跑通了才算第一阶段真正完成。

## 7. 下一步 (构建通过后)

1. 把首次 Android APK 装到安卓手机上跑通第 6 节流程, 有问题把日志发回修。
2. 手动触发一次 iOS 任务, 下载 Xcode 工程, 在用户 Mac 上用 Xcode 签名、
   装到 iPhone 上跑同一套流程。
3. 再决定上架 AAB: 新建 Android 签名 keystore, 加 4 个 secret
   (`ANDROID_KEYSTORE_BASE64`、`ANDROID_KEY_ALIAS`、`ANDROID_KEY_PASSWORD`、
   `ANDROID_STORE_PASSWORD`), 工作流里把 `androidExportType` 改成
   `androidAppBundle`。
