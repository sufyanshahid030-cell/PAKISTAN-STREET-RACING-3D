#!/usr/bin/env python3
"""Phase 1 foundation checks. Static checks only; Unity compilation is separate."""
from pathlib import Path
import json
import sys

ROOT = Path(__file__).resolve().parents[1]
errors = []
version_file = ROOT / "ProjectSettings/ProjectVersion.txt"
manifest_file = ROOT / "Packages/manifest.json"
android_setup = ROOT / "Assets/Editor/AndroidBuildSetup.cs"
builder = ROOT / "Assets/Editor/PrototypeSceneBuilder.cs"
scene_validator = ROOT / "Assets/Editor/PrototypeSceneValidator.cs"
pause_menu = ROOT / "Assets/Scripts/UI/RacePauseMenu.cs"
safe_area = ROOT / "Assets/Scripts/UI/SafeAreaFitter.cs"
hold_control = ROOT / "Assets/Scripts/UI/HoldControlButton.cs"
mobile_input = ROOT / "Assets/Scripts/Vehicle/MobileVehicleInput.cs"
main_menu = ROOT / "Assets/Scripts/UI/MainMenuHUD.cs"
mode_catalog = ROOT / "Assets/Scripts/Modes/GameModeCatalog.cs"

for path in (version_file, manifest_file, android_setup, builder, scene_validator, main_menu, pause_menu, safe_area, hold_control, mobile_input, mode_catalog):
    if not path.is_file():
        errors.append(f"missing foundation file: {path.relative_to(ROOT)}")

if version_file.is_file() and "m_EditorVersion: 6000.0.38f1" not in version_file.read_text(encoding="utf-8"):
    errors.append("Unity editor pin must remain 6000.0.38f1")

if manifest_file.is_file():
    try:
        deps = json.loads(manifest_file.read_text(encoding="utf-8")).get("dependencies", {})
        for package in ("com.unity.render-pipelines.universal", "com.unity.ugui"):
            if package not in deps:
                errors.append(f"required Unity package missing: {package}")
    except (json.JSONDecodeError, OSError) as exc:
        errors.append(f"invalid package manifest: {exc}")

if android_setup.is_file():
    source = android_setup.read_text(encoding="utf-8")
    for token in ('com.sufyanshahid.psr3d', 'AndroidSdkVersions.AndroidApiLevel29',
                  'AndroidArchitecture.ARM64', 'ScriptingImplementation.IL2CPP',
                  'UIOrientation.LandscapeLeft', 'BuildTarget.Android',
                  'Assets/Scenes/Prototype.unity', 'Builds/Android/PSR-Android-ARM64.apk',
                  'Builds/Android/PSR-Android-ARM64.staging.apk',
                  'new FileInfo(stagingOutput).Length == 0',
                  'File.Copy(stagingOutput, absoluteOutput, true)',
                  'File.Delete(stagingOutput)',
                  'The previous verified APK, if present, was preserved.',
                  'finally',
                  'PrototypeSceneValidator.ValidatePrototypeScene()',
                  'Application.unityVersion',
                  'BuildPipeline.IsBuildTargetSupported',
                  'Android Build Support is unavailable',
                  'ValidateAndroidSettings();',
                  'ValidateBuildSceneConfiguration();',
                  'PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android)',
                  'PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64',
                  'PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android)',
                  'EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes',
                  'Build settings must contain only the enabled prototype scene.'):
        if token not in source:
            errors.append(f"Android build foundation missing: {token}")

