// IMPORTANT: Follow the installed Geurts Technical, Brick Contract, Diagnostics, Automation and Folder techniques.
// Validation-only observer. Copy temporarily to Assets/Editor; remove it and its request after reviewing evidence.
// It never saves, opens or closes scenes, stops Play Mode, changes settings, or exits the Editor.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.SceneManagement;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

[InitializeOnLoad]
public static class QuantumConsolePackageUpgrade
{
    private const string Project = "C:/Users/david/Documents/GitHub/GeurtsGameForge/UNITY_TEST_GeurtsGameForge";
    private const string Local = "C:/Users/david/Documents/GitHub/GeurtsGameForge/.local";
    private const string Package = "com.geurts.gameforge.diagnostics";
    private const string Version = "0.5.2";
    private const string Key = "QuantumConsolePackageUpgrade052";
    private static readonly string RequestPath = Path.Combine(Local, "quantum-console-upgrade-request.json");
    private static readonly string[] Settings = { "ProjectSettings/EditorBuildSettings.asset", "ProjectSettings/ProjectSettings.asset", "ProjectSettings/GeurtsGameForge/com.geurts.gameforge.diagnostics.json" };
    private static AddAndRemoveRequest _request;
    private static Operation _operation;
    private static double _idleSince;

    [Serializable] private sealed class Request { public string exactSourceURL, evidencePath, expectedProjectRoot; }
    [Serializable] private sealed class FileState { public string path, sha256; public bool exists; public long diskWriteUtcTicks; }
    [Serializable] private sealed class SceneState
    {
        public string path, name;
        public bool loaded, dirty, active;
        public string[] roots, hierarchy;
        public long diskWriteUtcTicks;
    }
    [Serializable] private sealed class Snapshot { public SceneState[] scenes; public FileState[] settings; }
    [Serializable] private sealed class Operation
    {
        public Request request;
        public string requestFingerprint, stage, startedUtc, finishedUtc, error, unityVersion;
        public string installedVersion, installedHash, installedSource, installedPackageId, hostStatus, runtimeVersion;
        public Snapshot before, after;
        public bool success, scenesPreserved, settingsPreserved, editorIdle, compilationFailed;
        public int domainReloads, editorProcessId;
    }

    static QuantumConsolePackageUpgrade() { EditorApplication.update += Tick; }

    /// <summary>Optional executeMethod entry; still requires the same exact live-project guard and explicit request.</summary>
    public static void RunForBatch() { Tick(); }

