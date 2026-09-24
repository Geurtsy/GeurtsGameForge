// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// Copy into Assets/Editor of a disposable, already configured licensed validation project.
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class QuantumConsolePresentationValidation
{
    /// <summary>Builds the existing isolated bootstrap fixture without changing or saving its scenes.</summary>
    public static void Build()
    {
        try
        {
            if (!File.Exists("DiagnosticsValidation.marker")) throw new InvalidOperationException("Isolated validation marker required.");
            var target = NamedBuildTarget.Standalone;
            string backend = Environment.GetCommandLineArgs().Contains("-ggfIl2cpp") ? "IL2CPP" : "Mono";
            string output = Path.GetFullPath("QuantumConsoleEvidence/" + backend + "Release");
            Directory.CreateDirectory(output);
            PlayerSettings.companyName = "GeurtsValidation";
            PlayerSettings.productName = "QuantumConsolePresentationValidation";
            PlayerSettings.defaultIsNativeResolution = false;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 800;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.SetScriptingBackend(target, backend == "IL2CPP" ? ScriptingImplementation.IL2CPP : ScriptingImplementation.Mono2x);
            PlayerSettings.SetManagedStrippingLevel(target, backend == "IL2CPP" ? ManagedStrippingLevel.High : ManagedStrippingLevel.Low);
            var build = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/_Project/Scenes/Boot/SCN_BigBang.unity", "Assets/_Project/Scenes/Test/SCN_DevPlayground.unity" },
                target = BuildTarget.StandaloneWindows64,
                locationPathName = Path.Combine(output, "Diagnostics.exe"),
                options = BuildOptions.None
            });
            File.WriteAllText(Path.Combine(output, "build.txt"), "Unity " + Application.unityVersion + "\n" + backend + " non-development build\n" + build.summary.result + "\nErrors: " + build.summary.totalErrors + "\nWarnings: " + build.summary.totalWarnings + "\nDuration: " + build.summary.totalTime);
            EditorApplication.Exit(build.summary.result == BuildResult.Succeeded ? 0 : 1);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }
}
