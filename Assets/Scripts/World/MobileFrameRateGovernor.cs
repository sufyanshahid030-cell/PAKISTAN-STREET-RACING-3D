using UnityEngine;

namespace PakistanStreetRacing
{
    // Lightweight frame-time governor; it uses built-in Unity APIs and adds no package dependency.
    public sealed class MobileFrameRateGovernor : MonoBehaviour
    {
        [SerializeField] private VisualQualityManager qualityManager;
        [SerializeField] private bool automaticAdjustment = true;
        [SerializeField, Min(1f)] private float sampleIntervalSeconds = 5f;
        [SerializeField, Min(0.1f)] private float slowFrameThresholdMs = 24f;
        [SerializeField, Min(1f)] private float recoveryFrameThresholdMs = 17f;
        [SerializeField, Min(1)] private int slowSamplesBeforeDowngrade = 2;
        [SerializeField, Min(1)] private int goodSamplesBeforeUpgrade = 6;

        private float sampleElapsed;
        private float frameTimeTotal;
        private int frameSamples;
        private int slowSamples;
        private int goodSamples;

        public float LastAverageFrameTimeMs { get; private set; }

        private void Awake()
        {
            sampleIntervalSeconds = Mathf.Max(1f, sampleIntervalSeconds);
            slowFrameThresholdMs = Mathf.Max(1f, slowFrameThresholdMs);
            recoveryFrameThresholdMs = Mathf.Clamp(recoveryFrameThresholdMs, 1f, slowFrameThresholdMs);
            slowSamplesBeforeDowngrade = Mathf.Max(1, slowSamplesBeforeDowngrade);
            goodSamplesBeforeUpgrade = Mathf.Max(1, goodSamplesBeforeUpgrade);
            if (qualityManager == null) qualityManager = GetComponent<VisualQualityManager>();
        }

        private void Update()
        {
            if (!automaticAdjustment || qualityManager == null || Time.unscaledDeltaTime <= 0f) return;
            frameTimeTotal += Time.unscaledDeltaTime * 1000f;
            frameSamples++;
            sampleElapsed += Time.unscaledDeltaTime;
            if (sampleElapsed < sampleIntervalSeconds) return;

            LastAverageFrameTimeMs = frameSamples > 0 ? frameTimeTotal / frameSamples : 0f;
            frameTimeTotal = 0f;
            frameSamples = 0;
            sampleElapsed = 0f;

            if (LastAverageFrameTimeMs > slowFrameThresholdMs)
            {
                slowSamples++;
                goodSamples = 0;
                if (slowSamples >= slowSamplesBeforeDowngrade)
                {
                    StepDown();
                    slowSamples = 0;
                }
            }
            else if (LastAverageFrameTimeMs < recoveryFrameThresholdMs)
            {
                goodSamples++;
                slowSamples = 0;
                if (goodSamples >= goodSamplesBeforeUpgrade)
                {
                    StepUp();
                    goodSamples = 0;
                }
            }
            else
            {
                slowSamples = 0;
                goodSamples = 0;
            }
        }

        private void StepDown()
        {
            int next = Mathf.Min((int)VisualQualityManager.QualityPreset.Performance,
                (int)qualityManager.CurrentPreset + 1);
            if (next != (int)qualityManager.CurrentPreset)
                qualityManager.ApplyPreset((VisualQualityManager.QualityPreset)next);
        }

        private void StepUp()
        {
            int minimumPreset = qualityManager.SupportsUltraHDR
                ? (int)VisualQualityManager.QualityPreset.UltraHDR
                : (int)VisualQualityManager.QualityPreset.High;
            int next = Mathf.Max(minimumPreset, (int)qualityManager.CurrentPreset - 1);
            if (next != (int)qualityManager.CurrentPreset)
                qualityManager.ApplyPreset((VisualQualityManager.QualityPreset)next);
        }
    }
}
