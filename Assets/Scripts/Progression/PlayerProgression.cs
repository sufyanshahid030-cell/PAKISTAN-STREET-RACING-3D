using UnityEngine;

namespace PakistanStreetRacing
{
    [DefaultExecutionOrder(-100)]
    public sealed class PlayerProgression : MonoBehaviour
    {
        private const string SaveVersionKey = "PSR_Profile_SaveVersion";
        private const int CurrentSaveVersion = 1;
        private const string CashKey = "PSR_Profile_Cash";
        public const bool UnlimitedMoneyEnabled = true;
        public const int UnlimitedCashDisplay = int.MaxValue;
        private const string ReputationKey = "PSR_Profile_Reputation";
        private const string ChapterKey = "PSR_Profile_Chapter";
        private const string WinsKey = "PSR_Profile_Wins";
        private const string CareerEventsKey = "PSR_Profile_CareerEvents";
        private const string StoryChaptersKey = "PSR_Profile_StoryChapters";
        private const string LegacyStoryProgressKey = "PSR_Story_CompletedChapters";

        public int Cash { get; private set; }
        public int Reputation { get; private set; }
        public int UnlockedChapter { get; private set; }
        public int Wins { get; private set; }
        public int CompletedCareerEvents { get; private set; }
        public int CompletedStoryChapters { get; private set; }
        public CareerEventDefinition NextCareerEvent => CareerEventCatalog.Get(CompletedCareerEvents);

        private void Awake() { Load(); }

        private static int CareerEventCount
        {
            get { return CareerEventCatalog.Events != null ? CareerEventCatalog.Events.Length : 0; }
        }

        private void NormalizeProfile()
        {
            Cash = UnlimitedMoneyEnabled ? UnlimitedCashDisplay : Mathf.Max(0, Cash);
            Reputation = Mathf.Max(0, Reputation);
            UnlockedChapter = Mathf.Clamp(UnlockedChapter, 1, 8);
            Wins = Mathf.Max(0, Wins);
            CompletedCareerEvents = Mathf.Clamp(CompletedCareerEvents, 0, CareerEventCount);
            CompletedStoryChapters = Mathf.Clamp(CompletedStoryChapters, 0, 8);
            if (CareerEventCatalog.ValidateCatalog(out _))
            {
                CareerEventDefinition nextEvent = CareerEventCatalog.Get(CompletedCareerEvents);
                int careerChapter = nextEvent != null ? nextEvent.chapter : 8;
                UnlockedChapter = Mathf.Max(UnlockedChapter, careerChapter);
            }
        }

        private static int AddNonNegative(int current, int amount)
        {
            long total = (long)Mathf.Max(0, current) + Mathf.Max(0, amount);
            return total > int.MaxValue ? int.MaxValue : (int)total;
        }

        public void Load()
        {
            bool firstProfile = !PlayerPrefs.HasKey(CashKey);
            int storedSaveVersion = Mathf.Max(0, PlayerPrefs.GetInt(SaveVersionKey, 0));
            Cash = UnlimitedMoneyEnabled ? UnlimitedCashDisplay : (firstProfile ? 15000 : Mathf.Max(0, PlayerPrefs.GetInt(CashKey, 0)));
            Reputation = Mathf.Max(0, PlayerPrefs.GetInt(ReputationKey, 0));
            UnlockedChapter = Mathf.Clamp(PlayerPrefs.GetInt(ChapterKey, 1), 1, 8);
            Wins = Mathf.Max(0, PlayerPrefs.GetInt(WinsKey, 0));
            CompletedCareerEvents = Mathf.Clamp(PlayerPrefs.GetInt(CareerEventsKey, 0), 0, CareerEventCount);
            CompletedStoryChapters = Mathf.Clamp(PlayerPrefs.GetInt(StoryChaptersKey, PlayerPrefs.GetInt(LegacyStoryProgressKey, 0)), 0, 8);
            NormalizeProfile();
            // Version-zero profiles already used these keys. Preserve their progress,
            // normalize unsafe values, then stamp the current schema exactly once.
            if (firstProfile || storedSaveVersion < CurrentSaveVersion) Save();
        }

        public void AwardRace(int cashReward, int reputationReward)
        {
            Cash = UnlimitedMoneyEnabled ? UnlimitedCashDisplay : AddNonNegative(Cash, cashReward);
            Reputation = AddNonNegative(Reputation, reputationReward);
            Wins = AddNonNegative(Wins, 1);
            Save();
        }

        public void CompleteCareerEvent()
        {
            if (CareerEventCount == 0 || !CareerEventCatalog.ValidateCatalog(out _)) return;
            if (CareerEventCatalog.IsComplete(CompletedCareerEvents)) return;
            CareerEventDefinition completed = CareerEventCatalog.Get(CompletedCareerEvents);
            Cash = AddNonNegative(Cash, completed.cashReward);
            Reputation = AddNonNegative(Reputation, completed.reputationReward);
            Wins = AddNonNegative(Wins, 1);
            CompletedCareerEvents++;
            CareerEventDefinition nextEvent = CareerEventCatalog.Get(CompletedCareerEvents);
            UnlockChapter(nextEvent != null ? nextEvent.chapter : completed.chapter);
            Save();
        }

        public bool CompleteStoryChapter(int cashReward, int reputationReward, int completedChapters)
        {
            int nextCompleted = Mathf.Clamp(completedChapters, 0, 8);
            if (nextCompleted != CompletedStoryChapters + 1 || nextCompleted > 8) return false;
            Cash = UnlimitedMoneyEnabled ? UnlimitedCashDisplay : AddNonNegative(Cash, cashReward);
            Reputation = AddNonNegative(Reputation, reputationReward);
            Wins = AddNonNegative(Wins, 1);
            CompletedStoryChapters = nextCompleted;
            UnlockChapter(Mathf.Min(8, CompletedStoryChapters + 1));
            Save();
            return true;
        }
        public void AwardDrift(int cashReward, int reputationReward)
        {
            Cash = AddNonNegative(Cash, cashReward);
            Reputation = AddNonNegative(Reputation, reputationReward);
            Save();
        }

        public bool TrySpendCash(int amount)
        {
            if (amount < 0 || Cash < amount) return false;
            if (!UnlimitedMoneyEnabled) Cash -= amount;
            else Cash = UnlimitedCashDisplay;
            Save();
            return true;
        }

        public void UnlockChapter(int chapter)
        {
            UnlockedChapter = Mathf.Clamp(Mathf.Max(UnlockedChapter, chapter), 1, 8);
            Save();
        }

        public void Save()
        {
            NormalizeProfile();
            PlayerPrefs.SetInt(SaveVersionKey, CurrentSaveVersion);
            PlayerPrefs.SetInt(CashKey, UnlimitedMoneyEnabled ? UnlimitedCashDisplay : Cash);
            PlayerPrefs.SetInt(ReputationKey, Reputation);
            PlayerPrefs.SetInt(ChapterKey, UnlockedChapter);
            PlayerPrefs.SetInt(WinsKey, Wins);
            PlayerPrefs.SetInt(CareerEventsKey, CompletedCareerEvents);
            PlayerPrefs.SetInt(StoryChaptersKey, CompletedStoryChapters);
            PlayerPrefs.Save();
        }
    }
}