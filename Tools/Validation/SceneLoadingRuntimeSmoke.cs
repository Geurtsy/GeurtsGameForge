// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Geurts.GameForge.God;
using Geurts.GameForge.SceneLoading;
using QFSW.QC;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>Actual Unity runtime/player integration observer using generated scenes and the real brick.</summary>
public sealed class SceneLoadingRuntimeSmoke : MonoBehaviour
{
    [SerializeField, Tooltip("Generated smoke fixture scene directory.")] private string _fixtureRoot;
    private static readonly List<string> _checks = new List<string>();
    private static readonly List<string> _failures = new List<string>();
    private static string _evidence;

    /// <summary>Assigns the generated fixture scene directory.</summary>
    public void Configure(string fixtureRoot) => _fixtureRoot = fixtureRoot;

    /// <summary>Records an early callback defect without throwing from another scene's Awake.</summary>
    public static void RecordFailure(string failure) => _failures.Add(failure);

    private void Awake()
    {
        _checks.Clear(); _failures.Clear();
        string[] arguments = Environment.GetCommandLineArgs();
        int output = Array.IndexOf(arguments, "-sceneEvidence");
        _evidence = output >= 0 && output + 1 < arguments.Length ? arguments[output + 1] : Path.Combine(Application.persistentDataPath, "SceneLoadingSmoke");
        Directory.CreateDirectory(_evidence);
    }

    private async void Start()
    {
        try
        {
            await Until(() => SceneLoadingRuntime.BootstrapReady && SceneLoadingRuntime.Service != null && !SceneLoadingRuntime.Service.Busy && SceneManager.GetSceneByPath(_fixtureRoot + "/B.unity").isLoaded);
            var service = SceneLoadingRuntime.Service;
            Require(SceneManager.GetActiveScene().path == _fixtureRoot + "/B.unity", "Starting group selected its designated main scene.");
            Require(SceneManager.GetSceneByPath(gameObject.scene.path).isLoaded, "Bootstrap remains loaded.");
            Require(FindObjectsByType<QuantumConsole>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length == 1, "One real Quantum Console survives group startup.");
            Require(FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length == 1, "One EventSystem survives group startup.");
            var inputAsset = ScriptableObject.CreateInstance<InputActionAsset>();
            inputAsset.AddActionMap("Gameplay").AddAction("Move", InputActionType.Button, "<Keyboard>/w");
            inputAsset.AddActionMap("UI").AddAction("Navigate", InputActionType.Button, "<Keyboard>/tab");
            var playerInput = gameObject.AddComponent<PlayerInput>();
            playerInput.actions = inputAsset;
            playerInput.SwitchCurrentActionMap("Gameplay");
            var gameplayMap = playerInput.actions.FindActionMap("Gameplay");
            var uiMap = playerInput.actions.FindActionMap("UI");
            uiMap.Enable();
            var console = QuantumConsole.Instance;

            var result = await service.LoadAdditiveAsync(_fixtureRoot + "/Additional.unity");
            Require(result.Succeeded && SceneManager.GetActiveScene().path == _fixtureRoot + "/B.unity", "Silent additive load retains active scene.");
            result = await service.UnloadAsync(_fixtureRoot + "/Additional.unity");
            Require(result.Succeeded && SceneManager.GetSceneByPath(_fixtureRoot + "/A.unity").isLoaded, "Silent unload retains other gameplay.");

            Task<SceneLoadResult> slow = service.LoadDestinationAsync("slow");
            bool customSample = Environment.GetCommandLineArgs().Contains("-sceneCustom");
            if (customSample)
            {
                await Task.Delay(100);
                Require(PresentationDocument().rootVisualElement.Q("ParticleBurstTransition") != null, "Main-scene override created the imported particle transition.");
                await Capture("particle-cover.png");
            }
            await Until(() => service.Progress.Stage == SCENE_LOAD_STAGE.WAITING_FOR_READINESS);
            Require(!SceneManager.GetSceneByPath(_fixtureRoot + "/A.unity").isLoaded && !SceneManager.GetSceneByPath(_fixtureRoot + "/B.unity").isLoaded, "Outgoing group unloaded before replacement setup.");
            Require(!gameplayMap.enabled && uiMap.enabled, "Loading suspends configured gameplay input while UI stays enabled.");
            await Task.Delay(100);
            if (customSample) Require(PresentationDocument().rootVisualElement.Q("StageCardLoadingScreen") != null, "Main-scene override created the imported custom loading screen.");
            await Capture("loading.png");
            console.Activate();
            Require(console.IsActive && !gameplayMap.enabled && uiMap.enabled, "The existing console opens during loading without restoring gameplay input.");
            await Capture("loading-console.png");
            Require((await slow).Succeeded, "Loading screen waits for actual setup completion.");
            if (customSample) Require(PresentationDocument().rootVisualElement.Q("ParticleBurstTransition") == null && PresentationDocument().rootVisualElement.Q("StageCardLoadingScreen") == null, "Completed custom presentation releases its sample-owned visuals.");
            Require(!gameplayMap.enabled, "Loading completion preserves the console's input suspension.");
            console.Deactivate();
            Require(gameplayMap.enabled && uiMap.enabled, "Closing the console restores gameplay only after both owners release it.");

            result = await service.LoadDestinationAsync("fault");
            Require(!result.Succeeded, "Readiness failure enters a visible error state.");
            await service.WhenIdle;
            Require(service.CanRetry && !SceneManager.GetSceneByPath(_fixtureRoot + "/Fault.unity").isLoaded, "Failure drains and cleans partial scenes before Retry.");
            await Capture("error.png");
            console.Activate();
            var panel = FindObjectsByType<UIDocument>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(document => document.name == "Scene loading presentation").panelSettings;
            var consoleCanvas = console.GetComponentInParent<Canvas>() ?? console.GetComponentInChildren<Canvas>(true);
            Require(console.IsActive && consoleCanvas && panel.sortingOrder < consoleCanvas.rootCanvas.sortingOrder, "The console remains above the error surface with shared input ownership.");
            await Capture("error-console.png");
            console.Deactivate();
            result = await service.RetryAsync();
            Require(result.Succeeded, "Retry re-runs the failed destination successfully.");
            result = await service.ReturnToSafeDestinationAsync();
            Require(result.Succeeded && SceneManager.GetActiveScene().path == _fixtureRoot + "/B.unity", "Safe destination restores the configured group and main scene.");

            BrickHost.Current.SetEnabled(SceneLoadingBrick.PackageId, false);
            Require(SceneLoadingRuntime.Service == null, "Disable withdraws runtime access immediately.");
            BrickHost.Current.SetEnabled(SceneLoadingBrick.PackageId, true);
            await Until(() => SceneLoadingRuntime.BootstrapReady && SceneLoadingRuntime.Service != null && !SceneLoadingRuntime.Service.Busy);
            Require(SceneManager.GetActiveScene().path == _fixtureRoot + "/B.unity", "Re-enable resumes existing bootstrap and active gameplay.");
            Require(FindObjectsByType<QuantumConsole>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length == 1, "Disable/re-enable creates no competing console.");
            Require(gameplayMap.enabled && uiMap.enabled, "Recovery and lifecycle changes leave no input suspension behind.");
            await Capture("complete.png");
        }
        catch (Exception error) { _failures.Add(error.ToString()); }
        finally
        {
            var report = new SmokeReport { unity = Application.unityVersion, player = !Application.isEditor, passed = _failures.Count == 0, checks = _checks.ToArray(), failures = _failures.ToArray() };
            File.WriteAllText(Path.Combine(_evidence, "smoke.json"), JsonUtility.ToJson(report, true));
#if UNITY_EDITOR
            SessionState.SetString("SceneLoadingSmoke.Result", Path.Combine(_evidence, "smoke.json"));
            EditorApplication.isPlaying = false;
#else
            Application.Quit(_failures.Count == 0 ? 0 : 1);
#endif
        }
    }

