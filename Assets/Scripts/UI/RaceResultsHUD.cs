using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class RaceResultsHUD : MonoBehaviour
    {
        [SerializeField] private RaceSessionManager race;
        [SerializeField] private PlayerProgression progression;
        [SerializeField] private GameObject panel;
        [SerializeField] private Text resultText;
        [SerializeField] private Button raceAgainButton;
        private bool shown;

        public void Configure(RaceSessionManager session, PlayerProgression playerProgression, GameObject resultPanel, Text label, Button againButton)
        {
            race = session;
            progression = playerProgression;
            panel = resultPanel;
            resultText = label;
            raceAgainButton = againButton;
            if (panel != null) panel.SetActive(false);
            if (raceAgainButton != null) raceAgainButton.onClick.AddListener(RaceAgain);
            shown = false;
        }

        private void Update()
        {
            if (race == null || !race.IsFinished || shown) return;
            shown = true;
            if (panel != null) panel.SetActive(true);
            if (resultText != null)
            {
                string eventLine = "CAREER EVENT COMPLETE";
                if (progression != null && progression.CompletedCareerEvents > 0)
                {
                    CareerEventDefinition completedEvent = CareerEventCatalog.Get(progression.CompletedCareerEvents - 1);
                    eventLine = completedEvent.title + "  |  " + completedEvent.district;
                }
                resultText.text = "RACE COMPLETE\n" + eventLine
                    + "\nPOSITION  " + race.GetRacePosition(race.PlayerTransform) + " / " + race.CompetitorCount
                    + "\nTIME  " + RaceSessionManager.FormatTime(race.ElapsedSeconds)
                    + "\nCASH  Rs " + (progression != null ? progression.Cash.ToString("N0") : "0")
                    + "\nWINS  " + (progression != null ? progression.Wins.ToString() : "0")
                    + "\nREPUTATION  " + (progression != null ? progression.Reputation.ToString() : "0")
                    + "\nCHAPTER  " + (progression != null ? progression.UnlockedChapter.ToString() : "1") + " / 8";
            }
        }

        public void RaceAgain()
        {
            if (race != null) race.ResetRace();
            shown = false;
            if (panel != null) panel.SetActive(false);
        }

        private void OnDestroy()
        {
            if (raceAgainButton != null) raceAgainButton.onClick.RemoveListener(RaceAgain);
        }
    }
}