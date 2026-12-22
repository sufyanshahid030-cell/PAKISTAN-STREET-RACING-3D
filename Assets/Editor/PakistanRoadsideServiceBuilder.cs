#if UNITY_EDITOR
using PakistanStreetRacing;
using UnityEngine;

/// <summary>Creates shared roadside service locations in every generated Pakistan city greybox.</summary>
public static class PakistanRoadsideServiceBuilder
{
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
        BuildPetrolStations(city);
        BuildPoliceCheckpoint(city);
        BuildTollPlaza(city);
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
            BoxCollider shopRange = shop.AddComponent<BoxCollider>();
            shopRange.isTrigger = true;
            shopRange.size = new Vector3(24f, 5f, 22f);
            RoadsideShop business = shop.AddComponent<RoadsideShop>();
            business.Configure(city.districts[i] + " " + Categories[i], Categories[i], new[]
            {
                new RoadsideShopProduct { itemId = "water_bottle", displayName = "Water Bottle", price = 80, stock = 40 },
                new RoadsideShopProduct { itemId = "snack_pack", displayName = "Snack Pack", price = 120, stock = 35 },
                new RoadsideShopProduct { itemId = "basic_toolkit", displayName = "Basic Toolkit", price = 650, stock = 12 }
            });
            CreateLabel("Shop Sign", position + Vector3.up * 5.2f, Categories[i].ToString().ToUpperInvariant());
        }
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
            }
            CreateLabel("Fuel Station Sign", position + Vector3.up * 7f, city.displayName.ToUpperInvariant());
        }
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
        checkpoint.AddComponent<TrafficPoliceCheckpoint>();

        GameObject booth = GameObject.CreatePrimitive(PrimitiveType.Cube);
        booth.name = "Traffic Police Booth";
        booth.transform.position = position + new Vector3(city.roadWidth * 1.15f, 2f, 0f);
        booth.transform.localScale = new Vector3(5f, 4f, 5f);
        SetColor(booth, new Color(0.18f, 0.31f, 0.39f));
        CreateLabel("Traffic Police Sign", position + Vector3.up * 6f, "DOCUMENT CHECK");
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
        Material material = new Material(shader);
        material.color = color;
        renderer.sharedMaterial = material;
    }
}
#endif
