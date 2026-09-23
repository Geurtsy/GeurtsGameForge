# God 0.6.4 standalone repository

Validated on 2026-09-23 with Unity **6000.3.24f1** on Windows.

## Extraction and publication

- Original source: `Geurtsy/GeurtsGameForge` commit `3d0a2d2fa38c8de74b436144ec711c3002f85081`, folder `Packages/com.geurts.gameforge.god`.
- Standalone repository: `https://github.com/Geurtsy/com.geurts.gameforge.god`, private like its source repository.
- Release: **0.6.4**, commit `836dc0f29f89fc9bd62c7dcdb5a4bfa1a0e81641`, tag `v0.6.4`.
- The extracted history contains 19 package commits. Its initial root tree `be235279a2bf404a5235861879a3245b4a350bff` exactly matches the original package subtree.
- All 121 original package files and 64 existing asset GUIDs were preserved. Release edits change version metadata, installation documentation and repository links; the only C# package change is the reported version.
- New GitHub `main` and the dereferenced release tag were verified at the release commit. Existing immutable monorepo commits were retained.

## Actual Unity package operations

`Tools/Validation/GodRepositoryMigration.cs` uses explicit project-bound configuration and Unity `Client.AddAndRemove` with no removals. It resumes after assembly reload and verifies both UPM results and registered package information. It never opens or saves a scene.

- Isolated `.local/bf/Project`: God 0.6.4 installed from the standalone local repository root, with Documentation 0.8.1. One assembly reload; scene snapshot unchanged.
- Open `UNITY_TEST_GeurtsGameForge`: God 0.6.4 installed from standalone Git commit `836dc0f29f89fc9bd62c7dcdb5a4bfa1a0e81641`, together with required Documentation 0.8.1 at `6fea33a350f41dfd86b53fad7bf1682d06f4c26c`. One assembly reload; the active SCN_BigBang path, clean state, three root names and on-disk timestamp were unchanged.
- SHA-256 hashes of all six checked scene/settings files were unchanged. The Editor remained open. Temporary live migration scripts and request files were removed after verification.
- Pre-existing Diagnostics package selections, settings and documentation edits were preserved outside this commit. Only the required God and Documentation dependency entries were staged from the generated project manifest and lockfile.

## Validation results and limits

- Independent extraction review and Git whitespace checks passed.
- Documentation 0.16.6: 48 package checks and 202 automation tests passed. Its catalogue pins the exact standalone God release.
- Standalone-source fixture generation produced all five expected private tarballs and its catalogue.
- God Editor suite: **133/134 passed** in each of two full runs. `BuildForgeUntitledSceneTests.EditedUntitledSceneRetainsItsContentsAndDirtyState` failed on an unhandled `InvalidOperationException` in Unity's internal `AssetStoreCache.UpdateImportedAssets` while importing assets. That same test passed **1/1** when run separately. The complete suite is therefore not recorded as fully passing; no unrelated cache workaround was added.
- Local logs and XML results are retained under `.local/god-repository-migration/`. Runtime/player behavior was not changed or retested for this repository move.

Older Brick Manager versions keep catalogue updates within their installed repository and package folder. Other existing projects must explicitly add the standalone URL once through Unity Package Manager; they must not remove God first, which would delete its saved settings.
