// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// Copy this file to the isolated validation project's Assets/Editor. Never run against a game project.
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Geurts.GameForge.God;
using Geurts.GameForge.God.Editor;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

[InitializeOnLoad]
public static class GeurtsGodValidation
{
    private const string Active = "GeurtsGodValidation.Active", Stage = "GeurtsGodValidation.Stage";
    private const string DiagnosticId = "com.geurts.gameforge.diagnostics";
    private static string Root => Path.GetDirectoryName(Application.dataPath);
    private static string Fixtures => File.Exists(Path.Combine(Root, "GeurtsGodValidation.fixtures")) ? File.ReadAllText(Path.Combine(Root, "GeurtsGodValidation.fixtures")).Trim() : Path.GetFullPath(Path.Combine(Root, "../Fixtures"));
    private static string Evidence => Path.GetFullPath(Path.Combine(Root, "../Evidence"));
    private static double _next;
    private static BrickManagerController _controller;
    private static Task _checks;
    [Serializable] private sealed class Settings { public string TestMessage = "Hello from Geurts Game Forge Diagnostics"; }
    static GeurtsGodValidation() { EditorApplication.update += Tick; }

    public static void Integration()
    {
        Guard();
        Directory.CreateDirectory(Evidence);
        File.WriteAllText(Path.Combine(Evidence, "integration.txt"), "Unity " + Application.unityVersion + " actual package operations\n");
        PackageOperations.instance.Begin(Array.Empty<PackageJob>(), false);
        SessionState.SetInt(Stage, 0); SessionState.SetBool(Active, true); _next = EditorApplication.timeSinceStartup + 3;
    }

