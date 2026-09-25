# Scene Loading and Bootstrap 0.1.0 integrated validation

Status: **local implementation complete and validated; unreleased**.

This continues the [historical checkpoint](Validation.md). Scene Loading 0.1.0 and the coordinated God 0.10.0 source remain local, unpublished changes. This report does not authorize a merge, publication or installation into the user's live project.

## Authority and environment

- Unity 6000.3.24f1 on Windows x64; Input System 1.20.0; installed licensed Odin 4.0.2.4 and Quantum Console 2.6.7.
- Supported UPM installation selected the isolated local Scene Loading 0.1.0 and God 0.10.0 sources. The isolated consumer still uses optional Diagnostics 0.5.0; no adoption of the separately published Diagnostics 0.6.0 is claimed.
- The resumed work read the explicitly selected documentation copy in the original project's `GeurtsGameForgeDocumentation`. Its 11 selected entry, manifest, technique, JSON and reader files were verified against documentation 0.20.0 commit `25c467c35723e0b790edf6d7e61cf404ab8c855c`. The prior checkpoint's 0.19.0 authority describes that earlier work only.
- All Unity operations target this worktree's disposable project. The original live Unity session, its unsaved scenes and Build Profile settings were not operated on.

## Implemented Editor behavior

The enabled handler captures the original scene arrangement and selects bootstrap as Unity's Play start scene. It makes native Save As Copy assets only for dirty or untitled loaded scenes, including a dirty bootstrap. Clean saved scenes retain their paths. Gameplay loading starts after bootstrap readiness; the previously loaded gameplay scenes retain their relative order and active-scene intent. Opening bootstrap alone does not fall through to the built-player starting destination.

Previously unloaded entries remain captured metadata and are never loaded to reproduce hierarchy rows during Play. Unity natively restores the exact original loaded/unloaded Edit arrangement when Play stops. This follows the original planning clarification: visible unloaded Play placeholders were not requested. Unity's Editor scene-opening API rejects calls during Play; that abandoned approach is absent from the production handler.

`UnitySceneBackend.RuntimePath` maps logical identities to Play copies; `Logical` maps them back. Each untitled scene receives a session identity. Direct Unity or third-party path/GUID lookups still see copied assets; this trade-off was approved. Cross-scene object references are rejected before Play rather than silently serialized incorrectly.

The journal and SessionState preserve ownership across reload. Cleanup checks exact paths, source hashes, metadata hashes and folder GUIDs, refuses linked storage, preserves modified/incomplete copies and unknown content, and removes only owned unchanged assets and empty unchanged folders. It restores the prior start-scene override only while the value is still owned. Runtime backend mutations reject Edit Mode and stale Play generations before acting on restored scenes.

## Verified results

- Real production Editor Play preservation matrix: **39/39 cases and 1,872 checks passed**. The 32 mixed cases repeat absent, open, dirty and active bootstrap states across all four domain/scene reload combinations. Four bootstrap-only cases, disabled native behavior, canceled entry and stopping during bootstrap readiness complete the matrix. Evidence verifies bootstrap is the only scene at native Play entry and readiness, no early gameplay deserialization/callbacks, gameplay Awake exactly once, original scene bytes/timestamps and unsaved values/references, active/order/dirty state, exact Edit Mode loaded/unloaded restoration, prior start-scene override restoration and owned-copy/journal cleanup. The stopped-readiness case observes cancellation.
- Consolidated real Unity Editor suite: **139 cases, 138 passed, zero failed, one skipped**. Windows denied symbolic-link creation with error 1314; that coverage is explicitly skipped, not passed. The suite includes mapping/bootstrap-retention and late-operation guards, 30 ownership/recovery cases, plus runtime, authoring, God cooperation, readiness and fake-network orchestration checks.
- Real Editor runtime smoke through the production handler: **24/24 passed**, including grouped startup, active main scene, retained bootstrap, silent additive operations, unload-before-replacement, readiness failure/retry/safe recovery, custom presentation cleanup, input ownership and the existing console.
- Non-development Windows IL2CPP build with **High** stripping: **zero errors and warnings**. Its player passed **24/24 runtime checks**. It ran unattended in batch mode; the first hidden non-batch launch did not advance normally and is not counted as a completed test. No firewall or security permission was granted or changed.
- Supported sample import passed **4/4 checks** and the sample's native creation/Undo/Redo passed **24/24 checks**. Native Undo retained empty asset containers; native Redo restored the objects. The custom particle transition, loading screen and recovery controls were rendered and visually inspected from the new IL2CPP player at 1280x720. These are scene-panel captures; physical keyboard/pointer interaction and a combined desktop console screenshot are not claimed.

