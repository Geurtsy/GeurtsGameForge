// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// Temporary Editor observer: copy into Assets/Editor only for an explicitly configured migration, then remove it.
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.SceneManagement;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

/// <summary>Changes explicitly selected package sources through UPM without opening or saving scenes.</summary>
[InitializeOnLoad]
public static class GodRepositoryMigration
{
    [Serializable] private sealed class Configuration
    {
        public bool authorized;
        public string requestId;
        public string expectedProjectRoot;
        public string godSource;
        public string godVersion;
        public string godCommit;
        public string documentationSource;
        public string documentationVersion = "0.8.1";
        public string documentationCommit;
        public bool exitOnCompletion;
    }

    [Serializable] private sealed class SceneRecord
    {
        public string path, name;
        public bool loaded, dirty, active;
        public string[] roots;
        public long diskWriteUtcTicks;
    }

    [Serializable] private sealed class PackageRecord
    {
        public string id, version, source, packageId, resolvedPath, commit;
    }

    [Serializable] private sealed class Operation
    {
        public string requestId, stage, startedUtc, finishedUtc, message, unityVersion;
        public bool succeeded;
        public int reloads;
        public Configuration configuration;
        public SceneRecord[] scenesBefore, scenesAfter;
        public PackageRecord[] packages;
    }

    private const string God = "com.geurts.gameforge.god";
    private const string Documentation = "com.geurts.gameforge.documentation";
    private static string Root => Path.GetFullPath(Path.Combine(Application.dataPath, "..")).TrimEnd(Path.DirectorySeparatorChar);
    private static string DirectoryPath => Path.Combine(Root, "Library/GeurtsGameForge");
    private static string ConfigurationPath => Path.Combine(DirectoryPath, "GodRepositoryMigration.json");
    private static string StatePath => Path.Combine(DirectoryPath, "GodRepositoryMigration.state.json");
    private static string ResultPath => Path.Combine(DirectoryPath, "GodRepositoryMigration.result.json");
    private static Operation _operation;
    private static AddAndRemoveRequest _add;
    private static ListRequest _list;
    private static double _nextCheck;

    static GodRepositoryMigration()
    {
        EditorApplication.update += Tick;
    }

    /// <summary>Starts or resumes the exact authorized request from the project's Library configuration.</summary>
    public static void Run()
    {
        if (!File.Exists(ConfigurationPath)) throw new InvalidOperationException("Explicit migration configuration is missing: " + ConfigurationPath);
        Tick();
    }

