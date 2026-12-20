using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class VehicleHeadlightController : MonoBehaviour
    {
        [SerializeField] private DayNightCycle dayNightCycle;
        [SerializeField] private Light[] headlights;
        [SerializeField, Range(0f, 1f)] private float nightStart = 0.78f;
        [SerializeField, Range(0f, 1f)] private float nightEnd = 0.22f;
        private bool manualEnabled;

        public bool IsEnabled => manualEnabled;

        public void Configure(DayNightCycle cycle, Light[] lights)
        {
            dayNightCycle = cycle;
            headlights = lights;
            manualEnabled = false;
            Refresh();
        }

        public void Toggle()
        {
            manualEnabled = !manualEnabled;
            Apply(manualEnabled);
        }

        private void Update()
        {
            if (dayNightCycle != null) Refresh();
        }

        private void Refresh()
        {
            if (dayNightCycle == null) return;
            float time = dayNightCycle.TimeOfDay;
            Apply(time >= nightStart || time <= nightEnd);
        }

        private void Apply(bool active)
        {
            manualEnabled = active;
            if (headlights == null) return;
            for (int i = 0; i < headlights.Length; i++)
                if (headlights[i] != null) headlights[i].enabled = active;
        }
    }
}