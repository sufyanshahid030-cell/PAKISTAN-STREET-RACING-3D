using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class VehicleHeadlightController : MonoBehaviour
    {
        [SerializeField] private DayNightCycle dayNightCycle;
        [SerializeField] private Light[] headlights;
        [SerializeField, Range(0f, 1f)] private float nightStart = 0.78f;
        [SerializeField, Range(0f, 1f)] private float nightEnd = 0.22f;
        private bool manualOverride;
        private bool isEnabled;

        public bool IsEnabled => isEnabled;

        public void Configure(DayNightCycle cycle, Light[] lights)
        {
            dayNightCycle = cycle;
            headlights = lights;
            manualOverride = false;
            Refresh();
        }

        public void Toggle()
        {
            manualOverride = true;
            Apply(!isEnabled);
        }

        public void SetAutomatic()
        {
            manualOverride = false;
            Refresh();
        }

        private void Update()
        {
            if (dayNightCycle != null) Refresh();
        }

        private void Refresh()
        {
            if (manualOverride || dayNightCycle == null) return;
            float time = dayNightCycle.TimeOfDay;
            Apply(time >= nightStart || time <= nightEnd);
        }

        private void Apply(bool active)
        {
            isEnabled = active;
            if (headlights == null) return;
            for (int i = 0; i < headlights.Length; i++)
                if (headlights[i] != null) headlights[i].enabled = active;
        }
    }
}