    private static void Tick()
    {
        if (!SessionState.GetBool(Active, false) || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.timeSinceStartup < _next || BrickHost.Current == null) return;
        try
        {
            int stage = SessionState.GetInt(Stage, 0);
            var operations = PackageOperations.instance;
            if (operations.Busy) return;
            if (stage != 0 && stage != 3 && operations.Record.state == OPERATION_STATE.FAILED)
                throw new Exception("Stage " + stage + ": " + operations.Record.message);
            switch (stage)
            {
                case 0:
                    if (Installed(DiagnosticId) != null) Run(1, new PackageJob { id = DiagnosticId, name = "Geurts Game Forge Diagnostics", remove = true });
                    else Advance(1);
                    break;
                case 1:
                    Require(Installed(DiagnosticId) == null, "God runs with Diagnostics absent");
                    Require(BrickHost.Current.Find(BrickHost.GodId).Status == BRICK_STATUS.RUNNING, "God is running independently");
                    Run(2, Job("god", "0.1.0"));
                    break;
                case 2:
                    Require(Installed(BrickHost.GodId).source == UnityEditor.PackageManager.PackageSource.LocalTarball, "God installed through real Unity tarball operation");
                    var installCatalogue = BrickCatalogue.Parse(File.ReadAllText(Path.Combine(Fixtures, "catalogue.json")));
                    var installEntry = installCatalogue.bricks.Single(item => item.id == DiagnosticId);
                    installEntry.version = "0.2.0"; installEntry.source = "file:" + Path.Combine(Fixtures, "retry-diagnostics.tgz").Replace('\\', '/');
                    File.WriteAllText(Path.Combine(Fixtures, "install-catalogue.json"), JsonUtility.ToJson(installCatalogue));
                    _controller = new BrickManagerController(); _controller.Catalogue.LoadDevelopment(Path.Combine(Fixtures, "install-catalogue.json"));
                    _controller.Confirm = (title, message, yes, no) => true;
                    // Simulate an archive disappearing after metadata verification, to exercise Unity's failure/retry path.
                    var verifiedInstall = _controller.Entries.Single(item => item.Id == DiagnosticId);
                    verifiedInstall.UpdateState = UPDATE_STATE.AVAILABLE;
                    verifiedInstall.TargetSource = installEntry.source; verifiedInstall.AvailableVersion = installEntry.version;
                    Advance(3); _controller.InstallOrUpdate(_controller.Entries, false);
                    Require(operations.Busy, "Install All starts the available Diagnostics package through the real controller");
                    break;
                case 3:
                    Require(operations.Record.state == OPERATION_STATE.FAILED && operations.Record.message.Length > 20, "Missing archive reports a visible failure");
                    File.Copy(Path.Combine(Fixtures, "diagnostics-0.2.0.tgz"), Path.Combine(Fixtures, "retry-diagnostics.tgz"), true);
                    Advance(4); Require(operations.Retry(true), "Retry starts the failed real operation");
                    break;
                case 4:
                    Require(Installed(DiagnosticId)?.version == "0.2.0", "Diagnostics installed by Retry");
                    BrickHost.Initialize();
                    var store = BrickHost.Current.Settings;
                    Require(store.Load<Settings>(DiagnosticId).TestMessage == new Settings().TestMessage, "Fresh install uses defaults");
                    store.Save(DiagnosticId, new Settings { TestMessage = "Retained through package update" });
                    BrickHost.Current.SetEnabled(DiagnosticId, false);
                    Require(BrickHost.Current.Find(DiagnosticId).Status == BRICK_STATUS.DISABLED, "Disable stops Diagnostics");
                    Require(store.Load<Settings>(DiagnosticId).TestMessage == "Retained through package update", "Disable preserves setting");
                    BrickHost.Current.SetEnabled(DiagnosticId, true);
                    Require(BrickHost.Current.Find(DiagnosticId).Status == BRICK_STATUS.RUNNING, "Enable restarts Diagnostics");
                    Run(5, Job("diagnostics", "0.2.1"));
                    break;
                case 5:
                    Require(Installed(DiagnosticId)?.version == "0.2.1", "Individual Diagnostics update resolved actual version");
                    Require(BrickHost.Current.Settings.Load<Settings>(DiagnosticId).TestMessage == "Retained through package update", "Real update preserves setting");
                    var before = File.ReadAllText(Path.Combine(Root, "Packages/manifest.json"));
                    Require(!operations.Begin(new[] { new PackageJob { id = DiagnosticId, name = "Geurts Game Forge Diagnostics", remove = true } }, false), "Removal cancellation accepted");
                    Require(before == File.ReadAllText(Path.Combine(Root, "Packages/manifest.json")), "Cancellation leaves package manifest unchanged");
                    Require(BrickHost.Current.Settings.Load<Settings>(DiagnosticId).TestMessage == "Retained through package update", "Cancellation leaves setting unchanged");
                    try { PackageOperations.ValidateRemoval(BrickHost.GodId); throw new Exception("God removal should have required removing Diagnostics first"); }
                    catch (InvalidOperationException) { Log("PASS God removal explains installed dependent"); }
                    Advance(51); _controller = null; _checks = null;
                    break;
                case 51:
                    if (_controller == null)
                    {
                        _controller = new BrickManagerController(); _controller.Catalogue.LoadDevelopment(Path.Combine(Fixtures, "catalogue.json"));
                        _checks = _controller.Check(_controller.Entries.Where(item => item.Installed != null));
                    }
                    if (!_checks.IsCompleted) return;
                    Require(_controller.Entries.Single(item => item.Id == BrickHost.GodId).UpdateState == UPDATE_STATE.AVAILABLE, "Check All detects God's real available test update");
                    Require(_controller.Entries.Single(item => item.Id == DiagnosticId).UpdateState == UPDATE_STATE.AVAILABLE, "Check All detects Diagnostics update");
                    _controller.Confirm = (title, message, yes, no) => { Require(message.Contains("Geurts Game Forge God") && message.Contains("Geurts Game Forge Diagnostics"), "Update All confirmation lists both packages"); return true; };
                    Advance(6); _controller.InstallOrUpdate(_controller.Entries, true);
                    Require(operations.Busy, "Update All started through the actual controller");
                    break;
                case 6:
                    Require(Installed(BrickHost.GodId)?.version == "0.1.1", "God self-update resolved version 0.1.1");
                    Require(BrickHost.Current.Find(BrickHost.GodId).Brick.Version == "0.1.1", "New God code is running after reload");
                    Require(Installed(DiagnosticId)?.version == "0.2.2", "Bulk queue continued after God's self-update and script reload");
                    Require(BrickHost.Current.Settings.Load<Settings>(DiagnosticId).TestMessage == "Retained through package update", "Bulk update preserves settings");
                    Run(7, new PackageJob { id = DiagnosticId, name = "Geurts Game Forge Diagnostics", remove = true });
                    break;
                case 7:
                    Require(Installed(DiagnosticId) == null, "Confirmed removal removed the actual Unity package");
                    Require(!File.Exists(Path.Combine(Root, "ProjectSettings/GeurtsGameForge/" + DiagnosticId + ".json")), "Confirmed successful removal deleted only its settings file");
                    Require(BrickHost.Current.Find(BrickHost.GodId)?.Status == BRICK_STATUS.RUNNING, "God remains running after Diagnostics removal");
                    Run(8, Job("diagnostics", "0.2.0"));
                    break;
                case 8:
                    Require(BrickHost.Current.Settings.Load<Settings>(DiagnosticId).TestMessage == new Settings().TestMessage, "Reinstall restores fresh defaults");
                    File.Copy(Path.Combine(Root, "Library/GeurtsGameForge/operations.json"), Path.Combine(Evidence, "final-operation.json"), true);
                    Log("COMPLETE: real install, failure, retry, individual update, bulk update, God self-update, cancellation, disable/enable, removal and fresh reinstall.");
                    SessionState.SetBool(Active, false); EditorApplication.Exit(0);
                    break;
            }
        }
        catch (Exception error) { SessionState.SetBool(Active, false); Log("FAIL " + error); Debug.LogException(error); EditorApplication.Exit(1); }
    }

