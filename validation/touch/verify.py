#!/usr/bin/env python3
"""Real Android C# paths with desktop MonoGame; no device, rendering or APK.

Only Android display constants and Activity lifecycle events are stubbed.
Map, input, UI model, construction data and JobBoard are production classes.
"""
import argparse
import importlib.util
import json
import shutil
import subprocess
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--reuse', action='store_true', help='reuse compiled headless game')
    args = parser.parse_args()
    spec = importlib.util.spec_from_file_location('compiler', ROOT / 'validation/freeze3/compile.py')
    c = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(c)
    c.OUT = HERE / 'artifacts'
    framework = c.PACKAGES / 'monogame.framework.desktopgl/3.8.2.1105/lib/net8.0/MonoGame.Framework.dll'
    vorbis = c.PACKAGES / 'nvorbis/0.10.4/lib/netstandard2.0/NVorbis.dll'
    game = c.OUT / 'headless/Gnomoria.dll'
    library = c.OUT / 'headless/gnomorialib.dll'
    if not args.reuse:
        c.compile_assembly('headless/gnomorialib.dll', c.sources('gnomorialib'), c.REFS + [framework], 'TRACE;RELEASE')
        c.compile_assembly('headless/Gnomoria.dll',
                           [p for p in c.sources('Gnomoria') if p != ROOT / 'Gnomoria/Game/Program.cs'] + [HERE / 'HeadlessPlatform.cs'],
                           c.REFS + [framework, library, vorbis], 'TRACE;RELEASE;NET8_0;NET8_0_OR_GREATER;ANDROID')
    executable = c.compile_assembly('headless/Regression.dll', [HERE / 'Regression.cs'],
                                    c.REFS + [framework, library, game], 'TRACE;RELEASE', 'exe')
    for dependency in (framework, vorbis):
        shutil.copyfile(dependency, executable.parent / dependency.name)
    executable.with_suffix('.runtimeconfig.json').write_text(json.dumps({'runtimeOptions': {
        'tfm': 'net8.0', 'framework': {'name': 'Microsoft.NETCore.App', 'version': '8.0.34'}}}))
    result = subprocess.run([str(c.DOTNET / 'dotnet'), str(executable), str(ROOT / 'Gnomoria/bin/Debug/net8.0/Content')],
                            cwd=ROOT, text=True, capture_output=True, timeout=90)
    print(result.stdout + result.stderr, flush=True)
    (HERE / 'results/regression.log').write_text(result.stdout + result.stderr)
    cases = [line for line in result.stdout.splitlines() if line.startswith(('PASS ', 'FAIL '))]
    (HERE / 'results/summary.json').write_text(json.dumps({
        'exit': result.returncode, 'passed': sum(line.startswith('PASS ') for line in cases),
        'failed': [line for line in cases if line.startswith('FAIL ')],
        'rendered': False, 'android_device': False, 'apk_built': False}, indent=2) + '\n')
    raise SystemExit(result.returncode)


if __name__ == '__main__':
    main()
