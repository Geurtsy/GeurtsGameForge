// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// EXPERIMENT ONLY. Copy to an isolated project's Assets/Editor; copy the probe outside Editor.
// Require SceneBootstrapOrderingValidation.marker at the project root. Run without -quit:
// -executeMethod SceneBootstrapOrderingValidation.Run
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Geurts.GameForge.God;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Measures temporary scene copies and native Play restoration using generated fixtures only.</summary>
[InitializeOnLoad]
public static class SceneBootstrapOrderingValidation
{
    private const string StateKey = "SceneBootstrapOrderingValidation.State";
    private static State _state;
    private static bool _completing;
    private static readonly int[] _optionSequence = { 1, 1, 0, 0, 3, 3, 2, 2 };

    static SceneBootstrapOrderingValidation()
    {
        EditorApplication.playModeStateChanged -= OnPlayState;
        EditorApplication.playModeStateChanged += OnPlayState;
        EditorApplication.update -= Update;
        EditorApplication.update += Update;
        string path = SessionState.GetString(StateKey, "");
        if (!string.IsNullOrEmpty(path) && File.Exists(path)) _state = JsonUtility.FromJson<State>(File.ReadAllText(path));
    }

    /// <summary>Runs eight actual Play sessions and exits with 0 for all-pass, 2 for measured failures, or 1 for harness failure.</summary>
    public static void Run()
    {
        try
        {
            if (!File.Exists(Path.Combine(Application.dataPath, "../SceneBootstrapOrderingValidation.marker")))
                throw new InvalidOperationException("Missing SceneBootstrapOrderingValidation.marker; use a dedicated disposable validation project.");
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Start the harness in Edit Mode.");
            if (_state != null) throw new InvalidOperationException("An ordering experiment is already recorded as active in this Editor session.");
            for (int index = 0; index < SceneManager.sceneCount; index++)
            {
                Scene scene = SceneManager.GetSceneAt(index);
                if (scene.isDirty || (scene.isLoaded && string.IsNullOrEmpty(scene.path) && scene.rootCount != 0))
                    throw new InvalidOperationException("Initial Editor contains dirty or nonempty untitled work; harness refuses to replace it.");
            }
            string runId = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 8);
            string evidence = Path.GetFullPath(Path.Combine(Application.dataPath, "../Library/SceneBootstrapOrderingValidation", runId));
            Directory.CreateDirectory(evidence);
            _state = new State
            {
                phase = "Preparing",
                evidenceDirectory = evidence,
                statePath = Path.Combine(evidence, "state.json"),
                fixtureRoot = "Assets/_Generated/SceneBootstrapOrderingValidation/" + runId,
                initialSetup = CaptureSetup(),
                originalOptions = (int)EditorSettings.enterPlayModeOptions,
                originalOptionsEnabled = EditorSettings.enterPlayModeOptionsEnabled,
                originalStartScene = AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene),
                unityVersion = Application.unityVersion,
                results = new List<CaseResult>()
            };
            SessionState.SetString(StateKey, _state.statePath);
            ForgeLog.RegisterTopics("SceneLoadingValidation");
            SaveState();
            CreateFixtures();
            BeginCase();
        }
        catch (Exception error) { Fatal(error); }
    }

    private static void CreateFixtures()
    {
        CreateFolder(_state.fixtureRoot);
        Scene saved = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var first = AddMarker(saved, "SavedPrimary", "disk saved value", true, new Vector3(1, 2, 3));
        var peer = AddMarker(saved, "SavedPeer", "same-scene reference", false, new Vector3(4, 5, 6));
        first.Configure(first.MarkerId, first.Value, false, peer);
        SaveFixture(saved, _state.fixtureRoot + "/OriginalSaved.unity");
        first.Configure(first.MarkerId, "UNSAVED saved-scene value", false, peer);
        first.transform.position = new Vector3(7, 8, 9);
        EditorUtility.SetDirty(first);
        EditorSceneManager.MarkSceneDirty(saved);

        Scene clean = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        AddMarker(clean, "CleanPrimary", "clean saved value", true, new Vector3(10, 11, 12));
        SaveFixture(clean, _state.fixtureRoot + "/OriginalClean.unity");

        Scene unloaded = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        AddMarker(unloaded, "UnloadedPrimary", "must remain unloaded", true, new Vector3(13, 14, 15));
        SaveFixture(unloaded, _state.fixtureRoot + "/OriginalUnloaded.unity");
        if (!EditorSceneManager.CloseScene(unloaded, false)) throw new InvalidOperationException("Could not retain unloaded scene placeholder.");

        Scene bootstrap = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        var bootstrapRoot = new GameObject("Generated bootstrap");
        SceneManager.MoveGameObjectToScene(bootstrapRoot, bootstrap);
        bootstrapRoot.AddComponent<SceneBootstrapOrderingProbe>().Configure("Bootstrap", "bootstrap", true);
        _state.bootstrapPath = _state.fixtureRoot + "/Bootstrap.unity";
        SaveFixture(bootstrap, _state.bootstrapPath);
        if (!EditorSceneManager.CloseScene(bootstrap, true)) throw new InvalidOperationException("Could not close generated bootstrap scene.");

        Scene untitled = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        AddMarker(untitled, "UntitledPrimary", "UNSAVED untitled value", true, new Vector3(16, 17, 18));
        AddMarker(untitled, "UntitledInactive", "untitled inactive value", false, new Vector3(19, 20, 21));
        EditorSceneManager.MarkSceneDirty(untitled);
        bool selected = SceneManager.GetActiveScene() == untitled || SceneManager.SetActiveScene(untitled);
        string selectionDetail = "SetActive result=" + selected + ", valid=" + untitled.IsValid() + ", loaded=" + untitled.isLoaded +
            ", scene=" + untitled.handle + ", active=" + SceneManager.GetActiveScene().handle + ", path='" + untitled.path + "'";
        File.WriteAllText(Path.Combine(_state.evidenceDirectory, "untitled-selection.txt"), selectionDetail);
        if (SceneManager.GetActiveScene() != untitled) throw new InvalidOperationException("Cannot select the untitled active fixture: " + selectionDetail);

        _state.expectedSetup = CaptureSetup();
        _state.sourcePaths = _state.expectedSetup.Where(item => !string.IsNullOrEmpty(item.path)).Select(item => item.path).ToArray();
        _state.sourceHashes = _state.sourcePaths.Select(HashFile).ToArray();
        _state.expectedMarkers = CaptureMarkers();
        _state.initialFixtureJson = JsonUtility.ToJson(new SetupEnvelope { scenes = _state.expectedSetup, markers = _state.expectedMarkers });
        File.WriteAllText(Path.Combine(_state.evidenceDirectory, "original-fixture.json"), _state.initialFixtureJson);
        SaveState();
    }

    private static void BeginCase()
    {
        int option = _optionSequence[_state.caseIndex];
        string caseName = "case-" + _state.caseIndex + "-options-" + option;
        string evidence = Path.Combine(_state.evidenceDirectory, caseName);
        Directory.CreateDirectory(evidence);
        _state.currentCaseDirectory = evidence;
        string copyRoot = _state.fixtureRoot + "/" + caseName;
        CreateFolder(copyRoot);
        var copies = new List<string>();
        var originals = new List<string>();
        int activeIndex = -1;
        for (int index = 0; index < SceneManager.sceneCount; index++)
        {
            Scene scene = SceneManager.GetSceneAt(index);
            if (!scene.isLoaded) continue;
            string path = copyRoot + "/PlayCopy-" + copies.Count + ".unity";
            if (!EditorSceneManager.SaveScene(scene, path, true)) throw new InvalidOperationException("SaveAsCopy failed for " + scene.name);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            if (scene == SceneManager.GetActiveScene()) activeIndex = copies.Count;
            copies.Add(path);
            originals.Add(scene.path);
        }
        AssertOriginalsUnchanged("SaveAsCopy");
        if (activeIndex < 0) throw new InvalidOperationException("The original active scene was not included in the copies.");
        var plan = new SceneBootstrapOrderingPlan
        {
            enabled = true,
            bootstrapPath = _state.bootstrapPath,
            originalPaths = originals.ToArray(),
            copyPaths = copies.ToArray(),
            activeCopyIndex = activeIndex,
            evidenceDirectory = evidence,
            markers = _state.expectedMarkers.Select(item => new SceneBootstrapOrderingMarker
            {
                id = item.id, value = item.value, active = item.active, peerId = item.peerId, position = item.position,
                copyIndex = originals.IndexOf(item.scenePath)
            }).ToArray()
        };
        _state.phase = "Entering";
        _state.deadlineUtcTicks = DateTime.UtcNow.AddSeconds(90).Ticks;
        _state.currentFailure = "";
        SessionState.SetString(SceneBootstrapOrderingProbe.PlanKey, JsonUtility.ToJson(plan));
        SessionState.SetBool(SceneBootstrapOrderingProbe.DoneKey, false);
        EditorSettings.enterPlayModeOptionsEnabled = true;
        EditorSettings.enterPlayModeOptions = (EnterPlayModeOptions)option;
        EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(_state.bootstrapPath);
        File.WriteAllText(Path.Combine(evidence, "plan.json"), JsonUtility.ToJson(plan, true));
        SaveState();
        ForgeLog.Info("Scene ordering experiment " + caseName + ": beginning Play with temporary fixture copies.", FORGE_AUDIENCE.DEVELOPER, null, "SceneLoadingValidation");
        EditorApplication.isPlaying = true;
    }

    private static void OnPlayState(PlayModeStateChange change)
    {
        if (_state == null) return;
        if (change == PlayModeStateChange.EnteredPlayMode)
        {
            _state.phase = "Playing";
            SaveState();
        }
        else if (change == PlayModeStateChange.EnteredEditMode && (_state.phase == "Exiting" || _state.phase == "Playing" || _state.phase == "Entering"))
        {
            _state.phase = "Restored";
            SaveState();
        }
    }

    private static void Update()
    {
        if (_state == null || _completing) return;
        try
        {
            if (_state.phase == "Restored") { CompleteCase(); return; }
            if (_state.phase != "Entering" && _state.phase != "Playing" && _state.phase != "Exiting") return;
            if (_state.phase == "Playing" && SessionState.GetBool(SceneBootstrapOrderingProbe.DoneKey, false))
            {
                _state.phase = "Exiting";
                SaveState();
                EditorApplication.isPlaying = false;
            }
            else if (DateTime.UtcNow.Ticks > _state.deadlineUtcTicks)
            {
                _state.currentFailure = "Timed out waiting for actual Play/scene loading; inspect Editor log for a save prompt or unsupported settings.";
                _state.phase = "Exiting";
                SaveState();
                if (EditorApplication.isPlayingOrWillChangePlaymode) EditorApplication.isPlaying = false;
                else { _state.phase = "Restored"; SaveState(); }
            }
        }
        catch (Exception error) { Fatal(error); }
    }

    private static void CompleteCase()
    {
        _completing = true;
        try
        {
            string runtimePath = Path.Combine(_state.currentCaseDirectory, "runtime.json");
            var result = new CaseResult
            {
                caseIndex = _state.caseIndex,
                options = _optionSequence[_state.caseIndex],
                runtime = File.Exists(runtimePath) ? JsonUtility.FromJson<SceneBootstrapOrderingRuntimeResult>(File.ReadAllText(runtimePath)) : null,
                failure = _state.currentFailure,
                evidenceDirectory = _state.currentCaseDirectory
            };
            if (result.runtime == null && string.IsNullOrEmpty(result.failure))
                result.failure = "No runtime result was produced; Play was declined, interrupted or did not enter the configured bootstrap.";
            try { AssertOriginalsUnchanged("Native Play restoration"); result.originalsRestored = true; }
            catch (Exception error) { result.failure += "\n" + error; }
            result.passed = result.originalsRestored && result.runtime != null && result.runtime.passed && string.IsNullOrEmpty(result.failure);
            File.WriteAllText(Path.Combine(_state.currentCaseDirectory, "case-result.json"), JsonUtility.ToJson(result, true));
            _state.results.Add(result);
            _state.caseIndex++;
            SaveState();
            if (!result.originalsRestored)
            {
                // Do not compound failed native restoration with another scene save or replacement.
                Finish("Native restoration failed; remaining scenarios were not run.");
                return;
            }
            if (_state.caseIndex == _optionSequence.Length) Finish("");
            else BeginCase();
        }
        finally { _completing = false; }
    }

    private static void AssertOriginalsUnchanged(string stage)
    {
        string actual = JsonUtility.ToJson(new SetupEnvelope { scenes = CaptureSetup(), markers = CaptureMarkers() });
        File.WriteAllText(Path.Combine(_state.currentCaseDirectory ?? _state.evidenceDirectory, stage.Replace(" ", "-") + ".json"), actual);
        if (actual != _state.initialFixtureJson) throw new InvalidOperationException(stage + " changed scene order, active/loaded state, paths, dirty flags, roots, values or references.");
        for (int index = 0; index < _state.sourcePaths.Length; index++)
            if (HashFile(_state.sourcePaths[index]) != _state.sourceHashes[index])
                throw new InvalidOperationException(stage + " changed original saved scene bytes: " + _state.sourcePaths[index]);
    }

    private static SetupEntry[] CaptureSetup()
    {
        var entries = new List<SetupEntry>();
        for (int index = 0; index < SceneManager.sceneCount; index++)
        {
            Scene scene = SceneManager.GetSceneAt(index);
            entries.Add(new SetupEntry
            {
                path = scene.path, name = scene.name, loaded = scene.isLoaded, active = scene == SceneManager.GetActiveScene(), dirty = scene.isDirty,
                rootNames = scene.isLoaded ? scene.GetRootGameObjects().Select(root => root.name).ToArray() : Array.Empty<string>()
            });
        }
        return entries.ToArray();
    }

    private static MarkerEntry[] CaptureMarkers()
    {
        var markers = new List<MarkerEntry>();
        for (int index = 0; index < SceneManager.sceneCount; index++)
        {
            Scene scene = SceneManager.GetSceneAt(index);
            if (!scene.isLoaded) continue;
            foreach (var marker in scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<SceneBootstrapOrderingProbe>(true)))
                markers.Add(new MarkerEntry
                {
                    id = marker.MarkerId, value = marker.Value, active = marker.gameObject.activeSelf, position = marker.transform.position,
                    peerId = marker.Peer ? marker.Peer.MarkerId : "", scenePath = scene.path
                });
        }
        return markers.OrderBy(item => item.id, StringComparer.Ordinal).ToArray();
    }

    private static SceneBootstrapOrderingProbe AddMarker(Scene scene, string id, string value, bool active, Vector3 position)
    {
        var root = new GameObject(id);
        SceneManager.MoveGameObjectToScene(root, scene);
        root.transform.position = position;
        root.SetActive(active);
        var marker = root.AddComponent<SceneBootstrapOrderingProbe>();
        marker.Configure(id, value, false);
        return marker;
    }

    private static void SaveFixture(Scene scene, string path)
    {
        if (!path.StartsWith(_state.fixtureRoot + "/", StringComparison.Ordinal)) throw new InvalidOperationException("Fixture path escaped this run.");
        if (!EditorSceneManager.SaveScene(scene, path)) throw new InvalidOperationException("Could not save generated fixture " + path);
    }

    private static void CreateFolder(string path)
    {
        string[] segments = path.Split('/');
        string parent = segments[0];
        for (int index = 1; index < segments.Length; index++)
        {
            string current = parent + "/" + segments[index];
            if (!AssetDatabase.IsValidFolder(current) && string.IsNullOrEmpty(AssetDatabase.CreateFolder(parent, segments[index])))
                throw new InvalidOperationException("Could not create generated fixture folder " + current);
            parent = current;
        }
    }

    private static string HashFile(string path)
    {
        using (var algorithm = SHA256.Create()) return Convert.ToBase64String(algorithm.ComputeHash(File.ReadAllBytes(path)));
    }

    private static void SaveState() { File.WriteAllText(_state.statePath, JsonUtility.ToJson(_state, true)); }

    private static void Finish(string reason)
    {
        _state.phase = "Complete";
        _state.completionReason = reason;
        SaveState();
        File.WriteAllText(Path.Combine(_state.evidenceDirectory, "summary.json"), JsonUtility.ToJson(_state, true));
        RestoreEditorSettings();
        bool passed = _state.results.Count == _optionSequence.Length && _state.results.All(item => item.passed);
        ForgeLog.Info("Scene ordering experiment " + (passed ? "PASS" : "FAILED/UNSUPPORTED") + "; evidence: " + _state.evidenceDirectory, FORGE_AUDIENCE.DEVELOPER, null, "SceneLoadingValidation");
        SessionState.EraseString(StateKey);
        _state = null;
        EditorApplication.Exit(passed ? 0 : 2);
    }

    private static void RestoreEditorSettings()
    {
        SessionState.EraseString(SceneBootstrapOrderingProbe.PlanKey);
        SessionState.EraseBool(SceneBootstrapOrderingProbe.DoneKey);
        EditorSettings.enterPlayModeOptions = (EnterPlayModeOptions)_state.originalOptions;
        EditorSettings.enterPlayModeOptionsEnabled = _state.originalOptionsEnabled;
        EditorSceneManager.playModeStartScene = string.IsNullOrEmpty(_state.originalStartScene) ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(_state.originalStartScene);
        // Generated fixture scenes and copies remain as evidence in this disposable project.
        // Never close/save restored dirty scenes merely to report a clean setup.
    }

    private static void Fatal(Exception error)
    {
        string evidence = _state?.evidenceDirectory ?? Path.GetFullPath(Path.Combine(Application.dataPath, "../Library/SceneBootstrapOrderingValidation"));
        Directory.CreateDirectory(evidence);
        File.WriteAllText(Path.Combine(evidence, "harness-failure.txt"), error.ToString());
        ForgeLog.Exception(error, null, "SceneLoadingValidation");
        bool ownedExperiment = _state != null;
        if (ownedExperiment) RestoreEditorSettings();
        SessionState.EraseString(StateKey);
        _state = null;
        // A rejected guard must leave any user's current Editor and unsaved work open.
        if (ownedExperiment) EditorApplication.Exit(1);
    }

    [Serializable]
    private sealed class State
    {
        public string phase, evidenceDirectory, statePath, fixtureRoot, bootstrapPath, originalStartScene, unityVersion;
        public string initialFixtureJson, currentCaseDirectory, currentFailure, completionReason;
        public int originalOptions, caseIndex;
        public bool originalOptionsEnabled;
        public long deadlineUtcTicks;
        public SetupEntry[] initialSetup, expectedSetup;
        public MarkerEntry[] expectedMarkers;
        public string[] sourcePaths, sourceHashes;
        public List<CaseResult> results;
    }

    [Serializable]
    private sealed class SetupEnvelope { public SetupEntry[] scenes; public MarkerEntry[] markers; }

    [Serializable]
    private sealed class SetupEntry
    {
        public string path, name;
        public bool loaded, active, dirty;
        public string[] rootNames;
    }

    [Serializable]
    private sealed class MarkerEntry
    {
        public string id, value, peerId, scenePath;
        public bool active;
        public Vector3 position;
    }

    [Serializable]
    private sealed class CaseResult
    {
        public int caseIndex, options;
        public bool passed, originalsRestored;
        public string failure, evidenceDirectory;
        public SceneBootstrapOrderingRuntimeResult runtime;
    }
}
