// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// VALIDATION ONLY: install outside an Editor folder. This probe observes the real packages;
// it never initializes God, supplies a bridge, loads a scene, or chooses a Play start scene.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Geurts.GameForge.SceneLoading;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>Generated fixture markers and readiness hooks measuring the actual production Play workflow.</summary>
public sealed class SceneLoadingPlayValidationProbe : SceneReadinessBehaviour, ISerializationCallbackReceiver
{
    public const string PlanKey = "SceneLoadingPlayValidation.ProbePlan";
    [SerializeField, Tooltip("Stable identifier of this generated fixture object.")]
    private string _id;
    [SerializeField, Tooltip("Value intentionally changed after the fixture scene is saved.")]
    private string _value;
    [SerializeField, Tooltip("True only on the generated real ForgeBootstrap fixture.")]
    private bool _bootstrap;
    [SerializeField, Tooltip("Same-scene reference that must survive Play copies and native restoration.")]
    private SceneLoadingPlayValidationProbe _peer;
    private static readonly object _eventLock = new object();
    private static readonly List<string> _events = new List<string>();
    private static SceneLoadingPlayProbePlan _plan;
    private static SceneLoadingPlayProbeResult _result;
    private static int _recording, _bootstrapHookCompleted, _earlyDeserialization;

    public string Id => _id;
    public string Value => _value;
    public bool IsBootstrap => _bootstrap;
    public SceneLoadingPlayValidationProbe Peer => _peer;
    public static bool BootstrapHookEntered => _result?.bootstrapReadinessEntered == true;

