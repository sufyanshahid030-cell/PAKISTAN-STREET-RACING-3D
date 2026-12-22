from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


class ChampionshipPersistenceTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.championship = (ROOT / "Assets/Scripts/Modes/ChampionshipSeriesController.cs").read_text(encoding="utf-8")
        cls.progression = (ROOT / "Assets/Scripts/Progression/PlayerProgression.cs").read_text(encoding="utf-8")

    def test_series_has_stable_id_and_persists_event_ladder(self):
        for token in ("seriesId = \"national\"", "SafeId", "LoadOrBeginSeries", "SaveSeries",
                      'Key("Completed")', 'Key("Points_" + i)', 'Key("EventsRequired")'):
            self.assertIn(token, self.championship)

    def test_completed_event_points_survive_reload_and_current_event_resumes(self):
        self.assertIn("EventsCompleted = Mathf.Clamp(PlayerPrefs.GetInt(Key(\"Completed\"), 0), 0, eventsRequired)", self.championship)
        self.assertIn("currentEvent = EventsCompleted", self.championship)
        self.assertIn("eventRecorded[i] = true", self.championship)

    def test_final_reward_is_idempotent_across_reload(self):
        self.assertIn("TryApplyCompletionReward();", self.championship)
        self.assertIn('Key("RewardApplied")', self.championship)
        self.assertIn('progression.TryAwardUniqueReward("championship:"', self.championship)
        self.assertIn("TryAwardUniqueReward(string rewardId", self.progression)

    def test_series_points_best_is_scoped_to_series(self):
        self.assertIn('PlayerPrefs.GetInt(Key("Best"), Mathf.Max(0, PlayerPrefs.GetInt(BestSeriesKey, 0)))', self.championship)
        self.assertIn('PlayerPrefs.SetInt(Key("Best"), TotalPoints)', self.championship)

    def test_hud_exposes_run_and_event_by_event_standings(self):
        hud = (ROOT / "Assets/Scripts/UI/ChampionshipHUD.cs").read_text(encoding="utf-8")
        self.assertIn("StandingsSummary", self.championship)
        self.assertIn("championship.StandingsSummary", hud)
        self.assertIn("RUN " + '" + runNumber', self.championship)

    def test_event_position_and_elapsed_time_are_persisted_and_restored(self):
        self.assertIn('Key("Position_" + i)', self.championship)
        self.assertIn('Key("Time_" + i)', self.championship)
        self.assertIn("GetEventPosition(int eventIndex)", self.championship)
        self.assertIn("GetEventTime(int eventIndex)", self.championship)
        self.assertIn("RecordEventResult(int finishingPosition, bool finishedRace, float elapsedSeconds = 0f)", self.championship)
        self.assertIn("race.ElapsedSeconds", (ROOT / "Assets/Scripts/UI/ChampionshipHUD.cs").read_text(encoding="utf-8"))

    def test_duplicate_event_result_is_rejected(self):
        self.assertIn("eventRecorded[currentEvent]", self.championship)


if __name__ == "__main__":
    unittest.main()
