// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// This observer has no God assembly reference, so it can verify a fresh installation.
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

[InitializeOnLoad]
public static class GitInstallValidation
{
    private const string Key = "GeurtsGitInstall.Stage";
    private static readonly string[] Ids = { "com.geurts.gameforge.documentation", "com.geurts.gameforge.god", "com.geurts.gameforge.diagnostics" };
    private static readonly string[] Versions = { "0.8.1", "0.6.4", "0.4.2" };
    private static readonly string[] Sources = {
        "https://github.com/Geurtsy/com.geurts.gameforge.documentation.git#6fea33a350f41dfd86b53fad7bf1682d06f4c26c",
        "https://github.com/Geurtsy/com.geurts.gameforge.god.git#v0.6.4",
        "https://github.com/Geurtsy/com.geurts.gameforge.diagnostics.git#e11fed0995dd23508cbb7c5510a634f329eb0a78" };
    private static string Root => Path.GetDirectoryName(Application.dataPath);
    private static string Evidence => Path.GetFullPath(Path.Combine(Root, "../Evidence/git-install.txt"));
    private static AddRequest _request;
    static GitInstallValidation() { EditorApplication.update += Tick; }
    /// <summary>Installs the pinned standalone packages in an explicitly marked isolated project.</summary>
    public static void Run()
    {
        if (!File.Exists(Path.Combine(Root, "GeurtsGodValidation.marker"))) throw new InvalidOperationException("Isolated validation project required.");
        File.WriteAllText(Evidence, "Unity " + Application.unityVersion + " actual installation from pinned standalone Git releases\n");
        SessionState.SetInt(Key, 1); Dispatch(0);
    }
    private static void Dispatch(int index)
    {
        SessionState.SetString(Key + ".deadline", DateTime.UtcNow.AddMinutes(4).ToString("O"));
        File.AppendAllText(Evidence, "Installing " + Sources[index] + "\n");
        _request = Client.Add(Sources[index]);
    }
    private static void Tick()
    {
        int stage = SessionState.GetInt(Key, 0);
        if (stage == 0 || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        try
        {
            int index = stage - 1;
            if (_request != null && !_request.IsCompleted) return;
            if (_request?.Status == StatusCode.Failure) throw new Exception(_request.Error.message);
            var installed = PackageInfo.GetAllRegisteredPackages().FirstOrDefault(item => item.name == Ids[index]);
            if (installed?.source != PackageSource.Git || installed.version != Versions[index] || !installed.packageId.EndsWith(Sources[index], StringComparison.Ordinal))
            {
                if (DateTime.UtcNow > DateTime.Parse(SessionState.GetString(Key + ".deadline", ""))) throw new Exception("Requested Git package did not become installed: " + Ids[index]);
                return;
            }
            File.AppendAllText(Evidence, "PASS " + installed.name + " " + installed.version + " Git commit " + installed.git.hash + "\n");
            _request = null;
            if (stage < Ids.Length) { SessionState.SetInt(Key, stage + 1); Dispatch(stage); return; }
            var runtime = AppDomain.CurrentDomain.GetAssemblies().Single(item => item.GetName().Name == "Geurts.GameForge.God");
            var host = runtime.GetType("Geurts.GameForge.God.BrickHost");
            var registry = host.GetProperty("Current").GetValue(null);
            if (registry == null) return;
            foreach (var id in Ids.Skip(1))
            {
                var registration = registry.GetType().GetMethod("Find").Invoke(registry, new object[] { id });
                if (registration == null || registration.GetType().GetProperty("Status").GetValue(registration).ToString() != "RUNNING") throw new Exception("Installed Git brick did not start: " + id);
            }
            File.AppendAllText(Evidence, "COMPLETE Documentation, God and Diagnostics installed from pinned standalone releases; God and Diagnostics registered and running after compilation.\n");
            SessionState.SetInt(Key, 0); EditorApplication.Exit(0);
        }
        catch (Exception error) { File.AppendAllText(Evidence, "FAIL " + error); SessionState.SetInt(Key, 0); Debug.LogException(error); EditorApplication.Exit(1); }
    }
}
