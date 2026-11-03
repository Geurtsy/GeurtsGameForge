// IMPORTANT: This script must comply with GeurtsGameForgeCommandments/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeCommandments/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
using System;
using Geurts.GameForge.God;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Geurts.GameForge.Multiplayer
{
    /// <summary>God-managed launch defaults; native activation is explicit and never changes while a session is running.</summary>
    [Serializable]
    public sealed class MultiplayerSettings : IValidatedBrickSettings
    {
        [FoldoutGroup("Connection"), Tooltip("Resources key of the authored inactive local/Steam manager templates. No extension or Resources prefix.")]
        public string configurationResource = "GeurtsGameForge/MultiplayerNetwork";
        [FoldoutGroup("Connection"), Tooltip("Explicit native Steam networking. Keep off for AppID-free local development.")]
        public bool steamNetworking;
        [FoldoutGroup("Connection"), Tooltip("Matching Steam AppID required only when native networking is enabled.")]
        public uint steamAppId;
        [FoldoutGroup("Connection"), Tooltip("Loopback UDP listener port for the local development transport.")]
        public int localPort = 27862;

        /// <summary>Checks explicit values without repairing saved data or starting native services.</summary>
        public string Validate()
        {
            if (string.IsNullOrWhiteSpace(configurationResource) || configurationResource.Length > 160 || configurationResource.Contains("..") ||
                configurationResource.Contains("\\") || configurationResource.StartsWith("/") || configurationResource.EndsWith(".asset", StringComparison.OrdinalIgnoreCase))
                return "Select a bounded Resources key for the inactive Multiplayer templates.";
            if (localPort < 1 || localPort > 65535) return "Choose a local UDP port between 1 and 65535.";
            if (steamNetworking && steamAppId == 0) return "Configure the matching Steam AppID before enabling native networking.";
            return "";
        }

        /// <summary>Admits the same validated values through God's persisted settings contract.</summary>
        public string ValidateSettings() => Validate();

        /// <summary>Returns an independent launch snapshot so changing an Editor draft cannot retarget a live session.</summary>
        public MultiplayerSettings Copy() => new MultiplayerSettings { configurationResource = configurationResource, steamNetworking = steamNetworking, steamAppId = steamAppId, localPort = localPort };
    }
}
