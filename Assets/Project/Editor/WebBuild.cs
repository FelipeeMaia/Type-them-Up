using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.WebGL;
using UnityEngine;

namespace TypemUp.EditorTools
{
    // Browser build for itch.io, written to Builds/Web.
    public static class WebBuild
    {
        public const string Folder = "Builds/Web";

        [MenuItem("TypemUp/Build for Web")]
        public static void Run()
        {
            PlayerSettings.WebGL.template = "PROJECT:Typemup";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            // itch.io serves .gz files with the right header.
            PlayerSettings.WebGL.decompressionFallback = false;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
            PlayerSettings.WebGL.dataCaching = true;
            PlayerSettings.stripEngineCode = true;
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Medium);
            PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.WebGL, Il2CppCodeGeneration.OptimizeSize);
            UserBuildSettings.codeOptimization = WasmCodeOptimization.RuntimeSpeed;

            BuildReport report = BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, Folder, BuildTarget.WebGL, BuildOptions.None);
            BuildSummary summary = report.summary;
            Debug.Log($"WEB BUILD {summary.result}: {summary.totalSize / 1048576f:0.0} MB, {summary.totalTime.TotalMinutes:0.0} min, {summary.totalErrors} errors");
        }
    }
}
