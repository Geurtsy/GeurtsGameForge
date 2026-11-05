# Geurts Game Forge Multiplayer

Reusable client-host networking, bounded protocol lanes, local FishNet/Tugboat sockets and Steam P2P integration. Local development needs no Steam client or AppID. This pre-release candidate has no native Steam or distribution acceptance.

Version 0.3.2 is an unpublished source candidate. Existing LINQ calls now select Enumerable explicitly to avoid unrelated Immutable extension overload binding in Unity's reference pack; their intended operations are unchanged. No references or compiler exclusions were changed. Four owner assemblies passed unfiltered level-4/warnings-as-errors compilation with no suppressions, and eight owning Editor cases passed within the 42-case game cohort; see [the validation record](Documentation~/AIUsabilityValidation.json); [0.3.1 evidence](Documentation~/AIUsabilityValidation.0.3.1.json) retains its original scope. Catalogue availability remains planned/unreleased.

Read [supported usage](Documentation~/AIUsability.md) and [integration and wire contracts](Documentation~/Integration.md). God is the only mandatory Forge brick. Games own admission, gameplay authority, serialization, save data and recovery policy. The optional Steam brick shares a native owner through God's vendor-neutral leases.

Pass `ForgeBootstrap.RequireOwnershipScene()` when creating a manager or connection so Editor Play copies retain the correct bootstrap owner. Canonical `SCN_BigBang` compatibility remains supported; arbitrary renamed scenes are rejected.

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
