#if UNITY_EDITOR
using PakistanStreetRacing;
using UnityEditor;
using UnityEngine;

/// <summary>Builds lightweight two-way AI traffic loops over the generated city road grid.</summary>
public static class PakistanCityTrafficNetworkBuilder
{
    private static readonly float[] Offsets = { -0.23f, -0.115f, 0f, 0.115f, 0.23f };
    private const float LaneOffset = 2.4f;
    private const int VehiclesPerLoop = 1;

    public static void BuildCity(PakistanCityDefinition city)
    {
        if (city == null) return;
        string rootName = city.displayName + " AI Traffic Network";
        GameObject previous = GameObject.Find(rootName);
        if (previous != null) Object.DestroyImmediate(previous);
        GameObject root = new GameObject(rootName);
        GameObject prefab = BuildTrafficVehicleTemplate(root.transform, city);
        int loops = 0;
        for (int x = 0; x < Offsets.Length - 1; x++)
        for (int z = 0; z < Offsets.Length - 1; z++)
        {
            float x0 = Offsets[x] * city.worldSize;
            float x1 = Offsets[x + 1] * city.worldSize;
            float z0 = Offsets[z] * city.worldSize;
            float z1 = Offsets[z + 1] * city.worldSize;
            Transform[] forwardRoute = BuildLoop(root.transform, city, x, z, x0, x1, z0, z1, LaneOffset);
            Transform[] reverseRoute = BuildLoop(root.transform, city, x, z, x0, x1, z0, z1, -LaneOffset);
            Transform[] reverseOrder = new Transform[reverseRoute.Length];
            reverseOrder[0] = reverseRoute[0];
            for (int i = 1; i < reverseRoute.Length; i++)
                reverseOrder[i] = reverseRoute[reverseRoute.Length - i];
            CreateSpawner(root.transform, city, prefab, forwardRoute, "Forward", x, z);
            CreateSpawner(root.transform, city, prefab, reverseOrder, "Reverse", x, z);
            loops += 2;
        }
        prefab.SetActive(false);
        Debug.Log(city.displayName + " AI traffic: " + loops + " district loops, " +
            (loops * VehiclesPerLoop) + " pooled vehicles configured.", root);
        EditorUtility.SetDirty(root);
    }

    private static void CreateSpawner(Transform parent, PakistanCityDefinition city, GameObject prefab,
        Transform[] route, string direction, int x, int z)
    {
        GameObject spawnerObject = new GameObject(city.displayName + " Traffic " + direction + " Loop " + x + "-" + z);
        spawnerObject.transform.SetParent(parent, false);
        spawnerObject.transform.position = route[0].position;
        TrafficSpawner spawner = spawnerObject.AddComponent<TrafficSpawner>();
        spawner.Configure(prefab, route, VehiclesPerLoop, true);
    }

    private static Transform[] BuildLoop(Transform parent, PakistanCityDefinition city, int x, int z,
        float x0, float x1, float z0, float z1, float laneOffset)
    {
        // Each rectangle follows the centre lines of adjacent north-south and east-west slabs.
        float xMid = (x0 + x1) * 0.5f;
        float zMid = (z0 + z1) * 0.5f;
        // Start each loop halfway along an edge, not at a shared intersection.
        // This prevents neighbouring loop spawners from competing for the same spawn point.
        Vector3[] positions =
        {
            new Vector3(xMid + laneOffset, 0.72f, z0 + laneOffset),
            new Vector3(x1 + laneOffset, 0.72f, z0 + laneOffset),
            new Vector3(x1 + laneOffset, 0.72f, zMid + laneOffset),
            new Vector3(x1 + laneOffset, 0.72f, z1 + laneOffset),
            new Vector3(xMid + laneOffset, 0.72f, z1 + laneOffset),
            new Vector3(x0 + laneOffset, 0.72f, z1 + laneOffset),
            new Vector3(x0 + laneOffset, 0.72f, zMid + laneOffset),
            new Vector3(x0 + laneOffset, 0.72f, z0 + laneOffset)
        };
        Transform[] route = new Transform[positions.Length];
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject point = new GameObject("Traffic Route " + x + "-" + z + " Waypoint " + i);
            point.transform.SetParent(parent, false);
            point.transform.position = positions[i];
            route[i] = point.transform;
        }
        return route;
    }

    private static GameObject BuildTrafficVehicleTemplate(Transform parent, PakistanCityDefinition city)
    {
        GameObject car = new GameObject(city.displayName + " Traffic Vehicle Template");
        car.transform.SetParent(parent, false);
        car.transform.position = new Vector3(0f, -100f, 0f);
        BoxCollider collider = car.AddComponent<BoxCollider>();
        collider.center = new Vector3(0f, 0.05f, 0f);
        collider.size = new Vector3(1.85f, 0.9f, 3.9f);
        Rigidbody body = car.AddComponent<Rigidbody>();
        body.mass = 1250f;
        body.drag = 0.12f;
        body.angularDrag = 1.8f;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        car.AddComponent<TrafficVehicleProfile>();
        car.AddComponent<ArcadeVehicleController>();
        car.AddComponent<WaypointAIDriver>();
        BuildPart(car.transform, "Traffic Body", new Vector3(0f, 0.08f, 0f),
            new Vector3(1.8f, 0.62f, 3.8f), new Color(0.24f, 0.34f, 0.43f));
        BuildPart(car.transform, "Traffic Cabin", new Vector3(0f, 0.62f, -0.12f),
            new Vector3(1.42f, 0.58f, 1.85f), new Color(0.09f, 0.15f, 0.19f));
        BuildPart(car.transform, "Traffic Front Windscreen", new Vector3(0f, 0.69f, 0.86f),
            new Vector3(1.32f, 0.42f, 0.06f), new Color(0.12f, 0.22f, 0.28f));
        BuildPart(car.transform, "Traffic Rear Windscreen", new Vector3(0f, 0.69f, -1.08f),
            new Vector3(1.32f, 0.42f, 0.06f), new Color(0.12f, 0.22f, 0.28f));
        for (int side = -1; side <= 1; side += 2)
        for (int axle = -1; axle <= 1; axle += 2)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = "Traffic Tyre";
            wheel.transform.SetParent(car.transform, false);
            wheel.transform.localPosition = new Vector3(side * 0.92f, -0.23f, axle * 1.2f);
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            wheel.transform.localScale = new Vector3(0.28f, 0.16f, 0.28f);
            Renderer wheelRenderer = wheel.GetComponent<Renderer>();
            if (wheelRenderer != null) SetMaterial(wheelRenderer, new Color(0.035f, 0.04f, 0.045f));
            Collider wheelCollider = wheel.GetComponent<Collider>();
            if (wheelCollider != null) Object.DestroyImmediate(wheelCollider);
        }
        return car;
    }

    private static void BuildPart(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null) SetMaterial(renderer, color);
    }

    private static void SetMaterial(Renderer renderer, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return;
        Material material = new Material(shader) { color = color };
        renderer.sharedMaterial = material;
    }
}
#endif
