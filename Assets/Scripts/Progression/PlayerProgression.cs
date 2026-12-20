using UnityEngine;

namespace PakistanStreetRacing
{
    [DefaultExecutionOrder(-100)]
    public sealed class PlayerProgression : MonoBehaviour
    {
        private const string CashKey = "PSR_Profile_Cash";
        private const string ReputationKey = "PSR_Profile_Reputation";
        private const string ChapterKey = "PSR_Profile_Chapter";
        private const string WinsKey = "PSR_Profile_Wins";
        private const string CareerEventsKey = "PSR_Profile_CareerEvents";

        public int Cash { get; private set; }
        public int Reputation { get; private set; }
        public int UnlockedChapter { get; private set; }
        public int Wins { get; private set; }
        public int CompletedCareerEvents { get; private set; }
        public CareerEventDefinition NextCareerEvent => CareerEventCatalog.Get(CompletedCareerEvents);

        private void Awake() { Load(); }

        public void Load()
        {
            bool firstProfile = !PlayerPrefs.HasKey(CashKey);
            Cash = firstProfile ? 15000 : Mathf.Max(0, PlayerPrefs.GetInt(CashKey, 0));
            Reputation = Mathf.Max(0, PlayerPrefs.GetInt(ReputationKey, 0));
            UnlockedChapter = Mathf.Clamp(PlayerPrefs.GetInt(ChapterKey, 1), 1, 8);
            Wins = Mathf.Max(0, PlayerPrefs.GetInt(WinsKey, 0));
            CompletedCareerEvents = Mathf.Clamp(PlayerPrefs.GetInt(CareerEventsKey, 0), 0, CareerEventCatalog.Events.Length);
            if (firstProfile) Save();
        }

        public void AwardRace(int cashReward, int reputationReward)
        {
            Cash = Mathf.Max(0, Cash + Mathf.Max(0, cashReward));
            Reputation = Mathf.Max(0, Reputation + Mathf.Max(0, reputationReward));
            Wins++;
            Save();
        }

        public void CompleteCareerEvent()
        {
            if (CareerEventCatalog.IsComplete(CompletedCareerEvents)) return;
            CareerEventDefinition completed = CareerEventCatalog.Get(CompletedCareerEvents);
            Cash = Mathf.Max(0, Cash + completed.cashReward);
            Reputation = Mathf.Max(0, Reputation + completed.reputationReward);
            Wins++;
            CompletedCareerEvents++;
            UnlockChapter(completed.chapter);
            Save();
        }

        public void AwardDrift(int cashReward, int reputationReward)
        {
            Cash = Mathf.Max(0, Cash + Mathf.Max(0, cashReward));
            Reputation = Mathf.Max(0, Reputation + Mathf.Max(0, reputationReward));
            Save();
        }

        public bool TrySpendCash(int amount)
        {
            if (amount < 0 || Cash < amount) return false;
            Cash -= amount;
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
            PlayerPrefs.SetInt(CashKey, Cash);
            PlayerPrefs.SetInt(ReputationKey, Reputation);
            PlayerPrefs.SetInt(ChapterKey, UnlockedChapter);
            PlayerPrefs.SetInt(WinsKey, Wins);
            PlayerPrefs.SetInt(CareerEventsKey, CompletedCareerEvents);
            PlayerPrefs.Save();
        }
    }
}