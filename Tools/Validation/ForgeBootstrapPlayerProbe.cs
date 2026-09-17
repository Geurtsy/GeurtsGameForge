// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// Copy to the isolated validation project's Assets. Never add this probe to a game project.
using System;
using System.Collections;
using System.IO;
using System.Linq;
using Geurts.GameForge.God;
using QFSW.QC;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public sealed class ForgeBootstrapPlayerProbe : MonoBehaviour
{
    private IEnumerator Start()
    {
        if (Application.isEditor) yield break;
        File.WriteAllText(Output, "Unity " + Application.unityVersion + (Debug.isDebugBuild ? " development" : " release") + " player\n");
        try
        {
            if (Debug.isDebugBuild)
            {
                var startupConsole = FindAnyObjectByType<QuantumConsole>();
                Check(startupConsole && !SceneManager.GetSceneByPath(ForgeBootstrap.DefaultScenePath).isLoaded, "Console is available before development scene loading completes");
                startupConsole.Activate();
            }
        }
        catch (Exception error) { Fail(error); yield break; }
        double deadline = Time.realtimeSinceStartupAsDouble + 30;
        while (SceneManager.GetActiveScene().path != ForgeBootstrap.DefaultScenePath && Time.realtimeSinceStartupAsDouble < deadline) yield return null;
        yield return null;
        try
        {
            Check(SceneManager.GetActiveScene().path == ForgeBootstrap.DefaultScenePath, "DevPlayground loaded automatically and became active");
            Check(SceneManager.sceneCount == 2 && gameObject.scene.buildIndex == 0, "Bootstrap retained alongside development scene");
            Check(SceneManager.GetActiveScene().buildIndex == 1, "Development scene has build index 1");
            Check(BrickHost.Current.Find(BrickHost.GodId)?.Status == BRICK_STATUS.RUNNING, "God is running");
            var consoles = FindObjectsByType<QuantumConsole>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Check(consoles.Length == 1 && consoles[0].gameObject.scene == gameObject.scene, "Exactly one console remains in bootstrap");
            var console = consoles[0];
            if (Debug.isDebugBuild)
            {
                Check(console.isActiveAndEnabled, "Development console is enabled");
                var sceneInput = PlayerInput.all.FirstOrDefault(item => item.gameObject.scene.path == ForgeBootstrap.DefaultScenePath);
                Check(sceneInput && sceneInput.currentActionMap != null && !sceneInput.currentActionMap.enabled, "New scene gameplay input stays paused while the bootstrap console has focus");
                console.Deactivate();
                Check(sceneInput.currentActionMap.enabled, "Closing the console restores newly loaded scene input");
                var player = new GameObject("Input focus probe");
                player.SetActive(false);
                var input = player.AddComponent<PlayerInput>();
                var asset = ScriptableObject.CreateInstance<InputActionAsset>();
                asset.AddActionMap("Gameplay").AddAction("Move", binding: "<Keyboard>/w");
                input.actions = asset;
                input.defaultActionMap = "Gameplay";
                player.SetActive(true);
                input.SwitchCurrentActionMap("Gameplay");
                var map = input.currentActionMap;
                Check(map != null && map.enabled, "Gameplay input starts enabled");
                console.Activate();
                Check(console.IsActive && !map.enabled, "Console opens and pauses gameplay input after scene load");
                console.Deactivate();
                Check(map.enabled, "Console closing restores gameplay input");
                Check((QuantumConsoleProcessor.InvokeCommand("GeurtsGameForge.ListBricks") as string)?.Contains("0.4.0") == true, "God command works from retained console");
                GodLog.Info("Build Forge player log capture marker");
                // Quantum Console updates its displayed text only while open; verify inactive capture on reopen.
                console.Activate();
            }
            else Check(!console.isActiveAndEnabled && !console.IsActive, "Release console is unavailable by default");
        }
        catch (Exception error) { Fail(error); yield break; }
        yield return new WaitForSecondsRealtime(1);
        try
        {
            if (Debug.isDebugBuild)
            {
                string text = FindAnyObjectByType<QuantumConsole>().GetConsoleText();
                const string marker = "Build Forge player log capture marker";
                int first = text.IndexOf(marker, StringComparison.Ordinal);
                Check(first >= 0 && first == text.LastIndexOf(marker, StringComparison.Ordinal), "God logging while console is closed appears once on reopening after bootstrap transition");
            }
            File.AppendAllText(Output, "COMPLETE\n");
            Application.Quit(0);
        }
        catch (Exception error) { Fail(error); }
    }

    private static string Output => Path.GetFullPath(Path.Combine(Application.dataPath, "../runtime-evidence.txt"));
    private static void Check(bool condition, string message) { if (!condition) throw new Exception(message); File.AppendAllText(Output, "PASS " + message + "\n"); }
    private static void Fail(Exception error) { File.AppendAllText(Output, "FAIL " + error + "\n"); GodLog.Warning(error.ToString()); Application.Quit(1); }
}
