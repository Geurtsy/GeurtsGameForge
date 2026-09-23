# Geurts Game Forge

Geurts Game Forge God owns the Brick Manager and shared contracts. Diagnostics is maintained in its standalone repository:

- `Packages/com.geurts.gameforge.god` — God 0.6.3.
- `https://github.com/Geurtsy/com.geurts.gameforge.diagnostics.git` — standalone Diagnostics 0.3.0. The obsolete embedded 0.2.0 source is retired; its historical releases remain recoverable from Git.
- `UNITY_TEST_GeurtsGameForge` — the existing Unity 6000.3.24f1 test project.

God 0.6.3 includes the Build Forge setup checklist with green completion borders, shared Brick Manager setup tracking, furnace artwork and required dependency upgrades, plus disabled-update explanations. It requires Documentation companion 0.8.1, which recognizes the approved .gitignore across Windows and Unix line endings without rewriting it. The production catalogue advertises verified immutable release commits; the installation instructions below select the current main branch. Private test archives remain validation fixtures and are never published as releases.

The Documentation card shows required external dependency boxes without expanding its details. Odin Inspector and Quantum Console turn green and show **Installed and ready** when their required components are loaded and Unity has no script compilation errors. Status refreshes automatically during compilation/import; missing, unavailable and unverified tools remain non-green. This checks Editor availability, not scene-specific console setup or every vendor feature.

## Setup

For **God 0.6.3 and Diagnostics 0.3.0**, use **Window → Package Manager → + → Install package from git URL** and install these in order after importing the licensed tools:

```text
https://github.com/Geurtsy/com.geurts.gameforge.documentation.git#6fea33a350f41dfd86b53fad7bf1682d06f4c26c
https://github.com/Geurtsy/GeurtsGameForge.git?path=/Packages/com.geurts.gameforge.god#main
https://github.com/Geurtsy/com.geurts.gameforge.diagnostics.git#5adf5d22d5102f9c8c178b1f13fe54a6394e4283
```

For catalogue-managed installation and updates, use the authoritative catalogue. Diagnostics 0.3.0 requires God 0.5.0 or newer; do not combine it with the older God prototype. The existing test project's package selections are retained; isolated validation uses both current local source packages.

To update an older Forge installation, select **Refresh Catalogue**, then **Check All for Updates** and **Update All** in Brick Manager. From God 0.5.0, use Update All or update Documentation to 0.8.1 before updating God individually. A commit-pinned installation discovers newer releases through the catalogue; publishing a new main commit alone does not change that catalogue entry.

Unity does not resolve a Git dependency from another package's `package.json`; install Documentation first. Git must be installed and available to Unity. For a private repository, the Git credential helper used by Unity must already have access to that repository.

