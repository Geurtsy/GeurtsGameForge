// IMPORTANT: This script must comply with GeurtsGameForgeCommandments/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeCommandments/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
using System;
using System.Collections.Generic;
using Geurts.GameForge.God;
using Geurts.GameForge.God.Editor;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Geurts.GameForge.Multiplayer.Editor
{
    /// <summary>Transient Odin draft of this module's God-managed defaults.</summary>
    public sealed class MultiplayerSettingsView : ScriptableObject
    {
        [InlineProperty, HideLabel] public MultiplayerSettings settings = new MultiplayerSettings();
    }

    /// <summary>Applies God's shared authoring presentation and reports invalid drafts without changing them.</summary>
    [CustomEditor(typeof(MultiplayerSettingsView))]
    internal sealed class MultiplayerSettingsEditor : ForgeThemedEditor
    {
        /// <summary>Reports this object's actual checked settings scope.</summary>
        protected override IEnumerable<ForgeAuthoringObjectResult> EvaluateAuthoring()
        {
            foreach (var item in targets)
            {
                string issue = ((MultiplayerSettingsView)item).settings?.Validate() ?? "Load a readable draft.";
                var findings = issue.Length == 0 ? new ForgeAuthoringFinding[0] : new[]
                { ForgeAuthoringFinding.Detailed("Connection", "Launch defaults", issue, ruleId: "multiplayer_settings", ownerPackageId: MultiplayerBrick.PackageId).ForObject(item, "settings") };
                yield return ForgeAuthoringObjectResult.Checked(item, findings);
            }
        }
    }

    /// <summary>Offers passive setup help, template creation and an explicit settings save; opening never starts Steam.</summary>
    public sealed class MultiplayerWindow : EditorWindow
    {
        private const string DraftKey = "Geurts.GameForge.Multiplayer.Draft";
        private MultiplayerSettingsView _view;
        private UnityEditor.Editor _inspector;
        private string _baseline;
        private Label _message;

        /// <summary>Opens this installed module through God's themed owner menu.</summary>
        [MenuItem("Tools/Geurts Game Forge/Multiplayer"), BrickEditorMenu(MultiplayerBrick.PackageId)]
        public static void Open() => ForgeEditorTheme.OpenWindow<MultiplayerWindow>(new Vector2(440, 400), "Multiplayer").Show();

        /// <summary>Builds the retained draft and supported public configuration actions without mutating the project.</summary>
        public void CreateGUI()
        {
            rootVisualElement.Clear(); ForgeEditorTheme.ApplyToolkit(rootVisualElement);
            var body = new ScrollView(); rootVisualElement.Add(body);
            var help = new Label("Multiplayer setup\n\nLocal development needs no Steam account or AppID. Create inactive manager templates, then select their Resources key below. Steam networking needs a matching explicitly configured AppID and separate accounts/devices for native acceptance. Steam and Multiplayer share the same native lifetime when configured with the same AppID. Real native cooperation remains unverified.\n\nSaving applies on the next module start. Open a fresh process after any native Steam attempt. Games define admission, reconnect and host-loss policy through their adapters.");
            help.style.whiteSpace = WhiteSpace.Normal; body.Add(help);
            _message = new Label(); _message.style.whiteSpace = WhiteSpace.Normal; body.Add(_message);
            try
            {
                _view = CreateInstance<MultiplayerSettingsView>(); _view.hideFlags = HideFlags.HideAndDontSave;
                string retained = SessionState.GetString(DraftKey, "");
                _view.settings = retained.Length == 0 ? MultiplayerPreparation.Load() : JsonUtility.FromJson<MultiplayerSettings>(retained);
                _baseline = retained.Length == 0 ? MultiplayerPreparation.ReadJson() : SessionState.GetString(DraftKey + ".Baseline", "");
                _inspector = UnityEditor.Editor.CreateEditor(_view);
                body.Add(new IMGUIContainer(() => { if (_inspector) _inspector.OnInspectorGUI(); }));
                body.Add(new Button(() =>
                {
                    try { MultiplayerPreparation.Save(_view.settings, _baseline); _baseline = MultiplayerPreparation.ReadJson(); _message.text = "Saved Multiplayer defaults for the next module start. Native Steam was not started."; }
                    catch (Exception error) { _message.text = error.Message; }
                }) { text = "Save reviewed defaults" });
            }
            catch (Exception error) { _message.text = error.Message; }
            body.Add(new Button(MultiplayerTemplateBuilder.Create) { text = "Create inactive network templates" });
        }

        /// <summary>Retains unsaved values for this Editor session while releasing only transient inspection objects.</summary>
        private void OnDisable()
        {
            if (_view) { SessionState.SetString(DraftKey, JsonUtility.ToJson(_view.settings)); SessionState.SetString(DraftKey + ".Baseline", _baseline ?? ""); }
            if (_inspector) DestroyImmediate(_inspector); if (_view) DestroyImmediate(_view);
        }
    }
}
