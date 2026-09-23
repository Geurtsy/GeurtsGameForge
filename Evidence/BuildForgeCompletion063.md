# Build Forge completion checks — God 0.6.3

The project `.gitignore` contained the approved template with CRLF line endings. Its original SHA-256 was `c8412a38435bccd89f1fefb855da3c24680612c27609341e64dcbaf99c0f88ab`; after newline normalization it matched the approved `7223a9449718942d3a5cad00cf4d4e0dee9c89eb64951541fa4ebfb803acb45b` payload. Documentation companion 0.8.1 compares strict UTF-8 text after CRLF/CR-to-LF normalization for both status and the existing-file install path. It preserves file bytes and timestamps. Other content differences remain incomplete and are preserved.

God 0.6.3 requires companion 0.8.1 and gives every verified setup card a two-point green border on all four sides. Borders share the tick's current verification state and clear immediately when verification becomes stale or busy. Transparent borders reserve the same space on incomplete cards so status changes do not shift the layout.

## Validation

The isolated `.local/bf/Project` uses Unity 6000.3.24f1 (4e7b9b5b6244), Odin Inspector 4.0.2.4, Quantum Console 2.6.7, Input System 1.20.0, Unity UI 2.0.0 and Test Framework 1.6.0. URP 17.3.0 is installed; the fixture uses the built-in render pipeline. God and Documentation companion use local source packages. The selected documentation 0.16.3 snapshot matches all 41 files in the user's installed copy by hash. Source baselines were God `64511b3076ff9d55b9b6b92c3b3b152c10c375ef` and companion `23337e36549e73044a7260af4cca8dd0c349f2fe`.

- Focused `BuildForgeWindowTests`, `BuildForgeStatusTests` and companion `GitIgnoreInstallerTests` passed **39/39**, with no failures, skips, C# compiler errors or warnings.
- Newline tests cover LF, CRLF, CR and mixed endings through the public verification API and installer. Different rules, comments, order, whitespace, terminal newlines, BOM, invalid UTF-8 and UTF-16 remain unaccepted, with original bytes and timestamps preserved.
- Window tests cover all completed cards, mixed completion, immediate invalidation, busy transitions and recovery. Every border side and tick follows the verified state.
- Actual UI Toolkit layout checks passed at **580 × 620** and **780 × 850**. All four resolved border sides are green for completed cards and transparent after invalidation or for incomplete cards. The compact window reaches its first step and footer through scrolling, and card contents remain inside their borders. This validates rendered geometry and styles, not a desktop screenshot.
- Both the companion verification API and God's setup verification accepted the user's actual project `.gitignore` read-only, reporting **The approved .gitignore is installed.** Its bytes and timestamp were unchanged.

Results: `.local/bf/Evidence/BuildForgeBorders063.xml` and `.log`, plus `BuildForgeBorderGeometry063.json` and `.log`. Player builds are unnecessary for this Editor-only change. The user's project package selections, scenes and `.gitignore` are not modified by validation.
