# Remaining milestones

Version 0.1.0. Only Milestone 1 functionality is implemented. No pending operation is presented as a successful simulation.

| Phase | Remaining acceptance work |
| --- | --- |
| Milestone 1 follow-up | Windows CI has verified independent native startup with Unity closed. Native picker, clipboard and normal manual-window interaction remain unverified; headless controls/services are covered separately. Preserve existing user Editors. |
| Milestone 2 | Selected diffs, stage/unstage, scoped commits, safe branch/worktree creation and reuse, stale-directory findings, Git LFS cache accounting and missing-object transfers with progress. Reuse existing GitFlow/LFS behavior where compatible. Disposable preservation/failure checks must precede delivery. |
| Milestone 3 | Persisted tasks, dependency validation, queue adapters, serialized implementation/integration, guarded worker capacity, pause/resume/retry, cross-machine lease fencing, restart reconciliation and approved migration boundaries. Preserve existing publisher reservations and blocked/failed records. |
| Milestone 4 | Verify current supported Codex interface, then task instructions, worktree assignment, status/output, explicit model selection where supported, cancellation/retry and review. Sign-in remains with Codex; no unsupported app interface or authentication-file parsing. |
| Milestone 5 | Approval bound to exact reviewed candidate and verified repository default branch; safe GitHub integration and uncertain-publication recovery; optional Unity adapter sharing one engine; per-user installer/uninstaller; release and clean-machine acceptance. |

Before enabling merges, resolve the audited engine's automatic-publication and `main` assumptions. A new local mutex is insufficient cross-machine coordination. Before enabling any action, document ownership, persistence, failure and recovery behavior and test its material preservation risks. Future Linux structure is supported by the shared core/Avalonia separation; Linux qualification is not claimed.
