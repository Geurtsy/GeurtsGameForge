// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// EXPERIMENT ONLY. Copy to the isolated validation project's Assets, outside Editor.
// The matching Editor harness creates every scene used by this probe.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

/// <summary>Fixture component that measures actual scene loading and component callback ordering.</summary>
public sealed class SceneBootstrapOrderingProbe : MonoBehaviour, ISerializationCallbackReceiver
{
    public const string PlanKey = "SceneBootstrapOrderingValidation.Plan";
    public const string DoneKey = "SceneBootstrapOrderingValidation.Done";

    [SerializeField, Tooltip("Unique generated fixture marker; never installed in production scenes.")]
    private string _markerId;
    [SerializeField, Tooltip("Fixture value changed after saving to test dirty-scene copies.")]
    private string _value;
    [SerializeField, Tooltip("True only on the generated bootstrap fixture.")]
    private bool _bootstrap;
    [SerializeField, Tooltip("Another generated marker in the same scene, testing reference preservation.")]
    private SceneBootstrapOrderingProbe _peer;

    private static readonly object _logLock = new object();
    private static SceneBootstrapOrderingPlan _plan;
    private static int _running;
    private static int _ready;
    private static int _sequence;
    private static int _earlyGameplayCallbacks;
    private static int _earlyGameplayDeserialization;
    private static bool _onlyBootstrapBeforeSceneLoad;
    private static readonly List<string> _callbacks = new List<string>();

    public string MarkerId => _markerId;
    public string Value => _value;
    public SceneBootstrapOrderingProbe Peer => _peer;

