#if UNITY_EDITOR
using System;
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
        ApplyAndroidSettings();
        Debug.Log("PSR Android configured: landscape, min API 29, ARM64, IL2CPP.");
        if (!Application.isBatchMode)
            EditorUtility.DisplayDialog("PSR Android Setup", "Android settings configured. Confirm the Android Build Support module is installed before building.", "OK");
    }

    private static void ApplyAndroidSettings()
    {
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.sufyanshahid.psr3d");
        PlayerSettings.productName = "Pakistan Street Racing 3D";
        PlayerSettings.companyName = "PSR Studio";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        EditorUserBuildSettings.buildAppBundle = false;
    }

    [MenuItem("PSR/Android/Build ARM64 APK")]
    public static void BuildArm64Apk()
    {
        bool success = BuildArm64ApkInternal();
        if (Application.isBatchMode)
            EditorApplication.Exit(success ? 0 : 1);
    }

    // Unity batch-mode entry point:
    // Unity -batchmode -quit -projectPath <project> -executeMethod AndroidBuildSetup.BuildArm64ApkBatch
    public static void BuildArm64ApkBatch()
    {
        bool success = BuildArm64ApkInternal();
        EditorApplication.Exit(success ? 0 : 1);
    }

    private static bool BuildArm64ApkInternal()
    {
        try
        {
            if (!string.Equals(Application.unityVersion, "6000.0.38f1", StringComparison.Ordinal))
                throw new InvalidOperationException("PSR requires Unity 6000.0.38f1; current editor is " + Application.unityVersion + ".");
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
                throw new InvalidOperationException("Android Build Support is unavailable. Install the Android Build Support, Android SDK & NDK Tools, and OpenJDK modules for Unity 6000.0.38f1.");

            if (!EditorUserBuildSettings.activeBuildTarget.Equals(BuildTarget.Android))
            {
                if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
                    throw new InvalidOperationException("Unity could not switch the active build target to Android.");
            }

            if (!File.Exists(PrototypeScene))
            {
                Debug.LogWarning("Prototype scene missing. Generating it through the project scene builder.");
                PrototypeSceneBuilder.CreatePrototypeScene();
            }

            if (!File.Exists(PrototypeScene))
                throw new FileNotFoundException("Prototype scene generation did not create the expected file.", PrototypeScene);

            // Treat the generated scene as a release input, not just a file:
            // validate all required components and serialized references before APK compilation.
            PrototypeSceneValidator.ValidatePrototypeScene();

            ApplyAndroidSettings();
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(PrototypeScene, true)
            };

            string absoluteOutput = Path.GetFullPath(OutputPath);
            string outputDirectory = Path.GetDirectoryName(absoluteOutput);
            if (string.IsNullOrEmpty(outputDirectory))
                throw new InvalidOperationException("APK output directory could not be resolved.");
            Directory.CreateDirectory(outputDirectory);

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { PrototypeScene },
                locationPathName = absoluteOutput,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError("PSR APK build failed: " + report.summary.result + " | " + report.summary.totalErrors + " errors.");
                if (!Application.isBatchMode)
                    EditorUtility.DisplayDialog("APK Build Failed", "Unity reported " + report.summary.totalErrors + " build errors. Check the Console for details.", "OK");
                return false;
            }

            if (!File.Exists(absoluteOutput) || new FileInfo(absoluteOutput).Length == 0)
                throw new IOException("Unity reported success but the APK is missing or empty.");

            Debug.Log("PSR APK build succeeded: " + absoluteOutput + " (" + report.summary.totalSize + " bytes)");
            if (!Application.isBatchMode)
            {
                EditorUtility.RevealInFinder(absoluteOutput);
                EditorUtility.DisplayDialog("APK Build Complete", "APK created at:\\n" + absoluteOutput, "OK");
            }
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            return false;
        }
    }
}
#endif
