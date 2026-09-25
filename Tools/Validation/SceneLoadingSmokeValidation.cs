// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// Dedicated isolated project only; generates smoke scenes through Unity APIs.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Geurts.GameForge.God;
using Geurts.GameForge.God.Editor;
using Geurts.GameForge.SceneLoading;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Generates and runs actual Editor/player scene-loading checks in a marked project.</summary>
[InitializeOnLoad]
public static class SceneLoadingSmokeValidation
{
    private const string Root = "Assets/_Generated/SceneLoadingSmoke";
    private const string Running = "SceneLoadingSmoke.Running";
    static SceneLoadingSmokeValidation() { EditorApplication.playModeStateChanged += StateChanged; }

    /// <summary>Creates disposable fixtures, then enters one actual Play session using the real package and console.</summary>
    public static void RunEditor()
    {
        try
        {
            Prepare();
            // Exercise the production open-scene group route; player startup remains a separate build path.
            EditorSceneManager.OpenScene(Root + "/A.unity", OpenSceneMode.Additive);
            Scene main = EditorSceneManager.OpenScene(Root + "/B.unity", OpenSceneMode.Additive);
            if (SceneManager.GetActiveScene() != main) SceneManager.SetActiveScene(main);
            SessionState.SetBool(Running, true);
            SessionState.SetString("SceneLoadingSmoke.Result", "");
            EditorApplication.isPlaying = true;
        }
        catch (Exception error) { Fail(error); }
    }

    /// <summary>Builds a Windows Mono player with the real shared defaults export and generated smoke scenes.</summary>
    public static void BuildMono() => Build(ScriptingImplementation.Mono2x, "Mono");

    /// <summary>Builds a Windows IL2CPP player to exercise AOT, preservation and stripping.</summary>
    public static void BuildIL2CPP() => Build(ScriptingImplementation.IL2CPP, "IL2CPP");

