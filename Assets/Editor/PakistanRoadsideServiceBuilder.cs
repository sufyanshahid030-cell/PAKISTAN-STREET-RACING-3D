#if UNITY_EDITOR
using System.Collections.Generic;
using PakistanStreetRacing;
using UnityEngine;
using UnityEditor;

/// <summary>Creates shared roadside service locations in every generated Pakistan city greybox.</summary>
public static class PakistanRoadsideServiceBuilder
{
    private static Material storefrontGlass;
    private static Material shutterMaterial;
    private static Material signBoardMaterial;
    private static Material awningMaterial;
    private static Material doorMaterial;
    private static Material pumpDisplayMaterial;
    private static Material pumpTrimMaterial;
    private static Material pumpHoseMaterial;
    private static Material policeGlassMaterial;
    private static Material policeBarrierMaterial;
    private static Material policeWarningMaterial;
    private static readonly Dictionary<int, Material> ColorMaterials = new Dictionary<int, Material>();
    private static readonly RoadsideShopCategory[] Categories =
    {
        RoadsideShopCategory.Grocery, RoadsideShopCategory.GeneralStore, RoadsideShopCategory.MedicalStore,
        RoadsideShopCategory.TyreAndPuncture, RoadsideShopCategory.SpareParts, RoadsideShopCategory.Workshop,
        RoadsideShopCategory.FoodAndHotel, RoadsideShopCategory.GeneralStore, RoadsideShopCategory.Grocery
    };

    public static void BuildCity(PakistanCityDefinition city)
    {
        if (city == null || city.districts == null || city.districts.Length == 0) return;
        BuildShops(city);
        if (city.id == "sahiwal")\n        {\n            PakistanMakkahAutoDecorationBuilder.BuildSahiwal();\n            PakistanPlayerHomeBuilder.BuildSahiwal();\n        }
        BuildPetrolStations(city);
        BuildPoliceCheckpoint(city);
        BuildHospitals(city);
        BuildTollPlaza(city);
        BuildVehicleRecoveryPoints(city);
    }


    private static void BuildVehicleRecoveryPoints(PakistanCityDefinition city)
    {
        // Three marked recovery bays are placed beside the primary north-south arterial.
        // They are authored shoulder pads, not arbitrary roadside coordinates.
        float sideOffset = city.roadWidth * 2.35f;
        float[] roadPositions = { -city.worldSize * 0.31f, 0f, city.worldSize * 0.31f };
        for (int i = 0; i < roadPositions.Length; i++)
        {
            Vector3 position = new Vector3(sideOffset, 0f, roadPositions[i]);
            GameObject bay = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bay.name = city.displayName + " - Roadside Recovery Bay " + (i + 1);
            bay.transform.position = position + Vector3.down * 0.43f;
            bay.transform.localScale = new Vector3(12f, 0.16f, 18f);
            SetColor(bay, new Color(0.30f, 0.34f, 0.32f));
            GameObject marker = new GameObject("SAFE TOW DESTINATION - " + city.id + "-" + (i + 1));
            marker.transform.SetParent(bay.transform, false);
            marker.transform.localPosition = new Vector3(0f, 0.65f, 0f);
            marker.transform.localRotation = Quaternion.identity;
            VehicleRecoveryPoint point = marker.AddComponent<VehicleRecoveryPoint>();
            point.Configure(city.id + "-recovery-" + (i + 1), true);
            BuildTowTruckDisplay(city, marker.transform, i + 1);
            CreateLabel("ROADSIDE RECOVERY", position + new Vector3(0f, 2.2f, -9f), "TOW / RECOVERY");
        }
    }


