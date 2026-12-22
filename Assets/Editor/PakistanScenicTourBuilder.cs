#if UNITY_EDITOR
using PakistanStreetRacing;
using UnityEngine;

/// <summary>Builds three clearly marked, parkable scenic tour stops in each city greybox.</summary>
public static class PakistanScenicTourBuilder
{
    public const int ScenicStopsPerCity = 3;

    public static void BuildCity(PakistanCityDefinition city)
    {
        if (string.IsNullOrWhiteSpace(city.id) || city.worldSize <= 0f) return;
        float radius = city.worldSize * 0.31f;
        for (int i = 0; i < ScenicStopsPerCity; i++)
        {
            float angle = (i * 120f + 30f) * Mathf.Deg2Rad;
            Vector3 centre = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            string feature = city.landmarks != null && city.landmarks.Length > i
                ? city.landmarks[i] : city.displayName + " Viewpoint " + (i + 1);
            BuildStop(city, i, centre, feature);
        }
    }

    private static void BuildStop(PakistanCityDefinition city, int index, Vector3 centre, string feature)
    {
        GameObject root = new GameObject(city.displayName + " TOUR STOP " + (index + 1) + " - " + feature);
        root.transform.position = centre;
        Color paving = city.id == "murree" ? new Color(0.39f, 0.42f, 0.38f) : new Color(0.43f, 0.42f, 0.37f);
        Color green = new Color(0.12f, 0.29f, 0.16f);
        Color board = new Color(0.04f, 0.20f, 0.16f);

        Part(root.transform, "Visitor parking bay", PrimitiveType.Cube,
            new Vector3(0f, 0.06f, -10f), new Vector3(20f, 0.12f, 12f), new Color(0.18f, 0.19f, 0.19f));
        Part(root.transform, "Scenic viewing deck", PrimitiveType.Cube,
            new Vector3(0f, 0.18f, 5f), new Vector3(17f, 0.36f, 12f), paving);
        Part(root.transform, "Tour photo point marker", PrimitiveType.Cube,
            new Vector3(0f, 1.65f, 11.2f), new Vector3(5.5f, 2.6f, 0.25f), board);
        Part(root.transform, "Photo marker top cap", PrimitiveType.Cube,
            new Vector3(0f, 3.02f, 11.2f), new Vector3(6f, 0.18f, 0.35f), new Color(0.82f, 0.67f, 0.30f));

        for (int side = -1; side <= 1; side += 2)
        {
            Part(root.transform, "Visitor bench seat", PrimitiveType.Cube,
                new Vector3(side * 5.2f, 0.72f, 3f), new Vector3(3.3f, 0.18f, 0.7f), new Color(0.30f, 0.18f, 0.10f));
            Part(root.transform, "Visitor bench back", PrimitiveType.Cube,
                new Vector3(side * 5.2f, 1.25f, 3.3f), new Vector3(3.3f, 0.85f, 0.18f), new Color(0.30f, 0.18f, 0.10f));
            for (int t = 0; t < 2; t++)
            {
                Vector3 treePos = new Vector3(side * (11f + t * 3f), 0f, -2f + t * 9f);
                Part(root.transform, "Scenic tree trunk", PrimitiveType.Cylinder,
                    treePos + Vector3.up * 1.5f, new Vector3(0.55f, 1.5f, 0.55f), new Color(0.27f, 0.16f, 0.08f));
                Part(root.transform, "Scenic tree canopy", PrimitiveType.Sphere,
                    treePos + Vector3.up * 4f, new Vector3(3.4f, 4.2f, 3.4f), green);
            }
        }

        GameObject sign = Part(root.transform, "TOUR STOP SIGN - " + feature, PrimitiveType.Cube,
            new Vector3(0f, 2.05f, -16f), new Vector3(8f, 3.2f, 0.28f), board);
        sign.AddComponent<BoxCollider>();
    }

    private static GameObject Part(Transform parent, string name, PrimitiveType type,
        Vector3 localPosition, Vector3 localScale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null)
            {
                Material material = new Material(shader);
                material.color = color;
                renderer.sharedMaterial = material;
            }
        }
        return part;
    }
}
#endif
