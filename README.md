# Geurts Game Forge

Geurts Game Forge God is the Brick Manager and shared foundation. Package sources are maintained together in this repository:

- `Packages/com.geurts.gameforge.god` — God 0.1.2.
- `Packages/com.geurts.gameforge.diagnostics` — minimal Diagnostics test consumer 0.2.0.
- `UNITY_TEST_GeurtsGameForge` — the existing Unity 6000.3.22f1 test project.

These packages are installable from this repository on `main`. Private test archives remain validation fixtures and are never published as releases.

## Setup

For Git installation, use **Window → Package Manager → + → Install package from git URL** and install these in order after importing the licensed tools:

```text
https://github.com/Geurtsy/com.geurts.gameforge.documentation.git#main
https://github.com/Geurtsy/GeurtsGameForge.git?path=/Packages/com.geurts.gameforge.god#main
```

The optional minimal test consumer is:

```text
https://github.com/Geurtsy/GeurtsGameForge.git?path=/Packages/com.geurts.gameforge.diagnostics#main
```

Unity does not resolve a Git dependency from another package's `package.json`; install Documentation first. Git must be installed and available to Unity. These public repository URLs do not need package-specific credentials.

1. Open the existing Unity project with **Unity 6000.3.22f1**. Import your licensed **Odin Inspector 4.0.2.4** and **Quantum Console 2.6.7** through their supported distribution. Quantum Console requires Unity's Input System and TextMeshPro/UGUI. Before adding its scene prefab, use **Window → TextMeshPro → Import TMP Essential Resources**. The setup action reports missing resources before adding scene objects. Commercial tools are not distributed in these Geurts packages.
2. Keep **Geurts Game Forge Documentation** (`com.geurts.gameforge.documentation`, required 0.5.1 or newer) as a direct project dependency. Install its real Git source through Unity Package Manager if absent: `https://github.com/Geurtsy/com.geurts.gameforge.documentation.git`. God declares a semantic version dependency; Unity does not support Git URLs in a package's dependency declarations.
3. For source development, use **Window → Package Manager → + → Install package from disk** and select `Packages/com.geurts.gameforge.god/package.json` in this repository, then the Diagnostics package manifest. A package manager operation may compile scripts and reload the Editor.
4. Open **Tools → Geurts Game Forge → Brick Manager**. God stays enabled. Expand a card to inspect dependencies, source and Odin settings. The Diagnostics test setting and Quantum Console command `GeurtsGameForge.Diagnostics.TestLog` demonstrate retained settings and real lifecycle control.
5. To add the real developer console to an open test scene, select **Tools → Geurts Game Forge → Add Developer Console to Scene**. This explicitly instantiates the installed Quantum Console prefab, enables development-only support and Unity log capture, creates an EventSystem if needed, and adds Input System focus coordination. Inspect the added bridge to assign extra gameplay action assets; active PlayerInput maps are handled automatically. Save the scene yourself when appropriate.

Local folder and embedded packages are development sources: update them through their source checkout. The manager never pretends these are remotely updatable. Use the controlled archive workflow below to test real install and update actions.

## Catalogue and documentation

The authoritative machine-readable catalogue belongs to **GeurtsGameForge_Documentation**, at `GeurtsTechniques/GeurtsBrickCatalogue.json`, alongside `GeurtsBrickContract.md`. The supporting changes are merged into that repository's main branch. The fetched Unity-project documentation is read-only and is not silently patched by this implementation.

The catalogue lists verified merged package revisions. Installed package detection also works if the catalogue is temporarily unreachable. For testing, load a controlled local catalogue with **Tools → Geurts Game Forge → Development → Load Test Catalogue**. This explicit development choice survives script reloads within the Editor session. **Use Authoritative Catalogue** exits test mode.

Each card has a persistent **Planned**, **Available** or **Installed** label. Planned entries have `released: false` and no release version or installation source; their purple cards show their description and a View Plans link. Available means a release is listed but not installed in this project. Installed takes precedence over catalogue release status, including local development packages. Update/check/progress information appears separately, so an installed package can also show Update Available. Planned entries do not run remote package checks or participate in Install All or Update All.

Opening Brick Manager, refreshing, or selecting Check All checks every released or installed package source. Installed Git branches use their configured reference and the version from its actual `package.json`; a catalogue snapshot is not presented as live availability. Updates preserve that reference for future checks. Commit-pinned release installations advance through the catalogue within the same repository and package folder. Explicit tags continue to follow their configured tag. Local folder packages are maintained in their checkout.