Initial new ownership tests exposed fixture-only limitations: creating an additive scene beside an unsaved untitled scene is rejected, and saving preview scenes is unsupported. The final fixture uses native Save As Copy and checks that original scene state is unchanged. One failed fixture run also encountered a native Unity worker shutdown crash after results were written; the corrected suite completed without that failure. Earlier failed runs are not counted as passes.

Each mixed preservation fixture contains one untitled scene, a dirty saved scene, a clean saved scene and an unloaded entry. Multiple simultaneous untitled scenes were not tested: the selected native Editor authoring API rejects adding a scene beside an existing untitled scene, and runtime scene creation rejects Edit Mode. Early failed matrix attempts also exposed an incorrect preactivation loaded-flag assertion and unsupported attempts to recreate unloaded hierarchy placeholders during Play. Those assumptions were removed; the final matrix uses the approved metadata-only behavior for unloaded entries and records the actual effective reload settings.

Selected evidence: [preservation matrix](IntegratedPlay-matrix.json), [representative before/after/runtime proofs](IntegratedPlay-proofs), [Editor suite](IntegratedEditorTests.xml), [Editor runtime](IntegratedEditor-runtime.json), [IL2CPP build](IntegratedIL2CPP-build.txt), [IL2CPP runtime](IntegratedIL2CPP-runtime.json), [sample import](IntegratedSample-import.json) and [sample authoring](IntegratedSample-assets.json). Player captures show the [particle transition](IntegratedParticle-preview.png), [loading screen](IntegratedLoading-preview.png) and [recovery controls](IntegratedRecovery-preview.png).

## Boundaries and reproduction

The networking framework remains undecided. Contracts and fake-adapter orchestration are implemented and tested; no concrete authenticated transport adapter or end-to-end multiplayer result is claimed. The earlier Mono result remains historical; the affected current player validation uses IL2CPP.

`Tools/Validation/SceneLoadingValidation.cs` installs the paired local sources through supported UPM APIs in a marker-protected disposable project. `SceneLoadingPlayValidation.cs` and its probe exercise normal Play through the real handler, not a substitute bootstrap loader. `SceneLoadingSmokeValidation.cs` and its runtime/readiness components exercise Editor and player behavior. `SceneLoadingSampleValidation.cs` verifies supported import and native Undo/Redo.

Full local logs, rejected fixture runs and generated artifacts remain under `.local/SceneLoadingEvidence` and the disposable project's `Library/SceneLoadingPlayValidation`. Only selected non-sensitive evidence is checked in.

After validation, all 395 generated project files and seven empty fixture folder trees were archived under `.local/SceneLoadingIntegratedFixtureArchive`; the ten files with tracked content changes were copied there before restoration. The isolated project's 13 tracked modified paths, including import-only line-ending changes, were restored to the prior checkout. Its Git status is clean, the production Play journal is absent and no Unity process is running against that isolated project. The paired God checkout remains clean at `31c7c914a49e0dc66eb45b4f3eb28d8c6ed7a99a`. The test installation has therefore been reverted with the disposable project; no live consumer upgrade is claimed. Automatic review rejected empty-folder deletion, so those verified-empty folders were preserved by reversible archival instead.
