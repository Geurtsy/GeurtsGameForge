// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// Copy to an isolated validation project's Assets/Editor. Requires BuildForgeValidation.marker.
using System;
using System.IO;
using System.Linq;
using Geurts.GameForge.God;
using Geurts.GameForge.God.Editor;
using QFSW.QC;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Profile;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public static class BuildForgeValidation
{
    private static string Evidence => Path.GetFullPath(Path.Combine(Application.dataPath, "../../Evidence"));

    /// <summary>Exercises first setup, dependency import, reruns, content preservation and Build Profile overrides in an isolated project.</summary>
    public static async void Setup()
    {
        try
        {
            Guard();
            Directory.CreateDirectory(Evidence);
            File.WriteAllText(Path.Combine(Evidence, "setup.txt"), "Unity " + Application.unityVersion + " Build Forge integration\n");
            Require(!Directory.Exists("Assets/_Project"), "Fresh project has no Forge structure");
            File.WriteAllText("Assets/_Project", "Blocking user file");
            try { await BuildForgeSetup.BuildAsync(); throw new Exception("A folder conflict should block setup."); }
            catch (InvalidOperationException error) { Require(error.Message.Contains("A file blocks the required folder") && File.ReadAllText("Assets/_Project") == "Blocking user file", "Folder conflict preserves the blocking file before mutation"); }
            File.Delete("Assets/_Project");
            AssetDatabase.Refresh();

            var original = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity", OpenSceneMode.Single);
            var unsaved = new GameObject("Unrelated unsaved work");
            SceneManager.MoveGameObjectToScene(unsaved, original);
            EditorSceneManager.MarkSceneDirty(original);
            string report = await BuildForgeSetup.BuildAsync();
            File.AppendAllText(Path.Combine(Evidence, "setup.txt"), report + "\n");
            Require(report.Contains("Created 2 scenes"), "Fresh setup creates both required scenes");
            Require(Resources.Load<TMPro.TMP_Settings>("TMP Settings"), "Missing TMP resources imported automatically");
            Require(original.isDirty && unsaved && SceneManager.GetActiveScene() == original, "Unrelated unsaved scene content and active scene are preserved");

            var boot = EditorSceneManager.OpenScene(BuildForgeSetup.BootScenePath, OpenSceneMode.Additive);
            var dev = EditorSceneManager.OpenScene(BuildForgeSetup.DevelopmentScenePath, OpenSceneMode.Additive);
            Require(Components<QuantumConsole>(boot).Length == 1, "Exactly one real Quantum Console in BigBang");
            Require(Components<DeveloperConsoleBridge>(boot).Length == 1, "Console input bridge configured");
            Require(Components<EventSystem>(boot).Length == 1 && Components<InputSystemUIInputModule>(boot).Length == 1, "Bootstrap has the Input System EventSystem");
            Require(Components<QuantumConsole>(dev).Length == 0, "Console belongs to bootstrap, not development scene");
            var bootstrap = Components<ForgeBootstrap>(boot).Single();
            Require(bootstrap.LoadOnStart && bootstrap.InitialScenePath == BuildForgeSetup.DevelopmentScenePath, "Bootstrap defaults to automatic DevPlayground loading");
            var marker = new GameObject("User-authored marker");
            SceneManager.MoveGameObjectToScene(marker, boot);
            EditorSceneManager.MarkSceneDirty(boot);
            try { await BuildForgeSetup.BuildAsync(); throw new Exception("Dirty bootstrap should block setup."); }
            catch (InvalidOperationException) { Require(boot.isDirty && marker, "Unsaved bootstrap changes are preserved and reported"); }
            var settings = new SerializedObject(bootstrap);
            settings.FindProperty("_loadOnStart").boolValue = false;
            settings.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.SaveScene(boot);
            var devMarker = new GameObject("User development content");
            SceneManager.MoveGameObjectToScene(devMarker, dev);
            EditorSceneManager.SaveScene(dev);
            string bootBefore = File.ReadAllText(boot.path), devBefore = File.ReadAllText(dev.path);

            var profile = ScriptableObject.CreateInstance<BuildProfile>();
            profile.overrideGlobalScenes = true;
            profile.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/SampleScene.unity", false),
                new EditorBuildSettingsScene(dev.path, false), new EditorBuildSettingsScene(boot.path, false), new EditorBuildSettingsScene(dev.path, true) };
            AssetDatabase.CreateAsset(profile, "Assets/Settings/ForgeValidationProfile.asset");
            await BuildForgeSetup.BuildAsync();
            Require(bootBefore == File.ReadAllText(boot.path) && devBefore == File.ReadAllText(dev.path), "Rerun leaves existing scenes byte-for-byte unchanged");
            Require(!bootstrap.LoadOnStart && marker && devMarker, "Rerun preserves authored startup settings and scene objects");
            Require(Components<QuantumConsole>(boot).Length == 1 && Components<ForgeBootstrap>(boot).Length == 1, "Rerun creates no duplicate console or bootstrap");
            ValidateScenes(EditorBuildSettings.globalScenes, "Global scene list");
            ValidateScenes(profile.scenes, "Build Profile override");
            Require(profile.scenes.Length == 3 && !profile.scenes[2].enabled && profile.scenes[2].path == "Assets/Scenes/SampleScene.unity", "Unrelated override entries retain their state and relative order");
            Require(AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene) == boot.path, "New project Play Mode starts from BigBang");
            settings.Update();
            settings.FindProperty("_loadOnStart").boolValue = true;
            settings.ApplyModifiedPropertiesWithoutUndo();
            var probe = new GameObject("Forge runtime validation", typeof(ForgeBootstrapPlayerProbe));
            SceneManager.MoveGameObjectToScene(probe, boot);
            EditorSceneManager.SaveScene(boot);
            Require(true, "Setup integration complete");
            EditorApplication.Exit(0);
        }
        catch (Exception error) { Fail(error); }
    }

    /// <summary>Builds Windows Mono development and release players from the generated bootstrap and development scenes.</summary>
    public static async void BuildPlayers()
    {
        try
        {
            Guard();
            EditorSceneManager.OpenScene(BuildForgeSetup.BootScenePath, OpenSceneMode.Single);
            File.AppendAllText(Path.Combine(Evidence, "setup.txt"), "Final implementation rerun: " + await BuildForgeSetup.BuildAsync() + "\n");
            var developmentScene = EditorSceneManager.OpenScene(BuildForgeSetup.DevelopmentScenePath, OpenSceneMode.Additive);
            var actions = ScriptableObject.CreateInstance<InputActionAsset>();
            actions.AddActionMap("Gameplay").AddAction("Move", binding: "<Keyboard>/w");
            const string inputPath = "Assets/Settings/ForgeValidationInput.inputactions";
            File.WriteAllText(inputPath, actions.ToJson());
            UnityEngine.Object.DestroyImmediate(actions);
            AssetDatabase.ImportAsset(inputPath, ImportAssetOptions.ForceSynchronousImport);
            var fixture = developmentScene.GetRootGameObjects().FirstOrDefault(item => item.name == "Scene input validation");
            if (!fixture) { fixture = new GameObject("Scene input validation"); SceneManager.MoveGameObjectToScene(fixture, developmentScene); }
            var playerInput = fixture.GetComponent<PlayerInput>() ?? fixture.AddComponent<PlayerInput>();
            playerInput.actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(inputPath);
            playerInput.defaultActionMap = "Gameplay";
            EditorUtility.SetDirty(playerInput);
            EditorSceneManager.SaveScene(developmentScene);
            EditorSceneManager.CloseScene(developmentScene, true);
            PlayerSettings.companyName = "GeurtsValidation";
            PlayerSettings.productName = "BuildForgeValidation";
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            foreach (bool development in new[] { true, false })
            {
                string name = development ? "Development" : "Release";
                var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { BuildForgeSetup.BootScenePath, BuildForgeSetup.DevelopmentScenePath },
                    target = BuildTarget.StandaloneWindows64,
                    locationPathName = Path.Combine(Evidence, name, "BuildForgeValidation.exe"),
                    options = development ? BuildOptions.Development : BuildOptions.None
                });
                File.WriteAllText(Path.Combine(Evidence, name + "-build.txt"), result.summary.result + "\nErrors: " + result.summary.totalErrors + "\nWarnings: " + result.summary.totalWarnings + "\n" +
                    string.Join("\n", result.steps.SelectMany(step => step.messages).Where(message => message.type == LogType.Error || message.type == LogType.Warning || message.type == LogType.Exception).Select(message => message.type + ": " + message.content)));
                if (result.summary.result != BuildResult.Succeeded) throw new Exception(name + " player build failed.");
            }
            EditorApplication.Exit(0);
        }
        catch (Exception error) { Fail(error); }
    }

    private static T[] Components<T>(Scene scene) where T : Component => scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();
    private static void ValidateScenes(EditorBuildSettingsScene[] scenes, string name) => Require(scenes.Length >= 2 && scenes[0].enabled && scenes[0].path == BuildForgeSetup.BootScenePath && scenes[1].enabled && scenes[1].path == BuildForgeSetup.DevelopmentScenePath, name + " has enabled bootstrap index 0 and development index 1");
    private static void Guard() { if (!File.Exists(Path.Combine(Application.dataPath, "../BuildForgeValidation.marker"))) throw new InvalidOperationException("Run only in an isolated BuildForgeValidation project."); }
    private static void Require(bool value, string message) { if (!value) throw new Exception(message); File.AppendAllText(Path.Combine(Evidence, "setup.txt"), "PASS " + message + "\n"); }
    private static void Fail(Exception error) { Directory.CreateDirectory(Evidence); File.AppendAllText(Path.Combine(Evidence, "failure.txt"), error + "\n"); GodLog.Warning(error.ToString()); EditorApplication.Exit(1); }
}
