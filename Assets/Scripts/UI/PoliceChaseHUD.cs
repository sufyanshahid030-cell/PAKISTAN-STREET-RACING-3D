using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class PoliceChaseHUD : MonoBehaviour
    {
        [SerializeField] private PoliceChaseController chase;
        [SerializeField] private Text statusLabel;
        [SerializeField] private Text progressLabel;
        [SerializeField] private Button startButton;

        public void Configure(PoliceChaseController controller, Text status, Text progress, Button start)
        {
            if (startButton != null) startButton.onClick.RemoveListener(StartOrReset);
            chase = controller;
            statusLabel = status;
            progressLabel = progress;
            startButton = start;
            if (startButton != null) startButton.onClick.AddListener(StartOrReset);
        }

        private void OnDestroy()
        {
            if (startButton != null) startButton.onClick.RemoveListener(StartOrReset);
        }

        public void StartOrReset()
        {
            if (chase == null) return;
            if (chase.IsFinished) chase.ResetChase();
            else if (!chase.IsActive) chase.StartChase();
        }

        private void Update()
        {
            if (chase == null) return;
            if (statusLabel != null) statusLabel.text = chase.Status;
            if (progressLabel != null)
                progressLabel.text = chase.IsActive ? "ESCAPE " + Mathf.RoundToInt(chase.EscapeProgress * 100f) + "%" : "KEEP DISTANCE TO ESCAPE";
            if (startButton != null)
            {
                Text buttonText = startButton.GetComponentInChildren<Text>();
                if (buttonText != null) buttonText.text = chase.IsFinished ? "RESET CHASE" : chase.IsActive ? "CHASE ACTIVE" : "START POLICE CHASE";
                startButton.interactable = !chase.IsActive;
            }
        }
    }
}