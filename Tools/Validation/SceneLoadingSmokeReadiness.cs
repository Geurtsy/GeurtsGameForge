// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Geurts.GameForge.SceneLoading;
using UnityEngine;

/// <summary>Generated validation-scene setup; not a production gameplay feature.</summary>
public sealed class SceneLoadingSmokeReadiness : SceneReadinessBehaviour
{
    [SerializeField, Tooltip("Generated validation identity.")] private string _identity;
    [SerializeField, Tooltip("Actual asynchronous setup delay.")] private int _milliseconds;
    [SerializeField, Tooltip("Fails the first preparation of this fixture to exercise retry.")] private bool _failFirst;
    private static readonly HashSet<string> _attempted = new HashSet<string>();

    /// <summary>Configures only newly generated fixtures.</summary>
    public void Configure(string identity, int milliseconds, bool failFirst) { _identity = identity; _milliseconds = milliseconds; _failFirst = failFirst; }

    private void Awake()
    {
        if (!SceneLoadingRuntime.BootstrapReady) SceneLoadingRuntimeSmoke.RecordFailure("Gameplay Awake ran before bootstrap readiness: " + _identity);
    }

    /// <summary>Exercises actual readiness delay, cancellation and one recoverable setup failure.</summary>
    public override async Task PrepareAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(_milliseconds, cancellationToken);
        if (_failFirst && _attempted.Add(_identity)) throw new InvalidOperationException("Intentional scene smoke readiness failure; Retry should succeed.");
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetFixture() => _attempted.Clear();
}
