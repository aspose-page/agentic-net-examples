#!/usr/bin/env python3
"""Build and run C# examples against the Aspose.Page version in index.json.

    python .github/scripts/validate_examples.py --base <sha> --head <sha>
    python .github/scripts/validate_examples.py --all
    python .github/scripts/validate_examples.py brushes/some-example.cs ...

Each example is a single-file console app. It is copied into one shared
project as Program.cs, built, then run from a fresh directory holding a copy
of data/ (the sample inputs examples read as data/sample.<ext>). An example
passes when it builds and its run exits 0 within the time limit.

With --base/--head only the .cs files the pull request adds or modifies are
checked, unless the PR changes the build environment (index.json, data/, this
script or the workflow), in which case every example is checked.

Written for GitHub Actions (annotations, step summary) but runs anywhere the
.NET SDK and Python 3 are installed.
"""

from __future__ import annotations

import argparse
import json
import os
import shutil
import subprocess
import sys
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
BUILD = ROOT / ".build"
PROJECT = "Example"
RUN_TIMEOUT = int(os.environ.get("RUN_TIMEOUT", "120"))
# A change to any of these can change the result of every example.
ENVIRONMENT = ("index.json", "data/", ".github/")

CSPROJ = """<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>{tfm}</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>disable</Nullable>
    <AssemblyName>{project}</AssemblyName>
    <TreatWarningsAsErrors>false</TreatWarningsAsErrors>
    <NoWarn>CS0168;CS0219;CS1591</NoWarn>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="{package}" Version="{version}" />
  </ItemGroup>
</Project>
"""

# Applies the licence ASPOSE_LICENSE_PATH points at, the same way the generator
# verified the examples. Evaluation mode is not enough to judge an example: it
# caps a page or canvas at four children and throws on the fifth, so correct
# examples would fail.
BOOTSTRAP = """using System;
using System.IO;
using System.Runtime.CompilerServices;

internal static class LicenseBootstrap
{
    [ModuleInitializer]
    internal static void Initialize()
    {
        var path = Environment.GetEnvironmentVariable("ASPOSE_LICENSE_PATH");
        if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            new Aspose.Page.License().SetLicense(path);
    }
}
"""


def git(*args: str) -> str:
    return subprocess.run(
        ["git", *args], cwd=ROOT, check=True, capture_output=True, text=True
    ).stdout


def all_examples() -> list[str]:
    return sorted(
        p.relative_to(ROOT).as_posix()
        for p in ROOT.glob("*/*.cs")
        if not p.parts[len(ROOT.parts)].startswith(".")
    )


def changed_examples(base: str, head: str) -> list[str]:
    merge_base = git("merge-base", base, head).strip()
    changed = git("diff", "--name-only", "--diff-filter=AM", merge_base, head).splitlines()
    touched = [p for p in changed if p.startswith(ENVIRONMENT)]
    if touched:
        print(f"Build environment changed ({', '.join(touched[:5])}): checking every example")
        return all_examples()
    return sorted(p for p in changed if p.endswith(".cs") and p.count("/") == 1)


def prepare(index: dict[str, str]) -> None:
    BUILD.mkdir(exist_ok=True)
    (BUILD / f"{PROJECT}.csproj").write_text(
        CSPROJ.format(
            tfm=index.get("tfm", "net10.0"),
            project=PROJECT,
            package=index.get("package", "Aspose.Page"),
            version=index["package_version"],
        ),
        encoding="utf-8",
    )
    (BUILD / "LicenseBootstrap.cs").write_text(BOOTSTRAP, encoding="utf-8")
    (BUILD / "Program.cs").write_text("class Program { static void Main() {} }\n")
    subprocess.run(["dotnet", "restore", str(BUILD), "--verbosity", "quiet"], check=True)


def build(source: Path) -> tuple[bool, str]:
    shutil.copyfile(source, BUILD / "Program.cs")
    result = subprocess.run(
        ["dotnet", "build", str(BUILD), "--no-restore", "--nologo", "-v", "q", "-clp:NoSummary"],
        capture_output=True,
        text=True,
    )
    errors = [line.strip() for line in result.stdout.splitlines() if ": error " in line]
    return result.returncode == 0, "\n".join(dict.fromkeys(errors))


