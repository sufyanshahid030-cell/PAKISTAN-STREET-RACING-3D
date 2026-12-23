#if UNITY_EDITOR
using PakistanStreetRacing;
using UnityEditor;
using UnityEngine;

/// <summary>Authors working stop-line traffic signals at the generated district-road crossings.</summary>
public static class PakistanCityTrafficSignalBuilder
{
    private static readonly float[] RoadOffsets = { -0.23f, -0.115f, 0f, 0.115f, 0.23f };
    private const float ApproachDistance = 12f;

    public static void BuildCity(PakistanCityDefinition city)
    {
        if (city == null) return;
        string rootName = city.displayName + " Traffic Signal Network";
        GameObject previous = GameObject.Find(rootName);
        if (previous != null) Object.DestroyImmediate(previous);
        GameObject root = new GameObject(rootName);
        int built = 0;
        for (int x = 0; x < RoadOffsets.Length; x++)
        for (int z = 0; z < RoadOffsets.Length; z++)
        {
            Vector3 junction = new Vector3(RoadOffsets[x] * city.worldSize, 0f,
                RoadOffsets[z] * city.worldSize);
            string group = city.id + "-junction-" + x + "-" + z;
            // Opposing directions share a phase; crossing approaches use the opposing phase.
            BuildApproach(root.transform, city, group, "Northbound", junction + Vector3.back * ApproachDistance,
                Vector3.forward, true, 0f);
            BuildApproach(root.transform, city, group, "Southbound", junction + Vector3.forward * ApproachDistance,
                Vector3.back, true, 0f);
            BuildApproach(root.transform, city, group, "Eastbound", junction + Vector3.left * ApproachDistance,
                Vector3.right, false, 11.5f);
            BuildApproach(root.transform, city, group, "Westbound", junction + Vector3.right * ApproachDistance,
                Vector3.left, false, 11.5f);
            built += 4;
        }
        Debug.Log(city.displayName + " traffic signal network: " + built + " stop-line controllers across 25 junctions.", root);
        EditorUtility.SetDirty(root);
    }

    private static void BuildApproach(Transform parent, PakistanCityDefinition city, string group,
        string direction, Vector3 position, Vector3 travelDirection, bool northSouth, float phaseOffset)
    {
        GameObject stopLine = GameObject.CreatePrimitive(PrimitiveType.Cube);
        stopLine.name = city.displayName + " " + group + " " + direction + " Traffic Stop Line";
        stopLine.transform.SetParent(parent, true);
        stopLine.transform.position = new Vector3(position.x, 0.68f, position.z);
        stopLine.transform.rotation = Quaternion.identity;
        stopLine.transform.localScale = northSouth
            ? new Vector3(city.roadWidth * 0.68f, 1.35f, 0.38f)
            : new Vector3(0.38f, 1.35f, city.roadWidth * 0.68f);
        Renderer stopRenderer = stopLine.GetComponent<Renderer>();
        if (stopRenderer != null) stopRenderer.enabled = false;

        TrafficSignalController signal = stopLine.AddComponent<TrafficSignalController>();
        GameObject head = new GameObject(direction + " Signal Head");
        head.transform.SetParent(stopLine.transform, false);
        head.transform.localPosition = new Vector3(0f, 1.45f, 0f);
        GameObject red = CreateLamp(head.transform, "RED", new Vector3(0f, 0.42f, 0f), new Color(0.95f, 0.04f, 0.025f));
        GameObject yellow = CreateLamp(head.transform, "YELLOW", Vector3.zero, new Color(1f, 0.62f, 0.04f));
        GameObject green = CreateLamp(head.transform, "GREEN", new Vector3(0f, -0.42f, 0f), new Color(0.05f, 0.85f, 0.22f));
        signal.Configure(10f, 3f, 10f, green, yellow, red, phaseOffset);
        signal.SetJunctionGroup(group);
        signal.SetApproachId(direction);
        GameObjectUtility.SetStaticEditorFlags(head, StaticEditorFlags.BatchingStatic);
    }

    private static GameObject CreateLamp(Transform parent, string name, Vector3 localPosition, Color color)
    {
        GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        lamp.name = name + " Traffic Lamp";
        lamp.transform.SetParent(parent, false);
        lamp.transform.localPosition = localPosition;
        lamp.transform.localScale = Vector3.one * 0.24f;
        Renderer renderer = lamp.GetComponent<Renderer>();
        if (renderer != null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null)
            {
                Material material = new Material(shader) { color = color, name = "PSR Signal " + name };
                if (material.HasProperty("_EmissionColor")) material.SetColor("_EmissionColor", color * 1.8f);
                renderer.sharedMaterial = material;
            }
        }
        Collider collider = lamp.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        return lamp;
    }
}
#endif
