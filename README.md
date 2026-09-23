# Geurts Game Forge

This repository contains the Forge integration test project, validation tools and historical evidence. The reusable packages are maintained in their own repositories:

- [God](https://github.com/Geurtsy/com.geurts.gameforge.god) — Build Forge setup, Markdown Game Design Document import, Game Forge God dashboard, lifecycle, settings and shared contracts. **0.8.0 is in local development**; the previous published release is 0.7.1.
- [Documentation companion](https://github.com/Geurtsy/com.geurts.gameforge.documentation) — Unity Editor documentation integration.
- [Diagnostics](https://github.com/Geurtsy/com.geurts.gameforge.diagnostics) — optional diagnostics implementation.
- [Authoritative documentation and release catalogue](https://github.com/Geurtsy/GeurtsGameForge_Documentation).

## God repository move

God was extracted from `Packages/com.geurts.gameforge.god` into the root of `Geurtsy/com.geurts.gameforge.god`, preserving its package history. All new God changes belong there. The package identity remains `com.geurts.gameforge.god`; assembly identities and asset GUIDs are unchanged.

God **0.8.0** removes the Documentation prerequisite. After importing licensed Odin Inspector and Quantum Console, install the local God checkout with **Window → Package Manager → + → Install package from disk**, selecting the standalone repository's `package.json`. Open **Tools → Geurts Game Forge → Game Forge God**, then install Documentation from its catalogue card. Companion **0.9.0** enables separate content checks and updates directly in God; the package update controls remain separate.

These versions are not yet published. For the previous **0.7.1** release, the legacy Git installation still requires this order:

```text
https://github.com/Geurtsy/com.geurts.gameforge.documentation.git
https://github.com/Geurtsy/com.geurts.gameforge.god.git#v0.7.1
```

God 0.7.1 requires Documentation companion **0.8.1 or newer**. Git must be authenticated for repositories that require it. The tag selects this release; use `#main` to follow the new repository's main branch during update checks. For catalogue-managed updates, use the exact immutable source listed in the authoritative catalogue.

Existing projects must add the new God URL once through Package Manager to replace the old source. Keep God installed while switching: removing it deletes its saved settings. Older Brick Manager versions intentionally keep updates within the installed repository and package folder, so refreshing the catalogue alone does not move an old installation. Historical commit-pinned URLs remain available in this repository's history; its `main` branch no longer hosts the package.

For local God development, clone the standalone repository and use **Install package from disk** with its root `package.json`. Unity still exposes its assets under `Packages/com.geurts.gameforge.god/` regardless of repository layout.

See the standalone [Getting Started guide](https://github.com/Geurtsy/com.geurts.gameforge.god/blob/main/Documentation~/GettingStarted.md) and [changelog](https://github.com/Geurtsy/com.geurts.gameforge.god/blob/main/CHANGELOG.md).

## Integration and validation

`UNITY_TEST_GeurtsGameForge` remains the existing Unity **6000.3.24f1** integration project. Preserve its scenes, project settings, licensed third-party assets and project-local documentation when changing package sources. Do not run destructive install/removal fixtures in an active game project.

`Tools/RunUnityValidation.ps1` runs an explicitly selected isolated Unity project. `Tools/Validation` contains the validation observers. The standalone package carries its own Editor test suite.

`Tools/CreateTestPackages.py --output <fresh-directory> --god-source <standalone-god-root> --diagnostics-source <standalone-diagnostics-root>` creates private historical integration fixtures. These test versions and archives are not public releases. `GitInstallValidation` instead checks the pinned standalone God 0.6.4, Documentation 0.8.1 and Diagnostics 0.4.2 releases in a marked isolated project.

The [Evidence](Evidence) directory retains historical validation records, including the original [Build Forge](Evidence/BuildForge.md), [untitled-scene preservation](Evidence/BuildForgeUntitledScene.md) and [Diagnostics](Evidence/Diagnostics.md) checks. Those records describe their stated versions and paths at the time; they are not rewritten by the repository move.

God 0.7.0 adds a [primary Game Design Document import](Evidence/BuildForgeGameDesign070.md) in Build Forge. Documentation 0.17.0 routes game context to the selected project document while retaining technical design authority in GeurtsGameForgeDocumentation.

God 0.7.1 makes [Game Design Context the fifth Build Forge step](Evidence/BuildForgeGameDesignStep071.md), requiring a valid primary document for setup completion and Brick Manager's Forge ready state. Documentation 0.17.1 publishes the matching release and guidance.

## Existing work and scope

Settings System, Scene Loading and Bootstrap, Save and Load, Audio, User Interface Foundations, and Object Pooling remain planned bricks in the authoritative catalogue. Game Forge Intelligence is maintained separately.
