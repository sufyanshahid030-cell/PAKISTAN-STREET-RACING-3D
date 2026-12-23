#if UNITY_EDITOR
using System.IO;
using PakistanStreetRacing;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;

public static class PrototypeSceneBuilder
{
    [MenuItem("PSR/Create Prototype Scene")]
    public static void CreatePrototypeScene()
    {
        EnsureFolder("Assets/Scenes");
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject sun = new GameObject("Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        light.shadows = LightShadows.Soft;
        light.shadowStrength = 0.92f;
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        DayNightCycle dayNight = sun.AddComponent<DayNightCycle>();
        dayNight.Configure(light, 900f);

        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "Prototype Road";
        road.transform.position = new Vector3(0f, -0.55f, 0f);
        road.transform.localScale = new Vector3(18f, 1f, 100f);
        SetColor(road, new Color(0.12f, 0.13f, 0.15f));

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.position = new Vector3(0f, -1.2f, 0f);
        ground.transform.localScale = new Vector3(180f, 0.5f, 180f);
        SetColor(ground, new Color(0.18f, 0.24f, 0.18f));
        CreatePrototypeCityBlocks();
        GameObject startCityIdentity = new GameObject("MAIN CITY - SAHIWAL");
        startCityIdentity.AddComponent<CitySceneIdentity>().Configure(PakistanRouteCatalog.StartingCityId, "Sahiwal");

        GameObject car = new GameObject("Player Car");
        car.transform.position = new Vector3(0f, 0.65f, -12f);
        Light leftHeadlight = CreateVehicleHeadlight(car.transform, "Left Headlight", new Vector3(-0.58f, 0.08f, 1.92f));
        Light rightHeadlight = CreateVehicleHeadlight(car.transform, "Right Headlight", new Vector3(0.58f, 0.08f, 1.92f));
        VehicleHeadlightController headlightController = car.AddComponent<VehicleHeadlightController>();
        headlightController.Configure(dayNight, new Light[] { leftHeadlight, rightHeadlight });
        BoxCollider carCollider = car.AddComponent<BoxCollider>();
        carCollider.center = new Vector3(0f, 0f, 0f);
        carCollider.size = new Vector3(1.9f, 0.85f, 3.8f);
        ProceduralCarVisual carVisual = car.AddComponent<ProceduralCarVisual>();
        Rigidbody rb = car.AddComponent<Rigidbody>();
        rb.mass = 1250f;
        rb.drag = 0.12f;
        rb.angularDrag = 1.8f;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        ArcadeVehicleController vehicle = car.AddComponent<ArcadeVehicleController>();
        car.AddComponent<VehicleEngineAudio>();
        car.AddComponent<FuelTankController>();
        car.AddComponent<VehicleDocumentProfile>();
        car.AddComponent<PlayerMedicalProfile>();
        car.AddComponent<AmbulanceResponseController>();
        car.AddComponent<PlayerRoadsideInventory>();
        car.AddComponent<RoadsideInteractionHUD>();
        DriftScoreController driftScoring = car.AddComponent<DriftScoreController>();
        NitroBoostController nitro = car.AddComponent<NitroBoostController>();
        MobileVehicleInput mobileInput = car.AddComponent<MobileVehicleInput>();
        // Attach progression before configuring the race manager so it can bind the player profile.
        PlayerProgression progression = car.AddComponent<PlayerProgression>();

        GameObject raceObject = new GameObject("Race Session");
        RaceSessionManager race = raceObject.AddComponent<RaceSessionManager>();
        race.Configure(3, car.transform, 1);
        Text challengeText = CreateText(canvasObject.transform, "Daily Weekly Challenges", "DAILY / WEEKLY CHALLENGES", new Vector2(0f, 1f), new Vector2(330f, -245f), new Vector2(620f, 220f), 14, TextAnchor.UpperLeft);
        DailyWeeklyChallengeManager challengeManager = raceObject.AddComponent<DailyWeeklyChallengeManager>();
        challengeManager.Configure(race, progression, challengeText);
        CreateRaceGate("Checkpoint 1", 0, new Vector3(0f, 1.5f, 8f), race);
        CreateRaceGate("Checkpoint 2", 1, new Vector3(0f, 1.5f, 27f), race);
        CreateRaceGate("Finish Line", 2, new Vector3(0f, 1.5f, 45f), race);
        Light[] startLights = CreateRaceStartGantry();
        CreateRaceFinishArch();
        raceObject.AddComponent<RaceStartFinishPresentation>().Configure(race, car.transform, startLights);

        race.RegisterCompetitor(CreateAIOpponent("AI Rival 1", new Vector3(-5f, 0.65f, -8f), new Color(0.72f, 0.12f, 0.08f), -5f));
        race.RegisterCompetitor(CreateAIOpponent("AI Rival 2", new Vector3(5f, 0.65f, -8f), new Color(0.82f, 0.62f, 0.08f), 5f));
        
        // Put timed stop-line signals on both AI lanes so the prototype exercises
        // the same traffic-signal compliance used by waypoint-driven traffic.
        CreateTrafficSignal("Left Lane Traffic Signal", -5f, 17f, 2f);
        CreateTrafficSignal("Right Lane Traffic Signal", 5f, 35f, 8f);
        CreateTrafficJunction("Prototype Boulevard Junction", new Vector3(0f, 1.5f, 23f),
            new Vector3(16f, 3f, 8f));

        GameObject chaseObject = new GameObject("Chase Camera");
        Camera chase = chaseObject.AddComponent<Camera>();
        chase.tag = "MainCamera";
        chase.fieldOfView = 68f;
        chase.allowHDR = true;
        chase.allowMSAA = true;
        chaseObject.AddComponent<UniversalAdditionalCameraData>();
        chaseObject.AddComponent<AudioListener>();
        VehicleCameraFollow follow = chaseObject.AddComponent<VehicleCameraFollow>();
         SpeedCameraEffects speedEffects = chaseObject.AddComponent<SpeedCameraEffects>();
         speedEffects.Configure(chase, car.GetComponent<Rigidbody>());
        follow.SetTarget(car.transform);
        chaseObject.transform.position = car.transform.position + new Vector3(0f, 4f, -8f);
        chaseObject.transform.LookAt(car.transform.position + Vector3.up);

        GameObject cockpitObject = new GameObject("Cockpit Camera");
        cockpitObject.transform.SetParent(car.transform, false);
        cockpitObject.transform.localPosition = new Vector3(0f, 0.62f, 0.55f);
        cockpitObject.transform.localRotation = Quaternion.identity;
        Camera cockpit = cockpitObject.AddComponent<Camera>();
        cockpit.fieldOfView = 78f;
        cockpit.allowHDR = true;
        cockpit.allowMSAA = true;
        cockpitObject.AddComponent<UniversalAdditionalCameraData>();
        cockpit.enabled = false;
        AudioListener cockpitListener = cockpitObject.AddComponent<AudioListener>();
        cockpitListener.enabled = false;

        GameObject cameraSystem = new GameObject("Camera System");
        VehicleCameraSwitcher switcher = cameraSystem.AddComponent<VehicleCameraSwitcher>();
        switcher.Configure(chase, cockpit);
        VisualQualityManager visualQuality = cameraSystem.AddComponent<VisualQualityManager>();
        visualQuality.Configure(new Camera[] { chase, cockpit }, VisualQualityManager.QualityPreset.UltraHDR);
        cameraSystem.AddComponent<MobileFrameRateGovernor>();
        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<StandaloneInputModule>();

        GameObject canvasObject = new GameObject("Driving HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.AddComponent<SafeAreaFitter>();
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject graphicsButton = CreateButton(canvasObject.transform, "GRAPHICS: ULTRA HDR", new Vector2(1f, 1f), new Vector2(-355f, -75f), new Vector2(220f, 60f));
        VisualQualityHUD qualityHud = canvasObject.AddComponent<VisualQualityHUD>();
        qualityHud.Configure(visualQuality, graphicsButton.GetComponent<Button>(), graphicsButton.GetComponentInChildren<Text>());

        GameObject rainObject = new GameObject("Dynamic Rain Particles");
        ParticleSystem rainParticles = rainObject.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule rainMain = rainParticles.main;
        rainMain.loop = true;
        rainMain.playOnAwake = false;
        rainMain.startLifetime = 1.5f;
        rainMain.startSpeed = 18f;
        rainMain.startSize = 0.035f;
        rainMain.maxParticles = 5000;
        rainMain.simulationSpace = ParticleSystemSimulationSpace.World;
        ParticleSystem.EmissionModule rainEmission = rainParticles.emission;
        rainEmission.rateOverTime = 0f;
        ParticleSystem.ShapeModule rainShape = rainParticles.shape;
        rainShape.shapeType = ParticleSystemShapeType.Box;
        rainShape.scale = new Vector3(90f, 1f, 90f);
        WeatherController weather = cameraSystem.AddComponent<WeatherController>();
        weather.Configure(car.transform, rainParticles);
        GameObject weatherButton = CreateButton(canvasObject.transform, "WEATHER: CLEAR", new Vector2(1f, 1f), new Vector2(-570f, -75f), new Vector2(200f, 60f));
        WeatherHUD weatherHud = canvasObject.AddComponent<WeatherHUD>();
        weatherHud.Configure(weather, weatherButton.GetComponent<Button>(), weatherButton.GetComponentInChildren<Text>());

        Text speedText = CreateText(canvasObject.transform, "Speed", "0 km/h", new Vector2(0.5f, 1f), new Vector2(0f, -65f), new Vector2(260f, 70f), 34, TextAnchor.MiddleCenter);
        Text driftText = CreateText(canvasObject.transform, "Drift Score", "DRIFT 0", new Vector2(0.5f, 1f), new Vector2(0f, -250f), new Vector2(340f, 42f), 20, TextAnchor.MiddleCenter);
        DriftScoreHUD driftHud = canvasObject.AddComponent<DriftScoreHUD>();
        driftHud.Configure(driftScoring, driftText);
        VehicleHUD hud = canvasObject.AddComponent<VehicleHUD>();
        SerializedObject hudSerialized = new SerializedObject(hud);
        hudSerialized.FindProperty("vehicle").objectReferenceValue = vehicle;
        hudSerialized.FindProperty("mobileInput").objectReferenceValue = mobileInput;
        hudSerialized.FindProperty("speedText").objectReferenceValue = speedText;
        hudSerialized.ApplyModifiedPropertiesWithoutUndo();

        StoryChapterController storyController = car.AddComponent<StoryChapterController>();
        storyController.Configure(race, progression);
        Transform policeOne = CreatePoliceVehicle("Police Cruiser 1", new Vector3(-3f, 0.65f, -31f));
        Transform policeTwo = CreatePoliceVehicle("Police Cruiser 2", new Vector3(3f, 0.65f, -39f));
        PoliceChaseController policeChase = car.AddComponent<PoliceChaseController>();
        policeChase.Configure(car.transform, new Transform[] { policeOne, policeTwo });
        DragRaceController dragRace = car.AddComponent<DragRaceController>();
        dragRace.Configure(car.transform, 0f, 45f);
        GameObject dragStart = GameObject.CreatePrimitive(PrimitiveType.Cube);
        dragStart.name = "Drag Start Line";
        dragStart.transform.position = new Vector3(0f, 0.02f, 0f);
        dragStart.transform.localScale = new Vector3(18f, 0.04f, 0.45f);
        SetColor(dragStart, new Color(0.1f, 0.8f, 1f));
        GameObject dragFinish = GameObject.CreatePrimitive(PrimitiveType.Cube);
        dragFinish.name = "Drag Finish Line";
        dragFinish.transform.position = new Vector3(0f, 0.02f, 45f);
        dragFinish.transform.localScale = new Vector3(18f, 0.04f, 0.45f);
        SetColor(dragFinish, new Color(1f, 0.72f, 0.08f));
        car.AddComponent<VehicleUpgradeSystem>();
        GarageSelection garage = car.AddComponent<GarageSelection>();
        garage.Configure(vehicle, carVisual.GetPaintRenderers());
        car.AddComponent<PlayerVehicleExitController>();
        car.AddComponent<TourModeController>();
        Text garageVehicleText = CreateText(canvasObject.transform, "Garage Vehicle", "Mehr Compact", new Vector2(0f, 1f), new Vector2(250f, -55f), new Vector2(460f, 45f), 19, TextAnchor.MiddleLeft);
        Text garagePaintText = CreateText(canvasObject.transform, "Garage Paint", "PAINT 1/20", new Vector2(0f, 1f), new Vector2(250f, -100f), new Vector2(240f, 40f), 16, TextAnchor.MiddleLeft);
        Text garageCashText = CreateText(canvasObject.transform, "Garage Cash", "CASH Rs 15000", new Vector2(0f, 1f), new Vector2(250f, -135f), new Vector2(260f, 35f), 16, TextAnchor.MiddleLeft);
        GameObject previousCarButton = CreateButton(canvasObject.transform, "CAR -", new Vector2(0f, 1f), new Vector2(110f, -155f), new Vector2(150f, 55f));
        GameObject nextCarButton = CreateButton(canvasObject.transform, "CAR +", new Vector2(0f, 1f), new Vector2(280f, -155f), new Vector2(150f, 55f));
        GameObject paintButton = CreateButton(canvasObject.transform, "NEXT PAINT", new Vector2(0f, 1f), new Vector2(195f, -220f), new Vector2(190f, 55f));
        Text garageWheelText = CreateText(canvasObject.transform, "Garage Wheel Finish", "RIMS SILVER", new Vector2(0f, 1f), new Vector2(250f, -255f), new Vector2(240f, 35f), 16, TextAnchor.MiddleLeft);
        GameObject wheelFinishButton = CreateButton(canvasObject.transform, "NEXT RIM FINISH", new Vector2(0f, 1f), new Vector2(195f, -305f), new Vector2(190f, 48f));
        Text garageSpoilerText = CreateText(canvasObject.transform, "Garage Spoiler", "SPOILER NONE", new Vector2(0f, 1f), new Vector2(250f, -355f), new Vector2(240f, 35f), 16, TextAnchor.MiddleLeft);
        GameObject spoilerButton = CreateButton(canvasObject.transform, "NEXT SPOILER", new Vector2(0f, 1f), new Vector2(195f, -405f), new Vector2(190f, 46f));
        InputField plateInput = CreateInputField(canvasObject.transform, "REGISTRATION PLATE", new Vector2(0f, 1f), new Vector2(250f, -455f), new Vector2(300f, 46f));
        Text garageTintText = CreateText(canvasObject.transform, "Garage Window Tint", "WINDOW TINT CLEAR", new Vector2(0f, 1f), new Vector2(250f, -505f), new Vector2(240f, 35f), 16, TextAnchor.MiddleLeft);
        GameObject tintButton = CreateButton(canvasObject.transform, "NEXT WINDOW TINT", new Vector2(0f, 1f), new Vector2(195f, -550f), new Vector2(190f, 44f));
        Text garageGlowText = CreateText(canvasObject.transform, "Garage Underglow", "UNDERGLOW OFF", new Vector2(0f, 1f), new Vector2(250f, -595f), new Vector2(240f, 35f), 16, TextAnchor.MiddleLeft);
        GameObject glowButton = CreateButton(canvasObject.transform, "NEXT UNDERGLOW", new Vector2(0f, 1f), new Vector2(195f, -640f), new Vector2(190f, 44f));
        Text garageExhaustText = CreateText(canvasObject.transform, "Garage Exhaust", "EXHAUST STOCK", new Vector2(0f, 1f), new Vector2(250f, -685f), new Vector2(260f, 35f), 16, TextAnchor.MiddleLeft);
        GameObject exhaustButton = CreateButton(canvasObject.transform, "NEXT EXHAUST", new Vector2(0f, 1f), new Vector2(195f, -730f), new Vector2(190f, 44f));
        Text garageBodyKitText = CreateText(canvasObject.transform, "Garage Body Kit", "BODY KIT STOCK", new Vector2(0f, 1f), new Vector2(250f, -775f), new Vector2(260f, 35f), 16, TextAnchor.MiddleLeft);
        GameObject bodyKitButton = CreateButton(canvasObject.transform, "NEXT BODY KIT", new Vector2(0f, 1f), new Vector2(195f, -820f), new Vector2(190f, 44f));
        Text garageInteriorText = CreateText(canvasObject.transform, "Garage Interior", "INTERIOR BLACK", new Vector2(0f, 1f), new Vector2(250f, -865f), new Vector2(260f, 35f), 16, TextAnchor.MiddleLeft);
        GameObject interiorButton = CreateButton(canvasObject.transform, "NEXT INTERIOR", new Vector2(0f, 1f), new Vector2(195f, -910f), new Vector2(190f, 44f));
        Text garageCabinLightText = CreateText(canvasObject.transform, "Garage Cabin Light", "CABIN LIGHT BLUE", new Vector2(0f, 1f), new Vector2(250f, -955f), new Vector2(260f, 35f), 16, TextAnchor.MiddleLeft);
        GameObject cabinLightButton = CreateButton(canvasObject.transform, "NEXT CABIN LIGHT", new Vector2(0f, 1f), new Vector2(195f, -1000f), new Vector2(190f, 44f));
        GameObject buyCarButton = CreateButton(canvasObject.transform, "BUY", new Vector2(0f, 1f), new Vector2(195f, -285f), new Vector2(190f, 55f));
        GameObject sellCarButton = CreateButton(canvasObject.transform, "SELL CAR", new Vector2(0f, 1f), new Vector2(405f, -285f), new Vector2(190f, 55f));
        Text garageUpgradeText = CreateText(canvasObject.transform, "Garage Upgrades", "UPGRADES  ENGINE 0/5  HANDLING 0/5  BRAKES 0/5", new Vector2(0f, 1f), new Vector2(250f, -335f), new Vector2(620f, 38f), 14, TextAnchor.MiddleLeft);
        GameObject engineUpgradeButton = CreateButton(canvasObject.transform, "ENGINE UPGRADE", new Vector2(0f, 1f), new Vector2(110f, -390f), new Vector2(170f, 48f));
        GameObject handlingUpgradeButton = CreateButton(canvasObject.transform, "HANDLING UPGRADE", new Vector2(0f, 1f), new Vector2(300f, -390f), new Vector2(180f, 48f));
        GameObject brakesUpgradeButton = CreateButton(canvasObject.transform, "BRAKES UPGRADE", new Vector2(0f, 1f), new Vector2(495f, -390f), new Vector2(170f, 48f));
        GameObject suspensionUpgradeButton = CreateButton(canvasObject.transform, "SUSPENSION UPGRADE", new Vector2(0f, 1f), new Vector2(690f, -390f), new Vector2(185f, 48f));
        GarageHUD garageHud = canvasObject.AddComponent<GarageHUD>();
        garageHud.Configure(garage, garageVehicleText, garagePaintText, garageCashText, buyCarButton.GetComponent<Button>(), garageUpgradeText);
        garageHud.BindWheelFinishText(garageWheelText);
        garageHud.BindSpoilerText(garageSpoilerText);
        garageHud.BindPlateInput(plateInput);
        garageHud.BindWindowTintText(garageTintText);
        garageHud.BindUnderglowText(garageGlowText);
        garageHud.BindExhaustText(garageExhaustText);
        garageHud.BindBodyKitText(garageBodyKitText);
        garageHud.BindInteriorText(garageInteriorText);
        garageHud.BindCabinLightText(garageCabinLightText);
        garageHud.BindUpgradeButtons(engineUpgradeButton.GetComponent<Button>(), handlingUpgradeButton.GetComponent<Button>(), brakesUpgradeButton.GetComponent<Button>());
        garageHud.BindSuspensionUpgradeButton(suspensionUpgradeButton.GetComponent<Button>());
        garageHud.BindSellButton(sellCarButton.GetComponent<Button>());
        buyCarButton.GetComponent<Button>().onClick.AddListener(garageHud.BuySelected);
        sellCarButton.GetComponent<Button>().onClick.AddListener(garageHud.SellSelected);
        previousCarButton.GetComponent<Button>().onClick.AddListener(garageHud.PreviousVehicle);
        nextCarButton.GetComponent<Button>().onClick.AddListener(garageHud.NextVehicle);
        paintButton.GetComponent<Button>().onClick.AddListener(garageHud.NextPaint);
        wheelFinishButton.GetComponent<Button>().onClick.AddListener(garageHud.NextWheelFinish);
        spoilerButton.GetComponent<Button>().onClick.AddListener(garageHud.NextSpoilerStyle);
        tintButton.GetComponent<Button>().onClick.AddListener(garageHud.NextWindowTint);
        glowButton.GetComponent<Button>().onClick.AddListener(garageHud.NextUnderglow);
        exhaustButton.GetComponent<Button>().onClick.AddListener(garageHud.NextExhaust);
        bodyKitButton.GetComponent<Button>().onClick.AddListener(garageHud.NextBodyKit);
        interiorButton.GetComponent<Button>().onClick.AddListener(garageHud.NextInteriorStyle);
        cabinLightButton.GetComponent<Button>().onClick.AddListener(garageHud.NextCabinLight);
        engineUpgradeButton.GetComponent<Button>().onClick.AddListener(garageHud.UpgradeEngine);
        handlingUpgradeButton.GetComponent<Button>().onClick.AddListener(garageHud.UpgradeHandling);
        brakesUpgradeButton.GetComponent<Button>().onClick.AddListener(garageHud.UpgradeBrakes);
        suspensionUpgradeButton.GetComponent<Button>().onClick.AddListener(garageHud.UpgradeSuspension);

        GameObject garagePanel = new GameObject("Garage Screen", typeof(RectTransform), typeof(Image));
        garagePanel.transform.SetParent(canvasObject.transform, false);
        RectTransform garagePanelRect = garagePanel.GetComponent<RectTransform>();
        garagePanelRect.anchorMin = Vector2.zero;
        garagePanelRect.anchorMax = Vector2.one;
        garagePanelRect.offsetMin = Vector2.zero;
        garagePanelRect.offsetMax = Vector2.zero;
        garagePanel.GetComponent<Image>().color = new Color(0.012f, 0.025f, 0.045f, 0.82f);
        GameObject garageScroll = new GameObject("Garage Scroll View", typeof(RectTransform), typeof(ScrollRect));
        garageScroll.transform.SetParent(garagePanel.transform, false);
        RectTransform scrollRectTransform = garageScroll.GetComponent<RectTransform>();
        scrollRectTransform.anchorMin = Vector2.zero;
        scrollRectTransform.anchorMax = Vector2.one;
        scrollRectTransform.offsetMin = new Vector2(18f, 18f);
        scrollRectTransform.offsetMax = new Vector2(-18f, -72f);
        GameObject garageViewport = new GameObject("Garage Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
        garageViewport.transform.SetParent(garageScroll.transform, false);
        RectTransform viewportRect = garageViewport.GetComponent<RectTransform>();
        viewportRect.anchorMin = Vector2.zero;
        viewportRect.anchorMax = Vector2.one;
        viewportRect.offsetMin = Vector2.zero;
        viewportRect.offsetMax = Vector2.zero;
        garageViewport.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.015f);
        garageViewport.GetComponent<Mask>().showMaskGraphic = false;
        GameObject garageContent = new GameObject("Garage Content", typeof(RectTransform));
        garageContent.transform.SetParent(garageViewport.transform, false);
        RectTransform contentRect = garageContent.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.sizeDelta = new Vector2(0f, 1100f);
        ScrollRect scroll = garageScroll.GetComponent<ScrollRect>();
        scroll.viewport = viewportRect;
        scroll.content = contentRect;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 32f;
        garageVehicleText.transform.SetParent(garageContent.transform, false);
        garagePaintText.transform.SetParent(garageContent.transform, false);
        garageCashText.transform.SetParent(garageContent.transform, false);
        previousCarButton.transform.SetParent(garageContent.transform, false);
        nextCarButton.transform.SetParent(garageContent.transform, false);
        paintButton.transform.SetParent(garageContent.transform, false);
        garageWheelText.transform.SetParent(garageContent.transform, false);
        garageSpoilerText.transform.SetParent(garageContent.transform, false);
        spoilerButton.transform.SetParent(garageContent.transform, false);
        plateInput.transform.SetParent(garageContent.transform, false);
        garageTintText.transform.SetParent(garageContent.transform, false);
        tintButton.transform.SetParent(garageContent.transform, false);
        garageGlowText.transform.SetParent(garageContent.transform, false);
        glowButton.transform.SetParent(garageContent.transform, false);
        garageExhaustText.transform.SetParent(garageContent.transform, false);
        exhaustButton.transform.SetParent(garageContent.transform, false);
        garageBodyKitText.transform.SetParent(garageContent.transform, false);
        bodyKitButton.transform.SetParent(garageContent.transform, false);
        garageInteriorText.transform.SetParent(garageContent.transform, false);
        interiorButton.transform.SetParent(garageContent.transform, false);
        garageCabinLightText.transform.SetParent(garageContent.transform, false);
        cabinLightButton.transform.SetParent(garageContent.transform, false);
        wheelFinishButton.transform.SetParent(garageContent.transform, false);
        buyCarButton.transform.SetParent(garageContent.transform, false);
        garageUpgradeText.transform.SetParent(garageContent.transform, false);
        engineUpgradeButton.transform.SetParent(garageContent.transform, false);
        handlingUpgradeButton.transform.SetParent(garageContent.transform, false);
        brakesUpgradeButton.transform.SetParent(garageContent.transform, false);
        suspensionUpgradeButton.transform.SetParent(garageContent.transform, false);
        CreateText(garagePanel.transform, "Garage Heading", "YOUR GARAGE  /  SELECT • CUSTOMIZE • UPGRADE", new Vector2(0.5f, 0.88f), Vector2.zero, new Vector2(900f, 70f), 28, TextAnchor.MiddleCenter);
        garagePanel.SetActive(false);

        Text timerText = CreateText(canvasObject.transform, "Race Timer", "00:00.00", new Vector2(0.5f, 1f), new Vector2(0f, -125f), new Vector2(260f, 45f), 24, TextAnchor.MiddleCenter);
        Text statusText = CreateText(canvasObject.transform, "Race Status", "RACE IN PROGRESS", new Vector2(0.5f, 1f), new Vector2(0f, -170f), new Vector2(420f, 42f), 20, TextAnchor.MiddleCenter);
        RaceHUD raceHud = canvasObject.AddComponent<RaceHUD>();
        raceHud.Configure(race, timerText, statusText);
        Text positionText = CreateText(canvasObject.transform, "Race Position", "POSITION  1 / 3", new Vector2(0.5f, 1f), new Vector2(0f, -285f), new Vector2(300f, 42f), 20, TextAnchor.MiddleCenter);
        Text overtakeText = CreateText(canvasObject.transform, "Race Position Change", string.Empty, new Vector2(0.5f, 1f), new Vector2(0f, -325f), new Vector2(420f, 38f), 18, TextAnchor.MiddleCenter);
        RacePositionHUD positionHud = canvasObject.AddComponent<RacePositionHUD>();
        positionHud.Configure(race, car.transform, positionText, overtakeText);
        Text dragText = CreateText(canvasObject.transform, "Drag Race Status", "APPROACH START LINE", new Vector2(0.5f, 0f), new Vector2(0f, 55f), new Vector2(520f, 45f), 20, TextAnchor.MiddleCenter);
        DragRaceHUD dragHud = canvasObject.AddComponent<DragRaceHUD>();
        dragHud.Configure(dragRace, dragText);
        Text policeStatusText = CreateText(canvasObject.transform, "Police Chase Status", "POLICE CHASE READY", new Vector2(0.5f, 0f), new Vector2(0f, 105f), new Vector2(520f, 42f), 20, TextAnchor.MiddleCenter);
        Text policeProgressText = CreateText(canvasObject.transform, "Police Escape Progress", "KEEP DISTANCE TO ESCAPE", new Vector2(0.5f, 0f), new Vector2(0f, 145f), new Vector2(520f, 36f), 16, TextAnchor.MiddleCenter);
        GameObject policeStartButton = CreateButton(canvasObject.transform, "START POLICE CHASE", new Vector2(0.5f, 0f), new Vector2(0f, 195f), new Vector2(300f, 58f));
        PoliceChaseHUD policeHud = canvasObject.AddComponent<PoliceChaseHUD>();
        policeHud.Configure(policeChase, policeStatusText, policeProgressText, policeStartButton.GetComponent<Button>());

        Text storyChapterText = CreateText(canvasObject.transform, "Story Chapter", "STORY 1/8 | THE FIRST INVITATION", new Vector2(0.5f, 1f), new Vector2(0f, -345f), new Vector2(760f, 56f), 17, TextAnchor.MiddleCenter);
        GameObject storyStartButton = CreateButton(canvasObject.transform, "START STORY MISSION", new Vector2(0.5f, 0f), new Vector2(0f, 255f), new Vector2(300f, 58f));
        StoryChapterHUD storyHud = canvasObject.AddComponent<StoryChapterHUD>();
        storyHud.Configure(storyController, storyChapterText, storyStartButton.GetComponent<Button>());

        GameObject parkingTarget = new GameObject("Parking Bay Target");
        parkingTarget.transform.position = new Vector3(6f, 0.65f, 35f);
        CreateParkingMark("Parking Bay Left", new Vector3(3.2f, 0.03f, 35f), new Vector3(0.12f, 0.05f, 8f));
        CreateParkingMark("Parking Bay Right", new Vector3(8.8f, 0.03f, 35f), new Vector3(0.12f, 0.05f, 8f));
        CreateParkingMark("Parking Bay Front", new Vector3(6f, 0.03f, 39f), new Vector3(5.7f, 0.05f, 0.12f));
        CreateParkingMark("Parking Bay Rear", new Vector3(6f, 0.03f, 31f), new Vector3(5.7f, 0.05f, 0.12f));
        ParkingChallengeController parkingChallenge = car.AddComponent<ParkingChallengeController>();
        parkingChallenge.Configure(car.transform, parkingTarget.transform);
        Text parkingStatusText = CreateText(canvasObject.transform, "Parking Challenge Status", "PARKING | READY TO PARK", new Vector2(0.5f, 0f), new Vector2(360f, 205f), new Vector2(500f, 42f), 18, TextAnchor.MiddleCenter);
        GameObject parkingStartButton = CreateButton(canvasObject.transform, "START PARKING", new Vector2(0.5f, 0f), new Vector2(360f, 305f), new Vector2(270f, 55f));
        ParkingChallengeHUD parkingHud = canvasObject.AddComponent<ParkingChallengeHUD>();
        parkingHud.Configure(parkingChallenge, parkingStatusText, parkingStartButton.GetComponent<Button>());

        TimeTrialController timeTrial = car.AddComponent<TimeTrialController>();
        timeTrial.Configure(race, progression, 45f);
        Text timeTrialStatus = CreateText(canvasObject.transform, "Time Trial Status", "TIME TRIAL | READY FOR TIME TRIAL", new Vector2(0.5f, 0f), new Vector2(-360f, 205f), new Vector2(500f, 42f), 18, TextAnchor.MiddleCenter);
        GameObject timeTrialButton = CreateButton(canvasObject.transform, "START TIME TRIAL", new Vector2(0.5f, 0f), new Vector2(-360f, 305f), new Vector2(270f, 55f));
        TimeTrialHUD timeTrialHud = canvasObject.AddComponent<TimeTrialHUD>();
        timeTrialHud.Configure(timeTrial, timeTrialStatus, timeTrialButton.GetComponent<Button>());

        CareerEventController careerController = car.AddComponent<CareerEventController>();
        careerController.Configure(race, progression);
        ChampionshipSeriesController championship = car.AddComponent<ChampionshipSeriesController>();
        championship.Configure(progression, 5);
        Text championshipText = CreateText(canvasObject.transform, "Championship Status", "CHAMPIONSHIP | EVENT 1 / 5", new Vector2(1f, 1f), new Vector2(-360f, -335f), new Vector2(560f, 42f), 17, TextAnchor.MiddleCenter);
        GameObject championshipStartButton = CreateButton(canvasObject.transform, "START EVENT 1", new Vector2(1f, 1f), new Vector2(-360f, -385f), new Vector2(260f, 48f));
        ChampionshipHUD championshipHud = canvasObject.AddComponent<ChampionshipHUD>();
        championshipHud.Configure(championship, race, championshipText, championshipStartButton.GetComponent<Button>());
        Text careerEventText = CreateText(canvasObject.transform, "Career Event", "CAREER 1/24 | FIRST GEAR - OLD LAHORE", new Vector2(0.5f, 1f), new Vector2(0f, -205f), new Vector2(760f, 40f), 18, TextAnchor.MiddleCenter);
        GameObject careerStartButton = CreateButton(canvasObject.transform, "START CAREER EVENT", new Vector2(0.5f, 1f), new Vector2(0f, -250f), new Vector2(270f, 48f));
        CareerEventControllerHUD careerHud = canvasObject.AddComponent<CareerEventControllerHUD>();
        careerHud.Configure(careerController, careerEventText, careerStartButton.GetComponent<Button>());

        GameObject careerPanel = new GameObject("Career and Story Screen", typeof(RectTransform), typeof(Image));
        careerPanel.transform.SetParent(canvasObject.transform, false);
        RectTransform careerPanelRect = careerPanel.GetComponent<RectTransform>();
        careerPanelRect.anchorMin = Vector2.zero;
        careerPanelRect.anchorMax = Vector2.one;
        careerPanelRect.offsetMin = Vector2.zero;
        careerPanelRect.offsetMax = Vector2.zero;
        careerPanel.GetComponent<Image>().color = new Color(0.012f, 0.025f, 0.045f, 0.82f);
        storyChapterText.transform.SetParent(careerPanel.transform, false);
        storyStartButton.transform.SetParent(careerPanel.transform, false);
        careerEventText.transform.SetParent(careerPanel.transform, false);
        careerStartButton.transform.SetParent(careerPanel.transform, false);
        CreateText(careerPanel.transform, "Career Heading", "CAREER  /  STORY CAMPAIGN", new Vector2(0.5f, 0.88f), Vector2.zero, new Vector2(900f, 70f), 28, TextAnchor.MiddleCenter);
        careerPanel.SetActive(false);

        GameObject modesPanel = new GameObject("Game Modes Screen", typeof(RectTransform), typeof(Image));
        modesPanel.transform.SetParent(canvasObject.transform, false);
        RectTransform modesPanelRect = modesPanel.GetComponent<RectTransform>();
        modesPanelRect.anchorMin = Vector2.zero;
        modesPanelRect.anchorMax = Vector2.one;
        modesPanelRect.offsetMin = Vector2.zero;
        modesPanelRect.offsetMax = Vector2.zero;
        modesPanel.GetComponent<Image>().color = new Color(0.012f, 0.025f, 0.045f, 0.82f);
        championshipText.transform.SetParent(modesPanel.transform, false);
        championshipStartButton.transform.SetParent(modesPanel.transform, false);
        parkingStatusText.transform.SetParent(modesPanel.transform, false);
        parkingStartButton.transform.SetParent(modesPanel.transform, false);
        timeTrialStatus.transform.SetParent(modesPanel.transform, false);
        timeTrialButton.transform.SetParent(modesPanel.transform, false);
        policeStatusText.transform.SetParent(modesPanel.transform, false);
        policeProgressText.transform.SetParent(modesPanel.transform, false);
        policeStartButton.transform.SetParent(modesPanel.transform, false);
        dragText.transform.SetParent(modesPanel.transform, false);
        // Keep the 15-mode catalogue in its own left column and separate playable
        // prototype controls into a two-column grid on the right.
        SetAnchoredRect(timeTrialStatus.transform, new Vector2(240f, 340f), new Vector2(420f, 44f));
        SetAnchoredRect(timeTrialButton.transform, new Vector2(240f, 270f), new Vector2(270f, 56f));
        SetAnchoredRect(parkingStatusText.transform, new Vector2(700f, 340f), new Vector2(420f, 44f));
        SetAnchoredRect(parkingStartButton.transform, new Vector2(700f, 270f), new Vector2(270f, 56f));
        SetAnchoredRect(policeStatusText.transform, new Vector2(240f, 135f), new Vector2(420f, 42f));
        SetAnchoredRect(policeProgressText.transform, new Vector2(240f, 180f), new Vector2(420f, 34f));
        SetAnchoredRect(policeStartButton.transform, new Vector2(240f, 75f), new Vector2(270f, 56f));
        SetAnchoredRect(dragText.transform, new Vector2(700f, 135f), new Vector2(420f, 42f));
        CreateText(modesPanel.transform, "Modes Heading", "SELECT YOUR CHALLENGE", new Vector2(0.5f, 0.88f), Vector2.zero, new Vector2(900f, 70f), 28, TextAnchor.MiddleCenter);
        modesPanel.SetActive(false);

        GameObject resultsPanel = new GameObject("Race Results Panel", typeof(RectTransform), typeof(Image));
        resultsPanel.transform.SetParent(canvasObject.transform, false);
        RectTransform resultsRect = resultsPanel.GetComponent<RectTransform>();
        resultsRect.anchorMin = new Vector2(0.5f, 0.5f);
        resultsRect.anchorMax = new Vector2(0.5f, 0.5f);
        resultsRect.pivot = new Vector2(0.5f, 0.5f);
        resultsRect.anchoredPosition = Vector2.zero;
        resultsRect.sizeDelta = new Vector2(620f, 480f);
        resultsPanel.GetComponent<Image>().color = new Color(0.015f, 0.035f, 0.06f, 0.97f);
        Text resultsText = CreateText(resultsPanel.transform, "Results Summary", "RACE COMPLETE", new Vector2(0.5f, 0.5f), new Vector2(0f, 55f), new Vector2(540f, 300f), 28, TextAnchor.MiddleCenter);
        GameObject againButton = CreateButton(resultsPanel.transform, "RACE AGAIN", new Vector2(0.5f, 0f), new Vector2(0f, 75f), new Vector2(300f, 65f));
        RaceResultsHUD resultsHud = canvasObject.AddComponent<RaceResultsHUD>();
        resultsHud.Configure(race, progression, resultsPanel, resultsText, againButton.GetComponent<Button>());

        CreateHoldButton(canvasObject.transform, "LEFT", new Vector2(0f, 0f), new Vector2(145f, 145f), new Vector2(115f, 110f), mobileInput, HoldControlButton.Control.Left);
        CreateHoldButton(canvasObject.transform, "RIGHT", new Vector2(0f, 0f), new Vector2(290f, 145f), new Vector2(115f, 110f), mobileInput, HoldControlButton.Control.Right);
        CreateHoldButton(canvasObject.transform, "BRAKE", new Vector2(1f, 0f), new Vector2(-300f, 145f), new Vector2(125f, 110f), mobileInput, HoldControlButton.Control.Brake);
        CreateHoldButton(canvasObject.transform, "REVERSE", new Vector2(1f, 0f), new Vector2(-445f, 145f), new Vector2(125f, 110f), mobileInput, HoldControlButton.Control.Reverse);
        CreateHoldButton(canvasObject.transform, "GAS", new Vector2(1f, 0f), new Vector2(-150f, 145f), new Vector2(125f, 145f), mobileInput, HoldControlButton.Control.Throttle);
        CreateHoldButton(canvasObject.transform, "HANDBRAKE", new Vector2(1f, 0f), new Vector2(-150f, 300f), new Vector2(125f, 85f), mobileInput, HoldControlButton.Control.Handbrake);
        CreateHoldButton(canvasObject.transform, "NITRO", new Vector2(1f, 0f), new Vector2(-300f, 300f), new Vector2(125f, 85f), mobileInput, HoldControlButton.Control.Nitro);
        Text nitroText = CreateText(canvasObject.transform, "Nitro Charge", "NITRO 100%", new Vector2(0f, 0f), new Vector2(220f, 65f), new Vector2(220f, 45f), 18, TextAnchor.MiddleCenter);
        NitroHUD nitroHud = canvasObject.AddComponent<NitroHUD>();
        nitroHud.Configure(nitro, nitroText);

        GameObject cameraButton = CreateButton(canvasObject.transform, "CAMERA", new Vector2(1f, 1f), new Vector2(-115f, -75f), new Vector2(175f, 65f));
        cameraButton.AddComponent<CameraToggleButton>().Configure(switcher);
        GameObject headlightButton = CreateButton(canvasObject.transform, "HEADLIGHTS: OFF", new Vector2(1f, 1f), new Vector2(-115f, -235f), new Vector2(220f, 58f));
        HeadlightHUD headlightHud = canvasObject.AddComponent<HeadlightHUD>();
        headlightHud.Configure(headlightController, headlightButton.GetComponent<Button>(), headlightButton.GetComponentInChildren<Text>());

        GameObject pausePanel = new GameObject("Pause Panel", typeof(RectTransform), typeof(Image));
        pausePanel.transform.SetParent(canvasObject.transform, false);
        RectTransform pauseRect = pausePanel.GetComponent<RectTransform>();
        pauseRect.anchorMin = new Vector2(0.5f, 0.5f);
        pauseRect.anchorMax = new Vector2(0.5f, 0.5f);
        pauseRect.pivot = new Vector2(0.5f, 0.5f);
        pauseRect.anchoredPosition = Vector2.zero;
        pauseRect.sizeDelta = new Vector2(560f, 390f);
        pausePanel.GetComponent<Image>().color = new Color(0.025f, 0.045f, 0.075f, 0.96f);

        CreateText(pausePanel.transform, "Pause Title", "RACE PAUSED", new Vector2(0.5f, 1f), new Vector2(0f, -65f), new Vector2(460f, 70f), 34, TextAnchor.MiddleCenter);
        GameObject resumeObject = CreateButton(pausePanel.transform, "RESUME", new Vector2(0.5f, 0.5f), new Vector2(0f, 35f), new Vector2(330f, 70f));
        GameObject restartObject = CreateButton(pausePanel.transform, "RESTART RACE", new Vector2(0.5f, 0.5f), new Vector2(0f, -65f), new Vector2(330f, 70f));
        GameObject pauseObject = CreateButton(canvasObject.transform, "PAUSE", new Vector2(1f, 1f), new Vector2(-115f, -155f), new Vector2(175f, 65f));

        RacePauseMenu pauseMenu = canvasObject.AddComponent<RacePauseMenu>();
        pauseMenu.Configure(race, pausePanel, pauseObject.GetComponent<Button>(), resumeObject.GetComponent<Button>(), restartObject.GetComponent<Button>());

        GameObject settingsPanel = new GameObject("Settings Screen", typeof(RectTransform), typeof(Image));
        settingsPanel.transform.SetParent(canvasObject.transform, false);
        RectTransform settingsPanelRect = settingsPanel.GetComponent<RectTransform>();
        settingsPanelRect.anchorMin = Vector2.zero;
        settingsPanelRect.anchorMax = Vector2.one;
        settingsPanelRect.offsetMin = Vector2.zero;
        settingsPanelRect.offsetMax = Vector2.zero;
        settingsPanel.GetComponent<Image>().color = new Color(0.012f, 0.025f, 0.045f, 0.82f);
        CreateText(settingsPanel.transform, "Settings Heading", "GAME SETTINGS  /  GRAPHICS • WEATHER", new Vector2(0.5f, 0.82f), Vector2.zero, new Vector2(900f, 70f), 28, TextAnchor.MiddleCenter);
        settingsPanel.SetActive(false);

        MainMenuHUD mainMenu = canvasObject.AddComponent<MainMenuHUD>();
        mainMenu.Configure(car.transform, race, garagePanel, careerPanel, settingsPanel, modesPanel, qualityHud, weatherHud);
        GameObject pauseMainMenuButton = CreateButton(pausePanel.transform, "MAIN MENU", new Vector2(0.5f, 0.5f), new Vector2(0f, -155f), new Vector2(330f, 58f));
        pauseMainMenuButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            pauseMenu.Resume();
            mainMenu.OpenMenu();
        });

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Prototype.unity");
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = car;
        Debug.Log("PSR prototype scene created at Assets/Scenes/Prototype.unity. Press Play to test.");
    }


