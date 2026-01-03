using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System;

public class BuildScript
{
    [MenuItem("Build/Build Linux")]
    public static void BuildLinux()
    {
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = new[] { 
            "Assets/Scenes/MainMenu.unity", 
            "Assets/Scenes/GameScene.unity" 
        };
        buildPlayerOptions.locationPathName = "Build/Linux/InvisibleScars.x86_64";
        buildPlayerOptions.target = BuildTarget.StandaloneLinux64;
        buildPlayerOptions.options = BuildOptions.None;

        Debug.Log("🚀 Starting Linux build...");
        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"✅ Build succeeded: {summary.totalSize} bytes in {summary.totalTime.TotalSeconds} seconds");
            EditorApplication.Exit(0);
        }
        else
        {
            Debug.LogError($"❌ Build failed: {summary.result}");
            EditorApplication.Exit(1);
        }
    }

    [MenuItem("Build/Build Windows")]
    public static void BuildWindows()
    {
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = new[] { 
            "Assets/Scenes/MainMenu.unity", 
            "Assets/Scenes/GameScene.unity" 
        };
        buildPlayerOptions.locationPathName = "Build/Windows/InvisibleScars.exe";
        buildPlayerOptions.target = BuildTarget.StandaloneWindows64;
        buildPlayerOptions.options = BuildOptions.None;

        Debug.Log("🚀 Starting Windows build...");
        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"✅ Build succeeded: {summary.totalSize} bytes");
            EditorApplication.Exit(0);
        }
        else
        {
            Debug.LogError($"❌ Build failed: {summary.result}");
            EditorApplication.Exit(1);
        }
    }

    [MenuItem("Build/Build WebGL")]
    public static void BuildWebGL()
    {
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = new[] { 
            "Assets/Scenes/MainMenu.unity", 
            "Assets/Scenes/GameScene.unity" 
        };
        buildPlayerOptions.locationPathName = "Build/WebGL";
        buildPlayerOptions.target = BuildTarget.WebGL;
        buildPlayerOptions.options = BuildOptions.None;

        Debug.Log("🚀 Starting WebGL build...");
        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"✅ Build succeeded: {summary.totalSize} bytes");
            EditorApplication.Exit(0);
        }
        else
        {
            Debug.LogError($"❌ Build failed: {summary.result}");
            EditorApplication.Exit(1);
        }
    }

    // Build via linha de comando
    public static void BuildFromCommandLine()
    {
        string buildTarget = GetArg("-buildTarget");
        
        switch (buildTarget.ToLower())
        {
            case "linux":
                BuildLinux();
                break;
            case "windows":
                BuildWindows();
                break;
            case "webgl":
                BuildWebGL();
                break;
            default:
                Debug.LogError($"Unknown build target: {buildTarget}");
                EditorApplication.Exit(1);
                break;
        }
    }

    static string GetArg(string name)
    {
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == name && args.Length > i + 1)
            {
                return args[i + 1];
            }
        }
        return "";
    }
}
