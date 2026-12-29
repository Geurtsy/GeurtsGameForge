# Geurts Game Forge

**Guide version:** 0.1.2

This repository contains the Forge integration test project, validation tools and historical evidence. The reusable packages are maintained in their own repositories:

The Multiplayer package has moved to [its standalone repository](https://github.com/Geurtsy/com.geurts.gameforge.multiplayer), combining the general FishNet networking and cooperative features. Use the authoritative Catalogue for its exact released version and Git install target; published historical monorepo pins remain in Git history.

- [God 0.14.0](https://github.com/Geurtsy/com.geurts.gameforge.god) — Build Forge setup, Markdown Game Design Document import, Game Forge God dashboard, lifecycle, settings, shared startup/input contracts and the shared Editor theme.
- [Scene Loading and Bootstrap 0.1.4](https://github.com/Geurtsy/com.geurts.gameforge.sceneloading) — bootstrap-first Editor Play, persistent bootstrap, scene groups, scene-filtered authoring pickers, transitions, loading screens, readiness, recovery and framework-independent multiplayer contracts; requires God 0.14.0 or newer.
- [Commandments Companion 0.9.1](https://github.com/Geurtsy/com.geurts.gameforge.commandments) — optional Unity Editor documentation integration, independently installable without God.
- [Diagnostics](https://github.com/Geurtsy/com.geurts.gameforge.diagnostics) — optional diagnostics implementation, requiring God 0.9.0 or newer.
- [User Interface Foundations 0.1.2](https://github.com/Geurtsy/com.geurts.gameforge.userinterface): active preview; native input and visual validation remain pending.
- [Authoritative Commandments and release catalogue](https://github.com/Geurtsy/GeurtsGameForge_Commandments).

## Install God first

Import your licensed **Odin Inspector** and **Quantum Console**, including the console's required Unity dependencies. In **Window → Package Manager → + → Install package from Git URL**, install the standalone God package:

```text
https://github.com/Geurtsy/com.geurts.gameforge.god.git#main
```

Open **Tools → Geurts Game Forge → Game Forge God**. God runs without Documentation; install the optional companion from its catalogue card when you need the guidance and setup tools. The companion package controls are separate from **Update Geurts Game Forge Documentation**, which updates project-local guidance only after the companion's existing confirmation. Package **Update All** does not silently replace that guidance.

Use **Build Forge** for the five-step setup checklist, including primary Game Design Document import. The dashboard retains the setup readiness checks, optional documentation controls and idle/working furnace animation. Install Diagnostics from the catalogue when needed. These packages require separately licensed tools; the Git repositories do not distribute those commercial assets.

The `#main` URL follows the standalone repository's main branch during update checks. Catalogue-managed releases use the exact immutable source in the authoritative catalogue.

Install Scene Loading and Bootstrap from its catalogue card after God 0.14.0 or newer. The package source lives only in its standalone repository; this integration repository retains its [validation evidence and release record](Evidence/SceneLoading/0.1.1/Release.md). A catalogue release does not upgrade an existing Unity project by itself. The integration project's committed package pins and the live Editor remain unchanged by this release.

Version 0.1.2 adds browse buttons filtered to `.unity` scenes for bootstrap, destination scene lists, main scenes and presentation overrides. Existing saved paths remain compatible. See the package's [focused authoring validation](https://github.com/Geurtsy/com.geurts.gameforge.sceneloading/blob/v0.1.2/Documentation~/ScenePickerValidation.md).

Version 0.1.4 widens the settings label column, including nested scene overrides, so full field names stay readable. It retains the larger resizable window introduced in 0.1.3 and the existing scene pickers and saved settings.

## Existing God installations

God was extracted from `Packages/com.geurts.gameforge.god` into the root of `Geurtsy/com.geurts.gameforge.god`, preserving its package history. All new God changes belong there. The package identity remains `com.geurts.gameforge.god`; assembly identities and asset GUIDs are unchanged.

Existing projects must add the new God URL once through Package Manager to replace the old source. Keep God installed while switching: removing it deletes its saved settings. Older Brick Manager versions intentionally keep updates within the installed repository and package folder, so refreshing the catalogue alone does not move an old installation. Historical commit-pinned URLs remain available in this repository's history; its `main` branch no longer hosts the package.

For local God development, clone the standalone repository and use **Install package from disk** with its root `package.json`. Unity still exposes its assets under `Packages/com.geurts.gameforge.god/` regardless of repository layout.

See the standalone [Getting Started guide](https://github.com/Geurtsy/com.geurts.gameforge.god/blob/main/Documentation~/GettingStarted.md) and [changelog](https://github.com/Geurtsy/com.geurts.gameforge.god/blob/main/CHANGELOG.md).

## Mandatory Editor theme

All existing and future Forge-owned Editor windows, setup pages, settings, custom inspectors and embedded panels use the dark sci-fi theme with green accents. Warnings remain yellow, errors and destructive emphasis remain red, and Developer Mode retains its warning and red outline. Runtime and player-facing game UI are outside this Editor standard.

The authoritative [Editor UI Theme Technique](https://github.com/Geurtsy/GeurtsGameForge_Commandments/blob/main/GeurtsTechniques/GeurtsEditorUIThemeTechnique.md) is mandatory from a new brick's first Editor screen. God-dependent bricks reuse `ForgeEditorTheme` and its stylesheet; the independent companion uses a generated, parity-checked copy. See the coordinated [theme validation record](Evidence/GlobalEditorTheme090.md).

## Integration and validation

`UNITY_TEST_GeurtsGameForge` remains the existing Unity **6000.3.24f1** integration project. Preserve its scenes, project settings, licensed third-party assets and project-local documentation when changing package sources. Do not run destructive install/removal fixtures in an active game project.

`Tools/RunUnityValidation.ps1` runs an explicitly selected isolated Unity project. `Tools/Validation` contains the validation observers. The standalone package carries its own Editor test suite.

For Scene Loading source validation, place standalone `com.geurts.gameforge.god` and `com.geurts.gameforge.sceneloading` clones beside this repository. `SceneLoadingValidation.Install` uses those sibling sources through Unity Package Manager and requires `SceneLoadingValidation.marker` in the isolated project. Never run these fixtures in the live project.

`Tools/CreateTestPackages.py --output <fresh-directory> --god-source <standalone-god-root> --diagnostics-source <standalone-diagnostics-root>` creates private historical integration fixtures. These test versions and archives are not public releases. `GitInstallValidation` instead checks the pinned standalone God 0.6.4, Documentation 0.8.1 and Diagnostics 0.4.2 releases in a marked isolated project.

The [Evidence](Evidence) directory retains historical validation records, including the original [Build Forge](Evidence/BuildForge.md), [untitled-scene preservation](Evidence/BuildForgeUntitledScene.md) and [Diagnostics](Evidence/Diagnostics.md) checks. Those records describe their stated versions and paths at the time; they are not rewritten by the repository move.

God 0.7.0 adds a [primary Game Design Document import](Evidence/BuildForgeGameDesign070.md) in Build Forge. Documentation 0.17.0 routes game context to the selected project document while retaining technical design authority in GeurtsGameForgeDocumentation.

God 0.7.1 makes [Game Design Context the fifth Build Forge step](Evidence/BuildForgeGameDesignStep071.md), requiring a valid primary document for setup completion and Brick Manager's Forge ready state. Documentation 0.17.1 publishes the matching release and guidance.

For standalone brick releases on HEATEXHAUST, use the [standalone fixture lifecycle](Tools/StandaloneValidation.md) to create validation projects and retire them after the owner release and catalogue publication.

## Existing work and scope

User Interface Foundations is an active brick maintained in its [standalone repository](https://github.com/Geurtsy/com.geurts.gameforge.userinterface). Its 0.1.2 release is a preview, with native input and visual validation still pending.

Settings System, Save and Load, Audio, and Object Pooling remain planned bricks in the authoritative catalogue. Scene Loading and Bootstrap is maintained in its standalone repository. Game Forge Intelligence is maintained separately.

## Commandments migration

Read the [coordinated rename map and manual installation instructions](https://github.com/Geurtsy/GeurtsGameForge_Commandments/blob/main/Migrations/v0.40.0.md). Current content belongs in `GeurtsGameForgeCommandments/`. The Companion retains UPM identity `com.geurts.gameforge.documentation`, existing assembly identities and asset GUIDs. Old source URLs redirect. Review and reinstall user-owned Codex guides explicitly; do not modify the live Unity project or its `Docs/GameDesign/` during source release work. Historical evidence and fixtures record their original tested names and versions.

## Guide change log

- **0.1.2:** Add local retirement for new standalone brick validation fixtures after verified main and catalogue publication.

- **0.1.1:** Move Multiplayer authoring into its standalone repository, combine cooperative features into the same FishNet brick, and remove the active monorepo source. Historical commits and release pins remain available.