    private static void BuildTowTruckDisplay(PakistanCityDefinition city, Transform anchor, int bayNumber)
    {
        GameObject truck = new GameObject(city.displayName + " Tow Truck " + bayNumber);
        truck.transform.SetParent(anchor, false);
        truck.transform.localPosition = new Vector3(0f, 0f, 5.2f);
        truck.transform.localRotation = Quaternion.identity;

        CreateTowPart(truck.transform, "Tow Truck Chassis", new Vector3(0f, 1.0f, 0f), new Vector3(3.1f, 0.55f, 7.0f), new Color(0.10f, 0.13f, 0.16f));
        CreateTowPart(truck.transform, "Tow Truck Cab", new Vector3(0f, 2.0f, -2.0f), new Vector3(2.85f, 1.85f, 2.55f), new Color(0.78f, 0.16f, 0.08f));
        CreateTowPart(truck.transform, "Tow Truck Windscreen", new Vector3(0f, 2.42f, -3.30f), new Vector3(2.25f, 0.95f, 0.08f), new Color(0.10f, 0.24f, 0.29f));
        CreateTowPart(truck.transform, "Tow Truck Rear Window", new Vector3(0f, 2.42f, -0.68f), new Vector3(2.2f, 0.85f, 0.07f), new Color(0.10f, 0.24f, 0.29f));
        CreateTowPart(truck.transform, "Tow Truck Flatbed", new Vector3(0f, 1.55f, 2.15f), new Vector3(2.9f, 0.28f, 3.8f), new Color(0.23f, 0.26f, 0.28f));
        CreateTowPart(truck.transform, "Tow Truck Wheel Lift Beam", new Vector3(0f, 1.05f, 4.25f), new Vector3(2.4f, 0.22f, 0.35f), new Color(0.58f, 0.60f, 0.61f));
        CreateTowPart(truck.transform, "Tow Truck Winch Mast", new Vector3(0f, 2.35f, 3.85f), new Vector3(0.25f, 1.8f, 0.25f), new Color(0.12f, 0.14f, 0.16f));
        CreateTowPart(truck.transform, "Tow Truck Winch Arm", new Vector3(0f, 3.15f, 4.15f), new Vector3(0.22f, 0.22f, 1.3f), new Color(0.12f, 0.14f, 0.16f));
        CreateTowPart(truck.transform, "Tow Truck Cable", new Vector3(0f, 2.0f, 4.85f), new Vector3(0.045f, 1.9f, 0.045f), new Color(0.04f, 0.04f, 0.04f));
        Transform hook = CreateTowPart(truck.transform, "Tow Truck Hook", new Vector3(0f, 1.0f, 4.85f), new Vector3(0.28f, 0.12f, 0.35f), new Color(0.65f, 0.66f, 0.67f));
        GameObject deck = new GameObject("Tow Truck Vehicle Loading Anchor");
        deck.transform.SetParent(truck.transform, false);
        deck.transform.localPosition = new Vector3(0f, 1.95f, 2.05f);
        deck.transform.localRotation = Quaternion.identity;
        TowTruckWinchController winch = truck.AddComponent<TowTruckWinchController>();
        winch.Configure(hook, deck.transform);
        truck.AddComponent<TowTruckRoadDispatchController>();

        for (int side = -1; side <= 1; side += 2)
        {
            for (int axle = -1; axle <= 1; axle += 2)
            {
                GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.name = "Tow Truck Tyre";
                wheel.transform.SetParent(truck.transform, false);
                wheel.transform.localPosition = new Vector3(side * 1.52f, 0.72f, axle == -1 ? -2.0f : 2.25f);
                wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                wheel.transform.localScale = new Vector3(0.82f, 0.22f, 0.82f);
                SetColor(wheel, new Color(0.025f, 0.025f, 0.028f));
            }
        }

        GameObject lightBar = new GameObject("Tow Truck Amber Warning Bar");
        lightBar.transform.SetParent(truck.transform, false);
        lightBar.transform.localPosition = new Vector3(0f, 3.02f, -2.0f);
        GameObject left = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        left.name = "Tow Truck Amber Beacon Left";
        left.transform.SetParent(lightBar.transform, false);
        left.transform.localPosition = new Vector3(-0.82f, 0f, 0f);
        left.transform.localScale = Vector3.one * 0.35f;
        GameObject right = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        right.name = "Tow Truck Amber Beacon Right";
        right.transform.SetParent(lightBar.transform, false);
        right.transform.localPosition = new Vector3(0.82f, 0f, 0f);
        right.transform.localScale = Vector3.one * 0.35f;
        TowTruckBeaconController beacon = truck.AddComponent<TowTruckBeaconController>();
        beacon.Configure(left.GetComponent<Renderer>(), right.GetComponent<Renderer>());
        CreateLabel("Tow Truck Identification", truck.transform.position + Vector3.up * 3.8f, "ROAD ASSISTANCE");
    }

    private static Transform CreateTowPart(Transform parent, string name, Vector3 localPosition, Vector3 localScale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        SetColor(part, color);
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        return part.transform;
    }

    private static void BuildShops(PakistanCityDefinition city)
    {
        int count = Mathf.Min(city.districts.Length, Categories.Length);
        float cell = city.worldSize / 3f;
        for (int i = 0; i < count; i++)
        {
            int col = i % 3;
            int row = i / 3;
            Vector3 centre = new Vector3((col - 1) * cell, 0f, (1 - row) * cell);
            // Put storefronts near a district access street, not on the central junction.
            Vector3 position = centre + new Vector3(cell * 0.29f, 0f, cell * 0.30f);
            GameObject shop = GameObject.CreatePrimitive(PrimitiveType.Cube);
            shop.name = city.displayName + " - " + city.districts[i] + " - " + Categories[i] + " Shop";
            shop.transform.position = position + Vector3.up * 2.1f;
            shop.transform.localScale = new Vector3(15f, 4.2f, 11f);
            SetColor(shop, i % 2 == 0 ? new Color(0.69f, 0.47f, 0.27f) : new Color(0.31f, 0.48f, 0.55f));
            BuildShopFront(shop.transform, Categories[i].ToString().ToUpperInvariant());
            Collider visualCollider = shop.GetComponent<Collider>();
            if (visualCollider != null) Object.DestroyImmediate(visualCollider);
            BoxCollider shopRange = shop.AddComponent<BoxCollider>();
            shopRange.isTrigger = true;
            shopRange.size = new Vector3(24f, 5f, 22f);
            RoadsideShop business = shop.AddComponent<RoadsideShop>();
            business.Configure(city.districts[i] + " " + Categories[i], Categories[i], new[]
            {
                new RoadsideShopProduct { itemId = "water_bottle", displayName = "Water Bottle", price = 80, stock = 40 },
                new RoadsideShopProduct { itemId = "snack_pack", displayName = "Snack Pack", price = 120, stock = 35 },
                new RoadsideShopProduct { itemId = "basic_toolkit", displayName = "Basic Toolkit", price = 650, stock = 12 },
                new RoadsideShopProduct { itemId = "first_aid_kit", displayName = "First Aid Kit", price = 450, stock = 10 }
            });
            if (Categories[i] == RoadsideShopCategory.Workshop ||
                Categories[i] == RoadsideShopCategory.TyreAndPuncture ||
                Categories[i] == RoadsideShopCategory.SpareParts)
            {
                VehicleWorkshopService workshop = shop.AddComponent<VehicleWorkshopService>();
                workshop.Configure(city.districts[i] + " " + Categories[i] + " Service", true);
            }
            CreateLabel("Shop Sign", position + new Vector3(0f, 4.55f, -6.2f), Categories[i].ToString().ToUpperInvariant());
        }
    }

