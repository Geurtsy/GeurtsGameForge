// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// VALIDATION ONLY: install in Assets/Editor; install the probe outside Editor.
// Require SceneLoadingPlayValidation.marker. Execute Smoke or Run without -quit.
// Never supplies production bridges, loads gameplay in Play, or sets playModeStartScene.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Geurts.GameForge.God;
using Geurts.GameForge.SceneLoading;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Measures the production bootstrap-first Play workflow and native scene restoration.</summary>
[InitializeOnLoad]
public static class SceneLoadingPlayValidation
{
    private const string StateKey = "SceneLoadingPlayValidation.State";
    private static State _state;
    private static bool _completing;
    private static BrickSettingsStore Settings => new BrickSettingsStore(Path.GetFullPath(Path.Combine(Application.dataPath, "../ProjectSettings/GeurtsGameForge")));
    private static string SettingsPath => Path.Combine(Settings.Root, SceneLoadingBrick.PackageId + ".json");
    private static Case Current => _state.cases[_state.index];

    static SceneLoadingPlayValidation()
    {
        EditorApplication.playModeStateChanged -= PlayState;
        EditorApplication.playModeStateChanged += PlayState;
        EditorApplication.update -= Update;
        EditorApplication.update += Update;
        string path = SessionState.GetString(StateKey, "");
        if (!string.IsNullOrEmpty(path) && File.Exists(path)) _state = JsonUtility.FromJson<State>(File.ReadAllText(path));
    }

    /// <summary>Runs the first demanding case with one untitled scene and the current actual reload options.</summary>
    public static void Smoke() => Begin(true);
    /// <summary>Runs all four reload modes twice for each bootstrap state, followed by focused entry/exit cases.</summary>
    public static void Run() => Begin(false);

