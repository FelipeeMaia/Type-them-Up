using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TypemUp.EditorTools
{
    // Test APK for phones, written to Builds/Android. Needs the Android module of this Unity version.
    public static class AndroidBuild
    {
        public const string File = "Builds/Android/TypemUp.apk";

        [MenuItem("TypemUp/Build for Android")]
        public static void Run()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                Debug.LogError("ANDROID BUILD Failed: install Android Build Support for this Unity version first.");
                return;
            }

            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.brisantino.typemup");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            EditorUserBuildSettings.buildAppBundle = false;

            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(File));
            BuildReport report = BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, File, BuildTarget.Android, BuildOptions.None);
            BuildSummary summary = report.summary;
            Debug.Log($"ANDROID BUILD {summary.result}: {summary.totalSize / 1048576f:0.0} MB, {summary.totalTime.TotalMinutes:0.0} min, {summary.totalErrors} errors");
        }
    }
}
