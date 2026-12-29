"""Local lifecycle for disposable standalone Forge brick validation projects."""

import argparse
from contextlib import contextmanager
import ctypes
from ctypes import wintypes
import json
import msvcrt
import os
from pathlib import Path
import re
import stat
import subprocess
import sys
import uuid

ROOT = Path(r"F:\Projects\GFValidation")
CATALOGUE = "https://github.com/Geurtsy/GeurtsGameForge_Commandments.git"
CATALOGUE_ORIGINS = {CATALOGUE, "https://github.com/Geurtsy/GeurtsGameForge_Documentation.git"}
OWNER = re.compile(r"https://github\.com/Geurtsy/(com\.geurts\.gameforge\.[a-z0-9]+)\.git")
SHA = re.compile(r"[0-9a-f]{40}")
TAG = re.compile(r"v[0-9]+\.[0-9]+\.[0-9]+")
HIDDEN = subprocess.CREATE_NO_WINDOW
PROTECTED_NAMES = {".git", ".gitmodules", "unitylockfile"}
PROJECT_DIRS = {"Assets", "Packages", "ProjectSettings"}


class Hold(RuntimeError):
    """An incomplete or unsafe lifecycle transition."""


def require(condition, reason):
    if not condition:
        raise Hold(reason)


def read(path):
    item = plain(path)
    require(stat.S_ISREG(item.st_mode), f"Expected a file: {path}")
    return json.loads(path.read_text(encoding="utf-8-sig"))


def save(path, value):
    temporary = path.with_suffix(".tmp")
    with temporary.open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(value, stream, indent=2)
        stream.write("\n")
        stream.flush()
        os.fsync(stream.fileno())
    temporary.replace(path)


def plain(path):
    info = path.lstat()
    require(not info.st_file_attributes & stat.FILE_ATTRIBUTE_REPARSE_POINT,
            f"Reparse point: {path}")
    require(stat.S_ISDIR(info.st_mode) or
            (stat.S_ISREG(info.st_mode) and info.st_nlink == 1 and info.st_ino),
            f"Unsupported file or hard link: {path}")
    return info


def canonical(path):
    path = Path(path)
    require(path.is_absolute() and ".." not in path.parts, f"Noncanonical path: {path}")
    for parent in reversed(path.parents):
        plain(parent)
    plain(path)
    require(path.resolve(strict=True) == path, f"Aliased path: {path}")
    return path


def identity(info):
    return [info.st_dev, info.st_ino, info.st_birthtime_ns]


def environment():
    env = {key: value for key, value in os.environ.items()
           if not key.upper().startswith("GIT_") and not key.upper().startswith("FORGE_VALIDATION_")}
    env.update(GIT_TERMINAL_PROMPT="0", GCM_INTERACTIVE="Never",
               GIT_NO_REPLACE_OBJECTS="1", GIT_OPTIONAL_LOCKS="0")
    return env


def git(repo, *args):
    result = subprocess.run(
        ["git", "-c", "core.hooksPath=NUL", "-C", str(repo), *args], env=environment(),
        creationflags=HIDDEN, stdin=subprocess.DEVNULL, capture_output=True,
        encoding="utf-8", timeout=120,
    )
    require(result.returncode == 0, f"Git {args[0]} failed in {repo} (exit {result.returncode}).")
    return result.stdout.rstrip("\r\n")


def check_source(repo, remote, branch, commit):
    require(canonical(repo) == repo and Path(git(repo, "rev-parse", "--show-toplevel")) == repo,
            f"Invalid source checkout: {repo}")
    require(git(repo, "config", "--get-all", "remote.origin.url") == remote
            and git(repo, "remote", "get-url", "--all", "origin") == remote,
            f"Origin changed or is rewritten in {repo}.")
    require(git(repo, "symbolic-ref", "HEAD") == branch and git(repo, "rev-parse", "HEAD") == commit,
            f"Source branch or commit moved in {repo}.")
    require(not git(repo, "status", "--porcelain", "--untracked-files=all"),
            f"Source checkout has local changes: {repo}")


def require_submitted_branch(repo, branch, submitted):
    require(git(repo, "ls-remote", "origin", branch) == f"{submitted}\t{branch}",
            f"Submitted remote branch moved or is missing: {branch}")


