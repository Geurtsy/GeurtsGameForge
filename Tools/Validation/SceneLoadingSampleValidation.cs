// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// ISOLATED VALIDATION ONLY. Copy into Assets/Editor of a disposable project with
// SceneLoadingSampleValidation.marker at its root. Run each entry point in a separate
// Editor invocation without -quit; Import first, then ValidateAssets after compilation.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using Geurts.GameForge.God;
using UnityEditor;
using UnityEditor.PackageManager.UI;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Tests supported UPM sample import and the real sample menu action without changing scenes or settings.</summary>
public static class SceneLoadingSampleValidation
{
    private const string PackageId = "com.geurts.gameforge.sceneloading";
    private const string SampleName = "Custom Presentation";
    private const string AssetFolder = "Assets/_Project/Settings/Resources/GeurtsSceneLoadingSamples";
    private static Result _result;
    private static string _before;
    private static string[] _first, _second, _secondSerialized;
    private static UnityEngine.Object[] _selection;

    /// <summary>Imports the installed package sample using Unity's supported Sample API, without overwriting earlier imports.</summary>
    public static void Import()
    {
        Begin("import");
        try
        {
            Guard();
            string before = CapturePreservedState();
            Sample[] matches = Sample.FindByPackage(PackageId, "0.1.0").Where(sample => sample.displayName == SampleName).ToArray();
            Check("One declared Custom Presentation sample", matches.Length == 1, "Found " + matches.Length);
            if (matches.Length != 1) throw new InvalidOperationException("Expected exactly one declared sample.");
            Sample sample = matches[0];
            _result.importPath = sample.importPath;
            _result.alreadyImported = sample.isImported;
            bool imported = sample.isImported || sample.Import(Sample.ImportOptions.HideImportWindow);
            Check("Supported sample import succeeded", imported, sample.importPath);
            Check("Imported sample files exist", Directory.Exists(sample.importPath)
                && Directory.GetFiles(sample.importPath, "*.cs", SearchOption.AllDirectories).Length >= 4, sample.importPath);
            Check("Import preserved open scenes and project settings", before == CapturePreservedState(), "Scene objects, dirty/active setup, scene files, ProjectSettings and Play options compared.");
            Finish();
        }
        catch (Exception error) { Fail(error); }
    }