if builder.is_file():
    source = builder.read_text(encoding="utf-8")
    if "Create Prototype Scene" not in source:
        errors.append("prototype scene generator menu is missing")
    required_wiring = (
        "DayNightCycle", "dayNight.Configure(light, 900f)",
        "headlightController.Configure(dayNight, new Light[] { leftHeadlight, rightHeadlight })",
        "MobileFrameRateGovernor", "VehicleCameraSwitcher",
        "switcher.Configure(chase, cockpit)", "MobileVehicleInput",
        "RaceSessionManager", "race.Configure(3, car.transform, 1)",
        "PlayerProgression", "CreateRaceGate", "CreateHoldButton",
        "VehicleHUD", "RaceHUD", "RaceResultsHUD", "RacePauseMenu", "GarageHUD",
        "VehicleHeadlightController", "HeadlightHUD", "WeatherController",
        "VisualQualityHUD", "WeatherHUD", "NitroHUD", "CameraToggleButton",
        "EventSystem", "StandaloneInputModule", "SafeAreaFitter", "canvasObject.AddComponent<SafeAreaFitter>()", "CreateParkingMark",
        "MainMenuHUD", "mainMenu.Configure(car.transform, race, garagePanel, careerPanel, settingsPanel, modesPanel, qualityHud, weatherHud)",
        "GameObject modesPanel = new GameObject(\"Game Modes Screen\"",
        "championshipStartButton.transform.SetParent(modesPanel.transform, false)",
        "modesPanel.SetActive(false)",
        "pauseMainMenuButton.GetComponent<Button>().onClick.AddListener",
        "mainMenu.OpenMenu()",
        "SetAnchoredRect(timeTrialStatus.transform",
        "SetAnchoredRect(parkingStatusText.transform",
        "SetAnchoredRect(policeStatusText.transform",
        "SetAnchoredRect(dragText.transform",
        "GameObject settingsPanel = new GameObject(\"Settings Screen\"",
        "settingsPanel.SetActive(false)",
        "new Color(0.012f, 0.025f, 0.045f, 0.82f)",
        "GameObject careerPanel = new GameObject(\"Career and Story Screen\"",
        "storyChapterText.transform.SetParent(careerPanel.transform, false)",
        "careerPanel.SetActive(false)",
        "GameObject garagePanel = new GameObject(\"Garage Screen\"",
        "garageVehicleText.transform.SetParent(garageContent.transform, false)",
        "garageScroll.transform.SetParent(garagePanel.transform, false)",
        "garageContent.transform.SetParent(garageViewport.transform, false)",
        "scroll.vertical = true",
        "garagePanel.SetActive(false)",
        "CareerEventController", "careerController.Configure(race, progression)",
        "CareerEventControllerHUD", "ChampionshipSeriesController",
        "championship.Configure(progression, 5)", "ChampionshipHUD",
        "StoryChapterController", "TimeTrialController", "ParkingChallengeController",
        "DragRaceController", "DriftScoreController", "PoliceChaseController",
    )
    for token in required_wiring:
        if token not in source:
            errors.append(f"prototype core wiring missing: {token}")
    if source.count("new Color(0.012f, 0.025f, 0.045f, 0.82f)") < 3:
        errors.append("career, game modes and settings screens must use translucent backgrounds")
    progression_at = source.find("PlayerProgression progression = car.AddComponent<PlayerProgression>();")
    race_config_at = source.find("race.Configure(3, car.transform, 1);")
    if progression_at < 0 or race_config_at < 0 or progression_at > race_config_at:
        errors.append("PlayerProgression must be attached before RaceSessionManager.Configure")

if pause_menu.is_file():
    source = pause_menu.read_text(encoding="utf-8")
    for token in ("Time.timeScale > 0.0001f", "if (paused && Time.timeScale",
                  "private float previousTimeScale = 1f;",
                  "previousTimeScale = Mathf.Max(0f, Time.timeScale);",
                  "if (paused)", "else if (isPaused)", "Time.timeScale = 0f;", "Time.timeScale = previousTimeScale;",
                  "Time.timeScale = previousTimeScale;", "mobileInput.ReleaseAll()",
                  "vehicle.ClearInputs()", "nitro.SetBoost(false)"):
        if token not in source:
            errors.append(f"pause menu lifecycle safety missing: {token}")
    if "Time.timeScale = 1f;" in source:
        errors.append("pause menu must restore the prior time scale instead of forcing global unpause")

