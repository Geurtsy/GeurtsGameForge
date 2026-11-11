# Geurts Game Forge Multiplayer

FishNet client-host networking with built-in FishySteamworks through Steamworks.NET. The same kit includes local Tugboat mode; native Steam stays off until explicitly configured. The hosting executable runs the server and its local client.

Read [AI usage](Documentation~/AIUsability.md), then the selected owner guide. Source and current release availability come from the authoritative Commandments catalogue. Candidate publication/validation is separate from consumer installation.

## Help

Use **Tools > Geurts Game Forge > Multiplayer** to create inactive templates and a protocol, assign typed references, add one controller to the loaded bootstrap, and review/save launch defaults. In Play Mode use the controller's **Host**, **Join** and **Stop** controls or bind those methods and its events through the Inspector. No game-specific code is required simply to host/join.

God, licensed Odin Inspector/Quantum Console, FishNet and one Steamworks.NET installation are required. FishySteamworks is included with its BSD notice. Do not import a second FishySteamworks copy. God resolves the newest verified compatible stable FishNet and Steamworks.NET releases during an explicit Install/Update, reviews their exact commits together and verifies the included FishySteamworks release. Direct UPM installation outside God requires preparing the external dependencies explicitly. This package does not redistribute paid dependencies or FishNet.

Native Steam, two-account/device routing and customer distribution remain separately unverified until exercised. Their absence does not prevent publication of the implementation. Game-specific admission, replication, serialization and host-loss policy remain game-owned; host migration is unsupported.

<!-- GEURTS-RELEASE-CONTEXT:BEGIN -->
```json
{
  "packageId": "com.geurts.gameforge.multiplayer",
  "packageVersion": "0.5.0",
  "dependencies": {
    "com.geurts.gameforge.god": "0.47.0",
    "com.firstgeargames.fishnet": "4.7.2",
    "com.rlabrecque.steamworks.net": "2025.165.0"
  }
}
```
<!-- GEURTS-RELEASE-CONTEXT:END -->