    /// <summary>Configures a generated fixture before it is saved by the Editor harness.</summary>
    public void Configure(string markerId, string value, bool bootstrap, SceneBootstrapOrderingProbe peer = null)
    {
        _markerId = markerId;
        _value = value;
        _bootstrap = bootstrap;
        _peer = peer;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetProbe()
    {
        Volatile.Write(ref _running, 0);
        Volatile.Write(ref _ready, 0);
        _sequence = 0;
        _earlyGameplayCallbacks = 0;
        _earlyGameplayDeserialization = 0;
        _onlyBootstrapBeforeSceneLoad = false;
        _callbacks.Clear();
        _plan = null;
#if UNITY_EDITOR
        string json = SessionState.GetString(PlanKey, "");
        if (!string.IsNullOrEmpty(json)) _plan = JsonUtility.FromJson<SceneBootstrapOrderingPlan>(json);
        if (_plan == null || !_plan.enabled) return;
        SessionState.SetBool(DoneKey, false);
        Directory.CreateDirectory(_plan.evidenceDirectory);
        File.WriteAllText(EventPath, "sequence\tutcTicks\tthread\tevent\tmarker\tready\tpath\tvalue\n");
        Volatile.Write(ref _running, 1);
        Record("SubsystemRegistration", "", "", "");
#endif
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ObserveInitialScenes()
    {
        if (Volatile.Read(ref _running) == 0) return;
        string[] paths = Enumerable.Range(0, SceneManager.sceneCount).Select(index => SceneManager.GetSceneAt(index).path).ToArray();
        _onlyBootstrapBeforeSceneLoad = paths.Length == 1 && paths[0] == _plan.bootstrapPath;
        Record("BeforeSceneLoad", "", string.Join(";", paths), "count=" + paths.Length);
    }

    private void Awake() { ObserveCallback("Awake"); }
    private void OnEnable() { ObserveCallback("OnEnable"); }

    private IEnumerator Start()
    {
        ObserveCallback("Start");
        if (Volatile.Read(ref _running) == 0 || !_bootstrap) yield break;
#if UNITY_EDITOR
        // A deliberately asynchronous bootstrap exposes premature gameplay startup.
        yield return null;
        yield return null;
        Volatile.Write(ref _ready, 1);
        Record("BootstrapReady", _markerId, gameObject.scene.path, _value);
        for (int index = 0; index < _plan.copyPaths.Length; index++)
        {
            AsyncOperation operation = null;
            Exception failure = null;
            try
            {
                Record("LoadRequested", "", _plan.copyPaths[index], _plan.originalPaths[index]);
                operation = EditorSceneManager.LoadSceneAsyncInPlayMode(_plan.copyPaths[index], new LoadSceneParameters(LoadSceneMode.Additive));
                if (operation == null) throw new InvalidOperationException("Unity returned no scene load operation.");
            }
            catch (Exception error) { failure = error; }
            if (failure != null) { Complete(failure); yield break; }
            while (!operation.isDone) yield return null;
            Record("LoadCompleted", "", _plan.copyPaths[index], _plan.originalPaths[index]);
        }
        yield return null;
        yield return null;
        try
        {
            Scene intendedActive = SceneManager.GetSceneByPath(_plan.copyPaths[_plan.activeCopyIndex]);
            if (!SceneManager.SetActiveScene(intendedActive)) throw new InvalidOperationException("Could not select the mapped active scene.");
            var allMarkers = FindObjectsByType<SceneBootstrapOrderingProbe>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (SceneBootstrapOrderingMarker expected in _plan.markers)
            {
                var actual = allMarkers.SingleOrDefault(item => item._markerId == expected.id);
                if (!actual) throw new InvalidOperationException("Missing or duplicated runtime marker " + expected.id);
                if (actual._value != expected.value || actual.gameObject.activeSelf != expected.active || actual.transform.position != expected.position)
                    throw new InvalidOperationException("Runtime copy lost unsaved marker state: " + expected.id);
                if (actual.gameObject.scene.path != _plan.copyPaths[expected.copyIndex])
                    throw new InvalidOperationException("Runtime marker has wrong mapped scene path: " + expected.id);
                if ((actual._peer ? actual._peer._markerId : "") != expected.peerId)
                    throw new InvalidOperationException("Runtime copy lost same-scene reference: " + expected.id);
                if (expected.active)
                {
                    foreach (string callback in new[] { "Awake", "OnEnable", "Start" })
                        if (_callbacks.Count(entry => entry == expected.id + ":" + callback) != 1)
                            throw new InvalidOperationException("Expected exactly one " + callback + " for " + expected.id);
                }
                else if (_callbacks.Any(entry => entry.StartsWith(expected.id + ":", StringComparison.Ordinal)))
                    throw new InvalidOperationException("Initially inactive marker unexpectedly initialized: " + expected.id);
            }
            if (SceneManager.sceneCount != _plan.copyPaths.Length + 1)
                throw new InvalidOperationException("Unexpected runtime scene count; original or unloaded scenes may have been retained.");
            if (!SceneManager.GetSceneByPath(_plan.bootstrapPath).isLoaded)
                throw new InvalidOperationException("Bootstrap did not remain loaded.");
            if (SceneManager.GetActiveScene().path != _plan.copyPaths[_plan.activeCopyIndex])
                throw new InvalidOperationException("Mapped active scene intent was not retained.");
            // Native Editor restoration must recover original state despite runtime mutations.
            foreach (var marker in allMarkers.Where(item => !item._bootstrap))
            {
                marker._value = "RUNTIME MUTATION " + marker._markerId;
                marker.transform.position += Vector3.one * 100;
            }
            Complete(null);
        }
        catch (Exception error) { Complete(error); }
#else
        yield break;
#endif
    }

    private void ObserveCallback(string callback)
    {
        if (Volatile.Read(ref _running) == 0) return;
        if (!_bootstrap)
        {
            _callbacks.Add(_markerId + ":" + callback);
            if (Volatile.Read(ref _ready) == 0) Interlocked.Increment(ref _earlyGameplayCallbacks);
        }
        Record(callback, _markerId, gameObject.scene.path, _value);
    }

    /// <summary>Does not modify fixture serialization.</summary>
    public void OnBeforeSerialize() { }

    /// <summary>Records observed deserialization without calling Unity APIs from its possible worker thread.</summary>
    public void OnAfterDeserialize()
    {
        if (Volatile.Read(ref _running) == 0) return;
        if (!_bootstrap && Volatile.Read(ref _ready) == 0) Interlocked.Increment(ref _earlyGameplayDeserialization);
        Record("OnAfterDeserialize", _markerId, "(serialization callback)", _value);
    }

    private static string EventPath => Path.Combine(_plan.evidenceDirectory, "lifecycle.tsv");

    private static void Record(string kind, string marker, string path, string value)
    {
        lock (_logLock)
        {
            File.AppendAllText(EventPath, (++_sequence) + "\t" + DateTime.UtcNow.Ticks + "\t" + Thread.CurrentThread.ManagedThreadId + "\t" +
                Escape(kind) + "\t" + Escape(marker) + "\t" + Volatile.Read(ref _ready) + "\t" + Escape(path) + "\t" + Escape(value) + "\n");
        }
    }

    private static string Escape(string value) => (value ?? "").Replace("\t", "\\t").Replace("\r", "\\r").Replace("\n", "\\n");

    private static void Complete(Exception error)
    {
#if UNITY_EDITOR
        var result = new SceneBootstrapOrderingRuntimeResult
        {
            completed = true,
            onlyBootstrapBeforeSceneLoad = _onlyBootstrapBeforeSceneLoad,
            earlyGameplayCallbacks = _earlyGameplayCallbacks,
            observedEarlyGameplayDeserialization = _earlyGameplayDeserialization,
            activeRuntimePath = SceneManager.GetActiveScene().path,
            runtimeScenePaths = Enumerable.Range(0, SceneManager.sceneCount).Select(index => SceneManager.GetSceneAt(index).path).ToArray(),
            failure = error?.ToString() ?? ""
        };
        result.passed = error == null && result.onlyBootstrapBeforeSceneLoad && result.earlyGameplayCallbacks == 0 && result.observedEarlyGameplayDeserialization == 0;
        Record("RuntimeComplete", "", result.activeRuntimePath, result.passed ? "PASS" : "FAIL " + result.failure);
        File.WriteAllText(Path.Combine(_plan.evidenceDirectory, "runtime.json"), JsonUtility.ToJson(result, true));
        SessionState.SetBool(DoneKey, true);
#endif
    }
}

/// <summary>Serialized fixture plan passed across domain reload by the Editor harness.</summary>
[Serializable]
public sealed class SceneBootstrapOrderingPlan
{
    public bool enabled;
    public string bootstrapPath;
    public string[] originalPaths;
    public string[] copyPaths;
    public int activeCopyIndex;
    public string evidenceDirectory;
    public SceneBootstrapOrderingMarker[] markers;
}

/// <summary>Expected serialized marker state shared by the Editor and runtime fixture checks.</summary>
[Serializable]
public sealed class SceneBootstrapOrderingMarker
{
    public string id;
    public string value;
    public string peerId;
    public bool active;
    public Vector3 position;
    public int copyIndex;
}

/// <summary>Measured runtime outcomes; false or unavailable results are never reported as passed.</summary>
[Serializable]
public sealed class SceneBootstrapOrderingRuntimeResult
{
    public bool completed;
    public bool passed;
    public bool onlyBootstrapBeforeSceneLoad;
    public int earlyGameplayCallbacks;
    public int observedEarlyGameplayDeserialization;
    public string activeRuntimePath;
    public string[] runtimeScenePaths;
    public string failure;
}
