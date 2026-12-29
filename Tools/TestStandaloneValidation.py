"""Disposable Windows/Git regression cases for standalone validation retirement."""

from contextlib import redirect_stdout, redirect_stderr
from io import StringIO
import json
import os
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest
from unittest.mock import patch

import StandaloneValidation as lifecycle

PACKAGE = "com.geurts.gameforge.god"
OWNER = f"https://github.com/Geurtsy/{PACKAGE}.git"
ARTIFACT = Path("Library/Artifacts/aa") / ("a" * 32)
VALIDATE = """
import os
from pathlib import Path
root = Path(os.environ["FORGE_VALIDATION_PROJECT"])
for folder in ("Assets", "Packages", "ProjectSettings", "UserSettings", "Logs", "Evidence", "Library/Artifacts/aa"):
    (root / folder).mkdir(exist_ok=True, parents=True)
for path in ("ProjectSettings/ProjectVersion.txt", "Logs/session.log", "Evidence/result.json",
             "UserSettings/EditorUserSettings.asset", "Library/Artifacts/aa/notes.txt"):
    (root / path).write_text(path)
(root / "Library/Artifacts/aa" / ("a" * 32)).write_bytes(b"regenerable cache")
"""


class RetirementTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.temp = tempfile.TemporaryDirectory(prefix="GFVR-", dir=r"F:\Projects")
        cls.addClassCleanup(cls.temp.cleanup)
        cls.root = Path(cls.temp.name)
        cls.source = cls.make_repo("owner")
        (cls.source / "package.json").write_text(json.dumps({"name": PACKAGE, "version": "1.0.0"}))
        cls.git(cls.source, "add", "package.json")
        cls.git(cls.source, "commit", "-qm", "Package baseline")
        cls.git(cls.source, "push", "-q", "origin", "main")
        cls.base = cls.git(cls.source, "rev-parse", "HEAD")
        cls.git(cls.source, "switch", "-qc", "candidate")
        (cls.source / "change.txt").write_text("task change")
        cls.git(cls.source, "add", "change.txt")
        cls.git(cls.source, "commit", "-qm", "Task change")
        cls.git(cls.source, "push", "-q", "origin", "candidate")
        cls.submitted = cls.git(cls.source, "rev-parse", "HEAD")
        cls.git(cls.source, "push", "-q", "origin", "HEAD:main")
        cls.git(cls.source, "tag", "v1.0.0")
        cls.git(cls.source, "push", "-q", "origin", "v1.0.0")

        cls.catalogue = cls.make_repo("catalogue")
        index = cls.catalogue / "GeurtsTechniques/GeurtsBrickCatalogue.json"
        index.parent.mkdir()
        index.write_text(json.dumps({"bricks": [{"id": PACKAGE, "released": True,
                                                "source": OWNER + "#" + cls.submitted}]}))
        cls.git(cls.catalogue, "add", ".")
        cls.git(cls.catalogue, "commit", "-qm", "Synchronize catalogue")
        cls.catalogue_commit = cls.git(cls.catalogue, "rev-parse", "HEAD")
        cls.git(cls.catalogue, "tag", "-a", "v1.0.1", "-m", "Catalogue release")
        cls.git(cls.catalogue, "push", "-q", "origin", "main", "v1.0.1")

    @staticmethod
    def git(repo, *args):
        return subprocess.check_output(["git", "-C", str(repo), *args], text=True,
                                       env=lifecycle.environment(), creationflags=lifecycle.HIDDEN).strip()

    @classmethod
    def make_repo(cls, name):
        source = cls.root / name
        origin = cls.root / (name + ".git")
        cls.git(cls.root, "init", "-q", "--bare", str(origin))
        cls.git(cls.root, "init", "-qb", "main", str(source))
        cls.git(source, "config", "user.name", "Fixture")
        cls.git(source, "config", "user.email", "fixture@example.invalid")
        cls.git(source, "remote", "add", "origin", str(origin))
        return source

    def setUp(self):
        actual_git = lifecycle.git

        def local_origin(repo, *args):
            # Replace only the approved URL checks. Git uses the isolated bare origin for
            # actual fetch, ancestry, branch and remote tag/ref verification.
            if args in {("config", "--get-all", "remote.origin.url"), ("remote", "get-url", "--all", "origin")}:
                return OWNER if repo == self.source else lifecycle.CATALOGUE
            return actual_git(repo, *args)

        self.enterContext(patch.object(lifecycle, "ROOT", self.root / "tasks"))
        self.enterContext(patch.object(lifecycle, "git", local_origin))
        self.output = StringIO()
        self.enterContext(redirect_stdout(self.output))
        self.enterContext(redirect_stderr(self.output))

    def invoke(self, *args):
        with patch.object(sys, "argv", ["StandaloneValidation.py", *map(str, args)]):
            return lifecycle.main()

    def fixture(self, baseline=False):
        options = ["--baseline"] if baseline else []
        self.assertEqual(self.invoke("create", self.source, self.submitted, *options), 0)
        task = lifecycle.ROOT / json.loads(self.output.getvalue().splitlines()[-1])["task"]
        validation = VALIDATE
        if baseline:
            validation += VALIDATE.replace("FORGE_VALIDATION_PROJECT", "FORGE_VALIDATION_BASELINE")
        self.assertEqual(self.invoke("run", task.name, "--", sys.executable, "-c", validation), 0)
        return task

    def command(self, owner_commit=None, catalogue_commit=None):
        owner_commit = owner_commit or self.submitted
        catalogue_commit = catalogue_commit or self.catalogue_commit
        records = {}
        for kind, remote, tag, commit in (
            ("OWNER", OWNER, "v1.0.0", owner_commit),
            ("CATALOGUE", lifecycle.CATALOGUE, "v1.0.1", catalogue_commit),
        ):
            records[f"FORGE_VALIDATION_{kind}_RECEIPT"] = {
                "id": 123, "tag": tag, "commit": commit, "url": f"{remote[:-4]}/releases/tag/{tag}"
            }
        return ("import json, os; from pathlib import Path\n"
                f"for name, record in {records!r}.items():\n"
                "    Path(os.environ[name]).write_text(json.dumps(record))\n")

    def publish(self, task, script):
        return self.invoke("publish", task.name, self.submitted, self.catalogue,
                           "--", sys.executable, "-c", script)

    def outcome(self, task):
        return lifecycle.read(task / "owner.json")["cleanup"]

    def test_success_recovery_and_idempotence(self):
        task = self.fixture(baseline=True)
        self.assertEqual(self.publish(task, self.command()), 0)
        self.assertEqual(self.outcome(task)["status"], "retired", self.output.getvalue())
        self.assertFalse((task / "p").exists())
        self.assertFalse((task / "b").exists())
        self.assertFalse((task / "s" / ARTIFACT).exists())
        self.assertTrue((task / "s" / "Logs/session.log").is_file())
        self.assertFalse((task / "r" / ARTIFACT).exists())
        for original, recovered in (
            ("Logs/session.log", "Logs/session.log"),
            ("Library/Artifacts/aa/notes.txt", "Library/Artifacts/aa/notes.txt"),
            ("UserSettings/EditorUserSettings.asset", "UserSettings/EditorUserSettings.asset"),
            ("ProjectSettings/ProjectVersion.txt", "ProjectSettings.saved/ProjectVersion.txt"),
            ("Evidence/result.json", "Evidence/result.json"),
        ):
            self.assertEqual((task / "r" / recovered).read_text(), original)
        self.assertEqual(self.publish(task, "raise SystemExit(19)"), 0)
        self.assertEqual(self.git(self.source, "rev-parse", "refs/heads/candidate"), self.submitted)
        self.assertEqual(self.git(self.source, "ls-remote", "origin", "refs/heads/candidate"),
                         f"{self.submitted}\trefs/heads/candidate")

    def test_child_failure_or_missing_receipts(self):
        failed = self.fixture()
        self.assertEqual(self.publish(failed, "raise SystemExit(17)"), 17)
        self.assertEqual(lifecycle.read(failed / "owner.json")["status"], "publication-failed")
        self.assertTrue((failed / "p" / ARTIFACT).is_file())
        missing = self.fixture()
        self.assertEqual(self.publish(missing, "pass"), 0)
        self.assertEqual(self.outcome(missing)["status"], "skipped")
        self.assertTrue((missing / "p" / ARTIFACT).is_file())

    def test_wrong_release_or_catalogue(self):
        for script in (self.command(owner_commit=self.base), self.command(catalogue_commit=self.base)):
            task = self.fixture()
            self.assertEqual(self.publish(task, script), 0)
            self.assertEqual(self.outcome(task)["status"], "skipped")
            self.assertTrue((task / "p" / ARTIFACT).is_file())

    def test_unmerged_candidate(self):
        task = self.fixture()
        # Create a new submitted commit after the currently published release.
        self.git(self.source, "commit", "--allow-empty", "-qm", "Unmerged evidence")
        new_commit = self.git(self.source, "rev-parse", "HEAD")
        self.git(self.source, "push", "-q", "origin", "candidate")
        try:
            self.assertEqual(self.invoke("publish", task.name, new_commit, self.catalogue,
                                         "--", sys.executable, "-c", self.command()), 0)
            self.assertEqual(self.outcome(task)["status"], "skipped")
            self.assertTrue((task / "p" / ARTIFACT).is_file())
        finally:
            # Restore the fixture's refs only. Production code never changes either task branch.
            self.git(self.source, "reset", "--hard", self.submitted)
            self.git(self.source, "push", "-q", "--force-with-lease", "origin", "candidate")

    def test_locked_or_unsafe_project(self):
        link_target = self.root / "outside"
        link_target.mkdir()
        (link_target / "keep").write_text("outside")
        for kind in ("Unity lock", "junction", "nested Git", "alternate stream", "active process", "locked cache"):
            with self.subTest(kind=kind):
                task = self.fixture()
                project = task / "p"
                process = None
                locked = None
                if kind == "Unity lock":
                    (project / "Temp").mkdir()
                    (project / "Temp/UnityLockfile").touch()
                elif kind == "junction":
                    subprocess.run(["cmd.exe", "/c", "mklink", "/J", str(project / "Assets/link"),
                                    str(link_target)], check=True, capture_output=True, creationflags=lifecycle.HIDDEN)
                elif kind == "nested Git":
                    (project / "Assets/.git").touch()
                elif kind == "alternate stream":
                    Path(str(project / ARTIFACT) + ":keep").write_text("unique data")
                elif kind == "active process":
                    process = subprocess.Popen([sys.executable, "-c", "import time; time.sleep(30)", str(project)],
                                               creationflags=lifecycle.HIDDEN)
                else:
                    locked = (project / ARTIFACT).open("rb")
                try:
                    self.assertEqual(self.publish(task, self.command()), 0)
                    self.assertEqual(self.outcome(task)["status"], "skipped", self.output.getvalue())
                    self.assertTrue((project / ARTIFACT).is_file())
                finally:
                    if process:
                        process.terminate()
                        process.wait(timeout=5)
                    if locked:
                        locked.close()
        self.assertEqual((link_target / "keep").read_text(), "outside")

    def test_lease_and_branch_movement(self):
        task = self.fixture()
        with lifecycle.lease(task), self.assertRaisesRegex(lifecycle.Hold, "consumer"):
            self.publish(task, self.command())
        self.git(self.source, "switch", "-q", "main")
        try:
            with self.assertRaisesRegex(lifecycle.Hold, "branch or commit moved"):
                self.publish(task, self.command())
        finally:
            self.git(self.source, "switch", "-q", "candidate")
        self.assertTrue((task / "p" / ARTIFACT).is_file())


if __name__ == "__main__":
    unittest.main(verbosity=2)
