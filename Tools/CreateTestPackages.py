"""Create private local Unity tarballs for God integration tests. No vendor assets or public releases."""
import argparse
import io
import hashlib
import json
import pathlib
import tarfile


def package(source, destination, version, dependency, minimum):
    manifest = json.loads((source / "package.json").read_text(encoding="utf-8-sig"))
    original = manifest["version"]
    manifest["version"] = version
    manifest.setdefault("dependencies", {})["com.geurts.gameforge." + dependency] = minimum
    with tarfile.open(destination, "w:gz") as archive:
        for path in sorted(source.rglob("*")):
            if not path.is_file():
                continue
            data = path.read_bytes()
            relative = path.relative_to(source).as_posix()
            if any(part.startswith(".") for part in path.relative_to(source).parts):
                continue
            if relative == "package.json":
                data = (json.dumps(manifest, indent=2) + "\n").encode()
            elif relative in ("Runtime/BrickHost.cs", "Runtime/DiagnosticsBrick.cs"):
                data = data.replace(f'public string Version => "{original}"'.encode(), f'public string Version => "{version}"'.encode())
            entry = tarfile.TarInfo("package/" + relative)
            entry.size = len(data)
            # Unity's fast import scan compares timestamps/lengths. Equal-sized version edits must have distinct times.
            entry.mtime = 1700000000 + int(hashlib.sha256(data).hexdigest()[:6], 16)
            archive.addfile(entry, io.BytesIO(data))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", required=True)
    parser.add_argument("--god-source", required=True, help="Explicit standalone Geurts God package source (repository root containing package.json).")
    parser.add_argument("--diagnostics-source", required=True, help="Explicit standalone Geurts Diagnostics package source (never vendor assets).")
    args = parser.parse_args()
    output = pathlib.Path(args.output).resolve()
    output.mkdir(parents=True, exist_ok=True)
    catalogue = {"schemaVersion": 1, "bricks": []}
    for short, versions, dependency, minimum in [
        ("god", ["0.1.0", "0.1.1"], "documentation", "0.5.0"),
        ("diagnostics", ["0.2.0", "0.2.1", "0.2.2"], "god", "0.1.0"),
    ]:
        identity = "com.geurts.gameforge." + short
        source = pathlib.Path(args.diagnostics_source if short == "diagnostics" else args.god_source).resolve()
        manifest = json.loads((source / "package.json").read_text(encoding="utf-8-sig"))
        if manifest.get("name") != identity:
            raise ValueError("Fixture source identity mismatch: " + str(source))
        for version in versions:
            package(source, output / f"{short}-{version}.tgz", version, dependency, minimum)
        catalogue["bricks"].append({
            "id": identity, "name": manifest["displayName"], "description": manifest["description"],
            "website": "https://github.com/Geurtsy/" + identity, "version": versions[-1],
            "released": True, "developmentOnly": True, "sourceKind": "tarball",
            "source": "file:" + (output / f"{short}-{versions[-1]}.tgz").as_posix(),
            "minimumUnity": "6000.3", "maximumUnity": "6000.3",
            "requiredTools": ["Odin Inspector", "Quantum Console"],
            "dependencies": [{"id": "com.geurts.gameforge." + dependency, "minimumVersion": minimum}],
        })
    (output / "catalogue.json").write_text(json.dumps(catalogue, indent=2) + "\n", encoding="utf-8")
    print("Created five private package archives and a local test catalogue in " + str(output))


if __name__ == "__main__":
    main()
