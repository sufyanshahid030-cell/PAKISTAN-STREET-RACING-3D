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

        public bool IsActive => eventActive;
        public bool CanStart => race != null && progression != null && !eventActive &&
            !IsCareerComplete && !race.IsRunning && race.CareerRewardsEnabled;
        public bool IsCareerComplete => progression != null && CareerEventCatalog.IsComplete(progression.CompletedCareerEvents);
        public CareerEventDefinition Current => progression != null ? progression.NextCareerEvent : CareerEventCatalog.Get(0);
        public string Status => IsCareerComplete ? "CAREER COMPLETE - NATIONAL LEGEND" :
            eventActive ? "EVENT ACTIVE: " + Current.title : "READY: " + Current.title;

        public void Configure(RaceSessionManager session, PlayerProgression player)
        {
            race = session;
            progression = player;
            eventActive = false;
            resultApplied = false;
        }

        public bool StartNextEvent()
        {
            if (race == null || progression == null || eventActive || IsCareerComplete || race.IsRunning || !race.CareerRewardsEnabled) return false;
            eventActive = true;
            resultApplied = false;
            race.SetCareerRewardsEnabled(false);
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
                eventActive = false;
                race.SetCareerRewardsEnabled(true);
                race.SetResultLabel("CAREER FAILED - FINISH FIRST");
                return;
            }
            eventActive = false;
            progression.CompleteCareerEvent();
            race.SetCareerRewardsEnabled(true);
        }

        public void CancelEvent()
        {
            bool wasActive = eventActive;
            eventActive = false;
            resultApplied = false;
            if (wasActive && race != null)
            {
                race.SetCareerRewardsEnabled(true);
                race.SetResultLabel("FREE RACE");
            }
        }

        private void OnDisable()
        {
            if (eventActive && race != null)
            {
                race.SetCareerRewardsEnabled(true);
                race.SetResultLabel("FREE RACE");
            }
            eventActive = false;
        }
    }
}