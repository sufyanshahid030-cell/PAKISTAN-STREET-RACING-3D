from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Assets/Scripts/Progression/PlayerProgression.cs"


class ProgressionSaveMigrationTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SOURCE.read_text(encoding="utf-8")

    def test_profile_has_explicit_save_schema_version(self):
        self.assertIn('SaveVersionKey = "PSR_Profile_SaveVersion"', self.source)
        self.assertIn("CurrentSaveVersion = 3", self.source)
        self.assertIn("LastRacePositionKey", self.source)
        self.assertIn("LastRaceCashRewardKey", self.source)
        self.assertIn("LastRaceReputationRewardKey", self.source)

    def test_legacy_profile_is_loaded_before_migration_save(self):
        self.assertIn("storedSaveVersion = Mathf.Max(0, PlayerPrefs.GetInt(SaveVersionKey, 0))", self.source)
        self.assertIn("if (firstProfile || storedSaveVersion < CurrentSaveVersion) Save();", self.source)
        self.assertLess(self.source.index("NormalizeProfile();", self.source.index("public void Load()")),
                        self.source.index("if (firstProfile || storedSaveVersion < CurrentSaveVersion) Save();"))

    def test_migration_preserves_existing_progress_keys(self):
        for key in ("PSR_Profile_Cash", "PSR_Profile_Reputation", "PSR_Profile_Chapter",
                    "PSR_Profile_Wins", "PSR_Profile_CareerEvents"):
            self.assertIn(key, self.source)
        self.assertIn("PlayerPrefs.SetInt(SaveVersionKey, CurrentSaveVersion)", self.source)

    def test_save_version_is_written_with_profile_data(self):
        save_body = self.source.split("public void Save()", 1)[1]
        self.assertIn("PlayerPrefs.SetInt(SaveVersionKey, CurrentSaveVersion)", save_body)
        self.assertIn("PlayerPrefs.Save()", save_body)


if __name__ == "__main__":
    unittest.main()
