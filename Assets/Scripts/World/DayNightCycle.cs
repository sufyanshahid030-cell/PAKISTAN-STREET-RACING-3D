using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class DayNightCycle : MonoBehaviour
    {
        [SerializeField] private Light sun;
        [SerializeField, Min(60f)] private float fullDayDurationSeconds = 900f;
        [SerializeField, Range(0f, 1f)] private float timeOfDay = 0.32f;
        [SerializeField] private Gradient ambientColor = new Gradient();
        [SerializeField] private Gradient sunColor = new Gradient();
        [SerializeField] private AnimationCurve sunIntensity = AnimationCurve.EaseInOut(0f, 0.05f, 1f, 0.05f);
        public float TimeOfDay => timeOfDay;

        private void Awake()
        {
            if (ambientColor == null) ambientColor = new Gradient();
            if (sunColor == null) sunColor = new Gradient();
            ApplyLighting();
        }

        private void Update()
        {
            timeOfDay = Mathf.Repeat(timeOfDay + Time.deltaTime / fullDayDurationSeconds, 1f);
            ApplyLighting();
        }

        public void SetTime(float normalizedTime)
        {
            timeOfDay = Mathf.Repeat(normalizedTime, 1f);
            ApplyLighting();
        }

        private void ApplyLighting()
        {
            float sunAngle = timeOfDay * 360f - 90f;
            if (sun != null)
            {
                sun.transform.rotation = Quaternion.Euler(sunAngle, 25f, 0f);
                sun.color = sunColor.Evaluate(timeOfDay);
                sun.intensity = Mathf.Max(0f, sunIntensity.Evaluate(timeOfDay));
            }
            RenderSettings.ambientLight = ambientColor.Evaluate(timeOfDay);
        }

        public void Configure(Light directionalLight, float dayDuration)
        {
            sun = directionalLight;
            fullDayDurationSeconds = Mathf.Max(60f, dayDuration);
            ApplyLighting();
        }
    }
}