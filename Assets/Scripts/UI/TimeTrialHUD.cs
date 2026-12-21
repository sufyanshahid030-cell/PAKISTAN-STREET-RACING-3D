using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class TimeTrialHUD : MonoBehaviour
    {
        [SerializeField] private TimeTrialController trial;
        [SerializeField] private Text statusText;
        [SerializeField] private Button startButton;

        public void Configure(TimeTrialController controller, Text label, Button button)
        {
            if (startButton != null) startButton.onClick.RemoveListener(StartTrial);
            trial = controller;
            statusText = label;
            startButton = button;
            if (startButton != null) startButton.onClick.AddListener(StartTrial);
        }

        private void OnDestroy()
        {
            if (startButton != null) startButton.onClick.RemoveListener(StartTrial);
        }

        private void StartTrial()
        {
            if (trial != null) trial.StartTrial();
        }

        private void Update()
        {
            if (trial == null) return;
            if (statusText != null)
                statusText.text = "TIME TRIAL | " + trial.Status +
                    (trial.IsCompleted ? " | " + trial.ResultTime.ToString("0.00") + "s" : "") +
                    (trial.HasBestTime ? " | BEST " + trial.BestTime.ToString("0.00") + "s" : " | NO RECORD");
            if (startButton != null)
            {
                Text label = startButton.GetComponentInChildren<Text>();
                if (label != null) label.text = trial.IsActive ? "TRIAL RUNNING" : trial.IsCompleted ? "RETRY TIME TRIAL" : "START TIME TRIAL";
                startButton.interactable = trial.CanStart;
            }
        }
    }
}