from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


class CareerEventHistoryTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.history = (ROOT / "Assets/Scripts/Modes/CareerEventHistory.cs").read_text(encoding="utf-8")
        cls.controller = (ROOT / "Assets/Scripts/Modes/CareerEventController.cs").read_text(encoding="utf-8")
        cls.hud = (ROOT / "Assets/Scripts/UI/CareerEventControllerHUD.cs").read_text(encoding="utf-8")

    def test_history_is_bounded_and_persisted_locally(self):
        self.assertIn('SaveKey = "PSR_Career_EventHistory"', self.history)
        self.assertIn("MaximumEntries = 20", self.history)
        self.assertIn("while (data.entries.Count > MaximumEntries)", self.history)
        self.assertIn("PlayerPrefs.Save()", self.history)

    def test_history_records_both_success_and_failed_attempts(self):
        self.assertIn("CareerEventHistory.Record(activeEventIndex, Current", self.controller)
        self.assertIn("CareerEventHistory.Record(activeEventIndex, completed", self.controller)
        self.assertIn("race.ElapsedSeconds, false)", self.controller)
        self.assertIn("race.ElapsedSeconds, true)", self.controller)

    def test_history_sanitizes_bad_positions_and_times_and_handles_corrupt_json(self):
        self.assertIn("Mathf.Clamp(finishingPosition, 0, 100)", self.history)
        self.assertIn("float.IsNaN(elapsedSeconds) || float.IsInfinity(elapsedSeconds)", self.history)
        self.assertIn("catch (Exception)", self.history)

    def test_history_exposes_pass_fail_totals_and_per_event_best_time(self):
        self.assertIn("PassedCount", self.history)
        self.assertIn("FailedCount => Count - PassedCount", self.history)
        self.assertIn("BestCompletedTime(int eventIndex)", self.history)
        self.assertIn("item.completed && item.eventIndex == eventIndex", self.history)

    def test_cancel_clears_the_active_event_identity(self):
        cancel = self.controller.split("public void CancelEvent()", 1)[1].split("private void OnDisable()", 1)[0]
        self.assertIn("activeEventIndex = -1", cancel)

    def test_hud_displays_latest_career_attempt(self):
        self.assertIn("HistorySummary", self.controller)
        self.assertIn("career.HistorySummary", self.hud)

    def test_event_attempt_counts_are_available_without_changing_unlock_progress(self):
        self.assertIn("AttemptsForEvent(int eventIndex)", self.history)
        self.assertIn("CompletedAttemptsForEvent(int eventIndex)", self.history)
        self.assertIn("CurrentAttempts", self.controller)
        self.assertIn("CurrentAttempts", self.hud)

    def test_career_hud_shows_overall_progress_and_personal_best(self):
        self.assertIn("ProgressSummary", self.controller)
        self.assertIn("CurrentBestTime", self.controller)
        self.assertIn("career.ProgressSummary", self.hud)
        self.assertIn("RaceSessionManager.FormatTime(career.CurrentBestTime)", self.hud)

    def test_career_events_scale_rival_difficulty_by_chapter(self):
        catalog = (ROOT / "Assets/Scripts/Modes/CareerEventCatalog.cs").read_text(encoding="utf-8")
        self.assertIn("aiDifficultyMultiplier", catalog)
        self.assertIn("0.88f + chapter * 0.035f", catalog)
        self.assertIn("CurrentRivalDifficulty", self.controller)
        self.assertIn("race.SetAIDifficulty(Current.aiDifficultyMultiplier)", self.controller)
        self.assertIn("race.SetAIDifficulty(1f)", self.controller)
        self.assertIn('"RIVALS " + career.CurrentRivalDifficulty.ToString("0.00")', self.hud)


    def test_career_events_charge_entry_fee_and_show_net_prize(self):
        catalog = (ROOT / "Assets/Scripts/Modes/CareerEventCatalog.cs").read_text(encoding="utf-8")
        self.assertIn("entryFee => Mathf.Clamp(cashReward / 10, 100, 2500)", catalog)
        self.assertIn("netCashReward", catalog)
        self.assertIn("progression.TrySpendCash(Current.entryFee)", self.controller)
        self.assertIn("CurrentNetCashReward", self.controller)
        self.assertIn("ENTRY Rs ", self.hud)

    def test_championship_entry_fee_is_checked_and_charged_before_race(self):
        controller = (ROOT / "Assets/Scripts/Modes/ChampionshipSeriesController.cs").read_text(encoding="utf-8")
        hud = (ROOT / "Assets/Scripts/UI/ChampionshipHUD.cs").read_text(encoding="utf-8")
        self.assertIn("eventEntryFee = 300", controller)
        self.assertIn("CanAffordEntry", controller)
        self.assertIn("TryPayEventEntryFee()", hud)
        self.assertIn("progression.TrySpendCash(eventEntryFee)", controller)
        self.assertIn("ENTRY Rs ", hud)


    def test_championship_awards_idempotent_podium_rewards_per_event(self):
        controller = (ROOT / "Assets/Scripts/Modes/ChampionshipSeriesController.cs").read_text(encoding="utf-8")
        self.assertIn("AwardEventPodiumReward(finishingPosition, finishedRace)", controller)
        self.assertIn('"championship:" + SafeId(seriesId) + ":" + runNumber + ":event:" + Mathf.Max(0, currentEvent - 1)', controller)
        self.assertIn("finishingPosition == 1 ? 500 : finishingPosition == 2 ? 300 : 150", controller)
        self.assertIn("progression.TryAwardUniqueReward", controller)
    def test_championship_rival_difficulty_scales_per_event(self):
        controller = (ROOT / "Assets/Scripts/Modes/ChampionshipSeriesController.cs").read_text(encoding="utf-8")
        hud = (ROOT / "Assets/Scripts/UI/ChampionshipHUD.cs").read_text(encoding="utf-8")
        self.assertIn("CurrentDifficultyMultiplier", controller)
        self.assertIn("0.92f + currentEvent * 0.06f", controller)
        self.assertIn("race.SetAIDifficulty(championship.CurrentDifficultyMultiplier)", hud)
        self.assertIn("race.SetAIDifficulty(1f)", hud)

if __name__ == "__main__":
    unittest.main()
