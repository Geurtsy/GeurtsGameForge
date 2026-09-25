# Scene Loading and Bootstrap 0.1.0 validation checkpoint

Historical checkpoint. See [integrated validation](IntegratedValidation.md) for the subsequent approved Editor Play implementation and current results; pending decisions below describe this earlier checkpoint only.

Status: **unreleased; production Editor Play integration is not complete**.

This is isolated development evidence, not approval to merge, publish or install into a live project. The coordinated God source is 0.10.0, also unreleased. No concrete network adapter is supplied or validated.

## Environment and authority

- Unity 6000.3.24f1, Windows x64; Input System 1.20.0; licensed Odin 4.0.2.4 and Quantum Console 2.6.7; optional Diagnostics 0.5.0.
- God source starts at c623219020c425a38d7a082714354fa9e14d2f35; integration source starts at 9cc6c6b76282001aac88d64165e4e0154dacb7eb. Work is on separate `codex/scene-loading-bootstrap` branches in the integration and standalone God checkouts.
- The explicitly selected authoritative documentation snapshot is 0.19.0 at c47101a1689d523a572a734d97147486c2e58c9a. All 12 selected documentation/reader files were checked against that commit. No newer documentation was mixed into this work.
- All Unity operations use the disposable worktree project. The user's original Unity project and its open scenes are outside the validation scope and were not operated on by this task.

## Verified checks

- Literal bootstrap-first **experiment**: 8/8 actual Play sessions, two each with Enter Play Mode option values 1, 0, 3 and 2. The test checked loaded scenes before gameplay callbacks, dirty saved and untitled values, same-scene references, inactive objects, an unloaded setup entry, original active scene, dirty flags and saved-scene hashes. It did not encounter a native save prompt in batch mode. This remains an experiment until the production handler is implemented and rerun.
- Focused Unity Editor tests: **100 distinct cases passed**, with no remaining failures/skips. The full expanded run passed 98/100; its two draft tests initially used an unhosted test window, which failed inside Unity's native Close before product lifecycle execution. After hosting the fixture properly, all 16 authoring tests passed. The other 84 cases cover local orchestration, timeout/draining/recovery, shared input ownership, bootstrap cooperation, network contracts/orchestration, runtime UI ownership and readiness lifetime cancellation.
- Real Editor runtime smoke: 24/24 checks passed with imported custom assets. Verified group/main startup, retained bootstrap, one console/EventSystem, silent additive load/unload, outgoing unload-first, readiness failure/cleanup/Retry, safe return, stop/re-enable, gameplay/UI input ownership, console activation during loading/error, main-scene custom overrides and sample cleanup.
- Windows Mono build: succeeded with zero errors/warnings. Its player passed 21/21 runtime checks, including overlapping console/loading input ownership. This earlier build predates the final readiness-lifetime and additional cleanup fixes, so it is not final validation of those later edits.
- Windows IL2CPP build with **High** managed stripping: succeeded with zero errors/warnings. Its player passed 24/24 runtime checks including the imported sample assets and final runtime lifecycle changes. Off-screen captures also rendered in the stripped player. Player defaults used an isolated validation product identity.
- Supported UPM sample import succeeded and preserved the open scenes, their state/files, project settings and Play options.
- Sample asset creation and native Undo/Redo/Undo: **24/24 checks passed**, including unique Resources paths, preserved existing assets, restored types/configuration after Redo, and unchanged scene/project state. Native Undo removes serialized objects but can retain empty asset containers on disk; the sample documentation states this limitation.
- Actual off-screen UI Toolkit rendering was inspected at 1280x720 for the imported particle transition, custom readiness screen and error/recovery controls. These captures show the scene-loading panel only. Console ordering and input ownership were checked at runtime; a combined desktop screenshot and physical pointer/keyboard interaction are not claimed.

## Remaining gates

- The user requires literal bootstrap-first loading. The production Editor handler awaits a decision about temporary Play copies for dirty/untitled scenes. Copies preserve edit-time data but change Unity's runtime `Scene.path`/asset identity; the brick can map logical paths, while arbitrary direct Unity/third-party lookups still see the copied asset.
- Finish integrated Editor Play handling and rerun strict ordering/restoration against the real package, including canceled Play entry, retained bootstrap-only intent and all supported reload combinations.
- Select a networking framework and implement/authenticate its adapter before claiming end-to-end multiplayer support. Fake-adapter tests establish local orchestration only.

## Reproduction

`Tools/Validation/SceneLoadingValidation.cs` uses supported UPM operations to select the two local package sources in a marker-protected disposable project. `SceneBootstrapOrderingValidation.cs`/`SceneBootstrapOrderingProbe.cs` run the strict experiment. `SceneLoadingSmokeValidation.cs`, `SceneLoadingRuntimeSmoke.cs` and `SceneLoadingSmokeReadiness.cs` generate their own scenes through Unity APIs and run Editor/Windows checks. `SceneLoadingSampleValidation.cs` exercises supported sample import and native object Undo/Redo.

Full machine-local logs, test XML and captures are retained under `.local/SceneLoadingEvidence/`; experiment details are in the disposable project's `Library/SceneBootstrapOrderingValidation/`. Unity license/client logs are not published as package evidence. Generated validation scenes, player defaults and vendor/import changes must not be committed as product changes.

The validated Windows builds used Development mode. Windows raised a network-access prompt for the test executable even though no network adapter or remote test was used. Both players exited; no network permission was granted. The user was asked to dismiss the system prompt because the computer-use skill forbids acting on security permission requests. Future fixture builds now use `BuildOptions.None` and unique validation product identities; that updated test-only build recipe has not been rerun.
