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
            Require<GarageHUD>(roots, "garage HUD");
            Require<EventSystem>(roots, "event system");
            Require<GraphicRaycaster>(roots, "HUD graphic raycaster");

            HoldControlButton[] controls = Find<HoldControlButton>(roots);
            if (controls.Length < 7)
                throw new InvalidOperationException("Expected seven mobile driving hold controls; found " + controls.Length + ".");

            RaceGate[] gates = Find<RaceGate>(roots);
            if (gates.Length != 3)
                throw new InvalidOperationException("Expected three prototype race gates; found " + gates.Length + ".");

            Camera[] cameras = Find<Camera>(roots);
            if (cameras.Length < 2)
                throw new InvalidOperationException("Expected chase and cockpit cameras.");

            VehicleCameraSwitcher switcher = Find<VehicleCameraSwitcher>(roots)[0];
            if (switcher == null)
                throw new InvalidOperationException("Camera switcher reference is missing.");

            RaceSessionManager race = Find<RaceSessionManager>(roots)[0];
            if (race.PlayerTransform == null || race.CompetitorCount < 3)
                throw new InvalidOperationException("Race session must bind the player and two AI competitors.");

            PlayerProgression progression = Require<PlayerProgression>(roots, "player progression");
            if (progression == null)
                throw new InvalidOperationException("Player progression component is missing.");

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
