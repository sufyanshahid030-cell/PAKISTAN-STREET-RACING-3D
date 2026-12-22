using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class StoryChapterController : MonoBehaviour
    {
        private const string StoryProgressKey = "PSR_Story_CompletedChapters";
        [SerializeField] private RaceSessionManager race;
        [SerializeField] private PlayerProgression progression;
        private int completedChapters;
        private bool chapterStarted;
        private bool chapterRewarded;

        public int CompletedChapters => completedChapters;
        public bool IsStarted => chapterStarted;
        public bool CanStart => HasValidCatalog && !IsComplete && Current != null && !chapterStarted &&
            race != null && progression != null && !race.IsRunning && race.CareerRewardsEnabled &&
            progression.UnlockedChapter >= Current.chapter;
        private bool HasValidCatalog => StoryChapterCatalog.ValidateCatalog(out _);
        public bool IsComplete => !HasValidCatalog || completedChapters >= StoryChapterCatalog.Chapters.Length;
        public StoryChapterDefinition Current => HasValidCatalog && !IsComplete
            ? StoryChapterCatalog.Get(completedChapters) : null;
        public string IntroLine => IsComplete ? "Your name is known across Pakistan." : Current != null ? Current.introLine : "Story data unavailable.";
        public string OutroLine => !HasValidCatalog || completedChapters <= 0
            ? string.Empty : StoryChapterCatalog.Get(completedChapters - 1).outroLine;
        public string RivalName => IsComplete ? "National Champion" : Current != null ? Current.rivalName : "Unknown";
        public string EventType => IsComplete ? "Complete" : Current != null ? Current.eventType : "Unavailable";
        public string Status => !HasValidCatalog ? "STORY DATA UNAVAILABLE" :
            IsComplete ? "STORY COMPLETE - PAKISTAN STREET LEGEND" :
            Current == null ? "STORY DATA UNAVAILABLE" :
            chapterStarted ? "MISSION ACTIVE: " + Current.objective : "READY: " + Current.title;

        public void Configure(RaceSessionManager raceSession, PlayerProgression playerProgression)
        {
            race = raceSession;
            progression = playerProgression;
            int chapterCount = HasValidCatalog ? StoryChapterCatalog.Chapters.Length : 0;
            completedChapters = Mathf.Clamp(PlayerPrefs.GetInt(StoryProgressKey, 0), 0, chapterCount);
            if (completedChapters > 0 && progression != null)
                progression.UnlockChapter(Mathf.Min(8, completedChapters + 1));
        }

        public bool StartChapter()
        {
            if (!CanStart)
                return false;
            chapterStarted = true;
            chapterRewarded = false;
            race.SetCareerRewardsEnabled(false);
            race.ResetRace();
            race.SetResultLabel("STORY: " + Current.title);
            return true;
        }

        private void Update()
        {
            if (!chapterStarted || chapterRewarded || race == null || !race.IsFinished) return;
            StoryChapterDefinition chapter = Current;
            if (chapter == null)
            {
                chapterStarted = false;
                race.SetCareerRewardsEnabled(true);
                race.SetResultLabel("STORY DATA UNAVAILABLE");
                return;
            }
            bool requiresFirstPlace = chapter.eventType == "Street Race" || chapter.eventType == "Circuit" ||
                chapter.eventType == "Drag" || chapter.eventType == "Championship";
            if (requiresFirstPlace && race.GetRacePosition(race.PlayerTransform) != 1)
            {
                chapterStarted = false;
                race.SetCareerRewardsEnabled(true);
                race.SetResultLabel("STORY FAILED - FINISH FIRST");
                return;
            }
            completedChapters++;
            progression.AwardDrift(chapter.cashReward, chapter.reputationReward);
            progression.UnlockChapter(Mathf.Min(8, completedChapters + 1));
            PlayerPrefs.SetInt(StoryProgressKey, completedChapters);
            PlayerPrefs.Save();
            chapterRewarded = true;
            chapterStarted = false;
            race.SetCareerRewardsEnabled(true);
        }

        private void OnDisable()
        {
            if (chapterStarted && race != null)
            {
                race.SetCareerRewardsEnabled(true);
                race.SetResultLabel("FREE RACE");
            }
            chapterStarted = false;
        }

        public void ResetCurrentChapter()
        {
            bool wasStarted = chapterStarted;
            chapterStarted = false;
            chapterRewarded = false;
            if (wasStarted && race != null)
            {
                race.SetCareerRewardsEnabled(true);
                race.SetResultLabel("FREE RACE");
            }
        }
    }
}