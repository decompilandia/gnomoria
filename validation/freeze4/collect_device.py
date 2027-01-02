#!/usr/bin/env python3
"""Collect a read-only snapshot of a Gnomoria incident; Python stdlib only."""
import argparse
from datetime import datetime, timezone
import json
import math
import os
from pathlib import Path
import shutil
import subprocess
import time

PACKAGE = "com.robotronic.gnomoria"
EXTERNAL_LOG = f"/storage/emulated/0/Android/data/{PACKAGE}/files/Gnomoria/freeze.log"
PNG_HEADER = b"\x89PNG\r\n\x1a\n"


def utc_now():
    return datetime.now(timezone.utc).isoformat()


def find_adb():
    found = shutil.which("adb")
    if found:
        return found
    for variable in ("ANDROID_HOME", "ANDROID_SDK_ROOT"):
        if os.environ.get(variable):
            candidate = Path(os.environ[variable]) / "platform-tools" / "adb"
            if candidate.is_file():
                return str(candidate)
    return "adb"


def timeout_seconds(value):
    result = float(value)
    if not math.isfinite(result) or not 0 < result <= 60:
        raise argparse.ArgumentTypeError("timeout deve estar entre 0 e 60 segundos")
    return result


class Collector:
    def __init__(self, adb, output, timeout):
        self.adb = str(adb)
        self.output = Path(output)
        # Never replace the evidence from a previous incident.
        self.output.mkdir(parents=True, exist_ok=False)
        self.timeout = timeout
        self.serial = None
        self.report = {"started_utc": utc_now(), "package": PACKAGE,
                       "status": "collecting", "commands": []}
        self.save()

    def save(self):
        temporary = self.output / "report.json.tmp"
        temporary.write_text(json.dumps(self.report, indent=2) + "\n", encoding="utf-8")
        temporary.replace(self.output / "report.json")

    def run(self, name, arguments, suffix=".txt"):
        command = [self.adb]
        if self.serial:
            command += ["-s", self.serial]
        command += arguments
        started = time.monotonic()
        started_utc = utc_now()
        timed_out = False
        try:
            process = subprocess.run(command, capture_output=True, timeout=self.timeout)
            code, stdout, stderr = process.returncode, process.stdout, process.stderr
        except subprocess.TimeoutExpired as error:
            code, stdout, stderr = 124, error.stdout or b"", error.stderr or b""
            timed_out = True
        except OSError as error:
            code, stdout, stderr = 127, b"", str(error).encode("utf-8")
        (self.output / (name + suffix)).write_bytes(stdout)
        (self.output / (name + ".stderr.txt")).write_bytes(stderr)
        self.report["commands"].append({
            "name": name, "command": command, "started_utc": started_utc,
            "exit": code, "timeout": timed_out,
            "seconds": round(time.monotonic() - started, 3),
            "stdout": name + suffix, "stderr": name + ".stderr.txt",
            "bytes": len(stdout),
        })
        self.save()
        print(f"{name}: exit={code}, bytes={len(stdout)}", flush=True)
        return code, stdout

    def finish(self, status, reason=None):
        self.report.update(status=status, finished_utc=utc_now())
        if reason:
            self.report["reason"] = reason
        self.save()
        return 0 if status == "collected" else 2

    def collect(self, serial=None):
        code, listing = self.run("devices", ["devices", "-l"])
        if code:
            return self.finish("unavailable", "ADB não pôde listar aparelhos; veja devices.stderr.txt")
        devices = {}
        for line in listing.decode("utf-8", errors="replace").splitlines():
            fields = line.split()
            if len(fields) >= 2 and fields[1] in ("device", "offline", "unauthorized", "recovery"):
                devices[fields[0]] = fields[1]
        ready = [name for name, state in devices.items() if state == "device"]
        if serial is None and len(ready) == 1:
            serial = ready[0]
        if serial not in ready:
            return self.finish("unavailable", "Use --serial com um aparelho autorizado em estado device")
        self.serial = serial
        self.report["serial"] = serial
        self.save()

        # Capture the app's log first, before potentially slow platform dumps.
        code, data = self.run("freeze-external", ["exec-out", "cat", EXTERNAL_LOG])
        log_name = "freeze-external.txt" if code == 0 and data.strip() else None
        if log_name is None:
            code, data = self.run("freeze-private", ["exec-out", "run-as", PACKAGE,
                                                      "cat", "files/Gnomoria/freeze.log"])
            if code == 0 and data.strip():
                log_name = "freeze-private.txt"
        self.report["freeze_log"] = log_name
        self.save()

        # No logcat clearing, force-stop, signals, root, installation or input injection.
        commands = [
            ("logcat", ["logcat", "-b", "all", "-d", "-v", "threadtime"]),
            ("device", ["shell", "getprop"]),
            ("device-time", ["shell", "date"]),
            ("package", ["shell", "dumpsys", "package", PACKAGE]),
            ("pid", ["shell", "pidof", PACKAGE]),
            ("last-anr", ["shell", "dumpsys", "activity", "lastanr"]),
            ("exit-info", ["shell", "dumpsys", "activity", "exit-info", PACKAGE]),
            ("activity", ["shell", "dumpsys", "activity", "activities", PACKAGE]),
            ("memory", ["shell", "dumpsys", "meminfo", PACKAGE]),
            ("graphics", ["shell", "dumpsys", "gfxinfo", PACKAGE]),
            ("surface", ["shell", "dumpsys", "SurfaceFlinger"]),
        ]
        for name, arguments in commands:
            self.run(name, arguments)
        code, screenshot = self.run("screenshot", ["exec-out", "screencap", "-p"], ".png")
        self.report["screenshot_valid"] = code == 0 and screenshot.startswith(PNG_HEADER)
        # A missing freeze log, crash PID or unsupported dump is a partial snapshot.
        # Captured evidence is never interpreted as a passed gameplay/GL test.
        failed = [item["name"] for item in self.report["commands"] if item["exit"]]
        if log_name:
            failed = [name for name in failed if name not in ("freeze-external", "freeze-private")]
        self.report["failed_commands"] = failed
        complete = log_name and self.report["screenshot_valid"] and not failed
        return self.finish("collected" if complete else "partial")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--adb", default=find_adb(), help="executável adb (ou PATH/ANDROID_HOME)")
    parser.add_argument("--serial", help="serial do aparelho; obrigatório se há vários conectados")
    parser.add_argument("--out", type=Path, required=True, help="diretório novo para este incidente")
    parser.add_argument("--timeout", type=timeout_seconds, default=15, help="segundos por comando, até 60")
    args = parser.parse_args()
    try:
        collector = Collector(args.adb, args.out, args.timeout)
    except OSError as error:
        parser.exit(2, f"Não foi possível criar diretório novo: {error}\n")
    try:
        return collector.collect(args.serial)
    except KeyboardInterrupt:
        collector.finish("interrupted", "Coleta interrompida; resultados anteriores preservados")
        return 130


if __name__ == "__main__":
    raise SystemExit(main())
