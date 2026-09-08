# Geurts Game Forge God — requirement-to-evidence report

Validated on 8 September 2026. God, Diagnostics and the required Documentation companion are merged into main and were installed successfully through Unity Package Manager using their public Git URLs. The package sources and runnable validation harnesses are included in this repository.

## Delivered implementation

- **Geurts Game Forge God 0.1.0**, `com.geurts.gameforge.god`: the Odin Brick Manager, package catalogue reader, Unity package operations, settings, dependency lifecycle, optional capabilities/events and developer console integration.
- **Geurts Game Forge Diagnostics 0.2.0**, `com.geurts.gameforge.diagnostics`: a deliberately minimal real consumer, with identity, startup/shutdown, a retained test message and a test log action. The existing separate 0.1.4 Diagnostics repository was inspected and preserved.
- **Documentation contract and catalogue**: focused owner documents, manifest selections and usage guidance in the authoritative documentation repository. The catalogue lists verified merged Git sources for Documentation 0.5.1, God 0.1.0 and Diagnostics 0.2.0.
- **Documentation companion 0.5.1**: required Odin/Quantum Console assembly integration and a read-only console status command, merged through pull request #7. The existing dashboard work was retained by branching from its merged main revision; it was not rewritten.

## Verified environment

| Component | Actually exercised |
| --- | --- |
| Editor / platform | Unity 6000.3.22f1, Windows |
| Odin Inspector | 4.0.2.4, real licensed installation |
| Quantum Console | 2.6.7, real licensed prefab and APIs |
| Rendering / input | Universal Render Pipeline 17.3.0, Input System 1.20.0 |
| Unity test framework | 1.6.0 |
| Player | Standalone Windows 64-bit development build, Mono, Direct3D; copied project rendering/input settings, isolated validation scene |
| Documentation checks | PowerShell 7 and Windows PowerShell 5.1 |

The source project uses God and Diagnostics from this repository's local package folders. Its Documentation Git lock was deliberately advanced to the merged 0.5.1 dependency for delivery. The isolated Git-install validation actually resolved all three public main URLs, compiled them and verified God and Diagnostics running. Commercial assets are excluded from the authored package deliverables. No existing game scene or `Docs/GameDesign` content was inspected or edited for this work.

## Requirement checklist

| Requirement | Implementation and evidence |
| --- | --- |
| Exact identity; God depends on Documentation; consumers depend on God | Package manifests use the confirmed identifiers. Actual Unity installs and the player resolve these assemblies. [Merged-main Git installation](git-install.txt) verifies all three package IDs, versions, Git commits and running bricks after compilation. |
| Required Odin and Quantum Console, without invented commercial package IDs | Direct references to the installed Sirenix libraries and `QFSW.QC`; real Odin settings panel and player console checks. Companion command verified in the combined test suite. |
| Installed and available inventory, versions, website, descriptions and source state | `BrickInventory` merges actual Unity packages with schema-validated catalogue entries. Screenshots captured before publication show local development sources, unknown availability and the then-current Documentation 0.5.0 Git source. The published catalogue now supplies all three verified package releases. Unreleased entries receive no actionable installation. |
| Polished Odin manager and state-dependent controls | Real `OdinEditorWindow`, styled scrollable cards, grouped actions, text and colour status, an activity panel and Odin settings/action rendering. Reviewed at its practical 560-pixel minimum width. See screenshots below. |
| Individual installation and Install All | The controlled integration harness uses the actual controller's Install All selection and actual Unity `Client.Add`; its missing archive fails, then succeeds through Retry. No fake public releases are published. |
| Individual and bulk checks | Controller checks identify both controlled God and Diagnostics updates. A live Check All in the user's Editor also resolved the real configured Documentation Git commit and version. |
| Individual update; Update All including God | Actual Diagnostics 0.2.0 → 0.2.1 update; confirmed bulk update to God 0.1.1 and Diagnostics 0.2.2. The test verifies both names in confirmation and that the queue continues after God's code reload. [Integration transcript](integration.txt). |
| God's self-update really loads new code | After Unity installs the controlled 0.1.1 archive and reloads assemblies, the running God implementation reports 0.1.1. The transcript records this assertion separately from package resolution. |
| Registration, duplicates and lifecycle | Behaviour tests exercise duplicate rejection, ordered starts/stops, missing providers, startup failure/Retry and subscription cleanup. Repeated real Play Mode transitions with domain reload disabled keep one running God. [105 passing tests](EditMode.xml). |
| Enable/disable stops functionality and retains settings | Real Diagnostics disable/enable during package integration and in the built player; unit assertions check Stop, retained data and restart. |
| Updates preserve settings | A custom Diagnostics message survives both the individual update and bulk update across reload. |
| Confirmed removal deletes only owned settings; Cancel changes neither | Real Unity removal plus exact file deletion in the isolated project. Unit checks preserve another brick's data. Live native confirmation was inspected and cancelled; the package remained installed. [Live cancellation record](live-cancelled-operation.json). |
| Fresh reinstall defaults | Actual Diagnostics reinstall after confirmed removal reads its constructor defaults. |
| God without Diagnostics | Actual integration removes Diagnostics and verifies God stays running before reinstalling it. |
| Dependency-aware God removal | Diagnostics blocks removal until removed. A separate observer then invokes actual God removal, verifies its settings deletion and persisted success after its code disappears, and confirms Documentation/Odin/Quantum Console remain. [Self-removal evidence](self-removal.txt). |
| Local cache first; no catalogue request at startup | `LoadLocal` reads cache/snapshot without network, verified by a transport that records whether it is called. Network refresh is scheduled by manager opening or Refresh. |
| Offline, malformed or missing catalogue and Retry | Failure tests retain useful cached data and verify successful retry; a malformed cache falls back to the valid documentation snapshot. A live pre-publication 404 displayed an explicit message and Retry. Publication and online verification are recorded in [Delivery.md](Delivery.md). |
| Accurate operation visibility and failures | Serialized Unity requests, persisted jobs/history, actual stage text and animated activity without fabricated percentages. The controlled archive failure returns Unity's real error; Retry completes it. Live cancellation appears directly in the manager. [Final successful record](final-operation.json). |
| Compatibility explanations and Continue/Cancel | A controller test exercises a Unity-version warning, verifies the Continue/Cancel choices and cancels before any package request. Compatibility alone does not block the operation. |
| Runtime/editor boundary | The built player contains `Geurts.GameForge.God.dll` and `Geurts.GameForge.Diagnostics.dll`; no Geurts editor-management assembly is included. [Build result: zero errors and warnings](build.txt). |
| Real developer console integration | Running player verifies God's captured log, both actual Quantum Console commands, Diagnostics discovery/enable/disable, console activation and PlayerInput map pause/resume. [Runtime result](runtime-evidence.txt). |
| Authoritative catalogue/contract and brick reuse requirement | Separate documentation changes add the owner documents and manifest selections. Both PowerShell runtimes pass 46 validation checks and 165 automation tests each. [PowerShell 7](documentation-pwsh.json), [Windows PowerShell 5.1](documentation-powershell51.json). |
| Standalone Documentation integration | Its own Unity harness passes all 76 tests with real Odin and Quantum Console installed. [Standalone test results](DocumentationStandalone.xml). |
| Narrow scope and preservation | No migration, backup, rollback or recovery framework; no later bricks, full diagnostics system or Game Forge Intelligence changes. Existing source checkouts and user-authored content are preserved. The project Documentation lock intentionally advances to required 0.5.1; it does not revert to the older starting revision. |

