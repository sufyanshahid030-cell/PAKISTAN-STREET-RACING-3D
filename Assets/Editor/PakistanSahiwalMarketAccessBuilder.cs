#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>Connects the Sahiwal Railway Road market to the city arterial with local access streets.</summary>
public static class PakistanSahiwalMarketAccessBuilder
{
    private const string RootName = "Sahiwal Railway Road Market Access Network";
    private static readonly Color Asphalt = new Color(0.105f, 0.115f, 0.125f);
    private static readonly Color Footpath = new Color(0.43f, 0.42f, 0.38f);
    private static readonly Color Marking = new Color(0.91f, 0.85f, 0.66f);

    public static void BuildCity(PakistanStreetRacing.PakistanCityDefinition city)
    {
        if (city == null || city.id != "sahiwal") return;
        GameObject old = GameObject.Find(RootName);
        if (old != null) Object.DestroyImmediate(old);
        GameObject root = new GameObject(RootName);
        float marketZ = -city.worldSize * 0.105f;
        float arterialZ = 0f;
        float connectorLength = Mathf.Abs(marketZ - arterialZ) - 15f;
        float midZ = (marketZ + arterialZ) * 0.5f;
        float[] xPositions = { -72f, 72f };
        for (int i = 0; i < xPositions.Length; i++)
        {
            float x = xPositions[i];
            CreatePart(root.transform, "Railway Market Access Road " + (i + 1),
                new Vector3(x, -0.47f, midZ), new Vector3(8.5f, 0.12f, connectorLength), Asphalt, true);
            for (int side = -1; side <= 1; side += 2)
            {
                CreatePart(root.transform, "Market Access Footpath " + i + " " + side,
                    new Vector3(x + side * 5.5f, -0.34f, midZ), new Vector3(1.8f, 0.18f, connectorLength), Footpath, true);
                CreatePart(root.transform, "Market Access Kerb " + i + " " + side,
                    new Vector3(x + side * 4.55f, -0.19f, midZ), new Vector3(0.18f, 0.28f, connectorLength), Marking, false);
            }
            BuildCrossing(root.transform, x, arterialZ, "Arterial " + i);
            BuildCrossing(root.transform, x, marketZ, "Railway Road " + i);
            BuildDirectionSign(root.transform, x + 7f, midZ, i == 0 ? "RAILWAY ROAD / MARKET" : "CITY ARTERIAL / MARKET");
        }
        BuildParkingBays(root.transform, marketZ);
        Debug.Log("Built two Sahiwal Railway Road access streets, four marked crossings and market parking bays; layout is illustrative greybox.", root);
        EditorUtility.SetDirty(root);
    }

    private static void BuildCrossing(Transform parent, float x, float z, string label)
    {
        for (int stripe = -3; stripe <= 3; stripe++)
            CreatePart(parent, label + " Zebra Crossing Stripe " + stripe,
                new Vector3(x + stripe * 1.05f, -0.395f, z), new Vector3(0.58f, 0.025f, 5.2f), Color.white, false);
        CreatePart(parent, label + " Stop Line", new Vector3(x, -0.385f, z + 4.1f),
            new Vector3(8.2f, 0.025f, 0.18f), Marking, false);
    }

    private static void BuildParkingBays(Transform parent, float marketZ)
    {
        for (int side = -1; side <= 1; side += 2)
        for (int bay = 0; bay < 4; bay++)
        {
            float x = side * (18f + bay * 8f);
            CreatePart(parent, "Railway Road Parking Bay " + side + " " + bay,
                new Vector3(x, -0.39f, marketZ + side * 9.5f), new Vector3(6.5f, 0.025f, 3.2f),
                new Color(0.78f, 0.76f, 0.68f), false);
        }
    }

    private static void BuildDirectionSign(Transform parent, float x, float z, string text)
    {
        GameObject sign = new GameObject("Market Access Direction Sign - " + text);
        sign.transform.SetParent(parent, false);
        sign.transform.localPosition = new Vector3(x, 0f, z);
        CreatePart(sign.transform, "Sign Post", new Vector3(0f, 1.25f, 0f),
            new Vector3(0.16f, 2.5f, 0.16f), new Color(0.2f, 0.22f, 0.22f), false);
        GameObject board = CreatePart(sign.transform, "Sign Board", new Vector3(0f, 2.45f, 0f),
            new Vector3(5.8f, 0.9f, 0.16f), new Color(0.035f, 0.22f, 0.15f), false);
        TextMesh label = new GameObject("Sign Text").AddComponent<TextMesh>();
        label.transform.SetParent(board.transform, false);
        label.transform.localPosition = new Vector3(0f, 0f, -0.58f);
        label.text = text;
        label.fontSize = 30; label.characterSize = 0.065f;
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