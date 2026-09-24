# Quantum Console presentation acceptance — Diagnostics 0.5.1

Verified 24 September 2026 using Unity 6000.3.24f1, licensed Quantum Console 2.6.7 and Odin Inspector 4.0.2.4 in a separate validation project. No commercial source/assets are included in this evidence.

Diagnostics release: `0f87755b178d777b5a82019ee6d54590f7708abe`, [merged PR 3](https://github.com/Geurtsy/com.geurts.gameforge.diagnostics/pull/3). God remains 0.9.1 and Documentation Companion remains 0.9.1. The Scene Bootstrap implementation uses its own worktree and was coordinated separately; this release changes no God or bootstrap APIs.

Authoritative documentation release: 0.19.1, Diagnostics Technique 0.2.3, commit `1dd50c356bc4b678cc0e80d3560075da52cd0c2e`, [merged PR 27](https://github.com/Geurtsy/GeurtsGameForge_Documentation/pull/27). Its 55 validation checks include 220 passing automation assertions. The installed 0.19.0 managed documentation snapshot is retained; content refresh remains the companion's separate confirmed Update action. Its existing mandatory global Editor theme standard is unchanged.

## Result

- Player and Developer are the two Channel choices. Views and Logs actions have separate labelled groups and contextual explanations. Filters and Metrics make the former Topics and Overlay labels clearer.
- Dark surfaces and green active text/underlines identify selections, while existing warning/error severity colours remain distinct.
- Fullscreen expands the existing QC container; Restore returns to its previous reachable window. Application fullscreen mode and command permissions remain unchanged. Native zoom stays available; the diagonal grip remains a drag-to-resize control.
- Narrow windows grow within the available canvas to preserve labels, history and command input. A large saved metrics overlay moves behind an open fullscreen console and returns to the foreground when closed/restored, without changing its saved layout.
- Detach restores QC content, viewport offsets, native control enabled states and shell colour, including after repeated attach/detach.

## Validation

| Check | Result |
| --- | --- |
| Diagnostics Editor tests, including five fullscreen geometry cases | 30 passed, 0 failed |
| Real licensed-prefab PlayMode tests | 3 passed, 0 failed |
| Windows x64 Mono, non-development build | Succeeded, 0 errors, 0 warnings |
| Windows x64 IL2CPP, high stripping, non-development build | Succeeded, 0 errors, 0 warnings |
| Mono standalone acceptance | 84 checks passed |
| IL2CPP standalone acceptance | 84 checks passed |
| Actual native mouse clicks on Fullscreen and Restore | Both verified visually in the built player |

Player checks include independent channel filtering, Help responses while logs are paused, 500 × 320 requested minimum sizing, 480 × 420 narrow layout, native DynamicCanvasScaler zoom, fullscreen bounds, close/reopen, overlay ordering, and native presentation restoration. The test-only opt-in probe lives in the Diagnostics package's ignored `Tests/PlayerSmoke~` folder; the build harness is `Tools/Validation/QuantumConsolePresentationValidation.cs`.

Rendered screenshots below came from the visible player and were inspected. Hidden-window screenshots are excluded from visual evidence. No original-project scene, gameplay setting, Build Profile or licensed asset was changed by these isolated tests.

## Installed package verification

The original Unity project was idle before a Diagnostics-only supported UPM `Client.AddAndRemove` request installed the immutable release above. Unity reported Diagnostics 0.5.1 at that exact Git hash, a running God-owned Diagnostics registration, no compilation failures, and a completed domain reload. The request removed no package and changed no God or Documentation Companion pin.

The observer compared loaded scene paths, names, roots, complete hierarchy, active/dirty state and disk timestamps before and after installation; all matched. It also verified hashes and timestamps of the existing Diagnostics preferences, ProjectSettings and EditorBuildSettings. An independent file check covered those files plus both saved bootstrap/development scenes; all hashes and timestamps matched. The temporary observer and request were removed after verification. See `installed-package.json` and `preserved-files.json`.

![Windowed grouped controls](windowed.png)

![Fullscreen with reachable controls](fullscreen.png)
