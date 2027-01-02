#!/usr/bin/env python3
"""Capture the installed MonoGame Android lifecycle and GL reset code as IL."""
import json
import subprocess
from compile import ROOT, OUT, DOTNET, REFS, PACKAGES, compile_assembly

executable = compile_assembly("inspect/InspectIL.dll", [ROOT / "validation/freeze3/InspectIL.cs"],
                              REFS, "TRACE;RELEASE", "exe")
executable.with_suffix(".runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {
    "tfm": "net8.0", "framework": {"name": "Microsoft.NETCore.App", "version": "8.0.34"}}}))
framework = PACKAGES / "monogame.framework.android/3.8.2.1105/lib/net8.0-android34.0/MonoGame.Framework.dll"
filters = [
    "AndroidGameActivity::.ctor", "AndroidGameActivity::OnPause", "AndroidGameActivity::OnResume",
    "AndroidGameWindow::OnUpdateFrame", "ContextSetInternal", "ContextLostInternal",
    "Texture::PlatformGraphicsDeviceResetting", "Texture2D::PlatformSetData",
    "AndroidGamePlatform::Present", "MonoGameAndroidGameView::SwapBuffers", "Game::EndDraw",
]
result = subprocess.run([str(DOTNET / "dotnet"), str(executable), str(framework)] + filters,
                        cwd=ROOT, capture_output=True, text=True, timeout=30)
(OUT / "framework-il.log").write_text(result.stdout + result.stderr)
print(f"framework inspection: exit={result.returncode}, log={OUT / 'framework-il.log'}")
raise SystemExit(result.returncode)
