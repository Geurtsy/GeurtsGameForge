# Standalone Forge validation projects

**Included in repository guide 0.1.2**

Use this local workflow on HEATEXHAUST for new disposable Windows validation projects for standalone Forge bricks. It uses the existing brick PR, release validation, release readback and Commandments catalogue publication. Projects created by older scripts and game integration queue processors are outside this workflow.

## Create and validate

Use Windows Python 3.12 or newer and Git. Start in a clean, dedicated brick checkout with the exact candidate committed. Use its canonical Geurtsy HTTPS origin and preserve the candidate branch through publication.

```powershell
$flow = 'F:/Projects/GeurtsGameForge/Worktrees/fixture-retirement/Tools/StandaloneValidation.py'
python -B $flow create $brickCheckout $candidateSha
python -B $flow run $task -- python -B $qualificationScript
```

Use the task ID returned by `create`. It creates an empty project at `F:\Projects\GFValidation\<task>\p` and a sibling evidence directory `e`. Add `--baseline` to `create` for a second project `b` under the same task. Adapt the qualification script to populate `FORGE_VALIDATION_PROJECT` and, when requested, `FORGE_VALIDATION_BASELINE`. Preflight copied and generated paths against the 259-character limit using these exact project paths. Write logs, reports, and publication inputs to `FORGE_VALIDATION_EVIDENCE`.

Put every fixture consumer under the task's exclusive lease using `run` or `publish`. Each task command must run synchronously and wait for all descendants before exiting. Keep editors, background launches, shared templates and publisher checkouts outside these disposable paths. A successful `run` records validation. A failed validation keeps the fixture available for a scoped retry.

## Publish and retire

```powershell
python -B $flow publish $task $submittedSha $catalogueCheckout -- powershell.exe -NoProfile -NonInteractive -File $publicationScript
```

The publication script runs the task's existing merge, release and catalogue steps and completes any required sync. After verified release readback, write each fresh JSON receipt to its provided destination. Existing release helpers already produce these fields.

| Destination environment variable | Receipt |
| --- | --- |
| `FORGE_VALIDATION_OWNER_RECEIPT` | Brick release with numeric `id`, `tag`, exact `commit` and GitHub release `url` |
| `FORGE_VALIDATION_CATALOGUE_RECEIPT` | Commandments catalogue release with the same fields |

The publisher's successful exit triggers retirement in the same invocation. The helper verifies the exact submitted branch and SHA, the published tags and their ancestry on each actual remote `main`, and the catalogue pin to the released brick commit. It also checks fixture ownership, the lease, local process use, filesystem links, nested Git metadata and cache-file locks. Keep the checkout on the submitted candidate branch during the invocation. Source and catalogue Git fetches populate the object store for verification.

Retirement removes the registered `p` and optional `b` paths. Same-volume recovery directories `r` and `s` preserve original files and filesystem metadata. Only hash-shaped Unity artifact cache files in `Library\Artifacts` are discarded. Package caches, source, evidence, logs, settings and other files remain in recovery. Recover into a separate project directory by copying the recovered tree and renaming `ProjectSettings.saved` to `ProjectSettings`. Retained storage depends on the size of preserved content.

The task's `owner.json` and the attempt's `e\<attempt>\cleanup.json` record the outcome, exact paths and bytes removed. A failed publisher preserves the fixture and returns its exit status. A skip or partial cleanup preserves the publication result and records the reason. Repeating a completed publication call returns the recorded outcome without invoking the publisher again. Review recorded receipts and paths after an interrupted or failed publication before taking any further action.

Pinned or bespoke scripts must use these entry points to gain retirement. The helper does not discover or adopt existing projects. Run its isolated local regression checks with `python -B Tools/TestStandaloneValidation.py`.