if main_menu.is_file():
    source = main_menu.read_text(encoding="utf-8")
    for token in ('"LegacyRuntime.ttf"', "text.raycastTarget = false", "qualitySettings.CycleQuality()", "qualitySettings.ResetAutomatic()", "weatherSettings.CycleWeather()", "ReturnFromGarage", "ReturnFromCareer", "ReturnFromModes", "ReturnFromSettings", "private void OnEnable()", "private void OnDisable()", "lifecycleInitialized", "if (lifecycleInitialized && menuOpen)", "private void OnDestroy()", "private float previousTimeScale = 1f;", "previousTimeScale = Mathf.Max(0f, Time.timeScale);", "if (lifecycleInitialized && menuOpen)", "Time.timeScale = previousTimeScale;",
        "new Color(0.012f, 0.028f, 0.052f, 0.78f)", "Input.GetKeyDown(KeyCode.Escape)", "ReturnFromGarage()", "ReturnFromCareer()", "ReturnFromModes()", "ReturnFromSettings()", "BuildModeCatalog()", "ALL 15 GAME MODES", "GetAvailabilityLabel(mode.mode)"):
        if token not in source:
            errors.append(f"main menu UI contract missing: {token}")

    start_at = source.find("private void Start()")
    destroy_at = source.find("private void OnDestroy()", start_at)
    start_body = source[start_at:destroy_at] if start_at >= 0 and destroy_at > start_at else ""
    if not start_body or start_body.find("previousTimeScale = Mathf.Max(0f, Time.timeScale);") > start_body.find("Time.timeScale = 0f;"):
        errors.append("main menu must capture the prior time scale before pausing at startup")
    open_at = source.find("public void OpenMenu()")
    close_at = source.find("public void CloseMenu()", open_at)
    open_body = source[open_at:close_at] if open_at >= 0 and close_at > open_at else ""
    if "if (!menuOpen)" not in open_body or "previousTimeScale = Mathf.Max(0f, Time.timeScale);" not in open_body:
        errors.append("main menu must capture the current time scale when opening from closed state")
    close_end = source.find("private static Text MakeText", close_at)
    close_body = source[close_at:close_end] if close_at >= 0 and close_end > close_at else ""
    if "Time.timeScale = previousTimeScale;" not in close_body:
        errors.append("main menu close must restore the captured time scale")
    disable_at = source.find("private void OnDisable()")
    destroy_at = source.find("private void OnDestroy()", disable_at)
    disable_body = source[disable_at:destroy_at] if disable_at >= 0 and destroy_at > disable_at else ""
    if "if (lifecycleInitialized && menuOpen)" not in disable_body or "Time.timeScale = previousTimeScale;" not in disable_body:
        errors.append("main menu disable must restore the captured time scale while open")
    enable_at = source.find("private void OnEnable()")
    enable_end = source.find("private void OnDisable()", enable_at)
    enable_body = source[enable_at:enable_end] if enable_at >= 0 and enable_end > enable_at else ""
    if "!lifecycleInitialized || !menuOpen" not in enable_body or "Time.timeScale = 0f;" not in enable_body:
        errors.append("main menu re-enable must safely resume its open-menu pause state")

if mode_catalog.is_file():
    source = mode_catalog.read_text(encoding="utf-8")
    for token in ("GetAvailabilityLabel", "ONLINE SERVICE REQUIRED", "CAREER PROTOTYPE",
                  "STORY PROTOTYPE", "WORLD PROTOTYPE", "RACE PROTOTYPE",
                  "PROTOTYPE READY", "IN DEVELOPMENT"):
        if token not in source:
            errors.append(f"game mode availability contract missing: {token}")
    for token in ("GameModeInfo item = All[i];", "item == null", "string.IsNullOrWhiteSpace(item.title)",
                  "item.requiresNetwork != networkMode", "if (!seen[i])"):
        if token not in source:
            errors.append(f"game mode catalog integrity check missing: {token}")

