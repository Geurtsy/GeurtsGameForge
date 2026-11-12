# GeurtsGameForge GitFlow desktop

Version **0.1.0**, Milestone 1 foundation. Native Windows x64 desktop; .NET 10 and Avalonia 12.1.6. This is a separately versioned host tool, outside Unity packages. It is not the complete five-milestone application.

## Help

Extract the complete portable Windows archive to a short folder such as `C:/Tools/GitFlow`, then open `GeurtsGameForge.GitFlow.exe`. Keep the accompanying runtime and native-library files together. Install Git for Windows separately. Neither Unity, Python, Codex nor a separately installed .NET runtime is required by this self-contained build. No installer or Start menu registration is included yet.

Select **Add repository**, choose an existing non-bare Git checkout, then **Refresh**. Registrations, selected repository, Git executable, timeout, appearance and window/console sizes persist locally. Child folders resolve to the checkout root. Duplicate registrations reuse the existing entry. Missing repositories remain registered with a visible error. GitFlow never initializes a repository automatically.

Overview shows real branch, commit, file counts and observation time. Changes shows staged, working-tree, conflict and untracked status. Branches & Worktrees lists existing local/cached remote refs and registered worktrees. The unique cached remote HEAD identifies the default branch; unavailable or ambiguous metadata stays unknown. Upstream counts use cached refs and do not prove GitHub freshness. Refresh stays local and does not fetch.

Drag the diagnostic divider to resize the console. Search and severity filters apply to the recent 500 events; the console displays at most 100 events / 200,000 characters. **Copy** copies the displayed text; **Export** writes filtered recent history. Older chunk files remain in the Logs directory. History is redacted before storage and display; do not put arbitrary secrets in file or branch names. Standard output/error, exit codes, duration and repository path come from actual operations. Git authentication stays with Git; no token is requested or saved by this milestone.

Use **Settings** to choose Git through the file picker or PATH, set a 5–300 second timeout, and select Dark, Light or System. **Validate and save settings** runs `git --version` before replacing saved preferences. On-screen Help is available offline. No queue, update or model action runs from opening a view or saving settings.

## Build and checks

On Windows with the .NET 10 SDK and Git:

```powershell
./Build.ps1
./Build.ps1 -Publish
```

The second command additionally publishes a self-contained `artifacts/win-x64/GeurtsGameForge.GitFlow.exe` and portable archive. The script refuses to overwrite an existing archive. SDK installation is a developer prerequisite only. Exact NuGet dependencies are in the project files and committed lock files. Compile with warnings as errors; no Unity compilation is involved.

Default data: `%LOCALAPPDATA%/GeurtsGameForge/GitFlow`. Advanced isolated runs accept `--data-directory <absolute-folder>`. Use a separate data directory for independent instances. See [recovery](Docs/Recovery.md), [architecture and audit](Docs/Architecture.md), [validation](Docs/Validation.md), and [remaining milestones](Docs/Roadmap.md).

No Unity installation, package update, processor startup, live game change, branch switch, staging, commit, merge, worktree creation, download or cache deletion is performed by this release. Queue and LFS pages explicitly identify the capabilities still pending. Windows CI verified native startup with Unity closed. Native file-picker/clipboard interaction remains unverified; the hidden native startup and headless service/control tests are recorded separately.
