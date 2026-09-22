// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// Copy into Assets/Editor of an isolated licensed validation project, never a user's open project.
using System;
using System.IO;
using System.Linq;
using Geurts.GameForge.God;
using Geurts.GameForge.God.Editor;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class DiagnosticsValidation
{
    /// <summary>Builds actual bootstrap fixtures for release Mono, internal Mono and stripped IL2CPP.</summary>
    public static async void Build()
    {
        try
        {
            if (!File.Exists("DiagnosticsValidation.marker")) throw new InvalidOperationException("Isolated validation marker required.");
            string root = Path.GetFullPath("DiagnosticsEvidence"); Directory.CreateDirectory(root);
            await BuildForgeSetup.BuildAsync();
            var boot = EditorSceneManager.OpenScene(BuildForgeSetup.BootScenePath);
            // This marked fixture previously had Diagnostics. Remove its now-missing serialized
            // presentation component only for the explicit physical-absence build.
            if (Environment.GetCommandLineArgs().Contains("-ggfGodOnly"))
                foreach (var rootObject in boot.GetRootGameObjects())
                    foreach (var transform in rootObject.GetComponentsInChildren<Transform>(true))
                        GameObjectUtility.RemoveMonoBehavioursWithMissingScript(transform.gameObject);
            if (!UnityEngine.Object.FindAnyObjectByType<DiagnosticsPlayerProbe>()) new GameObject("Diagnostics acceptance probe", typeof(DiagnosticsPlayerProbe));
            EditorSceneManager.SaveScene(boot);
            if (Environment.GetCommandLineArgs().Contains("-ggfSetupOnly")) { EditorApplication.Exit(0); return; }
            var scenes = new[] { BuildForgeSetup.BootScenePath, BuildForgeSetup.DevelopmentScenePath };
            var target = NamedBuildTarget.Standalone;
            PlayerSettings.companyName = "GeurtsValidation"; PlayerSettings.productName = "DiagnosticsIsolatedValidation";
            PlayerSettings.SetManagedStrippingLevel(target, ManagedStrippingLevel.Low);
            PlayerSettings.SetScriptingBackend(target, ScriptingImplementation.Mono2x);
            if (Environment.GetCommandLineArgs().Contains("-ggfGodOnly"))
            {
                BuildOne(root, "GodOnly", scenes, Array.Empty<string>());
                EditorApplication.Exit(0); return;
            }
            BuildOne(root, "MonoRelease", scenes, new[] { "GGF_DIAGNOSTICS_VALIDATION" });
            BuildOne(root, "MonoInternal", scenes, new[] { "GGF_DIAGNOSTICS_VALIDATION", "GGF_INTERNAL_TESTS" });
            if (!Environment.GetCommandLineArgs().Contains("-ggfMonoOnly"))
            {
                PlayerSettings.SetManagedStrippingLevel(target, ManagedStrippingLevel.High);
                PlayerSettings.SetScriptingBackend(target, ScriptingImplementation.IL2CPP);
                BuildOne(root, "IL2CPPRelease", scenes, new[] { "GGF_DIAGNOSTICS_VALIDATION" });
            }
            File.WriteAllText(Path.Combine(root, "builds.complete"), "Requested Windows x64 builds succeeded with Unity " + Application.unityVersion + "; monoOnly=" + Environment.GetCommandLineArgs().Contains("-ggfMonoOnly"));
            EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }
    private static void BuildOne(string root, string name, string[] scenes, string[] defines)
    {
        var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = scenes, target = BuildTarget.StandaloneWindows64, locationPathName = Path.Combine(root, name, "Diagnostics.exe"), options = BuildOptions.None, extraScriptingDefines = defines });
        if (result.summary.result != BuildResult.Succeeded) throw new InvalidOperationException(name + " failed: " + result.summary.totalErrors + " build errors.");
        File.WriteAllText(Path.Combine(root, name + ".build.txt"), result.summary.result + "\n" + result.summary.totalSize + " bytes\n" + result.summary.totalTime);
    }
}