    private static void Tick()
    {
        if (!SamePath(Path.GetDirectoryName(Application.dataPath), Project) || SessionState.GetBool(Key + ".completed", false) || !File.Exists(RequestPath)) return;
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) { _idleSince = 0; return; }
        if (_idleSince == 0) { _idleSince = EditorApplication.timeSinceStartup; return; }
        if (EditorApplication.timeSinceStartup - _idleSince < 2) return;
        try
        {
            string json = ReadRequest();
            if (_operation == null)
            {
                string saved = SessionState.GetString(Key + ".operation", "");
                if (saved.Length > 0) { _operation = JsonUtility.FromJson<Operation>(saved); _operation.domainReloads++; Save(); }
                else
                {
                    var request = JsonUtility.FromJson<Request>(json);
                    Validate(request);
                    _operation = new Operation { request = request, requestFingerprint = Hash(Encoding.UTF8.GetBytes(json)), stage = "waiting-upm", startedUtc = DateTime.UtcNow.ToString("O"), unityVersion = Application.unityVersion,
                        editorProcessId = System.Diagnostics.Process.GetCurrentProcess().Id, before = Capture() };
                    if (EditorUtility.scriptCompilationFailed) throw new InvalidOperationException("Compilation errors existed before the requested upgrade; UPM was not started.");
                    Save(); Write(); // Persist before UPM can reload this assembly. Never resubmit after a reload.
                    _request = Client.AddAndRemove(new[] { request.exactSourceURL }, Array.Empty<string>());
                    return;
                }
            }
            Validate(_operation.request);
            if (_operation.requestFingerprint != Hash(Encoding.UTF8.GetBytes(json))) throw new InvalidOperationException("The explicit request changed during the upgrade; it was not resubmitted.");
            if (DateTime.UtcNow - DateTime.Parse(_operation.startedUtc).ToUniversalTime() > TimeSpan.FromMinutes(10))
                throw new TimeoutException("The requested Git version and compiled running Diagnostics host did not become ready within ten minutes.");
            if (_request != null && !_request.IsCompleted) return;
            if (_request != null && _request.Status == StatusCode.Failure) throw new InvalidOperationException("UPM failed: " + _request.Error?.message);
            if (EditorUtility.scriptCompilationFailed) throw new InvalidOperationException("Unity reports compilation errors after the package operation.");
            var installed = PackageInfo.GetAllRegisteredPackages().FirstOrDefault(item => item.name == Package);
            _operation.installedVersion = installed?.version;
            _operation.installedHash = installed?.git?.hash;
            _operation.installedSource = installed?.source.ToString();
            _operation.installedPackageId = installed?.packageId;
            bool hostReady = ReadHost();
            string commit = _operation.request.exactSourceURL.Split('#')[1];
            bool packageReady = installed?.source == PackageSource.Git && installed.version == Version && string.Equals(installed.git?.hash, commit, StringComparison.OrdinalIgnoreCase)
                && installed.packageId.EndsWith(_operation.request.exactSourceURL, StringComparison.OrdinalIgnoreCase);
            if (packageReady && hostReady) { Finish(null); return; }
        }
        catch (Exception error)
        {
            if (_operation != null) Finish(error.ToString());
            else { SessionState.SetBool(Key + ".completed", true); Debug.LogError("Quantum Console upgrade request rejected: " + error.Message); }
        }
    }

    private static string ReadRequest()
    {
        CheckLocalPath(RequestPath);
        return File.ReadAllText(RequestPath);
    }

    private static void Validate(Request request)
    {
        if (request == null || !SamePath(request.expectedProjectRoot, Project) || !SamePath(request.expectedProjectRoot, Path.GetDirectoryName(Application.dataPath)))
            throw new InvalidOperationException("Request must name the exact expected live Unity project.");
        if (!Regex.IsMatch(request.exactSourceURL ?? "", @"\Ahttps://github\.com/Geurtsy/com\.geurts\.gameforge\.diagnostics\.git#[0-9a-fA-F]{40}\z"))
            throw new InvalidOperationException("Only Diagnostics' canonical Git URL pinned to a full commit SHA is allowed.");
        CheckLocalPath(request.evidencePath);
        if (!string.Equals(Path.GetExtension(request.evidencePath), ".json", StringComparison.OrdinalIgnoreCase) || SamePath(request.evidencePath, RequestPath))
            throw new InvalidOperationException("Evidence must be a separate JSON file below the repository .local directory.");
        if (!Directory.Exists(Path.GetDirectoryName(request.evidencePath))) throw new InvalidOperationException("Create the intended evidence parent before requesting the upgrade.");
    }

    private static void CheckLocalPath(string path)
    {
        if (string.IsNullOrEmpty(path) || !Path.IsPathRooted(path)) throw new InvalidOperationException("Request/evidence paths must be absolute.");
        string full = Path.GetFullPath(path), boundary = Path.GetFullPath(Local).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!full.StartsWith(boundary, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Request/evidence path is outside the intended repository .local directory.");
        for (string current = full; !string.IsNullOrEmpty(current); current = Path.GetDirectoryName(current))
            if ((File.Exists(current) || Directory.Exists(current)) && (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidOperationException("Linked request/evidence paths are not allowed: " + current);
    }

    private static bool SamePath(string first, string second) => !string.IsNullOrEmpty(first) && !string.IsNullOrEmpty(second) &&
        string.Equals(Path.GetFullPath(first).TrimEnd('/', '\\'), Path.GetFullPath(second).TrimEnd('/', '\\'), StringComparison.OrdinalIgnoreCase);

    private static Snapshot Capture()
    {
        var scenes = new SceneState[SceneManager.sceneCount];
        for (int i = 0; i < scenes.Length; i++)
        {
            var scene = SceneManager.GetSceneAt(i);
            var roots = scene.isLoaded ? scene.GetRootGameObjects() : Array.Empty<GameObject>();
            var hierarchy = new List<string>();
            foreach (var root in roots) Walk(root.transform, "", hierarchy);
            string diskPath = string.IsNullOrEmpty(scene.path) ? "" : Path.Combine(Project, scene.path);
            scenes[i] = new SceneState { path = scene.path, name = scene.name, loaded = scene.isLoaded, dirty = scene.isDirty, active = scene == SceneManager.GetActiveScene(),
                roots = roots.Select(item => item.name).OrderBy(item => item, StringComparer.Ordinal).ToArray(), hierarchy = hierarchy.OrderBy(item => item, StringComparer.Ordinal).ToArray(),
                diskWriteUtcTicks = File.Exists(diskPath) ? File.GetLastWriteTimeUtc(diskPath).Ticks : 0 };
        }
        return new Snapshot { scenes = scenes, settings = Settings.Select(path =>
        {
            string full = Path.Combine(Project, path); bool exists = File.Exists(full);
            return new FileState { path = path, exists = exists, sha256 = exists ? Hash(File.ReadAllBytes(full)) : "", diskWriteUtcTicks = exists ? File.GetLastWriteTimeUtc(full).Ticks : 0 };
        }).ToArray() };
    }

    private static void Walk(Transform transform, string parent, List<string> paths)
    {
        string path = parent + "/" + transform.GetSiblingIndex() + ":" + transform.name;
        paths.Add(path);
        foreach (Transform child in transform) Walk(child, path, paths);
    }

    private static bool ReadHost()
    {
        var assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(item => item.GetName().Name == "Geurts.GameForge.God");
        var host = assembly?.GetType("Geurts.GameForge.God.BrickHost")?.GetProperty("Current")?.GetValue(null);
        var registration = host?.GetType().GetMethod("Find")?.Invoke(host, new object[] { Package });
        _operation.hostStatus = registration?.GetType().GetProperty("Status")?.GetValue(registration)?.ToString() ?? "Unavailable";
        var brick = registration?.GetType().GetProperty("Brick")?.GetValue(registration);
        _operation.runtimeVersion = brick?.GetType().GetProperty("Version")?.GetValue(brick)?.ToString();
        return _operation.hostStatus == "RUNNING" && _operation.runtimeVersion == Version;
    }

    private static void Save() { SessionState.SetString(Key + ".operation", JsonUtility.ToJson(_operation)); }
    private static void Write() { Validate(_operation.request); File.WriteAllText(_operation.request.evidencePath, JsonUtility.ToJson(_operation, true)); }
    private static void Finish(string error)
    {
        _operation.after = Capture();
        _operation.scenesPreserved = JsonUtility.ToJson(new Snapshot { scenes = _operation.before.scenes }) == JsonUtility.ToJson(new Snapshot { scenes = _operation.after.scenes });
        _operation.settingsPreserved = JsonUtility.ToJson(new Snapshot { settings = _operation.before.settings }) == JsonUtility.ToJson(new Snapshot { settings = _operation.after.settings });
        _operation.editorIdle = !EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling && !EditorApplication.isUpdating;
        _operation.compilationFailed = EditorUtility.scriptCompilationFailed;
        _operation.success = error == null && _operation.scenesPreserved && _operation.settingsPreserved && _operation.editorIdle && !_operation.compilationFailed;
        _operation.error = error ?? (_operation.success ? "" : "Scene or protected settings preservation check failed.");
        _operation.stage = _operation.success ? "complete" : "failed"; _operation.finishedUtc = DateTime.UtcNow.ToString("O");
        Save(); SessionState.SetBool(Key + ".completed", true); EditorApplication.update -= Tick;
        Write(); // Leave both the verified request and observer for the operator to remove; never delete user paths.
    }

    private static string Hash(byte[] bytes) { using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant(); }
}
