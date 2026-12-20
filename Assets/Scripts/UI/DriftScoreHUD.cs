using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class DriftScoreHUD : MonoBehaviour
    {
        [SerializeField] private DriftScoreController drift;
        [SerializeField] private Text scoreText;

        public void Configure(DriftScoreController controller, Text label)
        {
            drift = controller;
            scoreText = label;
        }

        private void Update()
        {
            if (drift == null || scoreText == null) return;
            scoreText.text = "DRIFT " + drift.TotalScore.ToString("N0") +
                (drift.IsDrifting ? "  x" + drift.CurrentMultiplier.ToString("0.0") : "");
        }
    }
}