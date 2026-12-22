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

    [MenuItem("PSR/Worlds/Generate All 9 Pakistan Cities")]
    public static void GenerateAllCities()
    {
        EnsureFolder("Assets/Scenes/Cities");
        for (int i = 0; i < PakistanCityCatalog.Cities.Length; i++)
            GenerateCity(i);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Generated " + PakistanCityCatalog.Cities.Length + " separate Pakistan city greybox scenes. Add selected scenes to Build Settings after art review.");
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

    private static void GenerateCity(int cityIndex)
    {
        PakistanCityDefinition city = PakistanCityCatalog.Get(cityIndex);
        EnsureFolder("Assets/Scenes");
        EnsureFolder("Assets/Scenes/Cities");
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = city.displayName + " Street Racing";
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

        CreateRoad("Primary North South Arterial", new Vector3(0f, -0.52f, 0f), new Vector3(city.roadWidth * 1.45f, 0.12f, city.worldSize), new Color(0.12f, 0.13f, 0.15f));
        CreateRoad("Primary East West Arterial", new Vector3(0f, -0.50f, 0f), new Vector3(city.worldSize, 0.12f, city.roadWidth * 1.45f), new Color(0.12f, 0.13f, 0.15f));
        for (int lane = -2; lane <= 2; lane++)
        {
            float offset = lane * city.worldSize * 0.115f;
            CreateRoad("North South District Road " + lane, new Vector3(offset, -0.54f, 0f),
                new Vector3(city.roadWidth * 0.72f, 0.1f, city.worldSize), new Color(0.16f, 0.17f, 0.18f));
            CreateRoad("East West District Road " + lane, new Vector3(0f, -0.53f, offset),
                new Vector3(city.worldSize, 0.1f, city.roadWidth * 0.72f), new Color(0.16f, 0.17f, 0.18f));
        }

        int districtCount = city.districts == null ? 0 : city.districts.Length;
        for (int d = 0; d < districtCount; d++)
        {
            int col = d % 3;
            int row = d / 3;
            float cell = city.worldSize / 3f;
            Vector3 centre = new Vector3((col - 1) * cell, 0f, (1 - row) * cell);
            BuildDistrict(city, d, centre, cell * 0.72f);
        }
        BuildLandmarks(city, half);
        CreateCityLabel(city);
        string path = "Assets/Scenes/Cities/" + city.displayName.Replace(" ", "") + "StreetRacing.unity";
        EditorSceneManager.SaveScene(scene, path);
        Debug.Log("Saved " + city.displayName + " city scene: " + path);
    }

    private static void BuildDistrict(PakistanCityDefinition city, int index, Vector3 centre, float cellSize)
    {
        string district = city.districts[index];
        int buildings = city.id == "samundri" || city.id == "sahiwal" ? 5 : 8;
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
        }
    }

    private static void CreateCityLabel(PakistanCityDefinition city)
    {
        GameObject label = new GameObject("CITY ID - " + city.id.ToUpperInvariant());
        label.transform.position = new Vector3(0f, 1f, 0f);
        label.AddComponent<CitySceneIdentity>().Configure(city.id, city.displayName);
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
        Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        if (material.shader == null) material.shader = Shader.Find("Standard");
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

public sealed class CitySceneIdentity : MonoBehaviour
{
    [SerializeField] private string cityId;
    [SerializeField] private string cityName;
    public string CityId => cityId;
    public string CityName => cityName;
    public void Configure(string id, string name) { cityId = id; cityName = name; }
}
#endif