    private static void Advance(int next) { SessionState.SetInt(Stage, next); _next = EditorApplication.timeSinceStartup + 3; }
    private static void Run(int next, params PackageJob[] jobs) { Advance(next); Require(PackageOperations.instance.Begin(jobs, true), "Started " + string.Join(", ", jobs.Select(job => job.name))); }
    private static PackageJob Job(string shortName, string version) => new PackageJob { id = "com.geurts.gameforge." + shortName, name = "Geurts Game Forge " + (shortName == "god" ? "God" : "Diagnostics"), version = version, source = "file:" + Path.Combine(Fixtures, shortName + "-" + version + ".tgz").Replace('\\', '/') };
    private static PackageInfo Installed(string id) => PackageInfo.GetAllRegisteredPackages().FirstOrDefault(item => item.name == id);
    private static void Require(bool value, string message) { if (!value) throw new Exception(message); Log("PASS " + message); }
    private static void Log(string text) { File.AppendAllText(Path.Combine(Evidence, "integration.txt"), DateTime.UtcNow.ToString("O") + " " + text + "\n"); Debug.Log(text); }
    private static void Guard() { if (!File.Exists(Path.Combine(Root, "GeurtsGodValidation.marker"))) throw new InvalidOperationException("This destructive test requires an isolated project with GeurtsGodValidation.marker."); }

    public static void Build()
    {
        Guard();
        if (!Resources.Load<TMPro.TMP_Settings>("TMP Settings"))
        {
            string uiPackage = Installed("com.unity.ugui").resolvedPath;
            AssetDatabase.importPackageCompleted += BuildAfterTextResources;
            AssetDatabase.ImportPackage(Path.Combine(uiPackage, "Package Resources/TMP Essential Resources.unitypackage"), false);
            return;
        }
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        new GameObject("Camera", typeof(Camera));
        DeveloperConsoleSetup.AddToScene();
        new GameObject("Runtime validation", typeof(GeurtsGodPlayerProbe));
        Directory.CreateDirectory("Assets/Validation");
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), "Assets/Validation/Runtime.unity");
        PlayerSettings.companyName = "GeurtsValidation";
        PlayerSettings.productName = "GeurtsGodValidation";
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { "Assets/Validation/Runtime.unity" }, target = BuildTarget.StandaloneWindows64, locationPathName = Path.Combine(Evidence, "Player/GeurtsGodValidation.exe"), options = BuildOptions.Development });
        File.WriteAllText(Path.Combine(Evidence, "build.txt"), result.summary.result + "\nErrors: " + result.summary.totalErrors + "\nWarnings: " + result.summary.totalWarnings + "\nSize: " + result.summary.totalSize + "\n" +
            string.Join("\n", result.steps.SelectMany(step => step.messages).Where(message => message.type == LogType.Error || message.type == LogType.Warning || message.type == LogType.Exception).Select(message => message.type + ": " + message.content)));
        EditorApplication.Exit(result.summary.result == BuildResult.Succeeded && result.summary.totalErrors == 0 && result.summary.totalWarnings == 0 ? 0 : 1);
    }
    private static void BuildAfterTextResources(string packageName)
    {
        AssetDatabase.importPackageCompleted -= BuildAfterTextResources;
        EditorApplication.delayCall += Build;
    }
}
