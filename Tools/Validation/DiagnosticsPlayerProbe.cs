// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// Only included in isolated acceptance scenes. This is a test harness, not a product export feature.
using System;
using System.Collections;
using System.IO;
using System.Linq;
using Geurts.GameForge.God;
using QFSW.QC;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;
#if GGF_DIAGNOSTICS_VALIDATION
using Geurts.GameForge.Diagnostics;
#endif

[Preserve]
public sealed class DiagnosticsPlayerProbe : MonoBehaviour
{
    private string _evidence;
    private IEnumerator _work;
    private void Start()
    {
        var args = Environment.GetCommandLineArgs(); int index = Array.IndexOf(args, "-ggfEvidence");
        if (index < 0 || index + 1 >= args.Length) return;
        _evidence = Path.GetFullPath(args[index + 1]); Directory.CreateDirectory(Path.GetDirectoryName(_evidence));
        File.WriteAllText(_evidence, "Unity " + Application.unityVersion + " | " + SystemInfo.graphicsDeviceName + " | development=" + Debug.isDebugBuild + "\n");
        DontDestroyOnLoad(gameObject); _work = Run();
    }
    private void Update()
    {
        if (_work == null) return;
        try { if (!_work.MoveNext()) { _work = null; Application.Quit(0); } }
        catch (Exception error) { File.AppendAllText(_evidence, "FAIL " + error + "\n"); Debug.LogException(error); _work = null; Application.Quit(1); }
    }
    private void Check(bool condition, string message)
    { if (!condition) throw new InvalidOperationException(message); File.AppendAllText(_evidence, "PASS " + message + "\n"); }
    private IEnumerator Run()
    {
        double deadline = Time.realtimeSinceStartupAsDouble + 30;
        while ((!QuantumConsole.Instance || !QuantumConsoleProcessor.TableGenerated) && Time.realtimeSinceStartupAsDouble < deadline) yield return null;
        var console = QuantumConsole.Instance; Check(console && QuantumConsoleProcessor.TableGenerated, "Real Quantum Console loaded in a non-development Windows player");
#if GGF_DIAGNOSTICS_VALIDATION
        while ((!DiagnosticsRuntime.Instance || !console.GetComponent<DiagnosticsConsolePanel>().Connected) && Time.realtimeSinceStartupAsDouble < deadline) yield return null;
        var service = DiagnosticsService.Current; Check(service != null && console.GetComponent<DiagnosticsConsolePanel>().Connected, "God owns a connected Diagnostics console panel");
        Check(new DiagnosticsBrick().Dependencies.SequenceEqual(new[] { BrickHost.GodId }), "Diagnostics has only God as a brick dependency");
#if GGF_INTERNAL_TESTS
        Check(DiagnosticsSession.TestingAvailable, "Designated internal build has testing override");
#else
        Check(!DiagnosticsSession.TestingAvailable, "Release build cannot enable testing override");
        bool denied = false; try { service.Session.SetTestingOverride(true); } catch (InvalidOperationException) { denied = true; }
        Check(denied, "Release testing override denial is enforced at execution");
#endif
        service.SelectTab(FORGE_AUDIENCE.PLAYER); service.Preferences.Player.Topics.Clear(); service.Preferences.Player.Info = false; service.Save();
        console.Activate(); service.PauseDisplay(true);
        for (int frame = 0; frame < 3; frame++) yield return null;
        Canvas.ForceUpdateCanvases();
        var header = console.GetComponentsInChildren<RectTransform>(true).Single(x => x.name == "Diagnostics controls");
        var scroll = console.GetComponentInChildren<UnityEngine.UI.ScrollRect>(true);
        var headerCorners = new Vector3[4]; var viewportCorners = new Vector3[4]; header.GetWorldCorners(headerCorners); scroll.viewport.GetWorldCorners(viewportCorners);
        Check(headerCorners[0].y >= viewportCorners[1].y && scroll.viewport.rect.height > 100, "Actual QC layout reserves a non-overlapping header and usable history viewport");
        header.GetComponentsInChildren<UnityEngine.UI.Button>().Single(x => x.name == "Topics").onClick.Invoke();
        for (int frame = 0; frame < 20; frame++) yield return null;
        console.InvokeCommand("GeurtsGameForge.Diagnostics.Help");
        double responseDeadline = Time.realtimeSinceStartupAsDouble + .4;
        while (Time.realtimeSinceStartupAsDouble < responseDeadline) yield return null;
        Check(service.ReadPage().Any(x => x.Record.Response && x.Record.Message.Contains("GeurtsGameForge.Diagnostics.Listen")), "Actual QC help response visible in Player with no topics while log display paused");
        Check(console.GetComponentsInChildren<TMPro.TextMeshProUGUI>().Any(x => x.text.Contains("GeurtsGameForge.Diagnostics.Listen")), "Response from Topics returns the actual runtime view to latest Logs");
        foreach (string view in new[] { "Logs", "Topics", "Health", "Inspect", "Overlay", "History", "Session" })
        {
            header.GetComponentsInChildren<UnityEngine.UI.Button>().Single(x => x.name == view).onClick.Invoke();
            double layoutAt = Time.realtimeSinceStartupAsDouble + .3;
            while (Time.realtimeSinceStartupAsDouble < layoutAt) yield return null;
            Canvas.ForceUpdateCanvases();
            var labels = console.GetComponentsInChildren<TMPro.TextMeshProUGUI>().Where(x => x.transform.parent.name == "Virtual row").ToArray();
            Check(labels.Length > 0 && labels.All(x => x.GetPreferredValues(x.text, x.rectTransform.rect.width, 100000).y <= x.rectTransform.rect.height + 1), "Wrapped runtime rows fit their allocated height in " + view);
        }
        console.InvokeCommand("GeurtsGameForge.ListBricks");
        for (int i = 0; i < 3; i++) yield return null;
        Check(service.ReadPage().Any(x => x.Record.Response && x.Record.Message.Contains("Switch to the Developer tab")), "Typed Developer command denied with visible switch-tab guidance");
        Check(!service.ReadPage().Any(x => x.Record.Message.Contains("God 0.5.0")), "Developer results do not leak into Player history");
        service.SelectTab(FORGE_AUDIENCE.DEVELOPER); console.InvokeCommand("GeurtsGameForge.ListBricks");
        for (int i = 0; i < 3; i++) yield return null;
        Check(service.ReadPage().Any(x => x.Record.Response && x.Record.Message.Contains("God 0.5.0")), "Freely switched Developer tab executes actual QC command in release");
        service.PauseDisplay(false); service.Preferences.Developer.Info = true; service.Save();
        ForgeLog.RegisterTopics("PlayerTopic", "Inventory");
        ForgeLog.Info("Player joined the diagnostics playground.", FORGE_AUDIENCE.PLAYER, null, "PlayerTopic");
        ForgeLog.Warning("Sample warning with source details.", FORGE_AUDIENCE.PLAYER, null, "Inventory", "PlayerTopic");
        ForgeLog.Error("Sample error for visual severity verification.", FORGE_AUDIENCE.DEVELOPER, null, "Inventory");
        service.Preferences.FramesPerSecond = true; service.Preferences.ProcessMemory = true; service.Preferences.SystemMemory = true; service.Preferences.GpuUtilization = true; service.Preferences.GraphicsMemory = true; service.Preferences.Ping = true; service.Save();
        double captureAt = Time.realtimeSinceStartupAsDouble + 2;
        while (Time.realtimeSinceStartupAsDouble < captureAt) yield return null;
        // Visual captures use the separate supported offscreen rendering fixture.
        const string workerMarker = "player worker acceptance ";
        var worker = System.Threading.Tasks.Task.Run(() => { for (int i = 0; i < 3000; i++) ForgeLog.CaptureExternal(new ForgeLogMessage(workerMarker + i, FORGE_SEVERITY.INFO, FORGE_AUDIENCE.DEVELOPER, new[] { "Workers" })); });
        while (!worker.IsCompleted) yield return null;
        long historyBefore = service.History.Count; service.Tick(); service.Tick();
        Check(service.History.Read(new DiagnosticsFilter { Info = true }, FORGE_AUDIENCE.DEVELOPER, -1).Count(x => x.Record.Message.StartsWith(workerMarker)) == 3000, "Worker-thread burst retains all 3000 records across drain batches");
        service.Session.Begin("acceptance", FORGE_CHEAT_POLICY.PLAYER_CHOICE); service.Session.EnableCheats(); var flags = service.Session.CaptureSave();
        Check(!service.Session.TryEnter("clean-zone", true, out _), "Cheat session denied restricted zone in ordinary play");
        service.Session.End(); service.Session.Restore(flags, FORGE_CHEAT_POLICY.PLAYER_CHOICE); Check(service.Session.CheatsEnabled, "Saved cheat provenance restored");
        float beforePause = Time.timeScale; DiagnosticsRuntime.PauseGameplay(true); service.Session.End();
        Check(Time.timeScale == beforePause, "Ending a cheat demo releases its owned pause before a clean session");
        service.Session.Begin("clean-new-run", FORGE_CHEAT_POLICY.FORBIDDEN); Check(!service.Session.CheatsEnabled, "Explicitly ended demo allows clean new gameplay session"); service.Session.End();
        var network = new Network(); using (ForgeDiagnostics.RegisterNetwork(network))
        {
            var preferences = new DiagnosticsPreferences { Ping = true }; Check(DiagnosticsRuntime.Instance.Performance.Format(preferences).Contains("0 ms"), "Disconnected provider reports zero ping");
            network.Connected = true; Check(DiagnosticsRuntime.Instance.Performance.Format(preferences).Contains("47 ms"), "Connected overlay consumes actual registered server ping");
#if GGF_INTERNAL_TESTS
            service.Session.SetTestingOverride(true); service.Session.Begin("client", FORGE_CHEAT_POLICY.PLAYER_CHOICE, true);
            bool deniedClient = false; try { service.Session.EnableCheats(); } catch (InvalidOperationException) { deniedClient = true; }
            Check(deniedClient && !service.Session.TryEnter("restricted", true, out _), "Internal testing override cannot bypass client authority");
            service.Session.End(); network.Host = true; service.Session.Begin("host", FORGE_CHEAT_POLICY.FORBIDDEN, true); service.Session.EnableCheats();
            Check(service.Session.TryEnter("restricted", true, out _), "Internal host can test restricted content with visible override");
            service.Session.End(); service.Session.SetTestingOverride(false);
#endif
        }
        var actions = ScriptableObject.CreateInstance<InputActionAsset>(); var map = actions.AddActionMap("Gameplay"); map.AddAction("Move", InputActionType.Value, "<Keyboard>/w");
        var playerObject = new GameObject("Acceptance PlayerInput"); playerObject.SetActive(false); var player = playerObject.AddComponent<PlayerInput>(); player.actions = actions; player.defaultActionMap = "Gameplay"; playerObject.SetActive(true);
        console.Deactivate(); player.SwitchCurrentActionMap("Gameplay"); Check(player.currentActionMap.enabled, "Gameplay action map initially enabled");
        float scale = Time.timeScale; console.Activate(); Check(!player.currentActionMap.enabled && Time.timeScale == scale, "Console suspends gameplay input while simulation time continues");
        console.Deactivate(); Check(player.currentActionMap.enabled, "Closing console restores owned gameplay input");
        var keyboard = InputSystem.AddDevice<Keyboard>(); InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Backquote)); yield return null; yield return null;
        Check(console.IsActive, "Actual tilde binding opens console"); InputSystem.QueueStateEvent(keyboard, new KeyboardState()); yield return null; InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Backquote)); yield return null; yield return null;
        Check(!console.IsActive, "Actual tilde binding closes console"); InputSystem.RemoveDevice(keyboard);
        var currentHistory = service.History; long retained = currentHistory.Count;
        BrickHost.Current.SetEnabled(DiagnosticsBrick.PackageId, false); Check(!ForgeLog.CaptureAvailable, "Stopping Diagnostics withdraws capture and restores fallback");
        float fallbackScale = Time.timeScale; console.InvokeCommand("time-scale 0");
        Check(Time.timeScale == fallbackScale, "Stopped Diagnostics cannot expose unguarded vendor mutations");
        ForgeLog.Info("Fallback while Diagnostics stopped"); BrickHost.Current.SetEnabled(DiagnosticsBrick.PackageId, true);
        yield return null; yield return null; service = DiagnosticsService.Current;
        Check(service != null && ReferenceEquals(service.History, currentHistory) && currentHistory.Count >= retained, "Re-enable preserves complete application history without duplicate service");
        deadline = Time.realtimeSinceStartupAsDouble + 15;
        while (!DiagnosticsRuntime.Instance.Performance.Snapshot.GpuAvailable && Time.realtimeSinceStartupAsDouble < deadline) yield return null;
        var sample = DiagnosticsRuntime.Instance.Performance.Snapshot;
        Check(sample.RamAvailable && sample.ProcessBytes > 0 && sample.SystemTotalBytes >= sample.SystemUsedBytes, "Actual process working set and PC physical RAM sampled");
        Check(sample.GpuAvailable && sample.GpuPercent >= 0 && sample.GpuPercent <= 100 && sample.GraphicsMemoryAvailable, "Actual Windows GPU utilization and dedicated/shared counters sampled");
        File.AppendAllText(_evidence, "METRICS process=" + sample.ProcessBytes + " system=" + sample.SystemUsedBytes + "/" + sample.SystemTotalBytes + " GPU=" + sample.GpuPercent + " dedicated=" + sample.DedicatedBytes + " shared=" + sample.SharedBytes + "\n");
        var transition = SceneManager.CreateScene("Acceptance transition"); SceneManager.SetActiveScene(transition);
        var sceneNames = Enumerable.Range(0, SceneManager.sceneCount).Select(i => SceneManager.GetSceneAt(i)).Where(x => x != transition).ToArray();
        foreach (var scene in sceneNames) { var operation = SceneManager.UnloadSceneAsync(scene); while (operation != null && !operation.isDone) yield return null; }
        Check(QuantumConsole.Instance == console && UnityEngine.Object.FindObjectsByType<QuantumConsole>(FindObjectsSortMode.None).Length == 1, "Exactly one console survives real scene unloads");
        Check(UnityEngine.Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Length == 1, "Exactly one input EventSystem survives real scene unloads");
        Check(ReferenceEquals(DiagnosticsService.Current.History, currentHistory), "Application history survives scene transition");
        for (int i = 0; i < 4097; i++) ForgeLog.CaptureExternal(new ForgeLogMessage("quit-pending " + i, FORGE_SEVERITY.INFO, FORGE_AUDIENCE.DEVELOPER, new[] { "Workers" }));
        long quitBefore = service.History.Count; BrickHost.Shutdown(); Check(currentHistory.Count == quitBefore + 4097, "Shutdown drains more than 2048 pending records before closing storage");
        string historyPath = currentHistory.Path; DiagnosticsApplication.Close(); Check(!File.Exists(historyPath), "Temporary history is removed at application end");