    private static void Begin(bool smoke)
    {
        try
        {
            if (!File.Exists(Path.GetFullPath(Path.Combine(Application.dataPath, "../SceneLoadingPlayValidation.marker"))))
                throw new InvalidOperationException("Missing SceneLoadingPlayValidation.marker; use a disposable validation project.");
            if (_state != null || EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Start in idle Edit Mode.");
            foreach (Scene scene in Scenes())
                if (scene.isDirty || (scene.isLoaded && string.IsNullOrEmpty(scene.path) && scene.rootCount > 0))
                    throw new InvalidOperationException("Initial dirty or nonempty untitled work is protected; validation refused.");
            string run = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 8);
            string evidence = Path.GetFullPath(Path.Combine(Application.dataPath, "../Library/SceneLoadingPlayValidation", run));
            Directory.CreateDirectory(evidence);
            _state = new State
            {
                smoke = smoke, phase = "Preparing", evidence = evidence, statePath = Path.Combine(evidence, "state.json"),
                fixtureRoot = "Assets/_Generated/SceneLoadingPlayValidation/" + run, unityVersion = Application.unityVersion,
                originalOptions = (int)EditorSettings.enterPlayModeOptions, originalOptionsEnabled = EditorSettings.enterPlayModeOptionsEnabled,
                originalStartScene = AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene),
                settingsExisted = File.Exists(SettingsPath),
                settingsBytes = File.Exists(SettingsPath) ? Convert.ToBase64String(File.ReadAllBytes(SettingsPath)) : "",
                settingsTicks = File.Exists(SettingsPath) ? File.GetLastWriteTimeUtc(SettingsPath).Ticks : 0,
                cases = Cases(smoke), results = new List<Result>(), limitations = new List<string>()
            };
            _state.limitations.Add("Multiple simultaneous untitled fixtures were not tested. On Unity 6000.3.24f1, EditorSceneManager.NewScene(Additive) rejects construction while an unsaved untitled scene is open, and SceneManager.CreateScene cannot be used in Edit Mode. Mixed fixtures contain one untitled scene.");
            SessionState.SetString(StateKey, _state.statePath);
            ForgeLog.RegisterTopics("SceneLoadingValidation");
            Save();
            BeginCase();
        }
        catch (Exception error) { Fatal(error); }
    }

    private static Case[] Cases(bool smoke)
    {
        if (smoke) return new[] { new Case { mode = "Absent", options = (int)EditorSettings.enterPlayModeOptions, optionsEnabled = EditorSettings.enterPlayModeOptionsEnabled } };
        var result = new List<Case>();
        foreach (int option in new[] { 1, 0, 3, 2 })
            foreach (string mode in new[] { "Absent", "Open", "Dirty", "Active" })
                for (int repeat = 0; repeat < 2; repeat++) result.Add(new Case { mode = mode, options = option, repeat = repeat, optionsEnabled = option != 0 });
        foreach (int option in new[] { 1, 0, 3, 2 }) result.Add(new Case { mode = "BootstrapOnly", options = option, optionsEnabled = option != 0 });
        foreach (string mode in new[] { "Disabled", "Canceled", "StopDuringBootstrap" }) result.Add(new Case { mode = mode, options = 1, optionsEnabled = true });
        return result.ToArray();
    }

    private static void BeginCase()
    {
        _state.caseDirectory = Path.Combine(_state.evidence, "case-" + _state.index.ToString("D2") + "-" + Current.mode + "-options-" + Current.options);
        Directory.CreateDirectory(_state.caseDirectory);
        if (Current.repeat == 0) CreateFixtures();
        EditorSettings.enterPlayModeOptions = (EnterPlayModeOptions)Current.options;
        EditorSettings.enterPlayModeOptionsEnabled = Current.optionsEnabled;
        _state.appliedOptions = (int)EditorSettings.enterPlayModeOptions;
        _state.appliedOptionsEnabled = EditorSettings.enterPlayModeOptionsEnabled;
        int effectiveRequested = Current.optionsEnabled ? Current.options : 0;
        int effectiveApplied = _state.appliedOptionsEnabled ? _state.appliedOptions : 0;
        if (effectiveApplied != effectiveRequested)
            throw new InvalidOperationException("Unity did not apply the requested effective reload mode before Play. Requested options=" + Current.options
                + ", enabled=" + Current.optionsEnabled + "; actual options=" + _state.appliedOptions + ", enabled=" + _state.appliedOptionsEnabled + ".");
        _state.expected = Capture();
        _state.files = _state.fixturePaths.Select(path => new FileState { path = path, hash = Hash(path), ticks = File.GetLastWriteTimeUtc(path).Ticks }).ToArray();
        _state.settingsHash = Hash(SettingsPath);
        _state.otherSettings = OtherSettings();
        _state.playCopyPaths = PlayCopyPaths();
        _state.caseStartScene = AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene);
        _state.failure = "";
        _state.phase = "Entering";
        _state.enteredPlay = _state.cancelObserved = false;
        _state.runtime = null;
        _state.idleSince = 0;
        _state.deadline = DateTime.UtcNow.AddSeconds(90).Ticks;
        SessionState.SetString(SceneLoadingPlayValidationProbe.PlanKey, JsonUtility.ToJson(new SceneLoadingPlayProbePlan
        { enabled = true, evidenceDirectory = _state.caseDirectory, stopDuringBootstrap = Current.mode == "StopDuringBootstrap" }));
        EditorApplication.playModeStateChanged -= CancelEntry;
        if (Current.mode == "Canceled") EditorApplication.playModeStateChanged += CancelEntry;
        File.WriteAllText(Path.Combine(_state.caseDirectory, "before.json"), JsonUtility.ToJson(_state.expected, true));
        Save();
        ForgeLog.Info("SCENE_LOADING_PLAY_VALIDATION beginning case " + _state.index + "/" + _state.cases.Length + " " + Current.mode + " options=" + Current.options,
            FORGE_AUDIENCE.DEVELOPER, null, "SceneLoadingValidation");
        EditorApplication.isPlaying = true;
    }

    private static void CreateFixtures()
    {
        foreach (Scene scene in Scenes())
            if (scene.isDirty && !Owned(scene)) throw new InvalidOperationException("Refusing to replace dirty work outside this generated run.");
        string folder = _state.fixtureRoot + "/Setup-" + _state.index.ToString("D2");
        Folder(folder);
        var paths = new List<string>();
        bool only = Current.mode == "BootstrapOnly", disabled = Current.mode == "Disabled";
        Scene primary = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        if (!only)
        {
            var saved = AddPair(primary, "Saved", "saved disk", new Vector3(1, 2, 3));
            SaveFixture(primary, folder + "/Saved.unity", paths);
            if (!disabled)
            {
                saved.Configure(saved.Id, "UNSAVED saved scene", false, saved.Peer);
                saved.transform.position = new Vector3(7, 8, 9);
                EditorUtility.SetDirty(saved);
                EditorSceneManager.MarkSceneDirty(primary);
                Scene clean = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                AddPair(clean, "Clean", "clean saved", new Vector3(10, 11, 12));
                SaveFixture(clean, folder + "/Clean.unity", paths);
                Scene unloaded = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                AddPair(unloaded, "Unloaded", "must remain unloaded", new Vector3(13, 14, 15));
                SaveFixture(unloaded, folder + "/Unloaded.unity", paths);
                if (!EditorSceneManager.CloseScene(unloaded, false)) throw new InvalidOperationException("Cannot retain an unloaded placeholder.");
            }
        }
        Scene bootstrap = only ? primary : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        var boot = AddPair(bootstrap, "Bootstrap", "bootstrap disk", new Vector3(20, 21, 22), true);
        var forge = boot.gameObject.AddComponent<ForgeBootstrap>();
        var serialized = new SerializedObject(forge);
        serialized.FindProperty("_loadOnStart").boolValue = false;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        _state.bootstrapPath = folder + "/Bootstrap.unity";
        SaveFixture(bootstrap, _state.bootstrapPath, paths);
        if (Current.mode == "Dirty" || Current.mode == "Active")
        {
            boot.Configure(boot.Id, "UNSAVED bootstrap scene", true, boot.Peer);
            EditorUtility.SetDirty(boot);
            EditorSceneManager.MarkSceneDirty(bootstrap);
        }
        Scene player = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        AddPair(player, "PlayerStarting", "player destination must not replace Editor intent", new Vector3(30, 31, 32));
        string playerPath = folder + "/PlayerStarting.unity";
        SaveFixture(player, playerPath, paths);
        EditorSceneManager.CloseScene(player, true);
        if (!(only || Current.mode == "Open" || Current.mode == "Dirty" || Current.mode == "Active"))
            EditorSceneManager.CloseScene(bootstrap, true);
        if (!only && !disabled)
        {
            Scene first = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            AddPair(first, "UntitledA", "UNSAVED untitled A", new Vector3(40, 41, 42));
            EditorSceneManager.MarkSceneDirty(first);
            SetActive(Current.mode == "Active" ? bootstrap : first);
        }
        else SetActive(only ? bootstrap : primary);
        var settings = new SceneLoadingSettings { bootstrapScenePath = _state.bootstrapPath, startingDestinationId = "player-start", operationTimeoutSeconds = 30 };
        settings.presentationDefaults.transition = SCENE_TRANSITION.NONE;
        settings.presentationDefaults.loadingScreenEnabled = false;
        settings.presentationDefaults.inputBlocking = SCENE_INPUT_BLOCKING.NONE;
        settings.destinations.Add(new SceneDestination { id = "player-start", mainScenePath = playerPath, scenePaths = new List<string> { playerPath } });
        Settings.Save(SceneLoadingBrick.PackageId, settings);
        Settings.SetEnabled(SceneLoadingBrick.PackageId, !disabled);
        _state.fixturePaths = paths.ToArray();
    }

    private static SceneLoadingPlayValidationProbe AddPair(Scene scene, string id, string value, Vector3 position, bool bootstrap = false)
    {
        var root = new GameObject(id + "Primary");
        SceneManager.MoveGameObjectToScene(root, scene);
        root.transform.position = position;
        var marker = root.AddComponent<SceneLoadingPlayValidationProbe>();
        var peerRoot = new GameObject(id + "Inactive");
        SceneManager.MoveGameObjectToScene(peerRoot, scene);
        peerRoot.SetActive(false);
        peerRoot.transform.position = position + Vector3.one;
        var peer = peerRoot.AddComponent<SceneLoadingPlayValidationProbe>();
        peer.Configure(id + "Inactive", value + " inactive", bootstrap, marker);
        marker.Configure(id + "Primary", value, bootstrap, peer);
        return marker;
    }

    private static void PlayState(PlayModeStateChange change)
    {
        if (_state == null) return;
        if (change == PlayModeStateChange.EnteredPlayMode) { _state.phase = "Playing"; _state.enteredPlay = true; Save(); }
        else if (change == PlayModeStateChange.EnteredEditMode && (_state.phase == "Entering" || _state.phase == "Playing" || _state.phase == "Exiting"))
        { _state.phase = "Restored"; _state.restoreAfter = DateTime.UtcNow.AddSeconds(.5).Ticks; Save(); }
    }
    private static void CancelEntry(PlayModeStateChange change)
    {
        if (_state == null || Current.mode != "Canceled" || change != PlayModeStateChange.ExitingEditMode) return;
        _state.cancelObserved = true;
        _state.restoreAfter = DateTime.UtcNow.AddSeconds(.5).Ticks;
        Save();
        EditorApplication.isPlaying = false;
    }
    private static void Update()
    {
        if (_state == null || _completing) return;
        try
        {
            long now = DateTime.UtcNow.Ticks;
            if (_state.phase == "Restored" && now >= _state.restoreAfter) { CompleteCase(); return; }
            if (_state.phase == "Entering" && _state.cancelObserved && !EditorApplication.isPlayingOrWillChangePlaymode && now >= _state.restoreAfter)
            { _state.phase = "Restored"; Save(); return; }
            if (_state.phase == "Playing")
            {
                if (Current.mode == "StopDuringBootstrap" && SceneLoadingPlayValidationProbe.BootstrapHookEntered) { StopPlay(false); return; }
                bool idle = Current.mode == "Disabled" || (SceneLoadingRuntime.BootstrapReady && SceneLoadingRuntime.Service != null && !SceneLoadingRuntime.Service.Busy);
                if (idle)
                {
                    if (_state.idleSince == 0) _state.idleSince = now;
                    if (now - _state.idleSince > TimeSpan.FromSeconds(.7).Ticks) { StopPlay(true); return; }
                }
                else _state.idleSince = 0;
            }
            if ((_state.phase == "Entering" || _state.phase == "Playing" || _state.phase == "Exiting") && now > _state.deadline)
            {
                _state.failure = "Timed out waiting for production startup/restoration. " + SceneLoadingRuntime.Describe();
                if (EditorApplication.isPlaying) StopPlay(false);
                else if (EditorApplication.isPlayingOrWillChangePlaymode) EditorApplication.isPlaying = false;
                else { _state.phase = "Restored"; _state.restoreAfter = now; Save(); }
            }
        }
        catch (Exception error) { Fatal(error); }
    }
    private static void StopPlay(bool mutate)
    {
        _state.runtime = SceneLoadingPlayValidationProbe.Capture();
        File.WriteAllText(Path.Combine(_state.caseDirectory, "runtime-before-stop.json"), JsonUtility.ToJson(_state.runtime, true));
        if (mutate)
            foreach (var marker in UnityEngine.Object.FindObjectsByType<SceneLoadingPlayValidationProbe>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                marker.Configure(marker.Id, "RUNTIME MUTATION " + marker.Value, marker.IsBootstrap, marker.Peer);
                marker.gameObject.name += " runtime";
                marker.transform.position += new Vector3(100, 200, 300);
            }
        _state.phase = "Exiting";
        _state.deadline = DateTime.UtcNow.AddSeconds(30).Ticks;
        Save();
        EditorApplication.isPlaying = false;
    }

    private static void CompleteCase()
    {
        _completing = true;
        try
        {
            EditorApplication.playModeStateChanged -= CancelEntry;
            SceneLoadingPlayValidationProbe.EndObservation();
            var result = new Result
            {
                mode = Current.mode, options = Current.options, optionsEnabled = Current.optionsEnabled, repeat = Current.repeat,
                appliedOptions = _state.appliedOptions, appliedOptionsEnabled = _state.appliedOptionsEnabled,
                restoredOptions = (int)EditorSettings.enterPlayModeOptions, restoredOptionsEnabled = EditorSettings.enterPlayModeOptionsEnabled,
                runtime = _state.runtime, failure = _state.failure, evidence = _state.caseDirectory
            };
            Snapshot after = Capture();
            File.WriteAllText(Path.Combine(_state.caseDirectory, "after.json"), JsonUtility.ToJson(after, true));
            result.restored = JsonUtility.ToJson(after) == JsonUtility.ToJson(_state.expected);
            Check(result, "Native restoration preserves ordered paths, dirty/loaded/active state, roots, values, transforms and references", result.restored);
            foreach (FileState file in _state.files)
            {
                Check(result, "Original scene bytes unchanged: " + file.path, File.Exists(file.path) && Hash(file.path) == file.hash);
                Check(result, "Original scene timestamp unchanged: " + file.path, File.Exists(file.path) && File.GetLastWriteTimeUtc(file.path).Ticks == file.ticks);
            }
            Check(result, "Scene settings unchanged during Play", Hash(SettingsPath) == _state.settingsHash);
            Check(result, "Unrelated ProjectSettings unchanged", OtherSettings().SequenceEqual(_state.otherSettings));
            Check(result, "Actual Enter Play Mode options retained: requested=" + Current.options + "/enabled=" + Current.optionsEnabled
                + ", applied=" + result.appliedOptions + "/enabled=" + result.appliedOptionsEnabled
                + ", restored=" + result.restoredOptions + "/enabled=" + result.restoredOptionsEnabled,
                result.restoredOptions == result.appliedOptions && result.restoredOptionsEnabled == result.appliedOptionsEnabled
                && (result.restoredOptionsEnabled ? result.restoredOptions : 0) == (Current.optionsEnabled ? Current.options : 0));
            Check(result, "Original playModeStartScene restored", AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene) == _state.caseStartScene);
            Check(result, "Temporary Play copy files and folders returned to their exact pre-case path set", PlayCopyPaths().SequenceEqual(_state.playCopyPaths));
            Check(result, "Production Play journal removed", !File.Exists(Path.GetFullPath(Path.Combine(Application.dataPath, "../Library/GeurtsSceneLoading/PlaySession.json"))));
            Check(result, "Production Play SessionState cleared", string.IsNullOrEmpty(SessionState.GetString("Geurts.GameForge.SceneLoading.PlaySession", "")));
            Check(result, "Production Editor scene bridges released", SceneLoadingEditorBridge.CanLoad == null && SceneLoadingEditorBridge.Load == null
                && SceneLoadingEditorBridge.ToRuntimePath == null && SceneLoadingEditorBridge.ToLogicalPath == null
                && SceneLoadingEditorBridge.OpenDestination == null && SceneLoadingEditorBridge.RestoreOpenSetup == null);
            if (Current.mode == "Canceled") Check(result, "Canceled entry never reached Play", _state.cancelObserved && !_state.enteredPlay);
            else ValidateRuntime(result);
            result.passed = string.IsNullOrEmpty(result.failure) && result.checks.All(item => item.passed);
            _state.results.Add(result);
            File.WriteAllText(Path.Combine(_state.caseDirectory, "result.json"), JsonUtility.ToJson(result, true));
            ForgeLog.Info("SCENE_LOADING_PLAY_VALIDATION case " + _state.index + " " + (result.passed ? "PASS" : "FAIL"), FORGE_AUDIENCE.DEVELOPER, null, "SceneLoadingValidation");
            _state.index++;
            Save();
            if (!result.restored) { Finish("Native restoration failed; no further fixture replacement attempted."); return; }
            if (!result.passed) { Finish("Stopped at the first failing production case; inspect its evidence before extending the matrix."); return; }
            if (_state.index == _state.cases.Length) Finish("");
            else BeginCase();
        }
        finally { _completing = false; }
    }

    private static void ValidateRuntime(Result result)
    {
        var runtime = result.runtime;
        Check(result, "Actual Play entered with probe evidence", _state.enteredPlay && runtime != null);
        if (runtime == null) return;
        if (Current.mode == "Disabled")
        {
            Check(result, "Disabled brick leaves service stopped", !runtime.serviceAvailable && !runtime.bootstrapReadinessEntered);
            Check(result, "Disabled brick preserves native scene selection", Identities(runtime.currentScenes).SequenceEqual(Identities(_state.expected.scenes)));
            return;
        }
        Check(result, "BeforeSceneLoad contains exactly the bootstrap entry, before native activation completes",
            runtime.beforeSceneLoad != null && runtime.beforeSceneLoad.Length == 1 && runtime.beforeSceneLoad[0].logicalPath == _state.bootstrapPath);
        Check(result, "Only bootstrap loaded at readiness entry", runtime.bootstrapReadinessEntered && OnlyBootstrap(runtime.atBootstrapReadiness));
        Check(result, "No gameplay Awake/OnEnable/Start before BootstrapReady", runtime.earlyGameplayCallbacks == 0);
        Check(result, "No gameplay deserialization observed after subsystem registration before bootstrap readiness", runtime.earlyGameplayDeserializationAfterSubsystem == 0);
        if (Current.mode == "StopDuringBootstrap")
        {
            Check(result, "Stop interrupted bootstrap before gameplay or readiness completion", !runtime.bootstrapReady && runtime.gameplayAwakeIds.Count == 0);
            string live = Path.Combine(_state.caseDirectory, "runtime-live.json");
            if (File.Exists(live)) result.bootstrapCancellationObserved = JsonUtility.FromJson<SceneLoadingPlayProbeResult>(File.ReadAllText(live)).bootstrapCancellationObserved;
            Check(result, "Stopping Play canceled the running bootstrap readiness hook", result.bootstrapCancellationObserved);
            return;
        }
        Check(result, "Only bootstrap loaded when readiness hook returned", runtime.bootstrapReady && OnlyBootstrap(runtime.beforeBootstrapReadinessReturns));
        Check(result, "Production startup completed without a host error", !runtime.startupPending && string.IsNullOrEmpty(runtime.startupError));
        // Unloaded Editor entries are retained metadata, never runtime content or visible Play placeholders.
        // Their exact order and loaded=false state are still compared after native Edit restoration.
        var expected = _state.expected.scenes.Where(scene => scene.loaded);
        if (!expected.Any(scene => scene.path == _state.bootstrapPath))
            expected = expected.Concat(new[] { new SceneLoadingPlayScene { path = _state.bootstrapPath, fixtureId = "BootstrapPrimary", loaded = true } });
        Check(result, "Runtime order preserves loaded originals and appends an absent bootstrap", Identities(runtime.currentScenes).SequenceEqual(Identities(expected)));
        foreach (var unloaded in _state.expected.scenes.Where(scene => !scene.loaded))
            Check(result, "Original unloaded scene never entered runtime: " + unloaded.path,
                !runtime.currentScenes.Any(scene => scene.path == unloaded.path || scene.logicalPath == unloaded.path));
        Check(result, "Unloaded fixture never ran gameplay callbacks or readiness",
            !runtime.gameplayAwakeIds.Any(id => id.StartsWith("Unloaded", StringComparison.Ordinal))
            && !(runtime.events ?? Array.Empty<string>()).Any(entry => entry.Contains("\tUnloaded")));
        var active = runtime.currentScenes.FirstOrDefault(scene => scene.active);
        Check(result, "Original active scene intent retained in Play", active != null && Identity(active) == Identity(_state.expected.scenes.First(scene => scene.active)));
        foreach (var scene in _state.expected.scenes.Where(scene => scene.loaded))
        {
            var actual = runtime.currentScenes.FirstOrDefault(item => item.fixtureId == scene.fixtureId);
            Check(result, "Expected scene loaded: " + scene.fixtureId, actual != null && actual.loaded);
            if (actual == null) continue;
            Check(result, "Dirty/untitled copied and clean saved identity retained: " + scene.fixtureId,
                scene.dirty || string.IsNullOrEmpty(scene.path) ? !string.IsNullOrEmpty(actual.path) && actual.path != scene.path : actual.path == scene.path);
            if (!string.IsNullOrEmpty(scene.path)) Check(result, "Original logical identity: " + scene.fixtureId, actual.logicalPath == scene.path);
        }
        var untitled = runtime.currentScenes.Where(scene => scene.fixtureId.StartsWith("Untitled", StringComparison.Ordinal)).Select(scene => scene.path).ToArray();
        Check(result, "Untitled runtime identities are unique", untitled.Distinct().Count() == untitled.Length);
        foreach (var marker in _state.expected.markers)
        {
            var actual = runtime.currentMarkers.FirstOrDefault(item => item.id == marker.id);
            Check(result, "Copied fixture values, active roots and references: " + marker.id, actual != null && MarkerValue(actual) == MarkerValue(marker));
            if (marker.active && !marker.id.StartsWith("Bootstrap", StringComparison.Ordinal))
                Check(result, "Gameplay Awake executed exactly once: " + marker.id, runtime.gameplayAwakeIds.Count(id => id == marker.id) == 1);
        }
        Check(result, "Editor intent overrides configured player starting destination", !runtime.currentMarkers.Any(marker => marker.id.StartsWith("PlayerStarting", StringComparison.Ordinal)));
    }

    private static string MarkerValue(SceneLoadingPlayMarker marker) => marker.id + "|" + marker.value + "|" + marker.peerId + "|" + marker.rootName + "|" + marker.active + "|" + marker.position.ToString("R");
    private static bool OnlyBootstrap(SceneLoadingPlayScene[] scenes) => scenes != null && scenes.Count(scene => scene.loaded) == 1 && scenes.Single(scene => scene.loaded).logicalPath == _state.bootstrapPath;
    private static string Identity(SceneLoadingPlayScene scene) => scene.loaded ? scene.fixtureId : scene.path;
    private static IEnumerable<string> Identities(IEnumerable<SceneLoadingPlayScene> scenes) => scenes.Select(scene => Identity(scene) + ":" + scene.loaded);
    private static Snapshot Capture() => new Snapshot { scenes = SceneLoadingPlayValidationProbe.CaptureScenes(), markers = SceneLoadingPlayValidationProbe.CaptureMarkers() };
    private static IEnumerable<Scene> Scenes() => Enumerable.Range(0, SceneManager.sceneCount).Select(SceneManager.GetSceneAt);
    private static void Check(Result result, string name, bool passed) => result.checks.Add(new CheckResult { name = name, passed = passed });
    private static bool Owned(Scene scene) => !string.IsNullOrEmpty(scene.path) ? scene.path.StartsWith(_state.fixtureRoot + "/", StringComparison.Ordinal)
        : scene.isLoaded && scene.rootCount > 0 && scene.GetRootGameObjects().All(root => root.GetComponent<SceneLoadingPlayValidationProbe>());
    private static void SetActive(Scene scene)
    {
        if (SceneManager.GetActiveScene() != scene) SceneManager.SetActiveScene(scene);
        if (SceneManager.GetActiveScene() != scene) throw new InvalidOperationException("Cannot select the fixture active scene.");
    }
    private static void SaveFixture(Scene scene, string path, List<string> paths)
    {
        if (!path.StartsWith(_state.fixtureRoot + "/", StringComparison.Ordinal) || !EditorSceneManager.SaveScene(scene, path)) throw new InvalidOperationException("Cannot save generated fixture " + path);
        paths.Add(path);
    }
    private static void Folder(string path)
    {
        string[] parts = path.Split('/');
        string parent = parts[0];
        for (int index = 1; index < parts.Length; index++)
        {
            string current = parent + "/" + parts[index];
            if (!AssetDatabase.IsValidFolder(current) && string.IsNullOrEmpty(AssetDatabase.CreateFolder(parent, parts[index]))) throw new InvalidOperationException("Cannot create " + current);
            parent = current;
        }
    }
    private static string Hash(string path) { using (var sha = SHA256.Create()) return Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(path))); }
    private static string[] OtherSettings()
    {
        string root = Path.GetFullPath(Path.Combine(Application.dataPath, "../ProjectSettings"));
        return Directory.GetFiles(root, "*", SearchOption.AllDirectories)
            .Where(path => !string.Equals(path, SettingsPath, StringComparison.OrdinalIgnoreCase) && Path.GetFileName(path) != "EditorSettings.asset")
            .OrderBy(path => path, StringComparer.Ordinal).Select(path => path + ":" + Hash(path)).ToArray();
    }
    private static string[] PlayCopyPaths()
    {
        string root = Path.GetFullPath(Path.Combine(Application.dataPath, "_Generated/GeurtsSceneLoadingPlay"));
        var paths = new List<string>();
        if (Directory.Exists(root))
        {
            paths.Add(root);
            paths.AddRange(Directory.GetDirectories(root, "*", SearchOption.AllDirectories));
            paths.AddRange(Directory.GetFiles(root, "*", SearchOption.AllDirectories));
        }
        if (File.Exists(root + ".meta")) paths.Add(root + ".meta");
        return paths.OrderBy(path => path, StringComparer.Ordinal).ToArray();
    }
    private static void Save() => File.WriteAllText(_state.statePath, JsonUtility.ToJson(_state, true));
    private static void Finish(string reason)
    {
        _state.phase = "Complete"; _state.completionReason = reason;
        RestoreHarnessSettings();
        Save();
        File.WriteAllText(Path.Combine(_state.evidence, "summary.json"), JsonUtility.ToJson(_state, true));
        bool passed = _state.results.Count == _state.cases.Length && _state.results.All(result => result.passed);
        ForgeLog.Info("SCENE_LOADING_PLAY_VALIDATION " + (passed ? "PASS " : "FAIL ") + _state.evidence, FORGE_AUDIENCE.DEVELOPER, null, "SceneLoadingValidation");
        SessionState.EraseString(StateKey); _state = null;
        EditorApplication.Exit(passed ? 0 : 2);
    }
    private static void RestoreHarnessSettings()
    {
        EditorApplication.playModeStateChanged -= CancelEntry;
        SessionState.EraseString(SceneLoadingPlayValidationProbe.PlanKey);
        EditorSettings.enterPlayModeOptions = (EnterPlayModeOptions)_state.originalOptions;
        EditorSettings.enterPlayModeOptionsEnabled = _state.originalOptionsEnabled;
        if (_state.settingsExisted)
        {
            File.WriteAllBytes(SettingsPath, Convert.FromBase64String(_state.settingsBytes));
            File.SetLastWriteTimeUtc(SettingsPath, new DateTime(_state.settingsTicks, DateTimeKind.Utc));
        }
        else if (File.Exists(SettingsPath)) File.Delete(SettingsPath);
        // Restoring playModeStartScene belongs to production and is measured above, never repaired by this harness.
        // Restored dirty fixture scenes remain intact as evidence and are never saved on exit.
    }
    private static void Fatal(Exception error)
    {
        ForgeLog.RegisterTopics("SceneLoadingValidation");
        ForgeLog.Exception(error, null, "SceneLoadingValidation");
        if (_state == null) return;
        File.WriteAllText(Path.Combine(_state.evidence, "harness-failure.txt"), error.ToString());
        RestoreHarnessSettings(); SessionState.EraseString(StateKey); _state = null;
        EditorApplication.Exit(1);
    }
    [Serializable] private sealed class State
    {
        public string phase, evidence, statePath, fixtureRoot, unityVersion, originalStartScene, settingsBytes, caseDirectory, bootstrapPath, settingsHash, caseStartScene, failure, completionReason;
        public bool smoke, originalOptionsEnabled, settingsExisted, enteredPlay, cancelObserved, appliedOptionsEnabled;
        public int originalOptions, index, appliedOptions;
        public long settingsTicks, deadline, restoreAfter, idleSince;
        public Case[] cases;
        public string[] fixturePaths, otherSettings, playCopyPaths;
        public FileState[] files;
        public Snapshot expected;
        public SceneLoadingPlayProbeResult runtime;
        public List<Result> results;
        public List<string> limitations;
    }
    [Serializable] private sealed class Case { public string mode; public int options, repeat; public bool optionsEnabled; }
    [Serializable] private sealed class FileState { public string path, hash; public long ticks; }
    [Serializable] private sealed class Snapshot { public SceneLoadingPlayScene[] scenes; public SceneLoadingPlayMarker[] markers; }
    [Serializable] private sealed class CheckResult { public string name; public bool passed; }
    [Serializable] private sealed class Result
    {
        public string mode, evidence, failure;
        public int options, repeat, appliedOptions, restoredOptions;
        public bool passed, restored, bootstrapCancellationObserved, optionsEnabled, appliedOptionsEnabled, restoredOptionsEnabled;
        public SceneLoadingPlayProbeResult runtime;
        public List<CheckResult> checks = new List<CheckResult>();
    }
}
