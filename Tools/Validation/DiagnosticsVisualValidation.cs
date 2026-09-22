// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// Isolated test tooling: supported offscreen rendering of the actual QC UI, not a product export feature.
using System;
using System.IO;
using System.Linq;
using Geurts.GameForge.Diagnostics;
using Geurts.GameForge.God;
using QFSW.QC;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

[InitializeOnLoad]
public static class DiagnosticsVisualValidation
{
    private const string Key = "GGF.DiagnosticsVisualValidation";
    private static double _next;
    private static int _view;
    private static bool _expanded;
    private static readonly string[] _views = { "Logs", "Topics", "Health", "Inspect", "Overlay", "History", "Session" };
    static DiagnosticsVisualValidation() { EditorApplication.update += Tick; }
    /// <summary>Enters only the marked isolated fixture and captures the real runtime layout without a visible desktop window.</summary>
    public static void Run()
    {
        if (!File.Exists("DiagnosticsValidation.marker")) throw new InvalidOperationException("Isolated validation marker required.");
        UnityEditor.SceneManagement.EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(Geurts.GameForge.God.Editor.BuildForgeSetup.BootScenePath);
        SessionState.SetBool(Key, true); SessionState.SetInt(Key + ".phase", 0); SessionState.SetFloat(Key + ".deadline", (float)EditorApplication.timeSinceStartup + 60); EditorApplication.EnterPlaymode();
    }
    private static void Tick()
    {
        if (!SessionState.GetBool(Key, false)) return;
        try
        {
            int phase = SessionState.GetInt(Key + ".phase", 0);
            if (EditorApplication.timeSinceStartup > SessionState.GetFloat(Key + ".deadline", 0)) throw new TimeoutException("The isolated visual fixture did not complete in 60 seconds.");
            if (phase == 3 && !EditorApplication.isPlaying) { SessionState.SetBool(Key, false); EditorApplication.Exit(0); return; }
            if (!EditorApplication.isPlaying || !DiagnosticsRuntime.Instance || !QuantumConsole.Instance || !QuantumConsole.Instance.GetComponent<DiagnosticsConsolePanel>().Connected) return;
            var console = QuantumConsole.Instance; var service = DiagnosticsService.Current;
            if (phase == 0)
            {
                console.Activate(); service.SelectTab(FORGE_AUDIENCE.DEVELOPER); service.Preferences.Developer.Info = true;
                service.Preferences.FramesPerSecond = service.Preferences.ProcessMemory = service.Preferences.SystemMemory = service.Preferences.GpuUtilization = service.Preferences.GraphicsMemory = service.Preferences.Ping = true;
                service.Save(); ForgeLog.RegisterTopics("Inventory", "PlayerTopic");
                ForgeLog.Info("Reward granted to the player.", FORGE_AUDIENCE.PLAYER, null, "Inventory", "PlayerTopic");
                ForgeLog.Warning("Sample warning with source details.", FORGE_AUDIENCE.PLAYER, null, "Inventory");
                ForgeLog.Error("Sample developer error for visual verification.", FORGE_AUDIENCE.DEVELOPER, null, "PlayerTopic");
                _next = EditorApplication.timeSinceStartup + 2; SessionState.SetInt(Key + ".phase", 1); return;
            }
            if (EditorApplication.timeSinceStartup < _next) return;
            if (phase == 1)
            {
                console.GetComponentsInChildren<Button>(true).Single(x => x.name == _views[_view]).onClick.Invoke();
                _next = EditorApplication.timeSinceStartup + .5; SessionState.SetInt(Key + ".phase", 2); return;
            }
            if (phase == 2)
            {
                Capture(console, _expanded ? "ExpandedLog" : _views[_view]);
                if (_view == 0 && !_expanded)
                {
                    console.GetComponentsInChildren<Button>().First(x => x.name == "Virtual row").onClick.Invoke();
                    _expanded = true; _next = EditorApplication.timeSinceStartup + .5; return;
                }
                _expanded = false; _view++;
                if (_view == _views.Length) { SessionState.SetInt(Key + ".phase", 3); EditorApplication.ExitPlaymode(); }
                else SessionState.SetInt(Key + ".phase", 1);
            }
        }
        catch (Exception error) { SessionState.SetBool(Key, false); Debug.LogException(error); EditorApplication.Exit(1); }
    }
    private static void Capture(QuantumConsole console, string name)
    {
        var canvas = console.GetComponentInParent<Canvas>(); var camera = Camera.main;
        if (!canvas || !camera) throw new InvalidOperationException("Actual console canvas and gameplay camera required.");
        var target = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32); target.Create();
        var mode = canvas.renderMode; var canvasCamera = canvas.worldCamera; float distance = canvas.planeDistance; var cameraTarget = camera.targetTexture; var active = RenderTexture.active;
        Texture2D pixels = null;
        try
        {
            camera.targetTexture = target; canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = camera.nearClipPlane + 1;
            Canvas.ForceUpdateCanvases();
            var request = new RenderPipeline.StandardRequest { destination = target };
            if (!RenderPipeline.SupportsRenderRequest(camera, request)) throw new InvalidOperationException("Active pipeline does not support standard offscreen capture.");
            RenderPipeline.SubmitRenderRequest(camera, request);
            RenderTexture.active = target; pixels = new Texture2D(target.width, target.height, TextureFormat.RGB24, false); pixels.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0); pixels.Apply();
            Directory.CreateDirectory("DiagnosticsEvidence/Visual"); File.WriteAllBytes("DiagnosticsEvidence/Visual/" + name + ".png", pixels.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode = mode; canvas.worldCamera = canvasCamera; canvas.planeDistance = distance; camera.targetTexture = cameraTarget; RenderTexture.active = active;
            if (pixels) UnityEngine.Object.Destroy(pixels); target.Release(); UnityEngine.Object.Destroy(target);
        }
    }
}
