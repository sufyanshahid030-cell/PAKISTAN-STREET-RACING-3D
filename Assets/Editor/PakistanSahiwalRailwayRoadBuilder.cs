#if UNITY_EDITOR
using PakistanStreetRacing;
using UnityEditor;
using UnityEngine;

/// <summary>Procedural Sahiwal Railway Road market strip and railway crossing greybox.</summary>
public static class PakistanSahiwalRailwayRoadBuilder
{
    private const string RootName = "Sahiwal Railway Road Market and Crossing";
    private static readonly Color Asphalt = new Color(0.105f, 0.115f, 0.125f);
    private static readonly Color Footpath = new Color(0.43f, 0.42f, 0.38f);
    private static readonly Color ShopA = new Color(0.63f, 0.48f, 0.32f);
    private static readonly Color ShopB = new Color(0.35f, 0.48f, 0.53f);
    private static readonly Color SignGreen = new Color(0.035f, 0.22f, 0.15f);

    public static void BuildCity(PakistanCityDefinition city)
    {
        if (city == null || city.id != "sahiwal") return;
        GameObject old = GameObject.Find(RootName);
        if (old != null) Object.DestroyImmediate(old);
        GameObject root = new GameObject(RootName);
        float roadZ = -city.worldSize * 0.105f;
        float roadLength = Mathf.Min(250f, city.worldSize * 0.34f);
        float roadWidth = 12f;
        CreatePart(root.transform, "Railway Road Asphalt", new Vector3(0f, -0.49f, roadZ),
            new Vector3(roadLength, 0.12f, roadWidth), Asphalt, true);
        for (int side = -1; side <= 1; side += 2)
        {
            float z = roadZ + side * (roadWidth * 0.5f + 2.2f);
            CreatePart(root.transform, "Railway Road Footpath " + side, new Vector3(0f, -0.35f, z),
                new Vector3(roadLength, 0.22f, 3.8f), Footpath, true);
            CreatePart(root.transform, "Railway Road Kerb " + side, new Vector3(0f, -0.20f, z - side * 1.85f),
                new Vector3(roadLength, 0.28f, 0.22f), new Color(0.72f, 0.70f, 0.64f), false);
        }
        CreateLaneMarkings(root.transform, roadLength, roadZ, roadWidth);
        CreateRailCrossing(root.transform, roadZ, roadWidth);
        CreateRoadSign(root.transform, "RAILWAY ROAD - SAHIWAL", new Vector3(0f, 5.1f, roadZ - 11f));
        BuildStorefronts(root.transform, roadZ, roadLength, roadWidth);
        BuildStreetFurniture(root.transform, roadZ, roadLength, roadWidth);
        Debug.Log("Built Sahiwal Railway Road market strip: 6 interactive storefronts and one railway crossing greybox.", root);
        EditorUtility.SetDirty(root);
    }

