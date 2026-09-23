# Brick Manager furnace header — God 0.6.2

The Brick Manager's "Your forge, in one place." tagline is replaced with a centered, front-facing furnace illustration. The existing Odin dashboard draws the packaged texture in a 144-point square, preserving its aspect ratio and alpha. The artwork is loaded once when the window opens and is stored under `Packages/com.geurts.gameforge.god/Editor/Art/ForgeFurnace.png`, outside player content.

## Artwork

Generated with the built-in imagegen tool on 2026-09-23, using the user's attached furnace as a visual reference. The selected PNG is 1254 × 1254 with an alpha channel and transparent corners. The illustration was inspected for its front-facing composition, centered silhouette, military field-equipment styling and orange furnace vents.

Final generation prompt:

> Use case: stylized-concept. Asset type: small header illustration for the Geurts Game Forge Brick Manager editor window. Create one simple furnace, facing directly forward, perfectly centered and symmetrically framed. The attached image is a subject/style reference only: retain the recognizable compact freestanding stove/furnace form, chimney, front fire door, and warm orange furnace glow, but use a straight-on front elevation instead of its angled camera. Military field-equipment aesthetic: sturdy simple silhouette, muted olive-drab painted cast iron and dark gunmetal, restrained rivets, squared reinforced door surround, stout feet, a short straight central chimney, light edge wear. Three or four vertical orange glowing vents in the front door. Tasteful stylized 3D game-prop render, clear at small UI size. Entire object visible with balanced padding, no dramatic perspective or tilt. Square image. Genuinely transparent background with alpha, no backdrop, floor, vignette, frame, words, numbers, logos, insignia, weapons or additional props. Furnace fills about 85 percent of image height. Soft neutral lighting makes the olive and metal edges readable in both dark and light editor themes.

## Validation baseline

The isolated `.local/bf/Project` uses Unity 6000.3.24f1 (4e7b9b5b6244), Odin Inspector 4.0.2.4, Quantum Console 2.6.7, Input System 1.20.0, Unity UI 2.0.0 and Test Framework 1.6.0. URP 17.3.0 is installed; the fixture uses the built-in render pipeline. God and Documentation companion use their local source packages. The active project-local documentation is version 0.16.0 with pre-existing local edits, so no exact documentation commit is claimed. Package source baseline: `17ac8d40d9d7854983a279a9bfd659cc28300c10`.

The open Unity project and its package selections are outside this visual change. Player builds are not needed for the Editor-only artwork and drawing change.

## Results

- Unity imported the texture at 512 × 512 with alpha, bilinear filtering, clamp wrapping, no mipmaps, no compression and CPU readability disabled. Unity generated the texture and folder metadata through its asset pipeline.
- Actual Brick Manager geometry checks passed at **560 × 440** and **900 × 850**. The image remains 144 × 144 points, centered within half a point of the content center, with no aspect-ratio error or overlap with the setup card. The smaller window reaches the setup controls through real scroll events. Closing and reopening the manager reloads the artwork correctly.
- GPU texture readback confirmed transparent corners and visible furnace pixels. The generated source artwork was inspected directly; the window check validates geometry, not a desktop screenshot.
- The focused `BuildForgeStatusTests` and `UpdateStatusTests` suites passed **45/45**, with no failures or skips and no C# compiler errors or warnings. This includes Brick Manager navigation and the scrolling update-button interaction. Results are in `.local/bf/Evidence/BrickManagerFurnace062.xml` and its log.

Layout results and logs are in the ignored `.local/bf/Evidence/BrickManagerFurnaceGeometry062.json` and `.log` files.

## Publication follow-up

God 0.6.2 also refreshes the catalogue from individual availability/update buttons and includes checked dependency upgrades when installed providers are below a release's minimum version. Unverified, local and embedded sources remain explicit compatibility decisions; the existing confirmation names the complete ordered operation group.

The full God Editor suite passed **133/133**, with no failures or skips and no C# compiler errors or warnings. This includes twelve new dependency cases and the existing restored-window style check, updated for the removed tagline style. Evidence is in `.local/bf/Evidence/God062ReleaseFinal.xml` and its log. This rerun used the current selected documentation 0.16.3 snapshot, copied to the isolated fixture with all 41 files matching by hash, and the same Unity/dependency baseline above.

The full-suite log contains pre-existing Quantum Console `LogToConsoleAsync` null-reference callbacks through `DeveloperConsoleBridge.CaptureFallback` during batch test logging. The same stack and count also appear in the prior passing God 0.6.1 full-suite log; this release does not change that logging integration.