def observe_release(repo, remote, receipt_path, expected_tag=None):
    require(Path(git(repo, "rev-parse", "--show-toplevel")) == repo,
            f"Invalid publication checkout: {repo}")
    receipt = read(canonical(receipt_path))
    tag, commit = receipt["tag"], receipt["commit"]
    require(TAG.fullmatch(tag) and (expected_tag is None or tag == expected_tag)
            and SHA.fullmatch(commit) and type(receipt["id"]) is int and receipt["id"] > 0
            and receipt["url"] == f"{remote.removesuffix('.git')}/releases/tag/{tag}",
            f"Invalid publication readback: {receipt_path}")
    raw_origin = git(repo, "config", "--get-all", "remote.origin.url")
    expected_origins = CATALOGUE_ORIGINS if remote == CATALOGUE else {remote}
    require(raw_origin in expected_origins and git(repo, "remote", "get-url", "--all", "origin") == raw_origin,
            f"Publication remote mismatch in {repo}.")
    main_ref = "refs/heads/main"
    tag_ref = f"refs/tags/{tag}"
    # Fetch official main into this source's object store without updating its branch/index.
    git(repo, "fetch", "--no-tags", "--no-write-fetch-head", "origin", main_ref)
    lines = git(repo, "ls-remote", "origin", main_ref, tag_ref, tag_ref + "^{}").splitlines()
    refs = {ref: sha for sha, ref in (line.split("\t") for line in lines)}
    main = refs.get(main_ref, "")
    require(len(refs) == len(lines) and SHA.fullmatch(main)
            and refs.get(tag_ref + "^{}", refs.get(tag_ref)) == commit,
            f"Official main or published tag could not be confirmed in {repo}.")
    git(repo, "merge-base", "--is-ancestor", commit, main)
    return commit, main


@contextmanager
def lease(task):
    canonical(task)
    lock_path = task / "lease"
    plain(lock_path)
    with lock_path.open("r+b") as stream:
        try:
            msvcrt.locking(stream.fileno(), msvcrt.LK_NBLCK, 1)
        except OSError as exc:
            raise Hold(f"Another consumer holds the task lease: {task}") from exc
        try:
            yield
        finally:
            stream.seek(0)
            msvcrt.locking(stream.fileno(), msvcrt.LK_UNLCK, 1)


def create(repo, candidate, baseline):
    canonical(repo)
    remote = git(repo, "config", "--get-all", "remote.origin.url")
    owner = OWNER.fullmatch(remote)
    require(owner and SHA.fullmatch(candidate), "Expected a standalone Geurtsy brick and full candidate SHA.")
    branch = git(repo, "symbolic-ref", "HEAD")
    require(branch.startswith("refs/heads/") and branch != "refs/heads/main",
            "Use a dedicated candidate checkout.")
    check_source(repo, remote, branch, candidate)
    package = json.loads(git(repo, "show", f"{candidate}:package.json"))
    tag = "v" + package["version"]
    require(package["name"] == owner[1] and TAG.fullmatch(tag), "Candidate package identity or version mismatch.")
    canonical(ROOT.parent)
    ROOT.mkdir(exist_ok=True)
    canonical(ROOT)
    task = ROOT / uuid.uuid4().hex[:8]
    task.mkdir()
    project = task / "p"
    project.mkdir()
    baseline_project = task / "b"
    if baseline:
        baseline_project.mkdir()
    (task / "e").mkdir()
    with (task / "lease").open("xb") as stream:
        stream.write(b"1")
    save(task / "owner.json", {
        "schema": 1, "task": task.name, "path": str(project), "identity": identity(plain(project)),
        "source": str(repo), "sourceIdentity": identity(plain(repo)), "remote": remote,
        "branch": branch, "candidate": candidate, "tag": tag,
        "baseline": identity(plain(baseline_project)) if baseline else None, "status": "created",
    })
    return task


def own_project(task, state):
    project = canonical(task / "p")
    require(state["schema"] == 1 and state["task"] == task.name and state["path"] == str(project)
            and state["identity"] == identity(plain(project)),
            f"Fixture ownership or filesystem identity changed: {project}")
    if state["baseline"] is not None:
        baseline = canonical(task / "b")
        require(identity(plain(baseline)) == state["baseline"], f"Baseline identity changed: {baseline}")
    return project


