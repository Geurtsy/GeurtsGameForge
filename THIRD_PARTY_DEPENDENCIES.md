# Geurts Game Forge: Third-Party Dependencies

**Status:** Draft inventory. Confirm actual package requirements and provider licence terms before public release.

Geurts Game Forge does **not** grant licences to third-party products. Developers must obtain required external software from the original providers, install it themselves, and comply with each provider's terms. No proprietary third-party binaries, packages, SDKs or assets should be committed to this repository unless redistribution is explicitly permitted.

## Candidate dependencies to verify

| Dependency | Intended role | Required or optional | How obtained | Licence review |
| --- | --- | --- | --- | --- |
| Unity Editor and Unity packages | Game engine and project runtime | Verify per supported release | Unity's official distribution and Package Manager | Check current Unity terms and package licences |
| FMOD Studio / Unity integration | Audio integration | Verify whether audio module is enabled | FMOD official distribution | Check current FMOD licensing and redistribution requirements |
| Quantum Console | Developer console | Verify per module | Authorised package provider | Check current asset licence |
| Odin Inspector | Editor tooling | Verify per module | Authorised package provider | Check current asset licence |
| FishNet, FishySteamworks and Steamworks.NET | Client-host networking in the standalone Multiplayer brick | Use the Catalogue-pinned owner's qualified profile | Explicit God/Unity Package Manager workflow | Preserve each upstream licence; see the Multiplayer owner |

**These are candidate integrations, not a verified scan of the repository.** Update this table after checking the actual project manifests, package references and integration code. Clearly distinguish core requirements from optional modules and developer-only tools.

## Release checks

- [ ] Inspect repository files and manifests for every external package and SDK.
- [ ] Identify which dependencies are mandatory, optional, editor-only, or runtime requirements.
- [ ] Link each dependency to its official installation and licensing instructions.
- [ ] Remove unauthorised proprietary binaries, source code, keys and assets from distributable packages.
- [ ] Preserve notices and attribution required for any redistributable third-party components.
- [ ] Verify that each integration and any compiled runtime component can be distributed as intended.
- [ ] Recheck compatibility and terms whenever dependency versions change.

The Geurts Game Forge Licence governs only the rights that David Geurts is authorised to grant. Third-party licences apply separately.
