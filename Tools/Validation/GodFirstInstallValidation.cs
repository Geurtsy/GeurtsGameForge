// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using Geurts.GameForge.God.Editor;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

/// <summary>Exercises optional documentation package installation only in the isolated Forge fixture.</summary>
public static class GodFirstInstallValidation
{
    private const string Fixture = "C:/Users/david/Documents/GitHub/GeurtsGameForge/.local/bf/Project";
    private static Request _request;
    private static double _deadline;

    /// <summary>Configures the authored frame assets through Unity's actual texture importer.</summary>
    public static void ConfigureArtwork()
    {
        try
        {
            Guard();
            foreach (string name in new[] { "ForgeFurnaceIdle.png", "ForgeFurnaceWorking.png", "ForgeFurnaceOutlined.png" })
            {
                string path = "Packages/com.geurts.gameforge.god/Editor/Art/" + name;
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (!importer) throw new Exception("Missing importer: " + path);
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.maxTextureSize = 2048;
                importer.alphaIsTransparency = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.filterMode = FilterMode.Bilinear;
                importer.SaveAndReimport();
            }
            var atlas = AssetDatabase.LoadAssetAtPath<Texture2D>("Packages/com.geurts.gameforge.god/Editor/Art/ForgeFurnaceWorking.png");
            if (!atlas || atlas.width != 1536 || atlas.height != 1024) throw new Exception("Atlas size was changed on import.");
            EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }

    /// <summary>Removes the companion through Unity's supported package API before the God-only check.</summary>
    public static void RemoveDocumentation()
    {
        Guard();
        EditorApplication.LockReloadAssemblies();
        _request = Client.Remove("com.geurts.gameforge.documentation");
        BeginWait();
    }

    /// <summary>Restores the companion's development source through Unity's package API.</summary>
    public static void RestoreDocumentation()
    {
        Guard();
        EditorApplication.LockReloadAssemblies();
        _request = Client.Add("file:C:/Users/david/Documents/GitHub/com.geurts.gameforge.documentation");
        BeginWait();
    }

    /// <summary>Verifies God and its dashboard actually load with no Documentation package or snapshot.</summary>
    public static void VerifyGodAlone()
    {
        try
        {
            Guard();
            if (EditorUtility.scriptCompilationFailed) throw new Exception("Compilation failed.");
            if (PackageInfo.GetAllRegisteredPackages().Any(p => p.name == "com.geurts.gameforge.documentation"))
                throw new Exception("Documentation is still registered.");
            if (Directory.Exists(Path.Combine(Fixture, "GeurtsGameForgeDocumentation")))
                throw new Exception("The documentation snapshot is still present.");
            BrickManagerWindow.Open();
            var window = EditorWindow.GetWindow<BrickManagerWindow>();
            if (window.titleContent.text != "Game Forge God") throw new Exception("Dashboard title was not renamed.");
            BuildForgeSetup.ShowBuildForge();
            EditorWindow.GetWindow<BuildForgeWindow>().Close();
            window.Close();
            File.WriteAllText(Path.Combine(Fixture, "../Evidence/God080AloneSmoke.txt"),
                "PASS: Unity " + Application.unityVersion + "; God installed without Documentation package or content; Game Forge God and Build Forge opened and closed; no compilation errors.");
            EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }

    private static void Guard()
    {
        if (!string.Equals(Path.GetFullPath(Path.Combine(Application.dataPath, "..")).Replace('\\', '/'), Fixture, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("This validation may run only in the isolated fixture.");
    }

    private static void BeginWait()
    {
        _deadline = EditorApplication.timeSinceStartup + 180;
        EditorApplication.update += Wait;
    }

    private static void Wait()
    {
        if (!_request.IsCompleted && EditorApplication.timeSinceStartup < _deadline) return;
        EditorApplication.update -= Wait;
        EditorApplication.UnlockReloadAssemblies();
        if (!_request.IsCompleted || _request.Status != StatusCode.Success)
        {
            Debug.LogError(_request.Error?.message ?? "Package operation timed out.");
            EditorApplication.Exit(1);
        }
        else EditorApplication.Exit(0);
    }
}
