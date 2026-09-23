# Game Design Context as Build Forge step 5 — 0.7.1

Date: 2026-09-23. Published to the source repositories' main branches; not installed into the active Unity project.

## Behavior

Game Design Context is now the fifth numbered Build Forge step, after bootstrap scenes. Its card includes the Markdown import action, primary-document status, and Open primary document. It uses the same read-only tick and green completion border as the preceding four steps. Run step advances to the import action when game context is the next incomplete step.

All five steps must be verified for setup completion and Brick Manager's Forge ready state. Both windows share the same primary-document verification. Import remains available after completion so the user can change the primary selection. Opening the window does not create or alter design documents or scenes.

The existing two-second metadata watcher now includes the exact design manifest, selected document and its bounded parent chain. It detects missing/restored documents, invalid/repaired text, primary-selection changes and hidden/unhidden files or parents. It retains only a structurally valid, safe relative selection when filesystem validation fails, and stops metadata checks below detected links. No design-directory scan runs on repaint.

The selected Game Design Document remains the primary source of game context, reached through the project manifest. Technical design and implementation guidance remain authoritative in GeurtsGameForgeDocumentation. This release preserves the existing Markdown import, document preservation and primary-routing contracts.

## Source and versions

- God source baseline: `fde331648ece956de2e669d46d93dde2b16bf0dc`; package and runtime advance from 0.7.0 to **0.7.1**.
- Authoritative documentation baseline: `7db45281f3435bf039dd6724208b9ce64a4e3e76`; package advances from 0.17.0 to **0.17.1**. The catalogue identifies the exact released God revision. Generic technique and schema versions remain unchanged; obsolete optional-checklist wording is removed from the folder technique.
- The required entry, manifest and selected techniques were read from the existing active project's documentation **0.17.0** copy. Source implementation lives in the standalone God repository; generic guidance lives in its own authoritative documentation repository.

Remote God `main` and the peeled **v0.7.1** tag were verified at [9569fba55886e6de51c408b2ba90df5ba6610d9c](https://github.com/Geurtsy/com.geurts.gameforge.god/commit/9569fba55886e6de51c408b2ba90df5ba6610d9c). Remote documentation `main` was verified at [da90c0fc166741b8f48c6b0115bb98d1fdefe132](https://github.com/Geurtsy/GeurtsGameForge_Documentation/commit/da90c0fc166741b8f48c6b0115bb98d1fdefe132), with documentation version 0.17.1 and the exact God 0.7.1 source above.

## Validation

The isolated `.local/bf/Project` uses Unity **6000.3.24f1**, Odin Inspector **4.0.2.4**, Quantum Console **2.6.7**, Input System **1.20.0**, URP **17.3.0**, and Test Framework **1.6.0**. God and Documentation companion use their local source repositories. Licensed third-party assets remain local validation dependencies.

- Final focused Unity Edit Mode suite: **72 passed, 0 failed, 2 skipped**. Coverage includes importer preservation and rejection rules, five-step completion, shared polling, missing/restored and invalid/repaired documents and manifests, selection changes, hidden-file first-open recovery, hidden-parent selection and recovery, unsafe-reference rejection, UI completion styling and preservation of project content when opening the window. The two skipped importer tests require Windows symbolic-link creation; this host returns privilege error 1314. Final evidence: `.local/bf/Evidence/GameDesignStep071-final.xml` and `.log`. No C# compiler errors or warnings were found in that run.
- Documentation validator: **49 checks passed, 0 failures**, after updating the catalogue to God's verified release revision. Evidence: `.local/bf/Evidence/GameDesignDocumentation0171-publication.json`. The full documentation automation suite was not rerun: tool edits only synchronize version literals, and no documentation-tool behavior changed.
- Real Unity retained-layout checks passed at **580 × 620** and **780 × 850**: five numbered cards in order; GDD import and open controls within step 5; shared 4-of-5 incomplete and 5-of-5 complete states; wrapped long paths/messages; scroll reachability; no horizontal overflow. Fixture document bytes and scene state were preserved.
- The layout evidence is `.local/bf/Evidence/GameDesignGeometry071.json` and `.log`; the isolated harness is `Assets/_Project/Scripts/Editor/BuildForgeGddGeometryValidation.cs`.
- The layout check exercised Unity's retained layout, not a desktop screenshot or the native file-selection dialog. Player validation is not applicable to this Editor-only feature; the runtime change only synchronizes the package version.
- Both source repositories passed whitespace validation and were synchronized to the verified remote main heads after publication.

The user's open Unity project, scene state, installed package selections, documentation snapshot and pre-existing repository changes were preserved. The updated source release must be installed through the normal Unity package/documentation workflow to appear in that active project.