    /// <summary>Invokes the menu twice, verifies unique Resources assets and native Undo/Redo, then leaves the second pair undone.</summary>
    public static void ValidateAssets()
    {
        Begin("assets");
        try
        {
            Guard();
            Type setup = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType("Geurts.GameForge.SceneLoading.Samples.Editor.CreateSamplePresentationAssets", false))
                .FirstOrDefault(type => type != null);
            if (setup == null) throw new InvalidOperationException("Imported sample Editor assembly is unavailable. Run Import, allow compilation, then launch ValidateAssets separately.");
            MethodInfo create = setup.GetMethod("Create", BindingFlags.Public | BindingFlags.Static);
            if (create == null) throw new MissingMethodException(setup.FullName, "Create");
            _selection = Selection.objects;
            _before = CapturePreservedState();
            string[] existing = Assets();
            create.Invoke(null, null);
            _first = Assets().Except(existing, StringComparer.Ordinal).OrderBy(path => path).ToArray();
            VerifyPair("First invocation", _first);
            string[] afterFirst = Assets();
            create.Invoke(null, null);
            _second = Assets().Except(afterFirst, StringComparer.Ordinal).OrderBy(path => path).ToArray();
            VerifyPair("Second invocation", _second);
            _secondSerialized = _second.Select(path => EditorJsonUtility.ToJson(AssetDatabase.LoadMainAssetAtPath(path))).ToArray();
            Check("Repeated creation used distinct paths", _first.Length == 2 && _second.Length == 2 && !_first.Intersect(_second).Any(), string.Join("; ", _first.Concat(_second)));
            Check("Preexisting sample assets preserved", existing.All(path => AssetDatabase.LoadMainAssetAtPath(path)), string.Join("; ", existing));
            Check("Creation preserved open scenes and project settings", _before == CapturePreservedState(), "Compared before and after both menu actions.");
            _result.retainedAssetPaths = _first;
            _result.undoneAssetPaths = _second;
            _result.resourceKeys = _first.Select(ResourceKey).ToArray();
            Undo.FlushUndoRecordObjects();
            Undo.PerformUndo();
            EditorApplication.delayCall += AfterUndo;
        }
        catch (Exception error) { Fail(error); }
    }

    private static void AfterUndo()
    {
        try
        {
            Check("Undo removed the second created pair from AssetDatabase", _second.Length == 2
                && _second.All(path => AssetDatabase.LoadMainAssetAtPath(path) == null), string.Join("; ", _second));
            Check("Undo removed serialized objects from the second created pair", ObjectsAreAbsent(_second), string.Join("; ", _second));
            // RegisterCreatedObjectUndo promises object destruction, not deletion of asset containers.
            // Record Unity's remaining files instead of treating native empty containers as a failure.
            _result.undoRetainedFiles = _second.Where(File.Exists).ToArray();
            Check("Undo preserved the first created pair", _first.Length == 2
                && _first.All(path => AssetDatabase.LoadMainAssetAtPath(path)), string.Join("; ", _first));
            Check("Undo preserved open scenes and project settings", _before == CapturePreservedState(), "Compared scene and project state after actual Undo.PerformUndo.");
            Undo.PerformRedo();
            EditorApplication.delayCall += AfterRedo;
        }
        catch (Exception error) { Fail(error); }
    }

    private static void AfterRedo()
    {
        try
        {
            VerifyPair("Redo", _second);
            string[] restored = _second.Select(path => AssetDatabase.LoadMainAssetAtPath(path))
                .Select(asset => asset ? EditorJsonUtility.ToJson(asset) : "missing").ToArray();
            Check("Redo restored the original serialized sample configuration", restored.SequenceEqual(_secondSerialized),
                "Compared full EditorJsonUtility serialization, including names and configurable presentation fields.");
            Check("Redo preserved open scenes and project settings", _before == CapturePreservedState(), "Compared scene and project state after actual Undo.PerformRedo.");
            Undo.PerformUndo();
            EditorApplication.delayCall += AfterFinalUndo;
        }
        catch (Exception error) { Fail(error); }
    }

    private static void AfterFinalUndo()
    {
        try
        {
            Check("Final Undo removed the second pair again", ObjectsAreAbsent(_second), string.Join("; ", _second));
            Check("Final Undo retained the first usable Resources pair", _first.Length == 2 && _first.All(path =>
                AssetDatabase.LoadMainAssetAtPath(path) && Resources.Load(ResourceKey(path)) == AssetDatabase.LoadMainAssetAtPath(path)), string.Join("; ", _first));
            Check("Final Undo preserved open scenes and project settings", _before == CapturePreservedState(), "First created pair remains available for runtime presentation smoke.");
            _result.undoRetainedFiles = _second.Where(File.Exists).ToArray();
            _result.undoFileObservation = _result.undoRetainedFiles.Length == 0 ? "No empty asset containers remained after Undo."
                : "Native Undo destroyed the serialized objects but retained asset containers on disk. No custom deletion was performed; native Redo restoration was tested.";
            Selection.objects = _selection ?? Array.Empty<UnityEngine.Object>();
            Finish();
        }
        catch (Exception error) { Fail(error); }
    }

    private static bool ObjectsAreAbsent(string[] paths) => paths.Length == 2 && paths.All(path =>
        AssetDatabase.LoadAllAssetsAtPath(path).All(asset => !asset) && !Resources.Load(ResourceKey(path)));

    private static void VerifyPair(string owner, string[] paths)
    {
        Check(owner + " created exactly two assets", paths.Length == 2, string.Join("; ", paths));
        var types = paths.Select(path => AssetDatabase.LoadMainAssetAtPath(path)?.GetType().FullName).ToArray();
        Check(owner + " created transition and screen types", types.Contains("Geurts.GameForge.SceneLoading.Samples.ParticleBurstTransition")
            && types.Contains("Geurts.GameForge.SceneLoading.Samples.StageCardLoadingScreen"), string.Join("; ", types));
        foreach (string path in paths)
            Check(owner + " Resources resolves " + ResourceKey(path), Resources.Load(ResourceKey(path)) == AssetDatabase.LoadMainAssetAtPath(path), path);
    }

    private static string[] Assets() => !AssetDatabase.IsValidFolder(AssetFolder) ? Array.Empty<string>()
        : AssetDatabase.FindAssets("t:ScriptableObject", new[] { AssetFolder }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(path => path).ToArray();

    private static string ResourceKey(string path)
    {
        int start = path.IndexOf("/Resources/", StringComparison.Ordinal) + "/Resources/".Length;
        return path.Substring(start, path.Length - start - ".asset".Length);
    }

    private static string CapturePreservedState()
    {
        var lines = new List<string>
        {
            "Active:" + SceneManager.GetActiveScene().handle,
            "PlayOptions:" + EditorSettings.enterPlayModeOptionsEnabled + ":" + (int)EditorSettings.enterPlayModeOptions,
            "PlayStart:" + AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene)
        };
        foreach (SceneSetup setup in EditorSceneManager.GetSceneManagerSetup())
            lines.Add("Setup:" + setup.path + ":" + setup.isActive + ":" + setup.isLoaded);
        for (int index = 0; index < SceneManager.sceneCount; index++)
        {
            Scene scene = SceneManager.GetSceneAt(index);
            lines.Add("Scene:" + scene.handle + ":" + scene.path + ":" + scene.isLoaded + ":" + scene.isDirty);
            if (!string.IsNullOrEmpty(scene.path) && File.Exists(scene.path)) lines.Add("SceneDisk:" + scene.path + ":" + Hash(scene.path));
            if (!scene.isLoaded) continue;
            foreach (GameObject root in scene.GetRootGameObjects())
                foreach (Transform item in root.GetComponentsInChildren<Transform>(true))
                {
                    lines.Add("GameObject:" + item.gameObject.GetInstanceID() + ":" + EditorJsonUtility.ToJson(item.gameObject));
                    foreach (Component component in item.GetComponents<Component>())
                        lines.Add(component ? "Component:" + component.GetInstanceID() + ":" + EditorJsonUtility.ToJson(component) : "MissingComponent");
                }
        }
        string projectSettings = Path.GetFullPath(Path.Combine(Application.dataPath, "../ProjectSettings"));
        foreach (string path in Directory.GetFiles(projectSettings, "*", SearchOption.AllDirectories).OrderBy(path => path, StringComparer.Ordinal))
            lines.Add("ProjectSetting:" + path + ":" + Hash(path));
        return string.Join("\n", lines);
    }

    private static string Hash(string path)
    {
        using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path)));
    }

    private static void Guard()
    {
        if (!File.Exists(Path.Combine(Application.dataPath, "../SceneLoadingSampleValidation.marker")))
            throw new InvalidOperationException("Missing SceneLoadingSampleValidation.marker; only run in a disposable validation project.");
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
            throw new InvalidOperationException("Run in Edit Mode after compilation finishes.");
    }

    private static void Begin(string stage)
    {
        ForgeLog.RegisterTopics("SceneLoadingValidation");
        _result = new Result { stage = stage, unityVersion = Application.unityVersion, utc = DateTime.UtcNow.ToString("O") };
    }

    private static void Check(string name, bool passed, string details)
    {
        _result.checks.Add(new CheckResult { name = name, passed = passed, details = details });
    }

    private static void Fail(Exception error)
    {
        _result.error = error.ToString();
        ForgeLog.Exception(error, null, "SceneLoadingValidation");
        Finish();
    }

    private static void Finish()
    {
        _result.passed = string.IsNullOrEmpty(_result.error) && _result.checks.All(check => check.passed);
        string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../Library/SceneLoadingSampleValidation"));
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, _result.stage + ".json");
        File.WriteAllText(path, JsonUtility.ToJson(_result, true));
        ForgeLog.Info("SCENE_LOADING_SAMPLE_VALIDATION " + (_result.passed ? "PASS " : "FAIL ") + path,
            FORGE_AUDIENCE.DEVELOPER, null, "SceneLoadingValidation");
        EditorApplication.Exit(_result.passed ? 0 : 2);
    }

    [Serializable] private sealed class Result
    {
        public string stage, unityVersion, utc, importPath, error, undoFileObservation;
        public bool passed, alreadyImported;
        public string[] retainedAssetPaths, undoneAssetPaths, resourceKeys, undoRetainedFiles;
        public List<CheckResult> checks = new List<CheckResult>();
    }
    [Serializable] private sealed class CheckResult { public string name, details; public bool passed; }
}
