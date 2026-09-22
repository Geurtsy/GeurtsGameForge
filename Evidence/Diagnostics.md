# Diagnostics 0.3.0 / God 0.5.0 validation

Validated 22 September 2026 in a marked, isolated Windows project. These are draft review candidates, not merged releases. The user's normal open Unity project was not used for validation or modified.

## Exact sources and environment

- God implementation: `9b54e5864528744302ad0a5d7ef3a9b7f91e9161`, package `Packages/com.geurts.gameforge.god`, version **0.5.0**. Subsequent evidence/harness commits do not change that package tree.
- Standalone Diagnostics: `58cfa360dfe77fe7b84068a291f179a2a276a8f5`, version **0.3.0**, requiring God **0.5.0**. The old embedded minimal consumer is retired and recoverable from Git history.
- Documentation guidance used at task start: validated **0.14.2**, `292369a14b8ce51644c66dc392332de6174625c7`. Proposed guidance: **0.15.0**, `84dd471304e54d6dab622abdb9dc46730e08a967` (Technical 0.11.0, Brick Contract 1.2.0, Diagnostics Technique 0.1.0).
- Documentation Unity companion: `1ba941fa3c547711d9f74608dc6bf30dd09390c0`. Companion package version and fetched documentation release version are distinct. The isolated managed snapshot was updated to the exact validated 0.14.2 baseline; its previous snapshot was retained separately.
- Unity **6000.3.24f1**, editor revision `4e7b9b5b6244`; Windows x64; genuine licensed Quantum Console **2.6.7**, Odin Inspector **4.0.2.4**; Input System **1.20.0**, UGUI **2.0.0**, URP **17.3.0**, Test Framework **1.6.0**.
- Host GPU: NVIDIA GeForce RTX 4060 Laptop GPU. IL2CPP support for this exact Unity editor, MSVC **14.51.36231** (compiler 19.51.36257.0), and Windows SDK **10.0.26100.0** were installed with user approval. No reboot was required. Final build concurrency was limited process-locally to four Bee workers.
- No licensed vendor assets, private binary builds, credentials, or generated private fixture archives are included in these repositories.

The production catalogue deliberately retains its verified merged release pins. It does not mislabel these draft revisions as published releases. Use the matching immutable God/Diagnostics candidate URLs in the root README, or the approved catalogue workflow for released packages.

## Performed validation

| Check | Result and evidence |
| --- | --- |
| Complete God + Diagnostics regression suite | **123 passed, 0 failed, 0 skipped** — [Regression.xml](Diagnostics/Regression.xml). Includes all 101 God tests and 22 Diagnostics tests. |
| Actual licensed Odin window | All five Diagnostics sections repainted at 580 × 720; real property tree created; no unexpected GUI exceptions. Included in the 123-test run. Native aesthetic screenshot remains unverified; see limitations. |
| Play transitions | Actual God + Diagnostics enter/exit twice with domain reload both enabled and disabled; service/callback/storage ownership cleanup checked. |
| Existing project setup behavior | Existing 2D/3D untitled-scene preservation tests, real dependency cards, deferred Odin actions, setup idempotence and catalogue/manager regressions passed. |
| Mono release, non-development | **COMPLETE**, including release override denial — [acceptance](Diagnostics/MonoRelease.txt), [build](Diagnostics/MonoRelease.build.txt). |
| Mono internal testing, non-development | **COMPLETE**, including internal override availability and host/client authority boundaries — [acceptance](Diagnostics/MonoInternal.txt), [build](Diagnostics/MonoInternal.build.txt). |
| IL2CPP release, non-development, high managed stripping | **COMPLETE**, actual generated native player — [acceptance](Diagnostics/IL2CPPRelease.txt), [build](Diagnostics/IL2CPPRelease.build.txt). Not a Mono substitution. |
| God-only physical package absence, Mono release | **COMPLETE** — [acceptance](Diagnostics/GodOnly.txt), [build](Diagnostics/GodOnly.build.txt). Diagnostics removed from the isolated project manifest; its assembly physically absent; native QC logging, read-only brick listing and mutation denial all passed. |
| Runtime visual review | All seven views and expanded stack trace rendered from the actual QC canvas; inspected for row wrapping, clipping, header/input separation and selected-view styling. [Logs](Diagnostics/Visual/Logs.png), [expanded](Diagnostics/Visual/ExpandedLog.png), [Topics](Diagnostics/Visual/Topics.png), [Health](Diagnostics/Visual/Health.png), [Inspect](Diagnostics/Visual/Inspect.png), [Overlay](Diagnostics/Visual/Overlay.png), [History](Diagnostics/Visual/History.png), [Session](Diagnostics/Visual/Session.png). |
| Documentation static checks | **48/48 VALID** — [report](Diagnostics/DocumentationStatic.json). |
| Documentation automation | **202 passed, 0 failed** — [report](Diagnostics/DocumentationAutomation.json). |
| Private archive tool | Five private fixture archives generated successfully with explicit standalone source; manifests parsed and hidden/Git metadata exclusion checked. This does not claim that historical fixture install/update probes were rerun against the new implementation. |