    private static void CreatePrototypeCityBlocks()
    {
        Color[] palette =
        {
            new Color(0.48f, 0.43f, 0.36f),
            new Color(0.62f, 0.57f, 0.48f),
            new Color(0.35f, 0.42f, 0.46f),
            new Color(0.58f, 0.48f, 0.38f)
        };
        float[] lanes = { -52f, -32f, 32f, 52f };
        float[] blocks = { -38f, -12f, 14f, 40f };
        int index = 0;
        for (int x = 0; x < lanes.Length; x++)
        for (int z = 0; z < blocks.Length; z++)
        {
            float height = 7f + ((x * 7 + z * 11) % 4) * 3f;
            GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
            building.name = "Lahore Street Building " + (++index);
            building.transform.position = new Vector3(lanes[x], height * 0.5f, blocks[z]);
            building.transform.localScale = new Vector3(13f + (z % 2) * 3f, height, 15f + (x % 2) * 3f);
            SetColor(building, palette[(x + z) % palette.Length]);
        }

        for (int i = -2; i <= 2; i++)
        {
            GameObject divider = GameObject.CreatePrimitive(PrimitiveType.Cube);
            divider.name = "Boulevard Centre Marking";
            divider.transform.position = new Vector3(0f, 0.015f, i * 18f);
            divider.transform.localScale = new Vector3(0.22f, 0.03f, 7f);
            SetColor(divider, new Color(0.88f, 0.78f, 0.48f));
            Collider collider = divider.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);
        }
    }

    private static void CreateParkingMark(string label, Vector3 position, Vector3 scale)
    {
        GameObject mark = GameObject.CreatePrimitive(PrimitiveType.Cube);
        mark.name = label;
        mark.transform.position = position;
        mark.transform.localScale = scale;
        SetColor(mark, new Color(0.95f, 0.82f, 0.2f));
    }

    private static Light CreateVehicleHeadlight(Transform parent, string label, Vector3 localPosition)
    {
        GameObject lightObject = new GameObject(label);
        lightObject.transform.SetParent(parent, false);
        lightObject.transform.localPosition = localPosition;
        lightObject.transform.localRotation = Quaternion.Euler(5f, 0f, 0f);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Spot;
        light.range = 38f;
        light.spotAngle = 62f;
        light.intensity = 4.5f;
        light.color = new Color(0.82f, 0.9f, 1f);
        light.shadows = LightShadows.None;
        light.enabled = false;
        return light;
    }

    private static Transform CreatePoliceVehicle(string label, Vector3 position)
    {
        GameObject police = new GameObject(label);
        police.transform.position = position;
        BoxCollider collider = police.AddComponent<BoxCollider>();
        collider.size = new Vector3(1.9f, 0.85f, 3.8f);
        ProceduralCarVisual visual = police.AddComponent<ProceduralCarVisual>();
        visual.SetPaint(new Color(0.035f, 0.055f, 0.09f));
        Rigidbody body = police.AddComponent<Rigidbody>();
        body.mass = 1450f;
        body.drag = 0.12f;
        body.angularDrag = 1.8f;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        police.AddComponent<ArcadeVehicleController>();
        return police.transform;
    }

    private static Transform CreateAIOpponent(string label, Vector3 position, Color color, float laneX)
    {
        GameObject opponent = new GameObject(label);
        opponent.transform.position = position;
        BoxCollider opponentCollider = opponent.AddComponent<BoxCollider>();
        opponentCollider.size = new Vector3(1.9f, 0.85f, 3.8f);
        ProceduralCarVisual opponentVisual = opponent.AddComponent<ProceduralCarVisual>();
        opponentVisual.SetPaint(color);
        Rigidbody body = opponent.AddComponent<Rigidbody>();
        body.mass = 1250f;
        body.drag = 0.12f;
        body.angularDrag = 1.8f;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        opponent.AddComponent<ArcadeVehicleController>();
        WaypointAIDriver driver = opponent.AddComponent<WaypointAIDriver>();
        Transform[] route = new Transform[4];
        Vector3[] points =
        {
            new Vector3(laneX, 0.65f, 8f),
            new Vector3(laneX, 0.65f, 25f),
            new Vector3(laneX, 0.65f, 42f),
            new Vector3(laneX, 0.65f, -8f)
        };
        for (int i = 0; i < points.Length; i++)
        {
            GameObject waypoint = new GameObject(label + " Waypoint " + (i + 1));
            waypoint.transform.position = points[i];
            route[i] = waypoint.transform;
        }
        driver.Configure(route, true);
        driver.SetJunctionPriority(laneX < 0f ? 6 : 4);
        return opponent.transform;
    }

    private static void CreateTrafficJunction(string label, Vector3 position, Vector3 size)
    {
        GameObject junction = new GameObject(label);
        junction.transform.position = position;
        BoxCollider zone = junction.AddComponent<BoxCollider>();
        zone.size = size;
        zone.isTrigger = true;
        junction.AddComponent<TrafficJunctionController>();
    }
    private static void CreateTrafficSignal(string label, float laneX, float roadZ, float phaseOffset)
    {
        GameObject signal = new GameObject(label);
        signal.transform.position = new Vector3(laneX, 0.85f, roadZ);

        // The stop-line collider is intentionally solid so AI sphere casts can
        // detect it; WaypointAIDriver excludes signal colliders from obstacle avoidance.
        BoxCollider stopLine = signal.AddComponent<BoxCollider>();
        stopLine.size = new Vector3(3.6f, 1.7f, 0.7f);

        GameObject housing = GameObject.CreatePrimitive(PrimitiveType.Cube);
        housing.name = "Signal Housing";
        housing.transform.SetParent(signal.transform, false);
        housing.transform.localPosition = new Vector3(0f, 1.65f, 0f);
        housing.transform.localScale = new Vector3(0.48f, 1.25f, 0.35f);
        SetColor(housing, new Color(0.035f, 0.04f, 0.045f));
        Collider housingCollider = housing.GetComponent<Collider>();
        if (housingCollider != null) Object.DestroyImmediate(housingCollider);

        GameObject green = CreateSignalLamp(signal.transform, "Green Lamp", new Vector3(0f, 1.22f, 0.19f), new Color(0.1f, 0.95f, 0.25f));
        GameObject yellow = CreateSignalLamp(signal.transform, "Yellow Lamp", new Vector3(0f, 1.65f, 0.19f), new Color(1f, 0.72f, 0.08f));
        GameObject red = CreateSignalLamp(signal.transform, "Red Lamp", new Vector3(0f, 2.08f, 0.19f), new Color(1f, 0.08f, 0.06f));

        TrafficSignalController controller = signal.AddComponent<TrafficSignalController>();
        controller.Configure(10f, 2.5f, 9f, green, yellow, red, phaseOffset);
    }

    private static GameObject CreateSignalLamp(Transform parent, string label, Vector3 localPosition, Color color)
    {
        GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        lamp.name = label;
        lamp.transform.SetParent(parent, false);
        lamp.transform.localPosition = localPosition;
        lamp.transform.localScale = Vector3.one * 0.27f;
        SetColor(lamp, color);
        Collider lampCollider = lamp.GetComponent<Collider>();
        if (lampCollider != null) Object.DestroyImmediate(lampCollider);
        return lamp;
    }

    private static Light[] CreateRaceStartGantry()
    {
        GameObject root = new GameObject("Race Start Gantry");
        root.transform.position = new Vector3(0f, 0f, -1f);
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cube);
            post.name = "Start Gantry Support";
            post.transform.SetParent(root.transform, false);
            post.transform.localPosition = new Vector3(side * 9f, 2.8f, 0f);
            post.transform.localScale = new Vector3(0.55f, 5.6f, 0.55f);
            SetColor(post, new Color(0.035f, 0.055f, 0.08f));
            Collider c = post.GetComponent<Collider>(); if (c != null) Object.DestroyImmediate(c);
        }
        GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cube);
        beam.name = "Start Gantry Beam"; beam.transform.SetParent(root.transform, false);
        beam.transform.localPosition = new Vector3(0f, 5.35f, 0f); beam.transform.localScale = new Vector3(18.5f, 0.65f, 0.8f);
        SetColor(beam, new Color(0.025f, 0.04f, 0.06f));
        Collider beamCollider = beam.GetComponent<Collider>(); if (beamCollider != null) Object.DestroyImmediate(beamCollider);
        Light[] lights = new Light[3];
        Color[] colors = { Color.red, new Color(1f, 0.62f, 0.05f), new Color(0.1f, 1f, 0.3f) };
        for (int i = 0; i < 3; i++)
        {
            GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            lamp.name = i == 0 ? "Start Light Red" : i == 1 ? "Start Light Amber" : "Start Light Green";
            lamp.transform.SetParent(root.transform, false);
            lamp.transform.localPosition = new Vector3((i - 1) * 1.25f, 4.25f, -0.52f);
            lamp.transform.localScale = Vector3.one * 0.72f;
            SetColor(lamp, colors[i]);
            Collider lampCollider = lamp.GetComponent<Collider>(); if (lampCollider != null) Object.DestroyImmediate(lampCollider);
            Light light = lamp.AddComponent<Light>(); light.type = LightType.Point; light.color = colors[i];
            light.range = 7f; light.intensity = 2.2f; light.enabled = false; lights[i] = light;
        }
        return lights;
    }

    private static void CreateRaceFinishArch()
    {
        GameObject root = new GameObject("Chequered Finish Arch");
        root.transform.position = new Vector3(0f, 0f, 45f);
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cube);
            post.name = "Finish Arch Support"; post.transform.SetParent(root.transform, false);
            post.transform.localPosition = new Vector3(side * 9f, 2.6f, 0f);
            post.transform.localScale = new Vector3(0.5f, 5.2f, 0.5f);
            SetColor(post, new Color(0.04f, 0.05f, 0.07f));
            Collider c = post.GetComponent<Collider>(); if (c != null) Object.DestroyImmediate(c);
        }
        for (int i = 0; i < 24; i++)
        {
            GameObject tile = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tile.name = "Finish Check Tile " + i; tile.transform.SetParent(root.transform, false);
            tile.transform.localPosition = new Vector3(-8.625f + i * 0.75f, 5.15f, 0f);
            tile.transform.localScale = new Vector3(0.76f, 0.72f, 0.72f);
            SetColor(tile, i % 2 == 0 ? Color.white : new Color(0.025f, 0.03f, 0.04f));
            Collider c = tile.GetComponent<Collider>(); if (c != null) Object.DestroyImmediate(c);
        }
    }
    private static void CreateRaceGate(string label, int index, Vector3 position, RaceSessionManager race)
    {
        GameObject gate = new GameObject(label);
        gate.transform.position = position;
        BoxCollider trigger = gate.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(18f, 5f, 1.5f);
        gate.AddComponent<RaceGate>().Configure(index, race);
    }

    private static void SetAnchoredRect(Transform target, Vector2 position, Vector2 size)
    {
        if (target == null) return;
        RectTransform rect = target as RectTransform;
        if (rect == null) rect = target.GetComponent<RectTransform>();
        if (rect == null) return;
        rect.anchorMin = new Vector2(0.5f, 0f);
        rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void CreateHoldButton(Transform parent, string label, Vector2 anchor, Vector2 position, Vector2 size, MobileVehicleInput input, HoldControlButton.Control control)
    {
        GameObject button = CreateButton(parent, label, anchor, position, size);
        button.AddComponent<HoldControlButton>().Configure(input, control);
    }

    private static GameObject CreateButton(Transform parent, string label, Vector2 anchor, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(label + " Button", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        Image image = go.GetComponent<Image>();
        image.color = new Color(0.06f, 0.1f, 0.16f, 0.78f);
        Button button = go.AddComponent<Button>();
        button.targetGraphic = image;
        CreateText(go.transform, "Label", label, Vector2.zero, Vector2.zero, size, 20, TextAnchor.MiddleCenter);
        return go;
    }

private static InputField CreateInputField(Transform parent, string placeholder, Vector2 anchor, Vector2 position, Vector2 size)
    {
        GameObject root = new GameObject("Plate Registration Input", typeof(RectTransform), typeof(Image), typeof(InputField));
        root.transform.SetParent(parent, false);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        Image background = root.GetComponent<Image>();
        background.color = new Color(0.92f, 0.93f, 0.88f, 0.96f);
        Text valueText = CreateText(root.transform, "Plate Value", "PSR 0001", new Vector2(0.5f, 0.5f), Vector2.zero, size - new Vector2(18f, 8f), 20, TextAnchor.MiddleCenter);
        valueText.color = new Color(0.04f, 0.05f, 0.06f);
        Text hint = CreateText(root.transform, "Plate Placeholder", placeholder, new Vector2(0.5f, 0.5f), Vector2.zero, size - new Vector2(18f, 8f), 15, TextAnchor.MiddleCenter);
        hint.color = new Color(0.35f, 0.37f, 0.39f, 0.8f);
        InputField input = root.GetComponent<InputField>();
        input.targetGraphic = background;
        input.textComponent = valueText;
        input.placeholder = hint;
        input.characterLimit = 8;
        input.contentType = InputField.ContentType.Standard;
        input.lineType = InputField.LineType.SingleLine;
        return input;
    }

    private static Text CreateText(Transform parent, string objectName, string value, Vector2 anchor, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        Text text = go.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (text.font == null) text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    private static void SetColor(GameObject target, Color color)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer != null) renderer.material.color = color;
    }

    private static void EnsureFolder(string path)
    {
        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        AssetDatabase.Refresh();
    }
}
#endif
