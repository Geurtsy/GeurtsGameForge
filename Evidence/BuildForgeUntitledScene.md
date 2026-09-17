# Build Forge 0.4.1: untitled scene preservation

Validated on 2026-09-17 with Unity **6000.3.24f1**, God **0.4.1**, Odin Inspector **4.0.2.4**, Quantum Console **2.6.7**, Input System **1.20.0**, URP **17.3.0**, Unity UI **2.0.0** and Unity Test Framework **1.6.0**. Guidance was read from documentation **0.14.1**, commit `894d64bf29d14397ab38a634161820ee4c390f25`.

The full suite passed: [101 passed, 0 failed, 0 skipped](BuildForgeUntitledScene.xml), with no C# compiler errors or warnings. Tests ran in the marked, isolated Build Forge fixture; the user's open Editor and project assets were not used for test mutations.

Three added integration cases run the real Build Forge action from a fresh 2D untitled scene, an edited 2D untitled scene and a fresh 3D untitled scene. Each creates both required scenes and then repeats setup. They verify:

- The original scene stays loaded, active and without a saved path.
- Its dirty state, object identities, serialized root contents, positions and selection remain intact.
- Both required scene assets are created; rerunning leaves their bytes unchanged.
- BigBang receives exactly one bootstrap, Quantum Console and console bridge.
- Development camera projection and lighting follow the project's 2D or 3D Editor mode.
- The global scene list and existing Build Profile overrides retain the required enabled indices.

The complete suite also repeats Play Mode without domain reload. The new scene templates were serialized by Unity's own `NewScene`/`SaveScene` APIs in an isolated project; they contain only built-in Unity objects and references. God copies them with `AssetDatabase.CopyAsset` and opens the resulting assets with `EditorSceneManager.OpenScene`, avoiding the untitled-scene restriction on `NewScene(Additive)`.

Unity's URP camera inspector can add camera data when an uninspected camera is selected. The tests use a stable asset or ordinary object selection to isolate setup mutations from that separate Inspector behavior; they do not clear or falsify scene dirtiness.

Reproduce by preparing the isolated fixture described in [Build Forge validation](BuildForge.md), then running `Tools/RunUnityValidation.ps1` in EditMode. The three added tests require the fixture marker and existing setup assets, temporarily relocate those fixture scenes, and restore them after testing.

This patch changes Editor setup and packaged templates. Runtime implementation is unchanged apart from its reported package version; players were not rebuilt for this patch. The earlier development and release player evidence remains scoped to God 0.4.0.
