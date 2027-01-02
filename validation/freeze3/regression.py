#!/usr/bin/env python3
"""Run the same watchdog fault injection against base 57214ec and this tree."""
import json
import shutil
import subprocess
from compile import ROOT, OUT, DOTNET, REFS, PACKAGES, compile_assembly

FRAMEWORK = PACKAGES / "monogame.framework.desktopgl/3.8.2.1105/lib/net8.0/MonoGame.Framework.dll"
common = [ROOT / "Gnomoria/Platform/TextureBackup.cs", ROOT / "validation/freeze3/Regression.cs"]
for baseline in (True, False):
    flavor = "before" if baseline else "after"
    directory = OUT / flavor
    directory.mkdir(parents=True, exist_ok=True)
    files = []
    for name in ("Gnomoria/Game/FreezeWatchdog.cs", "Gnomoria/Platform/GameDiagnostics.cs"):
        if baseline:
            source = directory / name.split("/")[-1]
            source.write_bytes(subprocess.check_output(["git", "show", "57214ec:" + name], cwd=ROOT))
        else:
            source = ROOT / name
        files.append(source)
    executable = compile_assembly(flavor + "/Regression.dll", files + common, REFS + [FRAMEWORK], "TRACE;RELEASE", "exe")
    shutil.copyfile(FRAMEWORK, directory / FRAMEWORK.name)
    executable.with_suffix(".runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {
        "tfm": "net8.0", "framework": {"name": "Microsoft.NETCore.App", "version": "8.0.34"}}}))
    seconds = "0" if baseline else "180"
    result = subprocess.run([str(DOTNET / "dotnet"), str(executable), str(directory / "freeze.log"), seconds],
                            cwd=ROOT, capture_output=True, text=True, timeout=360)
    (directory / "result.log").write_text(result.stdout + result.stderr)
    print(result.stdout + result.stderr, flush=True)
    print(f"{flavor}: exit={result.returncode}", flush=True)
    if (baseline and result.returncode != 1) or (not baseline and result.returncode != 0):
        raise SystemExit("Unexpected regression result")
