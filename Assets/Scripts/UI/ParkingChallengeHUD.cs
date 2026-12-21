using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class ParkingChallengeHUD : MonoBehaviour
    {
        [SerializeField] private ParkingChallengeController challenge;
        [SerializeField] private Text statusText;
        [SerializeField] private Button startButton;

        public void Configure(ParkingChallengeController controller, Text status, Button start)
        {
            if (startButton != null) startButton.onClick.RemoveListener(StartChallenge);
            challenge = controller;
            statusText = status;
            startButton = start;
            if (startButton != null) startButton.onClick.AddListener(StartChallenge);
        }

        private void OnDestroy()
        {
            if (startButton != null) startButton.onClick.RemoveListener(StartChallenge);
        }

        private void StartChallenge()
        {
            if (challenge != null) challenge.StartChallenge();
        }

        private void Update()
        {
            if (challenge == null) return;
            if (statusText != null)
                statusText.text = "PARKING | " + challenge.Status + (challenge.IsActive ? " | " + challenge.Elapsed.ToString("0.0") + "s" : "");
            if (startButton != null)
            {
                Text label = startButton.GetComponentInChildren<Text>();
                if (label != null) label.text = challenge.IsActive ? "PARKING ACTIVE" : challenge.IsCompleted ? "RETRY PARKING" : "START PARKING";
                startButton.interactable = !challenge.IsActive;
            }
        }
    }
}