def run() -> tuple[bool, str]:
    workdir = BUILD / "run"
    shutil.rmtree(workdir, ignore_errors=True)
    workdir.mkdir()
    if (ROOT / "data").is_dir():
        shutil.copytree(ROOT / "data", workdir / "data")
    dll = next((BUILD / "bin").rglob(f"{PROJECT}.dll"))
    try:
        result = subprocess.run(
            ["dotnet", str(dll)],
            cwd=workdir,
            capture_output=True,
            text=True,
            timeout=RUN_TIMEOUT,
            stdin=subprocess.DEVNULL,
        )
    except subprocess.TimeoutExpired:
        return False, f"did not finish within {RUN_TIMEOUT}s"
    if result.returncode != 0:
        tail = (result.stderr or result.stdout).strip().splitlines()[-15:]
        return False, f"exit code {result.returncode}\n" + "\n".join(tail)
    return True, ""


def summary(lines: list[str]) -> None:
    path = os.environ.get("GITHUB_STEP_SUMMARY")
    if path:
        with open(path, "a", encoding="utf-8") as handle:
            handle.write("\n".join(lines) + "\n")


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__.split("\n\n")[0])
    parser.add_argument("files", nargs="*")
    parser.add_argument("--base")
    parser.add_argument("--head")
    parser.add_argument("--all", action="store_true")
    args = parser.parse_args(argv)

    if args.all:
        files = all_examples()
    elif args.base and args.head:
        files = changed_examples(args.base, args.head)
    else:
        files = sorted(args.files)
    files = [f for f in files if (ROOT / f).is_file()]
    if not files:
        print("No examples to check.")
        summary(["## Example validation", "", "No examples changed."])
        return 0

    licence = os.environ.get("ASPOSE_LICENSE_PATH", "")
    if not (licence and Path(licence).is_file()):
        message = (
            "No Aspose licence (ASPOSE_LICENSE_PATH). Evaluation mode throws on the fifth "
            "element of a page or canvas, so examples cannot be judged without one. "
            "Add the base64-encoded licence as the ASPOSE_LICENSE repository secret."
        )
        if os.environ.get("REQUIRE_LICENSE") == "1":
            print(f"::error::{message}")
            summary(["## Example validation", "", f"**Not run:** {message}"])
            return 1
        print(f"warning: {message}")

    index = json.loads((ROOT / "index.json").read_text(encoding="utf-8"))
    version = index["package_version"]
    package = index.get("package", "Aspose.Page")
    print(f"Checking {len(files)} example(s) against {package} {version}")
    prepare(index)

    failures: list[tuple[str, str, str]] = []
    started = time.monotonic()
    for n, name in enumerate(files, 1):
        ok, detail = build(ROOT / name)
        stage = "build"
        if ok:
            stage = "run"
            ok, detail = run()
        mark = "ok  " if ok else "FAIL"
        print(f"[{n}/{len(files)}] {mark} {name}" + ("" if ok else f" ({stage})"))
        if not ok:
            failures.append((name, stage, detail))
            first = detail.splitlines()[0] if detail else ""
            print(f"::error file={name}::{stage} failed: {first}")
            if detail:
                print(detail)

    passed = len(files) - len(failures)
    minutes = (time.monotonic() - started) / 60
    print(f"\n{passed}/{len(files)} passed in {minutes:.1f} min")
    lines = [
        "## Example validation",
        "",
        f"**Aspose.Page {version}** on `{sys.platform}`: "
        f"**{passed}/{len(files)}** built and ran ({minutes:.1f} min).",
    ]
    if failures:
        lines += ["", f"### Failures ({len(failures)})", ""]
        for name, stage, detail in failures:
            lines += [
                f"<details><summary><code>{name}</code> ({stage})</summary>",
                "",
                "```",
                detail,
                "```",
                "</details>",
                "",
            ]
    summary(lines)
    return 1 if failures else 0


if __name__ == "__main__":
    raise SystemExit(main())
