// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
using System;
using Geurts.GameForge.God;
using QFSW.QC;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Scripting;

namespace Geurts.GameForge.Diagnostics
{
    /// <summary>Small real consumer. Full diagnostics features are intentionally outside this package version.</summary>
    [Brick, Preserve]
    public sealed class DiagnosticsBrick : IBrick, IBrickSettingsEditor
    {
        public const string PackageId = "com.geurts.gameforge.diagnostics";
        private BrickContext _context;
        private DiagnosticsSettings _settings;
        public string Id => PackageId;
        public string DisplayName => "Geurts Game Forge Diagnostics";
        public string Version => "0.2.0";
        public string[] Dependencies => new[] { BrickHost.GodId };
        public bool Running => _context != null;
        public int ActionCount { get; private set; }
        public object Settings => _settings ?? (_settings = BrickHost.Current?.Settings.Load<DiagnosticsSettings>(Id) ?? new DiagnosticsSettings());

        /// <summary>Loads retained settings and starts this consumer.</summary>
        public void Start(BrickContext context)
        {
            _settings = context.Settings.Load<DiagnosticsSettings>(Id);
            _context = context;
            GodLog.Info(DisplayName + " started; test message: " + _settings.TestMessage);
        }
        /// <summary>Stops actions while retaining settings in memory and on disk.</summary>
        public void Stop() { if (_context != null) GodLog.Info(DisplayName + " stopped."); _context = null; }
        /// <summary>Persists the one setting through God's per-package store.</summary>
        public void Save()
        {
            var store = _context?.Settings ?? BrickHost.Current?.Settings;
            if (store == null) throw new InvalidOperationException("Geurts Game Forge God is unavailable.");
            store.Save(Id, _settings);
        }
        /// <summary>Emits a test log only while the brick is enabled and running.</summary>
        [Button("Emit test log"), EnableIf(nameof(Running))]
        public string EmitTestLog()
        {
            if (!Running) throw new InvalidOperationException("Geurts Game Forge Diagnostics is disabled or stopped.");
            ActionCount++;
            GodLog.Info(_settings.TestMessage);
            return _settings.TestMessage;
        }

        [Command("GeurtsGameForge.Diagnostics.TestLog", "Emits the retained test message when Diagnostics is enabled. Developer only."), Preserve]
        private static string TestLog()
        {
            if (!Application.isEditor && !Debug.isDebugBuild) throw new InvalidOperationException("Developer command unavailable in release players.");
            var brick = BrickHost.Current?.Find(PackageId)?.Brick as DiagnosticsBrick;
            if (brick == null) throw new InvalidOperationException("Diagnostics is not installed and registered.");
            return brick.EmitTestLog();
        }
    }

    [Serializable]
    public sealed class DiagnosticsSettings
    {
        [BoxGroup("Diagnostics test setting"), LabelText("Test message"), Tooltip("Retained on update and disable; reset after confirmed removal and reinstallation.")]
        public string TestMessage = "Hello from Geurts Game Forge Diagnostics";
    }
}