if scene_validator.is_file():
    source = scene_validator.read_text(encoding="utf-8")
    canvas_declaration = source.find("Canvas[] canvases = Find<Canvas>(roots);")
    canvas_use = source.find("mainMenu.transform != canvases[0].transform")
    canvas_guard = source.find("if (canvases.Length != 1 || canvases[0].renderMode != RenderMode.ScreenSpaceOverlay)")
    if canvas_declaration < 0 or canvas_use < 0 or canvas_declaration > canvas_use:
        errors.append("Canvas collection must be declared before menu hierarchy validation uses it")
    if canvas_guard < 0 or canvas_guard > canvas_use:
        errors.append("Canvas collection must be validated as exactly one before indexing canvases[0]")

    for token in (
        'MenuItem("PSR/Validate Prototype Scene")',
        'EditorSceneManager.OpenScene',
        'Require<ArcadeVehicleController>',
        'Require<Rigidbody>',
        'Require<MobileVehicleInput>',
        'Require<VehicleHeadlightController>',
        'Require<VehicleCameraSwitcher>',
        'RequireSingle<VisualQualityManager>',
        'RequireSingle<MobileFrameRateGovernor>',
        'RequireSingle<DayNightCycle>',
        'RequireSingle<RaceSessionManager>',
        'RequireSingle<WeatherController>',
        'RequireSingle<VehicleHUD>',
        'RequireSingle<RaceHUD>',
        'RequireSingle<RaceResultsHUD>',
        'RequireSingle<GarageHUD>',
        'RequireSingle<GarageSelection>',
        'RequireSingle<VehicleUpgradeSystem>',
        'RequireSingle<CareerEventController>',
        'RequireSingle<CareerEventControllerHUD>',
        'RequireSingle<ChampionshipSeriesController>',
        'RequireSingle<ChampionshipHUD>',
        'RequireSingle<StoryChapterController>',
        'RequireSingle<TimeTrialController>',
        'RequireSingle<ParkingChallengeController>',
        'RequireSingle<DragRaceController>',
        'RequireSingle<DriftScoreController>',
        'Require<GraphicRaycaster>',
        'RequireSingle<RacePauseMenu>',
        'RequireSingle<MainMenuHUD>',
        'RequireSingle<SafeAreaFitter>',
        'exactly one active AudioListener',
        'GameObjectUtility.GetMonoBehavioursWithMissingScriptCount',
        'missing script component(s)',
        'Only the active chase camera must carry the MainCamera tag.',
        'Both gameplay cameras must render to the primary mobile display.',
        'exactly one enabled gameplay camera',
        'qualitySerialized.FindProperty("gameCameras")',
        'qualityCameras.arraySize != 2',
        'RenderMode.ScreenSpaceOverlay',
        'CanvasScaler.ScaleMode.ScaleWithScreenSize',
        'exactly one active EventSystem',
        'BaseInputModule inputModule = eventSystems[0].GetComponent<BaseInputModule>()',
        'inputModule == null || !inputModule.enabled',
        'enabled UI input module for Android touch events',
        'mainMenu.GaragePanel == null || mainMenu.GaragePanel.activeSelf',
        'RequireAssignedReference(mainMenu, "root"',
        'RequireAssignedReference(mainMenu, "sectionTitle"',
        'RequireAssignedReference(mainMenu, "sectionDescription"',
        'RequireAssignedReference(mainMenu, "playButton"',
        'RequireAssignedReference(mainMenu, "canvasGroup"',
        'Main menu must start visible with its CanvasGroup assigned.',
        'Garage screen is missing vehicle, paint, purchase, upgrade or return controls.',
        'mainMenu.CareerPanel == null || mainMenu.CareerPanel.activeSelf',
        'Career/story screen is missing event, story or return controls.',
        'mainMenu.SettingsPanel == null || mainMenu.SettingsPanel.activeSelf',
        'Settings screen is missing graphics, automatic preset, weather or return controls.',
        'mainMenu.ModesPanel == null || mainMenu.ModesPanel.activeSelf',
        'Game modes screen is missing championship, parking, time-trial, police or return controls.',
        'All menu screens must be separate siblings under the same Canvas.',
        'mainMenu.transform != canvases[0].transform',
        'Canvas[] canvases = Find<Canvas>(roots);',
        'menuRootTransform.parent != mainMenu.transform',
        'screen.transform.parent != mainMenu.transform',
        'uniqueMenuScreens.Add(screen)',
        'RequireReference(mainMenu, "qualitySettings"',
        'RequireReference(mainMenu, "weatherSettings"',
        'Pause screen must provide a return-to-main-menu button.',
        'RequireSingle<PoliceChaseController>',
        'RequireReference(vehicleHud, "vehicle", playerVehicle',
        'RequireReference(raceHud, "race", race',
        'RequireReference(resultsHud, "race", race',
        'RequireReference(resultsHud, "progression", progression',
        'RequireReference(pauseMenu, "race", race',
        'RequireReference(chaseFollow, "target", race.PlayerTransform',
        'RequireReference(weather, "player", race.PlayerTransform',
        'headlightArray.arraySize != 2',
        'RequireAssignedReference(weather, "rainParticles"',
        'policeArray.arraySize != 2',
        'Each police vehicle needs a Rigidbody and vehicle controller',
        'control.Input != mobileInput',
        'control.AssignedControl',
        'gate.Race != race',
        'gate.GateIndex',
        'gateCollider.isTrigger',
        'switcher.ChaseCamera',
        'switcher.CockpitCamera',
        'GetComponent<AudioListener>()',
        'race.PlayerTransform.GetComponent<PlayerProgression>()',
        'Require<EventSystem>',
        'WaypointAIDriver[] aiDrivers',
        'Expected two enabled waypoint AI rivals',
        'distinct 6/4 junction priorities',
        'TrafficJunctionController[] junctions',
        'Expected one prototype junction reservation zone',
        'controls.Length != 7',
        'gates.Length != 3',
        'cameras.Length != 2',
        'race.CompetitorCount != 3',
        'RequireReference(career, "race", race',
        'RequireReference(career, "progression", progression',
        'RequireReference(championshipHud, "championship", championship',
        'RequireReference(championshipHud, "race", race',
        'RequireAssignedReference(careerHud, "startButton"',
        'RequireAssignedReference(championshipHud, "startButton"',
        'RequireSingle<MainMenuHUD>',
        'RequireSingle<RaceSessionManager>',
        'RequireSingle<VehicleHUD>',
        'RequireSingle<RaceHUD>',
        'RequireSingle<RaceResultsHUD>',
        'RequireSingle<RacePauseMenu>',
        'RequireSingle<VisualQualityManager>',
        'RequireSingle<WeatherController>',
        'Expected exactly one ',
        'GameModeCatalog.ValidateCatalog(out modeCatalogError)',
        'Game mode catalog is invalid:',
        'CareerEventCatalog.ValidateCatalog(out careerCatalogError)',
        'Career event catalog is invalid:',
        'StoryChapterCatalog.ValidateCatalog(out storyCatalogError)',
        'Story chapter catalog is invalid:',
    ):
        if token not in source:
            errors.append(f"prototype scene acceptance validator missing check: {token}")

