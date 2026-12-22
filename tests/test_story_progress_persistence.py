from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]
PROGRESSION = ROOT / "Assets/Scripts/Progression/PlayerProgression.cs"
STORY = ROOT / "Assets/Scripts/Modes/StoryChapterController.cs"

class StoryProgressPersistenceTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.progression = PROGRESSION.read_text(encoding="utf-8")
        cls.story = STORY.read_text(encoding="utf-8")

    def test_profile_migrates_legacy_story_chapter_count(self):
        self.assertIn('LegacyStoryProgressKey = "PSR_Story_CompletedChapters"', self.progression)
        self.assertIn("PlayerPrefs.GetInt(StoryChaptersKey, PlayerPrefs.GetInt(LegacyStoryProgressKey, 0))", self.progression)

    def test_story_completion_updates_reward_and_count_in_single_save_method(self):
        self.assertIn("CompleteStoryChapter(int cashReward, int reputationReward, int completedChapters)", self.progression)
        method = self.progression.split("public bool CompleteStoryChapter", 1)[1].split("public void AwardDrift", 1)[0]
        self.assertIn("CompletedStoryChapters = nextCompleted", method)
        self.assertIn("Reputation = AddNonNegative(Reputation, reputationReward)", method)
        self.assertIn("Save();", method)
        self.assertNotIn("UnlockChapter(", method)
        self.assertIn("UnlockedChapter = Mathf.Clamp", method)

    def test_story_controller_no_longer_writes_reward_and_progress_separately(self):
        self.assertIn("progression.CompleteStoryChapter(chapter.cashReward, chapter.reputationReward, nextChapterCount)", self.story)
        self.assertNotIn("PlayerPrefs.SetInt(StoryProgressKey", self.story)
        self.assertNotIn("progression.AwardDrift(chapter.cashReward", self.story)

    def test_story_completion_rejects_skipped_or_duplicate_chapter_numbers(self):
        self.assertIn("nextCompleted != CompletedStoryChapters + 1", self.progression)

if __name__ == "__main__":
    unittest.main()