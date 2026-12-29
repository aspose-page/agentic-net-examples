#!/usr/bin/env python3
"""Build and run C# examples against the Aspose.Page version in index.json.

    python .github/scripts/validate_examples.py --base <sha> --head <sha>
    python .github/scripts/validate_examples.py --all
    python .github/scripts/validate_examples.py brushes/some-example.cs ...

Each example is a single-file console app. It is copied into one shared
project as Program.cs, built, then run from a fresh directory holding a copy
of data/ (the sample inputs examples read as data/sample.<ext>). An example
passes when it builds and its run exits 0 within the time limit.

Without a licence (ASPOSE_LICENSE_PATH unset) examples run in Aspose's
evaluation mode, which caps a page or composite element at four children and
throws on the fifth. A run stopped only by that cap is reported as
*evaluation-limited*: a warning and its own summary section, not a failure.
A build error or any other runtime error still fails. Set REQUIRE_LICENSE=1 to
refuse to run at all without a licence.

A licence that Aspose.Page rejects -- typically one whose subscription ended
before this package version was released -- is not a crash: the example goes
on in evaluation mode, exactly as without a licence, and the run is reported
as *evaluation mode (licence rejected)*.

Some examples fail in evaluation mode with an error that does not name it.
They are listed in .github/known-evaluation-failures.txt. Without a licence in
effect, a run of a listed example that fails is reported as a *known
evaluation-mode failure*, under its own heading, not as a failure. With a
licence in effect the list is ignored.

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
KNOWN_FAILURES = ".github/known-evaluation-failures.txt"

# Aspose.Page's evaluation-mode limit, as 26.9.0 words it:
#   System.IndexOutOfRangeException: 4 elements maximum (for any page or
#   composite element children collection) can be added or accessed in
#   evaluation mode.
#
# and, for Type 1 and Type 3 font conversion, which evaluation mode refuses
# outright:
#   Aspose.Page.EPS.PsConverterException: Unlicensed product doesn't allow
#   converting fonts.
EVALUATION_LIMITS = ("in evaluation mode", "Unlicensed product doesn't allow")

PASSED, LIMITED, FAILED = "ok", "evaluation-limited", "failed"
KNOWN = "known evaluation-mode failure"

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
# verified the examples. Without one the example runs in evaluation mode; see
# EVALUATION_LIMITS. A rejected licence is caught and announced on stderr with
# LICENSE_REJECTED: left uncaught it would fail the module initialiser, and so
# every example, before the example's own code ran.
LICENSE_REJECTED = "[license-bootstrap] licence rejected:"

BOOTSTRAP = """using System;
using System.IO;
using System.Runtime.CompilerServices;