if safe_area.is_file():
    source = safe_area.read_text(encoding="utf-8")
    for token in ("Screen.safeArea", "rectTransform.anchorMin", "rectTransform.anchorMax", "lastWidth", "lastHeight"):
        if token not in source:
            errors.append(f"Android safe-area support missing: {token}")

if hold_control.is_file():
    source = hold_control.read_text(encoding="utf-8")
    for token in ("private readonly HashSet<int> activePointerIds = new HashSet<int>();", "ReleaseAllPointers();\n            input = target;", "private void OnDisable() { ReleaseAllPointers(); }", "activePointerIds.Add(eventData.pointerId);", "activePointerIds.Remove(pointerId)", "if (activePointerIds.Count == 0) ApplyReleased();", "public void OnPointerExit(PointerEventData eventData)", "ReleasePointer(eventData.pointerId);", "private int SourceId => GetInstanceID();", "input.SetThrottleHeld(SourceId, 1f, true)", "input.SetThrottleHeld(SourceId, 1f, false)", "input.SetThrottleHeld(SourceId, -1f, true)", "input.SetThrottleHeld(SourceId, -1f, false)", "input.SetNitroHeld(SourceId, true)", "input.SetNitroHeld(SourceId, false)"):
        if token not in source:
            errors.append(f"mobile touch release safety missing: {token}")

if mobile_input.is_file():
    source = mobile_input.read_text(encoding="utf-8")
    for token in ("SetSteeringHeld(int sourceId", "SetThrottleHeld(int sourceId", "SetBrakeHeld(int sourceId",
                  "SetHandbrakeHeld(int sourceId", "SetNitroHeld(int sourceId", "throttleSources",
                  "forward && reverse ? 0f : strongest", "leftSources.Clear()", "throttleSources.Clear()",
                  "brakeSources.Clear()", "handbrakeSources.Clear()", "nitroSources.Clear()"):
        if token not in source:
            errors.append(f"mobile input source arbitration missing: {token}")

if errors:
    print("PHASE 1 FOUNDATION: FAILED")
    for error in errors:
        print(f"- {error}")
    sys.exit(1)

print("PHASE 1 FOUNDATION: STATIC CHECKS PASSED")
print("Unity pin, URP/UGUI, prototype generator and Android ARM64/API 29 configuration are present.")
print("This does not prove Unity compilation, scene generation, APK creation or device compatibility.")
