# Performance overlay transparency — Diagnostics 0.5.2

The Metrics view now contains a green **Background transparency** slider with immediate preview and saved values from **0% solid** to **100% clear**. The default is 12%, matching the former background alpha of 0.88. Metric text and move/resize handles keep their own opacity. The same percentage appears in the existing Odin Performance overlay preferences. Resetting size and position retains transparency.

## Published releases

- Diagnostics 0.5.2: `dbb7e5b751546d97d52d01fdea15ec7aef6be60d`, [PR 4](https://github.com/Geurtsy/com.geurts.gameforge.diagnostics/pull/4).
- Documentation 0.19.2 / Diagnostics Technique 0.2.4: `e48966d39516ba376b1ffa251cb742c8c0387e03`, [PR 28](https://github.com/Geurtsy/GeurtsGameForge_Documentation/pull/28).
- God and Documentation Companion package pins are unchanged. The project-local managed documentation snapshot remains 0.19.0; publishing source documentation does not invoke a Companion content update.

## Verification

Unity **6000.3.24f1**, with the existing licensed Odin and Quantum Console installation, in the isolated `C:/Users/david/.codex/dv` project:

- `EditMode.xml`: **40/40 passed**, including legacy saved/exported settings, explicit 0/100 values, fractional Editor values and invalid-value repair.
- `PlayMode.xml`: **5/5 passed** against the real licensed Quantum Console prefab. The new cases use actual uGUI pointer-down/drag/up and keyboard move handlers, confirm immediate background-only alpha, persisted values, view changes, reset preservation, and repeated detach/reattach without duplicate listeners. This is the final run after the test fixture's pointer-camera metadata adjustment.
- `MonoBuild.txt` and `IL2CPPBuild.txt`: Windows x64 non-development builds, **0 errors and 0 warnings**; IL2CPP uses High managed stripping.
- `Mono.json` and `IL2CPP.json`: **95/95 runtime checks each**, including slider endpoints, immediate preview, keyboard adjustment and saved state through reattachment, alongside existing console/fullscreen checks.
- `Mono-transparency.png` and `IL2CPP-transparency.png`: actual player rendering, visually inspected with the slider, full percentage label, range explanation, metric toggles and readable performance values visible. The reports also record temporary narrow/fullscreen screenshot paths in the isolated project.
- `ResolvedPackage.json`: the published immutable Git source was installed in the isolated project through Unity's `Client.AddAndRemove`, then checked after compilation using actual `PackageInfo` version/hash and runtime brick version. The consuming lock entry exactly matches Unity's generated Diagnostics node. The temporary Editor-only resolver was removed after the successful run.
- Documentation: **54/54 final metadata/source checks** passed; the full draft validation passed **55 checks including 220 automation assertions**, with no failures. The final change after that full run was the verified release reference and evidence metadata.
- Independent source review found no actionable default, persistence, UI ownership, scroll or Odin integration defects. The Odin field reuses the existing themed PropertyTree; a new native Editor visual matrix was not performed for this added standard field.

## Live-project boundary

The consuming manifest and lock in this change pin the published Diagnostics 0.5.2 commit. The already-open original Unity project still has **0.5.1** resolved: a Windows Security network-access prompt for the other task's `sceneloadingsmoke.exe` prevented Unity from refreshing the temporary package-upgrade observer. No security permission was changed. Native desktop pointer testing was consequently deferred; real uGUI input events and rendered player output were verified as above.

The unimported observer and its request were removed, so no delayed package mutation remains. `Tools/Validation/QuantumConsolePackageUpgrade.cs` is updated for a separately invoked, guarded 0.5.2 validation run. It is not installed as project functionality.

`PreservedFiles.json` confirms identical SHA-256 hashes and disk timestamps for both saved scenes, Editor Build Settings, Project Settings and the user's Diagnostics settings before and after this task. No live scenes were opened, closed or saved, no live Play Mode was entered, and the Scene Bootstrap worktree was not modified. No new in-memory scene snapshot is claimed because the observer never imported.
