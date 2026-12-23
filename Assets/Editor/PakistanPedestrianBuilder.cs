#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using PakistanStreetRacing;

/// <summary>Generates low-cost sidewalk pedestrians for each city greybox.</summary>
public static class PakistanPedestrianBuilder
{
    private static readonly float[] RoadOffsets = { -0.23f, -0.115f, 0f, 0.115f, 0.23f };
    private static readonly Color[] Clothing =
    {
        new Color(0.12f, 0.27f, 0.55f), new Color(0.55f, 0.19f, 0.13f),
        new Color(0.12f, 0.42f, 0.31f), new Color(0.48f, 0.38f, 0.16f)
    };
    private static readonly Dictionary<int, Material> MaterialCache = new Dictionary<int, Material>();
    private static readonly Color[] Skin =
    {
        new Color(0.66f, 0.43f, 0.32f), new Color(0.78f, 0.56f, 0.42f),
        new Color(0.58f, 0.37f, 0.28f), new Color(0.72f, 0.49f, 0.36f)
    };

    public static void BuildCity(PakistanCityDefinition city)
    {
        if (city == null) return;
        string rootName = city.displayName + " Sidewalk Pedestrians";
        GameObject previous = GameObject.Find(rootName);
        if (previous != null) Object.DestroyImmediate(previous);
        GameObject rootObject = new GameObject(rootName);
        Transform root = rootObject.transform;
        float roadWidth = Mathf.Max(8f, city.roadWidth);
        float sidewalkOffset = roadWidth * 0.5f + 1.6f;
        float extent = city.worldSize * 0.32f;
        // Follow both sides of every authored district arterial.
        for (int i = 0; i < RoadOffsets.Length; i++)
        {
            float road = RoadOffsets[i] * city.worldSize;
            BuildSidewalkRoute(root, "Vertical Road " + i + " East Sidewalk",
                new Vector3(road + sidewalkOffset, -0.22f, -extent),
                new Vector3(road + sidewalkOffset, -0.22f, extent), i % Clothing.Length);
            BuildSidewalkRoute(root, "Vertical Road " + i + " West Sidewalk",
                new Vector3(road - sidewalkOffset, -0.22f, extent),
                new Vector3(road - sidewalkOffset, -0.22f, -extent), (i + 1) % Clothing.Length);
            BuildSidewalkRoute(root, "Horizontal Road " + i + " North Sidewalk",
                new Vector3(-extent, -0.22f, road + sidewalkOffset),
                new Vector3(extent, -0.22f, road + sidewalkOffset), (i + 2) % Clothing.Length);
            BuildSidewalkRoute(root, "Horizontal Road " + i + " South Sidewalk",
                new Vector3(extent, -0.22f, road - sidewalkOffset),
                new Vector3(-extent, -0.22f, road - sidewalkOffset), (i + 3) % Clothing.Length);
        }
        int crossingWalkers = 0;
        for (int x = 0; x < RoadOffsets.Length; x++)
        for (int z = 0; z < RoadOffsets.Length; z++)
        {
            float junctionX = RoadOffsets[x] * city.worldSize;
            float junctionZ = RoadOffsets[z] * city.worldSize;
            // Two controlled-by-yield crosswalk paths per junction: one across
            // the north-south road and one across the east-west road.
            float crossingReach = roadWidth * 0.72f + sidewalkOffset;
            BuildCrossingRoute(root, city.displayName + " Junction " + x + "-" + z + " Vertical Crossing",
                new Vector3(junctionX - crossingReach, -0.22f, junctionZ - roadWidth * 0.72f),
                new Vector3(junctionX + crossingReach, -0.22f, junctionZ - roadWidth * 0.72f),
                crossingWalkers++);
            BuildCrossingRoute(root, city.displayName + " Junction " + x + "-" + z + " Horizontal Crossing",
                new Vector3(junctionX - roadWidth * 0.72f, -0.22f, junctionZ - crossingReach),
                new Vector3(junctionX - roadWidth * 0.72f, -0.22f, junctionZ + crossingReach),
                crossingWalkers++);
        }

        Debug.Log(city.displayName + " pedestrian network: " +
            (RoadOffsets.Length * 4 * 2) + " sidewalk walkers plus " + crossingWalkers +
            " crosswalk walkers across " + (RoadOffsets.Length * 4) +
            " sidewalk routes and " + (RoadOffsets.Length * RoadOffsets.Length * 2) + " crossing routes.", rootObject);
    }

