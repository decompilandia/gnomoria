#!/usr/bin/env python3
"""Audio regressions using production classes and a playback double; no audio is rendered.

Run `python3 validation/audio-a15/verify.py --compile` to also compile full managed
desktop/Android assemblies. Does not build/sign an APK or exercise native OpenAL.
"""
import argparse
import importlib.util
import json
from pathlib import Path
import shutil
import subprocess
import zipfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
BASE = "4648ce6"
SOURCES = ["Gnomoria/Game/AudioManager.cs", "Gnomoria/Game/SFXEvent.cs",
           "Gnomoria/IrrKlang/ISound.cs", "Gnomoria/IrrKlang/ISoundEngine.cs"]


def runtime(executable, compiler, dependencies=()):
    for source in dependencies:
        shutil.copyfile(source, executable.parent / source.name)
    executable.with_suffix(".runtimeconfig.json").write_text(json.dumps({
        "runtimeOptions": {"tfm": "net8.0", "framework": {
            "name": "Microsoft.NETCore.App", "version": "8.0.34"}}}))
    return [str(compiler.DOTNET / "dotnet"), str(executable)]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compile", action="store_true")
    args = parser.parse_args()
    spec = importlib.util.spec_from_file_location("compiler", ROOT / "validation/freeze3/compile.py")
    compiler = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(compiler)
    compiler.OUT = HERE / "artifacts"
    results = HERE / "results"
    results.mkdir(parents=True, exist_ok=True)
    framework = compiler.PACKAGES / "monogame.framework.desktopgl/3.8.2.1105/lib/net8.0/MonoGame.Framework.dll"
    if args.compile:
        compiler.main()

    summary = {"baseline": BASE, "native_audio_exercised": False, "apk_built": False}
    for baseline in (True, False):
        flavor = "before" if baseline else "after"
        directory = compiler.OUT / flavor
        directory.mkdir(parents=True, exist_ok=True)
        files = []
        for name in SOURCES:
            if baseline:
                source = directory / Path(name).name
                source.write_bytes(subprocess.check_output(["git", "show", BASE + ":" + name], cwd=ROOT, timeout=15))
            else:
                source = ROOT / name
            files.append(source)
        files += [ROOT / "gnomorialib/GameLibrary/SFXEventDef.cs", ROOT / "Gnomoria/Game/Music.cs",
                  ROOT / "Gnomoria/Platform/GamePaths.cs", HERE / "AudioStubs.cs", HERE / "Regression.cs"]
        executable = compiler.compile_assembly(flavor + "/Regression.dll", files,
                                               compiler.REFS + [framework], "TRACE;RELEASE", "exe")
        completed = subprocess.run(runtime(executable, compiler, [framework]) + [str(directory / "content")],
                                   cwd=ROOT, capture_output=True, text=True, timeout=45)
        output = completed.stdout + completed.stderr
        (results / (flavor + ".log")).write_text(output)
        cases = [line for line in output.splitlines() if line.startswith(("PASS ", "FAIL "))]
        summary[flavor] = {"exit": completed.returncode,
                           "passed": sum(line.startswith("PASS ") for line in cases),
                           "failed": [line for line in cases if line.startswith("FAIL ")]}
        print(flavor, json.dumps(summary[flavor]), flush=True)
        if (baseline and completed.returncode != 1) or (not baseline and completed.returncode != 0) or len(cases) != 31:
            (results / "summary.json").write_text(json.dumps(summary, indent=2) + "\n")
            raise SystemExit("Unexpected regression result (expected 31 cases)")

    library = compiler.compile_assembly("audit/gnomorialib.dll", compiler.sources("gnomorialib"),
                                        compiler.REFS + [framework], "TRACE;RELEASE")
    executable = compiler.compile_assembly("audit/AuditContent.dll", [HERE / "AuditContent.cs"],
                                           compiler.REFS + [framework, library], "TRACE;RELEASE", "exe")
    completed = subprocess.run(runtime(executable, compiler, [framework]) +
                               [str(ROOT / "Gnomoria/bin/Debug/net8.0/Content")],
                               cwd=ROOT, capture_output=True, text=True, timeout=45)
    if completed.returncode:
        raise SystemExit(completed.stdout + completed.stderr)
    (results / "content-events.json").write_text(completed.stdout)
    events = json.loads(completed.stdout)
    summary["content"] = {"events": len(events),
                          "intro_only": [e["ID"] for e in events if e["IntroList"] and not e["Loop"] and not e["ShuffeList"]],
                          "missing_local": [e for e in events if e["missing"]],
                          "empty_events": [e["ID"] for e in events if not e["IntroList"] and not e["Loop"] and not e["ShuffeList"]]}
    apk = ROOT.parent / "gnomoria-v0.7.2-arm64.apk"
    if apk.exists():
        with zipfile.ZipFile(apk) as archive:
            names = set(archive.namelist())
        referenced = {name for e in events for name in e["IntroList"] + e["ShuffeList"] + ([e["Loop"]] if e["Loop"] else [])}
        summary["content"]["missing_in_delivered_apk"] = sorted(
            name for name in referenced if "assets/Content/Audio/SFX/" + name + ".wav" not in names)
    (results / "summary.json").write_text(json.dumps(summary, indent=2) + "\n")
    print("content", json.dumps(summary["content"]), flush=True)
    if summary["content"]["missing_local"] or summary["content"].get("missing_in_delivered_apk"):
        raise SystemExit("Missing referenced assets")


if __name__ == "__main__":
    main()
