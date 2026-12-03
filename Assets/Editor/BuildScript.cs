// 川悦麻将 CI 构建脚本
// 由 GitHub Actions 调用，不走 game-ci 的激活流程，改用编辑器自身的
// 账号密码激活（Unity Personal 不需要 .ulf 也不需要序列号）。
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildScript
{
    static string[] EnabledScenes =>
        EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();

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
