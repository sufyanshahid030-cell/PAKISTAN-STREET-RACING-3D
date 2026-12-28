#if UNITY_EDITOR
using PakistanStreetRacing;
using UnityEditor;
using UnityEngine;

/// <summary>Illustrative Sahiwal village feeder-road and agricultural edge greybox.</summary>
public static class PakistanSahiwalVillageRoadBuilder
{
    private const string RootName = "Sahiwal 89-6R Village Feeder Road";
    private static readonly Color Road = new Color(0.16f, 0.17f, 0.17f);
    private static readonly Color Field = new Color(0.31f, 0.39f, 0.20f);
    private static readonly Color Earth = new Color(0.43f, 0.34f, 0.23f);

    public static void BuildCity(PakistanCityDefinition city)
    {
        if (city == null || city.id != "sahiwal") return;
        GameObject old = GameObject.Find(RootName);
        if (old != null) Object.DestroyImmediate(old);
        GameObject root = new GameObject(RootName);
        Vector3 start = new Vector3(city.worldSize * 0.28f, 0f, city.worldSize * 0.27f);
        Vector3 end = start + new Vector3(170f, 0f, 36f);
        Vector3 mid = (start + end) * 0.5f;
        CreatePart(root.transform, "89/6.R Feeder Road", mid + Vector3.down * 0.48f,
            new Vector3(185f, 0.12f, 8f), Road, true);
        for (int i = 0; i < 15; i++)
        {
            float x = start.x + 10f + i * 11f;
            CreatePart(root.transform, "Village Road Centre Marker " + i, new Vector3(x, -0.405f, start.z + (x - start.x) * 0.212f),
                new Vector3(4f, 0.025f, 0.13f), new Color(0.88f, 0.80f, 0.54f), false);
        }
        BuildVillageSign(root.transform, "89/6.R", end + new Vector3(-12f, 0f, -10f));
        BuildFarmPlots(root.transform, start, end);
        BuildIrrigationDrain(root.transform, start, end);
        BuildVillageFrontage(root.transform, end);
        Debug.Log("Built illustrative Sahiwal 89/6.R feeder-road and farm-edge greybox; exact surveyed alignment is not supplied.", root);
        EditorUtility.SetDirty(root);
    }

    private static void BuildFarmPlots(Transform parent, Vector3 start, Vector3 end)
    {
        for (int side = -1; side <= 1; side += 2)
        for (int plot = 0; plot < 4; plot++)
        {
            float x = Mathf.Lerp(start.x + 24f, end.x - 28f, plot / 3f);
            float z = start.z + (x - start.x) * 0.212f + side * 31f;
            CreatePart(parent, "89/6.R Agricultural Field " + side + " " + plot, new Vector3(x, -0.88f, z),
                new Vector3(35f, 0.18f, 23f), Field, false);
            for (int row = 0; row < 5; row++)
                CreatePart(parent, "Crop Furrow " + side + " " + plot + " " + row,
                    new Vector3(x - 14f + row * 7f, -0.77f, z), new Vector3(0.16f, 0.08f, 20f), Earth, false);
        }
    }

    private static void BuildIrrigationDrain(Transform parent, Vector3 start, Vector3 end)
    {
        Vector3 centre = (start + end) * 0.5f + new Vector3(0f, -0.78f, 62f);
        CreatePart(parent, "Village Irrigation Drain", centre, new Vector3(190f, 0.25f, 2.2f),
            new Color(0.13f, 0.28f, 0.31f), false);
        for (int bank = -1; bank <= 1; bank += 2)
            CreatePart(parent, "Irrigation Drain Earth Bank " + bank, centre + new Vector3(0f, 0.15f, bank * 1.4f),
                new Vector3(190f, 0.35f, 0.45f), Earth, false);
    }

    private static void BuildVillageFrontage(Transform parent, Vector3 end)
    {
        for (int i = 0; i < 4; i++)
        {
            Vector3 p = end + new Vector3(18f + i * 9f, 0f, (i % 2 == 0 ? -1f : 1f) * 15f);
            CreatePart(parent, "89/6.R Village House " + (i + 1), p + Vector3.up * 2f,
                new Vector3(8f, 4f, 7f), i % 2 == 0 ? new Color(0.65f, 0.55f, 0.40f) : new Color(0.55f, 0.57f, 0.51f), true);
            CreatePart(parent, "Village Courtyard " + (i + 1), p + new Vector3(0f, -0.38f, -5f),
                new Vector3(10f, 0.12f, 3f), Earth, false);
        }
    }

    private static void BuildVillageSign(Transform parent, string village, Vector3 position)
    {
        GameObject sign = new GameObject("Village Direction Sign - " + village);
        sign.transform.SetParent(parent, false);
        sign.transform.position = position;
        CreatePart(sign.transform, "Sign Post", new Vector3(0f, 1.4f, 0f), new Vector3(0.18f, 2.8f, 0.18f), new Color(0.2f, 0.21f, 0.22f), false);
        CreatePart(sign.transform, "Sign Board", new Vector3(0f, 2.7f, 0f), new Vector3(7f, 1.2f, 0.18f), new Color(0.03f, 0.22f, 0.14f), false);
        TextMesh label = new GameObject("Village Sign Text").AddComponent<TextMesh>();
        label.transform.SetParent(sign.transform, false);
        label.transform.localPosition = new Vector3(0f, 2.7f, -0.11f);
        label.text = village + "  ->";
        label.fontSize = 40;
        label.characterSize = 0.09f;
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