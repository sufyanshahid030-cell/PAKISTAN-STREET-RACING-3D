import importlib.util
from pathlib import Path
import tempfile
import unittest
import zipfile

MODULE_PATH = Path(__file__).resolve().parents[1] / "tools" / "verify_apk.py"
SPEC = importlib.util.spec_from_file_location("verify_apk", MODULE_PATH)
MODULE = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(MODULE)

class Arm64ElfTests(unittest.TestCase):
    def make_elf(self, elf_class=2, endian=1, machine=183):
        data = bytearray(64)
        data[:4] = bytes([127, 69, 76, 70])
        data[4] = elf_class
        data[5] = endian
        data[18:20] = machine.to_bytes(2, "little")
        return bytes(data)

    def test_accepts_aarch64_elf64_little_endian(self):
        self.assertTrue(MODULE.is_arm64_elf(self.make_elf()))

    def test_rejects_elf32(self):
        self.assertFalse(MODULE.is_arm64_elf(self.make_elf(elf_class=1)))

    def test_rejects_big_endian(self):
        self.assertFalse(MODULE.is_arm64_elf(self.make_elf(endian=2)))

    def test_rejects_non_arm64_machine(self):
        self.assertFalse(MODULE.is_arm64_elf(self.make_elf(machine=40)))

    def test_rejects_non_elf_data(self):
        self.assertFalse(MODULE.is_arm64_elf(b"not an ELF file"))

class ApkArchiveTests(unittest.TestCase):
    def build_apk(self, entries):
        tmp = tempfile.NamedTemporaryFile(suffix=".apk", delete=False)
        tmp.close()
        with zipfile.ZipFile(tmp.name, "w") as archive:
            for name, data in entries:
                archive.writestr(name, data)
        self.addCleanup(Path(tmp.name).unlink, missing_ok=True)
        return Path(tmp.name)

    def valid_entries(self):
        return [
            ("AndroidManifest.xml", b"binary-manifest"),
            ("classes.dex", b"dex-content"),
            ("lib/arm64-v8a/libunity.so", Arm64ElfTests().make_elf()),
        ]

    def test_accepts_structurally_valid_arm64_apk(self):
        apk = self.build_apk(self.valid_entries())
        self.assertEqual([], MODULE.inspect_apk_archive(apk))

    def test_rejects_empty_manifest_and_dex(self):
        apk = self.build_apk([
            ("AndroidManifest.xml", b""),
            ("classes.dex", b""),
            ("lib/arm64-v8a/libunity.so", Arm64ElfTests().make_elf()),
        ])
        issues = MODULE.inspect_apk_archive(apk)
        self.assertTrue(any("androidmanifest.xml is empty" in issue.lower() for issue in issues))
        self.assertTrue(any("DEX bytecode files are empty" in issue for issue in issues))

    def test_rejects_dex_hidden_in_nested_folder(self):
        apk = self.build_apk([
            ("AndroidManifest.xml", b"manifest"),
            ("assets/classes.dex", b"dex"),
            ("lib/arm64-v8a/libunity.so", Arm64ElfTests().make_elf()),
        ])
        self.assertTrue(any("No DEX bytecode" in issue for issue in MODULE.inspect_apk_archive(apk)))

    def test_rejects_missing_arm64_library(self):
        apk = self.build_apk([
            ("AndroidManifest.xml", b"manifest"),
            ("classes.dex", b"dex"),
        ])
        self.assertTrue(any("No ARM64 native library" in issue for issue in MODULE.inspect_apk_archive(apk)))

    def test_rejects_duplicate_entries(self):
        apk = self.build_apk(self.valid_entries() + [("classes.dex", b"second-dex")])
        self.assertTrue(any("Duplicate ZIP entries" in issue for issue in MODULE.inspect_apk_archive(apk)))

    def test_streaming_sha256_matches_hashlib(self):
        import hashlib
        apk = self.build_apk(self.valid_entries())
        self.assertEqual(hashlib.sha256(apk.read_bytes()).hexdigest(), MODULE.sha256_file(apk))

if __name__ == "__main__":
    unittest.main()
