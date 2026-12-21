using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class HeadlightHUD : MonoBehaviour
    {
        [SerializeField] private VehicleHeadlightController controller;
        [SerializeField] private Button toggleButton;
        [SerializeField] private Text label;

        public void Configure(VehicleHeadlightController target, Button button, Text buttonLabel)
        {
            if (toggleButton != null) toggleButton.onClick.RemoveListener(Toggle);
            controller = target;
            toggleButton = button;
            label = buttonLabel;
            if (toggleButton != null)
            {
                toggleButton.onClick.RemoveListener(Toggle);
                toggleButton.onClick.AddListener(Toggle);
            }
            Refresh();
        }

        private void OnDestroy()
        {
            if (toggleButton != null) toggleButton.onClick.RemoveListener(Toggle);
        }

        private void Update() => Refresh();

        private void Toggle()
        {
            if (controller == null) return;
            controller.Toggle();
            Refresh();
        }

        private void Refresh()
        {
            if (label != null && controller != null)
                label.text = controller.IsEnabled ? "HEADLIGHTS: ON" : "HEADLIGHTS: OFF";
        }
    }
}