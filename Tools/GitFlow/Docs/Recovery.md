# Persistence and recovery

Version 0.1.0. Desktop state and queue state have separate owners.

The desktop owns `%LOCALAPPDATA%/GeurtsGameForge/GitFlow/settings.json`, its last-valid `.backup`, `desktop.lock` and `Logs/*.jsonl`. Settings use schema 1; unsupported members/schema, malformed JSON, duplicate registrations, invalid preferences or outside edits are not overwritten. No automatic reset or backup restore occurs. An unfinished adjacent `.tmp` file is not accepted as a successful settings write.

If settings fail, close every desktop instance using that data directory. Preserve the original settings, backup and temporary files. Inspect the cause; restore a separately verified last-valid copy while GitFlow is stopped, then relaunch. A second instance cannot acquire the same desktop lock. Do not delete Git or publisher locks to resolve a desktop settings error.

If a repository folder is unavailable, retain its registration and restore the folder or register the new checkout location. A failed status read retains the last successful timestamp and shows an error. Switching repositories clears the old repository's facts. No failure can trigger a fetch, reset, force push, worktree deletion or queue retry.

The underlying GitFlow queue owns `<git-common-dir>/gameforge_queue`, its configured workspace, ownership markers, runner identity, evidence, remote lease lineage, request refs and receipts. This release neither loads task records into a second queue nor writes those paths/refs. Reservation presence does not establish processor health or remote ownership.

For an existing queue failure, use that exact configured engine's documented inspect/recovery controls and original request/candidate/version. Preserve blocked and failed records. Do not start another publisher, copy a fresh runner over a live process, expire a legacy lock, resubmit the same source or infer that a timed-out merge failed. Modern lease takeover and immutable receipt reconciliation belong to the engine. Remote state must be authoritative before continuing an uncertain write. Desktop queue recovery controls remain Milestone 3/5 work.

Log writes can fail independently; the console exposes that failure. Older diagnostic chunks are retained for manual inspection. Export only the required filtered events. Credentials remain with the external tools; do not copy authentication files into desktop configuration or diagnostic evidence.