    /// <summary>Configures generated fixture data before any Play session.</summary>
    public void Configure(string id, string value, bool bootstrap = false, SceneLoadingPlayValidationProbe peer = null)
    { _id = id; _value = value; _bootstrap = bootstrap; _peer = peer; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void BeginObservation()
    {
        Volatile.Write(ref _recording, 0);
        Volatile.Write(ref _bootstrapHookCompleted, 0);
        Interlocked.Exchange(ref _earlyDeserialization, 0);
        lock (_eventLock) _events.Clear();
        _plan = null;
        _result = new SceneLoadingPlayProbeResult();
#if UNITY_EDITOR
        string json = SessionState.GetString(PlanKey, "");
        if (string.IsNullOrEmpty(json)) return;
        _plan = JsonUtility.FromJson<SceneLoadingPlayProbePlan>(json);
        if (_plan == null || !_plan.enabled) return;
        Volatile.Write(ref _recording, 1);
        Event("SubsystemRegistration", "", "");
#endif
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ObserveBeforeSceneLoad()
    {
        if (Volatile.Read(ref _recording) == 0) return;
        _result.beforeSceneLoad = CaptureScenes();
        Event("BeforeSceneLoad", "", string.Join(" | ", _result.beforeSceneLoad.Select(scene => scene.path)));
        SaveObservation();
    }

    private void Awake() => ObserveCallback("Awake");
    protected override void OnEnable() { base.OnEnable(); ObserveCallback("OnEnable"); }
    private void Start() => ObserveCallback("Start");

    private void ObserveCallback(string callback)
    {
        if (Volatile.Read(ref _recording) == 0 || string.IsNullOrEmpty(_id)) return;
        bool ready = SceneLoadingRuntime.BootstrapReady;
        if (!_bootstrap && !ready) _result.earlyGameplayCallbacks++;
        if (!_bootstrap && callback == "Awake") _result.gameplayAwakeIds.Add(_id);
        Event(callback, _id, "bootstrapReady=" + ready + "; path=" + gameObject.scene.path + "; value=" + _value);
    }

    /// <summary>Records actual bootstrap readiness before gameplay loading; a stop case holds here until cancellation.</summary>
    public override async Task PrepareAsync(CancellationToken cancellationToken)
    {
        if (_plan == null || !_plan.enabled) return;
        if (!_bootstrap) { Event("GameplayReadiness", _id, gameObject.scene.path); return; }
        _result.bootstrapReadinessEntered = true;
        _result.atBootstrapReadiness = CaptureScenes();
        Event("BootstrapReadinessEnter", _id, "value=" + _value);
        SaveObservation();
        if (_plan.stopDuringBootstrap)
        {
            try { await Task.Delay(Timeout.Infinite, cancellationToken); }
            catch (OperationCanceledException)
            {
                _result.bootstrapCancellationObserved = true;
                Event("BootstrapReadinessCancelled", _id, "");
                SaveObservation();
                throw;
            }
        }
        await Awaitable.NextFrameAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _result.beforeBootstrapReadinessReturns = CaptureScenes();
        Volatile.Write(ref _bootstrapHookCompleted, 1);
        Event("BootstrapReadinessReturn", _id, "");
        SaveObservation();
    }

    /// <summary>Unity serialization callback; intentionally performs no work.</summary>
    public void OnBeforeSerialize() { }
    /// <summary>Counts only deserialization observed after the subsystem registration boundary.</summary>
    public void OnAfterDeserialize()
    {
        if (Volatile.Read(ref _recording) == 0 || _bootstrap || string.IsNullOrEmpty(_id)) return;
        if (Volatile.Read(ref _bootstrapHookCompleted) == 0) Interlocked.Increment(ref _earlyDeserialization);
    }

    /// <summary>Captures observed results and current native scene state without initiating an operation.</summary>
    public static SceneLoadingPlayProbeResult Capture()
    {
        if (_result == null) return null;
        _result.bootstrapReady = SceneLoadingRuntime.BootstrapReady;
        _result.serviceAvailable = SceneLoadingRuntime.Service != null;
        _result.serviceDescription = SceneLoadingRuntime.Describe();
        var host = UnityEngine.Object.FindFirstObjectByType<SceneRuntimeHost>();
        _result.startupError = host ? host.StartupError : "";
        _result.startupPending = host && host.StartupPending;
        _result.earlyGameplayDeserializationAfterSubsystem = Volatile.Read(ref _earlyDeserialization);
        _result.currentScenes = CaptureScenes();
        _result.currentMarkers = CaptureMarkers();
        lock (_eventLock) _result.events = _events.ToArray();
        return _result;
    }

    /// <summary>Stops observation before Edit Mode resumes, without affecting production behavior.</summary>
    public static void EndObservation() => Volatile.Write(ref _recording, 0);

    /// <summary>Returns all native scene entries, including unloaded placeholders when Unity exposes them.</summary>
    public static SceneLoadingPlayScene[] CaptureScenes()
    {
        var scenes = new List<SceneLoadingPlayScene>();
        for (int index = 0; index < SceneManager.sceneCount; index++)
        {
            Scene scene = SceneManager.GetSceneAt(index);
            GameObject[] roots = scene.isLoaded ? scene.GetRootGameObjects() : Array.Empty<GameObject>();
            var marker = roots.SelectMany(root => root.GetComponentsInChildren<SceneLoadingPlayValidationProbe>(true)).FirstOrDefault();
            scenes.Add(new SceneLoadingPlayScene
            {
                path = scene.path, logicalPath = UnitySceneBackend.Logical(scene.path), name = scene.name,
                loaded = scene.isLoaded, active = scene == SceneManager.GetActiveScene(), dirty = scene.isDirty,
                fixtureId = marker ? marker.Id : "", roots = roots.Select(root => root.name).ToArray()
            });
        }
        return scenes.ToArray();
    }

    /// <summary>Reads fixture values, transforms, active states and same-scene references for preservation comparison.</summary>
    public static SceneLoadingPlayMarker[] CaptureMarkers()
    {
        var markers = new List<SceneLoadingPlayMarker>();
        for (int index = 0; index < SceneManager.sceneCount; index++)
        {
            Scene scene = SceneManager.GetSceneAt(index);
            if (!scene.isLoaded) continue;
            foreach (var marker in scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<SceneLoadingPlayValidationProbe>(true)))
                markers.Add(new SceneLoadingPlayMarker
                {
                    id = marker.Id, value = marker.Value, peerId = marker.Peer ? marker.Peer.Id : "", sceneIndex = index,
                    active = marker.gameObject.activeSelf, position = marker.transform.position, rootName = marker.gameObject.name
                });
        }
        return markers.OrderBy(marker => marker.id, StringComparer.Ordinal).ToArray();
    }

    private static void Event(string callback, string id, string detail)
    {
        lock (_eventLock) _events.Add(DateTime.UtcNow.ToString("O") + "\t" + callback + "\t" + id + "\t" + detail);
    }
    private static void SaveObservation()
    {
        if (_plan == null || string.IsNullOrEmpty(_plan.evidenceDirectory)) return;
        File.WriteAllText(Path.Combine(_plan.evidenceDirectory, "runtime-live.json"), JsonUtility.ToJson(Capture(), true));
    }
}

[Serializable] public sealed class SceneLoadingPlayProbePlan
{
    public bool enabled, stopDuringBootstrap;
    public string evidenceDirectory;
}
[Serializable] public sealed class SceneLoadingPlayScene
{
    public string path, logicalPath, name, fixtureId;
    public bool loaded, active, dirty;
    public string[] roots;
}
[Serializable] public sealed class SceneLoadingPlayMarker
{
    public string id, value, peerId, rootName;
    public int sceneIndex;
    public bool active;
    public Vector3 position;
}
[Serializable] public sealed class SceneLoadingPlayProbeResult
{
    public bool bootstrapReadinessEntered, bootstrapCancellationObserved, bootstrapReady, serviceAvailable, startupPending;
    public int earlyGameplayCallbacks, earlyGameplayDeserializationAfterSubsystem;
    public string serviceDescription, startupError;
    public string[] events;
    public List<string> gameplayAwakeIds = new List<string>();
    public SceneLoadingPlayScene[] beforeSceneLoad, atBootstrapReadiness, beforeBootstrapReadinessReturns, currentScenes;
    public SceneLoadingPlayMarker[] currentMarkers;
}
