#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class AndroidBuildSetup
{
    private const string PrototypeScene = "Assets/Scenes/Prototype.unity";
    private const string OutputPath = "Builds/Android/PSR-Android-ARM64.apk";

    [MenuItem("PSR/Android/Configure Android Build")]
    public static void ConfigureAndroid()
    {
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.sufyanshahid.psr3d");
        PlayerSettings.productName = "Pakistan Street Racing 3D";
        PlayerSettings.companyName = "PSR Studio";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        EditorUserBuildSettings.buildAppBundle = false;
        Debug.Log("PSR Android configured: landscape, min API 29, ARM64, IL2CPP.");
        EditorUtility.DisplayDialog("PSR Android Setup", "Android settings configured. Confirm the Android Build Support module is installed before building.", "OK");
    }

    [MenuItem("PSR/Android/Build ARM64 APK")]
    public static void BuildArm64Apk()
    {
        if (!File.Exists(PrototypeScene))
        {
            EditorUtility.DisplayDialog("Scene Missing", "First run PSR > Create Prototype Scene, then build again.", "OK");
            return;
        }

        ConfigureAndroid();
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(PrototypeScene, true)
        };

        string absoluteOutput = Path.GetFullPath(OutputPath);
        Directory.CreateDirectory(Path.GetDirectoryName(absoluteOutput));
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { PrototypeScene },
            locationPathName = absoluteOutput,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log("PSR APK build succeeded: " + absoluteOutput + " (" + report.summary.totalSize + " bytes)");
            EditorUtility.RevealInFinder(absoluteOutput);
            EditorUtility.DisplayDialog("APK Build Complete", "APK created at:\n" + absoluteOutput, "OK");
        }
        else
        {
            Debug.LogError("PSR APK build failed: " + report.summary.result + " | " + report.summary.totalErrors + " errors.");
            EditorUtility.DisplayDialog("APK Build Failed", "Unity reported " + report.summary.totalErrors + " build errors. Check the Console for details.", "OK");
        }
    }
}
#endif
