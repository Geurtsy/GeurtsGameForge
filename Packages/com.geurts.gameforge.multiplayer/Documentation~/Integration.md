# Multiplayer integration candidate 0.3.2

This unpublished package includes its required Steam implementation and a local Tugboat mode. Local testing needs neither a Steam client nor an AppID. The catalogue remains planned/unavailable until release acceptance is complete.

## Configuration and ownership

God is the only mandatory Geurts brick. `MultiplayerBrick` provides `IGameForgeMultiplayerService`; its `Configuration` returns a copy of `MultiplayerSettings` captured at module start. Defaults belong to `ProjectSettings/GeurtsGameForge/com.geurts.gameforge.multiplayer.json` and God's existing build export. No Steam SDK types are added to God.

Open **Tools > Geurts Game Forge > Multiplayer**. Create inactive templates under a Resources folder, review their Resources key and save this module's defaults. The window uses God's theme and Odin authoring. Opening it starts no connection or native session. Drafts remain in the current Editor session. Saves reject a stale baseline and preserve unrelated owners' settings.

Public API paths match setup:

- `MultiplayerTemplateBuilder.CreateAt(assetPath)` creates only missing configuration, prefab collection and local/Steam prefabs through Unity APIs.
- `MultiplayerPreparation.Load()`, `ReadJson()` and `Save(draft, expectedJson)` read/save this owner's defaults.
- `MultiplayerNetworkConfiguration.CreateManager(ownershipScene, settings)` activates the selected inactive template in retained `SCN_BigBang`. Automatic FishNet persistence is disabled before Awake.
- `MultiplayerConnection` exposes `StartServer`, `StartHost`, `StartClient`, `Send`, `Disconnect`, events and idempotent `Dispose`.

Obtain the retained owner with `ForgeBootstrap.RequireOwnershipScene()` instead of looking up a scene name. Scene Loading can preserve dirty Editor scenes in a temporary Play copy whose native scene name differs from its logical authored path. Manager creation retains the existing canonical `SCN_BigBang` contract and accepts another native name only for the exact loaded owner resolved by God. A scene merely named `Scene-0` is insufficient. No Scene Loading package dependency or alternate loader is introduced.

`steamNetworking=false` selects loopback Tugboat. Native mode requires a nonzero matching `steamAppId`, logged-in Steam client and deliberately selected launch context. Failed Steam startup reports failure; it never silently changes transport. Templates contain references; launch mode, AppID and port belong to God-managed settings. Restart the module/session to apply changed defaults.

## Wire contract

`MultiplayerSessionRuntime(configuration, settings, maximumPlayers)` is the reusable entry point. Capture defaults once, call `Begin`, optionally `CreateLobbyDirectory(gameId, compatibility)`, then `CreateConnection(ownershipScene, sessionId, protocol)`. Own game adapters with `Own`, call `Tick` during pending operations, and dispose on leave/module disable. The runtime closes adapters, connections, callbacks and manager before its native lease. Capacity is configurable from 2–64; Dreadvault deliberately retains its own six-player policy.

Define an immutable `MultiplayerProtocolContract` containing `MultiplayerMessageContract(operation, lane, maximumBytes, direction)`. The transport rejects unknown operations, wrong lanes, oversized logical messages and invalid client-intent/host-state direction before reassembly. Local game dispatch can call the same `Validate` method. Admission, gameplay permissions, content serialization, save identity and host-loss policy remain game-owned. Raw `MultiplayerConnection` remains available for explicit protocol extensions.

Steam mode borrows an existing matching God native lease when the Steam brick owns it. With no native owner, Multiplayer reserves first and initializes its own driver. Steam can subsequently borrow that context. The modules require no peer dependency. One frame token drives one native pump. Owner withdrawal closes registered transports and lobby callbacks before shutdown; borrowers never shut down the owner. Mismatched application/account or legacy unregistered native ownership fails visibly. Restart in a fresh process after a native attempt. This path is implemented but real native cooperation remains unverified until actual AppID/client/device testing.

GGF2 uses a 24-byte little-endian header: magic, version 1, lane, operation, session namespace, lane-specific sequence, logical length and fragment index/count. Logical payloads are bounded to 65,535 bytes; fragments carry at most 960 bytes. Session, exact framing, channel and budgets are checked before dispatch. A custom FishNet serializer validates broadcast length and exposes a borrowed receive view; sends use pooled storage.

