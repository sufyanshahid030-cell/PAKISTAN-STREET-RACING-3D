#if UNITY_EDITOR
using PakistanStreetRacing;
using UnityEditor;
using UnityEngine;

/// <summary>Builds three separate showrooms in every city; each has three unique catalog display cars.</summary>
public static class PakistanCarShowroomBuilder
{
    private const int ShowroomsPerCity = 3;
    private const int CarsPerShowroom = 3;

    public static void BuildCity(PakistanCityDefinition city)
    {
        if (city == null) return;
        int cityIndex = CityIndex(city.id);
        for (int showroomIndex = 0; showroomIndex < ShowroomsPerCity; showroomIndex++)
            BuildShowroom(city, cityIndex, showroomIndex);
    }

    private static void BuildShowroom(PakistanCityDefinition city, int cityIndex, int showroomIndex)
    {
        float side = showroomIndex == 1 ? -1f : 1f;
        Vector3 position = new Vector3(side * city.worldSize * 0.34f, 0f, (showroomIndex - 1) * city.worldSize * 0.23f);
        GameObject root = new GameObject(city.displayName + " Car Showroom " + (showroomIndex + 1));
        root.transform.position = position;
        BoxCollider range = root.AddComponent<BoxCollider>();
        range.isTrigger = true;
        range.size = new Vector3(34f, 5f, 28f);
        CarShowroom showroom = root.AddComponent<CarShowroom>();
        string make = ShowroomMakeForIndex(showroomIndex);
        int firstIndex = cityIndex * CarsPerShowroom;
        showroom.ConfigureByMake(city.displayName + " " + make + " Showroom " + (showroomIndex + 1), make, firstIndex);

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Showroom Glass Display Floor"; floor.transform.SetParent(root.transform, false);
        floor.transform.localPosition = new Vector3(0f, -0.12f, 0f); floor.transform.localScale = new Vector3(30f, 0.24f, 23f);
        SetColor(floor, new Color(0.17f, 0.20f, 0.23f));
        GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roof.name = "Showroom Roof"; roof.transform.SetParent(root.transform, false);
        roof.transform.localPosition = new Vector3(0f, 4.8f, 0f); roof.transform.localScale = new Vector3(30f, 0.35f, 23f);
        SetColor(roof, new Color(0.10f, 0.20f, 0.29f));

        // Enclose the display hall while keeping a wide, unobstructed central entrance.
        CreatePanel(root.transform, "Left Showroom Wall", new Vector3(-14.7f, 2.35f, 0f), new Vector3(0.6f, 4.7f, 22.5f), new Color(0.12f, 0.17f, 0.21f));
        CreatePanel(root.transform, "Right Showroom Wall", new Vector3(14.7f, 2.35f, 0f), new Vector3(0.6f, 4.7f, 22.5f), new Color(0.12f, 0.17f, 0.21f));
        CreatePanel(root.transform, "Rear Showroom Wall", new Vector3(0f, 2.35f, 11.1f), new Vector3(29.5f, 4.7f, 0.55f), new Color(0.12f, 0.17f, 0.21f));
        CreatePanel(root.transform, "Left Front Glass", new Vector3(-10.2f, 2.15f, -11.1f), new Vector3(8.8f, 4.2f, 0.16f), new Color(0.12f, 0.34f, 0.43f, 0.55f));
        CreatePanel(root.transform, "Right Front Glass", new Vector3(10.2f, 2.15f, -11.1f), new Vector3(8.8f, 4.2f, 0.16f), new Color(0.12f, 0.34f, 0.43f, 0.55f));
        for (int pillar = -1; pillar <= 1; pillar += 2)
            CreatePanel(root.transform, "Entrance Frame Pillar " + pillar, new Vector3(pillar * 5.5f, 2.4f, -11.2f), new Vector3(0.42f, 4.8f, 0.48f), new Color(0.68f, 0.72f, 0.75f));
        CreatePanel(root.transform, "Showroom Fascia", new Vector3(0f, 5.45f, -11.3f), new Vector3(30f, 0.85f, 0.7f), new Color(0.025f, 0.07f, 0.11f));

        // Three marked customer display bays sit outside the open entrance.
        for (int bay = 0; bay < CarsPerShowroom; bay++)
        {
            float x = (bay - 1) * 9f;
            CreatePanel(root.transform, "Customer Display Bay " + (bay + 1),
                new Vector3(x, 0.015f, -17.2f), new Vector3(7.4f, 0.035f, 5.2f),
                new Color(0.82f, 0.75f, 0.43f));
        }

        for (int i = 0; i < CarsPerShowroom; i++)
        {
            int vehicleIndex = showroom.VehicleIndices[i];
            VehicleDefinition definition = GarageCatalog.GetVehicle(vehicleIndex);
            GameObject display = new GameObject("NEW CAR - " + definition.displayName);
            display.transform.SetParent(root.transform, false);
            display.transform.localPosition = new Vector3((i - 1) * 9f, 0.65f, 0f);
            display.transform.localRotation = Quaternion.identity;
            ProceduralCarVisual visual = display.AddComponent<ProceduralCarVisual>();
            visual.ApplyDefinition(definition, GarageCatalog.Paints[(vehicleIndex + 3) % GarageCatalog.Paints.Length]);
            TextMesh label = new GameObject("Vehicle Name").AddComponent<TextMesh>();
            label.transform.SetParent(display.transform, false); label.transform.localPosition = new Vector3(0f, 2.3f, 0f);
            label.text = definition.displayName + "\nRs " + definition.unlockCost;
            label.fontSize = 42; label.characterSize = 0.075f; label.anchor = TextAnchor.MiddleCenter; label.alignment = TextAlignment.Center;
            label.color = Color.white;
            CarShowroomDisplayLabel displayLabel = display.AddComponent<CarShowroomDisplayLabel>();
            displayLabel.Configure(showroom, label, i);
        }
        TextMesh sign = new GameObject("SHOWROOM SIGN").AddComponent<TextMesh>();
        sign.transform.SetParent(root.transform, false); sign.transform.localPosition = new Vector3(0f, 6.1f, 0f);
        sign.text = city.displayName.ToUpperInvariant() + " - " + make.ToUpperInvariant() + " MOTORS"; sign.fontSize = 56; sign.characterSize = 0.12f;
        sign.anchor = TextAnchor.MiddleCenter; sign.alignment = TextAlignment.Center; sign.color = Color.white;
        sign.transform.localPosition = new Vector3(0f, 5.45f, -11.72f);
    }

    private static void CreatePanel(Transform parent, string label, Vector3 position, Vector3 scale, Color color)
    {
        GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        panel.name = label;
        panel.transform.SetParent(parent, false);
        panel.transform.localPosition = position;
        panel.transform.localScale = scale;
        Collider collider = panel.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        SetColor(panel, color);
    }

    private static string ShowroomMakeForIndex(int index)
    {
        switch (index)
        {
            case 0: return "Suzuki";
            case 1: return "Toyota";
            default: return "Honda";
        }
    }

    private static int CityIndex(string id)
    {
        for (int i = 0; i < PakistanCityCatalog.Cities.Length; i++)
            if (PakistanCityCatalog.Cities[i].id == id) return i;
        return 0;
    }
    private static void SetColor(GameObject target, Color color)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer == null) return;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader); material.color = color; renderer.sharedMaterial = material;
    }
}
#endif