Released or installed cards show installed and checked source versions, Git revisions and check time. Green means current, newer than the checked source, or a clearly labelled local development package; orange means an update or a revision difference requiring review. Blue animated bars show checks, queued work and Unity installation; red reports failures. Unity package operations have no download percentage, so the manager reports stages and actual completed package counts. Failed checks clear the target and show unknown availability. Installation requires a verified source. Older versions or Git revisions are never included in Update or Update All.

When Git versions match but commits differ, the manager compares the package folder's Git tree. Identical package contents remain current even if an unrelated package or merge changed the repository commit. Different contents in a newer revision are explained explicitly; divergent history retains a Continue/Cancel warning. Checks do not claim compilation success.

Private GitHub repositories use the same saved Git credentials as Unity's Git installation when public metadata requests cannot access the repository. This path reads a shallow, blob-filtered bare repository under `Library/GeurtsGameForge/git-metadata` and the package manifest; it does not check out package assets. Git must already have access, and credential prompts are disabled during checks. Failures remain visible with Retry guidance.

The production catalogue identifies exact merged Git commits for God and this minimal Diagnostics implementation. It contains no executable code or future brick promises. A suitable available brick must be used before recreating its functionality.

## Settings and removal

Project settings are one JSON file per brick in `ProjectSettings/GeurtsGameForge`. Update and Disable preserve them. Disable stops the brick and suspends its mandatory consumers. Removal first explains the package and settings deletion, requires confirmation, calls Unity, then deletes only the successfully removed brick's file. Cancellation changes neither. Reinstalling receives defaults.

Remove packages depending on God before removing God. Embedded source folders cannot be deleted through God; move them through your source-development workflow. God's own removal uses Unity's normal Remove request while briefly holding assembly reload so it can finish its exact settings deletion. Its operation record stays in `Library/GeurtsGameForge/operations.json` after the manager code is removed. Shared third-party dependencies are retained.

Player defaults are generated during a build from installed bricks' project settings. Player overrides use `Application.persistentDataPath/GeurtsGameForge`. Removing an Editor package cannot erase settings from previously distributed player installations.

## Validation

See [requirement-to-evidence report](Evidence/Requirements.md) for performed checks and remaining limits. Source, implementation and actual test evidence are distinguished there.

`Tools/CreateTestPackages.py --output <fresh-directory>` creates five private tarballs and a test catalogue, containing only these Geurts packages. Use a fresh output directory for each validation run because Unity caches local tarballs by source identity. These version variants are never published.

`Tools/Validation` contains the external validation harness. Copy `GeurtsGodValidation.cs` to an **isolated** project's `Assets/Editor` and `GeurtsGodPlayerProbe.cs` to `Assets/Validation`; create `GeurtsGodValidation.marker` only in that isolated project. Optionally put the absolute fixture directory in `GeurtsGodValidation.fixtures`. The integration test deliberately installs, updates, disables and removes test packages and their settings. It must not run against a game project. Keep the real third-party tools available in the isolated project. To test God's actual removal, first move these two typed probes out of Assets, then copy `SelfRemovalValidation.cs` alone to `Assets/Editor` and execute `SelfRemovalValidation.Run`; it observes removal without needing God's assemblies afterward.

`Tools/RunUnityValidation.ps1` starts Unity validation in a hidden process and prints the process identity and evidence location. Pass the exact Editor executable, isolated project and evidence directory. Edit Mode includes behavioural tests and repeated Play Mode transitions. Integration exercises actual Unity package requests across reload. Build creates and builds only the isolated test scene. Run the resulting player to obtain `runtime-evidence.txt` beside the executable.

## Existing work and scope

The separate unfinished Diagnostics repository was inspected at version 0.1.4. Its singleton manager, broad settings asset and reflective log sink target a larger diagnostics implementation; its manifest had no God dependency. That repository is preserved. This minimal consumer keeps its established package identity while using direct Quantum Console APIs through God instead of copying reflection-based tool detection or unfinished overlay/filter functionality.

The six later bricks are listed as Planned: Settings System; Scene Loading and Bootstrap; Save and Load; Audio; User Interface Foundations; Object Pooling. These catalogue entries do not publish or implement packages. Game Forge Intelligence is separate and untouched.
