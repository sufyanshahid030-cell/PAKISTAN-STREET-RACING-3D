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
        private bool pendingShow;
        private float revealAt;

        public void Configure(RaceSessionManager session, PlayerProgression playerProgression, GameObject resultPanel, Text label, Button againButton)
        {
            if (raceAgainButton != null) raceAgainButton.onClick.RemoveListener(RaceAgain);
            race = session;
            progression = playerProgression;
            panel = resultPanel;
            resultText = label;
            raceAgainButton = againButton;
            if (panel != null) panel.SetActive(false);
            if (raceAgainButton != null) raceAgainButton.onClick.AddListener(RaceAgain);
            shown = false;
            pendingShow = false;
        }

        private void Update()
        {
            if (race == null) return;
            if (!race.IsFinished)
            {
                if (shown || pendingShow)
                {
                    shown = false;
                    pendingShow = false;
                    if (panel != null) panel.SetActive(false);
                }
                return;
            }
            if (shown) return;
            if (!pendingShow)
            {
                pendingShow = true;
                revealAt = Time.unscaledTime + 0.1f;
                return;
            }
            if (Time.unscaledTime < revealAt) return;
            pendingShow = false;
            shown = true;
            if (panel != null) panel.SetActive(true);
            if (resultText != null)
            {
                string eventLine = race.ResultLabel;
                resultText.text = "RACE COMPLETE\n" + eventLine
                    + "\nPOSITION  " + race.GetRacePosition(race.PlayerTransform) + " / " + race.CompetitorCount
                    + "\nTIME  " + RaceSessionManager.FormatTime(race.ElapsedSeconds)
                    + (race.LastRaceRewardApplied && progression != null ? "\nRACE REWARD  Rs " + progression.LastRaceCashReward.ToString("N0") + " | REP +" + progression.LastRaceReputationReward : string.Empty)
                    + "\nCASH  Rs " + (progression != null ? progression.Cash.ToString("N0") : "0")
                    + "\nWINS  " + (progression != null ? progression.Wins.ToString() : "0")
                    + "\nREPUTATION  " + (progression != null ? progression.Reputation.ToString() : "0")
                    + "\nCHAPTER  " + (progression != null ? progression.UnlockedChapter.ToString() : "1") + " / 8"
                    + "\n\nFINAL STANDINGS\n" + race.GetStandingsSummary(8);
            }
        }

        public void RaceAgain()
        {
            if (race != null)
            {
                if (race.CareerRewardsEnabled) race.SetResultLabel("FREE RACE");
                race.ResetRace();
            }
            shown = false;
            pendingShow = false;
            if (panel != null) panel.SetActive(false);
        }

        private void OnDestroy()
        {
            if (raceAgainButton != null) raceAgainButton.onClick.RemoveListener(RaceAgain);
        }
    }
}