## Live screenshots

These images were captured from the real Unity Editor, not generated mockups. The manager uses a scrollable layout; separate images show content at different scroll positions.

- [Catalogue and offline explanation](manager-small.jpg)
- [God controls, with no Disable action](manager-god-controls.jpg)
- [Diagnostics controls, Odin setting and test action](manager-diagnostics-settings.jpg)
- [Native package-and-settings removal confirmation](removal-confirmation.jpg)
- [Visible cancellation outcome](manager-cancelled.jpg)
- [Successful live Git update check](manager-live-git-check.jpg)

## Practical limits and release status

- The user's later instruction explicitly authorized merging to main. Git-installable packages are available; no separate GitHub release tags were created. Exact merge commits and live catalogue verification are in [Delivery.md](Delivery.md).
- Controlled archive versions exist solely to exercise real Unity operations. They are not published or listed as production releases.
- Automatic Git metadata checks currently support public GitHub HTTPS sources and exact package subfolders. Unavailable/private sources report the actual failure. Registry handling is implemented, but no private registry release or authenticated Git source was available for end-to-end testing.
- Validation covers the installed Windows Unity/tool versions and a Windows Mono development player. Other platforms, IL2CPP, release-player execution and other Unity/tool versions were not tested. The developer-only gate is implemented; no claim is made that all build targets passed.
- Unity emitted a ComputeBuffer disposal notice on player shutdown. The runtime assertions passed and no runtime exception occurred; this notice was not treated as evidence of a Geurts failure. The final build itself reports zero warnings and zero errors, and the final Editor compile has no C# diagnostics.
- Successful UPM resolution is reported as package installation, not as proof that arbitrary newly installed third-party scripts compile. The queue prevents duplicate/conflicting manager actions and reconciles actual installed state across normal Unity reloads.
- The local raw Unity logs and executable remain under ignored `.local/Evidence`. The concise transcripts, full test-result XML and actual screenshots above are included for review. Earlier failed validation attempts were corrected; this report points to the final passing runs.

## Try it

Open `UNITY_TEST_GeurtsGameForge` in Unity 6000.3.22f1, then **Tools → Geurts Game Forge → Brick Manager**. Expand Diagnostics to inspect its setting and emit a test log. The [repository setup instructions](../README.md) explain required licensed tools, TextMesh Pro resources, development sources, console setup and isolated integration tests.

Review links, exact tested commits, merge results and installation instructions are recorded in [Delivery.md](Delivery.md). All final work used background tools after the user requested computer control to stop.
