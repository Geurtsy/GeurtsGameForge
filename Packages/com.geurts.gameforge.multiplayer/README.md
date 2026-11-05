# Geurts Game Forge Multiplayer

Reusable client-host networking, bounded protocol lanes, local FishNet/Tugboat sockets and Steam P2P integration. Local development needs no Steam client or AppID. This pre-release candidate has no native Steam or distribution acceptance.

Read [supported usage](Documentation~/AIUsability.md) and [integration and wire contracts](Documentation~/Integration.md). God is the only mandatory Forge brick. Games own admission, gameplay authority, serialization, save data and recovery policy. The optional Steam brick shares a native owner through God's vendor-neutral leases.

Pass `ForgeBootstrap.RequireOwnershipScene()` when creating a manager or connection so Editor Play copies retain the correct bootstrap owner. Canonical `SCN_BigBang` compatibility remains supported; arbitrary renamed scenes are rejected.

<!-- GEURTS-RELEASE-CONTEXT:BEGIN -->
```json
{
  "packageId": "com.geurts.gameforge.multiplayer",
  "packageVersion": "0.3.1",
  "dependencies": {
    "com.geurts.gameforge.god": "0.43.0",
    "com.firstgeargames.fishnet": "4.7.2",
    "com.rlabrecque.steamworks.net": "2025.164.1"
  }
}
```
<!-- GEURTS-RELEASE-CONTEXT:END -->
