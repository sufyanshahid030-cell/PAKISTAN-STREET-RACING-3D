using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PakistanStreetRacing
{
    public sealed class VisualQualityManager : MonoBehaviour
    {
        private const string QualityPresetKey = "PSR_Graphics_Preset";
        public enum QualityPreset { UltraHDR, High, Balanced, Performance }

        [Header("Camera and post-processing")]
        [SerializeField] private Camera[] gameCameras;
        [SerializeField] private Volume globalVolume;
        [SerializeField] private QualityPreset startupPreset = QualityPreset.UltraHDR;
        [SerializeField] private bool allowUltraHDR = true;
        [SerializeField] private bool autoSelectMobilePreset = true;
        [SerializeField, Min(1024)] private int ultraMinimumGraphicsMemoryMb = 4096;

        private VolumeProfile runtimeProfile;
        private VolumeProfile previousSharedProfile;
        private bool ownsGlobalVolume;
        public QualityPreset CurrentPreset { get; private set; }

        public bool SupportsUltraHDR => allowUltraHDR &&
            (Application.platform != RuntimePlatform.Android || SystemInfo.graphicsMemorySize >= ultraMinimumGraphicsMemoryMb);

        public void Configure(Camera[] cameras, QualityPreset preset = QualityPreset.UltraHDR)
        {
            gameCameras = cameras;
            startupPreset = preset;
            ApplyPreset(startupPreset);
        }

        private void Awake()
        {
            ultraMinimumGraphicsMemoryMb = Mathf.Clamp(ultraMinimumGraphicsMemoryMb, 1024, 32768);
            if (globalVolume == null)
            {
                globalVolume = CreatePostProcessingVolume();
                ownsGlobalVolume = true;
            }
            else if (runtimeProfile == null)
            {
                previousSharedProfile = globalVolume.sharedProfile;
                if (previousSharedProfile != null)
                {
                    VolumeProfile sourceProfile = previousSharedProfile;
                    runtimeProfile = Instantiate(sourceProfile);
                    runtimeProfile.name = sourceProfile.name + " (PSR Runtime)";
                }
                else runtimeProfile = CreateDefaultProfile();
                globalVolume.sharedProfile = runtimeProfile;
            }
            ApplyPreset(ResolveStartupPreset());
        }

        private QualityPreset ResolveStartupPreset()
        {
            if (PlayerPrefs.HasKey(QualityPresetKey))
            {
                int saved = PlayerPrefs.GetInt(QualityPresetKey, (int)startupPreset);
                if (saved >= (int)QualityPreset.UltraHDR && saved <= (int)QualityPreset.Performance)
                    return (QualityPreset)saved;
            }
            if (!autoSelectMobilePreset || Application.isEditor || Application.platform != RuntimePlatform.Android)
                return System.Enum.IsDefined(typeof(QualityPreset), startupPreset) ? startupPreset : QualityPreset.High;
            int memory = SystemInfo.graphicsMemorySize;
            int ram = SystemInfo.systemMemorySize;
            if (memory >= ultraMinimumGraphicsMemoryMb && ram >= 6000 && SystemInfo.processorCount >= 8)
                return startupPreset;
            if (memory >= 2048 && ram >= 4000) return QualityPreset.High;
            if (memory >= 1024 && ram >= 2500) return QualityPreset.Balanced;
            return QualityPreset.Performance;
        }

        public void CyclePreset()
        {
            int next = ((int)CurrentPreset + 1) % 4;
            QualityPreset selected = (QualityPreset)next;
            ApplyPreset(selected);
            PlayerPrefs.SetInt(QualityPresetKey, (int)CurrentPreset);
            PlayerPrefs.Save();
        }

        public void ResetToAutomaticPreset()
        {
            PlayerPrefs.DeleteKey(QualityPresetKey);
            PlayerPrefs.Save();
            ApplyPreset(ResolveStartupPreset());
        }

        public string GetPresetLabel()
        {
            switch (CurrentPreset)
            {
                case QualityPreset.UltraHDR: return "ULTRA HDR";
                case QualityPreset.High: return "HIGH";
                case QualityPreset.Balanced: return "BALANCED";
                default: return "PERFORMANCE";
            }
        }

        public void ApplyPreset(QualityPreset preset)
        {
            if (!System.Enum.IsDefined(typeof(QualityPreset), preset))
                preset = QualityPreset.High;
            if (preset == QualityPreset.UltraHDR && !SupportsUltraHDR)
                preset = QualityPreset.High;

            CurrentPreset = preset;
            int targetFps;
            float exposure;
            float contrast;
            float saturation;
            float bloom;
            float shadowDistance;
            int antiAliasing;

            switch (preset)
            {
                case QualityPreset.UltraHDR:
                    targetFps = 60;
                    exposure = 0.15f;
                    contrast = 18f;
                    saturation = 12f;
                    bloom = 0.32f;
                    shadowDistance = 120f;
                    antiAliasing = 4;
                    break;
                case QualityPreset.High:
                    targetFps = 60;
                    exposure = 0.1f;
                    contrast = 14f;
                    saturation = 8f;
                    bloom = 0.22f;
                    shadowDistance = 85f;
                    antiAliasing = 2;
                    break;
                case QualityPreset.Balanced:
                    targetFps = 45;
                    exposure = 0.05f;
                    contrast = 10f;
                    saturation = 5f;
                    bloom = 0.12f;
                    shadowDistance = 55f;
                    antiAliasing = 2;
                    break;
                default:
                    targetFps = 30;
                    exposure = 0f;
                    contrast = 6f;
                    saturation = 0f;
                    bloom = 0.04f;
                    shadowDistance = 28f;
                    antiAliasing = 0;
                    break;
            }

            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = targetFps;
            QualitySettings.antiAliasing = antiAliasing;
            QualitySettings.shadowDistance = shadowDistance;
            QualitySettings.shadowResolution = preset == QualityPreset.UltraHDR
                ? ShadowResolution.VeryHigh
                : preset == QualityPreset.High ? ShadowResolution.High : ShadowResolution.Medium;

            if (gameCameras != null)
            {
                for (int i = 0; i < gameCameras.Length; i++)
                {
                    Camera camera = gameCameras[i];
                    if (camera == null) continue;
                    camera.allowHDR = preset == QualityPreset.UltraHDR || preset == QualityPreset.High;
                    camera.allowMSAA = antiAliasing > 0;
                    UniversalAdditionalCameraData cameraData = camera.GetComponent<UniversalAdditionalCameraData>();
                    if (cameraData != null)
                    {
                        cameraData.renderPostProcessing = preset != QualityPreset.Performance;
                        cameraData.antialiasing = preset == QualityPreset.UltraHDR || preset == QualityPreset.High
                            ? AntialiasingMode.FastApproximateAntialiasing : AntialiasingMode.None;
                    }
                }
            }

            VolumeProfile profile = runtimeProfile;
            if (profile != null)
            {
                ColorAdjustments color = profile.Get<ColorAdjustments>();
                if (color != null)
                {
                    color.postExposure.value = exposure;
                    color.contrast.value = contrast;
                    color.saturation.value = saturation;
                }
                Bloom glow = profile.Get<Bloom>();
                if (glow != null) glow.intensity.value = bloom;
                Vignette vignette = profile.Get<Vignette>();
                if (vignette != null) vignette.intensity.value = preset == QualityPreset.UltraHDR ? 0.16f : 0.1f;
            }
        }

        private Volume CreatePostProcessingVolume()
        {
            GameObject volumeObject = new GameObject("PSR Global HDR Post Processing");
            volumeObject.transform.SetParent(transform, false);
            Volume volume = volumeObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 10f;
            volume.sharedProfile = CreateDefaultProfile();
            return volume;
        }

        private VolumeProfile CreateDefaultProfile()
        {
            VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
            runtimeProfile = profile;

            ColorAdjustments color = profile.Add<ColorAdjustments>(true);
            color.postExposure.overrideState = true;
            color.contrast.overrideState = true;
            color.saturation.overrideState = true;

            Bloom bloom = profile.Add<Bloom>(true);
            bloom.intensity.overrideState = true;
            bloom.threshold.overrideState = true;
            bloom.scatter.overrideState = true;
            bloom.threshold.value = 1.05f;
            bloom.scatter.value = 0.68f;

            Tonemapping tone = profile.Add<Tonemapping>(true);
            tone.mode.overrideState = true;
            tone.mode.value = TonemappingMode.ACES;

            Vignette vignette = profile.Add<Vignette>(true);
            vignette.intensity.overrideState = true;
            vignette.smoothness.overrideState = true;
            vignette.smoothness.value = 0.42f;

            WhiteBalance whiteBalance = profile.Add<WhiteBalance>(true);
            whiteBalance.temperature.overrideState = true;
            whiteBalance.temperature.value = 4f;
            return profile;
        }

        private void OnDestroy()
        {
            if (ownsGlobalVolume && globalVolume != null)
            {
                // This manager created the Volume object, so release both the
                // scene object and its runtime-only profile when it is removed.
                GameObject ownedVolumeObject = globalVolume.gameObject;
                globalVolume.sharedProfile = null;
                globalVolume = null;
                if (Application.isPlaying) Destroy(ownedVolumeObject);
                else DestroyImmediate(ownedVolumeObject);
            }
            else if (globalVolume != null)
            {
                // Never leave a scene-owned Volume pointing at our temporary clone.
                globalVolume.sharedProfile = previousSharedProfile;
            }

            if (runtimeProfile != null)
            {
                if (Application.isPlaying) Destroy(runtimeProfile);
                else DestroyImmediate(runtimeProfile);
                runtimeProfile = null;
            }
        }
    }
}