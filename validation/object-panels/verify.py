#!/usr/bin/env python3
"""Exercise actual mobile layout/hit callbacks and simulation; replace GPU primitives only.
No pixels, device, APK, pathfinding execution or autonomous gnome AI are claimed.
"""
import argparse
import importlib.util
import json
from pathlib import Path
import shutil
import subprocess

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]


def replace_body(source, signature, body):
    start = source.index('{', source.index(signature))
    depth = 1
    end = start + 1
    while depth:
        depth += (source[end] == '{') - (source[end] == '}')
        end += 1
    return source[:start] + '{\n' + body + '\n\t}' + source[end:]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--reuse', action='store_true')
    args = parser.parse_args()
    spec = importlib.util.spec_from_file_location('compiler', ROOT / 'validation/freeze3/compile.py')
    c = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(c)
    c.OUT = HERE / 'artifacts'
    c.OUT.mkdir(parents=True, exist_ok=True)
    (HERE / 'results').mkdir(exist_ok=True)
    framework = c.PACKAGES / 'monogame.framework.desktopgl/3.8.2.1105/lib/net8.0/MonoGame.Framework.dll'
    vorbis = c.PACKAGES / 'nvorbis/0.10.4/lib/netstandard2.0/NVorbis.dll'
    game = c.OUT / 'headless/Gnomoria.dll'
    library = c.OUT / 'headless/gnomorialib.dll'
    if not args.reuse:
        source = (ROOT / 'Gnomoria/Game.GUI/Mobile/MobileCanvas.cs').read_text()
        source = source.replace('public sealed class MobileCanvas : IDisposable\n{', 'public sealed class MobileCanvas : IDisposable\n{\n public static List<(string Text, float X, float Y)> RecordedText = new();')
        for signature in ('public void Fill(', 'public void Line(', 'private void DrawRoundedCore(',
                          'public void DrawGlyph(', 'private void DrawCharacterIcon(',
                          'public void DrawAtlas(', 'public void DrawAtlasCrisp('):
            source = replace_body(source, signature, '')
        for signature in ('public void Text(string text, float x, float y, float sizePx,',
                          'public void Text(string text, float x, float y, float scale,'):
            source = replace_body(source, signature, 'RecordedText.Add((text, x, y));')
        canvas = c.OUT / 'RecordingCanvas.cs'
        canvas.write_text(source)
        c.compile_assembly('headless/gnomorialib.dll', c.sources('gnomorialib'), c.REFS + [framework], 'TRACE;RELEASE')
        files = [p for p in c.sources('Gnomoria') if p not in (ROOT / 'Gnomoria/Game/Program.cs', ROOT / 'Gnomoria/Game.GUI/Mobile/MobileCanvas.cs')]
        c.compile_assembly('headless/Gnomoria.dll', files + [canvas, ROOT / 'validation/touch/HeadlessPlatform.cs'],
                           c.REFS + [framework, library, vorbis], 'TRACE;RELEASE;NET8_0;NET8_0_OR_GREATER;ANDROID')
    fixture = c.OUT / 'TouchFixture.cs'
    fixture.write_text((ROOT / 'validation/touch/Regression.cs').read_text().replace('class Regression : IServiceProvider', 'partial class Regression : IServiceProvider').replace('static int Main(string[] args)', 'static int RunTouchSuite(string[] args)'))
    executable = c.compile_assembly('headless/ObjectRegression.dll', [fixture, HERE / 'Regression.cs'],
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
        'gpu_primitives_replaced': True, 'rendered': False, 'android_device': False,
        'autonomous_ai_or_path_execution': False, 'apk_built': False}, indent=2) + '\n')
    raise SystemExit(result.returncode)


if __name__ == '__main__':
    main()