    private static async Task Until(Func<bool> condition)
    {
        double deadline = Time.realtimeSinceStartupAsDouble + 30;
        while (!condition())
        {
            if (Time.realtimeSinceStartupAsDouble > deadline) throw new TimeoutException("Smoke observer timed out: " + SceneLoadingRuntime.Describe());
            await Awaitable.NextFrameAsync();
        }
    }
    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        _checks.Add(message);
    }
    private static async Task Capture(string name)
    {
        var document = PresentationDocument();
        var target = new RenderTexture(1280, 720, 0, RenderTextureFormat.ARGB32);
        target.Create();
        var previousTarget = document.panelSettings.targetTexture;
        bool previousClear = document.panelSettings.clearColor;
        Color previousColor = document.panelSettings.colorClearValue;
        var previousActive = RenderTexture.active;
        Texture2D pixels = null;
        try
        {
            document.panelSettings.targetTexture = target;
            document.panelSettings.clearColor = true;
            document.panelSettings.colorClearValue = Color.clear;
            for (int i = 0; i < 5; i++) await Awaitable.NextFrameAsync();
            RenderTexture.active = target;
            pixels = new Texture2D(target.width, target.height, TextureFormat.RGBA32, false);
            pixels.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0); pixels.Apply();
            File.WriteAllBytes(Path.Combine(_evidence, name), pixels.EncodeToPNG());
        }
        finally
        {
            document.panelSettings.targetTexture = previousTarget;
            document.panelSettings.clearColor = previousClear;
            document.panelSettings.colorClearValue = previousColor;
            RenderTexture.active = previousActive;
            if (pixels) Destroy(pixels);
            target.Release(); Destroy(target);
        }
    }
    private static UIDocument PresentationDocument() => FindObjectsByType<UIDocument>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(item => item.name == "Scene loading presentation");
    [Serializable] private sealed class SmokeReport { public string unity; public bool player, passed; public string[] checks, failures; }
}
