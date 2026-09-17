# Build Forge 0.4.0 validation

Validated on 2026-09-17 in isolated copies of the Unity project. The user's open Editor and existing documentation snapshot changes were preserved.

## Baseline

| Component | Validated version |
| --- | --- |
| Unity Editor | 6000.3.24f1 |
| God | 0.4.0 |
| Diagnostics test consumer | 0.2.0 |
| Documentation companion | 0.7.0 |
| Authoritative documentation | 0.14.0, commit `04b7daf1ac988b3afacbcad09f1b11e8c670db4c` |
| Folder definition | 0.11.0, schema 1.0.0, 67 project folders |
| Odin Inspector | 4.0.2.4 |
| Quantum Console | 2.6.7 |
| Input System / URP / Unity UI | 1.20.0 / 17.3.0 / 2.0.0 |
| Unity Test Framework | 1.6.0 |
| Player target | Windows x64, Mono, development and release |

Commercial dependencies were taken from the already installed project for private validation. No commercial assets were added to the God package or validation evidence.

## Results

| Check | Result and evidence |
| --- | --- |
| Full God test suite | [98 passed, 0 failed, 0 skipped](BuildForge/EditMode.xml). Includes actual Play Mode entry twice with domain reload disabled, retained bootstrap/console, and reuse of an already loaded target. |
| First setup and reruns | [Passed](BuildForge/setup.txt). The real Unity action creates both required scene assets, automatically imports missing TMP resources, configures the console/bridge/EventSystem, and sets build indices 0 and 1. |
| Preservation and conflicts | The integration checks a blocking file, a dirty bootstrap, unrelated unsaved scene content, active-scene preservation, authored startup settings, exact scene-file equality after rerun, and absence of duplicate components. |
| Build Profile override | Existing disabled/duplicated baseline entries are replaced by two enabled leading entries. Other entries retain their state and relative order. The global list is checked separately. |
| Final setup pass | Repeating the final implementation reports 0 new folders, 67 existing folders, 0 new scenes, and one updated profile override. |
| Development player | [Build succeeded: 0 errors, 0 warnings](BuildForge/Development-build.txt). [Runtime passed](BuildForge/Development-runtime.txt): automatic loading, scene indices, console persistence, input focus before and after scene loading, God command execution, and exactly one displayed copy of a log captured while the console was closed. |
| Release player | [Build succeeded: 0 errors, 0 warnings](BuildForge/Release-build.txt). [Runtime passed](BuildForge/Release-runtime.txt): automatic loading and correct indices with developer console access disabled. |

Player checks used `-batchmode -nographics`; console activation and input coordination were exercised through the real Quantum Console and Input System APIs. These are functional checks, not a visual UI review. Unity emitted a ComputeBuffer disposal notice during player shutdown. Other platforms and IL2CPP were not exercised.

Diagnostics 0.2.0 does not expose a logging service. The tested logging route is God's Unity fallback captured by Quantum Console; this does not establish the future project-wide Diagnostics integration.

## Reproduce

1. Prepare a fresh, isolated Unity 6000.3.24f1 project with the project's licensed dependencies, God/Diagnostics packages, documentation companion and documentation 0.14.0 snapshot. Add God to `testables` in its project package manifest. Keep the path short enough for Unity's Windows package-cache paths.
2. Copy `Tools/Validation/BuildForgeValidation.cs` into that project's `Assets/Editor` and `Tools/Validation/ForgeBootstrapPlayerProbe.cs` into its `Assets`. Create `BuildForgeValidation.marker` at its project root. The harness requires the existing `Assets/Scenes/SampleScene.unity` and `Assets/Settings` baseline from this repository's test project.
3. Run Unity in batch mode with `-executeMethod BuildForgeValidation.Setup`. Do not use `-quit`: setup waits for the asynchronous TMP import and exits after the assertions. This first-run harness requires that `Assets/_Project` does not yet exist.
4. Run `Tools/RunUnityValidation.ps1` with the isolated project, exact Editor path, evidence directory and `-Mode EditMode`. The integration test enters actual Play Mode using the generated scenes.
5. Run batch Unity with `-executeMethod BuildForgeValidation.BuildPlayers`. It reruns setup, adds isolated player probes, and builds development and release executables into the project's sibling `Evidence` directory. Run each executable with `-batchmode -nographics`; both must exit 0 and write `COMPLETE` to their runtime evidence.

The setup and player harnesses modify their isolated fixture project. They must not be run against a working game project. Raw logs, players and fixture projects remain in ignored `.local` directories.
