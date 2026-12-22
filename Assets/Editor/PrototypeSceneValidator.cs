#if UNITY_EDITOR
using System;
using PakistanStreetRacing;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class PrototypeSceneValidator
{
    private const string ScenePath = "Assets/Scenes/Prototype.unity";

    [MenuItem("PSR/Validate Prototype Scene")]
    public static void ValidatePrototypeScene()
    {
        try
        {
            if (!System.IO.File.Exists(ScenePath))
                PrototypeSceneBuilder.CreatePrototypeScene();

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            if (!scene.IsValid() || !scene.isLoaded)
                throw new InvalidOperationException("Prototype scene could not be opened.");

            GameObject[] roots = scene.GetRootGameObjects();
            int count = 0;
            foreach (GameObject root in roots)
            {
                Transform[] hierarchy = root.GetComponentsInChildren<Transform>(true);
                count += hierarchy.Length;
                foreach (Transform node in hierarchy)
                {
                    int missingScripts = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(node.gameObject);
                    if (missingScripts > 0)
                        throw new InvalidOperationException("Prototype contains " + missingScripts +
                            " missing script component(s) on: " + node.name);
                }
            }

            Require<ArcadeVehicleController>(roots, "player driving controller");
            Require<Rigidbody>(roots, "player rigidbody");
            Require<MobileVehicleInput>(roots, "mobile input");
            Require<VehicleHeadlightController>(roots, "automatic headlights");
            Require<VehicleCameraSwitcher>(roots, "camera switcher");
            RequireSingle<VisualQualityManager>(roots, "quality manager");
            RequireSingle<MobileFrameRateGovernor>(roots, "mobile frame-rate governor");
            RequireSingle<DayNightCycle>(roots, "day/night cycle");
            RequireSingle<WeatherController>(roots, "weather controller");
            RequireSingle<RaceSessionManager>(roots, "race session");
            RequireSingle<VehicleHUD>(roots, "vehicle HUD");
            RequireSingle<RaceHUD>(roots, "race HUD");
            RequireSingle<RaceResultsHUD>(roots, "race results HUD");
            RequireSingle<RacePauseMenu>(roots, "pause/restart menu");
            string modeCatalogError;
            if (!GameModeCatalog.ValidateCatalog(out modeCatalogError))
                throw new InvalidOperationException("Game mode catalog is invalid: " + modeCatalogError);
            string careerCatalogError;
            if (!CareerEventCatalog.ValidateCatalog(out careerCatalogError))
                throw new InvalidOperationException("Career event catalog is invalid: " + careerCatalogError);
            string storyCatalogError;
            if (!StoryChapterCatalog.ValidateCatalog(out storyCatalogError))
                throw new InvalidOperationException("Story chapter catalog is invalid: " + storyCatalogError);
            MainMenuHUD mainMenu = RequireSingle<MainMenuHUD>(roots, "premium main menu HUD");
            RequireAssignedReference(mainMenu, "root", "main menu root");
            RequireAssignedReference(mainMenu, "sectionTitle", "main menu section title");
            RequireAssignedReference(mainMenu, "sectionDescription", "main menu section description");
            RequireAssignedReference(mainMenu, "playButton", "main menu play button");
            RequireAssignedReference(mainMenu, "canvasGroup", "main menu canvas group");
            SerializedObject menuSerialized = new SerializedObject(mainMenu);
            SerializedProperty menuRoot = menuSerialized.FindProperty("root");
            SerializedProperty menuCanvasGroup = menuSerialized.FindProperty("canvasGroup");
            if (menuRoot == null || menuRoot.objectReferenceValue == null ||
                !((GameObject)menuRoot.objectReferenceValue).activeSelf ||
                menuCanvasGroup == null || menuCanvasGroup.objectReferenceValue == null)
                throw new InvalidOperationException("Main menu must start visible with its CanvasGroup assigned.");
            if (mainMenu.GaragePanel == null || mainMenu.GaragePanel.activeSelf)
                throw new InvalidOperationException("Main menu must bind a separate garage screen that starts hidden.");
            if (mainMenu.GaragePanel.GetComponentsInChildren<Button>(true).Length < 8)
                throw new InvalidOperationException("Garage screen is missing vehicle, paint, purchase, upgrade or return controls.");
            if (mainMenu.CareerPanel == null || mainMenu.CareerPanel.activeSelf ||
                mainMenu.CareerPanel.GetComponentsInChildren<Button>(true).Length < 3)
                throw new InvalidOperationException("Career/story screen is missing event, story or return controls.");
            if (mainMenu.SettingsPanel == null || mainMenu.SettingsPanel.activeSelf ||
                mainMenu.SettingsPanel.GetComponentsInChildren<Button>(true).Length < 3)
                throw new InvalidOperationException("Settings screen is missing graphics, automatic preset, weather or return controls.");
            if (mainMenu.ModesPanel == null || mainMenu.ModesPanel.activeSelf ||
                mainMenu.ModesPanel.GetComponentsInChildren<Button>(true).Length < 5)
                throw new InvalidOperationException("Game modes screen is missing championship, parking, time-trial, police or return controls.");

            Canvas[] canvases = Find<Canvas>(roots);
            if (canvases.Length != 1 || canvases[0].renderMode != RenderMode.ScreenSpaceOverlay)
                throw new InvalidOperationException("Prototype must use one screen-space overlay HUD canvas.");

            // All menu screens must be separate siblings under the same Canvas.
            // This prevents a screen from being hidden behind another panel or
            // accidentally deactivating the HUD/menu controller itself.
            GameObject[] menuScreens =
            {
                mainMenu.GaragePanel, mainMenu.CareerPanel,
                mainMenu.SettingsPanel, mainMenu.ModesPanel
            };
            System.Collections.Generic.HashSet<GameObject> uniqueMenuScreens =
                new System.Collections.Generic.HashSet<GameObject>();
            if (mainMenu.transform != canvases[0].transform ||
                mainMenu.transform.Find("PSR Main Menu") == null)
                throw new InvalidOperationException("Main menu controller and root must belong to the primary HUD Canvas.");
            Transform menuRootTransform = mainMenu.transform.Find("PSR Main Menu");
            if (menuRootTransform.parent != mainMenu.transform ||
                menuRootTransform.GetComponent<CanvasGroup>() == null)
                throw new InvalidOperationException("Main menu root must be a direct Canvas child with a CanvasGroup.");
            foreach (GameObject screen in menuScreens)
            {
                if (screen == null || screen == menuRootTransform.gameObject ||
                    screen.transform.parent != mainMenu.transform || screen.activeSelf ||
                    !uniqueMenuScreens.Add(screen))
                    throw new InvalidOperationException("Garage, career, settings and modes screens must be distinct, hidden direct children of the HUD Canvas.");
            }
            RequireReference(mainMenu, "qualitySettings",
                Require<VisualQualityHUD>(roots, "visual quality HUD"), "main menu graphics settings");
            RequireReference(mainMenu, "weatherSettings",
                Require<WeatherHUD>(roots, "weather HUD"), "main menu weather settings");
            bool hasPauseMainMenuButton = false;
            foreach (Button button in Find<Button>(roots))
                if (button != null && button.name == "MAIN MENU Button") hasPauseMainMenuButton = true;
            if (!hasPauseMainMenuButton)
                throw new InvalidOperationException("Pause screen must provide a return-to-main-menu button.");
            RequireSingle<GarageHUD>(roots, "garage HUD");
            RequireSingle<GarageSelection>(roots, "garage selection");
            RequireSingle<VehicleUpgradeSystem>(roots, "vehicle upgrade system");
            RequireSingle<DriftScoreController>(roots, "drift scoring");
            RequireSingle<NitroBoostController>(roots, "nitro boost");
            RequireSingle<DragRaceController>(roots, "drag race controller");
            RequireSingle<ParkingChallengeController>(roots, "parking challenge controller");
            RequireSingle<TimeTrialController>(roots, "time trial controller");
            RequireSingle<StoryChapterController>(roots, "story chapter controller");
            RequireSingle<CareerEventController>(roots, "career event controller");
            RequireSingle<CareerEventControllerHUD>(roots, "career event HUD");
            RequireSingle<ChampionshipSeriesController>(roots, "championship series controller");
            RequireSingle<ChampionshipHUD>(roots, "championship HUD");
            Require<EventSystem>(roots, "event system");
            Require<GraphicRaycaster>(roots, "HUD graphic raycaster");
            RequireSingle<SafeAreaFitter>(roots, "Android HUD safe-area fitter");
            CanvasScaler canvasScaler = canvases[0].GetComponent<CanvasScaler>();
            if (canvasScaler == null || canvasScaler.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize ||
                canvasScaler.referenceResolution.x < 1280f || canvasScaler.referenceResolution.y < 720f)
                throw new InvalidOperationException("HUD canvas must scale from a landscape reference resolution.");
            EventSystem[] eventSystems = Find<EventSystem>(roots);
            if (eventSystems.Length != 1 || !eventSystems[0].gameObject.activeInHierarchy)
                throw new InvalidOperationException("Prototype must have exactly one active EventSystem for touch UI.");
            BaseInputModule inputModule = eventSystems[0].GetComponent<BaseInputModule>();
            if (inputModule == null || !inputModule.enabled)
                throw new InvalidOperationException("Active EventSystem must have an enabled UI input module for Android touch events.");

            MobileVehicleInput mobileInput = Require<MobileVehicleInput>(roots, "mobile input");
            HoldControlButton[] controls = Find<HoldControlButton>(roots);
            if (controls.Length != 7)
                throw new InvalidOperationException("Expected exactly seven mobile driving hold controls; found " + controls.Length + ".");
            System.Collections.Generic.HashSet<HoldControlButton.Control> assignedControls =
                new System.Collections.Generic.HashSet<HoldControlButton.Control>();
            foreach (HoldControlButton control in controls)
            {
                if (control.Input != mobileInput)
                    throw new InvalidOperationException("A mobile hold control is not wired to the player input component: " + control.name);
                if (!assignedControls.Add(control.AssignedControl))
                    throw new InvalidOperationException("Duplicate mobile hold control: " + control.AssignedControl);
            }
            if (assignedControls.Count != 7)
                throw new InvalidOperationException("One or more mobile driving controls are missing.");

            WaypointAIDriver[] aiDrivers = Find<WaypointAIDriver>(roots);
            if (aiDrivers.Length != 2)
                throw new InvalidOperationException("Expected two enabled waypoint AI rivals; found " + aiDrivers.Length + ".");
            foreach (WaypointAIDriver driver in aiDrivers)
            {
                if (!driver.enabled || driver.GetComponent<ArcadeVehicleController>() == null ||
                    driver.GetComponent<Rigidbody>() == null)
                    throw new InvalidOperationException("AI rival must have an enabled waypoint driver, vehicle controller and Rigidbody: " + driver.name);
            }
            if (!((aiDrivers[0].JunctionPriority == 6 && aiDrivers[1].JunctionPriority == 4) ||
                  (aiDrivers[0].JunctionPriority == 4 && aiDrivers[1].JunctionPriority == 6)))
                throw new InvalidOperationException("Prototype AI rivals must have distinct 6/4 junction priorities.");
            TrafficJunctionController[] junctions = Find<TrafficJunctionController>(roots);
            if (junctions.Length != 1)
                throw new InvalidOperationException("Expected one prototype junction reservation zone; found " + junctions.Length + ".");
            BoxCollider junctionZone = junctions[0].GetComponent<BoxCollider>();
            if (junctionZone == null || !junctionZone.isTrigger)
                throw new InvalidOperationException("Prototype junction must use a trigger BoxCollider.");

            TrafficSignalController[] trafficSignals = Find<TrafficSignalController>(roots);
            if (trafficSignals.Length != 2)
                throw new InvalidOperationException("Expected two timed traffic signals on the prototype AI lanes; found " + trafficSignals.Length + ".");
            foreach (TrafficSignalController signal in trafficSignals)
            {
                BoxCollider stopLine = signal.GetComponent<BoxCollider>();
                if (stopLine == null || stopLine.isTrigger)
                    throw new InvalidOperationException("Traffic signal must have a solid stop-line BoxCollider: " + signal.name);
            }

            RaceSessionManager race = RequireSingle<RaceSessionManager>(roots, "race session");
            RaceGate[] gates = Find<RaceGate>(roots);
            if (gates.Length != 3)
                throw new InvalidOperationException("Expected three prototype race gates; found " + gates.Length + ".");
            bool[] gateIndexes = new bool[3];
            foreach (RaceGate gate in gates)
            {
                if (gate.Race != race || gate.GateIndex < 0 || gate.GateIndex >= gateIndexes.Length)
                    throw new InvalidOperationException("Race gate has an invalid index or is bound to another race session: " + gate.name);
                if (gateIndexes[gate.GateIndex])
                    throw new InvalidOperationException("Duplicate race gate index: " + gate.GateIndex);
                gateIndexes[gate.GateIndex] = true;
                BoxCollider gateCollider = gate.GetComponent<BoxCollider>();
                if (gateCollider == null || !gateCollider.isTrigger)
                    throw new InvalidOperationException("Race gate must use a trigger BoxCollider: " + gate.name);
            }

            Camera[] cameras = Find<Camera>(roots);
            if (cameras.Length != 2)
                throw new InvalidOperationException("Prototype must contain exactly the chase and cockpit cameras.");

            VehicleCameraSwitcher switcher = Require<VehicleCameraSwitcher>(roots, "camera switcher");
            if (switcher.ChaseCamera == null || switcher.CockpitCamera == null ||
                switcher.ChaseCamera == switcher.CockpitCamera)
                throw new InvalidOperationException("Camera switcher must reference distinct chase and cockpit cameras.");
            if (switcher.ChaseCamera.GetComponent<AudioListener>() == null ||
                switcher.CockpitCamera.GetComponent<AudioListener>() == null)
                throw new InvalidOperationException("Both camera views must have an AudioListener for switching.");
            if (!switcher.ChaseCamera.enabled || switcher.CockpitCamera.enabled ||
                !switcher.ChaseCamera.GetComponent<AudioListener>().enabled ||
                switcher.CockpitCamera.GetComponent<AudioListener>().enabled)
                throw new InvalidOperationException("Prototype must start in chase view with exactly its chase AudioListener enabled.");
            if (!switcher.ChaseCamera.CompareTag("MainCamera") ||
                switcher.CockpitCamera.CompareTag("MainCamera"))
                throw new InvalidOperationException("Only the active chase camera must carry the MainCamera tag.");
            if (switcher.ChaseCamera.targetDisplay != 0 || switcher.CockpitCamera.targetDisplay != 0)
                throw new InvalidOperationException("Both gameplay cameras must render to the primary mobile display.");
            int enabledCameras = 0;
            foreach (Camera camera in cameras)
                if (camera.enabled && camera.gameObject.activeInHierarchy) enabledCameras++;
            if (enabledCameras != 1)
                throw new InvalidOperationException("Prototype must start with exactly one enabled gameplay camera; found " + enabledCameras + ".");
            int enabledListeners = 0;
            AudioListener[] listeners = Find<AudioListener>(roots);
            foreach (AudioListener listener in listeners)
                if (listener.enabled && listener.gameObject.activeInHierarchy) enabledListeners++;
            if (enabledListeners != 1)
                throw new InvalidOperationException("Prototype must have exactly one active AudioListener; found " + enabledListeners + ".");

            VisualQualityManager quality = RequireSingle<VisualQualityManager>(roots, "quality manager");
            SerializedObject qualitySerialized = new SerializedObject(quality);
            SerializedProperty qualityCameras = qualitySerialized.FindProperty("gameCameras");
            if (qualityCameras == null || qualityCameras.arraySize != 2 ||
                qualityCameras.GetArrayElementAtIndex(0).objectReferenceValue != switcher.ChaseCamera ||
                qualityCameras.GetArrayElementAtIndex(1).objectReferenceValue != switcher.CockpitCamera)
                throw new InvalidOperationException("Graphics quality manager must control both gameplay cameras.");

            if (race.PlayerTransform == null || race.CompetitorCount != 3)
                throw new InvalidOperationException("Race session must bind exactly one player and two AI competitors.");
            PlayerProgression progression = Require<PlayerProgression>(roots, "player progression");

            // Validate the critical player-to-HUD/camera/world references, not only
            // the presence of components. A generated scene with null references
            // can compile successfully but still be unplayable.
            ArcadeVehicleController playerVehicle = race.PlayerTransform.GetComponent<ArcadeVehicleController>();
            MobileVehicleInput playerInput = race.PlayerTransform.GetComponent<MobileVehicleInput>();
            NitroBoostController playerNitro = race.PlayerTransform.GetComponent<NitroBoostController>();
            if (playerVehicle == null || playerInput == null || playerNitro == null)
                throw new InvalidOperationException("Player root must contain driving, mobile input and nitro components.");
            VehicleHUD vehicleHud = RequireSingle<VehicleHUD>(roots, "vehicle HUD");
            RequireReference(vehicleHud, "vehicle", playerVehicle, "vehicle HUD player controller");
            RequireReference(vehicleHud, "mobileInput", playerInput, "vehicle HUD mobile input coordinator");
            RequireAssignedReference(vehicleHud, "speedText", "vehicle speed label");
            RaceHUD raceHud = RequireSingle<RaceHUD>(roots, "race HUD");
            RequireReference(raceHud, "race", race, "race HUD session");
            RequireAssignedReference(raceHud, "timerText", "race timer label");
            RequireAssignedReference(raceHud, "statusText", "race status label");
            RaceResultsHUD resultsHud = RequireSingle<RaceResultsHUD>(roots, "race results HUD");
            RequireReference(resultsHud, "race", race, "race results session");
            RequireReference(resultsHud, "progression", progression, "race results progression");
            RequireAssignedReference(resultsHud, "panel", "race results panel");
            RequireAssignedReference(resultsHud, "resultText", "race results label");
            RequireAssignedReference(resultsHud, "raceAgainButton", "race again button");
            RacePauseMenu pauseMenu = RequireSingle<RacePauseMenu>(roots, "pause/restart menu");
            RequireReference(pauseMenu, "race", race, "pause menu race session");
            RequireAssignedReference(pauseMenu, "panel", "pause panel");
            RequireAssignedReference(pauseMenu, "pauseButton", "pause button");
            RequireAssignedReference(pauseMenu, "resumeButton", "resume button");
            RequireAssignedReference(pauseMenu, "restartButton", "restart button");

            VehicleCameraFollow chaseFollow = switcher.ChaseCamera.GetComponent<VehicleCameraFollow>();
            if (chaseFollow == null)
                throw new InvalidOperationException("Chase camera is missing its follow controller.");
            RequireReference(chaseFollow, "target", race.PlayerTransform, "chase camera player target");
            VehicleHeadlightController headlightController = Require<VehicleHeadlightController>(roots, "automatic headlights");
            RequireAssignedReference(headlightController, "dayNightCycle", "headlight day/night reference");
            SerializedObject headlightSerialized = new SerializedObject(headlightController);
            SerializedProperty headlightArray = headlightSerialized.FindProperty("headlights");
            if (headlightArray == null || headlightArray.arraySize != 2 ||
                headlightArray.GetArrayElementAtIndex(0).objectReferenceValue == null ||
                headlightArray.GetArrayElementAtIndex(1).objectReferenceValue == null)
                throw new InvalidOperationException("Both vehicle headlights must be assigned.");

            WeatherController weather = RequireSingle<WeatherController>(roots, "weather controller");
            RequireReference(weather, "player", race.PlayerTransform, "weather player target");
            RequireAssignedReference(weather, "rainParticles", "weather rain particle system");

            PoliceChaseController policeChase = RequireSingle<PoliceChaseController>(roots, "police chase controller");
            SerializedObject policeSerialized = new SerializedObject(policeChase);
            SerializedProperty policeArray = policeSerialized.FindProperty("policeVehicles");
            if (policeArray == null || policeArray.arraySize != 2 ||
                policeArray.GetArrayElementAtIndex(0).objectReferenceValue == null ||
                policeArray.GetArrayElementAtIndex(1).objectReferenceValue == null)
                throw new InvalidOperationException("Police chase must bind two police vehicles.");
            for (int i = 0; i < 2; i++)
            {
                Transform policeVehicle = policeArray.GetArrayElementAtIndex(i).objectReferenceValue as Transform;
                if (policeVehicle == null || policeVehicle.GetComponent<Rigidbody>() == null ||
                    policeVehicle.GetComponent<ArcadeVehicleController>() == null)
                    throw new InvalidOperationException("Each police vehicle needs a Rigidbody and vehicle controller.");
            }
            if (race.PlayerTransform.GetComponent<PlayerProgression>() != progression)
                throw new InvalidOperationException("Race session player must reference the same progression component.");

            CareerEventController career = RequireSingle<CareerEventController>(roots, "career event controller");
            RequireReference(career, "race", race, "career race session");
            RequireReference(career, "progression", progression, "career progression");
            CareerEventControllerHUD careerHud = RequireSingle<CareerEventControllerHUD>(roots, "career event HUD");
            RequireAssignedReference(careerHud, "career", "career HUD controller");
            RequireAssignedReference(careerHud, "eventLabel", "career HUD label");
            RequireAssignedReference(careerHud, "startButton", "career start button");

            ChampionshipSeriesController championship = RequireSingle<ChampionshipSeriesController>(roots, "championship series controller");
            RequireReference(championship, "progression", progression, "championship progression");
            ChampionshipHUD championshipHud = RequireSingle<ChampionshipHUD>(roots, "championship HUD");
            RequireReference(championshipHud, "championship", championship, "championship HUD series");
            RequireReference(championshipHud, "race", race, "championship HUD race session");
            RequireAssignedReference(championshipHud, "statusText", "championship HUD label");
            RequireAssignedReference(championshipHud, "startButton", "championship start button");

            EditorSceneManager.SaveScene(scene);
            Debug.Log("PSR Phase 1 scene validation passed. Scene objects: " + count +
                ", cameras: " + cameras.Length + ", race gates: " + gates.Length +
                ", mobile controls: " + controls.Length + ".");
        }
        catch (Exception exception)
        {
            Debug.LogError("PSR Phase 1 scene validation failed: " + exception);
            throw;
        }
    }

    private static void RequireReference(Component target, string propertyName, UnityEngine.Object expected, string label)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property == null || property.objectReferenceValue != expected)
            throw new InvalidOperationException("Prototype scene has an invalid " + label + " reference.");
    }

    private static void RequireAssignedReference(Component target, string propertyName, string label)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property == null || property.objectReferenceValue == null)
            throw new InvalidOperationException("Prototype scene is missing the " + label + " reference.");
    }

    private static T Require<T>(GameObject[] roots, string label) where T : Component
    {
        T[] found = Find<T>(roots);
        if (found.Length == 0)
            throw new InvalidOperationException("Missing " + label + " (" + typeof(T).Name + ").");
        return found[0];
    }

    private static T RequireSingle<T>(GameObject[] roots, string label) where T : Component
    {
        T[] found = Find<T>(roots);
        if (found.Length != 1)
            throw new InvalidOperationException("Expected exactly one " + label + " (" +
                typeof(T).Name + "); found " + found.Length + ".");
        return found[0];
    }

    private static T[] Find<T>(GameObject[] roots) where T : Component
    {
        System.Collections.Generic.List<T> found = new System.Collections.Generic.List<T>();
        foreach (GameObject root in roots)
            found.AddRange(root.GetComponentsInChildren<T>(true));
        return found.ToArray();
    }
}
#endif
