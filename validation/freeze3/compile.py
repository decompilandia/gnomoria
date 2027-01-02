#!/usr/bin/env python3
"""Compiler verification when the sandbox cannot run MSBuild's Process APIs.

This compiles optimized desktop and Android managed assemblies from source.
It does not run Android packaging, linking, AOT, signing or graphical tests.
All inputs are installed SDK/reference packs and the project's cached packages.
"""
import os
from pathlib import Path
import subprocess

ROOT = Path(__file__).resolve().parents[2]
OUT = Path(__file__).resolve().parent / "artifacts"
DOTNET = Path(os.environ.get("DOTNET_ROOT", "/home/hatch/workspace/tools/dotnet"))
CSC = DOTNET / "sdk/8.0.428/Roslyn/bincore/csc.dll"
PACKAGES = Path("/home/hatch/.nuget/packages")
REFS = sorted((DOTNET / "packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0").glob("*.dll"))
ANDROID_REFS = sorted((DOTNET / "packs/Microsoft.Android.Ref.34/34.0.154/ref/net8.0").glob("*.dll"))


def sources(directory):
    return sorted(p for p in (ROOT / directory).rglob("*.cs")
                  if not {"obj", "bin"}.intersection(p.relative_to(ROOT / directory).parts))


def compile_assembly(name, files, refs, defines, target="library"):
    destination = OUT / name
    destination.parent.mkdir(parents=True, exist_ok=True)
    args = ["-nologo", "-nostdlib+", "-langversion:latest", "-unsafe+",
            "-nullable:disable", "-optimize+", "-warn:0", f"-target:{target}",
            f"-define:{defines}", f"-out:{destination}"]
    args += [f"-r:{p}" for p in refs]
    args += [str(p) for p in files]
    response = destination.with_suffix(".rsp")
    response.write_text("\n".join('"' + p + '"' for p in args) + "\n")
    result = subprocess.run([str(DOTNET / "dotnet"), str(CSC), "-noconfig", "@" + str(response)],
                            cwd=ROOT, text=True, capture_output=True, timeout=180)
    destination.with_suffix(".compile.log").write_text(result.stdout + result.stderr)
    print(f"{name}: exit={result.returncode}", flush=True)
    if result.returncode:
        print(result.stdout + result.stderr, flush=True)
        raise SystemExit(result.returncode)
    return destination


def main():
    for android in (False, True):
        flavor = "android" if android else "desktop"
        package = "android" if android else "desktopgl"
        framework = "net8.0-android34.0" if android else "net8.0"
        monogame = PACKAGES / f"monogame.framework.{package}/3.8.2.1105/lib/{framework}/MonoGame.Framework.dll"
        refs = REFS + (ANDROID_REFS if android else []) + [monogame]
        defines = "TRACE;RELEASE;NET8_0;NET8_0_OR_GREATER" + (";ANDROID" if android else "")
        library = compile_assembly(f"{flavor}/gnomorialib.dll", sources("gnomorialib"), refs, defines)
        vorbis = PACKAGES / "nvorbis/0.10.4/lib/netstandard2.0/NVorbis.dll"
        files = sources("Gnomoria")
        if android:
            files = [p for p in files if p != ROOT / "Gnomoria/Game/Program.cs"]
            files += sources("Gnomoria.Android")
        compile_assembly(f"{flavor}/Gnomoria.dll", files, refs + [library, vorbis], defines,
                         "library" if android else "exe")


if __name__ == "__main__":
    main()