    private static void BuildShopFront(Transform shop, string category)
    {
        EnsureShopMaterials();
        float frontZ = -5.58f;
        CreateDetailCube(shop, "Shop Sign Fascia", new Vector3(0f, 1.52f, frontZ), new Vector3(12.8f, 0.82f, 0.22f), signBoardMaterial);
        CreateDetailCube(shop, "Shop Entrance Door", new Vector3(0f, -0.88f, frontZ - 0.035f), new Vector3(1.55f, 2.35f, 0.12f), doorMaterial);
        CreateDetailCube(shop, "Shop Door Glass", new Vector3(0f, -0.72f, frontZ - 0.11f), new Vector3(1.12f, 1.52f, 0.035f), storefrontGlass);
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 4.05f;
            CreateDetailCube(shop, "Shop Display Window", new Vector3(x, -0.45f, frontZ - 0.06f), new Vector3(3.25f, 1.9f, 0.09f), storefrontGlass);
            CreateDetailCube(shop, "Shop Window Frame Top", new Vector3(x, 0.56f, frontZ - 0.13f), new Vector3(3.45f, 0.12f, 0.12f), shutterMaterial);
            CreateDetailCube(shop, "Shop Window Frame Bottom", new Vector3(x, -1.46f, frontZ - 0.13f), new Vector3(3.45f, 0.12f, 0.12f), shutterMaterial);
            CreateDetailCube(shop, "Shop Window Frame Left", new Vector3(x - 1.67f, -0.45f, frontZ - 0.13f), new Vector3(0.12f, 2.05f, 0.12f), shutterMaterial);
            CreateDetailCube(shop, "Shop Window Frame Right", new Vector3(x + 1.67f, -0.45f, frontZ - 0.13f), new Vector3(0.12f, 2.05f, 0.12f), shutterMaterial);
        }
        CreateDetailCube(shop, "Shop Awning", new Vector3(0f, 0.95f, frontZ - 0.75f), new Vector3(13.5f, 0.16f, 1.55f), awningMaterial);
        for (int post = -1; post <= 1; post += 2)
            CreateDetailCube(shop, "Shop Awning Support", new Vector3(post * 6.2f, 0.1f, frontZ - 0.72f), new Vector3(0.12f, 1.75f, 0.12f), shutterMaterial);
        CreateDetailCube(shop, "Shop Roller Shutter", new Vector3(0f, -0.86f, frontZ - 0.18f), new Vector3(1.7f, 2.2f, 0.055f), shutterMaterial);
        CreateLabel("Store Category Sign", shop.position + new Vector3(0f, 2.65f, frontZ - 0.3f), category);
    }

    private static void EnsureShopMaterials()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return;
        if (storefrontGlass == null) storefrontGlass = CreateSharedMaterial(shader, "PSR Shop Display Glass", new Color(0.12f, 0.25f, 0.29f), 0.62f, 0.72f);
        if (shutterMaterial == null) shutterMaterial = CreateSharedMaterial(shader, "PSR Shop Shutter Metal", new Color(0.28f, 0.31f, 0.32f), 0.72f, 0.58f);
        if (signBoardMaterial == null) signBoardMaterial = CreateSharedMaterial(shader, "PSR Shop Sign Fascia", new Color(0.08f, 0.19f, 0.25f), 0.12f, 0.42f);
        if (awningMaterial == null) awningMaterial = CreateSharedMaterial(shader, "PSR Shop Awning Fabric", new Color(0.72f, 0.18f, 0.10f), 0.02f, 0.3f);
        if (doorMaterial == null) doorMaterial = CreateSharedMaterial(shader, "PSR Shop Door Frame", new Color(0.16f, 0.12f, 0.09f), 0.22f, 0.4f);
    }

    private static Material CreateSharedMaterial(Shader shader, string materialName, Color color, float metallic, float smoothness)
    {
        Material material = new Material(shader) { name = materialName, color = color };
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        return material;
    }

    private static void CreateDetailCube(Transform parent, string objectName, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject detail = GameObject.CreatePrimitive(PrimitiveType.Cube);
        detail.name = objectName;
        detail.transform.SetParent(parent, false);
        detail.transform.localPosition = localPosition;
        detail.transform.localScale = localScale;
        Renderer renderer = detail.GetComponent<Renderer>();
        if (renderer != null && material != null) renderer.sharedMaterial = material;
        Collider collider = detail.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        GameObjectUtility.SetStaticEditorFlags(detail, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
    }

    private static void BuildPetrolStations(PakistanCityDefinition city)
    {
        // Fuel stations sit beside the north-south arterial, clear of its junctions.
        float roadEdge = city.roadWidth * 0.725f;
        float roadsideX = roadEdge + 18f;
        float alongRoad = city.worldSize * 0.24f;
        for (int i = 0; i < 2; i++)
        {
            Vector3 position = new Vector3(roadsideX, 0f, i == 0 ? -alongRoad : alongRoad);
            GameObject station = new GameObject(city.displayName + " Petrol Station " + (i + 1));
            station.transform.position = position;
            BoxCollider trigger = station.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(34f, 5f, 30f);
            PetrolStation service = station.AddComponent<PetrolStation>();
            service.Configure(city.displayName + " Petrol Pump " + (i + 1), 280);

            GameObject forecourt = GameObject.CreatePrimitive(PrimitiveType.Cube);
            forecourt.name = "Petrol Station Forecourt";
            forecourt.transform.SetParent(station.transform, false);
            forecourt.transform.localPosition = new Vector3(-5f, 0.05f, 0f);
            forecourt.transform.localScale = new Vector3(24f, 0.2f, 27f);
            SetColor(forecourt, new Color(0.25f, 0.27f, 0.28f));

            GameObject canopy = GameObject.CreatePrimitive(PrimitiveType.Cube);
            canopy.name = "Fuel Pump Canopy";
            canopy.transform.SetParent(station.transform, false);
            canopy.transform.localPosition = new Vector3(-5f, 5f, 0f);
            canopy.transform.localScale = new Vector3(24f, 0.7f, 17f);
            SetColor(canopy, new Color(0.78f, 0.12f, 0.10f));

            for (int pumpIndex = -1; pumpIndex <= 1; pumpIndex++)
            {
                GameObject pump = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pump.name = "Fuel Dispenser " + (pumpIndex + 2);
                pump.transform.SetParent(station.transform, false);
                pump.transform.localPosition = new Vector3(-5f + pumpIndex * 6f, 1.25f, 0f);
                pump.transform.localScale = new Vector3(1.7f, 2.5f, 1.5f);
                SetColor(pump, new Color(0.82f, 0.83f, 0.82f));
                BuildFuelDispenserDetails(pump.transform);
            }
            CreateLabel("Fuel Station Sign", position + Vector3.up * 7f, city.displayName.ToUpperInvariant());
        }
    }

    private static void BuildFuelDispenserDetails(Transform pump)
    {
        EnsurePumpMaterials();
        CreateDetailCube(pump, "Fuel Display Glass", new Vector3(0f, 0.36f, -0.77f), new Vector3(0.92f, 0.48f, 0.045f), pumpDisplayMaterial);
        CreateDetailCube(pump, "Fuel Display Bezel", new Vector3(0f, 0.36f, -0.80f), new Vector3(1.02f, 0.58f, 0.035f), pumpTrimMaterial);
        CreateDetailCube(pump, "Fuel Grade Button Panel", new Vector3(0f, -0.18f, -0.79f), new Vector3(0.78f, 0.32f, 0.05f), pumpTrimMaterial);
        CreateDetailCube(pump, "Fuel Pump Brand Strip", new Vector3(0f, 0.92f, -0.78f), new Vector3(1.25f, 0.16f, 0.045f), awningMaterial);
        CreateDetailCube(pump, "Fuel Nozzle Handle", new Vector3(0.68f, -0.2f, -0.45f), new Vector3(0.16f, 0.48f, 0.18f), pumpHoseMaterial);
        CreateDetailCube(pump, "Fuel Hose Vertical", new Vector3(0.78f, -0.55f, -0.35f), new Vector3(0.09f, 0.72f, 0.09f), pumpHoseMaterial);
    }

    private static void EnsurePumpMaterials()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return;
        if (pumpDisplayMaterial == null) pumpDisplayMaterial = CreateSharedMaterial(shader, "PSR Fuel Display Glass", new Color(0.025f, 0.09f, 0.11f), 0.12f, 0.82f);
        if (pumpTrimMaterial == null) pumpTrimMaterial = CreateSharedMaterial(shader, "PSR Fuel Dispenser Trim", new Color(0.12f, 0.16f, 0.17f), 0.62f, 0.66f);
        if (pumpHoseMaterial == null) pumpHoseMaterial = CreateSharedMaterial(shader, "PSR Fuel Hose Rubber", new Color(0.025f, 0.028f, 0.03f), 0.01f, 0.18f);
    }

    private static void BuildPoliceCheckpoint(PakistanCityDefinition city)
    {
        // Checkpoint is on the arterial away from the city-centre crossroads.
        Vector3 position = new Vector3(0f, 0f, -city.worldSize * 0.36f);
        GameObject checkpoint = new GameObject(city.displayName + " Traffic Police Checkpoint");
        checkpoint.transform.position = position;
        BoxCollider trigger = checkpoint.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(city.roadWidth * 1.45f, 4f, 16f);
        TrafficPoliceCheckpoint checkpointController = checkpoint.AddComponent<TrafficPoliceCheckpoint>();
        BuildCheckpointOfficers(checkpoint.transform, city.roadWidth);
        PolicePursuitController pursuit = checkpoint.AddComponent<PolicePursuitController>();
        Transform stationArrival = BuildPoliceStations(city);
        pursuit.Configure(stationArrival);

        GameObject booth = GameObject.CreatePrimitive(PrimitiveType.Cube);
        booth.name = "Traffic Police Booth";
        booth.transform.position = position + new Vector3(city.roadWidth * 1.15f, 2f, 0f);
        booth.transform.localScale = new Vector3(5f, 4f, 5f);
        SetColor(booth, new Color(0.18f, 0.31f, 0.39f));
        EnsurePoliceMaterials();
        // Give the booth a visible front window and a proper roof rather than a single plain block.
        CreateDetailCube(booth.transform, "Police Booth Front Glass", new Vector3(0f, 0.12f, -0.505f),
            new Vector3(3.35f, 1.15f, 0.035f), policeGlassMaterial);
        CreateDetailCube(booth.transform, "Police Booth Roof", new Vector3(0f, 0.53f, 0f),
            new Vector3(5.8f, 0.28f, 5.8f), policeBarrierMaterial);
        // Reflective striped barrier across the checkpoint approach.
        GameObject barrier = GameObject.CreatePrimitive(PrimitiveType.Cube);
        barrier.name = "Traffic Police Boom Barrier";
        barrier.transform.position = position + new Vector3(0f, 1.35f, -5.5f);
        barrier.transform.localScale = new Vector3(city.roadWidth * 1.25f, 0.22f, 0.28f);
        barrier.transform.SetParent(checkpoint.transform, true);
        checkpointController.ConfigureBarrier(barrier.transform);
        SetColor(barrier, new Color(0.92f, 0.82f, 0.12f));
        for (int cone = -2; cone <= 2; cone++)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.name = "Police Checkpoint Traffic Cone " + (cone + 3);
            marker.transform.position = position + new Vector3(cone * city.roadWidth * 0.22f, 0.58f, 4.8f);
            marker.transform.localScale = new Vector3(0.42f, 0.58f, 0.42f);
            SetColor(marker, new Color(0.92f, 0.25f, 0.055f));
        }
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject warning = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            warning.name = "Police Checkpoint Warning Beacon";
            warning.transform.position = position + new Vector3(side * (city.roadWidth * 0.88f), 3.5f, -4.5f);
            warning.transform.localScale = Vector3.one * 0.8f;
            Renderer warningRenderer = warning.GetComponent<Renderer>();
            if (warningRenderer != null && policeWarningMaterial != null) warningRenderer.sharedMaterial = policeWarningMaterial;
        }
        CreateLabel("Traffic Police Sign", position + Vector3.up * 6f, "TRAFFIC POLICE - DOCUMENT CHECK");
    }


    private static void BuildCheckpointOfficers(Transform checkpoint, float roadWidth)
    {
        Color uniform = new Color(0.035f, 0.13f, 0.27f);
        CreateHospitalStaffMember(checkpoint, "Traffic Police Constable",
            new Vector3(-roadWidth * 0.88f, -0.95f, -1.5f), uniform,
            new Color(0.68f, 0.45f, 0.34f), false);
        CreateHospitalStaffMember(checkpoint, "Traffic Police Inspector",
            new Vector3(roadWidth * 1.35f, -0.95f, -1.5f), uniform,
            new Color(0.78f, 0.55f, 0.41f), false);
    }

    private static void EnsurePoliceMaterials()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return;
        if (policeGlassMaterial == null) policeGlassMaterial = CreateSharedMaterial(shader, "PSR Police Booth Glass", new Color(0.08f, 0.2f, 0.24f), 0.45f, 0.78f);
        if (policeBarrierMaterial == null) policeBarrierMaterial = CreateSharedMaterial(shader, "PSR Police Checkpoint Metal", new Color(0.12f, 0.18f, 0.22f), 0.62f, 0.65f);
        if (policeWarningMaterial == null)
        {
            policeWarningMaterial = CreateSharedMaterial(shader, "PSR Police Warning Beacon", new Color(0.95f, 0.025f, 0.015f), 0.05f, 0.25f);
            if (policeWarningMaterial.HasProperty("_EmissionColor"))
            {
                policeWarningMaterial.EnableKeyword("_EMISSION");
                policeWarningMaterial.SetColor("_EmissionColor", new Color(1f, 0.015f, 0.005f) * 2.2f);
            }
        }
    }


    private static Transform BuildPoliceStations(PakistanCityDefinition city)
    {
        Transform primaryArrival = null;
        PoliceStationType[] types = { PoliceStationType.PunjabPolice, PoliceStationType.TrafficPolice, PoliceStationType.Commando };
        string[] labels = { "PUNJAB POLICE", "TRAFFIC POLICE", "PUNJAB ELITE / COMMANDO" };
        for (int i = 0; i < types.Length; i++)
        {
            Vector3 position = new Vector3(-city.worldSize * 0.34f + i * 15f, 0f, city.worldSize * 0.29f);
            GameObject station = GameObject.CreatePrimitive(PrimitiveType.Cube);
            station.name = city.displayName + " " + labels[i] + " STATION";
            station.transform.position = position + Vector3.up * 2f;
            station.transform.localScale = Vector3.one;
            Renderer stationMarker = station.GetComponent<Renderer>();
            if (stationMarker != null) Object.DestroyImmediate(stationMarker);
            Collider stationMarkerCollider = station.GetComponent<Collider>();
            if (stationMarkerCollider != null) Object.DestroyImmediate(stationMarkerCollider);
            Color stationColor = i == 0 ? new Color(0.08f, 0.19f, 0.34f) :
                i == 1 ? new Color(0.12f, 0.28f, 0.36f) : new Color(0.12f, 0.16f, 0.22f);
            BuildPoliceStationInterior(station.transform, stationColor, labels[i]);
            BuildPoliceStationStaff(station.transform, i);
            BoxCollider range = station.AddComponent<BoxCollider>();
            range.isTrigger = true;
            range.size = new Vector3(22f, 5f, 18f);
            GameObject arrival = new GameObject(city.displayName + " Police Arrest Arrival " + (i + 1));
            arrival.transform.position = position + new Vector3(0f, 0.8f, -6f);
            arrival.transform.SetParent(station.transform, true);
            PoliceStationFacility facility = station.AddComponent<PoliceStationFacility>();
            facility.Configure(city.displayName + " " + labels[i], types[i], arrival.transform);
            CreateLabel("Police Station Sign", position + Vector3.up * 5f, labels[i]);
            if (i == 0) primaryArrival = arrival.transform;
        }
        return primaryArrival;
    }

    private static void BuildPoliceStationStaff(Transform station, int stationVariant)
    {
        Color uniform = stationVariant == 2
            ? new Color(0.12f, 0.16f, 0.2f)
            : new Color(0.035f, 0.13f, 0.27f);
        CreateHospitalStaffMember(station, "Police Reception Officer",
            new Vector3(-5.2f, -0.95f, -4.6f), uniform, new Color(0.66f, 0.43f, 0.32f), false);
        CreateHospitalStaffMember(station, "Police Duty Officer",
            new Vector3(0.2f, -0.95f, -4.5f), uniform, new Color(0.78f, 0.56f, 0.42f), false);
        CreateHospitalStaffMember(station, stationVariant == 2 ? "Elite Commando Guard" : "Police Constable",
            new Vector3(6.4f, -0.95f, -3.6f), uniform, new Color(0.58f, 0.38f, 0.29f), false);
    }

    private static void BuildPoliceStationInterior(Transform station, Color wallColor, string label)
    {
        // Open-front station shell keeps reception, booking and holding areas visible from outside.
        CreateInteriorCube(station, "Police Station Left Exterior Wall", new Vector3(-8.2f, 0f, 0f),
            new Vector3(0.5f, 4.2f, 13f), wallColor);
        CreateInteriorCube(station, "Police Station Right Exterior Wall", new Vector3(8.2f, 0f, 0f),
            new Vector3(0.5f, 4.2f, 13f), wallColor);
        CreateInteriorCube(station, "Police Station Rear Wall", new Vector3(0f, 0f, 6.2f),
            new Vector3(16.5f, 4.2f, 0.5f), wallColor);
        CreateInteriorCube(station, "Police Station Front Left Wing", new Vector3(-5.9f, 0f, -6.2f),
            new Vector3(4.6f, 4.2f, 0.5f), wallColor);
        CreateInteriorCube(station, "Police Station Front Right Wing", new Vector3(5.9f, 0f, -6.2f),
            new Vector3(4.6f, 4.2f, 0.5f), wallColor);
        CreateInteriorCube(station, "Police Station Roof", new Vector3(0f, 2.15f, 0f),
            new Vector3(17f, 0.3f, 13.5f), new Color(0.08f, 0.1f, 0.13f));
        CreateInteriorCube(station, "Police Reception Counter", new Vector3(-4.9f, -0.75f, -3.5f),
            new Vector3(5.2f, 1.25f, 1.1f), new Color(0.35f, 0.27f, 0.19f));
        CreateInteriorCube(station, "Police Booking Desk", new Vector3(1.3f, -0.75f, -3.5f),
            new Vector3(4.2f, 1.25f, 1.1f), new Color(0.31f, 0.34f, 0.36f));
        CreateInteriorCube(station, "Police Booking Monitor", new Vector3(1.3f, 0.05f, -3.5f),
            new Vector3(1.2f, 0.75f, 0.16f), new Color(0.025f, 0.08f, 0.1f));
        CreateInteriorCube(station, "Police Holding Cell Back Wall", new Vector3(5.2f, -0.1f, 2.1f),
            new Vector3(5.1f, 3.2f, 0.22f), new Color(0.32f, 0.35f, 0.38f));
        CreateInteriorCube(station, "Police Holding Cell Side Wall", new Vector3(2.7f, -0.1f, 0.4f),
            new Vector3(0.22f, 3.2f, 3.6f), new Color(0.32f, 0.35f, 0.38f));
        for (int bar = 0; bar < 7; bar++)
        {
            float x = 3.1f + bar * 0.68f;
            CreateInteriorCube(station, "Holding Cell Steel Bar " + (bar + 1),
                new Vector3(x, -0.1f, -1.35f), new Vector3(0.09f, 3.1f, 0.09f),
                new Color(0.55f, 0.59f, 0.62f));
        }
        CreateInteriorCube(station, "Police Holding Bench", new Vector3(5.1f, -1.1f, 3.1f),
            new Vector3(3.1f, 0.25f, 0.8f), new Color(0.28f, 0.3f, 0.32f));
        CreateLabel("Police Station Interior Sign", station.position + new Vector3(0f, 1.8f, -5.9f),
            label + " | RECEPTION / BOOKING");
    }

    private static void BuildHospitals(PakistanCityDefinition city)
    {
        HospitalType[] types = { HospitalType.Government, HospitalType.Private };
        string[] names = { "GOVERNMENT DISTRICT HEADQUARTERS HOSPITAL", "PRIVATE GENERAL HOSPITAL" };
        for (int i = 0; i < types.Length; i++)
        {
            Vector3 position = new Vector3(city.worldSize * 0.34f, 0f, -city.worldSize * 0.28f + i * 19f);
            GameObject hospital = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hospital.name = city.displayName + " " + names[i];
            hospital.transform.position = position + Vector3.up * 3f;
            hospital.transform.localScale = Vector3.one;
            Color shellColor = i == 0 ? new Color(0.78f, 0.82f, 0.78f) : new Color(0.72f, 0.76f, 0.84f);
            BuildHospitalShell(hospital.transform, shellColor);
            BoxCollider range = hospital.AddComponent<BoxCollider>();
            range.isTrigger = true;
            range.size = new Vector3(29f, 7f, 24f);
            HospitalFacility facility = hospital.AddComponent<HospitalFacility>();
            facility.Configure(city.displayName + " " + names[i], types[i]);
            BuildHospitalInterior(hospital.transform, i);
            GameObject theatreLightObject = new GameObject("Operating Theatre Surgical Light");
            theatreLightObject.transform.SetParent(hospital.transform, false);
            theatreLightObject.transform.localPosition = new Vector3(7.7f, 2.45f, -1.5f);
            theatreLightObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Light theatreLight = theatreLightObject.AddComponent<Light>();
            theatreLight.type = LightType.Spot;
            theatreLight.color = new Color(0.82f, 0.95f, 1f);
            theatreLight.intensity = 3f;
            theatreLight.range = 10f;
            theatreLight.spotAngle = 82f;
            facility.ConfigureOperatingTheatreLight(theatreLight);
            CreateLabel("Hospital Sign", position + Vector3.up * 7f, i == 0 ? "GOVT HOSPITAL - EMERGENCY" : "PRIVATE HOSPITAL - 24/7");
            for (int wing = -1; wing <= 1; wing += 2)
            {
                GameObject window = GameObject.CreatePrimitive(PrimitiveType.Cube);
                window.name = "Hospital Glass Window";
                window.transform.position = position + new Vector3(wing * 7f, 3.1f, -8.65f);
                window.transform.localScale = new Vector3(5f, 2.3f, 0.08f);
                SetColor(window, new Color(0.18f, 0.48f, 0.62f));
                Collider windowCollider = window.GetComponent<Collider>();
                if (windowCollider != null) Object.DestroyImmediate(windowCollider);
            }
            GameObject emergency = GameObject.CreatePrimitive(PrimitiveType.Cube);
            emergency.name = "Hospital Emergency Entrance";
            emergency.transform.position = position + new Vector3(0f, 1.1f, -8.8f);
            emergency.transform.localScale = new Vector3(4f, 2.2f, 0.35f);
            SetColor(emergency, new Color(0.78f, 0.12f, 0.1f));
            Collider emergencyCollider = emergency.GetComponent<Collider>();
            if (emergencyCollider != null) Object.DestroyImmediate(emergencyCollider);
        }
    }



    private static void BuildHospitalShell(Transform hospital, Color wallColor)
    {
        // Build an open-front shell so reception, ward beds and operating room props remain visible.
        CreateInteriorCube(hospital, "Hospital Left Exterior Wall", new Vector3(-11.2f, 0f, 0f),
            new Vector3(0.6f, 6f, 17f), wallColor);
        CreateInteriorCube(hospital, "Hospital Right Exterior Wall", new Vector3(11.2f, 0f, 0f),
            new Vector3(0.6f, 6f, 17f), wallColor);
        CreateInteriorCube(hospital, "Hospital Rear Exterior Wall", new Vector3(0f, 0f, 8.2f),
            new Vector3(23f, 6f, 0.6f), wallColor);
        CreateInteriorCube(hospital, "Hospital Front Left Wing", new Vector3(-7.5f, 0f, -8.2f),
            new Vector3(8f, 6f, 0.6f), wallColor);
        CreateInteriorCube(hospital, "Hospital Front Right Wing", new Vector3(7.5f, 0f, -8.2f),
            new Vector3(8f, 6f, 0.6f), wallColor);
        CreateInteriorCube(hospital, "Hospital Entrance Lintel", new Vector3(0f, 2.65f, -8.2f),
            new Vector3(7f, 0.7f, 0.6f), wallColor);
        CreateInteriorCube(hospital, "Hospital Roof", new Vector3(0f, 3.1f, 0f),
            new Vector3(23.5f, 0.35f, 17.5f), new Color(0.28f, 0.34f, 0.38f));
    }

    private static void BuildHospitalInterior(Transform hospital, int variant)
    {
        // Compact, readable interior props inside the generated hospital shell.
        Color wall = variant == 0 ? new Color(0.82f, 0.86f, 0.82f) : new Color(0.78f, 0.84f, 0.9f);
        Color bed = new Color(0.86f, 0.9f, 0.91f);
        CreateInteriorCube(hospital, "Hospital Reception Counter", new Vector3(-7f, -1.15f, -5.4f),
            new Vector3(5.2f, 1.2f, 1.1f), new Color(0.48f, 0.55f, 0.59f));
        CreateInteriorCube(hospital, "Emergency Ward Partition", new Vector3(0f, -0.05f, 1.7f),
            new Vector3(0.18f, 5.2f, 7.5f), wall);
        CreateInteriorCube(hospital, "Operating Theatre Partition", new Vector3(6.8f, -0.05f, 1.7f),
            new Vector3(0.18f, 5.2f, 7.5f), wall);
        for (int i = 0; i < 2; i++)
        {
            float z = -2.8f + i * 4.5f;
            CreateInteriorCube(hospital, "Emergency Patient Bed " + (i + 1), new Vector3(-4.1f, -1.25f, z),
                new Vector3(2.1f, 0.35f, 3.4f), bed);
            CreateInteriorCube(hospital, "Patient Bed Headboard " + (i + 1), new Vector3(-4.1f, -0.85f, z + 1.65f),
                new Vector3(2.1f, 0.85f, 0.12f), new Color(0.45f, 0.58f, 0.62f));
            for (int leg = -1; leg <= 1; leg += 2)
                CreateInteriorCube(hospital, "Bed Leg", new Vector3(-4.1f + leg * 0.82f, -2.05f, z),
                    new Vector3(0.12f, 1.25f, 0.12f), new Color(0.3f, 0.34f, 0.36f));
        }
        CreateInteriorCube(hospital, "Operating Theatre Table", new Vector3(7.7f, -1.2f, -1.5f),
            new Vector3(2.5f, 0.38f, 3.2f), new Color(0.72f, 0.78f, 0.8f));
        CreateInteriorCube(hospital, "Operating Theatre Lamp", new Vector3(7.7f, 2.05f, -1.5f),
            new Vector3(1.3f, 0.18f, 1.3f), new Color(0.86f, 0.9f, 0.72f));
        CreateInteriorCube(hospital, "Emergency Cross Sign", new Vector3(-7f, 2.2f, 5.8f),
            new Vector3(1.8f, 0.2f, 0.45f), new Color(0.78f, 0.08f, 0.08f));
        CreateInteriorCube(hospital, "Ambulance Emergency Bay Pad", new Vector3(0f, -2.85f, -12.2f),
            new Vector3(16f, 0.08f, 6.5f), new Color(0.2f, 0.23f, 0.25f));
        CreateInteriorCube(hospital, "Ambulance Bay Left Marking", new Vector3(-7.2f, -2.78f, -12.2f),
            new Vector3(0.12f, 0.04f, 6f), Color.white);
        CreateInteriorCube(hospital, "Ambulance Bay Right Marking", new Vector3(7.2f, -2.78f, -12.2f),
            new Vector3(0.12f, 0.04f, 6f), Color.white);
        CreateInteriorCube(hospital, "Ambulance Bay Stop Marking", new Vector3(0f, -2.78f, -14.9f),
            new Vector3(14.4f, 0.04f, 0.12f), Color.white);
        BuildHospitalStaff(hospital);
        CreatePatientMonitor(hospital);
    }

    private static void BuildHospitalStaff(Transform hospital)
    {
        // Four visible staff stations per hospital: reception, doctor, nurse and surgeon.
        CreateHospitalStaffMember(hospital, "Hospital Receptionist", new Vector3(-7f, -0.2f, -6.7f),
            new Color(0.12f, 0.24f, 0.42f), new Color(0.82f, 0.61f, 0.46f), false);
        CreateHospitalStaffMember(hospital, "Emergency Doctor", new Vector3(-8.2f, -1.2f, -1.2f),
            Color.white, new Color(0.72f, 0.49f, 0.36f), true);
        CreateHospitalStaffMember(hospital, "Emergency Nurse", new Vector3(-1.9f, -1.2f, -3.6f),
            new Color(0.12f, 0.55f, 0.62f), new Color(0.88f, 0.66f, 0.52f), false);
        CreateHospitalStaffMember(hospital, "Operating Surgeon", new Vector3(5.7f, -1.2f, -2.8f),
            new Color(0.12f, 0.48f, 0.42f), new Color(0.65f, 0.43f, 0.34f), true);
    }

    private static void CreateHospitalStaffMember(Transform parent, string role, Vector3 localPosition,
        Color uniform, Color skin, bool hasMask)
    {
        GameObject staff = new GameObject(role);
        staff.transform.SetParent(parent, false);
        staff.transform.localPosition = localPosition;
        staff.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        CreateStaffPart(staff.transform, "Uniform Body", PrimitiveType.Capsule,
            new Vector3(0f, 0.92f, 0f), new Vector3(0.52f, 0.72f, 0.32f), uniform);
        CreateStaffPart(staff.transform, "Head", PrimitiveType.Sphere,
            new Vector3(0f, 1.95f, 0f), new Vector3(0.38f, 0.44f, 0.36f), skin);
        CreateStaffPart(staff.transform, "Left Arm", PrimitiveType.Capsule,
            new Vector3(-0.39f, 1.02f, 0f), new Vector3(0.16f, 0.53f, 0.16f), uniform);
        CreateStaffPart(staff.transform, "Right Arm", PrimitiveType.Capsule,
            new Vector3(0.39f, 1.02f, 0f), new Vector3(0.16f, 0.53f, 0.16f), uniform);
        CreateStaffPart(staff.transform, "Left Shoe", PrimitiveType.Cube,
            new Vector3(-0.17f, 0.12f, -0.04f), new Vector3(0.22f, 0.16f, 0.42f), new Color(0.12f, 0.13f, 0.15f));
        CreateStaffPart(staff.transform, "Right Shoe", PrimitiveType.Cube,
            new Vector3(0.17f, 0.12f, -0.04f), new Vector3(0.22f, 0.16f, 0.42f), new Color(0.12f, 0.13f, 0.15f));
        if (hasMask)
            CreateStaffPart(staff.transform, "Medical Face Mask", PrimitiveType.Cube,
                new Vector3(0f, 1.88f, -0.19f), new Vector3(0.25f, 0.13f, 0.035f), Color.white);
        CreateLabel(role + " Nameplate", staff.transform.position + Vector3.up * 2.45f, role.ToUpperInvariant());
    }

    private static void CreateStaffPart(Transform parent, string label, PrimitiveType shape,
        Vector3 localPosition, Vector3 scale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(shape);
        part.name = label;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = scale;
        SetColor(part, color);
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        GameObjectUtility.SetStaticEditorFlags(part, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
    }

    private static void CreatePatientMonitor(Transform hospital)
    {
        GameObject monitor = new GameObject("Emergency Patient Monitor");
        monitor.transform.SetParent(hospital, false);
        monitor.transform.localPosition = new Vector3(-1.8f, 0.15f, 3.8f);
        CreateStaffPart(monitor.transform, "Monitor Screen", PrimitiveType.Cube,
            new Vector3(0f, 1.05f, 0f), new Vector3(1.05f, 0.78f, 0.16f), new Color(0.025f, 0.09f, 0.12f));
        CreateStaffPart(monitor.transform, "Monitor ECG Trace", PrimitiveType.Cube,
            new Vector3(0f, 1.08f, -0.09f), new Vector3(0.72f, 0.035f, 0.025f), new Color(0.1f, 1f, 0.45f));
        CreateStaffPart(monitor.transform, "Monitor Stand", PrimitiveType.Cylinder,
            new Vector3(0f, 0.42f, 0f), new Vector3(0.09f, 0.38f, 0.09f), new Color(0.35f, 0.4f, 0.43f));
    }

    private static void CreateInteriorCube(Transform parent, string label, Vector3 localPosition, Vector3 scale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = label;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = scale;
        SetColor(part, color);
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        GameObjectUtility.SetStaticEditorFlags(part, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
    }

    private static void BuildTollPlaza(PakistanCityDefinition city)
    {
        // A single stylized toll plaza on the outer arterial approach of each city greybox.
        Vector3 position = new Vector3(0f, 0f, city.worldSize * 0.43f);
        GameObject plaza = new GameObject(city.displayName + " Toll Plaza");
        plaza.transform.position = position;
        BoxCollider trigger = plaza.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(city.roadWidth * 2.1f, 5f, 24f);
        TollPlaza toll = plaza.AddComponent<TollPlaza>();
        toll.Configure(city.displayName + " Toll Plaza", 0);

        for (int lane = -1; lane <= 1; lane++)
        {
            float x = lane * city.roadWidth * 0.48f;
            GameObject booth = GameObject.CreatePrimitive(PrimitiveType.Cube);
            booth.name = "Toll Booth Lane " + (lane + 2);
            booth.transform.position = position + new Vector3(x, 2.1f, 0f);
            booth.transform.localScale = new Vector3(5f, 4.2f, 6f);
            SetColor(booth, new Color(0.78f, 0.72f, 0.55f));

            GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.name = "Toll Canopy Lane " + (lane + 2);
            roof.transform.position = position + new Vector3(x, 4.5f, 0f);
            roof.transform.localScale = new Vector3(8f, 0.55f, 15f);
            SetColor(roof, new Color(0.12f, 0.28f, 0.38f));

            GameObject barrier = GameObject.CreatePrimitive(PrimitiveType.Cube);
            barrier.name = "Toll Barrier Lane " + (lane + 2);
            barrier.transform.position = position + new Vector3(x, 1.3f, 8f);
            barrier.transform.localScale = new Vector3(4.5f, 0.22f, 0.22f);
            SetColor(barrier, new Color(0.9f, 0.82f, 0.12f));
        }
        CreateLabel("Toll Plaza Sign", position + Vector3.up * 7f, city.displayName.ToUpperInvariant() + " TOLL PLAZA");
    }

    private static void CreateLabel(string objectName, Vector3 position, string text)
    {
        GameObject label = new GameObject(objectName);
        label.transform.position = position;
        TextMesh mesh = label.AddComponent<TextMesh>();
        mesh.text = text;
        mesh.fontSize = 48;
        mesh.characterSize = 0.12f;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = Color.white;
    }

    private static void SetColor(GameObject target, Color color)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer == null) return;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return;
        int key = color.GetHashCode();
        if (!ColorMaterials.TryGetValue(key, out Material material) || material == null)
        {
            material = new Material(shader) { name = "PSR Roadside Color " + key, color = color };
            ColorMaterials[key] = material;
        }
        renderer.sharedMaterial = material;
    }
}
#endif
