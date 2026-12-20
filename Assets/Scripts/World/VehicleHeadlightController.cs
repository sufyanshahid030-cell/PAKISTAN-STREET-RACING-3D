using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>
    /// Enables a vehicle's forward lamps during the night window of the shared day/night cycle.
    /// Keep the supplied lights shadowless for mobile performance.
    /// </summary>
    public sealed class VehicleHeadlightController : MonoBehaviour
    {
        [SerializeField] private DayNightCycle dayNightCycle;
        [SerializeField] private Light[] headlights;
        [SerializeField, Range(0f, 1f)] private float nightStart = 0.78f;
        [SerializeField, Range(0f, 1f)] private float nightEnd = 0.22f;

        public void Configure(DayNightCycle cycle, Light[] lights)
        {
            dayNightCycle = cycle;
            headlights = lights;
            Refresh();
        }

        private void Update()
        {
            Refresh();
        }

        private void Refresh()
        {
            if (dayNightCycle == null || headlights == null) return;
            float time = dayNightCycle.TimeOfDay;
            bool night = time >= nightStart || time <= nightEnd;
            for (int i = 0; i < headlights.Length; i++)
            {
                Light lamp = headlights[i];
                if (lamp != null) lamp.enabled = night;
            }
        }
    }
}