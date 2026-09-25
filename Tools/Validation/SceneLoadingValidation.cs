// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// Copy into a marked isolated project's Assets/Editor. Never use in the live project.
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;

/// <summary>Installs this task's local source packages through Unity's package manager in a marked fixture only.</summary>
public static class SceneLoadingValidation
{
    private static AddAndRemoveRequest _request;

    /// <summary>Resolves God and Scene Loading together without changing any live project or published source.</summary>
    public static void Install()
    {
        string project = Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath, ".."));
        if (!File.Exists(Path.Combine(project, "SceneLoadingValidation.marker"))) throw new InvalidOperationException("Missing isolated SceneLoadingValidation.marker.");
        string repository = Path.GetDirectoryName(project);
        string god = Path.GetFullPath(Path.Combine(repository, "../com.geurts.gameforge.god"));
        string scenes = Path.GetFullPath(Path.Combine(repository, "../com.geurts.gameforge.sceneloading"));
        if (!File.Exists(Path.Combine(god, "package.json")) || !File.Exists(Path.Combine(scenes, "package.json"))) throw new InvalidOperationException("Local source packages are missing.");
        _request = Client.AddAndRemove(new[] { "file:" + god.Replace('\\', '/'), "file:" + scenes.Replace('\\', '/') });
        EditorApplication.update += Poll;
    }

    private static void Poll()
    {
        if (_request == null || !_request.IsCompleted) return;
        EditorApplication.update -= Poll;
        string evidence = Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath, "../Library/SceneLoadingValidation"));
        Directory.CreateDirectory(evidence);
        if (_request.Status == StatusCode.Failure)
        {
            File.WriteAllText(Path.Combine(evidence, "install.txt"), _request.Error.message);
            EditorApplication.Exit(1); return;
        }
        File.WriteAllText(Path.Combine(evidence, "install.txt"), string.Join("\n", _request.Result.Where(package => package.name.StartsWith("com.geurts.gameforge.", StringComparison.Ordinal)).Select(package => package.name + " " + package.version + " " + package.resolvedPath)));
        EditorApplication.Exit(0);
    }
}