def child(command, state, evidence, attempt=None):
    require(command, "Expected a synchronous task command after --.")
    env = environment()
    env.update(FORGE_VALIDATION_PROJECT=state["path"], FORGE_VALIDATION_EVIDENCE=str(evidence))
    if state["baseline"] is not None:
        env["FORGE_VALIDATION_BASELINE"] = str(Path(state["path"]).with_name("b"))
    if attempt:
        env.update(FORGE_VALIDATION_OWNER_RECEIPT=str(attempt / "owner.json"),
                   FORGE_VALIDATION_CATALOGUE_RECEIPT=str(attempt / "catalogue.json"))
    return subprocess.run(command, env=env, cwd=canonical(Path(state["source"])),
                          creationflags=HIDDEN, stdin=subprocess.DEVNULL).returncode


def check_consumers(project):
    # Locks also cover an Editor which has opened a different spelling of the project path.
    for lock in ("UnityLockfile", "Temp/UnityLockfile"):
        require(not os.path.lexists(project / lock), f"Unity lock present: {project / lock}")
    env = environment()
    env["FORGE_VALIDATION_PROJECT"] = str(project)
    script = r"""
$ErrorActionPreference = 'Stop'
$path = [Regex]::Escape($env:FORGE_VALIDATION_PROJECT.Replace('/', '\'))
$pattern = $path + '(?=$|[\\"\s])'
foreach ($p in Get-CimInstance Win32_Process) {
    $command = ([string]$p.CommandLine).Replace('/', '\')
    if ($command -match $pattern -or ($p.Name -eq 'Unity.exe' -and !$command)) {
        [Console]::WriteLine($p.ProcessId)
    }
}
"""
    # Pass the path out of band so the probe cannot match its own command line.
    result = subprocess.run(["powershell.exe", "-NoProfile", "-NonInteractive", "-Command", script],
                            env=env, creationflags=HIDDEN, stdin=subprocess.DEVNULL,
                            capture_output=True, text=True, timeout=30)
    require(result.returncode == 0, "Could not inspect local project consumers.")
    require(not result.stdout.strip(), f"Local process may still be using {project}: {result.stdout.strip()}")


def inventory(project):
    entries = {}
    pending = [project]
    while pending:
        directory = pending.pop()
        for path in directory.iterdir():
            require(len(str(path)) < 260, f"Path length {len(str(path))}: {path}")
            info = plain(path)
            require(path.name.lower() not in PROTECTED_NAMES, f"Git metadata or Unity lock: {path}")
            relative = path.relative_to(project)
            entries[relative] = (identity(info), info.st_mode, info.st_size, info.st_mtime_ns)
            if stat.S_ISDIR(info.st_mode):
                pending.append(path)
    for name in PROJECT_DIRS:
        require(Path(name) in entries and stat.S_ISDIR(entries[Path(name)][1]),
                f"Missing fixture directory: {project / name}")
    return entries


def disposable(relative):
    parts = relative.parts
    return (len(parts) == 4 and parts[:2] == ("Library", "Artifacts")
            and re.fullmatch(r"[0-9a-f]{32}", parts[3]) is not None and parts[2] == parts[3][:2])


class StreamData(ctypes.Structure):
    _fields_ = [("size", ctypes.c_longlong), ("name", wintypes.WCHAR * 296)]


class Disposition(ctypes.Structure):
    _fields_ = [("delete", ctypes.c_ubyte)]


KERNEL = ctypes.WinDLL("kernel32", use_last_error=True)
KERNEL.CreateFileW.argtypes = (wintypes.LPCWSTR, wintypes.DWORD, wintypes.DWORD, wintypes.LPVOID,
                               wintypes.DWORD, wintypes.DWORD, wintypes.HANDLE)
KERNEL.CreateFileW.restype = wintypes.HANDLE
KERNEL.CloseHandle.argtypes = (wintypes.HANDLE,)
KERNEL.GetFinalPathNameByHandleW.argtypes = (wintypes.HANDLE, wintypes.LPWSTR, wintypes.DWORD, wintypes.DWORD)
KERNEL.FindFirstStreamW.argtypes = (wintypes.LPCWSTR, wintypes.DWORD, ctypes.POINTER(StreamData), wintypes.DWORD)
KERNEL.FindFirstStreamW.restype = wintypes.HANDLE
KERNEL.FindNextStreamW.argtypes = (wintypes.HANDLE, ctypes.POINTER(StreamData))
KERNEL.FindClose.argtypes = (wintypes.HANDLE,)
KERNEL.SetFileInformationByHandle.argtypes = (wintypes.HANDLE, wintypes.DWORD, wintypes.LPVOID, wintypes.DWORD)
INVALID_HANDLE = wintypes.HANDLE(-1).value


