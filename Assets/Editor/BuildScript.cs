// 川悦麻将 CI 构建脚本
// 由 GitHub Actions 调用，不走 game-ci 的激活流程，改用编辑器自身的
// 账号密码激活（Unity Personal 不需要 .ulf 也不需要序列号）。
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildScript
{
    static string[] EnabledScenes =>
        EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();

    // ---------- 应用图标（构建时自动写入 PlayerSettings） ----------
    // 图标文件在 Assets/Art/Icon/（不在 Resources 里，不会跟着资源包走）：
    //   icon_<尺寸>.png          方形整图：1024 主图 + 各尺寸（见 APP_ICON.md）
    //   icon_rounded_<尺寸>.png  圆角整图：安卓普通/圆形图标五档（见 ADAPTIVE_ICON.md）
    //   adaptive_background_432.png / adaptive_foreground_432.png  安卓自适应图标背景/前景层
    // 以前 m_BuildTargetIcons 是空的、靠手工在编辑器里拖；现在构建入口先按
    // 平台的尺寸槽位自动填好。槽位尺寸运行时向 Unity 查询，磁盘上缺的尺寸用主图顶替。
    const string IconDir = "Assets/Art/Icon/";
    static readonly int[] PlainIconSizes = { 1024, 512, 256, 192, 180, 152, 120, 87, 80, 58, 40, 29 };
    static readonly int[] RoundedIconSizes = { 192, 144, 96, 72, 48 };

    static Texture2D LoadIcon(string fileName)
    {
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(IconDir + fileName);
        if (tex == null)
            Debug.LogError($"[BuildScript] 图标文件缺失或未导入：{IconDir}{fileName}");
        return tex;
    }

    static bool HasIconSize(int[] sizes, int size)
    {
        foreach (var s in sizes)
            if (s == size)
                return true;
        return false;
    }

    // 按目标尺寸挑文件：有同尺寸用同尺寸；安卓普通/圆形优先圆角版；
    // 磁盘上没有的尺寸（安卓 36、iOS 167/60/20 等）用 1024 主图，Unity 构建时自动缩放。
    static Texture2D PickIcon(int size, bool rounded)
    {
        if (rounded && HasIconSize(RoundedIconSizes, size))
            return LoadIcon($"icon_rounded_{size}.png");
        if (HasIconSize(PlainIconSizes, size))
            return LoadIcon($"icon_{size}.png");
        return LoadIcon("icon_1024.png");
    }

    static string IconNames(Texture2D[] icons) =>
        icons == null ? "null" : string.Join(", ", icons.Select(t => t != null ? t.name : "null"));

    // 无 kind 的按尺寸设置（默认图标、安卓普通图标走这条）
    static void SetIconsBySize(BuildTargetGroup group, bool rounded)
    {
        var sizes = PlayerSettings.GetIconSizesForTargetGroup(group);
        if (sizes == null || sizes.Length == 0)
        {
            Debug.LogWarning($"[BuildScript] {group} 没有图标槽位，跳过");
            return;
        }
        var icons = new Texture2D[sizes.Length];
        for (int i = 0; i < sizes.Length; i++)
            icons[i] = PickIcon(sizes[i], rounded);
        PlayerSettings.SetIconsForTargetGroup(group, icons);
        Debug.Log($"[BuildScript] 图标已设置 {group}：" + IconNames(icons));
    }

    // 带 kind 的按尺寸设置（iOS 四类槽位走这条；IconKind 是 UnityEditor 顶层枚举，
    // 成员只有 Application/Settings/Notification/Spotlight/Store/Any。
    // 安卓圆形/自适应不在 IconKind 里，走下面的 PlatformIcon API）
    static void SetIconsBySize(BuildTargetGroup group, IconKind kind, bool rounded)
    {
        var sizes = PlayerSettings.GetIconSizesForTargetGroup(group, kind);
        if (sizes == null || sizes.Length == 0)
        {
            Debug.LogWarning($"[BuildScript] {group}/{kind} 没有图标槽位，跳过");
            return;
        }
        var icons = new Texture2D[sizes.Length];
        for (int i = 0; i < sizes.Length; i++)
            icons[i] = PickIcon(sizes[i], rounded);
        PlayerSettings.SetIconsForTargetGroup(group, icons, kind);
        Debug.Log($"[BuildScript] 图标已设置 {group}/{kind}：" + IconNames(icons));
    }

    // 安卓自适应图标：IconKind 里没有 Adaptive，官方 API 是先用
    // GetPlatformIcons(Android, AndroidPlatformIconKind.Adaptive) 取回槽位数组，
    // 每个槽位用 SetTextures 按「背景层、前景层」顺序塞两张纹理，再 SetPlatformIcons 写回。
    // 五个密度都用同一对 432 源图，Unity 构建时缩放。
    static void SetAndroidAdaptiveIcons()
    {
#if UNITY_ANDROID
        var background = LoadIcon("adaptive_background_432.png");
        var foreground = LoadIcon("adaptive_foreground_432.png");
        if (background == null || foreground == null)
        {
            Debug.LogError("[BuildScript] 自适应图标前景/背景缺失，跳过 Adaptive 设置");
            return;
        }
        var icons = PlayerSettings.GetPlatformIcons(BuildTargetGroup.Android, AndroidPlatformIconKind.Adaptive);
        if (icons == null || icons.Length == 0)
        {
            Debug.LogWarning("[BuildScript] Android/Adaptive 没有图标槽位，跳过");
            return;
        }
        for (int i = 0; i < icons.Length; i++)
            icons[i].SetTextures(new[] { background, foreground });
        PlayerSettings.SetPlatformIcons(BuildTargetGroup.Android, AndroidPlatformIconKind.Adaptive, icons);
        Debug.Log($"[BuildScript] 图标已设置 Android/Adaptive：{icons.Length} 个槽位，背景 {background.name} / 前景 {foreground.name}");
#else
        Debug.Log("[BuildScript] 非 Android 构建，跳过 Adaptive 图标设置");
#endif
    }

    // 安卓圆形图标：同样走 PlatformIcon API（AndroidPlatformIconKind.Round），
    // 单层纹理，按槽位宽度挑圆角版文件。
    static void SetAndroidRoundIcons()
    {
#if UNITY_ANDROID
        var icons = PlayerSettings.GetPlatformIcons(BuildTargetGroup.Android, AndroidPlatformIconKind.Round);
        if (icons == null || icons.Length == 0)
        {
            Debug.LogWarning("[BuildScript] Android/Round 没有图标槽位，跳过");
            return;
        }
        for (int i = 0; i < icons.Length; i++)
            icons[i].SetTexture(PickIcon(icons[i].width, true));
        PlayerSettings.SetPlatformIcons(BuildTargetGroup.Android, AndroidPlatformIconKind.Round, icons);
        Debug.Log($"[BuildScript] 图标已设置 Android/Round：{icons.Length} 个槽位");
#else
        Debug.Log("[BuildScript] 非 Android 构建，跳过 Round 图标设置");
#endif
    }

    static void ApplyIcons()
    {
        // 默认图标（Player Settings 里的 Default Icon，用方形主图）
        SetIconsBySize(BuildTargetGroup.Unknown, false);

        // Android：普通（Legacy，走 SetIconsForTargetGroup）→ 圆形（Round）→ 自适应（Adaptive），
        // 后两类走 PlatformIcon API，三类槽位互不重叠。
        SetIconsBySize(BuildTargetGroup.Android, true);
        SetAndroidRoundIcons();
        SetAndroidAdaptiveIcons();

        // iOS：主图标 / 设置 / Spotlight / 通知四类槽位都按尺寸填
        SetIconsBySize(BuildTargetGroup.iOS, IconKind.Application, false);
        SetIconsBySize(BuildTargetGroup.iOS, IconKind.Settings, false);
        SetIconsBySize(BuildTargetGroup.iOS, IconKind.Spotlight, false);
        SetIconsBySize(BuildTargetGroup.iOS, IconKind.Notification, false);
    }

    static void ApplyAndroidSettings()
    {
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.useCustomKeystore = false;
        EditorUserBuildSettings.buildAppBundle = false; // 出 APK，方便直接装到手机上测
        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
    }

    [MenuItem("川悦麻将/构建 Android APK")]
    public static void BuildAndroid()
    {
        ApplyIcons();
        ApplyAndroidSettings();
        var output = Path.Combine("build", "Android");
        Directory.CreateDirectory(output);
        var apk = Path.Combine(output, "chuanyue-mahjong.apk");
        var report = BuildPipeline.BuildPlayer(EnabledScenes, apk, BuildTarget.Android, BuildOptions.None);
        Log(report, apk);
    }

    [MenuItem("川悦麻将/构建 iOS Xcode 工程")]
    public static void BuildIOS()
    {
        ApplyIcons();
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);
        var output = Path.Combine("build", "iOS");
        Directory.CreateDirectory(output);
        var report = BuildPipeline.BuildPlayer(EnabledScenes, output, BuildTarget.iOS, BuildOptions.None);
        Log(report, output);
    }

    static void Log(BuildReport report, string output)
    {
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"[BuildScript] 构建成功: {output} ({report.summary.totalSize / 1024 / 1024} MB, {report.summary.totalTime.TotalSeconds:F0}s)");
        }
        else
        {
            Debug.LogError($"[BuildScript] 构建失败: {report.summary.result}，错误 {report.summary.totalErrors} 个");
            foreach (var step in report.steps)
                foreach (var msg in step.messages.Where(m => m.type == LogType.Error))
                    Debug.LogError($"[BuildScript] {msg.content}");
            throw new System.Exception("构建失败");
        }
    }
}