    private static void Build(ScriptingImplementation backend, string name)
    {
        try
        {
            Prepare();
            string output = Argument("-sceneBuild", Path.GetFullPath(Path.Combine(Application.dataPath, "../../.local/SceneLoadingEvidence/" + name + "/SceneLoadingSmoke.exe")));
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var previous = PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone);
            var previousStripping = PlayerSettings.GetManagedStrippingLevel(NamedBuildTarget.Standalone);
            string previousCompany = PlayerSettings.companyName, previousProduct = PlayerSettings.productName;
            int exitCode = 1;
            try
            {
                PlayerSettings.companyName = "GeurtsGameForgeValidation";
                PlayerSettings.productName = "SceneLoadingSmoke-" + name + "-" + Guid.NewGuid().ToString("N");
                PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, backend);
                if (backend == ScriptingImplementation.IL2CPP) PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Standalone, ManagedStrippingLevel.High);
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = EditorBuildSettings.globalScenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                    locationPathName = output, target = BuildTarget.StandaloneWindows64, options = BuildOptions.None
                });
                File.WriteAllText(Path.Combine(Path.GetDirectoryName(output), "build.txt"), report.summary.result + "; errors=" + report.summary.totalErrors + "; warnings=" + report.summary.totalWarnings + "; Unity=" + Application.unityVersion + "; backend=" + backend + "; stripping=" + PlayerSettings.GetManagedStrippingLevel(NamedBuildTarget.Standalone));
                exitCode = report.summary.result == BuildResult.Succeeded ? 0 : 1;
            }
            finally
            {
                PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, previous);
                PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Standalone, previousStripping);
                PlayerSettings.companyName = previousCompany; PlayerSettings.productName = previousProduct;
            }
            EditorApplication.Exit(exitCode);
        }
        catch (Exception error) { Fail(error); }
    }

    private static void Prepare()
    {
        string project = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        if (!File.Exists(Path.Combine(project, "SceneLoadingValidation.marker"))) throw new InvalidOperationException("Missing SceneLoadingValidation.marker. Refusing to mutate a live project.");
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Smoke setup requires Edit Mode.");
        for (int i = 0; i < SceneManager.sceneCount; i++)
            if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Smoke fixture refuses to replace dirty scenes.");
        CreateFolder(Root);
        string bootstrapPath = Root + "/Bootstrap.unity";
        if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(bootstrapPath))
        {
            if (!AssetDatabase.CopyAsset(BuildForgeSetup.BootScenePath, bootstrapPath)) throw new InvalidOperationException("Existing validated Build Forge bootstrap scene is required.");
        }
        var boot = EditorSceneManager.OpenScene(bootstrapPath, OpenSceneMode.Single);
        var existing = boot.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<SceneLoadingRuntimeSmoke>(true)).FirstOrDefault();
        if (!existing)
        {
            var observer = new GameObject("Scene Loading runtime validation");
            SceneManager.MoveGameObjectToScene(observer, boot);
            existing = observer.AddComponent<SceneLoadingRuntimeSmoke>();
        }
        existing.Configure(Root);
        EditorUtility.SetDirty(existing); EditorSceneManager.SaveScene(boot);
        MakeScene("A", 30, false); MakeScene("B", 30, false);
        MakeScene("Additional", 30, false); MakeScene("Slow", 800, false); MakeScene("Fault", 30, true);
        EditorSceneManager.OpenScene(bootstrapPath, OpenSceneMode.Single);

        var settings = new SceneLoadingSettings
        {
            bootstrapScenePath = bootstrapPath, startingDestinationId = "group", safeDestinationId = "group", operationTimeoutSeconds = 10,
            destinations = new List<SceneDestination>
            {
                new SceneDestination { id = "group", scenePaths = new List<string> { Root + "/A.unity", Root + "/B.unity" }, mainScenePath = Root + "/B.unity" },
                Destination("slow", "Slow"), Destination("fault", "Fault")
            }
        };
        settings.presentationDefaults.fadeSeconds = .05f;
        settings.presentationDefaults.loadingScreenDelaySeconds = .05f;
        if (Environment.GetCommandLineArgs().Contains("-sceneCustom"))
        {
            var custom = settings.presentationDefaults.Copy();
            custom.transition = SCENE_TRANSITION.CUSTOM;
            custom.customTransitionResource = "GeurtsSceneLoadingSamples/ParticleBurst";
            custom.customLoadingScreenResource = "GeurtsSceneLoadingSamples/StageCard";
            settings.sceneOverrides.Add(new ScenePresentationOverride { scenePath = Root + "/Slow.unity", presentation = custom });
        }
        var store = new BrickSettingsStore(Path.Combine(project, "ProjectSettings/GeurtsGameForge"));
        store.Save(SceneLoadingBrick.PackageId, settings); store.SetEnabled(SceneLoadingBrick.PackageId, true);
        EditorBuildSettings.globalScenes = new[] { "Bootstrap", "A", "B", "Additional", "Slow", "Fault" }.Select(name => new EditorBuildSettingsScene(Root + "/" + name + ".unity", true)).ToArray();
        EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(bootstrapPath);
        AssetDatabase.SaveAssets();
    }

    private static SceneDestination Destination(string id, string scene) => new SceneDestination { id = id, scenePaths = new List<string> { Root + "/" + scene + ".unity" }, mainScenePath = Root + "/" + scene + ".unity" };

    private static void MakeScene(string name, int milliseconds, bool failFirst)
    {
        string path = Root + "/" + name + ".unity";
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path)) return;
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var root = new GameObject(name + " readiness");
        SceneManager.MoveGameObjectToScene(root, scene);
        root.AddComponent<SceneLoadingSmokeReadiness>().Configure(name, milliseconds, failFirst);
        EditorSceneManager.SaveScene(scene, path);
    }

    private static void CreateFolder(string path)
    {
        string current = "Assets";
        foreach (string part in path.Split('/').Skip(1))
        {
            string next = current + "/" + part;
            if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, part);
            current = next;
        }
    }
    private static string Argument(string key, string fallback)
    {
        string[] args = Environment.GetCommandLineArgs(); int index = Array.IndexOf(args, key);
        return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
    }
    private static void StateChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredEditMode || !SessionState.GetBool(Running, false)) return;
        SessionState.SetBool(Running, false);
        string result = SessionState.GetString("SceneLoadingSmoke.Result", "");
        EditorApplication.delayCall += () => EditorApplication.Exit(File.Exists(result) && File.ReadAllText(result).Contains("\"passed\": true") ? 0 : 1);
    }
    private static void Fail(Exception error)
    {
        string path = Argument("-sceneEvidence", Path.GetFullPath(Path.Combine(Application.dataPath, "../Library/SceneLoadingValidation")));
        Directory.CreateDirectory(path); File.WriteAllText(Path.Combine(path, "setup-failure.txt"), error.ToString());
        EditorApplication.Exit(1);
    }
}