## Requirement coverage

The player evidence uses real Quantum Console input, preprocessors, suggestions, command parsing and UI widgets, not a replacement console or mocked command path.

- **Ownership and optional integration:** God owns startup/shutdown; Diagnostics has only God as its brick dependency. Shared logging, commands, checks, inspection, session and network contracts live in God. Stop/re-enable preserves application history and does not expose vendor mutation commands. Legacy manager/logger/settings types do not start a competing service.
- **Logging and audience policy:** Player/Developer switching works freely in release builds. Player receives only explicit Player content; topic/severity overrides cannot bypass classification. Actual Developer command denial provides visible switch-tab guidance. Help and responses remain visible with no selected topics and paused ordinary display; response routing returns the runtime UI to latest Logs.
- **Topics, severity, history:** Independent tab selections and overrides, any-topic matching, stable shared topic colours, invalid-preference repair, contextual severity formatting, expandable details, consecutive grouping and original-record loaded caps are covered by source and regression tests. Full application-launch history remains on disk across scenes and gameplay sessions; paging does not delete retained records. Unlimited loading carries a warning. No permanent product export workflow was added.
- **Threading and lifecycle:** Actual player retains a 3,000-record worker burst across bounded drain batches; shutdown drains 4,097 pending records before closing storage. Tests include exact-once Unity/Forge logging, constructor failure unwind, disposed check cancellation, provider ownership and repeat Play Mode lifetimes. Temporary history is deleted at application end.
- **Sessions and authority:** Explicit game-owned Begin/End, required/forbidden/player-choice policies, sticky cheat provenance, save/restore and preflight-versus-commit restricted entry are tested. Release rejects the testing override at execution. Internal override never bypasses client/host authority. Ending a demo releases only its owned gameplay pause before a new clean session.
- **Input and persistence:** Actual backquote input opens/closes the console; opening disables the active gameplay action map while simulation continues, and closing restores it. Real scene unloading retains exactly one console and one EventSystem and the same application history.
- **Health and inspection:** On-demand shallow/deep checks, explicit gameplay-changing check gates, cancellation, owner selection and audience-filtered read-only inspection share the God registration API. The sample registers real coin/zone state, save flags and game-owned operations without a hard Diagnostics assembly dependency.
- **Performance:** Actual Windows process working set, physical RAM used/total, busiest physical GPU engine and dedicated/shared graphics-memory counters were sampled in all three full players. FPS uses frame timing. Ping consumes a registered networking adapter; the acceptance adapter deliberately supplies disconnected 0 ms and connected 47 ms, not an invented live server. Individual availability/failure states remain separate.
- **UI:** Actual player assertions verify a non-overlapping header, usable viewport, and wrapped text fitting allocated row height in every runtime view. The same virtualized row layout is exercised by multiline logs, inspection and history instructions. The native QC input, resize control and toolbar remain in use.

## Reproduction and limits

Use `Tools/Validation/DiagnosticsValidation.cs`, `DiagnosticsPlayerProbe.cs` and `DiagnosticsVisualValidation.cs` only in a separate licensed Unity project containing `DiagnosticsValidation.marker`. The regression fixture also requires `BuildForgeValidation.marker`. The build harness supports `-ggfMonoOnly`, the explicit package-absence `-ggfGodOnly` mode, and `-ggfSetupOnly` to restore the isolated bootstrap after changing package sources. Before a God-only build, remove the Diagnostics manifest/testables entries and temporarily move the Diagnostics-specific visual Editor harness outside Assets; restore both afterward. Run built players with `-ggfEvidence <absolute-file>` and retain the terminating `COMPLETE` result, not merely build success.

The visual harness uses Unity's supported `RenderPipeline.StandardRequest` to capture the actual runtime canvas offscreen. These images are genuine rendered UI, not mockups; the very high FPS readings in the empty batch fixture are not a game-performance benchmark. Hidden native player screenshots were not treated as successful captures. Native Odin appearance is not claimed visually verified without permission to show the isolated Editor window; functional repaint tests passed.

Only Windows x64 on this host and the stated vendor/editor versions were executed. Native RAM/GPU counters are Windows-specific; unavailable data elsewhere remains explicitly unavailable. Networking authority and scene/save integration are game-provided contracts, not implementations of a networking, scene-loading or save framework. Unadapted asynchronous/iterator QC commands are intentionally rejected until they use an explicit response adapter so late results cannot lose their audience classification.

Earlier validation caught and fixed a static Unity `Reset` message collision, wrapped-row measurement before TMP Awake, QC header layout interaction, and reflection metadata for safe field getters. The first God-only probe checked native text before QC's next Update; its final harness waits for the real queued display without dropping that assertion. Only final evidence is presented as passing.