#else
        Check(!AppDomain.CurrentDomain.GetAssemblies().Any(x => x.GetName().Name == "Geurts.GameForge.Diagnostics.Runtime"), "Diagnostics assembly physically absent");
        Check(!ForgeLog.CaptureAvailable, "No optional Diagnostics capture provider required");
        ForgeLog.Info("God only Unity fallback acceptance"); yield return null; yield return null;
        console.Activate();
        // QC flushes its native text during Update only while open, not synchronously in Activate.
        double fallbackDeadline = Time.realtimeSinceStartupAsDouble + 3;
        while (!console.GetConsoleText().Contains("God only Unity fallback acceptance") && Time.realtimeSinceStartupAsDouble < fallbackDeadline) yield return null;
        Check(console.GetConsoleText().Contains("God only Unity fallback acceptance"), "God-only log reaches real QC fallback");
        console.InvokeCommand("GeurtsGameForge.ListBricks"); yield return null; yield return null;
        Check(console.GetConsoleText().Contains("God 0.5.0"), "God-only read-only brick listing remains available");
        float fallbackScale = Time.timeScale; console.InvokeCommand("time-scale 0");
        Check(Time.timeScale == fallbackScale, "God-only fallback denies unclassified vendor mutations");
#endif
        File.AppendAllText(_evidence, "COMPLETE\n");
    }
#if GGF_DIAGNOSTICS_VALIDATION
    private sealed class Network : IForgeNetworkContext { public bool Connected, Host; public bool IsConnected => Connected; public bool HasHostAuthority => Host; public int PingMilliseconds => 47; }
#endif
}
