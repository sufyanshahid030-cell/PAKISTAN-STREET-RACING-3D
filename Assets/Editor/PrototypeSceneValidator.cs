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
            foreach (GameObject root in roots) count += root.GetComponentsInChildren<Transform>(true).Length;

            Require<ArcadeVehicleController>(roots, "player driving controller");
            Require<Rigidbody>(roots, "player rigidbody");
            Require<MobileVehicleInput>(roots, "mobile input");
            Require<VehicleHeadlightController>(roots, "automatic headlights");
            Require<VehicleCameraSwitcher>(roots, "camera switcher");
            Require<VisualQualityManager>(roots, "quality manager");
            Require<MobileFrameRateGovernor>(roots, "mobile frame-rate governor");
            Require<DayNightCycle>(roots, "day/night cycle");
            Require<WeatherController>(roots, "weather controller");
            Require<RaceSessionManager>(roots, "race session");
            Require<VehicleHUD>(roots, "vehicle HUD");
            Require<RaceHUD>(roots, "race HUD");
            Require<RaceResultsHUD>(roots, "race results HUD");
            Require<RacePauseMenu>(roots, "pause/restart menu");
            MainMenuHUD mainMenu = Require<MainMenuHUD>(roots, "premium main menu HUD");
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
            bool hasPauseMainMenuButton = false;
            foreach (Button button in Find<Button>(roots))
                if (button != null && button.name == "MAIN MENU Button") hasPauseMainMenuButton = true;
            if (!hasPauseMainMenuButton)
                throw new InvalidOperationException("Pause screen must provide a return-to-main-menu button.");
            Require<GarageHUD>(roots, "garage HUD");
            Require<GarageSelection>(roots, "garage selection");
            Require<VehicleUpgradeSystem>(roots, "vehicle upgrade system");
            Require<DriftScoreController>(roots, "drift scoring");
            Require<NitroBoostController>(roots, "nitro boost");
            Require<DragRaceController>(roots, "drag race controller");
            Require<ParkingChallengeController>(roots, "parking challenge controller");
            Require<TimeTrialController>(roots, "time trial controller");
            Require<StoryChapterController>(roots, "story chapter controller");
            Require<CareerEventController>(roots, "career event controller");
            Require<CareerEventControllerHUD>(roots, "career event HUD");
            Require<ChampionshipSeriesController>(roots, "championship series controller");
            Require<ChampionshipHUD>(roots, "championship HUD");
            Require<EventSystem>(roots, "event system");
            Require<GraphicRaycaster>(roots, "HUD graphic raycaster");
            Require<SafeAreaFitter>(roots, "Android HUD safe-area fitter");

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

            RaceSessionManager race = Require<RaceSessionManager>(roots, "race session");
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

            if (race.PlayerTransform == null || race.CompetitorCount != 3)
                throw new InvalidOperationException("Race session must bind exactly one player and two AI competitors.");

            PoliceChaseController policeChase = Require<PoliceChaseController>(roots, "police chase controller");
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
            PlayerProgression progression = Require<PlayerProgression>(roots, "player progression");
            if (progression == null)
                throw new InvalidOperationException("Player progression component is missing.");
            if (race.PlayerTransform.GetComponent<PlayerProgression>() != progression)
                throw new InvalidOperationException("Race session player must reference the same progression component.");

            CareerEventController career = Require<CareerEventController>(roots, "career event controller");
            RequireReference(career, "race", race, "career race session");
            RequireReference(career, "progression", progression, "career progression");
            CareerEventControllerHUD careerHud = Require<CareerEventControllerHUD>(roots, "career event HUD");
            RequireAssignedReference(careerHud, "career", "career HUD controller");
            RequireAssignedReference(careerHud, "eventLabel", "career HUD label");
            RequireAssignedReference(careerHud, "startButton", "career start button");

            ChampionshipSeriesController championship = Require<ChampionshipSeriesController>(roots, "championship series controller");
            RequireReference(championship, "progression", progression, "championship progression");
            ChampionshipHUD championshipHud = Require<ChampionshipHUD>(roots, "championship HUD");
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

    private static T[] Find<T>(GameObject[] roots) where T : Component
    {
        System.Collections.Generic.List<T> found = new System.Collections.Generic.List<T>();
        foreach (GameObject root in roots)
            found.AddRange(root.GetComponentsInChildren<T>(true));
        return found.ToArray();
    }
}
#endif
