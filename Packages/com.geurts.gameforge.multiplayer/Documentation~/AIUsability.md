# Supported Multiplayer usage

Read the current Commandments entry and manifest, then [Integration](Integration.md). Construction and inspection are passive. Use the existing God settings and inactive templates; do not initialize a native SDK in God or create another persistent host.

`MultiplayerSessionRuntime` owns a configured manager, callbacks, connection and native lease. `MultiplayerProtocolContract` defines a game-independent operation table with lane, payload and direction constraints. `MultiplayerConnection` implements bounded framing, replay handling, reassembly and selective bulk repair. `MultiplayerSteamLobbies` filters application and compatibility identities. Register game resources with `Own` and surface provider withdrawal instead of silently changing transport.

Supply `ForgeBootstrap.RequireOwnershipScene()` to `CreateConnection` or `CreateManager`. God resolves the real retained owner when an Editor Play copy changes its native scene name. Canonical `SCN_BigBang` remains supported; an unrelated loaded scene with another name is rejected. Current 0.3.2 four-assembly unfiltered compilation and eight owning Editor cases passed; the classified 0.3.1 and 0.3.0 validation records retain their original scope.

The source-owned public Editor API supports creating templates, reading defaults, reviewing and saving an unchanged baseline. The package window uses the same APIs and God theme. No automatic project mutation occurs on opening it. Full rendered appearance and real Steam acceptance remain unverified in this AppID-free task.

The 0.3.2 compilation correction binds existing LINQ operations explicitly to Enumerable. This avoids binding unrelated Immutable extension overloads without changing the native guard, dependency graph or warning policy. Four owner assemblies passed fresh unfiltered level-4/warnings-as-errors compilation with no suppressions. Eight owning Editor cases passed within the related 42-case game cohort. Current source-publication evidence is recorded in AIUsabilityValidation.json; native Steam, distribution and complete rendered-game acceptance remain separate.

No new automation operation is advertised. Native startup, overlay, cross-account P2P and distribution require their actual AppID, client and device context. Managed leases and loopback tests do not establish those results.

<!-- GEURTS-RELEASE-CONTEXT:BEGIN -->
```json
{
  "packageId": "com.geurts.gameforge.multiplayer",
  "packageVersion": "0.3.2",
  "dependencies": {
    "com.geurts.gameforge.god": "0.43.0",
    "com.firstgeargames.fishnet": "4.7.2",
    "com.rlabrecque.steamworks.net": "2025.164.1"
  }
}
```
<!-- GEURTS-RELEASE-CONTEXT:END -->
