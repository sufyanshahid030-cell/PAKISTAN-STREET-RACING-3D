#if UNITY_EDITOR
using PakistanStreetRacing;
using UnityEditor;
using UnityEngine;

/// <summary>Authors conflict-zone arbitration volumes at every generated city-grid junction.</summary>
public static class PakistanCityJunctionBuilder
{
    private static readonly float[] RoadOffsets = { -0.23f, -0.115f, 0f, 0.115f, 0.23f };
    private const float ConflictZoneRoadWidthScale = 0.8f;
    private const float ConflictZoneHeight = 3.2f;

    public static void BuildCity(PakistanCityDefinition city)
    {
        if (city == null) return;
        string rootName = city.displayName + " Junction Control Network";
        GameObject previous = GameObject.Find(rootName);
        if (previous != null) Object.DestroyImmediate(previous);

        GameObject root = new GameObject(rootName);
        int built = 0;
        float zoneWidth = Mathf.Max(8f, city.roadWidth * ConflictZoneRoadWidthScale);
        for (int x = 0; x < RoadOffsets.Length; x++)
        for (int z = 0; z < RoadOffsets.Length; z++)
        {
            GameObject zone = new GameObject(city.displayName + " Junction Conflict Zone " + x + "-" + z);
            zone.transform.SetParent(root.transform, false);
            zone.transform.position = new Vector3(RoadOffsets[x] * city.worldSize, 0.9f,
                RoadOffsets[z] * city.worldSize);
            BoxCollider volume = zone.AddComponent<BoxCollider>();
            volume.isTrigger = true;
            volume.size = new Vector3(zoneWidth, ConflictZoneHeight, zoneWidth);
            TrafficJunctionController controller = zone.AddComponent<TrafficJunctionController>();
            built++;
        }

        Debug.Log(city.displayName + " junction arbitration: " + built +
            " conflict zones authored for AI vehicle right-of-way.", root);
        EditorUtility.SetDirty(root);
    }
}
#endif
