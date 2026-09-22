// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// Isolated native-window visual fixture; not included in any product package.
using System;
using System.IO;
using Geurts.GameForge.Diagnostics;
using Geurts.GameForge.Diagnostics.Editor;
using Geurts.GameForge.God;
using UnityEditor;
using UnityEngine;

/// <summary>Opens the actual licensed Odin window in a marked isolated project for native visual review.</summary>
public static class DiagnosticsOdinVisualValidation
{
    private static IDisposable _inspection;
    /// <summary>Seeds representative rows without changing any product implementation or user project.</summary>
    [MenuItem("Tools/Geurts Game Forge/Validation/Native Diagnostics Visual QA %&d")]
    public static void Run()
    {
        if (!File.Exists("DiagnosticsValidation.marker")) throw new InvalidOperationException("Isolated validation marker required.");
        BrickHost.Initialize();
        var service = DiagnosticsService.Current;
        if (service == null) throw new InvalidOperationException("God-owned Diagnostics must be enabled.");
        service.SelectTab(FORGE_AUDIENCE.DEVELOPER); service.Preferences.Developer.Info = true;
        _inspection?.Dispose();
        _inspection = ForgeDiagnostics.Register(new ForgeInspection
        {
            Owner = "Isolated visual validation / long owner and title wrapping example",
            Id = "Multiline", Label = "Multiline inspection must remain readable", Audience = FORGE_AUDIENCE.DEVELOPER,
            Read = () => "Line 1: inventory state\nLine 2: player location\nLine 3: current objective\nLine 4: authority status\nLine 5: save provenance\nLine 6: this deliberately long final value must wrap at narrow width and remain visible above the following inspection entry."
        });
        ForgeLog.Info("Native Odin visual review: this long sample record verifies wrapping at narrow width without overlapping the following warning or error.", FORGE_AUDIENCE.PLAYER, null, "Inventory", "PlayerTopic");
        ForgeLog.Warning("Native warning with expandable source details.", FORGE_AUDIENCE.PLAYER, null, "Inventory");
        ForgeLog.Error("Deliberate sample error for severity presentation.", FORGE_AUDIENCE.DEVELOPER, null, "PlayerTopic");
        var window = EditorWindow.GetWindow<DiagnosticsWindow>();
        window.titleContent = new GUIContent("Forge Diagnostics - Isolated QA");
        window.position = new Rect(60, 60, 580, 720); window.Show(); window.Focus();
    }
}
