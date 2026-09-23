# Global Forge Editor theme — God 0.9.1

**Status: verified release and installation evidence.** Combined automated validation, final focused UI checks, documented native visual QA, documentation validation, package/documentation publication and installation into the user's Unity project are complete. This integration record preserves the selected releases, refreshed guidance and their validation reports.

## Release scope

| Repository/package | Version |
|---|---|
| Geurts Game Forge God | 0.9.1 |
| Geurts Game Forge Documentation companion | 0.9.1 |
| Geurts Game Forge Diagnostics | 0.5.0 |
| Authoritative Geurts documentation | 0.19.0 |

The dark sci-fi and green Editor presentation established in Diagnostics is now shared across God, Build Forge, Diagnostics, the Documentation dashboard, dependency guidance, the companion's Unity Package Manager subtree, confirmation dialogs and Forge-owned custom inspectors. The canonical `ForgeEditorTheme` API and USS live in God's Editor assembly. Diagnostics reuses that API and declares God 0.9.0 as its minimum. The companion carries a generated, namespaced copy without a God dependency.

The new manifest-selected `GeurtsEditorUIThemeTechnique.md` makes the standard mandatory for existing and future bricks. Runtime/player UI and project game-design content are outside this theme change. Yellow warnings, red errors, the fixed Developer Mode warning/outline, meaningful Odin controls, exact confirmation scope and visible operation results remain part of the standard.

This release includes the coordinated setup work documented in [GameForgeGod080.md](GameForgeGod080.md): God-first installation, optional companion integration, separate package/content update controls, operation guards and the idle/working furnace. That historical record retains its original source-version context; the combined release versions above supersede its unpublished-version instructions.

## Validation environment

- Unity **6000.3.24f1**, revision **4e7b9b5b6244**, Windows Editor.
- Licensed Odin Inspector **4.0.2.4** and Quantum Console **2.6.7**.
- Isolated validation project: `C:/Users/david/.codex/dv`.
- Package sources: the separate `GlobalThemeGod`, `GlobalThemeCompanion` and `GlobalThemeDiagnostics` source worktrees.

The theme and inspector wrappers are Editor-only. These checks make no new runtime/player-backend compatibility claim.

## Combined Editor results

The combined run on **2026-09-23** executed **351 cases: 349 passed, 0 failed, 2 skipped**. The raw report is preserved as [GlobalEditorTheme090.xml](GlobalEditorTheme090.xml). The final layout and contrast adjustments were subsequently checked by the focused UI run below; the entire combined suite was not repeated after those visual adjustments.

| Assembly | Total | Passed | Failed | Skipped |
|---|---:|---:|---:|---:|
| God Editor tests | 198 | 196 | 0 | 2 |
| Documentation Editor tests | 128 | 128 | 0 | 0 |
| Diagnostics Edit Mode tests | 25 | 25 | 0 | 0 |
| **Combined** | **351** | **349** | **0** | **2** |

Both skipped cases are `BuildForgeGameDesignTests.ReparsePointsCannotRedirectImport(False/True)`. The Windows process lacks symbolic-link creation privileges (**error 1314**). Their skip reasons remain in the raw report; they are not counted as passes. NUnit labels the aggregate `Skipped:Ignored` because those two cases are ignored despite zero failures.

The combined log contains **no C# compiler errors or warnings**. It does contain **four** pre-existing Quantum Console `NullReferenceException` callbacks through `DeveloperConsoleBridge.CaptureFallback`, each with two `LogToConsoleAsync` overload frames (**eight matching stack-frame lines**). The earlier setup-task baseline recorded eight callback exceptions with the same stack. The theme does not change that runtime integration; the existing callback issue remains separate from test outcomes and compiler diagnostics. The current full log is retained at `.local/GlobalTheme-final-tests.log` in the integration workspace.

## Final focused UI checks

After the last layout and contrast adjustments, the focused run passed **35/35**, with **0 failures and 0 skips**. The raw report is preserved as [GlobalEditorTheme090-UI.xml](GlobalEditorTheme090-UI.xml). This run covers God's theme-state restoration, dependency UI and Build Forge window; Documentation's theme, dashboard, console status and actual confirmation behaviour; and the Diagnostics Editor window. Its log contains no C# compiler errors or warnings and no Quantum Console callback exceptions.

## Package-reload furnace correction

Live installation exposed a timing issue in an already open God window: its furnace assets could be unavailable during window enable, before the package import completed. God **0.9.1** corrects reloading the missing imported textures without changing the animation or destroying imported assets. The focused furnace/regression run passed **26/26**, with **0 failures and 0 skips**; its raw report is [GlobalEditorTheme090-Furnace.xml](GlobalEditorTheme090-Furnace.xml). The shared theme API still originates in God 0.9.0, and Diagnostics retains that minimum dependency.

## Native visual QA

The following real Unity windows were inspected in the isolated validation project. Captures are retained in [GlobalEditorTheme090](GlobalEditorTheme090/).

