# Build Forge setup checklist 0.6.0

Validated on 2026-09-23 using an isolated Unity project at `.local/bf/Project`. The open `UNITY_TEST_GeurtsGameForge` project and its package selections were not changed.

## Change and package boundary

- God 0.6.0 opens a four-step Build Forge window: approved `.gitignore`, a user-selected Codex guide, documented project folders, and bootstrap scenes. Ticks are derived from current files and saved scene configuration rather than persisted completion flags.
- `CreateFolders()` and `SetupScenesAsync()` expose separate steps. `BuildAsync()` remains available to existing automation. Setup preserves user scene content and handles untitled scenes without a save prompt.
- Documentation companion 0.8.0 owns the file templates and installers through its public `BuildForgeIntegration` API. Its source is maintained separately at `C:/Users/david/Documents/GitHub/com.geurts.gameforge.documentation`, based on commit `1ba941fa3c547711d9f74608dc6bf30dd09390c0`.
- Companion installer menu entries are removed. Its dashboard opens Build Forge when the new God window is installed, and retains standalone file installers without God. The separate developer-console menu action is now under Build Forge's Other setup tools.
- A different existing `.gitignore` is preserved and remains incomplete. Guide cancellation writes nothing. Invalid, missing or changed installed content cannot retain a completion tick.

God declares Documentation companion 0.8.0 as its minimum dependency. The companion was subsequently merged to main at `23337e36549e73044a7260af4cca8dd0c349f2fe`. God 0.6.1 includes this setup work and the Brick Manager status tracking described below. Published catalogue pins are maintained independently of these repository merges.

## Validation baseline

| Component | Version |
| --- | --- |
| Unity | 6000.3.24f1, revision 4e7b9b5b6244 |
| God | 0.6.0 source |
| Documentation companion | 0.8.0 source |
| Active documentation | 0.16.0 project-local snapshot, with pre-existing local changes; no exact documentation commit was available |
| Odin Inspector | 4.0.2.4 |
| Quantum Console | 2.6.7 |
| Input System | 1.20.0 |
| Unity UI / Test Framework | 2.0.0 / 1.6.0 |

The complete 41-file documentation fixture was copied from the task's exact selected snapshot and verified byte-for-byte. Licensed dependencies were reused privately from the existing installation; no commercial assets are included in either package.

## Results

- Unity compilation succeeded without C# compiler errors or warnings.
- The initial combined suite passed all 113 God tests and 106 of 108 companion tests. All new setup, menu, file-preservation, cancellation, window and untitled-scene tests passed.
- The two combined-suite failures were the existing close-modal confirmation case producing a Unity UI assertion in hidden batch mode, and the existing companion console-status command test being blocked by God's fallback command policy when Diagnostics is absent. No command policy was weakened for the test.
- A focused rerun passed **157/157** tests, with none skipped and no C# compiler errors or warnings. This included the complete God assembly, all changed companion setup test fixtures, and every decline/close confirmation case; the modal assertion did not recur.
- The independent Documentation companion suite passed **108/108** tests in a fresh standalone project under Unity 6000.3.24f1, with none skipped and no C# compiler errors or warnings. Its console-status test passes without God. Evidence is in the companion checkout's ignored `work~/UnityValidation/TestResults.xml` and `UnityValidation.log`.
- Actual Unity retained-layout checks passed at **580 × 620** and **780 × 850**. All four ticks resolved, descriptions wrapped without overlapping buttons, cards stayed within the window, and scrolling reached both the footer and first step. No installer was run during layout inspection. This was geometry validation, not a screenshot review; results are in `.local/bf/Evidence/BuildForgeWindowGeometry.json` and its log.

Raw test results and logs remain under the ignored `.local/bf/Evidence/BuildForgeSetup*` paths. This change is Editor-only; player builds were not repeated.

## Brick Manager tracking follow-up — God 0.6.1

Brick Manager and Build Forge now share one subscribed read-only status monitor. Both windows use the same four validators and user-selected guide destination. The manager displays verified readiness or the next incomplete step and a direct action to open Build Forge. Opening the setup window never runs an installer.

Scene/project/build-list events, save/discard and Undo/Redo invalidate cached results. A two-second poll of exact setup-file metadata and registered folder existence detects external changes without traversing directories or repeatedly loading scenes. Full verification runs only after invalidation. Busy or unchecked states cannot display stale success; the last observer closing removes Editor subscriptions and stops monitoring.

New regression cases cover pending/busy states, failure and repair, shared evaluations and cleanup, guide destination persistence, actual external-guide creation/deletion, and the real Brick Manager guidance action. The existing update-button interaction test now scrolls the actual dashboard before clicking a catalogue action below the new setup card.

Final God 0.6.1 validation used the same isolated project and dependency versions above:

- The complete God Editor suite passed **121/121** tests, with no failures or skips and no C# compiler errors or warnings. Results are in `.local/bf/Evidence/BuildForgeStatus061Final.xml` and its log.
- Build Forge retained-layout checks passed again at **580 × 620** and **780 × 850**, including all four ticks, wrapped descriptions, non-overlapping controls and scrolling. Results are in `.local/bf/Evidence/BuildForgeWindowGeometry061.json` and its log.
- Brick Manager status-card layout checks passed at **560 × 440** and **900 × 850**. The card and its controls fit, descriptions wrap, and the next incomplete step remains actionable. Results are in `.local/bf/Evidence/BrickManagerStatusGeometry061.json` and its log.

The layout checks inspect actual Unity geometry; they are not screenshot reviews. The Documentation companion remains at the independently validated **108/108** result above. Only ignored validation fixtures were used for these final checks; the active Unity project was not changed.
