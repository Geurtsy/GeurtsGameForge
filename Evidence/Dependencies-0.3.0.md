# God 0.3.0 dependency management

**Report version:** 0.3.1. This corrects the dependency-test subtotal; the tested God package remains 0.3.0.

Validated in an isolated project with Unity 6000.3.22f1 on Windows, Odin Inspector 4.0.2.4 and Quantum Console 2.6.7. The Unity process ran hidden in the background; no control of the user's foreground applications was used.

- [All 88 Editor tests passed](Dependencies-0.3.0.xml), including 19 dependency tests and the existing lifecycle, catalogue, update and Developer Mode regression tests.
- Actual Unity assemblies detected both installed commercial tools. The adapter successfully read Unity's local/imported asset metadata APIs. A separate native metadata probe confirmed product IDs 89041 and 211046, with cached versions 4.0.2.4 and 2.6.7 respectively.
- The actual Odin window rendered both dependency cards at the manager's minimum width. The existing catalogue confirmation test keeps the dependency foldout collapsed so its target remains visible in a hidden test Editor. Developer Mode scrolling/pinning still passes independently.
- Purchase-query tests exercise the installed Unity API types, tracked-ID filtering and hidden-purchase filtering. Ownership parsing distinguishes an empty purchase list from malformed data. Downloaded, installed and verified ownership states remain separate; unverified direct import is rejected.
- Project custom entries persist across reloading their settings store. Duplicate/invalid entries and removal of required tools are rejected; untracking preserves other settings. Malformed saved content is reported without overwriting it.
- The final Editor log contains no C# compiler errors or warnings. This Editor-only addition did not change player code beyond God's reported version; a new player build was not run.

The purchased download/import journey was not driven through the user's signed-in Editor. No commercial assets were reimported into the user's project for validation. My Assets uses Unity's public product-selection API. Direct import delegates to Unity's native installer with interactive file selection after ownership and downloaded-cache checks. Unity's internal metadata APIs are verified against the installed 6000.3.22f1 Editor; other versions show an explicit fallback if those APIs are unavailable. Online account entitlement responses and native confirmation/cancellation were not exercised end to end in this update.

God still requires Odin Inspector and Quantum Console to compile; a fresh project must import those prerequisites before installing God. Additional tracked tools can be added once Brick Manager is running.
