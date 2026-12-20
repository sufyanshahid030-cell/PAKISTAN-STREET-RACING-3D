using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class AutomaticLightController : MonoBehaviour
    {
        [SerializeField] private DayNightCycle dayNightCycle;
        [SerializeField] private Light[] controlledLights;
        [SerializeField, Range(0f, 1f)] private float nightStart = 0.78f;
        [SerializeField, Range(0f, 1f)] private float nightEnd = 0.22f;

        public void Configure(DayNightCycle cycle, Light[] lights)
        {
            dayNightCycle = cycle;
            controlledLights = lights;
            Refresh();
        }

        private void Update() => Refresh();

        private void Refresh()
        {
            if (dayNightCycle == null || controlledLights == null) return;
            float time = dayNightCycle.TimeOfDay;
            bool isNight = time >= nightStart || time <= nightEnd;
            for (int i = 0; i < controlledLights.Length; i++)
            {
                Light lamp = controlledLights[i];
                if (lamp != null) lamp.enabled = isNight;
            }
        }
    }
}