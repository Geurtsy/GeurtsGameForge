# Geurts Game Forge God delivery

Delivered on 8 September 2026. The user explicitly authorized merging to main and verifying Git installation, superseding the initial no-merge instruction. All final installation, validation and delivery work ran in background processes after the user requested no further computer control.

## Merged implementation

| Repository | Merged change | Exact implementation revision |
| --- | --- | --- |
| GeurtsGameForge | [Pull request #1](https://github.com/Geurtsy/GeurtsGameForge/pull/1), God 0.1.0 and minimal Diagnostics 0.2.0 | `d36eb99f5c89c696d36bccb89e9eddaec64d3026` |
| Documentation companion | [Pull request #7](https://github.com/Geurtsy/com.geurts.gameforge.documentation/pull/7), required tools and status command, version 0.5.1 | `53de09b3b5d7565e059f969c50bc45e808d9f116` |
| Authoritative documentation | [Pull request #8](https://github.com/Geurtsy/GeurtsGameForge_Documentation/pull/8), brick contract, catalogue and usage guidance | `4eb777962a9cd4dd69646a9bd97c065cbedaaa96` |

Documentation-only follow-ups record the final release status and test results without modifying tested package code. Companion [pull request #8](https://github.com/Geurtsy/com.geurts.gameforge.documentation/pull/8), merged as `af938049736d91e09869c0ac67da65ea90aee4a8`, corrects its README and release date. The authoritative catalogue pins the exact tested implementation revisions above rather than a moving branch.

The production raw catalogue URL returned HTTP 200 with schema 1 and all three released package IDs, expected versions and immutable Git sources after the documentation merge. [Online catalogue result](catalogue-online.txt).

## Actual Git installation

Unity 6000.3.22f1 installed Documentation, God and Diagnostics in order using `UnityEditor.PackageManager.Client.Add`, starting with God and Diagnostics absent. The validation checked each package's exact ID, version, Git source and resolved commit, then verified God and Diagnostics registered and running after compilation. [Full result](git-install.txt).

In Unity 6.3 on Windows, import the licensed Odin Inspector and Quantum Console tools first, including Quantum Console's Input System and TextMesh Pro dependencies. Open **Window > Package Manager > + > Install package from git URL** and add these separately, in order:

```text
https://github.com/Geurtsy/com.geurts.gameforge.documentation.git#main
https://github.com/Geurtsy/GeurtsGameForge.git?path=/Packages/com.geurts.gameforge.god#main
```

Optional minimal Diagnostics test consumer:

```text
https://github.com/Geurtsy/GeurtsGameForge.git?path=/Packages/com.geurts.gameforge.diagnostics#main
```

Open **Tools > Geurts Game Forge > Brick Manager**. These are actual public Git package sources; no registry publication or separate GitHub release tag is required. Documentation must be installed first because Unity package dependency declarations cannot resolve a Git URL for a transitive dependency. God requires Documentation 0.5.1 or newer. The commercial tools are not included in the Geurts packages.

## Validation

- Combined Unity suite: 105 passed, zero failed or skipped, including 29 God tests and 76 Documentation tests.
- Separate Documentation Unity suite: 76 passed, zero failed or skipped. These repeat the companion tests in its independent harness; they are not 76 additional unique test cases.
- Actual install, individual update, bulk update, God's self-update across script reload, disable/enable, settings retention, confirmed removal, retry, cancellation and fresh reinstall passed in an isolated project.
- Actual God self-removal deleted only its owned settings and retained Documentation, Odin Inspector and Quantum Console.
- Windows Mono development player build: zero errors and zero warnings. Player checks passed for lifecycle, logs, console commands and gameplay input pause/resume.
- Authoritative documentation validation passed in PowerShell 7 and Windows PowerShell 5.1: 46 checks and 165 automation tests in each runtime.

The [requirement-to-evidence report](Requirements.md) links the complete transcripts, test results and real Editor screenshots. Windows Mono development builds and the installed Unity/tool versions were exercised. Other platforms, IL2CPP and release-player execution were not tested. A ComputeBuffer disposal notice occurred on player shutdown; runtime assertions passed without a runtime exception.

No user-authored game scene or `Docs/GameDesign` content was inspected or modified. The existing Unity project's Documentation lock deliberately advances to the required merged 0.5.1 dependency. Existing separate source checkouts remain preserved, with supporting work delivered through isolated worktrees.
