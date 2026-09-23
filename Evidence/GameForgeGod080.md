# Game Forge God installation and documentation controls — 0.8.0

God 0.8.0 installs without the Documentation companion or a project-local documentation snapshot. Its package and Editor/test assemblies no longer reference the companion. The optional public companion integration is resolved at runtime; older companions retain setup support and show an actionable upgrade message for the new content controls.

The renamed **Tools → Geurts Game Forge → Game Forge God** dashboard installs and updates the companion through its package card. Separate content controls show the guidance versions and status, check the documentation source, and delegate installation/replacement to the existing companion confirmation and updater. Content replacement does not run as part of package Update All. The same four managed targets and cancel-default confirmation remain authoritative.

Companion 0.9.0 exposes `DocumentationIntegration` without a God dependency. Operation guards cover both dashboards, package retries, pending confirmed updates and required-tool imports. Actual activity is separate from Play Mode and missing-prerequisite restrictions.

## Artwork

The existing furnace was used as an imagegen reference to add a continuous warm cream silhouette outline while retaining its chimney, olive housing, glowing vents, hinges, latch, feet and front view. The generated outline source is included in God's Editor art folder.

`ForgeFurnaceWorking.gif` is a transparent, infinitely looping, 24-frame, two-second GIF. `ForgeFurnaceWorking.png` is the matching 1536 × 1024 atlas; Unity selects its frames at 12 fps while work is active and returns immediately to the 256 × 256 `ForgeFurnaceIdle.png` when idle. This uses Unity textures without introducing a GIF-decoder dependency. `Tools~/ExportForgeAnimation.ps1` reproduces the smoke/bounce composition and validates the GIF frame delays, loop and transparency metadata.

Unity's TextureImporter configured the new PNGs with uncompressed alpha, no mipmaps or NPOT resizing, bilinear filtering, clamp wrapping and maximum size 2048. Unity generated their metadata and verified the atlas dimensions after import.

## Validation

Validation used the isolated `.local/bf/Project`, Unity **6000.3.24f1**, licensed Odin Inspector **4.0.2.4**, Quantum Console **2.6.7**, Input System **1.20.0**, Unity UI **2.0.0**, Test Framework **1.6.0** and installed URP **17.3.0**. The Editor-only changes do not require a player build; no new player compatibility claim is made.

- Combined God and companion Editor suite: **319 passed, 0 failed, 2 skipped** (321 total). God: 193 passed; companion: 126 passed. Both skipped cases require Windows symbolic-link privileges unavailable to this process. No C# compiler errors or warnings.
- Actual God-only smoke: removed the companion with Unity `Client.Remove`, temporarily moved the fixture's documentation snapshot outside its project, and started Unity again. God compiled and both Game Forge God and Build Forge opened and closed successfully with neither dependency present.
- God-only focused suite: **7 passed, 0 failed, 0 skipped**, including real dashboard idle/animated/stopped textures, timing, cleanup, optional APIs and catalogue behavior.
- Final real Documentation-card interaction test: **1 passed**. Content Update stayed enabled while package Update was unavailable for current/local sources; a real button click invoked the companion once after the GUI event, without a package operation. Removing the optional API disabled content actions and showed the installation explanation. This test was added after the full suite and then run separately, with no production-code changes.
- Restored the companion using `Client.Add` and restored the fixture snapshot before the final combined suite.
- Authoritative documentation 0.18.0: **52 validation checks and 212 isolated automation assertions passed**. Brick Contract is 1.3.0; Companion Technique is 2.1.0; contract schema and route payloads are unchanged.

Raw logs/results are retained under `.local/bf/Evidence/` as `God080AndDocumentation090-final.*`, `God080AloneSmoke.*`, `God080AloneTests.*`, `God080DocumentationCard.*`, and the import/remove/restore logs. `Tools/Validation/GodFirstInstallValidation.cs` contains the fixture-restricted package operations and smoke checks.

The combined log retains eight existing Quantum Console `LogToConsoleAsync` null-reference callbacks through `DeveloperConsoleBridge.CaptureFallback` during batch test logging. The same stack and count occur in the historical `God062ReleaseFinal.log`; this change does not modify that runtime integration. These are separate from the passing test results and zero compiler warnings.

## Scope and release coordination

Implementation guidance was read from the user's exact active project documentation 0.17.0 copy, which already had local modifications. The standalone package baselines were God `9569fba55886e6de51c408b2ba90df5ba6610d9c`, companion `6fea33a350f41dfd86b53fad7bf1682d06f4c26c` and authoritative documentation `da90c0fc166741b8f48c6b0115bb98d1fdefe132`.

The open `UNITY_TEST_GeurtsGameForge` project, its scenes, package selections, fetched documentation and pre-existing uncommitted work were not changed. New source versions remain unreleased and are committed on `codex/game-forge-god-installation` for the coordinated theme task to build on and publish. The documentation catalogue does not invent release pins for these unpublished changes.

Validated source commits: God `71b1e8cfa1e56f620d2417eba999e142ac8b23ec`, companion `a16823931c8f590e80a10b803e3c65b78c1640f4`, documentation `ef1098d3ad227e69357bb112d0deec638e33a83a`.
