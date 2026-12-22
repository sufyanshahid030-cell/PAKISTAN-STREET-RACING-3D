#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PakistanCityBlockoutBuilder
{
    [MenuItem("PSR/World/Create Pakistan City Blockout")]
    public static void CreateBlockout()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject root = new GameObject("Pakistan City Blockout");

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "City Ground";
        ground.transform.SetParent(root.transform);
        ground.transform.position = new Vector3(0f, -0.6f, 0f);
        ground.transform.localScale = new Vector3(920f, 1f, 920f);
        ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.24f,0.27f,0.23f));

        GameObject roads = new GameObject("Road Network");
        roads.transform.SetParent(root.transform);
        AddRoad(roads.transform,"Main Boulevard",new Vector3(0f,0f,0f),new Vector3(28f,0.2f,880f));
        AddRoad(roads.transform,"Cross Avenue",new Vector3(0f,0.02f,0f),new Vector3(880f,0.2f,24f));
        AddRoad(roads.transform,"North Link",new Vector3(-72f,0.02f,0f),new Vector3(14f,0.2f,880f));
        AddRoad(roads.transform,"South Link",new Vector3(72f,0.02f,0f),new Vector3(12f,0.2f,240f));
        GameObject districts = new GameObject("District Building Blocks");
        districts.transform.SetParent(root.transform);
        Color[] palette = { new Color(0.62f,0.48f,0.34f), new Color(0.72f,0.68f,0.56f), new Color(0.42f,0.48f,0.52f), new Color(0.68f,0.56f,0.42f) };
        Transform[] districtChunks = new Transform[PakistanStreetRacing.PakistanDistrictCatalog.Districts.Length];
        for (int districtIndex = 0; districtIndex < districtChunks.Length; districtIndex++)
        {
            PakistanStreetRacing.PakistanDistrictDefinition definition = PakistanStreetRacing.PakistanDistrictCatalog.Get(districtIndex);
            int gridX = districtIndex % 3 - 1;
            int gridZ = districtIndex / 3 - 1;
            GameObject district = new GameObject(definition.displayName + " District Chunk");
            district.transform.SetParent(districts.transform);
            district.transform.position = new Vector3(gridX * 270f, 0f, gridZ * 270f);
            districtChunks[districtIndex] = district.transform;

            for (int x = -1; x <= 1; x++)
            for (int z = -1; z <= 1; z++)
            {
                float height = 8f + ((districtIndex * 11 + x * 7 + z * 13 + 100) % 5) * 5f;
                GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
                building.name = definition.displayName + " Building " + x + "_" + z;
                building.transform.SetParent(district.transform);
                building.transform.localPosition = new Vector3(x * 68f, height * 0.5f, z * 68f);
                building.transform.localScale = new Vector3(42f, height, 42f);
                building.GetComponent<Renderer>().sharedMaterial = MakeMaterial(palette[(districtIndex + x - z + 40) % palette.Length]);
            }
        }
        GameObject chunkSystem = new GameObject("Open World District Streaming");
        chunkSystem.transform.SetParent(root.transform);
        PakistanStreetRacing.WorldChunkStreamer streamer = chunkSystem.AddComponent<PakistanStreetRacing.WorldChunkStreamer>();
        streamer.Configure(null, districtChunks, 390f);

        // Add connecting arterial roads and a perimeter bypass to link the district grid.
        AddRoad(roads.transform, "East West Arterial", new Vector3(0f, 0.03f, 270f), new Vector3(880f, 0.2f, 20f));
        AddRoad(roads.transform, "North South Arterial", new Vector3(270f, 0.03f, 0f), new Vector3(20f, 0.2f, 880f));
        AddRoad(roads.transform, "Outer Ring North", new Vector3(0f, 0.03f, 430f), new Vector3(880f, 0.2f, 16f));
        AddRoad(roads.transform, "Outer Ring South", new Vector3(0f, 0.03f, -430f), new Vector3(880f, 0.2f, 16f));
        AddRoad(roads.transform, "Outer Ring East", new Vector3(430f, 0.03f, 0f), new Vector3(16f, 0.2f, 880f));
        AddRoad(roads.transform, "Outer Ring West", new Vector3(-430f, 0.03f, 0f), new Vector3(16f, 0.2f, 880f));

        GameObject landmark = GameObject.CreatePrimitive(PrimitiveType.Cube);
        landmark.name = "Civic Landmark Placeholder";
        landmark.transform.SetParent(root.transform);
        landmark.transform.position = new Vector3(0f, 11f, 350f);
        landmark.transform.localScale = new Vector3(38f, 22f, 38f);
        landmark.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.75f,0.72f,0.62f));

        GameObject sun = new GameObject("City Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        light.shadows = LightShadows.Soft;
        light.shadowStrength = 0.92f;
        sun.transform.rotation = Quaternion.Euler(48f,-30f,0f);
        DayNightCycle cycle = sun.AddComponent<DayNightCycle>();
        cycle.Configure(light, 720f);

        GameObject streetLighting = new GameObject("Automatic Street Lighting");
        streetLighting.transform.SetParent(root.transform);
        System.Collections.Generic.List<Light> streetLamps = new System.Collections.Generic.List<Light>();
        for (int i = -4; i <= 4; i++)
        {
            float z = i * 25f;
            CreateStreetLamp(streetLighting.transform, new Vector3(-14f, 0f, z), streetLamps);
            CreateStreetLamp(streetLighting.transform, new Vector3(14f, 0f, z + 12f), streetLamps);
        }
        AutomaticLightController automaticLights = streetLighting.AddComponent<AutomaticLightController>();
        automaticLights.Configure(cycle, streetLamps.ToArray());

        GameObject roadMarkings = new GameObject("Road Markings");
        roadMarkings.transform.SetParent(root.transform);
        Material markingMaterial = MakeMaterial(new Color(0.88f, 0.82f, 0.62f));
        for (int z = -410; z <= 410; z += 12)
            AddMarking(roadMarkings.transform, "Boulevard Dash", new Vector3(0f, 0.14f, z), new Vector3(0.22f, 0.035f, 5f), markingMaterial);
        for (int x = -410; x <= 410; x += 12)
            AddMarking(roadMarkings.transform, "Cross Avenue Dash", new Vector3(x, 0.15f, 0f), new Vector3(5f, 0.035f, 0.22f), markingMaterial);

        // Raised pedestrian pavements and zebra crossings improve junction readability.
        Material pavementMaterial = MakeMaterial(new Color(0.38f, 0.39f, 0.37f));
        AddSurface(roadMarkings.transform, "Boulevard West Sidewalk", new Vector3(-17f, 0.12f, 0f), new Vector3(4f, 0.22f, 880f), pavementMaterial);
        AddSurface(roadMarkings.transform, "Boulevard East Sidewalk", new Vector3(17f, 0.12f, 0f), new Vector3(4f, 0.22f, 880f), pavementMaterial);
        AddSurface(roadMarkings.transform, "Cross Avenue North Sidewalk", new Vector3(0f, 0.12f, 15f), new Vector3(880f, 0.22f, 3f), pavementMaterial);
        AddSurface(roadMarkings.transform, "Cross Avenue South Sidewalk", new Vector3(0f, 0.12f, -15f), new Vector3(880f, 0.22f, 3f), pavementMaterial);
        for (int stripe = -5; stripe <= 5; stripe++)
        {
            float stripeX = stripe * 2f;
            AddMarking(roadMarkings.transform, "North Zebra Crossing", new Vector3(stripeX, 0.17f, 18f), new Vector3(1.1f, 0.035f, 4f), markingMaterial);
            AddMarking(roadMarkings.transform, "South Zebra Crossing", new Vector3(stripeX, 0.17f, -18f), new Vector3(1.1f, 0.035f, 4f), markingMaterial);
        }
        for (int z = -410; z <= 410; z += 12)
        {
            AddMarking(roadMarkings.transform, "West Lane Edge", new Vector3(-12.5f, 0.15f, z), new Vector3(0.18f, 0.035f, 5f), markingMaterial);
            AddMarking(roadMarkings.transform, "East Lane Edge", new Vector3(12.5f, 0.15f, z), new Vector3(0.18f, 0.035f, 5f), markingMaterial);
        }

        GameObject trafficTemplate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        trafficTemplate.name = "Traffic Vehicle Template";
        trafficTemplate.transform.position = new Vector3(0f, -20f, 0f);
        trafficTemplate.transform.localScale = new Vector3(1.8f, 0.8f, 3.5f);
        trafficTemplate.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.12f,0.32f,0.62f));
        Rigidbody trafficBody = trafficTemplate.AddComponent<Rigidbody>();
        trafficBody.mass = 1100f;
        trafficTemplate.AddComponent<ArcadeVehicleController>();
        VehicleHeadlightController vehicleLights = trafficTemplate.AddComponent<VehicleHeadlightController>();
        Light[] headlamps = new Light[2];
        for (int i = 0; i < headlamps.Length; i++)
        {
            GameObject headlamp = new GameObject("Vehicle Headlight " + (i + 1));
            headlamp.transform.SetParent(trafficTemplate.transform, false);
            headlamp.transform.localPosition = new Vector3(i == 0 ? -0.58f : 0.58f, 0.12f, 1.78f);
            headlamp.transform.localRotation = Quaternion.Euler(5f, 0f, 0f);
            Light beam = headlamp.AddComponent<Light>();
            beam.type = LightType.Spot;
            beam.color = new Color(1f, 0.91f, 0.72f);
            beam.intensity = 3f;
            beam.range = 28f;
            beam.spotAngle = 52f;
            beam.shadows = LightShadows.None;
            headlamps[i] = beam;
        }
        vehicleLights.Configure(cycle, headlamps);
        trafficTemplate.SetActive(false);

        Transform[] trafficRoute = new Transform[4];
        Vector3[] trafficPoints = {
            new Vector3(-5f,0.5f,-95f), new Vector3(-5f,0.5f,-25f),
            new Vector3(-5f,0.5f,45f), new Vector3(-5f,0.5f,110f)
        };
        for (int i = 0; i < trafficPoints.Length; i++)
        {
            GameObject waypoint = new GameObject("Traffic Route " + (i + 1));
            waypoint.transform.SetParent(root.transform);
            waypoint.transform.position = trafficPoints[i];
            trafficRoute[i] = waypoint.transform;
        }
        GameObject trafficSystem = new GameObject("Traffic System");
        trafficSystem.transform.SetParent(root.transform);
        TrafficSpawner spawner = trafficSystem.AddComponent<TrafficSpawner>();
        spawner.Configure(trafficTemplate, trafficRoute, 4, true);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/PakistanCityBlockout.unity");
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = root;
        Debug.Log("Pakistan city greybox saved to Assets/Scenes/PakistanCityBlockout.unity.");
    }

    private static void CreateStreetLamp(Transform parent, Vector3 position, System.Collections.Generic.List<Light> lights)
    {
        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = "Street Lamp Pole";
        pole.transform.SetParent(parent);
        pole.transform.position = position + new Vector3(0f, 4f, 0f);
        pole.transform.localScale = new Vector3(0.12f, 4f, 0.12f);
        pole.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.16f, 0.18f, 0.2f));

        GameObject arm = GameObject.CreatePrimitive(PrimitiveType.Cube);
        arm.name = "Lamp Arm";
        arm.transform.SetParent(parent);
        arm.transform.position = position + new Vector3(0.75f, 7.8f, 0f);
        arm.transform.localScale = new Vector3(1.5f, 0.12f, 0.12f);
        arm.GetComponent<Renderer>().sharedMaterial = pole.GetComponent<Renderer>().sharedMaterial;

        GameObject lampObject = new GameObject("Warm Street Light");
        lampObject.transform.SetParent(parent);
        lampObject.transform.position = position + new Vector3(1.35f, 7.65f, 0f);
        Light lamp = lampObject.AddComponent<Light>();
        lamp.type = LightType.Point;
        lamp.color = new Color(1f, 0.72f, 0.42f);
        lamp.intensity = 2.2f;
        lamp.range = 15f;
        lamp.shadows = LightShadows.None;
        lights.Add(lamp);
    }

    private static void AddSurface(Transform parent, string label, Vector3 position, Vector3 scale, Material material)
    {
        GameObject surface = GameObject.CreatePrimitive(PrimitiveType.Cube);
        surface.name = label;
        surface.transform.SetParent(parent);
        surface.transform.position = position;
        surface.transform.localScale = scale;
        surface.GetComponent<Renderer>().sharedMaterial = material;
    }

    private static void AddMarking(Transform parent, string label, Vector3 position, Vector3 scale, Material material)
    {
        GameObject marking = GameObject.CreatePrimitive(PrimitiveType.Cube);
        marking.name = label;
        marking.transform.SetParent(parent);
        marking.transform.position = position;
        marking.transform.localScale = scale;
        marking.GetComponent<Renderer>().sharedMaterial = material;
        Collider collider = marking.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
    }

    private static void AddRoad(Transform parent,string label,Vector3 position,Vector3 scale)
    {
        GameObject road=GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name=label; road.transform.SetParent(parent); road.transform.position=position; road.transform.localScale=scale;
        road.GetComponent<Renderer>().sharedMaterial=MakeMaterial(new Color(0.10f,0.11f,0.13f));
    }

    private static Material MakeMaterial(Color color)
    {
        Shader shader=Shader.Find("Universal Render Pipeline/Lit");
        if(shader==null) shader=Shader.Find("Standard");
        Material material=new Material(shader);
        material.color=color;
        return material;
    }
}
#endif