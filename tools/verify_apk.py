#!/usr/bin/env python3
"""Verify a built Android APK with Python ZIP checks and Android SDK tools."""
from pathlib import Path
import argparse
from collections import Counter
import hashlib
import re
import shutil
import subprocess
import sys
import zipfile

EXPECTED_PACKAGE = "com.sufyanshahid.psr3d"
EXPECTED_MIN_SDK = 29

def run_tool(name, args):
    exe = shutil.which(name)
    if not exe:
        raise RuntimeError(f"Required Android SDK tool not found on PATH: {name}")
    result = subprocess.run([exe, *args], capture_output=True, text=True)
    if result.returncode:
        raise RuntimeError(f"{name} failed: {(result.stdout + result.stderr).strip()}")
    return result.stdout + result.stderr

def is_arm64_elf(data):
    """Return true only for a 64-bit little-endian AArch64 ELF shared object."""
    return (len(data) >= 20 and data[:4] == bytes([127, 69, 76, 70]) and data[4] == 2 and data[5] == 1 and int.from_bytes(data[18:20], "little") == 183)

def inspect_apk_archive(apk):
    """Return structural APK issues without requiring Android SDK command-line tools."""
    failures = []
    try:
        with zipfile.ZipFile(apk) as archive:
            names = archive.namelist()
            duplicates = sorted(name for name, count in Counter(names).items() if count > 1)
            if duplicates:
                failures.append("Duplicate ZIP entries: " + ", ".join(duplicates))
            bad_member = archive.testzip()
            if bad_member:
                failures.append(f"ZIP CRC failure in {bad_member}")
            if "AndroidManifest.xml" not in names:
                failures.append("AndroidManifest.xml is missing")
            elif archive.getinfo("AndroidManifest.xml").file_size == 0:
                failures.append("AndroidManifest.xml is empty")
            dex_files = [n for n in names if re.fullmatch(r"classes\d*\.dex", Path(n).name)]
            if not dex_files:
                failures.append("No DEX bytecode file found")
            elif all(archive.getinfo(name).file_size == 0 for name in dex_files):
                failures.append("All DEX bytecode files are empty")
            arm64_libs = [n for n in names if n.startswith("lib/arm64-v8a/") and n.endswith(".so")]
            if not arm64_libs:
                failures.append("No ARM64 native library found under lib/arm64-v8a/")
            else:
                for lib in arm64_libs:
                    if not is_arm64_elf(archive.read(lib)):
                        failures.append(f"Native library is not a valid 64-bit little-endian AArch64 ELF: {lib}")
    except (zipfile.BadZipFile, OSError) as exc:
        failures.append(f"APK is not a readable ZIP archive: {exc}")
    return failures

def sha256_file(path):
    """Hash large APKs in bounded memory."""
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("apk", type=Path)
    parser.add_argument("--package", default=EXPECTED_PACKAGE)
    parser.add_argument("--min-sdk", type=int, default=EXPECTED_MIN_SDK)
    args = parser.parse_args()
    apk = args.apk.resolve()
    if not apk.is_file() or apk.stat().st_size == 0:
        print(f"FAIL: APK missing or empty: {apk}")
        return 1

    failures = inspect_apk_archive(apk)
    try:
        badging = run_tool("aapt", ["dump", "badging", str(apk)])
        package_match = re.search(r"^package: name='([^']+)'", badging, re.M)
        sdk_match = re.search(r"^sdkVersion:'(\d+)'", badging, re.M)
        if not package_match or package_match.group(1) != args.package:
            failures.append(f"Package ID mismatch; expected {args.package}, got {package_match.group(1) if package_match else 'unreadable'}")
        if not sdk_match or int(sdk_match.group(1)) != args.min_sdk:
            failures.append(f"minSdk mismatch; expected {args.min_sdk}, got {sdk_match.group(1) if sdk_match else 'unreadable'}")
    except RuntimeError as exc:
        failures.append(str(exc))

    try:
        verify = run_tool("apksigner", ["verify", "--verbose", "--print-certs", str(apk)])
        if "Verifies" not in verify:
            failures.append("apksigner did not confirm signature verification")
        else:
            print("PASS: APK signature verified")
    except RuntimeError as exc:
        failures.append(str(exc))

    print(f"APK: {apk}")
    print(f"SIZE: {apk.stat().st_size} bytes")
    print(f"SHA256: {sha256_file(apk)}")
    if failures:
        for item in failures:
            print(f"FAIL: {item}")
        print(f"RESULT: FAILED ({len(failures)} issue(s))")
        return 1
    print("PASS: ZIP integrity, unique entries, non-empty manifest/DEX, AArch64 ELF libraries, package ID, minSdk and signature")
    print("RESULT: VERIFIED")
    return 0

if __name__ == "__main__":
    sys.exit(main())