1. Open the existing Unity project with **Unity 6000.3.24f1**. Import your licensed **Odin Inspector** and **Quantum Console** through their supported distribution. Quantum Console requires Unity's Input System and TextMeshPro/UGUI. Build Forge imports missing TMP Essential Resources in a fresh project. Commercial tools are not distributed in these Geurts packages.
2. Keep **Geurts Game Forge Documentation** (`com.geurts.gameforge.documentation`, required 0.8.1 or newer) as a direct project dependency. Install its real Git source through Unity Package Manager if absent: `https://github.com/Geurtsy/com.geurts.gameforge.documentation.git`. God declares a semantic version dependency; Unity does not support Git URLs in a package's dependency declarations.
3. For source development, use **Window → Package Manager → + → Install package from disk** and select `Packages/com.geurts.gameforge.god/package.json` in this repository, then the Diagnostics package manifest. A package manager operation may compile scripts and reload the Editor.
4. Open **Tools → Geurts Game Forge → Brick Manager**. God stays enabled. Expand a card to inspect dependencies, source and Odin settings. Enable Diagnostics for the full runtime QC controls and **Tools → Geurts Game Forge → Diagnostics** Odin window.
5. For the new source version, install Documentation companion **0.8.1** and update its project snapshot to **documentation 0.16.0 or later**, then open **Build Forge** in Brick Manager (also under **Tools → Geurts Game Forge**). Complete the four steps for `.gitignore`, the Codex guide, folders and bootstrap scenes. Verified steps gain ticks and green borders. BigBang remains at build index 0 and DevPlayground at index 1, with Quantum Console in BigBang. Existing scenes and settings are preserved. See the [Build Forge workflow](Packages/com.geurts.gameforge.god/Documentation~/GettingStarted.md#build-forge) for setup, Play Mode, custom startup and reruns.
6. For a separate scene outside that boot flow, select **Build Forge → Other setup tools → Add developer console to active scene**. It installs the same all-build console and Input System integration. Tilde/backquote toggles it; opening pauses gameplay input, not simulation. Player/Developer tabs are freely available, distinct from internal-only testing override. Active `PlayerInput` maps are handled automatically; assign extra gameplay action assets on the bridge when needed. Save that scene yourself.

Local folder and embedded packages are development sources: update them through their source checkout. The manager never pretends these are remotely updatable. Use the controlled archive workflow below to test real install and update actions.

See [Build Forge validation](Evidence/BuildForge.md) for the 98-test result, scene preservation checks, and development/release Windows player evidence for God 0.4.0.

God 0.4.1 preserves open untitled scenes without requiring a save. See [untitled scene validation](Evidence/BuildForgeUntitledScene.md) for the 101-test suite and 2D/3D setup regressions.

## Catalogue and documentation

God includes a **Dependencies** section for Odin Inspector and Quantum Console. It tracks imported and downloaded versions separately, checks ownership in Unity My Assets, opens the selected product for download/install, and offers direct native import for verified purchases already downloaded. **Add dependency** saves more Asset Store tools by product link or ID, with optional assembly detection. **Untrack** removes only custom tracking. See the [dependency workflow](Packages/com.geurts.gameforge.god/Documentation~/GettingStarted.md#dependencies) for publisher purchases, unavailable ownership checks and initial project prerequisites.

The authoritative machine-readable catalogue belongs to **GeurtsGameForge_Documentation**, at `GeurtsTechniques/GeurtsBrickCatalogue.json`, alongside `GeurtsBrickContract.md`. The supporting changes are merged into that repository's main branch. The fetched Unity-project documentation is read-only and is not silently patched by this implementation.

The catalogue lists verified merged package revisions. Installed package detection also works if the catalogue is temporarily unreachable. With Developer Mode enabled, load a controlled local catalogue with **Tools → Geurts Game Forge → Development → Load Test Catalogue**. This explicit development choice survives script reloads within the Editor session. **Use Authoritative Catalogue** exits test catalogue mode; disabling Developer Mode also returns to the authoritative catalogue.

**Developer Mode is for Geurts Game Forge package developers only.** Its button and warning stay fixed above the scrolling catalogue, and a red outline surrounds the window while enabled. The preference and remembered local source folders belong to this project and computer under UserSettings. Existing local installations initialize the mode as enabled; other projects start with it off. Use **Use Local Source Folder** to select a matching package checkout. Re-enabling Developer Mode offers to switch installed packages back to remembered folders.

Turning Developer Mode off does not immediately replace packages. After checking the published source, **Update** or **Update All** warns that it will overwrite local changes and lists the exact package folders. Accepting installs the verified release through Unity, overwrites those local folders with its contents and discards local edits and extra files without a backup. Git metadata, other package folders and saved package settings are retained. Cancel leaves package sources untouched. Embedded package folders must first be moved out of the project's Packages directory through the development workflow. An interrupted overwrite can leave a partial source folder and is reported as a failure.

Each card has a persistent **Planned**, **Available** or **Installed** label. Planned entries have `released: false` and no release version or installation source; their purple cards show their description and a View Plans link. Available means a release is listed but not installed in this project. Installed takes precedence over catalogue release status, including local development packages. Update/check/progress information appears separately, so an installed package can also show Update Available. Planned entries do not run remote package checks or participate in Install All or Update All.

Opening Brick Manager, refreshing, or selecting Check All checks every released or installed package source. Installed Git branches use their configured reference and the version from its actual `package.json`; a catalogue snapshot is not presented as live availability. Updates preserve that reference for future checks. Commit-pinned release installations advance through the catalogue within the same repository and package folder. Explicit tags continue to follow their configured tag. Local folder packages are maintained in their checkout.

When **Update** is disabled, the brick card displays **Update unavailable** with the reason and an applicable next step. The same explanation appears in the button tooltip. **Update All** also explains why it is unavailable; messages refresh as checks, package operations and Unity work finish or Developer Mode changes.

Released or installed cards show installed and checked source versions, Git revisions and check time. Green means current or newer than the checked source; local source cards are neutral and show the verified published version without claiming their files match Git. Orange means an update or a revision difference requiring review. Blue animated bars show checks, queued work and Unity installation; red reports failures. Unity package operations have no download percentage, so the manager reports stages and actual completed package counts. Failed checks clear the target and show unknown availability. Installation requires a verified source. Normal release updates exclude older versions or Git revisions; explicitly overwriting a local development package may select an older published version and warns about that possibility.

When Git versions match but commits differ, the manager compares the package folder's Git tree. Identical package contents remain current even if an unrelated package or merge changed the repository commit. Different contents in a newer revision are explained explicitly; divergent history retains a Continue/Cancel warning. Checks do not claim compilation success.

Private GitHub repositories use the same saved Git credentials as Unity's Git installation when public metadata requests cannot access the repository. This path reads a shallow, blob-filtered bare repository under `Library/GeurtsGameForge/git-metadata` and the package manifest; it does not check out package assets. Git must already have access, and credential prompts are disabled during checks. Failures remain visible with Retry guidance.

The production catalogue identifies exact merged Git commits and compatible dependency versions. A suitable available brick must be used before recreating its functionality.

## Settings and removal

Project settings are one JSON file per brick in `ProjectSettings/GeurtsGameForge`. Update and Disable preserve them. Disable stops the brick and suspends its mandatory consumers. Removal first explains the package and settings deletion, requires confirmation, calls Unity, then deletes only the successfully removed brick's file. Cancellation changes neither. Reinstalling receives defaults.

Remove packages depending on God before removing God. Embedded source folders cannot be deleted through God; move them through your source-development workflow. God's own removal uses Unity's normal Remove request while briefly holding assembly reload so it can finish its exact settings deletion. Its operation record stays in `Library/GeurtsGameForge/operations.json` after the manager code is removed. Shared third-party dependencies are retained.

Player defaults are generated during a build from installed bricks' project settings. Player overrides use `Application.persistentDataPath/GeurtsGameForge`. Removing an Editor package cannot erase settings from previously distributed player installations.

## Validation

See [requirement-to-evidence report](Evidence/Requirements.md) for performed checks and remaining limits. Source, implementation and actual test evidence are distinguished there.

The current full Diagnostics validation is in `Evidence/Diagnostics.md`, using `Tools/Validation/DiagnosticsValidation.cs` and `DiagnosticsPlayerProbe.cs` in a marked isolated licensed project. It covers actual player execution and optional-package absence. Do not run destructive package fixtures in an open game project.

The following earlier foundation workflow is retained as historical tooling for its original package revisions. `Tools/CreateTestPackages.py --output <fresh-directory> --diagnostics-source <source-folder>` creates private fixture archives with explicit test dependency versions; no Git metadata or vendor content is included. Use a fresh output folder because Unity caches archives by identity. The older God player probe expects the historical minimal-consumer behavior; use the new Diagnostics probe for 0.3.0.

`Tools/Validation` contains the external validation harness. Copy `GeurtsGodValidation.cs` to an **isolated** project's `Assets/Editor` and `GeurtsGodPlayerProbe.cs` to `Assets/Validation`; create `GeurtsGodValidation.marker` only in that isolated project. Optionally put the absolute fixture directory in `GeurtsGodValidation.fixtures`. The integration test deliberately installs, updates, disables and removes test packages and their settings. It must not run against a game project. Keep the real third-party tools available in the isolated project. To test God's actual removal, first move these two typed probes out of Assets, then copy `SelfRemovalValidation.cs` alone to `Assets/Editor` and execute `SelfRemovalValidation.Run`; it observes removal without needing God's assemblies afterward.

`Tools/RunUnityValidation.ps1` starts Unity validation in a hidden process and prints the process identity and evidence location. Pass the exact Editor executable, isolated project and evidence directory. Edit Mode includes behavioural tests and repeated Play Mode transitions. Integration exercises actual Unity package requests across reload. Build creates and builds only the isolated test scene. Run the resulting player to obtain `runtime-evidence.txt` beside the executable.

## Existing work and scope

The existing standalone Diagnostics repository is reused for the complete 0.3.0 implementation. God alone starts its service; old manager/logger/settings types remain compatibility surfaces, not a competing implementation. Shared logging/check/inspection/session/network APIs belong to God so other bricks do not acquire a hard Diagnostics dependency. The obsolete embedded minimal consumer was removed from this branch and remains recoverable in Git history.

The six later bricks are listed as Planned: Settings System; Scene Loading and Bootstrap; Save and Load; Audio; User Interface Foundations; Object Pooling. These catalogue entries do not publish or implement packages. Game Forge Intelligence is separate and untouched.