    private static void Tick()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.timeSinceStartup < _nextCheck) return;
        try
        {
            if (_operation == null && !LoadAuthorizedOperation()) return;
            if (_operation.stage == "complete") return;
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Package migration requires Edit Mode. Scenes were not opened or saved.");
            if (EditorUtility.scriptCompilationFailed) throw new InvalidOperationException("Unity reports compilation errors; migration cannot be verified.");
            if (DateTime.UtcNow - DateTime.Parse(_operation.startedUtc).ToUniversalTime() > TimeSpan.FromMinutes(12))
                throw new TimeoutException("UPM did not resolve the requested package identities, versions and sources within 12 minutes.");

            if (_operation.stage == "ready")
            {
                _operation.scenesBefore = CaptureScenes();
                _operation.stage = "waiting-upm";
                _operation.message = "Calling Unity Package Manager AddAndRemove with explicit sources and no removals.";
                Save(); // Persist intent before Unity can reload assemblies.
                var sources = string.IsNullOrWhiteSpace(_operation.configuration.documentationSource)
                    ? new[] { _operation.configuration.godSource }
                    : new[] { _operation.configuration.documentationSource, _operation.configuration.godSource };
                _add = Client.AddAndRemove(sources, Array.Empty<string>());
                return;
            }

            if (_add != null)
            {
                if (!_add.IsCompleted) return;
                if (_add.Status == StatusCode.Failure) throw new InvalidOperationException("UPM migration failed: " + _add.Error?.message);
                _add = null;
            }
            if (_list == null) { _list = Client.List(true, true); return; }
            if (!_list.IsCompleted) return;
            if (_list.Status == StatusCode.Failure) throw new InvalidOperationException("UPM verification failed: " + _list.Error?.message);
            var packages = _list.Result.ToArray();
            _list = null;
            var configuration = _operation.configuration;
            var god = packages.SingleOrDefault(item => item.name == God);
            var documentation = packages.SingleOrDefault(item => item.name == Documentation);
            if (!Matches(god, configuration.godVersion, configuration.godSource, configuration.godCommit) ||
                !Matches(documentation, configuration.documentationVersion, configuration.documentationSource, configuration.documentationCommit))
            {
                _operation.message = "Waiting for Unity to register the exact requested package versions and sources.";
                Save();
                _nextCheck = EditorApplication.timeSinceStartup + 1;
                return;
            }
            var registered = PackageInfo.GetAllRegisteredPackages();
            if (!Matches(registered.SingleOrDefault(item => item.name == God), configuration.godVersion, configuration.godSource, configuration.godCommit) ||
                !Matches(registered.SingleOrDefault(item => item.name == Documentation), configuration.documentationVersion, configuration.documentationSource, configuration.documentationCommit))
            { _nextCheck = EditorApplication.timeSinceStartup + 1; return; }
            _operation.packages = new[] { Describe(god), Describe(documentation) };
            _operation.scenesAfter = CaptureScenes();
            if (!ScenesEqual(_operation.scenesBefore, _operation.scenesAfter))
                throw new InvalidOperationException("Package sources resolved, but the scene inventory changed during migration. No scene was opened or saved by this observer.");
            Complete(true, "Exact package identities, versions and sources verified through UPM and registered PackageInfo. Scene paths, dirty state, active scene, root names and scene-file timestamps are unchanged.");
        }
        catch (Exception error)
        {
            if (_operation == null) { Debug.LogError("God repository migration configuration rejected: " + error.Message); EditorApplication.update -= Tick; return; }
            Complete(false, error.ToString());
        }
    }

    private static bool LoadAuthorizedOperation()
    {
        if (!File.Exists(ConfigurationPath)) return false;
        var configuration = JsonUtility.FromJson<Configuration>(File.ReadAllText(ConfigurationPath));
        if (configuration == null || !configuration.authorized) return false;
        if (string.IsNullOrWhiteSpace(configuration.requestId) || string.IsNullOrWhiteSpace(configuration.expectedProjectRoot) ||
            !SamePath(configuration.expectedProjectRoot, Root)) throw new InvalidOperationException("Request ID and exact expected project root are required.");
        ValidateTarget(configuration.godSource, configuration.godVersion, configuration.godCommit, true);
        ValidateTarget(configuration.documentationSource, configuration.documentationVersion, configuration.documentationCommit, false);
        if (File.Exists(StatePath))
        {
            var saved = JsonUtility.FromJson<Operation>(File.ReadAllText(StatePath));
            if (saved?.requestId == configuration.requestId)
            {
                if (saved.stage == "complete") return false;
                if (JsonUtility.ToJson(saved.configuration) != JsonUtility.ToJson(configuration))
                    throw new InvalidOperationException("An active request's configuration changed. Restore it before resuming.");
                _operation = saved;
                _operation.reloads++;
                Save();
                return true;
            }
            if (saved != null && saved.stage != "complete") throw new InvalidOperationException("Another migration request is still active.");
        }
        _operation = new Operation { requestId = configuration.requestId, configuration = configuration, stage = "ready", startedUtc = DateTime.UtcNow.ToString("O"), unityVersion = Application.unityVersion };
        Save();
        return true;
    }

    private static void ValidateTarget(string source, string version, string commit, bool sourceRequired)
    {
        if (string.IsNullOrWhiteSpace(version)) throw new InvalidOperationException("Every expected package version must be explicit.");
        if (string.IsNullOrWhiteSpace(source))
        { if (sourceRequired || !string.IsNullOrEmpty(commit)) throw new InvalidOperationException("The exact package source is required."); return; }
        if (source.StartsWith("file:", StringComparison.Ordinal))
        {
            string path = source.Substring(5);
            if (!Path.IsPathRooted(path) || !File.Exists(Path.Combine(path, "package.json")) || !string.IsNullOrEmpty(commit))
                throw new InvalidOperationException("Local validation requires an existing absolute package root and no Git commit.");
            return;
        }
        if (!source.StartsWith("https://github.com/", StringComparison.Ordinal) || commit?.Length != 40 ||
            !commit.All(Uri.IsHexDigit) || !source.EndsWith("#" + commit, StringComparison.Ordinal))
            throw new InvalidOperationException("Git migration requires an HTTPS GitHub source pinned to the exact expected 40-character commit.");
    }

    private static bool Matches(PackageInfo package, string version, string source, string commit)
    {
        if (package == null || package.version != version) return false;
        if (string.IsNullOrWhiteSpace(source)) return true;
        if (source.StartsWith("file:", StringComparison.Ordinal))
            return package.source == PackageSource.Local && SamePath(package.resolvedPath, source.Substring(5));
        return package.source == PackageSource.Git && package.git?.hash == commit && package.packageId == package.name + "@" + source;
    }

    private static PackageRecord Describe(PackageInfo package) => new PackageRecord
    { id = package.name, version = package.version, source = package.source.ToString(), packageId = package.packageId, resolvedPath = package.resolvedPath, commit = package.git?.hash };

    private static SceneRecord[] CaptureScenes()
    {
        var result = new SceneRecord[SceneManager.sceneCount];
        var active = SceneManager.GetActiveScene();
        for (int index = 0; index < result.Length; index++)
        {
            var scene = SceneManager.GetSceneAt(index);
            string absolutePath = string.IsNullOrEmpty(scene.path) ? null : Path.Combine(Root, scene.path);
            result[index] = new SceneRecord { path = scene.path, name = scene.name, loaded = scene.isLoaded, dirty = scene.isDirty, active = scene == active,
                roots = scene.isLoaded ? scene.GetRootGameObjects().Select(item => item.name).ToArray() : Array.Empty<string>(),
                diskWriteUtcTicks = absolutePath != null && File.Exists(absolutePath) ? File.GetLastWriteTimeUtc(absolutePath).Ticks : 0 };
        }
        return result;
    }

    private static bool ScenesEqual(SceneRecord[] before, SceneRecord[] after) => before != null && before.Length == after.Length &&
        before.Select(JsonUtility.ToJson).SequenceEqual(after.Select(JsonUtility.ToJson));
    private static bool SamePath(string left, string right) => string.Equals(Path.GetFullPath(left).TrimEnd('/', '\\'), Path.GetFullPath(right).TrimEnd('/', '\\'), StringComparison.OrdinalIgnoreCase);
    private static void Save() { Directory.CreateDirectory(DirectoryPath); File.WriteAllText(StatePath, JsonUtility.ToJson(_operation, true)); }

    private static void Complete(bool succeeded, string message)
    {
        _operation.succeeded = succeeded;
        _operation.stage = "complete";
        _operation.finishedUtc = DateTime.UtcNow.ToString("O");
        _operation.message = message;
        if (_operation.scenesAfter == null) _operation.scenesAfter = CaptureScenes();
        Save();
        File.WriteAllText(ResultPath, JsonUtility.ToJson(_operation, true));
        EditorApplication.update -= Tick;
        if (succeeded) Debug.Log("God repository migration: " + message); else Debug.LogError("God repository migration: " + message);
        if (_operation.configuration.exitOnCompletion && Application.isBatchMode) EditorApplication.Exit(succeeded ? 0 : 1);
    }
}
