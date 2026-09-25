# Scene Loading and Bootstrap 0.1.1 release integration

This repository retains the completed Scene Loading validation tools and historical evidence; the package source is maintained only in [Geurtsy/com.geurts.gameforge.sceneloading](https://github.com/Geurtsy/com.geurts.gameforge.sceneloading). The owning package release is **0.1.1**, paired with **God 0.10.0**. This integration repository has no independently versioned package manifest.

## Release scope

The standalone package preserves the source history and Unity asset identities from integration commit `91015c9820e540b09ad2d3e52229e0631c40803b`. Version 0.1.1 carries the exact validated implementation, apart from package/runtime version metadata and release documentation. The original [0.1.0 integrated validation record](../0.1.0/IntegratedValidation.md) remains historical and is not rewritten to imply a consumer upgrade or a new Unity test run.

God 0.10.0 supplies the optional startup and shared-input contracts used by Scene Loading. Neither God nor this integration repository embeds the Scene Loading implementation. A concrete networking framework remains undecided.

The parent merge deliberately omits `Packages/com.geurts.gameforge.sceneloading`, retaining only validation evidence, tooling and this repository's guidance. `SceneLoadingValidation.Install` now resolves the standalone Scene Loading clone beside the integration repository, matching its existing sibling-God convention. It retains the isolated-project marker and supported `Client.AddAndRemove` workflow.

## Verification and preservation

- The historical package implementation passed 39 Editor Play preservation cases, 138 Editor tests with one Windows symlink-privilege skip, and 24 runtime checks each in the Editor and IL2CPP player. See the linked record for exact environment and coverage limits.
- Git comparisons verify every historical evidence file is byte-for-byte unchanged and all existing main-branch Diagnostics evidence is retained. All 28 JSON and three XML evidence files parse; the consolidated XML confirms 139 total, 138 passed, zero failed and one skipped.
- The standalone source-path change is checked without opening Unity or resolving packages; it introduces no new runtime implementation. No new Unity compilation, Editor, player or package-install result is claimed by this integration note.
- The parent merge does not change the integration project's package manifest, lockfile, scenes, project settings or project-local documentation. The original live Unity checkout and the validated implementation checkout remain untouched.
- The staged diff passes whitespace validation, every local README link resolves, and the index contains no duplicate Scene Loading package source. Eight validation scripts match the validated checkpoint exactly; the installer differs by its single source-path line.

## Published sources

- Scene Loading and Bootstrap 0.1.1: [`d0f8199ee85bdb2650fbec4206d3a289f1099bfb`](https://github.com/Geurtsy/com.geurts.gameforge.sceneloading/commit/d0f8199ee85bdb2650fbec4206d3a289f1099bfb), available on `main` and annotated tag `v0.1.1`.
- God 0.10.0: [`a69af957400183d52afe3f4696740c13fafd2644`](https://github.com/Geurtsy/com.geurts.gameforge.god/commit/a69af957400183d52afe3f4696740c13fafd2644), available on `main` and annotated tag `v0.10.0`.
- Documentation and catalogue 0.20.1: [`fa67a00c3736b7bd2957bd488170e54439f855e8`](https://github.com/Geurtsy/GeurtsGameForge_Documentation/blob/fa67a00c3736b7bd2957bd488170e54439f855e8/GeurtsTechniques/GeurtsBrickCatalogue.json), published on `main` after 55 documentation checks and 220 automation assertions passed with zero failures. Its catalogue pins the exact package commits above.