internal static class LicenseBootstrap
{
    [ModuleInitializer]
    internal static void Initialize()
    {
        var path = Environment.GetEnvironmentVariable("ASPOSE_LICENSE_PATH");
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            return;
        try
        {
            new Aspose.Page.License().SetLicense(path);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("LICENSE_REJECTED " + ex.Message);
        }
    }
}
""".replace("LICENSE_REJECTED", LICENSE_REJECTED)

# Set once any run reports a rejected licence; the summary then says so.
licence_rejected = False


def known_failures() -> frozenset[str]:
    """Examples listed as failing in evaluation mode for a reason it does not name."""
    path = ROOT / KNOWN_FAILURES
    if not path.is_file():
        return frozenset()
    lines = path.read_text(encoding="utf-8").splitlines()
    return frozenset(s for line in lines if (s := line.strip()) and not s.startswith("#"))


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


def classify(returncode: int, output: str, licensed: bool) -> str:
    """Pass, fail, or evaluation-limited -- never a silent pass.

    Only an unlicensed run can be evaluation-limited, and only when Aspose's
    own limit message appears. An example that catches the exception and
    exits 0 is still limited: its output is incomplete.
    """
    if not licensed and any(limit in output for limit in EVALUATION_LIMITS):
        return LIMITED
    return PASSED if returncode == 0 else FAILED


def run(licensed: bool) -> tuple[str, str]:
    global licence_rejected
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
        return FAILED, f"did not finish within {RUN_TIMEOUT}s"
    output = f"{result.stdout}\n{result.stderr}"
    if licensed and LICENSE_REJECTED in result.stderr:
        licence_rejected = True
        licensed = False
    status = classify(result.returncode, output, licensed)
    if status == PASSED:
        return status, ""
    if status == LIMITED:
        limit = next(
            line for line in output.splitlines() if any(m in line for m in EVALUATION_LIMITS)
        )
        return status, limit.strip()
    tail = (result.stderr or result.stdout).strip().splitlines()[-15:]
    return status, f"exit code {result.returncode}\n" + "\n".join(tail)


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
    licensed = bool(licence and Path(licence).is_file())
    if not licensed:
        message = (
            "No Aspose licence (ASPOSE_LICENSE_PATH): running in evaluation mode. "
            "Examples that exceed its four-element cap are reported as evaluation-limited."
        )
        if os.environ.get("REQUIRE_LICENSE") == "1":
            print(f"::error::{message}")
            summary(["## Example validation", "", f"**Not run:** {message}"])
            return 1
        print(f"::notice::{message}")
    mode = "licensed" if licensed else "evaluation mode (no licence)"

    index = json.loads((ROOT / "index.json").read_text(encoding="utf-8"))
    version = index["package_version"]
    package = index.get("package", "Aspose.Page")
    print(f"Checking {len(files)} example(s) against {package} {version}")
    prepare(index)

    failures: list[tuple[str, str, str]] = []
    limited: list[tuple[str, str]] = []
    known: list[tuple[str, str]] = []
    listed = known_failures()
    started = time.monotonic()
    for n, name in enumerate(files, 1):
        built, detail = build(ROOT / name)
        stage, status = "build", PASSED if built else FAILED
        if built:
            stage = "run"
            status, detail = run(licensed)
            in_effect = licensed and not licence_rejected
            if status == FAILED and name in listed and not in_effect:
                status = KNOWN
        mark = {PASSED: "ok  ", LIMITED: "EVAL", KNOWN: "KNWN", FAILED: "FAIL"}[status]
        print(f"[{n}/{len(files)}] {mark} {name}" + ("" if status == PASSED else f" ({stage})"))
        if status == LIMITED:
            limited.append((name, detail))
            print(f"::warning file={name}::evaluation-limited: {detail}")
        elif status == KNOWN:
            error = next((ln for ln in detail.splitlines() if "Exception" in ln), "")
            known.append((name, error.strip()))
            print(f"::warning file={name}::known evaluation-mode failure: {error.strip()}")
        elif status == FAILED:
            failures.append((name, stage, detail))
            first = detail.splitlines()[0] if detail else ""
            print(f"::error file={name}::{stage} failed: {first}")
            if detail:
                print(detail)

    if licence_rejected:
        mode = "evaluation mode (licence rejected)"
        print(
            f"::warning::The Aspose licence was rejected by {package} {version}: "
            "examples ran in evaluation mode."
        )
    passed = len(files) - len(failures) - len(limited) - len(known)
    minutes = (time.monotonic() - started) / 60
    print(
        f"\n{passed} passed, {len(limited)} evaluation-limited, "
        f"{len(known)} known evaluation-mode failures, {len(failures)} failed "
        f"of {len(files)} in {minutes:.1f} min, {mode}"
    )
    lines = [
        "## Example validation",
        "",
        f"**Aspose.Page {version}** on `{sys.platform}`, **{mode}**: "
        f"**{passed}/{len(files)}** built and ran"
        + (f", **{len(limited)}** stopped by the evaluation limit" if limited else "")
        + (f", **{len(known)}** known evaluation-mode failures" if known else "")
        + (f", **{len(failures)}** failed" if failures else "")
        + f" ({minutes:.1f} min).",
    ]
    if limited:
        lines += [
            "",
            f"### Evaluation-limited ({len(limited)})",
            "",
            "Built, and ran until Aspose's evaluation-mode cap stopped them. Not a failure, "
            "but not fully verified: their output was not produced in full.",
            "",
            *[f"- `{name}`" for name, _ in limited],
        ]
    if known:
        lines += [
            "",
            f"### Known evaluation-mode failures ({len(known)})",
            "",
            "Listed in `.github/known-evaluation-failures.txt`: they fail in evaluation mode "
            "with an error that does not name it, and pass with a licence. Not verified by "
            "this run.",
            "",
            *[f"- `{name}`: {error}" for name, error in known],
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
    if licence_rejected and os.environ.get("REQUIRE_LICENSE") == "1":
        rejected = f"REQUIRE_LICENSE=1 and {package} {version} rejected the licence."
        lines += ["", f"**Failed:** {rejected}"]
        summary(lines)
        return 1
    summary(lines)
    return 1 if failures else 0


if __name__ == "__main__":
    raise SystemExit(main())
