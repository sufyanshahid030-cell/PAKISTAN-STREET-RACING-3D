using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class VisualQualityHUD : MonoBehaviour
    {
        [SerializeField] private VisualQualityManager qualityManager;
        [SerializeField] private Button cycleButton;
        [SerializeField] private Text buttonLabel;

        public void Configure(VisualQualityManager manager, Button button, Text label)
        {
            if (cycleButton != null) cycleButton.onClick.RemoveListener(CycleQuality);
            qualityManager = manager;
            cycleButton = button;
            buttonLabel = label;
            if (cycleButton != null) cycleButton.onClick.AddListener(CycleQuality);
            Refresh();
        }

        public void CycleQuality()
        {
            if (qualityManager == null) return;
            qualityManager.CyclePreset();
            Refresh();
        }

        public void ResetAutomatic()
        {
            if (qualityManager == null) return;
            qualityManager.ResetToAutomaticPreset();
            Refresh();
        }

        public string CurrentQualityLabel => qualityManager == null ? "UNAVAILABLE" : qualityManager.GetPresetLabel();

        private void Refresh()
        {
            if (buttonLabel != null && qualityManager != null)
                buttonLabel.text = "GRAPHICS: " + qualityManager.GetPresetLabel();
        }

        private void OnDestroy()
        {
            if (cycleButton != null) cycleButton.onClick.RemoveListener(CycleQuality);
        }
    }
}