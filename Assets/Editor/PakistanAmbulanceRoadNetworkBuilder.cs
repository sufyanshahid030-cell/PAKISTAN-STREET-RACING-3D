#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using PakistanStreetRacing;

/// <summary>
/// Authors a connected local ambulance road graph over the generated arterial grid
/// and adds dedicated access spurs to each generated hospital emergency entrance.
/// </summary>
public static class PakistanAmbulanceRoadNetworkBuilder
{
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
            GameObject node = new GameObject("Ambulance Road Node " + x + "-" + z);
            node.transform.SetParent(root.transform, false);
            node.transform.position = new Vector3(offsets[x] * city.worldSize, 0.15f,
                offsets[z] * city.worldSize);
            grid[x, z] = node.transform;
            if (x < offsets.Length - 1)
                links.Add(new AmbulanceRoadLink { pointA = grid[x, z], pointB = null });
            if (z < offsets.Length - 1)
                links.Add(new AmbulanceRoadLink { pointA = grid[x, z], pointB = null });
        }

        // Complete the grid links after all node transforms exist.
        links.Clear();
        for (int x = 0; x < offsets.Length; x++)
        for (int z = 0; z < offsets.Length; z++)
        {
            if (x < offsets.Length - 1)
                links.Add(new AmbulanceRoadLink { pointA = grid[x, z], pointB = grid[x + 1, z] });
            if (z < offsets.Length - 1)
                links.Add(new AmbulanceRoadLink { pointA = grid[x, z], pointB = grid[x, z + 1] });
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
            links.Add(new AmbulanceRoadLink { pointA = nearest, pointB = access.transform });
            BuildAccessRoad(city, nearest.position, entrance, hospital.HospitalName);
        }

        network.Configure(links.ToArray());
        EditorUtility.SetDirty(network);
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
