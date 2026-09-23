# Build Forge Game Design Document import — 0.7.0

Date: 2026-09-23. Published to the source repositories' `main` branches; not installed into the active Unity project.

## Behavior

Build Forge has a separate **Game design context** section with **Import primary Game Design Document**, current primary status, and **Open primary document**. It accepts Markdown (`.md`). The optional import does not change the four existing technical setup checks or Forge-ready status.

Import preserves the selected document's bytes, copies it into `Docs/GameDesign/` or reuses an existing document there, and records its project-relative path in a dedicated primary section of `Docs/GameDesign/GameDesignManifest.md`. It preserves existing notes, table rows, original encoding, previous documents, and source files. Conflicting destination content is rejected with instructions to rename the new source. Status detects missing/restored files; import validates text, paths, managed section structure and concurrent manifest changes.

The authoritative documentation now routes through the project manifest to that selected document as the primary source of game context. Technical design and implementation guidance remain authoritative in `GeurtsGameForgeDocumentation`. The project pointer is outside the replaceable documentation snapshot and outside the generic updater's managed table.

## Source and versions

- God source: `C:/Users/david/Documents/GitHub/com.geurts.gameforge.god`, baseline `836dc0f29f89fc9bd62c7dcdb5a4bfa1a0e81641`; package/runtime version advanced from 0.6.4 to **0.7.0**. Remote `main` and the peeled **v0.7.0** tag were verified at [fde331648ece956de2e669d46d93dde2b16bf0dc](https://github.com/Geurtsy/com.geurts.gameforge.god/commit/fde331648ece956de2e669d46d93dde2b16bf0dc).
- Authoritative documentation source: `C:/Users/david/Documents/GitHub/GeurtsGameForge_Documentation`, baseline `d65acf772a3dae5634d71f698622033c91f065f9`; package advanced from 0.16.6 to **0.17.0**, GDD technique to **0.11.0**, folder technique to **0.13.0**. Remote `main` was verified at [7db45281f3435bf039dd6724208b9ce64a4e3e76](https://github.com/Geurtsy/GeurtsGameForge_Documentation/commit/7db45281f3435bf039dd6724208b9ce64a4e3e76). Its catalogue identifies God 0.7.0 at the exact published commit above; other package pins remain unchanged.
- Required entry/manifest and applicable techniques were read from the existing `UNITY_TEST_GeurtsGameForge/GeurtsGameForgeDocumentation` copy, version 0.16.3. Integration repository HEAD was `219e2bd0d7fc5930cc1ce806455378ae43564bb2`, with pre-existing changes to that installed snapshot and project settings; those changes were preserved.

## Validation

The isolated `.local/bf/Project` uses Unity **6000.3.24f1** (`4e7b9b5b6244`), Odin Inspector **4.0.2.4**, Quantum Console **2.6.7**, Input System **1.20.0**, URP **17.3.0**, and Test Framework **1.6.0**. God and Documentation companion are linked to their local source repositories. Existing commercial assets have their Store/AssetOrigin metadata; no vendor assets were redistributed.

- Focused Unity Edit Mode suite: **64 passed, 0 failed, 2 skipped**. It includes the importer, Build Forge window/status, and folder/scene-list policy tests. The skipped cases require Windows symbolic-link creation; the host returned privilege error **1314**. This run compiled the new importer and UI without C# compiler errors or warnings.
- Documentation validator: **49 checks passed**, including a final validation after publishing God's exact commit in the catalogue. Final report: `.local/bf/Evidence/GameDesignDocumentation0170-publication.json`.
- Documentation automation: **209 passed, 0 failed**, including primary-pointer preservation across supported encodings, conflicting source Authority metadata, repeated maintenance, rename and removal. These results were captured in the execution tool output.
- Real Unity retained-layout verification passed at **580 × 620** and **780 × 850**. Import, Open, status and result are reachable by scrolling; long names and messages wrap without horizontal overflow. The harness verified fixture documents and scene state were unchanged.
- Both source repositories pass `git diff --check`.

Unity test evidence: `.local/bf/Evidence/GameDesignImport070-final.xml` and `.log`. UI evidence: `.local/bf/Evidence/GameDesignGeometry070.json` and `.log`; harness: `.local/bf/Project/Assets/_Project/Scripts/Editor/BuildForgeGddGeometryValidation.cs`.

The layout check exercised Unity's retained layout, not a desktop screenshot or native file-selection dialog. The geometry log includes Unity licensing/D3D startup notices and two JobTempAlloc shutdown messages. Player validation is not applicable to this Editor-only feature; the runtime change only synchronizes the package version.

The active user's Unity Editor, scenes, package selections, and installed documentation copy were not changed by this task. To use the feature in that project, install published God 0.7.0 and authoritative documentation 0.17.0 through the normal package/documentation workflow.