    private static void BuildStorefronts(Transform parent, float roadZ, float roadLength, float roadWidth)
    {
        string[] names = { "Auto Parts Centre", "Tyre and Puncture Shop", "Car Accessories", "General Store", "Tea Hotel", "Workshop" };
        RoadsideShopCategory[] categories = { RoadsideShopCategory.SpareParts, RoadsideShopCategory.TyreAndPuncture, RoadsideShopCategory.GeneralStore, RoadsideShopCategory.GeneralStore, RoadsideShopCategory.FoodAndHotel, RoadsideShopCategory.Workshop };
        for (int i = 0; i < names.Length; i++)
        {
            int row = i / 3;
            int col = i % 3;
            float x = (col - 1) * Mathf.Min(roadLength * 0.27f, 31f);
            float side = row == 0 ? -1f : 1f;
            Vector3 centre = new Vector3(x, 0f, roadZ + side * 23f);
            GameObject shop = new GameObject("Railway Road - " + names[i]);
            shop.transform.SetParent(parent, false);
            shop.transform.position = centre + Vector3.up * 3.4f;
            CreatePart(shop.transform, "Storefront Shell", Vector3.zero, new Vector3(15f, 6.8f, 10f), i % 2 == 0 ? ShopA : ShopB, false);
            CreatePart(shop.transform, "Front Shutter", new Vector3(0f, -1.65f, -5.05f), new Vector3(5.4f, 3.5f, 0.12f), new Color(0.16f, 0.18f, 0.19f), false);
            CreatePart(shop.transform, "Display Window Left", new Vector3(-4.5f, -0.65f, -5.08f), new Vector3(3.2f, 2.1f, 0.08f), new Color(0.15f, 0.28f, 0.32f), false);
            CreatePart(shop.transform, "Display Window Right", new Vector3(4.5f, -0.65f, -5.08f), new Vector3(3.2f, 2.1f, 0.08f), new Color(0.15f, 0.28f, 0.32f), false);
            CreatePart(shop.transform, "Shop Sign Board", new Vector3(0f, 2.75f, -5.16f), new Vector3(14.2f, 1.15f, 0.18f), SignGreen, false);
            TextMesh label = new GameObject("Shop Sign Text").AddComponent<TextMesh>();
            label.transform.SetParent(shop.transform, false);
            label.transform.localPosition = new Vector3(0f, 2.72f, -5.28f);
            label.text = names[i].ToUpperInvariant();
            label.fontSize = 36;
            label.characterSize = 0.075f;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.color = Color.white;
            BoxCollider trigger = shop.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, -1.0f, 0f);
            trigger.size = new Vector3(17f, 4.5f, 12f);
            RoadsideShop business = shop.AddComponent<RoadsideShop>();
            business.Configure("Sahiwal Railway Road - " + names[i], categories[i], new[]
            {
                new RoadsideShopProduct { itemId = "water_bottle", displayName = "Water Bottle", price = 80, stock = 40 },
                new RoadsideShopProduct { itemId = "snack_pack", displayName = "Snack Pack", price = 120, stock = 35 },
                new RoadsideShopProduct { itemId = "basic_toolkit", displayName = "Basic Toolkit", price = 650, stock = 12 },
                new RoadsideShopProduct { itemId = "first_aid_kit", displayName = "First Aid Kit", price = 450, stock = 10 }
            });
            if (categories[i] == RoadsideShopCategory.Workshop || categories[i] == RoadsideShopCategory.TyreAndPuncture)
            {
                VehicleWorkshopService service = shop.AddComponent<VehicleWorkshopService>();
                service.Configure("Railway Road " + names[i] + " Service", true);
            }
        }
    }

    private static void CreateLaneMarkings(Transform parent, float length, float z, float width)
    {
        for (float x = -length * 0.5f + 8f; x < length * 0.5f; x += 14f)
            CreatePart(parent, "Railway Road Centre Dash", new Vector3(x, -0.414f, z), new Vector3(5f, 0.025f, 0.16f), new Color(0.91f, 0.79f, 0.43f), false);
        for (int side = -1; side <= 1; side += 2)
            CreatePart(parent, "Railway Road Edge Line", new Vector3(0f, -0.405f, z + side * (width * 0.43f)), new Vector3(length * 0.98f, 0.025f, 0.13f), new Color(0.88f, 0.86f, 0.78f), false);
    }

    private static void CreateRailCrossing(Transform parent, float roadZ, float roadWidth)
    {
        float x = 62f;
        for (int rail = -1; rail <= 1; rail += 2)
            CreatePart(parent, "Railway Track Rail", new Vector3(x + rail * 1.15f, -0.27f, roadZ), new Vector3(0.18f, 0.22f, 72f), new Color(0.31f, 0.33f, 0.34f), true);
        for (int sleeper = -34; sleeper <= 34; sleeper += 4)
            CreatePart(parent, "Railway Track Sleeper", new Vector3(x, -0.39f, roadZ + sleeper), new Vector3(3.4f, 0.16f, 0.55f), new Color(0.27f, 0.20f, 0.14f), false);
        CreatePart(parent, "Railway Crossing Road Deck", new Vector3(x, -0.36f, roadZ), new Vector3(8f, 0.12f, roadWidth + 2f), new Color(0.39f, 0.37f, 0.33f), false);
        CreateRoadSign(parent, "RAILWAY CROSSING - LOOK BOTH WAYS", new Vector3(x + 8f, 3.2f, roadZ - 11f));
    }

    private static void BuildStreetFurniture(Transform parent, float roadZ, float length, float width)
    {
        for (int i = 0; i < 5; i++)
        {
            float x = Mathf.Lerp(-length * 0.44f, length * 0.44f, i / 4f);
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 p = new Vector3(x, 0f, roadZ + side * (width * 0.5f + 4.8f));
                CreatePart(parent, "Railway Road Lamp Pole", p + Vector3.up * 3f, new Vector3(0.16f, 6f, 0.16f), new Color(0.16f, 0.18f, 0.19f), false);
                CreatePart(parent, "Railway Road Lamp Head", p + Vector3.up * 6.1f, new Vector3(0.9f, 0.18f, 0.42f), new Color(0.88f, 0.73f, 0.42f), false);
            }
        }
    }

    private static void CreateRoadSign(Transform parent, string text, Vector3 position)
    {
        GameObject sign = new GameObject("Road Sign - " + text);
        sign.transform.SetParent(parent, false);
        sign.transform.position = position;
        CreatePart(sign.transform, "Sign Post", new Vector3(0f, 1.3f, 0f), new Vector3(0.18f, 2.6f, 0.18f), new Color(0.2f, 0.21f, 0.22f), false);
        CreatePart(sign.transform, "Sign Board", new Vector3(0f, 2.6f, 0f), new Vector3(9f, 1.1f, 0.16f), SignGreen, false);
        TextMesh label = new GameObject("Sign Text").AddComponent<TextMesh>();
        label.transform.SetParent(sign.transform, false);
        label.transform.localPosition = new Vector3(0f, 2.6f, -0.1f);
        label.text = text;
        label.fontSize = 32;
        label.characterSize = 0.065f;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.color = Color.white;
    }

    private static GameObject CreatePart(Transform parent, string name, Vector3 position, Vector3 scale, Color color, bool collider)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null) { Material material = new Material(shader); material.color = color; renderer.sharedMaterial = material; }
        }
        if (!collider)
        {
            Collider shape = part.GetComponent<Collider>();
            if (shape != null) Object.DestroyImmediate(shape);
        }
        return part;
    }
}
#endif