def check_cache_file(path, expected, remove=False):
    # OPEN_EXISTING and FILE_FLAG_OPEN_REPARSE_POINT, with exclusive sharing.
    # Delete by the checked Windows handle so a path replacement cannot redirect removal.
    access = 0x80010000 if remove else 0x80000000  # GENERIC_READ with DELETE for removal.
    handle = KERNEL.CreateFileW(str(path), access, 0, None, 3, 0x00200000, None)
    require(handle != INVALID_HANDLE, f"Cache file is locked or inaccessible: {path}")
    try:
        final_path = ctypes.create_unicode_buffer(260 + 4)
        length = KERNEL.GetFinalPathNameByHandleW(handle, final_path, len(final_path), 0)
        require(0 < length < len(final_path) and final_path.value == "\\\\?\\" + str(path),
                f"Cache path alias or replacement: {path}")
        info = plain(path)
        require((identity(info), info.st_mode, info.st_size, info.st_mtime_ns) == expected,
                f"Cache file changed: {path}")
        stream = StreamData()
        streams = KERNEL.FindFirstStreamW(str(path), 0, ctypes.byref(stream), 0)
        require(streams != INVALID_HANDLE, f"Could not verify data streams: {path}")
        try:
            require(stream.name == "::$DATA" and not KERNEL.FindNextStreamW(streams, ctypes.byref(stream))
                    and ctypes.get_last_error() == 38, f"Unexpected data stream: {path}")
        finally:
            KERNEL.FindClose(streams)
        if remove:
            disposition = Disposition(1)
            require(KERNEL.SetFileInformationByHandle(handle, 4, ctypes.byref(disposition), ctypes.sizeof(disposition)),
                    f"Could not remove cache file: {path}")
    finally:
        KERNEL.CloseHandle(handle)

def prepare_recovery(project, recovery):
    require(not os.path.lexists(recovery), f"Recovery directory already exists: {recovery}")
    require(not os.path.lexists(project / "ProjectSettings.saved"), "Recovery settings name collision.")
    check_consumers(project)
    entries = inventory(project)
    cache = [relative for relative, entry in entries.items()
             if stat.S_ISREG(entry[1]) and disposable(relative)]
    for relative in cache:
        check_cache_file(project / relative, entries[relative])
    require(inventory(project) == entries, f"Fixture changed during retirement preflight: {project}")

    return project, recovery, identity(plain(project)), entries, cache


def recover(project, recovery, project_identity, entries, cache):
    # Same-volume rename preserves all other bytes and filesystem metadata, including unknown data.
    # A second inventory verifies the recovery location before the first cache file is removed.
    canonical(project)
    require(identity(plain(project)) == project_identity and inventory(project) == entries,
            f"Fixture changed before transfer: {project}")
    project.rename(recovery)
    require(identity(plain(recovery)) == project_identity and inventory(recovery) == entries,
            f"Recovery verification failed. Preserved files are at {recovery}.")
    settings = recovery / "ProjectSettings"
    saved_settings = recovery / "ProjectSettings.saved"
    require(not os.path.lexists(saved_settings), f"Recovery collision: {saved_settings}")
    settings.rename(saved_settings)
    require(identity(plain(saved_settings)) == entries[Path("ProjectSettings")][0],
            f"Recovery settings identity changed: {saved_settings}")
    freed = 0
    for relative in cache:
        path = canonical(recovery / relative)
        check_cache_file(path, entries[relative], remove=True)
        freed += entries[relative][2]
    return {"status": "retired", "project": str(project), "recovery": str(recovery),
            "cacheFilesRemoved": len(cache), "cacheBytesRemoved": freed}


def retire(task, state):
    project = own_project(task, state)
    plans = [prepare_recovery(project, task / "r")]
    if state["baseline"] is not None:
        plans.append(prepare_recovery(task / "b", task / "s"))
    result = recover(*plans[0])
    if len(plans) == 2:
        result["baseline"] = recover(*plans[1])
    return result


