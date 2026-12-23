using UnityEngine;

namespace PakistanStreetRacing
{
    [DefaultExecutionOrder(-100)]
    public sealed class PlayerProgression : MonoBehaviour
    {
        private const string SaveVersionKey = "PSR_Profile_SaveVersion";
        private const int CurrentSaveVersion = 3;
        private const string CashKey = "PSR_Profile_Cash";
        public const bool UnlimitedMoneyEnabled = true;
        public const int UnlimitedCashDisplay = int.MaxValue;
        private const string ReputationKey = "PSR_Profile_Reputation";
        private const string ChapterKey = "PSR_Profile_Chapter";
        private const string WinsKey = "PSR_Profile_Wins";
        private const string LastRacePositionKey = "PSR_Profile_LastRacePosition";
        private const string LastRaceCashRewardKey = "PSR_Profile_LastRaceCashReward";
        private const string LastRaceReputationRewardKey = "PSR_Profile_LastRaceReputationReward";
        private const string CareerEventsKey = "PSR_Profile_CareerEvents";
        private const string StoryChaptersKey = "PSR_Profile_StoryChapters";
        private const string LegacyStoryProgressKey = "PSR_Story_CompletedChapters";
        private const string ClaimedRewardsKey = "PSR_Profile_ClaimedRewards";
        private string claimedRewards = "|";

        public int Cash { get; private set; }
        public int Reputation { get; private set; }
        public int UnlockedChapter { get; private set; }
        public int Wins { get; private set; }
        public int LastRacePosition { get; private set; }
        public int LastRaceCashReward { get; private set; }
        public int LastRaceReputationReward { get; private set; }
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
            LastRacePosition = Mathf.Clamp(PlayerPrefs.GetInt(LastRacePositionKey, 0), 0, 100);
            LastRaceCashReward = Mathf.Clamp(PlayerPrefs.GetInt(LastRaceCashRewardKey, 0), 0, 1000000);
            LastRaceReputationReward = Mathf.Clamp(PlayerPrefs.GetInt(LastRaceReputationRewardKey, 0), 0, 1000000);
            CompletedCareerEvents = Mathf.Clamp(PlayerPrefs.GetInt(CareerEventsKey, 0), 0, CareerEventCount);
            CompletedStoryChapters = Mathf.Clamp(PlayerPrefs.GetInt(StoryChaptersKey, PlayerPrefs.GetInt(LegacyStoryProgressKey, 0)), 0, 8);
            claimedRewards = NormalizeClaimedRewards(PlayerPrefs.GetString(ClaimedRewardsKey, "|"));
            NormalizeProfile();
            // Version-zero profiles already used these keys. Preserve their progress,
            // normalize unsafe values, then stamp the current schema exactly once.
            if (firstProfile || storedSaveVersion < CurrentSaveVersion) Save();
        }

        public bool AwardRaceResult(int finishingPosition)
        {
            if (finishingPosition < 1 || finishingPosition > 100) return false;
            int cashReward = finishingPosition == 1 ? 500 : finishingPosition == 2 ? 300 : finishingPosition == 3 ? 150 : 50;
            int reputationReward = finishingPosition == 1 ? 25 : finishingPosition == 2 ? 15 : finishingPosition == 3 ? 8 : 2;
            LastRacePosition = finishingPosition;
            LastRaceCashReward = cashReward;
            LastRaceReputationReward = reputationReward;
            Cash = UnlimitedMoneyEnabled ? UnlimitedCashDisplay : AddNonNegative(Cash, cashReward);
            Reputation = AddNonNegative(Reputation, reputationReward);
            if (finishingPosition == 1) Wins = AddNonNegative(Wins, 1);
            Save();
            return true;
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
            UnlockedChapter = Mathf.Clamp(Mathf.Max(UnlockedChapter, Mathf.Min(8, CompletedStoryChapters + 1)), 1, 8);
            Save();
            return true;
        }
        private static string NormalizeRewardId(string rewardId)
        {
            if (string.IsNullOrWhiteSpace(rewardId)) return string.Empty;
            System.Text.StringBuilder safe = new System.Text.StringBuilder(64);
            string source = rewardId.Trim().ToLowerInvariant();
            for (int i = 0; i < source.Length && safe.Length < 64; i++)
            {
                char c = source[i];
                if ((c >= 97 && c <= 122) || (c >= 48 && c <= 57) || c == 45 || c == 95 || c == 58) safe.Append(c);
            }
            return safe.ToString();
        }

