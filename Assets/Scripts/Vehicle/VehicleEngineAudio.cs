using UnityEngine;

namespace PakistanStreetRacing
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ArcadeVehicleController))]
    public sealed class VehicleEngineAudio : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float engineVolume = 0.32f;
        [SerializeField, Range(0f, 1f)] private float fanVolume = 0.16f;
        [SerializeField, Min(1f)] private float engineMinPitch = 0.72f;
        [SerializeField, Min(1f)] private float engineMaxPitch = 2.15f;
        private ArcadeVehicleController vehicle;
        private VehicleConditionController condition;
        private AudioSource engineSource;
        private AudioSource fanSource;
        private AudioClip engineClip;
        private AudioClip fanClip;
        private AudioClip shiftClip;
        private VehicleTransmissionController transmission;
        private VehicleEngineController engine;
        private AudioClip starterClip;
        private VehicleEngineState previousEngineState;
        private int previousGear = 1;
        private bool raceLaunchRev;

        private void Awake()
        {
            vehicle = GetComponent<ArcadeVehicleController>();
            condition = GetComponent<VehicleConditionController>();
            transmission = GetComponent<VehicleTransmissionController>();
            engine = GetComponent<VehicleEngineController>();
            starterClip = CreateStarterClip();
            previousEngineState = engine != null ? engine.State : VehicleEngineState.Running;
            shiftClip = CreateShiftClip();
            engineClip = CreateLoopClip("PSR_Procedural_Engine_Loop", 110f, 0.58f);
            fanClip = CreateLoopClip("PSR_Procedural_Radiator_Fan", 310f, 0.16f);
            engineSource = CreateSource("Engine_Audio", engineClip, engineVolume);
            fanSource = CreateSource("Cooling_Fan_Audio", fanClip, fanVolume);
            if (engineSource != null) engineSource.pitch = engineMinPitch;
        }

        public void SetRaceLaunchRev(bool active) { raceLaunchRev = active; }

        private void Update()
        {
            if (vehicle == null || engineSource == null) return;
            float speedLoad = Mathf.Clamp01(vehicle.SpeedKph / 190f);
            if (engine != null && engine.State != previousEngineState)
            {
                if (engine.State == VehicleEngineState.Starting && starterClip != null)
                    engineSource.PlayOneShot(starterClip, 0.55f);
                previousEngineState = engine.State;
            }
            bool engineRunning = engine == null || engine.CanDrive;
            if (transmission != null && transmission.CurrentGear != previousGear)
            {
                if (engineRunning && shiftClip != null) engineSource.PlayOneShot(shiftClip, 0.22f);
                previousGear = transmission.CurrentGear;
            }
            float throttleLoad = vehicle.EngineLoad01;
            float launchPulse = raceLaunchRev ? 0.52f + 0.16f * Mathf.Sin(Time.unscaledTime * 17f) : 0f;
            float engineLoad = Mathf.Max(0.08f, Mathf.Lerp(0.12f, 1f, speedLoad * 0.78f + Mathf.Max(throttleLoad, launchPulse) * 0.42f));
            float temperature = condition != null ? condition.EngineTemperatureC : 25f;
            float overheating = condition != null && condition.IsOverheating
                ? Mathf.InverseLerp(108f, 130f, temperature) : 0f;
            float oilWear = condition != null ? 1f - condition.OilHealth / 100f : 0f;
            float rpmLoad = transmission != null ? transmission.EngineRpm / Mathf.Max(1f, transmission.RedlineRpm) : engineLoad;
            if (raceLaunchRev) rpmLoad = Mathf.Max(rpmLoad, launchPulse);
            engineSource.pitch = Mathf.Lerp(engineMinPitch, engineMaxPitch,
                Mathf.Clamp01(rpmLoad * 0.82f + engineLoad * 0.12f + overheating * 0.04f + oilWear * 0.02f));
            engineSource.volume = (engineRunning ? engineVolume : 0f) * Mathf.Lerp(0.58f, 1f, engineLoad) *
                Mathf.Lerp(1f, 0.72f, overheating);
            if (fanSource != null)
            {
                float fanDemand = condition != null
                    ? Mathf.InverseLerp(72f, 112f, temperature) : 0f;
                fanSource.pitch = Mathf.Lerp(0.82f, 1.55f, fanDemand);
                fanSource.volume = fanVolume * fanDemand;
            }
        }

        private AudioSource CreateSource(string sourceName, AudioClip clip, float volume)
        {
            if (clip == null) return null;
            GameObject child = new GameObject(sourceName);
            child.transform.SetParent(transform, false);
            AudioSource source = child.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.playOnAwake = false;
            source.volume = volume;
            source.pitch = 1f;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Logarithmic;
            source.minDistance = 4f;
            source.maxDistance = 65f;
            source.dopplerLevel = 0.12f;
            source.playOnAwake = false;
            source.Play();
            return source;
        }

        private static AudioClip CreateLoopClip(string clipName, float baseFrequency, float amplitude)
        {
            const int sampleRate = 22050;
            const int sampleCount = 22050;
            AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
            float[] samples = new float[sampleCount];
            for (int i = 0; i < sampleCount; i++)
            {
                float time = (float)i / sampleRate;
                float fundamental = Mathf.Sin(2f * Mathf.PI * baseFrequency * time);
                float second = Mathf.Sin(2f * Mathf.PI * baseFrequency * 2f * time) * 0.34f;
                float third = Mathf.Sin(2f * Mathf.PI * baseFrequency * 4f * time) * 0.16f;
                float pulse = 0.88f + 0.12f * Mathf.Sin(2f * Mathf.PI * 17f * time);
                samples[i] = (fundamental + second + third) * pulse * amplitude;
            }
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateShiftClip()
        {
            const int sampleRate = 22050;
            const int sampleCount = 3308;
            AudioClip clip = AudioClip.Create("PSR_Gear_Shift_Click", sampleCount, 1, sampleRate, false);
            float[] samples = new float[sampleCount];
            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-t * 28f);
                float tone = Mathf.Sin(2f * Mathf.PI * (420f - 170f * t) * t);
                samples[i] = tone * envelope * 0.18f;
            }
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateStarterClip()
        {
            const int sampleRate = 22050;
            const int sampleCount = 13230;
            AudioClip clip = AudioClip.Create("PSR_Starter_Crank", sampleCount, 1, sampleRate, false);
            float[] samples = new float[sampleCount];
            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Clamp01(1f - t / 0.6f);
                float frequency = 72f + 18f * Mathf.Sin(t * 24f);
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * 0.24f;
            }
            clip.SetData(samples, 0);
            return clip;
        }

        private void OnDestroy()
        {
            if (engineSource != null) engineSource.Stop();
            if (fanSource != null) fanSource.Stop();
            if (engineClip != null) Destroy(engineClip);
            if (fanClip != null) Destroy(fanClip);
            if (shiftClip != null) Destroy(shiftClip);
            if (starterClip != null) Destroy(starterClip);
        }
    }
}