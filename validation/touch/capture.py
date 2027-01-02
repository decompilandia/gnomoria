#!/usr/bin/env python3
"""Capture a real Android screenshot after manually preparing a touch flow.

Does not install/start/stop the app, alter saves or overwrite earlier captures.
Requires a selected authorized device and a working adb daemon on the host.
"""
import argparse
import datetime
import json
from pathlib import Path
import struct
import subprocess
import zlib

ROOT = Path(__file__).resolve().parents[2]


def valid_png(data):
    if not data.startswith(b'\x89PNG\r\n\x1a\n'):
        return False
    cursor = 8
    chunks = []
    while cursor + 12 <= len(data):
        size = struct.unpack('>I', data[cursor:cursor + 4])[0]
        end = cursor + 12 + size
        if end > len(data):
            return False
        chunk = data[cursor + 4:cursor + 8 + size]
        if zlib.crc32(chunk) != struct.unpack('>I', data[cursor + 8 + size:end])[0]:
            return False
        chunks.append(chunk[:4])
        cursor = end
        if chunks[-1] == b'IEND':
            return cursor == len(data) and b'IHDR' in chunks and b'IDAT' in chunks
    return False


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--adb', default='adb')
    parser.add_argument('--serial', required=True)
    parser.add_argument('--name', required=True, help='capture basename, e.g. workshop-preview')
    parser.add_argument('--note', required=True, help='what the real screen demonstrates')
    args = parser.parse_args()
    if not args.name or any(ch not in 'abcdefghijklmnopqrstuvwxyz0123456789-' for ch in args.name):
        parser.error('--name allows only lowercase letters, digits and hyphens')
    directory = ROOT / 'design/screenshots/touch'
    directory.mkdir(parents=True, exist_ok=True)
    target = directory / (args.name + '.png')
    metadata = target.with_suffix('.json')
    if target.exists() or metadata.exists():
        parser.error('capture already exists; choose another --name')
    result = subprocess.run([args.adb, '-s', args.serial, 'exec-out', 'screencap', '-p'],
                            capture_output=True, timeout=20)
    if result.returncode or not valid_png(result.stdout):
        raise SystemExit('Capture failed: ' + result.stderr.decode(errors='replace'))
    with target.open('xb') as output:
        output.write(result.stdout)
    metadata.write_text(json.dumps({'source': 'adb exec-out screencap -p', 'serial': args.serial,
        'captured_utc': datetime.datetime.now(datetime.timezone.utc).isoformat(),
        'note': args.note, 'bytes': len(result.stdout)}, indent=2) + '\n')
    print(target.relative_to(ROOT))


if __name__ == '__main__':
    main()
