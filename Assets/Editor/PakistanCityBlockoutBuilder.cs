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
        ground.transform.localScale = new Vector3(260f, 1f, 260f);
        ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.24f,0.27f,0.23f));

        GameObject roads = new GameObject("Road Network");
        roads.transform.SetParent(root.transform);
        AddRoad(roads.transform,"Main Boulevard",new Vector3(0f,0f,0f),new Vector3(22f,0.2f,240f));
        AddRoad(roads.transform,"Cross Avenue",new Vector3(0f,0.02f,0f),new Vector3(240f,0.2f,18f));
        AddRoad(roads.transform,"North Link",new Vector3(-72f,0.02f,0f),new Vector3(12f,0.2f,240f));
        AddRoad(roads.transform,"South Link",new Vector3(72f,0.02f,0f),new Vector3(12f,0.2f,240f));
        GameObject districts = new GameObject("District Building Blocks");
        districts.transform.SetParent(root.transform);
        Color[] palette = { new Color(0.62f,0.48f,0.34f), new Color(0.72f,0.68f,0.56f), new Color(0.42f,0.48f,0.52f), new Color(0.68f,0.56f,0.42f) };
        for (int x = -4; x <= 4; x++)
        for (int z = -4; z <= 4; z++)
        {
            if (Mathf.Abs(x) <= 1 || Mathf.Abs(z) <= 1) continue;
            float height = 5f + ((x * 13 + z * 7 + 100) % 4) * 3f;
            GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
            building.name = "Block Building " + x + "_" + z;
            building.transform.SetParent(districts.transform);
            building.transform.position = new Vector3(x * 25f, height * 0.5f, z * 25f);
            building.transform.localScale = new Vector3(17f, height, 17f);
            building.GetComponent<Renderer>().sharedMaterial = MakeMaterial(palette[(x - z + 40) % palette.Length]);
        }

        GameObject landmark = GameObject.CreatePrimitive(PrimitiveType.Cube);
        landmark.name = "Civic Landmark Placeholder";
        landmark.transform.SetParent(root.transform);
        landmark.transform.position = new Vector3(0f, 5f, 75f);
        landmark.transform.localScale = new Vector3(20f, 10f, 20f);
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

        GameObject trafficTemplate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        trafficTemplate.name = "Traffic Vehicle Template";
        trafficTemplate.transform.position = new Vector3(0f, -20f, 0f);
        trafficTemplate.transform.localScale = new Vector3(1.8f, 0.8f, 3.5f);
        trafficTemplate.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.12f,0.32f,0.62f));
        Rigidbody trafficBody = trafficTemplate.AddComponent<Rigidbody>();
        trafficBody.mass = 1100f;
        trafficTemplate.AddComponent<ArcadeVehicleController>();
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