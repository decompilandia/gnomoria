#!/usr/bin/env python3
"""Check Makefile staging without running the Android SDK or producing a real APK."""
from pathlib import Path
import datetime
import hashlib
import json
import shutil
import subprocess
import tempfile
import xml.etree.ElementTree as ET
import zipfile

ROOT = Path(__file__).resolve().parents[2]
OUT = Path(__file__).resolve().parent / 'results'


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    checks = []

    def check(name, condition):
        checks.append({'name': name, 'passed': bool(condition)})
        if not condition:
            raise AssertionError(name)

    with tempfile.TemporaryDirectory(prefix='gnomoria build ') as tmp:
        repo = Path(tmp)
        shutil.copy2(ROOT / 'Makefile', repo / 'Makefile')
        (repo / 'Gnomoria').mkdir()
        (repo / 'Gnomoria/Content-src').symlink_to(ROOT / 'Gnomoria/Content-src', target_is_directory=True)
        content = repo / 'Original Content'
        for directory in ('Data', 'Audio', 'Sprites', 'UI'):
            (content / directory).mkdir(parents=True)
            (content / directory / 'fixture.txt').write_text(directory)
        (content / 'PartialTint.xnb').write_text('original shader')
        (content / 'UI/MobileMenuPreview.png').write_text('original preview')
        (content / 'Fonts').mkdir()
        (content / 'Fonts/custom.txt').write_text('custom font')
        fake = repo / 'dotnet-fake'
        fake.write_text('''#!/usr/bin/env python3
import pathlib, sys
pathlib.Path('dotnet-args.txt').write_text('\\n'.join(sys.argv[1:]))
if pathlib.Path('fail-build').exists(): sys.exit(23)
apk = pathlib.Path('Gnomoria.Android/bin/Release/net8.0-android/android-arm64/com.robotronic.gnomoria-Signed.apk')
apk.parent.mkdir(parents=True, exist_ok=True)
apk.write_bytes(b'simulated-package')
''')
        fake.chmod(0o755)
        args = ['make', 'android', f'CONTENT={content}', f'DOTNET={fake}', f'DIST={repo / "Output APK"}']

        def run(command):
            return subprocess.run(command, cwd=repo, capture_output=True, text=True, timeout=30)

        result = run(args)
        (OUT / 'make-simulated.log').write_text(result.stdout + result.stderr)
        check('Content, DOTNET and DIST paths with spaces (simulated SDK)', result.returncode == 0)
        stage = repo / 'Gnomoria.Android/obj/make-content'
        check('base files preserved', (stage / 'Data/fixture.txt').read_text() == 'Data'
              and (stage / 'Fonts/custom.txt').read_text() == 'custom font')
        check('shader and mobile UI override base assets',
              (stage / 'PartialTint.xnb').read_bytes() == (ROOT / 'Gnomoria/Content-src/PartialTint.xnb').read_bytes()
              and (stage / 'UI/MobileMenuPreview.png').read_bytes()
              == (ROOT / 'Gnomoria/Content-src/UI/MobileMenuPreview.png').read_bytes())
        check('mobile fonts copied', (stage / 'Fonts/NotoSans-Atlas.png').is_file()
              and (stage / 'Fonts/NotoSans-Metrics.tsv').is_file())
        check('absolute staging property reaches build',
              f'-p:GnomoriaContentDir={stage}' in (repo / 'dotnet-args.txt').read_text().splitlines())
        package = repo / 'Output APK/gnomoria-arm64.apk'
        check('successful SDK copies package', package.read_bytes() == b'simulated-package')
        (stage / 'obsolete.asset').write_text('stale')
        (content / 'Data/fixture.txt').unlink()
        result = run(args)
        check('repeated staging removes obsolete assets', result.returncode == 0
              and not (stage / 'obsolete.asset').exists() and not (stage / 'Data/fixture.txt').exists())
        (repo / 'dotnet-args.txt').unlink()
        (stage / 'preserve.marker').touch()
        result = run(args + [f'CONTENT={repo / "Missing Content"}'])
        check('invalid Content fails before SDK and preserves staging', result.returncode != 0
              and not (repo / 'dotnet-args.txt').exists() and (stage / 'preserve.marker').exists())
        (repo / 'fail-build').touch()
        package.write_bytes(b'previous-delivery')
        result = run(args)
        check('failed SDK does not publish cached APK', result.returncode != 0
              and package.read_bytes() == b'previous-delivery')

    project = ET.parse(ROOT / 'Gnomoria.Android/Gnomoria.Android.csproj')
    check('project XML valid and AndroidAsset uses property',
          project.find('.//AndroidAsset').attrib['Include'] == '$(GnomoriaContentDir)/**/*')
    result = subprocess.run(['make', 'android-content'], cwd=ROOT, capture_output=True, text=True, timeout=30)
    (OUT / 'make-content.log').write_text(result.stdout + result.stderr)
    check('real Content staging succeeds', result.returncode == 0)
    stage = ROOT / 'Gnomoria.Android/obj/make-content'
    local = {p.relative_to(stage).as_posix(): hashlib.sha256(p.read_bytes()).hexdigest()
             for p in stage.rglob('*') if p.is_file()}
    apk = ROOT.parent / 'gnomoria-v0.7.3-arm64.apk'
    comparison = {'apk_available': apk.is_file()}
    if apk.is_file():
        with zipfile.ZipFile(apk) as archive:
            assets = {n.removeprefix('assets/Content/'): hashlib.sha256(archive.read(n)).hexdigest()
                      for n in archive.namelist() if n.startswith('assets/Content/') and not n.endswith('/')}
        check('all delivered APK assets match real staging byte for byte',
              bool(assets) and all(local.get(k) == v for k, v in assets.items()))
        comparison.update({'delivered_apk_content_files': len(assets),
                           'stage_extras': sorted(local.keys() - assets.keys()),
                           'apk_sha256': hashlib.sha256(apk.read_bytes()).hexdigest()})
    report = {'checked_utc': datetime.datetime.now(datetime.timezone.utc).isoformat(),
              'checks': checks, 'passed': len(checks), 'failed': 0,
              'real_stage_files': len(local), 'apk_comparison': comparison,
              'release_build_run': False, 'msbuild_asset_evaluation_run': False,
              'android_device_used': False,
              'note': 'SDK simulated for orchestration checks; real assets compared by SHA-256. No real APK built or changed.'}
    (OUT / 'verification.json').write_text(json.dumps(report, indent=2) + '\n')
    print(json.dumps(report, indent=2))


if __name__ == '__main__':
    main()
