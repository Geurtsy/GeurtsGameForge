// IMPORTANT: This script must comply with GeurtsGameForgeCommandments/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeCommandments/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
using System;
using System.IO;
using FishNet.Managing;
using FishNet.Managing.Object;
using FishNet.Managing.Transporting;
using FishNet.Managing.Timing;
using FishNet.Transporting.Tugboat;
using Geurts.GameForge.Multiplayer.FishNet;
using UnityEditor;
using UnityEngine;

namespace Geurts.GameForge.Multiplayer.Editor
{
    /// <summary>Creates explicit inactive transport templates through Unity serialization APIs without modifying scenes.</summary>
    public static class MultiplayerTemplateBuilder
    {
        /// <summary>Prompts for a new configuration location and creates only missing assets.</summary>
        [MenuItem("Game Forge/Multiplayer/Create Network Configuration")]
        public static void Create()
        {
            string path = EditorUtility.SaveFilePanelInProject("Create Multiplayer Configuration", "DATA_Networking_Multiplayer", "asset", "Choose an empty destination. Existing files are preserved.");
            if (string.IsNullOrEmpty(path)) return;
            CreateAt(path);
        }

        /// <summary>Creates a configuration and its local/Steam manager prefabs at an explicit unused project path.</summary>
        /// <param name="path">An unused .asset path beneath Assets.</param>
        /// <param name="allowMultipleForTests">Permits multiple managers only in explicitly isolated tests.</param>
        /// <returns>The saved configuration, initially in local mode with native Steam disabled.</returns>
        public static MultiplayerNetworkConfiguration CreateAt(string path, bool allowMultipleForTests = false)
        {
            if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets/", StringComparison.Ordinal) || !path.EndsWith(".asset", StringComparison.Ordinal) || path.Contains(".."))
                throw new ArgumentException("Select an Assets .asset destination.");
            string prefix = path.Substring(0, path.Length - 6);
            foreach (string target in new[] { path, prefix + "_Prefabs.asset", prefix + "_Local.prefab", prefix + "_Steam.prefab" })
                if (File.Exists(target) || AssetDatabase.LoadMainAssetAtPath(target)) throw new IOException("Preserve the existing asset: " + target);
            if (!Directory.Exists(Path.GetDirectoryName(path))) throw new DirectoryNotFoundException("Create and select the destination folder first.");
            var collection = ScriptableObject.CreateInstance<DefaultPrefabObjects>();
            AssetDatabase.CreateAsset(collection, prefix + "_Prefabs.asset");
            var configuration = ScriptableObject.CreateInstance<MultiplayerNetworkConfiguration>();
            configuration.LocalTemplate = CreateTemplate(prefix + "_Local.prefab", collection, false, allowMultipleForTests);
            configuration.SteamTemplate = CreateTemplate(prefix + "_Steam.prefab", collection, true, allowMultipleForTests);
            AssetDatabase.CreateAsset(configuration, path); AssetDatabase.SaveAssets();
            return configuration;
        }

        /// <summary>Authors persistence and transport settings before the manager can run Awake.</summary>
        private static NetworkManager CreateTemplate(string path, DefaultPrefabObjects collection, bool steam, bool multiple)
        {
            var root = new GameObject("CTRL_Multiplayer_Network"); root.SetActive(false);
            try
            {
                var transport = steam ? (global::FishNet.Transporting.Transport)root.AddComponent<global::FishySteamworks.FishySteamworks>() : root.AddComponent<Tugboat>();
                if (steam)
                {
                    var settings = new SerializedObject(transport);
                    settings.FindProperty("_peerToPeer").boolValue = true;
                    settings.FindProperty("_maximumClients").intValue = 6;
                    settings.ApplyModifiedPropertiesWithoutUndo();
                }
                var transportManager = root.AddComponent<TransportManager>(); transportManager.Transport = transport;
                var timing = root.AddComponent<TimeManager>();
                var timingSettings = new SerializedObject(timing);
                // Application messages are received/sent every frame; gameplay physics
                // remains owned by Unity and Dreadvault's existing fixed-step simulation.
                timingSettings.FindProperty("_timingType").enumValueIndex = 1;
                timingSettings.ApplyModifiedPropertiesWithoutUndo();
                var manager = root.AddComponent<NetworkManager>(); manager.SpawnablePrefabs = collection;
                var serialized = new SerializedObject(manager);
                serialized.FindProperty("_dontDestroyOnLoad").boolValue = false;
                serialized.FindProperty("_persistence").enumValueIndex = multiple ? (int)NetworkManager.PersistenceType.AllowMultiple : (int)NetworkManager.PersistenceType.DestroyNewest;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
                return saved.GetComponent<NetworkManager>();
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }
    }
}