        private static string NormalizeClaimedRewards(string value)
        {
            if (string.IsNullOrEmpty(value)) return "|";
            return value.StartsWith("|", System.StringComparison.Ordinal) ? value : "|" + value;
        }

        public bool TryAwardUniqueReward(string rewardId, int cashReward, int reputationReward)
        {
            string safeId = NormalizeRewardId(rewardId);
            if (string.IsNullOrEmpty(safeId)) return false;
            string token = "|" + safeId + "|";
            if (claimedRewards.Contains(token)) return false;
            claimedRewards += safeId + "|";
            Cash = UnlimitedMoneyEnabled ? UnlimitedCashDisplay : AddNonNegative(Cash, cashReward);
            Reputation = AddNonNegative(Reputation, reputationReward);
            Wins = AddNonNegative(Wins, 1);
            Save();
            return true;
        }

        public void AwardDrift(int cashReward, int reputationReward)
        {
            Cash = AddNonNegative(Cash, cashReward);
            Reputation = AddNonNegative(Reputation, reputationReward);
            Save();
        }

        public bool TryPurchaseUnlock(int amount, string ownershipKey)
        {
            if (amount < 0 || string.IsNullOrWhiteSpace(ownershipKey) || PlayerPrefs.GetInt(ownershipKey, 0) > 0) return false;
            if (!UnlimitedMoneyEnabled && Cash < amount) return false;
            if (!UnlimitedMoneyEnabled) Cash -= amount;
            else Cash = UnlimitedCashDisplay;
            PlayerPrefs.SetInt(ownershipKey, 1);
            Save();
            return true;
        }

        public bool TrySellOwnedVehicle(int resaleAmount, string ownershipKey)
        {
            if (resaleAmount <= 0 || string.IsNullOrWhiteSpace(ownershipKey) || PlayerPrefs.GetInt(ownershipKey, 0) != 1) return false;
            PlayerPrefs.SetInt(ownershipKey, 0);
            Cash = UnlimitedMoneyEnabled ? UnlimitedCashDisplay : AddNonNegative(Cash, resaleAmount);
            Save();
            return true;
        }

        public bool TryPurchaseUpgrade(int amount, string upgradeKey, int newLevel)
        {
            if (amount < 0 || string.IsNullOrWhiteSpace(upgradeKey) || newLevel != Mathf.Max(0, PlayerPrefs.GetInt(upgradeKey, 0)) + 1 || newLevel > 5) return false;
            if (!UnlimitedMoneyEnabled && Cash < amount) return false;
            if (!UnlimitedMoneyEnabled) Cash -= amount;
            else Cash = UnlimitedCashDisplay;
            PlayerPrefs.SetInt(upgradeKey, newLevel);
            Save();
            return true;
        }

        public bool TrySpendCash(int amount)
        {
            if (amount < 0 || Cash < amount) return false;
            if (!UnlimitedMoneyEnabled) Cash -= amount;
            else Cash = UnlimitedCashDisplay;
            Save();
            return true;
        }

        public void RefundCash(int amount)
        {
            if (amount <= 0) return;
            Cash = UnlimitedMoneyEnabled ? UnlimitedCashDisplay : AddNonNegative(Cash, amount);
            Save();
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
            PlayerPrefs.SetInt(LastRacePositionKey, LastRacePosition);
            PlayerPrefs.SetInt(LastRaceCashRewardKey, LastRaceCashReward);
            PlayerPrefs.SetInt(LastRaceReputationRewardKey, LastRaceReputationReward);
            PlayerPrefs.SetInt(CareerEventsKey, CompletedCareerEvents);
            PlayerPrefs.SetInt(StoryChaptersKey, CompletedStoryChapters);
            PlayerPrefs.SetString(ClaimedRewardsKey, NormalizeClaimedRewards(claimedRewards));
            PlayerPrefs.Save();
        }
    }
}