CONTROL uses reliable delivery. REALTIME uses unreliable replaceable state; incomplete frames have bounded storage, and older completed state cannot replace a newer value for that operation. BULK uses unreliable fragments plus selective acknowledgements/repair, isolating world transfers from reliable control. Each lane has independent sequence/replay/reassembly state. The application owns operation permissions and gameplay authority.

Bulk work has a 32-message/256 KiB retained queue, 64 KiB/s token budget, at most 16 fragments per tick, bounded burst, rotating message service and ten-second acknowledgement deadline. Receiver memory is bounded per peer/lane. Departing peers release outgoing budgets immediately. Ordinary realtime loss retires incomplete replaceable work. Measure latency and bandwidth separately; these mechanisms alone establish no net performance gain.

## Native Steam lifetime

`MultiplayerSteamSession` borrows a matching registered native context, or reserves first and initializes a module-owned driver. It validates AppID and identity, rejects an unregistered legacy native owner/`SteamManager`, and uses the Steam brick's same process attempt marker only when initializing. Use a fresh process after a native attempt; the marker survives managed reload. Imports never initialize Steam.

Register dependent lobby/connection owners with `Own`. Dependents close in reverse order before native shutdown. Explicit stop, application exit, Editor Play exit and assembly reload release owned resources. Failed initialization never shuts down an unacquired session. A failing dependent cannot prevent remaining cleanup.

`MultiplayerSteamLobbies` supplies exact game/content discovery filters, create/join/leave, bounded requests, membership checks and invitation events. Pump its `Tick` while awaiting requests and pump the native owner once per frame. Transport identity and lobby membership are admission evidence, never permission for arbitrary commands.

Shared ownership requires God 0.43.0 and optional Steam 0.4.0. Older Steam providers without a registered native context remain blocked. Managed stop-order and shared-pump tests need no AppID; real native cooperation still requires separate acceptance. Achievements, cloud and distribution remain owned by the optional Steam brick.

## Dreadvault

Regular online menu operations use `ChampionForgeSession`/`ChampionForgeTransport`. Existing game payload codecs, authority, profile ownership, Shared Camp and frozen expedition rules remain. Presentation currently uses the existing Unity Lobby DTO; the Forge path makes no Unity Authentication/Lobby/Relay calls. Legacy Relay/NGO code/dependencies remain for recorded QA/rollback until migration acceptance.

Run **Dreadvault > Setup > Create Steam Multiplayer Configuration**, or `DreadvaultSteamMultiplayerSetup.Create()`. `BindGodDefaults()` selects the game Resources key only when no authored defaults need preserving. Steam remains off. Local invites use `LOCAL-port-session`; both instances use the configured loopback port. Native invites use lobby IDs and the explicitly opened friends dialog. Active expedition reconnect and host migration remain unsupported; late admission enters Camp.

A consuming project registers one `IGameForgeMultiplayerBackend`. Snapshots expose safe role, transport, capacity and status only. `IGameForgeMultiplayerLifetimeBackend.Stop` closes active resources when God disables Multiplayer. Disposing the registration alone unregisters the adapter. Snapshots contain no credentials, SDK objects or native handles.

## Dependency profile and release gates

- Unity 6000.6.3f1, Windows x64 Editor; God minimum 0.43.0 for the shared native-session contracts. Optional Steam minimum 0.4.0 when sharing native ownership. Use the immutable validated Git cohort recorded in the consuming project's evidence.
- FishNet package/runtime 4.7.2 from upstream tag **4.7.3**, commit `73f30cf2425dc808a4f463f0a233d386010810b3`, embedded in Dreadvault. The upstream tag and embedded version metadata differ; the immutable commit identifies the tested source. Upstream C# and notices are retained. Unity remapped three codegen-script GUIDs that collided with retained NGO resolvers.
- FishySteamworks `0320459da446a95fc109aef66d42e1337e3b5fff`, unchanged vendor source under `Runtime/ThirdParty` with BSD licence; assembly wrapper owned here.
- Steamworks.NET 2025.164.1, `c21a8f0e31c56ae8707130967faf491f7dd7c0d8`, one consuming-project installation with matching native binaries.

Local compilation/socket success does not qualify the native dependency profile. FishNet 4.7.4 failed missing Yak APIs; 4.6.19 failed newer Unity obsolete APIs. Failed attempts remain in test logs.

Release gates: separate Steam accounts/devices and deliberate AppID; native routing/lobby/invite/failure tests; supported shared Steam ownership; repeated Play/bootstrap transitions; full Shared Camp/expedition/reward/host-loss qualification; comparable before/after latency, bandwidth, CPU and allocation evidence. Local tests imply no player build or publication.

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
