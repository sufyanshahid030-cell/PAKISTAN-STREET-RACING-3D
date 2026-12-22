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
        private Color originalAmbientLight;
        private Quaternion originalSunRotation;
        private Color originalSunColor;
        private float originalSunIntensity;
        private bool capturedLighting;
        private bool capturedSun;

        private static float SafeFinite(float value, float fallback)
        {
            return float.IsNaN(value) || float.IsInfinity(value) ? fallback : value;
        }

        private void Awake()
        {
            CaptureOriginalLighting();
            fullDayDurationSeconds = Mathf.Max(60f, SafeFinite(fullDayDurationSeconds, 900f));
            timeOfDay = Mathf.Repeat(SafeFinite(timeOfDay, 0.32f), 1f);
            ambientColor = BuildAmbientGradient();
            sunColor = BuildSunGradient();
            sunIntensity = new AnimationCurve(
                new Keyframe(0f, 0.02f), new Keyframe(0.22f, 0.8f),
                new Keyframe(0.5f, 1.25f), new Keyframe(0.78f, 0.8f), new Keyframe(1f, 0.02f));
            ApplyLighting();
        }

        private void OnEnable()
        {
            if (capturedLighting) ApplyLighting();
        }

        private void CaptureOriginalLighting()
        {
            if (!capturedLighting)
            {
                originalAmbientLight = RenderSettings.ambientLight;
                capturedLighting = true;
            }
            // The prototype builder may assign the sun after AddComponent has invoked Awake.
            if (sun != null && !capturedSun)
            {
                originalSunRotation = sun.transform.rotation;
                originalSunColor = sun.color;
                originalSunIntensity = sun.intensity;
                capturedSun = true;
            }
        }

        private void OnDisable()
        {
            if (!capturedLighting) return;
            RenderSettings.ambientLight = originalAmbientLight;
            if (sun != null && capturedSun)
            {
                sun.transform.rotation = originalSunRotation;
                sun.color = originalSunColor;
                sun.intensity = originalSunIntensity;
            }
        }

        private void Update()
        {
            fullDayDurationSeconds = Mathf.Max(60f, SafeFinite(fullDayDurationSeconds, 900f));
            timeOfDay = Mathf.Repeat(SafeFinite(timeOfDay, 0.32f) + Time.deltaTime / fullDayDurationSeconds, 1f);
            ApplyLighting();
        }

        public void SetTime(float normalizedTime)
        {
            timeOfDay = Mathf.Repeat(SafeFinite(normalizedTime, timeOfDay), 1f);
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

        private static Gradient BuildAmbientGradient()
        {
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[] {
                    new GradientColorKey(new Color(0.025f,0.035f,0.09f),0f),
                    new GradientColorKey(new Color(0.9f,0.48f,0.28f),0.22f),
                    new GradientColorKey(new Color(0.55f,0.68f,0.82f),0.5f),
                    new GradientColorKey(new Color(0.9f,0.42f,0.22f),0.78f),
                    new GradientColorKey(new Color(0.025f,0.035f,0.09f),1f)
                },
                new[] { new GradientAlphaKey(1f,0f), new GradientAlphaKey(1f,1f) });
            return gradient;
        }

        private static Gradient BuildSunGradient()
        {
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[] {
                    new GradientColorKey(new Color(0.22f,0.28f,0.48f),0f),
                    new GradientColorKey(new Color(1f,0.58f,0.32f),0.22f),
                    new GradientColorKey(new Color(1f,0.96f,0.82f),0.5f),
                    new GradientColorKey(new Color(1f,0.48f,0.25f),0.78f),
                    new GradientColorKey(new Color(0.22f,0.28f,0.48f),1f)
                },
                new[] { new GradientAlphaKey(1f,0f), new GradientAlphaKey(1f,1f) });
            return gradient;
        }

        public void Configure(Light directionalLight, float dayDuration)
        {
            sun = directionalLight;
            // Awake may run before a runtime-built scene assigns its sun.
            // Always capture after assignment; CaptureOriginalLighting is
            // idempotent and only captures the sun once.
            CaptureOriginalLighting();
            fullDayDurationSeconds = Mathf.Max(60f, SafeFinite(dayDuration, 900f));
            ApplyLighting();
        }
    }
}