| Surface | Width checked | Native checks and evidence |
|---|---:|---|
| Game Forge God dashboard | 600 px | Header, activity presentation, furnace and surrounding cards: [dashboard](GlobalEditorTheme090/God-dashboard.png). |
| God dependency cards | 600 px | Readable semantic labels and card/action layout: [dependencies](GlobalEditorTheme090/God-dependencies.png). |
| Diagnostics preferences | 582 px | Real Odin preferences retain readable fields and groups: [preferences](GlobalEditorTheme090/Diagnostics-preferences.png). |
| Documentation dashboard | 542 px | Dark cards, version/status text and existing Odin actions: [dashboard](GlobalEditorTheme090/Documentation.png). |
| Documentation confirmation | 622 px | Exact target message and reachable controls: [confirmation](GlobalEditorTheme090/Documentation-confirmation.png). Pressing Enter was verified to cancel without starting installation. |
| Build Forge | 782 px | Latest disabled-label and unchecked/checked contrast adjustments: [Build Forge](GlobalEditorTheme090/BuildForge.png). |

Game Forge God and Build Forge were inspected with both Unity dark and light host skins. The Forge content remains dark and readable in either host; the light-host captures are [God](GlobalEditorTheme090/God-light-host.png) and [Build Forge](GlobalEditorTheme090/BuildForge-light-host.png). The Editor's Dark skin was restored and verified after this check.

These captures establish the specific widths and surfaces listed above. Docked behaviour and alternate/high display scaling were **not tested**. All five Forge-owned inspector wrappers were checked through compilation and source coverage, but were **not all individually inspected natively**. No broader visual coverage is claimed.

## Theme and documentation checks

- The canonical-to-companion generator parity check passed for the shared C# source and USS. The companion remains independent of God.
- All **31 companion source files** compiled with the Odin conditional defines absent while licensed assembly references remained available. Separately, the shared theme helper compiled without Odin, God or Quantum Console references. These checks verify the conditional/source dependency boundaries; they do not claim the whole companion compiles with its required licensed assembly references physically absent.
- Companion package static validation passed at 0.9.1.
- Final authoritative documentation validation after the dependency-wording correction passed **55 validation checks and 220 isolated automation assertions**. The subsequent release-pin/current-guidance update passed all **54 static source checks**; the additional check in the full run is the automation suite.
- Shared style restoration, subtree isolation, confirmation cancellation, existing settings/action workflows and package behavior are covered by the relevant combined Editor suites. Passing tests and source review are not substitutes for rendered visual inspection.

## Package publication

The package merges were verified against fetched `origin/main` and each exact commit's `package.json`:

| Package | Version | Verified main commit | Merged pull request |
|---|---|---|---|
| God | 0.9.1 | `c623219020c425a38d7a082714354fa9e14d2f35` | [God #2](https://github.com/Geurtsy/com.geurts.gameforge.god/pull/2), following [theme #1](https://github.com/Geurtsy/com.geurts.gameforge.god/pull/1) |
| Documentation Companion | 0.9.1 | `066d5e8755394ddfa480acd2f53674d14207ec4f` | [Documentation #14](https://github.com/Geurtsy/com.geurts.gameforge.documentation/pull/14) |
| Diagnostics | 0.5.0 | `a8c78e96acd8330b4beb30b543b935c9228d39ec` | [Diagnostics #2](https://github.com/Geurtsy/com.geurts.gameforge.diagnostics/pull/2) |

Documentation **0.19.0** was merged through [documentation #26](https://github.com/Geurtsy/GeurtsGameForge_Documentation/pull/26), verified on `main` at `c47101a1689d523a572a734d97147486c2e58c9a`. Its catalogue pins the exact package commits above, retains the licensed Odin/QC requirements, marks God released, and records Diagnostics' God 0.9.0 minimum.

## Live Unity installation

Supported Unity package operations installed the published Git packages into the user's existing integration project. The first installation report is [GlobalEditorTheme090-install.json](GlobalEditorTheme090-install.json); the final God 0.9.1 correction is recorded in [GlobalEditorTheme091-install.json](GlobalEditorTheme091-install.json). Both reports show `stage: complete`, no error, and `scenesPreserved: true`.

The final report verifies God **0.9.1**, Documentation Companion **0.9.1** and Diagnostics **0.5.0**, with Git hashes exactly matching the publication table above. The active `SCN_BigBang` scene, its root objects, dirty flag and on-disk timestamp match before and after. No scene save or replacement was required. The furnace was visibly present in the live God window after the 0.9.1 upgrade: [installed preview](GlobalEditorTheme090/God-installed-0.9.1.png).

The integration project's package manifest and lockfile record the final Git selections.

## Installed documentation

Before replacement, all 41 installed documentation files and the three managed AI routes were verified byte-for-byte against their published 0.17.0 source; no customizations or reparse paths were found. A local backup was retained before invoking the companion's public `DocumentationIntegration.UpdateDocumentation()` API and accepting its production confirmation. The updater replaced only the documented managed targets.

The [documentation installation report](GlobalEditorTheme019-install.json) records `stage: complete`, installed version **0.19.0**, no failure, no operation still busy and `scenesPreserved: true`. The installed guidance and three routes are checked against the exact published documentation commit in the [managed guidance verification report](GlobalEditorTheme019-guidance.json).

Temporary Editor installation/observation helpers were removed after verification. Existing project settings, unrelated local edits and historical evidence were preserved. Project-authored game-design files were not accessed or changed.