    private static void BuildCrossingRoute(Transform parent, string label, Vector3 start, Vector3 end, int index)
    {
        GameObject routeRoot = new GameObject(label + " Waypoints");
        routeRoot.transform.SetParent(parent, false);
        Transform a = new GameObject(label + " A").transform;
        Transform b = new GameObject(label + " B").transform;
        a.SetParent(routeRoot, false);
        b.SetParent(routeRoot, false);
        a.position = start;
        b.position = end;
        Transform[] route = { a, b };
        int style = index % Clothing.Length;
        float startProgress = index % 2 == 0 ? 0.05f : 0.95f;
        CreatePedestrian(parent, label + " Walker", route, startProgress,
            index % 2 == 0 ? 1 : -1, style);
        string group = parent.name.Replace(" Sidewalk Pedestrians", "") + "-junction-" +
            label.Substring(label.LastIndexOf("Junction ") + 9).Split(' ')[0];
        string approach = label.Contains("Vertical Crossing") ? "Northbound" : "Eastbound";
        TrafficSignalController signal = TrafficSignalController.FindApproach(group, approach);
        PedestrianWalker walker = parent.Find(label + " Walker").GetComponent<PedestrianWalker>();
        if (walker != null) walker.SetCrossingSignal(signal);
    }

    private static void BuildSidewalkRoute(Transform parent, string label, Vector3 start, Vector3 end, int style)
    {
        GameObject routeRoot = new GameObject(label + " Waypoints");
        routeRoot.transform.SetParent(parent, false);
        Transform a = new GameObject(label + " A").transform;
        Transform b = new GameObject(label + " B").transform;
        a.SetParent(routeRoot, false);
        b.SetParent(routeRoot, false);
        a.position = start;
        b.position = end;
        Transform[] route = { a, b };
        CreatePedestrian(parent, label + " Pedestrian A", route, 0.22f, 1, style);
        CreatePedestrian(parent, label + " Pedestrian B", route, 0.78f, -1, (style + 2) % Clothing.Length);
    }

    private static void CreatePedestrian(Transform parent, string label, Transform[] route, float startT,
        int direction, int style)
    {
        GameObject person = new GameObject(label);
        person.transform.SetParent(parent, false);
        PedestrianWalker walker = person.AddComponent<PedestrianWalker>();
        // Solid body collider lets AI traffic detect and yield to pedestrians;
        // visual body parts stay collider-free to keep the physics shape simple.
        CapsuleCollider pedestrianCollider = person.AddComponent<CapsuleCollider>();
        pedestrianCollider.center = new Vector3(0f, 0.9f, 0f);
        pedestrianCollider.radius = 0.28f;
        pedestrianCollider.height = 1.8f;
        pedestrianCollider.direction = 1;

        CreatePart(person.transform, "Torso", PrimitiveType.Capsule,
            new Vector3(0f, 0.98f, 0f), new Vector3(0.43f, 0.65f, 0.28f), Clothing[style]);
        CreatePart(person.transform, "Head", PrimitiveType.Sphere,
            new Vector3(0f, 1.83f, 0f), new Vector3(0.32f, 0.38f, 0.31f), Skin[style]);
        CreatePart(person.transform, "Hair", PrimitiveType.Sphere,
            new Vector3(0f, 1.98f, 0.025f), new Vector3(0.33f, 0.2f, 0.32f), new Color(0.07f, 0.055f, 0.045f));

        Transform leftArm = CreateLimbPivot(person.transform, "Left Arm", new Vector3(-0.27f, 1.37f, 0f),
            new Vector3(0f, -0.28f, 0f), new Vector3(0.13f, 0.38f, 0.13f), Clothing[style]);
        Transform rightArm = CreateLimbPivot(person.transform, "Right Arm", new Vector3(0.27f, 1.37f, 0f),
            new Vector3(0f, -0.28f, 0f), new Vector3(0.13f, 0.38f, 0.13f), Clothing[style]);
        Transform leftLeg = CreateLimbPivot(person.transform, "Left Leg", new Vector3(-0.12f, 0.55f, 0f),
            new Vector3(0f, -0.25f, 0f), new Vector3(0.15f, 0.36f, 0.16f), new Color(0.12f, 0.13f, 0.15f));
        Transform rightLeg = CreateLimbPivot(person.transform, "Right Leg", new Vector3(0.12f, 0.55f, 0f),
            new Vector3(0f, -0.25f, 0f), new Vector3(0.15f, 0.36f, 0.16f), new Color(0.12f, 0.13f, 0.15f));
        walker.Configure(route, 1.05f + style * 0.12f, startT, direction,
            leftArm, rightArm, leftLeg, rightLeg);
    }

    private static Transform CreateLimbPivot(Transform parent, string name, Vector3 pivotPosition,
        Vector3 localPosition, Vector3 scale, Color color)
    {
        GameObject pivot = new GameObject(name + " Pivot");
        pivot.transform.SetParent(parent, false);
        pivot.transform.localPosition = pivotPosition;
        CreatePart(pivot.transform, name, PrimitiveType.Capsule, localPosition, scale, color);
        return pivot.transform;
    }

    private static void CreatePart(Transform parent, string name, PrimitiveType shape,
        Vector3 localPosition, Vector3 scale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(shape);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = scale;
        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.sharedMaterial = CreateMaterial(color);
        }
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
    }

    private static Material CreateMaterial(Color color)
    {
        int key = color.GetHashCode();
        Material cached;
        if (MaterialCache.TryGetValue(key, out cached) && cached != null) return cached;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return null;
        Material material = new Material(shader);
        material.color = color;
        MaterialCache[key] = material;
        return material;
    }
}
#endif
