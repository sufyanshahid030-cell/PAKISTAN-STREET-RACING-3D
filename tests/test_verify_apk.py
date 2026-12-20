import importlib.util
from pathlib import Path
import unittest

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

if __name__ == "__main__":
    unittest.main()
