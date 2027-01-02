#!/usr/bin/env python3
"""Record official Release build attempts, with RAM prewarm beforehand."""
import json
import os
from pathlib import Path
import subprocess
import shutil
import time
from compile import ROOT, OUT, DOTNET

OUT.mkdir(parents=True, exist_ok=True)
(OUT / "tmp").mkdir(exist_ok=True)
env = os.environ.copy()
env.update({
    "DOTNET_ROOT": str(DOTNET),
    "PATH": str(DOTNET) + ":" + env["PATH"],
    "JAVA_HOME": "/home/hatch/.local/share/esenho-android-tools/jdk17",
    "ANDROID_HOME": "/home/hatch/.local/share/esenho-android-tools/android-sdk",
    # The requested tools/tmp directory is read-only inside the sandbox.
    "TMPDIR": str(OUT / "tmp"),
    "DOTNET_CLI_TELEMETRY_OPTOUT": "1",
    "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1",
    "DOTNET_CLI_USE_MSBUILD_SERVER": "0",
})
commands = [
    ("prewarm", ["python3", "/home/hatch/workspace/tools/prewarm-ram.py"], 120),
    ("desktop-release", [str(DOTNET / "dotnet"), "build", "Gnomoria/Gnomoria.csproj",
                         "-c", "Release", "--no-restore", "-p:UseSharedCompilation=false", "-m:1"], 300),
    ("android-release", [str(DOTNET / "dotnet"), "build", "Gnomoria.Android/Gnomoria.Android.csproj",
                         "-c", "Release", "--no-restore", "-t:SignAndroidPackage",
                         "-p:UseSharedCompilation=false", "-p:RuntimeIdentifier=android-arm64",
                         "-p:AndroidPackageFormats=apk", "-m:1"], 600),
]
report = []
passed = {}
for name, command, timeout in commands:
    started = time.monotonic()
    try:
        result = subprocess.run(command, cwd=ROOT, env=env, capture_output=True,
                                text=True, timeout=timeout)
        output, code = result.stdout + result.stderr, result.returncode
    except subprocess.TimeoutExpired as ex:
        output = str(ex)
        code = 124
    (OUT / (name + ".log")).write_text(output)
    item = {"name": name, "command": command, "exit": code,
            "seconds": round(time.monotonic() - started, 2)}
    report.append(item)
    print(json.dumps(item), flush=True)
    if code != 0 and name.endswith("-release"):
        # Bypass only CLI startup, preserving the normal MSBuild targets.
        project = command[2]
        direct = [str(DOTNET / "dotnet"), str(DOTNET / "sdk/8.0.428/MSBuild.dll"),
                  project, "-p:Configuration=Release", "-p:UseSharedCompilation=false",
                  "-m:1", "-nr:false"]
        direct += (["-t:SignAndroidPackage", "-p:RuntimeIdentifier=android-arm64",
                    "-p:AndroidPackageFormats=apk"] if name == "android-release" else ["-t:Build"])
        direct_started = time.monotonic()
        try:
            result = subprocess.run(direct, cwd=ROOT, env=env, capture_output=True,
                                    text=True, timeout=timeout)
            code = result.returncode
            output = result.stdout + result.stderr
        except subprocess.TimeoutExpired as ex:
            output, code = str(ex), 124
        (OUT / (name + "-msbuild.log")).write_text(output)
        item = {"name": name + "-msbuild", "command": direct, "exit": code,
                "seconds": round(time.monotonic() - direct_started, 2)}
        report.append(item)
        print(json.dumps(item), flush=True)
    passed[name] = code == 0
    (OUT / "release-builds.json").write_text(json.dumps(report, indent=2) + "\n")

if passed.get("android-release"):
    # Never publish a cached APK after a failed build.
    source = ROOT / "Gnomoria.Android/bin/Release/net8.0-android/android-arm64/com.robotronic.gnomoria-Signed.apk"
    import xml.etree.ElementTree as ET
    version = ET.parse(ROOT / "Gnomoria.Android/Gnomoria.Android.csproj").findtext(".//ApplicationDisplayVersion")
    target = ROOT / "validation" / f"gnomoria-v{version}-arm64.apk"
    shutil.copy2(source, target)
    print(f"APK: {target}", flush=True)

raise SystemExit(0 if all(passed.values()) else 1)
