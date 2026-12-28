#if UNITY_EDITOR
using System.IO;
using PakistanStreetRacing;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PakistanCityWorldBuilder
{
    private static readonly Color[] BuildingPalette =
    {
        new Color(0.62f, 0.55f, 0.43f), new Color(0.48f, 0.51f, 0.53f),
        new Color(0.72f, 0.66f, 0.54f), new Color(0.38f, 0.43f, 0.46f),
        new Color(0.57f, 0.48f, 0.39f)
    };

    [MenuItem("PSR/Worlds/Generate All 16 Pakistan Cities")]
    public static void GenerateAllCities()
    {
        string[] contractErrors = PakistanCityExperienceContract.ValidateCatalog();
        if (contractErrors.Length > 0)
        {
            Debug.LogError("City experience contract failed: " + string.Join(" | ", contractErrors));
            return;
        }
        string[] routeErrors = PakistanRouteCatalog.ValidateCatalog();
        if (routeErrors.Length > 0)
        {
            Debug.LogError("Pakistan route catalog failed: " + string.Join(" | ", routeErrors));
            return;
        }
        EnsureFolder("Assets/Scenes/Cities");
        for (int i = 0; i < PakistanCityCatalog.Cities.Length; i++)
            GenerateCity(i);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Generated " + PakistanCityCatalog.Cities.Length + " city scenes using the shared experience contract. Scenes are still greybox and require Unity/runtime/art review before release.");
    }

    [MenuItem("PSR/Worlds/Generate Selected City/Lahore")] private static void Lahore() { GenerateCity(0); }
    [MenuItem("PSR/Worlds/Generate Selected City/Islamabad")] private static void Islamabad() { GenerateCity(1); }
    [MenuItem("PSR/Worlds/Generate Selected City/Karachi")] private static void Karachi() { GenerateCity(2); }
    [MenuItem("PSR/Worlds/Generate Selected City/Faisalabad")] private static void Faisalabad() { GenerateCity(3); }
    [MenuItem("PSR/Worlds/Generate Selected City/Sahiwal")] private static void Sahiwal() { GenerateCity(4); }
    [MenuItem("PSR/Worlds/Generate Selected City/Samundri")] private static void Samundri() { GenerateCity(5); }
    [MenuItem("PSR/Worlds/Generate Selected City/Murree")] private static void Murree() { GenerateCity(6); }
    [MenuItem("PSR/Worlds/Generate Selected City/Multan")] private static void Multan() { GenerateCity(7); }
    [MenuItem("PSR/Worlds/Generate Selected City/Peshawar")] private static void Peshawar() { GenerateCity(8); }
    [MenuItem("PSR/Worlds/Generate Selected City/Rawalpindi")] private static void Rawalpindi() { GenerateCity(9); }
    [MenuItem("PSR/Worlds/Generate Selected City/Gujranwala")] private static void Gujranwala() { GenerateCity(10); }
    [MenuItem("PSR/Worlds/Generate Selected City/Hyderabad")] private static void Hyderabad() { GenerateCity(11); }
    [MenuItem("PSR/Worlds/Generate Selected City/Quetta")] private static void Quetta() { GenerateCity(12); }
    [MenuItem("PSR/Worlds/Generate Selected City/Bahawalpur")] private static void Bahawalpur() { GenerateCity(13); }
    [MenuItem("PSR/Worlds/Generate Selected City/Sialkot")] private static void Sialkot() { GenerateCity(14); }
    [MenuItem("PSR/Worlds/Generate Selected City/Abbottabad")] private static void Abbottabad() { GenerateCity(15); }

    private static void GenerateCity(int cityIndex)
    {
        string[] contractErrors = PakistanCityExperienceContract.ValidateCatalog();
        if (contractErrors.Length > 0)
        {
            Debug.LogError("City experience contract failed: " + string.Join(" | ", contractErrors));
            return;
        }
        string[] routeErrors = PakistanRouteCatalog.ValidateCatalog();
        if (routeErrors.Length > 0)
        {
            Debug.LogError("Pakistan route catalog failed: " + string.Join(" | ", routeErrors));
            return;
        }
        if (cityIndex < 0 || cityIndex >= PakistanCityCatalog.Cities.Length)
        {
            Debug.LogError("Invalid Pakistan city index: " + cityIndex);
            return;
        }
        PakistanCityDefinition city = PakistanCityCatalog.Get(cityIndex);
        EnsureFolder("Assets/Scenes");
        EnsureFolder("Assets/Scenes/Cities");
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientLight = new Color(0.52f, 0.54f, 0.57f);
        GameObject sun = new GameObject("Sun - " + city.displayName);
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        light.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(city.id == "murree" ? 34f : 48f, -32f, 0f);

        float half = city.worldSize * 0.5f;
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = city.displayName + " Terrain - " + city.terrainStyle;
        ground.transform.position = new Vector3(0f, -1.15f, 0f);
        ground.transform.localScale = new Vector3(city.worldSize, 1f, city.worldSize);
        SetColor(ground, city.id == "murree" ? new Color(0.19f, 0.28f, 0.19f) : new Color(0.28f, 0.31f, 0.24f));

        CreateMarkedRoad("Primary North South Arterial", new Vector3(0f, -0.52f, 0f), new Vector3(city.roadWidth * 1.45f, 0.12f, city.worldSize), true);
        CreateMarkedRoad("Primary East West Arterial", new Vector3(0f, -0.50f, 0f), new Vector3(city.worldSize, 0.12f, city.roadWidth * 1.45f), false);
        for (int lane = -2; lane <= 2; lane++)
        {
            float offset = lane * city.worldSize * 0.115f;
            CreateMarkedRoad("North South District Road " + lane, new Vector3(offset, -0.54f, 0f),
                new Vector3(city.roadWidth * 0.72f, 0.1f, city.worldSize), true);
            CreateMarkedRoad("East West District Road " + lane, new Vector3(0f, -0.53f, offset),
                new Vector3(city.worldSize, 0.1f, city.roadWidth * 0.72f), false);
        }

        int districtCount = city.districts == null ? 0 : city.districts.Length;
        for (int d = 0; d < districtCount; d++)
        {
            int col = d % 3;
            int row = d / 3;
            float cell = city.worldSize / 3f;
            Vector3 centre = new Vector3((col - 1) * cell, 0f, (1 - row) * cell);
            BuildDistrict(city, d, centre, cell * 0.72f);
            CreateDistrictSign(city, d, centre, cell);
        }
        PakistanCityVisualDetailBuilder.BuildCity(city);
        PakistanRegionalRouteBuilder.BuildSahiwal(city);
        PakistanRegionalHighwayTrafficBuilder.BuildSahiwal(city);
        PakistanRoadsideServiceBuilder.BuildCity(city);
        PakistanSahiwalRailwayRoadBuilder.BuildCity(city);
        PakistanSahiwalMarketAccessBuilder.BuildCity(city);
        PakistanSahiwalVillageRoadBuilder.BuildCity(city);
        PakistanAmbulanceRoadNetworkBuilder.BuildCity(city);
        PakistanCityTrafficSignalBuilder.BuildCity(city);
        // Pedestrian crossing walkers bind to these already-authored signal phases.
        PakistanPedestrianBuilder.BuildCity(city);
        PakistanCityJunctionBuilder.BuildCity(city);
        PakistanCityCrosswalkBuilder.BuildCity(city);
        PakistanCityTrafficNetworkBuilder.BuildCity(city);
        PakistanCarShowroomBuilder.BuildCity(city);
        if (city.id == "sahiwal") PakistanMakkahAutoDecorationBuilder.BuildSahiwal();
        BuildRegionalFeatures(city, half);
        PakistanScenicTourBuilder.BuildCity(city);
        BuildLandmarks(city, half);
        CreateCityLabel(city);
        string path = "Assets/Scenes/Cities/" + city.displayName.Replace(" ", "") + "StreetRacing.unity";
        EditorSceneManager.SaveScene(scene, path);
        Debug.Log("Saved " + city.displayName + " city scene: " + path);
    }

    private static void BuildDistrict(PakistanCityDefinition city, int index, Vector3 centre, float cellSize)
    {
        string district = city.districts[index];
        int buildings = PakistanCityExperienceContract.BuildingsPerDistrict;
        for (int b = 0; b < buildings; b++)
        {
            float angle = (b * 137.5f + index * 23f) * Mathf.Deg2Rad;
            float radius = cellSize * (0.12f + 0.25f * ((b % 3) / 2f));
            Vector3 pos = centre + new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            float height = city.id == "karachi" || city.id == "islamabad" ? 12f + (b % 4) * 7f :
                city.id == "murree" ? 6f + (b % 3) * 3f : 7f + (b % 5) * 2.8f;
            GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
            building.name = city.displayName + " - " + district + " - Building " + (b + 1);
            building.transform.position = new Vector3(pos.x, height * 0.5f, pos.z);
            building.transform.localScale = new Vector3(10f + (b % 3) * 3f, height, 11f + (b % 2) * 4f);
            SetColor(building, BuildingPalette[(index + b) % BuildingPalette.Length]);
        }
    }



    private static void CreateDistrictSign(PakistanCityDefinition city, int index, Vector3 centre, float cellSize)
    {
        if (city.districts == null || index < 0 || index >= city.districts.Length) return;
        float side = (index % 2 == 0) ? -1f : 1f;
        Vector3 position = centre + new Vector3(side * cellSize * 0.36f, 0f, -cellSize * 0.34f);
        CreateWorldSign(city.displayName + " - " + city.districts[index], position, city.districts[index]);
    }

    private static void CreateWorldSign(string objectName, Vector3 position, string text)
    {
        GameObject root = new GameObject("Roadside Sign - " + objectName);
        root.transform.position = position;
        GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cube);
        post.name = "Sign Support";
        post.transform.SetParent(root.transform, false);
        post.transform.localPosition = new Vector3(0f, 1.35f, 0f);
        post.transform.localScale = new Vector3(0.18f, 2.7f, 0.18f);
        SetColor(post, new Color(0.22f, 0.24f, 0.25f));
        GameObject board = GameObject.CreatePrimitive(PrimitiveType.Cube);
        board.name = "Sign Board";
        board.transform.SetParent(root.transform, false);
        board.transform.localPosition = new Vector3(0f, 2.65f, 0f);
        board.transform.localScale = new Vector3(5.4f, 1.15f, 0.16f);
        SetColor(board, new Color(0.055f, 0.23f, 0.18f));
        TextMesh label = new GameObject("Sign Text").AddComponent<TextMesh>();
        label.transform.SetParent(root.transform, false);
        label.transform.localPosition = new Vector3(0f, 2.65f, -0.095f);
        label.text = text.ToUpperInvariant();
        label.fontSize = 40;
        label.characterSize = 0.075f;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.color = Color.white;
    }
    private static void BuildRegionalFeatures(PakistanCityDefinition city, float half)
    {
        if (city.id == "karachi")
        {
            GameObject sea = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sea.name = "Arabian Sea Coastal Water";
            sea.transform.position = new Vector3(0f, -0.82f, -half * 0.78f);
            sea.transform.localScale = new Vector3(city.worldSize, 0.18f, city.worldSize * 0.34f);
            SetColor(sea, new Color(0.055f, 0.24f, 0.36f));
            for (int i = 0; i < 5; i++)
                CreateRoad("Port Freight Pier " + (i + 1), new Vector3(-half * 0.55f + i * 22f, -0.28f, -half * 0.55f),
                    new Vector3(5f, 0.45f, 42f), new Color(0.38f, 0.39f, 0.37f));
        }
        else if (city.id == "murree" || city.id == "islamabad" || city.id == "peshawar")
        {
            int ridges = city.id == "murree" ? 12 : 7;
            for (int i = 0; i < ridges; i++)
            {
                float angle = i * Mathf.PI * 2f / ridges;
                Vector3 pos = new Vector3(Mathf.Cos(angle) * half * 0.78f, city.id == "murree" ? 20f : 9f,
                    Mathf.Sin(angle) * half * 0.78f);
                GameObject ridge = GameObject.CreatePrimitive(PrimitiveType.Cube);
                ridge.name = city.displayName + " Mountain Ridge " + (i + 1);
                ridge.transform.position = pos;
                ridge.transform.rotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, city.id == "murree" ? 18f : 8f);
                ridge.transform.localScale = new Vector3(city.id == "murree" ? 100f : 125f,
                    city.id == "murree" ? 46f : 22f, 75f);
                SetColor(ridge, city.id == "murree" ? new Color(0.16f, 0.25f, 0.16f) : new Color(0.28f, 0.34f, 0.29f));
            }
        }
        else if (city.id == "lahore")
        {
            CreateRoad("Lahore Canal Waterway", new Vector3(-half * 0.32f, -0.78f, 0f),
                new Vector3(11f, 0.16f, city.worldSize * 0.92f), new Color(0.08f, 0.29f, 0.39f));
        }
        else if (city.id == "sahiwal" || city.id == "samundri" || city.id == "faisalabad")
        {
            for (int row = 0; row < 7; row++)
            {
                float z = -half * 0.82f + row * 18f;
                CreateRoad("Agricultural Irrigation Channel " + (row + 1),
                    new Vector3(half * 0.68f, -0.86f, z), new Vector3(2.4f, 0.12f, 13f),
                    new Color(0.11f, 0.32f, 0.22f));
            }
        }
    }

    private static void BuildLandmarks(PakistanCityDefinition city, float half)
    {
        if (city.landmarks == null) return;
        for (int i = 0; i < city.landmarks.Length; i++)
        {
            float angle = i * Mathf.PI * 2f / city.landmarks.Length;
            Vector3 position = new Vector3(Mathf.Cos(angle) * half * 0.34f, 0f, Mathf.Sin(angle) * half * 0.34f);
            GameObject baseObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseObject.name = city.displayName + " Landmark - " + city.landmarks[i];
            baseObject.transform.position = position + Vector3.up * 2.5f;
            baseObject.transform.localScale = new Vector3(18f, 5f, 18f);
            SetColor(baseObject, new Color(0.72f, 0.61f, 0.43f));
            GameObject tower = GameObject.CreatePrimitive(city.id == "murree" ? PrimitiveType.Cylinder : PrimitiveType.Cube);
            tower.name = city.landmarks[i] + " Landmark Silhouette";
            tower.transform.position = position + Vector3.up * 9f;
            tower.transform.localScale = city.id == "islamabad" ? new Vector3(5f, 14f, 5f) : new Vector3(8f, 13f, 8f);
            SetColor(tower, new Color(0.79f, 0.73f, 0.61f));
            CreateWorldSign(city.landmarks[i], position + new Vector3(0f, 0f, 16f), city.landmarks[i]);
            if (city.id == "multan" || city.id == "peshawar")
            {
                GameObject dome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                dome.name = city.landmarks[i] + " Heritage Dome";
                dome.transform.position = position + new Vector3(0f, 14f, 0f);
                dome.transform.localScale = new Vector3(10f, 7f, 10f);
                SetColor(dome, city.id == "multan" ? new Color(0.14f, 0.43f, 0.58f) : new Color(0.72f, 0.64f, 0.48f));
            }
        }
    }

    private static void CreateCityLabel(PakistanCityDefinition city)
    {
        GameObject label = new GameObject("CITY ID - " + city.id.ToUpperInvariant());
        label.transform.position = new Vector3(0f, 1f, 0f);
        label.AddComponent<CitySceneIdentity>().Configure(city.id, city.displayName);
    }


    private static void CreateMarkedRoad(string label, Vector3 position, Vector3 scale, bool northSouth)
    {
        Color asphalt = new Color(0.12f, 0.13f, 0.15f);
        CreateRoad(label, position, scale, asphalt);
        float top = position.y + scale.y * 0.5f + 0.008f;
        float roadWidth = northSouth ? scale.x : scale.z;
        float roadLength = northSouth ? scale.z : scale.x;
        float edgeOffset = roadWidth * 0.40f;
        Vector3 lineScale = northSouth
            ? new Vector3(0.16f, 0.018f, roadLength * 0.96f)
            : new Vector3(roadLength * 0.96f, 0.018f, 0.16f);
        Vector3 centre = new Vector3(position.x, top, position.z);
        CreateRoadStripe(label + " - Yellow Centre Line", centre,
            northSouth ? new Vector3(0.22f, 0.02f, roadLength * 0.96f) : new Vector3(roadLength * 0.96f, 0.02f, 0.22f),
            new Color(0.95f, 0.73f, 0.20f));
        Vector3 sideA = centre + (northSouth ? Vector3.right : Vector3.forward) * edgeOffset;
        Vector3 sideB = centre - (northSouth ? Vector3.right : Vector3.forward) * edgeOffset;
        CreateRoadStripe(label + " - Left Edge Line", sideA, lineScale, new Color(0.86f, 0.87f, 0.82f));
        CreateRoadStripe(label + " - Right Edge Line", sideB, lineScale, new Color(0.86f, 0.87f, 0.82f));
    }

    private static void CreateRoadStripe(string label, Vector3 position, Vector3 scale, Color color)
    {
        GameObject stripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        stripe.name = label;
        stripe.transform.position = position;
        stripe.transform.localScale = scale;
        Collider collider = stripe.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        SetColor(stripe, color);
    }
    private static void CreateRoad(string label, Vector3 position, Vector3 scale, Color color)
    {
        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = label;
        road.transform.position = position;
        road.transform.localScale = scale;
        SetColor(road, color);
    }

    private static void SetColor(GameObject target, Color color)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer == null) return;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return;
        Material material = new Material(shader);
        material.color = color;
        renderer.sharedMaterial = material;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string folder = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folder);
    }
}

#endif
