#!/usr/bin/env python3
"""Static Phase 9 graphics/performance checks; does not benchmark Unity or Android."""
from pathlib import Path
import sys

root = Path(__file__).resolve().parents[1]
files = {
    "city_visuals": root / "Assets/Editor/PakistanCityVisualDetailBuilder.cs",
    "quality": root / "Assets/Scripts/World/VisualQualityManager.cs",
    "governor": root / "Assets/Scripts/World/MobileFrameRateGovernor.cs",
    "daynight": root / "Assets/Scripts/World/DayNightCycle.cs",
    "weather": root / "Assets/Scripts/World/WeatherController.cs",
}
errors = []
src = {}
for key, path in files.items():
    if not path.is_file():
        errors.append(f"missing {key}: {path.relative_to(root)}")
    else:
        src[key] = path.read_text(encoding="utf-8")

checks = {
    "quality": (
        "UltraHDR", "Balanced", "Performance", "ResolveStartupPreset",
        "graphicsMemorySize", "systemMemorySize", "Application.targetFrameRate",
        "QualitySettings.shadowDistance", "camera.allowHDR", "renderPostProcessing",
        "QualityPresetKey", "PlayerPrefs.SetInt(QualityPresetKey", "ResetToAutomaticPreset",
        "SupportsUltraHDR", "System.Enum.IsDefined(typeof(QualityPreset), preset)",
        "System.Enum.IsDefined(typeof(QualityPreset), startupPreset)", "runtimeProfile", "ultraMinimumGraphicsMemoryMb = Mathf.Clamp(ultraMinimumGraphicsMemoryMb, 1024, 32768)", "private void OnDestroy()", "CreateDefaultProfile()", "globalVolume.sharedProfile = runtimeProfile", "previousSharedProfile = globalVolume.sharedProfile", "globalVolume.sharedProfile = previousSharedProfile", "ownsGlobalVolume = true", "GameObject ownedVolumeObject = globalVolume.gameObject", "globalVolume.sharedProfile = null", "Destroy(ownedVolumeObject)", "globalVolume.sharedProfile = previousSharedProfile", "VolumeProfile profile = runtimeProfile", "Destroy(runtimeProfile)"
    ),
    "governor": (
        "MobileFrameRateGovernor", "LastAverageFrameTimeMs", "slowFrameThresholdMs",
        "recoveryFrameThresholdMs", "StepDown", "StepUp", "automaticAdjustment",
        "qualityManager.SupportsUltraHDR", "QualityPreset.High",
        "sampleIntervalSeconds = Mathf.Max(1f",
        "recoveryFrameThresholdMs = Mathf.Clamp(recoveryFrameThresholdMs, 1f, slowFrameThresholdMs)",
        "slowSamplesBeforeDowngrade = Mathf.Max(1, slowSamplesBeforeDowngrade)"
    ),
    "daynight": ("fullDayDurationSeconds = Mathf.Max(60f", "ApplyLighting", "BuildAmbientGradient", "private static float SafeFinite", "SafeFinite(normalizedTime, timeOfDay)", "sun = directionalLight;\n            // Awake may run before a runtime-built scene assigns its sun.", "CaptureOriginalLighting();\n            fullDayDurationSeconds = Mathf.Max(60f, SafeFinite(dayDuration, 900f))"),
    "weather": ("WeatherPreset", "private static float SafeRainRate", "Mathf.Clamp(value, 0f, 10000f)", "rainParticles.Stop", "RenderSettings.fog",
                "System.Enum.IsDefined(typeof(WeatherPreset), next)", "private void OnDisable()",
                "CaptureFogSettings()", "originalFogEnabled", "originalFogMode", "originalFogColor", "originalFogDensity", "RenderSettings.fog = originalFogEnabled", "ParticleSystemStopBehavior.StopEmittingAndClear", "private static float SafeRainRate", "Mathf.Clamp(value, 0f, 10000f)")
}
for key, tokens in checks.items():
    if key in src:
        for token in tokens:
            if token not in src[key]:
                errors.append(f"{key} missing contract: {token}")


if "city_visuals" in src:
    for token in ("LoadOrCreateAsphaltMaterial", "PSR_Asphalt_Albedo.asset",
                  "PSR_Asphalt_Surface.mat", "ApplyRoadSurfaceMaterials();",
                  "MaterialPropertyBlock", 'properties.SetVector("_BaseMap_ST"',
                  'properties.SetVector("_MainTex_ST"'):
        if token not in src["city_visuals"]:
            errors.append(f"city road surface missing contract: {token}")
    if "sharedMaterial.mainTextureScale" in src["city_visuals"]:
        errors.append("road texture tiling must not mutate shared material state")
    for token in ("Rear Facade Window", "Side Facade Window", "MaterialCache",
                  "PrepareDecorative(obj)", "StaticEditorFlags.BatchingStatic",
                  "MakeEmissiveMaterial", "Warm Lamp Lens - emissive",
                  "BuildIntersectionMarkings(city, roadHalf)", "Zebra Crossing NS",
                  "Zebra Crossing EW", "Arterial Stop Line NS", "Arterial Stop Line EW",
                  "BuildRoofDetails(p, size, trim)", "Roof Parapet Front", "Roof Parapet Rear",
                  "Rooftop HVAC Unit", "Rooftop HVAC Fan", "BuildFacadeBalcony",
                  "Balcony Front Rail"):
        if token not in src["city_visuals"]:
            errors.append(f"city visuals missing contract: {token}")
    if "AddComponent<Light>()" in src["city_visuals"]:
        errors.append("city visuals must not create per-lamp point lights in the mobile baseline")

if errors:
    print("\n".join("ERROR: " + item for item in errors))
    sys.exit(1)
print("Phase 9 static checks passed: device-aware quality presets, adaptive frame-time governor, day/night and weather safety.")
print("Note: visual fidelity, HDR output, thermal behaviour and frame rate require Unity rendering and physical Android device tests.")
