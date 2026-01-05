using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System;
using System.Linq;

public class AndroidBuilder
{
    static string[] GetScenes()
    {
        return EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();
    }
    
    [MenuItem("Build/Android/Build APK (Development)")]
    public static void BuildAPKDevelopment()
    {
        BuildAPK(true);
    }
    
    [MenuItem("Build/Android/Build APK (Release)")]
    public static void BuildAPKRelease()
    {
        BuildAPK(false);
    }
    
    public static void BuildAPK(bool development = false)
    {
        string buildPath = "Build/Android/InvisibleScars.apk";
        
        // Configure player settings
        PlayerSettings.companyName = "InvisibleScars";
        PlayerSettings.productName = "InvisibleScars";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.invisiblescars.game");
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        
        // Android specific settings
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24; // Android 7.0
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel33; // Android 13
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        
        // Graphics settings
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, 
            new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
        
        // Build options
        BuildPlayerOptions buildOptions = new BuildPlayerOptions
        {
            scenes = GetScenes(),
            locationPathName = buildPath,
            target = BuildTarget.Android,
            options = development ? 
                BuildOptions.Development | BuildOptions.AllowDebugging :
                BuildOptions.None
        };
        
        // Switch platform if needed
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        }
        
        Debug.Log($"🏗️ Starting Android build: {buildPath}");
        Debug.Log($"📱 Scenes: {string.Join(", ", GetScenes())}");
        
        // Build
        BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
        BuildSummary summary = report.summary;
        
        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"✅ Build succeeded: {summary.totalSize / (1024 * 1024):F2} MB");
            Debug.Log($"📍 Output: {buildPath}");
        }
        else
        {
            Debug.LogError($"❌ Build failed with {summary.totalErrors} errors");
            foreach (var step in report.steps)
            {
                foreach (var message in step.messages)
                {
                    if (message.type == LogType.Error)
                    {
                        Debug.LogError(message.content);
                    }
                }
            }
            EditorApplication.Exit(1);
        }
    }
    
    [MenuItem("Build/Android/Build AAB (Release)")]
    public static void BuildAAB()
    {
        string buildPath = "Build/Android/InvisibleScars.aab";
        
        // Same settings as APK
        PlayerSettings.companyName = "InvisibleScars";
        PlayerSettings.productName = "InvisibleScars";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.invisiblescars.game");
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel33;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        
        // Enable App Bundle
        EditorUserBuildSettings.buildAppBundle = true;
        
        BuildPlayerOptions buildOptions = new BuildPlayerOptions
        {
            scenes = GetScenes(),
            locationPathName = buildPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };
        
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        }
        
        Debug.Log($"🏗️ Starting Android App Bundle build: {buildPath}");
        
        BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
        
        // Reset App Bundle flag
        EditorUserBuildSettings.buildAppBundle = false;
        
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"✅ AAB Build succeeded: {report.summary.totalSize / (1024 * 1024):F2} MB");
        }
        else
        {
            Debug.LogError("❌ AAB Build failed");
            EditorApplication.Exit(1);
        }
    }
    
    // Called from command line
    public static void BuildFromCommandLine()
    {
        string[] args = Environment.GetCommandLineArgs();
        bool development = Array.Exists(args, arg => arg == "-development");
        bool aab = Array.Exists(args, arg => arg == "-aab");
        
        if (aab)
        {
            BuildAAB();
        }
        else
        {
            BuildAPK(development);
        }
    }
}
