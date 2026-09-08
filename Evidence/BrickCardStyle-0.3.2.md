# Brick Manager style restoration fix — God 0.3.2

The reported Documentation card failure was reproduced in Unity 6000.3.22f1 using the real Odin Brick Manager, with the user's existing licensed dependency validation fixture. The test first rendered the installed Documentation card, then removed its dependency style while leaving its title style intact. Before the fix it produced the same `NullReferenceException` in `GUILayoutUtility.DoGetRect`, `BrickManagerWindow.DrawCard:256`, and `DrawDashboard:166` as the reported screenshot.

The window now treats all GUI styles as transient and checks the entire style set before reusing the cache. Missing styles are recreated inside the GUI context. The regression removes each of the six styles in turn and requires the Documentation card to finish rendering its Update button after each loss.

Final validation: **89/89 God Edit Mode tests passed**, including the new restoration regression, dependency-card rendering, Developer Mode scrolling/header behavior, actual update-button confirmation and cancellation, catalogue/update comparisons and existing lifecycle tests. The final Editor log contains no C# compiler warnings or errors. The two callback tests also passed independently; their former 20/30-frame waits could expire before `EditorApplication.delayCall` ran in the full suite, so they now use a bounded five-second deadline without weakening the assertions.

The complete automated UI run uses an isolated local-package project, not the user's active project. No player behavior changed except the reported package version, and no new player build was required for this Editor-only rendering fix.

Source baseline: God `0ebe5aa69e36a4cc97eefefcdf09f073c39fa2e5`. Read the documentation entry, manifest and relevant technical, brick, automation and folder authorities from documentation `3bd69cd0a3949083dd12f60f6d942d2d79308353` before implementation. Package metadata, runtime-reported version, README and changelog advance together from 0.3.1 to 0.3.2.
