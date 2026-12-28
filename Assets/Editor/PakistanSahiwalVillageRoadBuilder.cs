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
        Vector3 end = start + new Vector3(150f, 0f, 36f);
        Vector3 direction = (end - start).normalized;
        float roadLength = Vector3.Distance(start, end);
        float roadYaw = -Mathf.Atan2(direction.z, direction.x) * Mathf.Rad2Deg;
        Vector3 mid = (start + end) * 0.5f;
        GameObject carriageway = CreatePart(root.transform, "89/6.R Feeder Road", mid + Vector3.down * 0.48f,
            new Vector3(roadLength, 0.12f, 8f), Road, true);
        carriageway.transform.rotation = Quaternion.Euler(0f, roadYaw, 0f);
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject shoulder = CreatePart(root.transform, "Village Road Gravel Shoulder " + side,
                mid + Vector3.down * 0.405f + Vector3.Cross(direction, Vector3.up) * (side * 5.2f),
                new Vector3(roadLength, 0.06f, 1.8f), Earth, false);
            shoulder.transform.rotation = carriageway.transform.rotation;
        }
        for (int i = 0; i < 15; i++)
        {
            float t = (i + 0.5f) / 15f;
            Vector3 p = Vector3.Lerp(start, end, t) + Vector3.down * 0.405f;
            GameObject marker = CreatePart(root.transform, "Village Road Centre Marker " + i, p,
                new Vector3(4f, 0.025f, 0.13f), new Color(0.88f, 0.80f, 0.54f), false);
            marker.transform.rotation = carriageway.transform.rotation;
        }
        BuildSpeedTable(root.transform, Vector3.Lerp(start, end, 0.76f), carriageway.transform.rotation);
        BuildRoadsideLights(root.transform, start, end, direction);
        BuildVillageBusStop(root.transform, Vector3.Lerp(start, end, 0.88f), direction);
        BuildVillageSign(root.transform, "89/6.R", end + new Vector3(-12f, 0f, -10f));
        BuildFarmPlots(root.transform, start, end);
        BuildIrrigationDrain(root.transform, start, end, direction, roadLength);
        BuildVillageFrontage(root.transform, end);
        Debug.Log("Built illustrative Sahiwal 89/6.R feeder-road with aligned carriageway, shoulders, safety furniture, bus stop and farm edge; exact surveyed alignment is not supplied.", root);
        EditorUtility.SetDirty(root);
    }

    private static void BuildSpeedTable(Transform parent, Vector3 centre, Quaternion rotation)
    {
        GameObject hump = CreatePart(parent, "89/6.R Village Speed Table - visual prototype",
            centre + Vector3.down * 0.32f, new Vector3(5.5f, 0.18f, 7.7f),
            new Color(0.72f, 0.58f, 0.25f), false);
        hump.transform.rotation = rotation;
        for (int i = -2; i <= 2; i++)
        {
            Vector3 p = centre + rotation * new Vector3(i * 1.05f, -0.21f, 0f);
            GameObject stripe = CreatePart(parent, "Speed Table Reflective Stripe " + i, p,
                new Vector3(0.42f, 0.025f, 7.2f), Color.white, false);
            stripe.transform.rotation = rotation;
        }
    }

    private static void BuildRoadsideLights(Transform parent, Vector3 start, Vector3 end, Vector3 direction)
    {
        Vector3 side = Vector3.Cross(direction, Vector3.up);
        for (int i = 0; i < 4; i++)
        {
            Vector3 basePoint = Vector3.Lerp(start, end, 0.12f + i * 0.24f) + side * 7.2f;
            CreatePart(parent, "89/6.R Solar Streetlight Pole " + (i + 1), basePoint + Vector3.up * 3f,
                new Vector3(0.16f, 6f, 0.16f), new Color(0.22f, 0.24f, 0.25f), false);
            CreatePart(parent, "89/6.R Solar Streetlight Panel " + (i + 1), basePoint + Vector3.up * 6.1f,
                new Vector3(1.2f, 0.08f, 0.65f), new Color(0.10f, 0.20f, 0.27f), false);
            CreatePart(parent, "89/6.R Streetlight LED Head " + (i + 1), basePoint + Vector3.up * 5.7f + direction * 0.55f,
                new Vector3(0.7f, 0.16f, 0.35f), new Color(0.88f, 0.84f, 0.62f), false);
        }
    }

    private static void BuildVillageBusStop(Transform parent, Vector3 roadPoint, Vector3 direction)
    {
        Vector3 side = Vector3.Cross(direction, Vector3.up);
        Vector3 centre = roadPoint + side * 10f;
        CreatePart(parent, "89/6.R Bus Stop Shelter Roof", centre + Vector3.up * 2.8f,
            new Vector3(6f, 0.22f, 3.2f), new Color(0.18f, 0.27f, 0.31f), true);
        for (int i = -1; i <= 1; i += 2)
            CreatePart(parent, "89/6.R Bus Stop Support " + i, centre + new Vector3(i * 2.6f, 1.35f, 0f),
                new Vector3(0.16f, 2.7f, 0.16f), new Color(0.28f, 0.29f, 0.28f), true);
        CreatePart(parent, "89/6.R Bus Stop Bench", centre + new Vector3(0f, 0.62f, -0.75f),
            new Vector3(3.8f, 0.18f, 0.55f), Earth, true);
        GameObject board = CreatePart(parent, "89/6.R Bus Stop Name Board", centre + new Vector3(0f, 3.45f, -1.7f),
            new Vector3(4.6f, 0.72f, 0.14f), new Color(0.03f, 0.22f, 0.14f), false);
        TextMesh label = new GameObject("89/6.R Bus Stop Text").AddComponent<TextMesh>();
        label.transform.SetParent(board.transform, false);
        label.transform.localPosition = new Vector3(0f, 0f, -0.58f);
        label.text = "89/6.R  BUS STOP";
        label.fontSize = 32; label.characterSize = 0.06f;
        label.anchor = TextAnchor.MiddleCenter; label.alignment = TextAlignment.Center; label.color = Color.white;
    }

    private static void BuildFarmPlots(Transform parent, Vector3 start, Vector3 end)
    {
        Vector3 direction = (end - start).normalized;
        Vector3 side = Vector3.Cross(direction, Vector3.up);
        float length = Vector3.Distance(start, end);
        for (int sign = -1; sign <= 1; sign += 2)
        for (int plot = 0; plot < 4; plot++)
        {
            Vector3 centre = Vector3.Lerp(start, end, 0.16f + plot * 0.22f) + side * (sign * 31f);
            CreatePart(parent, "89/6.R Agricultural Field " + sign + " " + plot, centre + Vector3.down * 0.88f,
                new Vector3(35f, 0.18f, 23f), Field, false);
            for (int row = 0; row < 5; row++)
            {
                GameObject furrow = CreatePart(parent, "Crop Furrow " + sign + " " + plot + " " + row,
                    centre + side * (-14f + row * 7f) + Vector3.down * 0.77f,
                    new Vector3(0.16f, 0.08f, 20f), Earth, false);
                furrow.transform.rotation = Quaternion.Euler(0f, roadYawFrom(direction), 0f);
            }
        }
    }

    private static float roadYawFrom(Vector3 direction) { return -Mathf.Atan2(direction.z, direction.x) * Mathf.Rad2Deg; }

    private static void BuildIrrigationDrain(Transform parent, Vector3 start, Vector3 end, Vector3 direction, float length)
    {
        Vector3 side = Vector3.Cross(direction, Vector3.up);
        Vector3 centre = (start + end) * 0.5f + side * 62f + Vector3.down * 0.78f;
        GameObject drain = CreatePart(parent, "Village Irrigation Drain", centre, new Vector3(length + 12f, 0.25f, 2.2f),
            new Color(0.13f, 0.28f, 0.31f), false);
        drain.transform.rotation = Quaternion.Euler(0f, roadYawFrom(direction), 0f);
        for (int bank = -1; bank <= 1; bank += 2)
        {
            GameObject edge = CreatePart(parent, "Irrigation Drain Earth Bank " + bank, centre + side * (bank * 1.4f) + Vector3.up * 0.15f,
                new Vector3(length + 12f, 0.35f, 0.45f), Earth, false);
            edge.transform.rotation = drain.transform.rotation;
        }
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
        sign.transform.SetParent(parent, false); sign.transform.position = position;
        CreatePart(sign.transform, "Sign Post", new Vector3(0f, 1.4f, 0f), new Vector3(0.18f, 2.8f, 0.18f), new Color(0.2f, 0.21f, 0.22f), false);
        GameObject board = CreatePart(sign.transform, "Sign Board", new Vector3(0f, 2.7f, 0f), new Vector3(7f, 1.2f, 0.18f), new Color(0.03f, 0.22f, 0.14f), false);
        TextMesh label = new GameObject("Village Sign Text").AddComponent<TextMesh>();
        label.transform.SetParent(sign.transform, false); label.transform.localPosition = new Vector3(0f, 2.7f, -0.11f);
        label.text = village + "  ->"; label.fontSize = 40; label.characterSize = 0.09f;
        label.anchor = TextAnchor.MiddleCenter; label.alignment = TextAlignment.Center; label.color = Color.white;
    }

    private static GameObject CreatePart(Transform parent, string name, Vector3 position, Vector3 scale, Color color, bool collider)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name; part.transform.SetParent(parent, false);
        part.transform.localPosition = position; part.transform.localScale = scale;
        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null) { Material material = new Material(shader); material.color = color; renderer.sharedMaterial = material; }
        }
        if (!collider) { Collider shape = part.GetComponent<Collider>(); if (shape != null) Object.DestroyImmediate(shape); }
        return part;
    }
}
#endif