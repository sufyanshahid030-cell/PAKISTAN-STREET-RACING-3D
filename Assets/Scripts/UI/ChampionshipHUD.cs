using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    /// <summary>Runs one championship event at a time and records the player's race position.</summary>
    public sealed class ChampionshipHUD : MonoBehaviour
    {
        [SerializeField] private ChampionshipSeriesController championship;
        [SerializeField] private RaceSessionManager race;
        [SerializeField] private Text statusText;
        [SerializeField] private Button startButton;
        private bool awaitingResult;

        public void Configure(ChampionshipSeriesController series, RaceSessionManager session,
            Text label, Button button)
        {
            if (startButton != null) startButton.onClick.RemoveListener(StartNextEvent);
            championship = series;
            race = session;
            statusText = label;
            startButton = button;
            if (startButton != null) startButton.onClick.AddListener(StartNextEvent);
            Refresh();
        }

        private void StartNextEvent()
        {
            if (championship == null || race == null || awaitingResult || race.IsRunning || !race.CareerRewardsEnabled)
                return;
            if (championship.IsComplete) championship.BeginSeries();
            if (!championship.CanAffordEntry || championship.EventEntryFee > 0 && !GetProgression().TrySpendCash(championship.EventEntryFee)) return;
            awaitingResult = true;
            race.SetCareerRewardsEnabled(false);
            race.ResetRace();
            race.SetResultLabel("CHAMPIONSHIP EVENT " + (championship.CurrentEvent + 1));
        }

        private PlayerProgression GetProgression() => championship != null ? GetComponent<PlayerProgression>() : null;

        private void Update()
        {
            if (awaitingResult && race != null && race.IsFinished && championship != null)
            {
                int position = race.GetRacePosition(race.PlayerTransform);
                championship.RecordEventResult(position, true, race.ElapsedSeconds);
                awaitingResult = false;
                race.SetCareerRewardsEnabled(true);
            }
            Refresh();
        }

        private void Refresh()
        {
            if (championship == null) return;
            if (statusText != null)
                statusText.text = "CHAMPIONSHIP | " + championship.Status +
                    " | ENTRY Rs " + championship.EventEntryFee.ToString("N0") + " | BEST " + championship.BestSeriesPoints + " PTS | " + championship.StandingsSummary;
            if (startButton != null)
            {
                Text label = startButton.GetComponentInChildren<Text>();
                if (label != null)
                    label.text = awaitingResult ? "EVENT RUNNING" :
                        championship.IsComplete ? "RESTART CHAMPIONSHIP" :
                        "START EVENT " + (championship.CurrentEvent + 1);
                startButton.interactable = !awaitingResult &&
                    championship.CanAffordEntry && (race == null || (!race.IsRunning && race.CareerRewardsEnabled));
            }
        }

        private void OnDisable()
        {
            if (awaitingResult && race != null)
            {
                race.SetCareerRewardsEnabled(true);
                race.SetResultLabel("FREE RACE");
            }
            awaitingResult = false;
        }

        private void OnDestroy()
        {
            if (startButton != null) startButton.onClick.RemoveListener(StartNextEvent);
        }
    }
}