def publish(task, state, submitted, catalogue, command):
    if state["status"] == "published":
        print(json.dumps(state.get("cleanup", {"status": "skipped", "reason": "Publication already ran."})))
        return 0
    require(state["status"] == "validated", "Successful fixture validation is required before publication.")
    own_project(task, state)
    repo = canonical(Path(state["source"]))
    canonical(catalogue)
    require(not catalogue.is_relative_to(task) and not repo.is_relative_to(task),
            "Publisher, source and catalogue must be outside the fixture task.")
    require(SHA.fullmatch(submitted), "Expected the full submitted SHA.")
    check_source(repo, state["remote"], state["branch"], submitted)
    require(identity(plain(repo)) == state["sourceIdentity"], "Source checkout identity changed.")
    require_submitted_branch(repo, state["branch"], submitted)
    git(repo, "merge-base", "--is-ancestor", state["candidate"], submitted)
    git(repo, "diff", "--quiet", state["candidate"], submitted, "--", "package.json")
    attempt = task / "e" / uuid.uuid4().hex[:8]
    canonical(attempt.parent)
    attempt.mkdir()
    state.update(status="publishing", submitted=submitted, publicationAttempt=str(attempt))
    save(task / "owner.json", state)
    status = child(command, state, attempt.parent, attempt)
    if status:
        state["status"] = "publication-failed"
        save(task / "owner.json", state)
        print(f"Publication command failed (exit {status}). Fixture retained.", file=sys.stderr)
        return status

    try:
        state["status"] = "published"
        save(task / "owner.json", state)
        check_source(repo, state["remote"], state["branch"], submitted)
        owner, main = observe_release(repo, state["remote"], attempt / "owner.json", state["tag"])
        git(repo, "merge-base", "--is-ancestor", submitted, owner)
        revision, _ = observe_release(catalogue, CATALOGUE, attempt / "catalogue.json")
        index = json.loads(git(catalogue, "show", f"{revision}:GeurtsTechniques/GeurtsBrickCatalogue.json"))
        package = OWNER.fullmatch(state["remote"])[1]
        pins = [row for row in index["bricks"] if row["id"] == package and row["released"] is True]
        require(len(pins) == 1 and pins[0]["source"] == f"{state['remote']}#{owner}",
                "Published catalogue is not synchronized to the task's package release.")
        require_submitted_branch(repo, state["branch"], submitted)
        cleanup = retire(task, state)
        cleanup.update(submitted=submitted, remoteMain=main, release=owner, catalogue=revision)
    except (Hold, OSError, ValueError, KeyError, TypeError, subprocess.SubprocessError) as exc:
        cleanup = {"status": "skipped", "reason": str(exc), "project": state["path"]}
        recovered = [str(task / name) for name in ("r", "s") if os.path.lexists(task / name)]
        if recovered:
            cleanup.update(status="partial", recovery=recovered)
    try:
        save(attempt / "cleanup.json", cleanup)
        state["cleanup"] = cleanup
        save(task / "owner.json", state)
    except OSError as exc:
        print(f"Could not save cleanup outcome: {exc}", file=sys.stderr)
    print(json.dumps(cleanup))
    return 0


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    actions = parser.add_subparsers(dest="action", required=True)
    new = actions.add_parser("create")
    new.add_argument("source", type=Path)
    new.add_argument("candidate")
    new.add_argument("--baseline", action="store_true")
    actions.add_parser("run").add_argument("task")
    release = actions.add_parser("publish")
    release.add_argument("task")
    release.add_argument("submitted")
    release.add_argument("catalogue", type=Path)
    argv = sys.argv[1:]
    boundary = argv.index("--") if "--" in argv else len(argv)
    args = parser.parse_args(argv[:boundary])
    command = argv[boundary + 1:]
    require(args.action != "create" or boundary == len(argv), "Create does not take a task command.")
    if args.action == "create":
        task = create(args.source, args.candidate, args.baseline)
        result = {"task": task.name, "project": str(task / "p"), "evidence": str(task / "e")}
        if args.baseline:
            result["baseline"] = str(task / "b")
        print(json.dumps(result))
        return 0
    require(re.fullmatch(r"[0-9a-f]{8}", args.task), "Invalid task ID.")
    task = ROOT / args.task
    with lease(task):
        state = read(task / "owner.json")
        if args.action == "publish":
            return publish(task, state, args.submitted, args.catalogue, command)
        require(state["status"] in {"created", "validated", "validation-failed"},
                "Fixture is no longer available for validation.")
        own_project(task, state)
        evidence = canonical(task / "e")
        state["status"] = "validation-failed"
        save(task / "owner.json", state)
        status = child(command, state, evidence)
        if not status:
            state["status"] = "validated"
            save(task / "owner.json", state)
        return status


if __name__ == "__main__":
    try:
        sys.exit(main())
    except (Hold, OSError, ValueError, KeyError, TypeError, subprocess.SubprocessError) as exc:
        print(f"Standalone validation stopped: {exc}", file=sys.stderr)
        sys.exit(2)
