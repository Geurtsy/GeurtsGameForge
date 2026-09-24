# Console text selection — Diagnostics 0.6.0

Quantum Console and the Forge Diagnostics Editor now have **Select text** / **Exit selection** buttons in Logs. Selection holds a plain, read-only snapshot of the current filtered loaded page while ordinary capture continues. Drag or Shift-select across records, use Ctrl+A/C, then paste with Ctrl+V into the existing command input, another editable field or an external application. Pasting prepares text without executing it. Selection does not change log-display pause or gameplay pause.

The runtime field temporarily masks conflicting QC command/history/suggestion/drag/cancel keys only while it owns keyboard focus. Native visibility and zoom shortcuts remain available. Its scrollbar retains selection focus. Channel, filter, page, view, response and lifecycle changes release the snapshot and restore owned UI and key configuration. Literal markup and expanded-only details copy faithfully. More than 12,000 rendered runtime lines show recovery guidance instead of truncated output; resize checks resolve QC's native layout before TMP renders, covering width and height changes.

## Published sources

- Diagnostics 0.6.0: `ed5818781f034651ce55686f5cddade007940724`, [package pull request](https://github.com/Geurtsy/com.geurts.gameforge.diagnostics/pull/5).
- Documentation 0.20.0 / Diagnostics Technique 0.3.0: `25c467c35723e0b790edf6d7e61cf404ab8c855c`, [documentation pull request](https://github.com/Geurtsy/GeurtsGameForge_Documentation/pull/29).
- God 0.9.1 and Documentation Companion 0.9.1 pins are unchanged. The original project's installed managed documentation remains 0.19.0; publishing source documentation does not perform a Companion content update.

## Verification

The disposable, licensed `C:/Users/david/.codex/dv` project uses Unity **6000.3.24f1**, Odin **4.0.2.4** and Quantum Console **2.6.7**.

- `EditMode.xml`: **67/67 passed**, including the real Odin window's SelectAll/Copy/Paste command handlers, literal text, stable capture, audience/filter changes, allowed/hidden responses and teardown. Clipboard contents are restored in `finally`.
- `PlayMode.xml`: **10/10 passed**, using the real QC prefab and TMP pointer/key handlers. Checks include a visible highlight, cross-record source copying beyond the first glyph mesh, read-only editing protection, native command-input paste without execution, focus/key restoration, scrollbar dragging, oversized output, and narrowing/height changes of a large active selection. Unexpected Unity warnings/errors fail these tests.
- `MonoBuild.txt` and `IL2CPPBuild.txt`: non-development Windows x64 builds with **0 errors and 0 warnings**. IL2CPP uses High managed stripping.
- `Mono.json` and `IL2CPP.json`: **140/140 acceptance checks each**. These exercise the existing narrow/fullscreen/zoom/transparency behavior plus selection and clipboard paths in actual release players. The probe preserves the user's clipboard and never submits pasted text.
- `Mono-selection.png` and `IL2CPP-selection.png`: actual player screenshots, visually inspected for the green multiline highlight, literal tags, readable text, complete selection guidance and reachable controls. These are rendered output, not mockups. The reports also record the narrow/fullscreen/transparency captures in the isolated project.
- `PackageResolutionBlocked.json`: automatic execution approval rejected the isolated published-Git UPM verification twice, reporting only `blocked by policy`; neither command executed. The published remote main tree exactly matches the validated local-source tree, but a fresh Git-source `PackageInfo`/lock verification is not claimed. The consuming manifest/lock therefore remain at their previously verified **0.5.2** source. The successful local-source UPM resolver was removed; the rejected release resolver was never installed into Assets.
- Documentation metadata/source validation: **54 checks passed** after the final release references. The earlier full documentation run passed **55 checks including 220 automation assertions**.

An initial test fixture teardown error and a probe-only missing redraw were corrected before the successful reports above. The large-page resize test also found and fixed a real native layout timing issue: the new viewport dimensions now resolve before TMP updates its scrollbar and selection mesh. No vendor source was changed.

## Live project and coordination

The consuming manifest and lock remain at **0.5.2** because the new Git-source UPM check was rejected. The already-open original Unity project still resolves **0.5.1**: the existing Windows Security network-access prompt for the other task's `sceneloadingsmoke.exe` continues to obstruct native desktop interaction. No security permissions were changed, and no pending live-project upgrade helper or request was installed. Native desktop key/pointer interaction and a fresh native Editor visual matrix are not claimed; the control-handler tests, real system clipboard and rendered release-player evidence above are separate evidence. Diagnostics 0.6.0 is published in the catalogue for an explicit package update.

`PreservedFiles.json` records unchanged SHA-256 hashes and disk timestamps for both original saved scenes, Editor Build Settings, Project Settings and the user's Diagnostics settings. No original live scenes were opened, closed or saved, and no Play Mode or Build Profile changes were made there. A fresh in-memory hierarchy/dirty-state snapshot is not claimed. The Scene Loading/Bootstrap task was notified; its worktree and God implementation were not modified.
