using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class WeatherController : MonoBehaviour
    {
        public enum WeatherPreset { Clear, Rain, DenseFog }
        [SerializeField] private Transform player;
        [SerializeField] private ParticleSystem rainParticles;
        [SerializeField] private WeatherPreset preset;
        [SerializeField] private float rainRate = 650f;
        private bool originalFogEnabled;
        private FogMode originalFogMode;
        private Color originalFogColor;
        private float originalFogDensity;
        private bool capturedFogSettings;
        public static float GlobalGripMultiplier { get; private set; } = 1f;
        public WeatherPreset CurrentPreset => preset;
        public string PresetLabel => preset == WeatherPreset.Clear ? "CLEAR" :
            preset == WeatherPreset.Rain ? "RAIN" : "DENSE FOG";

        private void Awake()
        {
            CaptureFogSettings();
        }

        private void CaptureFogSettings()
        {
            if (capturedFogSettings) return;
            originalFogEnabled = RenderSettings.fog;
            originalFogMode = RenderSettings.fogMode;
            originalFogColor = RenderSettings.fogColor;
            originalFogDensity = RenderSettings.fogDensity;
            capturedFogSettings = true;
        }

        public void Configure(Transform target, ParticleSystem rain)
        {
            CaptureFogSettings();
            player = target;
            rainParticles = rain;
            Apply(WeatherPreset.Clear);
        }

        public void CyclePreset()
        {
            Apply((WeatherPreset)(((int)preset + 1) % 3));
        }

        private static float SafeRainRate(float value)
        {
            return float.IsNaN(value) || float.IsInfinity(value) ? 650f : Mathf.Clamp(value, 0f, 10000f);
        }

        public void Apply(WeatherPreset next)
        {
            preset = System.Enum.IsDefined(typeof(WeatherPreset), next) ? next : WeatherPreset.Clear;
            GlobalGripMultiplier = preset == WeatherPreset.Rain ? 0.78f : 1f;
            rainRate = SafeRainRate(rainRate);
            RenderSettings.fog = preset == WeatherPreset.DenseFog;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = preset == WeatherPreset.DenseFog
                ? new Color(0.55f, 0.62f, 0.67f) : new Color(0.48f, 0.56f, 0.62f);
            RenderSettings.fogDensity = preset == WeatherPreset.DenseFog ? 0.018f : 0.002f;

            if (rainParticles == null) return;
            ParticleSystem.EmissionModule emission = rainParticles.emission;
            emission.rateOverTime = preset == WeatherPreset.Rain ? rainRate : 0f;
            if (preset == WeatherPreset.Rain)
            {
                if (!rainParticles.isPlaying) rainParticles.Play();
            }
            else
            {
                rainParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        private void OnEnable()
        {
            if (capturedFogSettings) Apply(preset);
        }

        private void OnDisable()
        {
            GlobalGripMultiplier = 1f;
            if (capturedFogSettings)
            {
                RenderSettings.fog = originalFogEnabled;
                RenderSettings.fogMode = originalFogMode;
                RenderSettings.fogColor = originalFogColor;
                RenderSettings.fogDensity = originalFogDensity;
            }
            if (rainParticles != null)
                rainParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void LateUpdate()
        {
            if (player != null && rainParticles != null)
                rainParticles.transform.position = player.position + Vector3.up * 15f;
        }
    }
}