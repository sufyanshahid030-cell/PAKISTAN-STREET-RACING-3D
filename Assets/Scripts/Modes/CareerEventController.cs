using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Runs the 24-event offline career ladder without double-paying race rewards.</summary>
    public sealed class CareerEventController : MonoBehaviour
    {
        [SerializeField] private RaceSessionManager race;
        [SerializeField] private PlayerProgression progression;
        private bool eventActive;
        private bool resultApplied;
        private int activeEventIndex = -1;
        private int activeEntryFee;

        public string HistorySummary => CareerEventHistory.LatestSummary + "\nPASSED " + CareerEventHistory.PassedCount + " | FAILED " + CareerEventHistory.FailedCount;

        public float CurrentRivalDifficulty => Current == null ? 1f : Current.aiDifficultyMultiplier;
        public int CurrentEntryFee => Current == null ? 0 : Current.entryFee;
        public int CurrentNetCashReward => Current == null ? 0 : Current.netCashReward;
        public int FailedEntryLoss => Current == null ? 0 : Current.entryFee;
        public float CurrentBestTime => Current == null || progression == null ? 0f : CareerEventHistory.BestCompletedTime(progression.CompletedCareerEvents);
        public int CurrentAttempts => progression == null ? 0 : CareerEventHistory.AttemptsForEvent(progression.CompletedCareerEvents);
        public string ProgressSummary => progression == null ? "CAREER PROGRESS UNAVAILABLE" :
            "EVENT " + Mathf.Min(progression.CompletedCareerEvents + 1, CareerEventCatalog.Events.Length) + "/" + CareerEventCatalog.Events.Length +
            " | PASSED " + progression.CompletedCareerEvents + " | REMAINING " + Mathf.Max(0, CareerEventCatalog.Events.Length - progression.CompletedCareerEvents);

        public bool IsActive => eventActive;
        public bool CanStart => HasValidCatalog && Current != null && race != null &&
            progression != null && !eventActive && !IsCareerComplete &&
            (PlayerProgression.UnlimitedMoneyEnabled || progression.Cash >= Current.entryFee) &&
            !race.IsRunning && race.CareerRewardsEnabled;
        private bool HasValidCatalog => CareerEventCatalog.ValidateCatalog(out _);
        public bool IsCareerComplete => !HasValidCatalog || progression == null ||
            CareerEventCatalog.IsComplete(progression.CompletedCareerEvents);
        public CareerEventDefinition Current => HasValidCatalog
            ? (progression != null ? progression.NextCareerEvent : CareerEventCatalog.Get(0)) : null;
        public string Status => !HasValidCatalog ? "CAREER DATA UNAVAILABLE" :
            IsCareerComplete ? "CAREER COMPLETE - NATIONAL LEGEND" :
            Current == null ? "CAREER DATA UNAVAILABLE" :
            eventActive ? "EVENT ACTIVE: " + Current.title : "READY: " + Current.title;

        public void Configure(RaceSessionManager session, PlayerProgression player)
        {
            race = session;
            progression = player;
            eventActive = false;
            resultApplied = false;
            activeEventIndex = -1;
        }

        public bool StartNextEvent()
        {
            if (!HasValidCatalog || Current == null || race == null || progression == null || eventActive || IsCareerComplete || race.IsRunning || !race.CareerRewardsEnabled) return false;
            if (!progression.TrySpendCash(Current.entryFee)) return false;
            activeEntryFee = Current.entryFee;
            eventActive = true;
            resultApplied = false;
            activeEventIndex = progression.CompletedCareerEvents;
            race.SetCareerRewardsEnabled(false);
            race.SetAIDifficulty(Current.aiDifficultyMultiplier);
            race.ResetRace();
            race.SetResultLabel("CAREER: " + Current.title);
            return true;
        }

        private void Update()
        {
            if (!eventActive || resultApplied || race == null || !race.IsFinished) return;
            resultApplied = true;
            if (race.GetRacePosition(race.PlayerTransform) != 1)
            {
                CareerEventHistory.Record(activeEventIndex, Current, race.GetRacePosition(race.PlayerTransform), race.ElapsedSeconds, false);
                eventActive = false;
                activeEventIndex = -1;
                activeEntryFee = 0;
                race.SetCareerRewardsEnabled(true);
                race.SetAIDifficulty(1f);
                race.SetResultLabel("CAREER FAILED - ENTRY FEE LOST Rs " + CurrentEntryFee.ToString("N0"));
                return;
            }
            CareerEventDefinition completed = Current;
            eventActive = false;
            activeEntryFee = 0;
            progression.CompleteCareerEvent();
            CareerEventHistory.Record(activeEventIndex, completed, 1, race.ElapsedSeconds, true);
            activeEventIndex = -1;
            race.SetCareerRewardsEnabled(true);
            race.SetAIDifficulty(1f);
        }

        public void CancelEvent()
        {
            bool wasActive = eventActive;
            eventActive = false;
            resultApplied = false;
            activeEventIndex = -1;
            if (wasActive && race != null && !race.HasStarted && !race.IsFinished && progression != null && activeEntryFee > 0)
                progression.RefundCash(activeEntryFee);
            activeEntryFee = 0;
            if (wasActive && race != null)
            {
                race.SetCareerRewardsEnabled(true);
                race.SetAIDifficulty(1f);
                race.SetResultLabel("FREE RACE");
            }
        }

        private void OnDisable()
        {
            if (eventActive && race != null)
            {
                if (!race.HasStarted && !race.IsFinished && progression != null && activeEntryFee > 0)
                    progression.RefundCash(activeEntryFee);
                race.SetCareerRewardsEnabled(true);
                race.SetAIDifficulty(1f);
                race.SetResultLabel("FREE RACE");
            }
            eventActive = false;
            activeEventIndex = -1;
            activeEntryFee = 0;
        }
    }
}