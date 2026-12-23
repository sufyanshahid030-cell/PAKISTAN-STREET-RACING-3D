using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class CareerEventControllerHUD : MonoBehaviour
    {
        [SerializeField] private CareerEventController career;
        [SerializeField] private Text eventLabel;
        [SerializeField] private Button startButton;

        public void Configure(CareerEventController controller, Text label, Button start)
        {
            if (startButton != null) startButton.onClick.RemoveListener(StartEvent);
            career = controller;
            eventLabel = label;
            startButton = start;
            if (startButton != null) startButton.onClick.AddListener(StartEvent);
            Refresh();
        }

        private void StartEvent()
        {
            if (career != null) career.StartNextEvent();
        }

        private void Update() => Refresh();

        private void Refresh()
        {
            if (career == null) return;
            if (eventLabel != null)
            {
                if (career.IsCareerComplete)
                {
                    eventLabel.text = career.Status + "\nRECENT: " + career.HistorySummary;
                }
                else if (career.Current == null)
                {
                    eventLabel.text = career.Status + "\nRECENT: " + career.HistorySummary;
                }
                else
                {
                    eventLabel.text = "CAREER " + career.Current.chapter + " | " +
                        career.Current.title + " - " + career.Current.district + "\n" +
                        "ENTRY Rs " + career.CurrentEntryFee.ToString("N0") +
                        " | PRIZE Rs " + career.Current.cashReward.ToString("N0") +
                        " | NET Rs " + career.CurrentNetCashReward.ToString("N0") +
                        " | REP " + career.Current.reputationReward + "\n" +
                        "RIVALS " + career.CurrentRivalDifficulty.ToString("0.00") + "x | ATTEMPTS " + career.CurrentAttempts + " | BEST " +
                        (career.CurrentBestTime > 0f ? RaceSessionManager.FormatTime(career.CurrentBestTime) : "--:--.--") + "\n" +
                        career.ProgressSummary + "\n" +
                        career.Status + "\nRECENT: " + career.HistorySummary;
                }
            }

            if (startButton != null)
            {
                Text label = startButton.GetComponentInChildren<Text>();
                if (label != null)
                {
                    label.text = career.IsCareerComplete ? "CAREER COMPLETE" :
                        career.IsActive ? "EVENT ACTIVE" : "START CAREER EVENT";
                }
                startButton.interactable = career.CanStart;
            }
        }

        private void OnDestroy()
        {
            if (startButton != null) startButton.onClick.RemoveListener(StartEvent);
        }
    }
}
