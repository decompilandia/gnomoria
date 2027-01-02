"""Exercise transport failures with a fake ADB; no Android device is involved."""
from contextlib import redirect_stdout
import argparse
import io
import json
import os
from pathlib import Path
import sys
import tempfile
import unittest
from unittest.mock import patch

from collect_device import Collector, PNG_HEADER, timeout_seconds

FAKE_ADB = r'''
import os, sys, time
mode = os.environ.get("COLLECTOR_TEST_MODE", "ok")
args = sys.argv[1:]
if args == ["devices", "-l"]:
    if mode == "daemon-error":
        sys.stderr.write("listener denied\n")
        raise SystemExit(1)
    listing = {"multi": "A15 device product:test\nOTHER device product:test\n",
               "offline": "A15 offline\n", "unauthorized": "A15 unauthorized\n",
               "none": ""}.get(mode, "A15 device product:test\n")
    print("List of devices attached\n" + listing)
    raise SystemExit(0)
assert args[:2] == ["-s", "A15"], args
args = args[2:]
if args[:2] == ["exec-out", "cat"]:
    if mode in ("fallback", "no-log"):
        sys.stderr.write("Permission denied\n")
        raise SystemExit(1)
    if mode != "empty-log":
        print("watchdog heartbeat updates=42 endDraws=42")
elif args[:2] == ["exec-out", "run-as"]:
    if mode in ("no-log", "empty-log"):
        sys.stderr.write("package not debuggable\n")
        raise SystemExit(1)
    print("watchdog private log")
elif args[:1] == ["logcat"]:
    if mode == "timeout":
        print("partial logcat", flush=True)
        sys.stderr.write("partial stderr\n")
        sys.stderr.flush()
        time.sleep(5)
    print("logcat snapshot")
elif args[:2] == ["exec-out", "screencap"]:
    sys.stdout.buffer.write(b"error" if mode == "bad-png" else b"\x89PNG\r\n\x1a\n\x00\xff\r\n")
else:
    print("diagnostic output " + " ".join(args))
'''


class CollectorTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        self.adb = self.root / "fake-adb"
        self.adb.write_text("#!" + sys.executable + "\n" + FAKE_ADB)
        self.adb.chmod(0o700)
        self.output = self.root / "incident"

    def collect(self, mode="ok", serial=None):
        collector = Collector(self.adb, self.output, timeout=1)
        with patch.dict(os.environ, {"COLLECTOR_TEST_MODE": mode}), redirect_stdout(io.StringIO()):
            code = collector.collect(serial)
        report = json.loads((self.output / "report.json").read_text())
        self.assertIn("finished_utc", report)
        return code, report

    def test_complete_snapshot_preserves_binary_and_pins_serial(self):
        code, report = self.collect()
        self.assertEqual(code, 0)
        self.assertEqual(report["status"], "collected")
        self.assertEqual(report["freeze_log"], "freeze-external.txt")
        self.assertEqual((self.output / "screenshot.png").read_bytes(), PNG_HEADER + b"\x00\xff\r\n")
        self.assertEqual(report["commands"][1]["name"], "freeze-external")
        for item in report["commands"][1:]:
            self.assertEqual(item["command"][1:3], ["-s", "A15"])
            operation = item["command"][3:]
            self.assertIn(operation[0], ("exec-out", "shell", "logcat"))
            if operation[0] == "shell":
                self.assertIn(operation[1], ("getprop", "date", "dumpsys", "pidof"))
            if operation[0] == "exec-out":
                self.assertIn(operation[1], ("cat", "run-as", "screencap"))
            if operation[0] == "logcat":
                self.assertIn("-d", operation)
                self.assertNotIn("-c", operation)

    def test_private_fallback_after_external_permission_denied(self):
        code, report = self.collect("fallback")
        self.assertEqual(code, 0)
        self.assertEqual(report["freeze_log"], "freeze-private.txt")
        self.assertEqual(report["failed_commands"], [])
        self.assertIn("Permission denied", (self.output / "freeze-external.stderr.txt").read_text())

    def test_missing_or_empty_freeze_log_keeps_collecting_as_partial(self):
        for mode in ("no-log", "empty-log"):
            with self.subTest(mode=mode):
                self.output = self.root / mode
                code, report = self.collect(mode)
                self.assertEqual(code, 2)
                self.assertEqual(report["status"], "partial")
                self.assertIsNone(report["freeze_log"])
                self.assertTrue((self.output / "logcat.txt").is_file())

    def test_timeout_preserves_partial_streams_and_continues(self):
        code, report = self.collect("timeout")
        self.assertEqual(code, 2)
        logcat = next(item for item in report["commands"] if item["name"] == "logcat")
        self.assertTrue(logcat["timeout"])
        self.assertEqual(logcat["exit"], 124)
        self.assertIn("partial logcat", (self.output / "logcat.txt").read_text())
        self.assertIn("partial stderr", (self.output / "logcat.stderr.txt").read_text())
        self.assertTrue(report["screenshot_valid"])

    def test_ambiguous_or_unready_device_stops_before_capture(self):
        for mode, serial in (("multi", None), ("offline", None), ("unauthorized", "A15"),
                             ("none", None), ("ok", "UNKNOWN")):
            with self.subTest(mode=mode, serial=serial):
                self.output = self.root / (mode + str(serial))
                code, report = self.collect(mode, serial)
                self.assertEqual(code, 2)
                self.assertEqual(report["status"], "unavailable")
                self.assertEqual(len(report["commands"]), 1)

    def test_explicit_serial_handles_multiple_devices(self):
        code, report = self.collect("multi", "A15")
        self.assertEqual(code, 0)
        self.assertEqual(report["serial"], "A15")

    def test_missing_adb_and_denied_daemon_are_persisted(self):
        code, report = self.collect("daemon-error")
        self.assertEqual(code, 2)
        self.assertEqual(report["commands"][0]["exit"], 1)
        self.output = self.root / "missing-adb"
        self.adb = self.root / "does-not-exist"
        code, report = self.collect()
        self.assertEqual(code, 2)
        self.assertEqual(report["commands"][0]["exit"], 127)

    def test_invalid_screenshot_is_not_complete(self):
        code, report = self.collect("bad-png")
        self.assertEqual(code, 2)
        self.assertFalse(report["screenshot_valid"])

    def test_existing_output_is_never_overwritten(self):
        self.output.mkdir()
        evidence = self.output / "report.json"
        evidence.write_text("original evidence")
        with self.assertRaises(FileExistsError):
            Collector(self.adb, self.output, 1)
        self.assertEqual(evidence.read_text(), "original evidence")

    def test_timeout_rejects_unbounded_values(self):
        for value in ("0", "-1", "nan", "inf", "61"):
            with self.subTest(value=value), self.assertRaises(argparse.ArgumentTypeError):
                timeout_seconds(value)


if __name__ == "__main__":
    unittest.main()
