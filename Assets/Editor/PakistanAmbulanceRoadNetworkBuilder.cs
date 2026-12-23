#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using PakistanStreetRacing;

/// <summary>
/// Authors a connected local ambulance road graph over the generated arterial grid
/// and adds dedicated access spurs to each generated hospital emergency entrance.
/// Road graph nodes are spaced closely enough for roadside dispatch snapping.
/// </summary>
public static class PakistanAmbulanceRoadNetworkBuilder
{
    private const float MaximumNodeSpacing = 25f;

    public static void BuildCity(PakistanCityDefinition city)
    {
        if (city == null) return;
        GameObject root = new GameObject(city.displayName + " Ambulance Road Network");
        AmbulanceRoadNetwork network = root.AddComponent<AmbulanceRoadNetwork>();
        Transform[,] grid = new Transform[5, 5];
        List<AmbulanceRoadLink> links = new List<AmbulanceRoadLink>();
        float[] offsets = { -0.23f, -0.115f, 0f, 0.115f, 0.23f };

        for (int x = 0; x < offsets.Length; x++)
        for (int z = 0; z < offsets.Length; z++)
        {
            GameObject node = new GameObject("Ambulance Road Junction " + x + "-" + z);
            node.transform.SetParent(root.transform, false);
            node.transform.position = new Vector3(offsets[x] * city.worldSize, 0.15f,
                offsets[z] * city.worldSize);
            grid[x, z] = node.transform;
        }

        for (int x = 0; x < offsets.Length; x++)
        for (int z = 0; z < offsets.Length; z++)
        {
            if (x < offsets.Length - 1)
                AddRoadConnection(root.transform, grid[x, z], grid[x + 1, z], "District NS", links);
            if (z < offsets.Length - 1)
                AddRoadConnection(root.transform, grid[x, z], grid[x, z + 1], "District EW", links);
        }

        HospitalFacility[] hospitals = Object.FindObjectsOfType<HospitalFacility>();
        for (int h = 0; h < hospitals.Length; h++)
        {
            HospitalFacility hospital = hospitals[h];
            if (hospital == null) continue;
            Vector3 entrance = hospital.transform.position - hospital.transform.forward * 12f;
            entrance.y = 0.15f;
            Transform nearest = FindNearestGridNode(entrance, grid);
            if (nearest == null) continue;

            GameObject access = new GameObject(hospital.HospitalName + " Ambulance Entrance Node");
            access.transform.SetParent(root.transform, false);
            access.transform.position = entrance;
            AddRoadConnection(root.transform, nearest, access.transform, "Hospital Access", links);
            BuildAccessRoad(city, nearest.position, entrance, hospital.HospitalName);
        }

        network.Configure(links.ToArray());
        string validation;
        if (!network.ValidateGraph(out validation))
            Debug.LogError(city.displayName + " ambulance/tow road graph validation failed: " + validation, root);
        else
            Debug.Log(city.displayName + " ambulance/tow road graph: " + validation, root);
        EditorUtility.SetDirty(network);
    }

    private static void AddRoadConnection(Transform root, Transform start, Transform end,
        string label, List<AmbulanceRoadLink> links)
    {
        Vector3 delta = end.position - start.position;
        float distance = delta.magnitude;
        int segments = Mathf.Max(1, Mathf.CeilToInt(distance / MaximumNodeSpacing));
        Transform previous = start;
        for (int segment = 1; segment <= segments; segment++)
        {
            Transform next;
            if (segment == segments) next = end;
            else
            {
                GameObject node = new GameObject("Ambulance " + label + " Node " + segment);
                node.transform.SetParent(root, false);
                node.transform.position = Vector3.Lerp(start.position, end.position, segment / (float)segments);
                next = node.transform;
            }
            links.Add(new AmbulanceRoadLink { pointA = previous, pointB = next });
            previous = next;
        }
    }

    private static Transform FindNearestGridNode(Vector3 position, Transform[,] grid)
    {
        Transform nearest = null;
        float best = float.MaxValue;
        for (int x = 0; x < grid.GetLength(0); x++)
        for (int z = 0; z < grid.GetLength(1); z++)
        {
            float distance = (grid[x, z].position - position).sqrMagnitude;
            if (distance < best) { best = distance; nearest = grid[x, z]; }
        }
        return nearest;
    }

    private static void BuildAccessRoad(PakistanCityDefinition city, Vector3 start, Vector3 end, string label)
    {
        Vector3 delta = end - start;
        float length = delta.magnitude;
        if (length < 1f) return;
        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = city.displayName + " " + label + " Ambulance Access Road";
        road.transform.position = (start + end) * 0.5f;
        road.transform.position = new Vector3(road.transform.position.x, -0.48f, road.transform.position.z);
        road.transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
        road.transform.localScale = new Vector3(9f, 0.12f, length);
        Renderer renderer = road.GetComponent<Renderer>();
        if (renderer != null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null)
            {
                Material material = new Material(shader);
                material.name = "PSR Ambulance Access Asphalt";
                material.color = new Color(0.12f, 0.13f, 0.15f);
                renderer.sharedMaterial = material;
            }
        }
        GameObjectUtility.SetStaticEditorFlags(road,
            StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
    }
}
#endif
