using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class DragRaceHUD : MonoBehaviour
    {
        [SerializeField] private DragRaceController dragRace;
        [SerializeField] private Text label;

        public void Configure(DragRaceController controller, Text output)
        {
            dragRace = controller;
            label = output;
        }

        private void Update()
        {
            if (dragRace == null || label == null) return;
            label.text = dragRace.Status + (dragRace.IsStarted || dragRace.IsCompleted
                ? "  " + RaceSessionManager.FormatTime(dragRace.RaceTime) : "");
        }
    }
}
