using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class CareerEventHUD : MonoBehaviour
    {
        [SerializeField] private PlayerProgression progression;
        [SerializeField] private Text eventText;

        public void Configure(PlayerProgression playerProgression, Text label)
        {
            progression = playerProgression;
            eventText = label;
            Refresh();
        }

        private void Update() => Refresh();

        private void Refresh()
        {
            if (progression == null || eventText == null) return;
            if (CareerEventCatalog.IsComplete(progression.CompletedCareerEvents))
            {
                eventText.text = "CAREER COMPLETE - FREE RACE";
                return;
            }
            CareerEventDefinition next = progression.NextCareerEvent;
            eventText.text = "CAREER " + (progression.CompletedCareerEvents + 1) + "/24  |  " + next.title + " - " + next.district;
        }
    }
}