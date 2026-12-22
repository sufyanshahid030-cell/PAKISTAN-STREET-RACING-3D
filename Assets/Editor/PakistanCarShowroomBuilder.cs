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
        int firstIndex = cityIndex * 9 + showroomIndex * CarsPerShowroom;
        showroom.Configure(city.displayName + " Showroom " + (showroomIndex + 1), firstIndex);

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Showroom Glass Display Floor"; floor.transform.SetParent(root.transform, false);
        floor.transform.localPosition = new Vector3(0f, -0.12f, 0f); floor.transform.localScale = new Vector3(30f, 0.24f, 23f);
        SetColor(floor, new Color(0.17f, 0.20f, 0.23f));
        GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roof.name = "Showroom Roof"; roof.transform.SetParent(root.transform, false);
        roof.transform.localPosition = new Vector3(0f, 4.8f, 0f); roof.transform.localScale = new Vector3(30f, 0.35f, 23f);
        SetColor(roof, new Color(0.10f, 0.20f, 0.29f));
        for (int i = 0; i < CarsPerShowroom; i++)
        {
            int vehicleIndex = CarShowroom.VehicleIndexForSlot(firstIndex + i);
            VehicleDefinition definition = GarageCatalog.GetVehicle(vehicleIndex);
            GameObject display = new GameObject("NEW CAR - " + definition.displayName);
            display.transform.SetParent(root.transform, false);
            display.transform.localPosition = new Vector3((i - 1) * 9f, 0.65f, 0f);
            ProceduralCarVisual visual = display.AddComponent<ProceduralCarVisual>();
            visual.ApplyDefinition(definition, GarageCatalog.Paints[(vehicleIndex + 3) % GarageCatalog.Paints.Length]);
            TextMesh label = new GameObject("Vehicle Name").AddComponent<TextMesh>();
            label.transform.SetParent(display.transform, false); label.transform.localPosition = new Vector3(0f, 2.3f, 0f);
            label.text = definition.displayName + "\nRs " + definition.unlockCost;
            label.fontSize = 42; label.characterSize = 0.075f; label.anchor = TextAnchor.MiddleCenter; label.alignment = TextAlignment.Center;
            label.color = Color.white;
        }
        TextMesh sign = new GameObject("SHOWROOM SIGN").AddComponent<TextMesh>();
        sign.transform.SetParent(root.transform, false); sign.transform.localPosition = new Vector3(0f, 6.1f, 0f);
        sign.text = city.displayName.ToUpperInvariant() + " - NEW CARS"; sign.fontSize = 56; sign.characterSize = 0.12f;
        sign.anchor = TextAnchor.MiddleCenter; sign.alignment = TextAlignment.Center; sign.color = Color.white;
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
