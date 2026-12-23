#if UNITY_EDITOR
using PakistanStreetRacing;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Adds low-cost AI traffic to the two authored Sahiwal regional route greyboxes.
/// Waypoints are illustrative scene positions, not surveyed road coordinates.
/// </summary>
public static class PakistanRegionalHighwayTrafficBuilder
{
    private const int VehiclesPerDirection = 2;
    private const float LaneOffset = 2.35f;

    public static void BuildSahiwal(PakistanCityDefinition city)
    {
        if (city == null || city.id != "sahiwal") return;
        string rootName = "Sahiwal Regional Highway Traffic";
        GameObject previous = GameObject.Find(rootName);
        if (previous != null) Object.DestroyImmediate(previous);
        GameObject root = new GameObject(rootName);
        GameObject template = BuildVehicleTemplate(root.transform);
        BuildCorridor(root.transform, template, "N5 Lahore", "sahiwal", "lahore", false, city.worldSize * 0.46f);
        BuildCorridor(root.transform, template, "Samundri Faisalabad", "sahiwal", "faisalabad", true, city.worldSize * 0.46f);
        template.SetActive(false);
        Debug.Log("Sahiwal regional highway traffic: 4 directional routes, " +
            (VehiclesPerDirection * 4) + " pooled AI vehicles configured. Route geometry is illustrative.", root);
        EditorUtility.SetDirty(root);
    }

    private static void BuildCorridor(Transform root, GameObject template, string label,
        string from, string to, bool eastbound, float reach)
    {
        PakistanTravelRoute plan = PakistanRouteCatalog.GetTravelPlan(from, to);
        if (plan == null || plan.stops == null || plan.stops.Length < 2) return;
        Vector3 axis = eastbound ? Vector3.right : Vector3.forward;
        Vector3 side = eastbound ? Vector3.forward : Vector3.right;
        float start = 52f;
        float end = Mathf.Max(start + 40f, reach);
        CreateDirection(root, template, label + " Outbound", axis, side, start, end, LaneOffset);
        CreateDirection(root, template, label + " Inbound", -axis, side, -end, -start, -LaneOffset);
    }

    private static void CreateDirection(Transform root, GameObject template, string label,
        Vector3 direction, Vector3 side, float start, float end, float laneOffset)
    {
        Vector3 axis = direction.normalized;
        Vector3 first = axis * start + side * laneOffset;
        Vector3 last = axis * end + side * laneOffset;
        Vector3 shoulder = side * 4.8f;
        Transform[] route = new Transform[4];
        Vector3[] positions =
        {
            first,
            last,
            last + shoulder,
            first + shoulder
        };
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject waypoint = new GameObject(label + " Waypoint " + (i + 1));
            waypoint.transform.SetParent(root, false);
            waypoint.transform.position = positions[i] + Vector3.up * 0.05f;
            route[i] = waypoint.transform;
        }
        GameObject spawnerObject = new GameObject(label + " Traffic Spawner");
        spawnerObject.transform.SetParent(root, false);
        spawnerObject.transform.position = route[0].position;
        TrafficSpawner spawner = spawnerObject.AddComponent<TrafficSpawner>();
        spawner.Configure(template, route, VehiclesPerDirection, true);
    }

    private static GameObject BuildVehicleTemplate(Transform parent)
    {
        GameObject car = new GameObject("Sahiwal Highway Traffic Vehicle Template");
        car.transform.SetParent(parent, false);
        car.transform.position = new Vector3(0f, -120f, 0f);
        BoxCollider collider = car.AddComponent<BoxCollider>();
        collider.center = new Vector3(0f, 0.05f, 0f);
        collider.size = new Vector3(1.85f, 0.9f, 3.9f);
        Rigidbody body = car.AddComponent<Rigidbody>();
        body.mass = 1350f;
        body.drag = 0.12f;
        body.angularDrag = 1.8f;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        car.AddComponent<TrafficVehicleProfile>();
        car.AddComponent<ArcadeVehicleController>();
        car.AddComponent<WaypointAIDriver>();
        AddPart(car.transform, "Highway Traffic Body", new Vector3(0f, 0.08f, 0f),
            new Vector3(1.8f, 0.62f, 3.8f), new Color(0.23f, 0.31f, 0.38f));
        AddPart(car.transform, "Highway Traffic Cabin", new Vector3(0f, 0.62f, -0.12f),
            new Vector3(1.42f, 0.58f, 1.85f), new Color(0.08f, 0.14f, 0.18f));
        AddPart(car.transform, "Front Glass", new Vector3(0f, 0.69f, 0.86f),
            new Vector3(1.32f, 0.42f, 0.06f), new Color(0.12f, 0.22f, 0.28f));
        AddPart(car.transform, "Rear Glass", new Vector3(0f, 0.69f, -1.08f),
            new Vector3(1.32f, 0.42f, 0.06f), new Color(0.12f, 0.22f, 0.28f));
        for (int side = -1; side <= 1; side += 2)
        for (int axle = -1; axle <= 1; axle += 2)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = "Highway Traffic Tyre";
            wheel.transform.SetParent(car.transform, false);
            wheel.transform.localPosition = new Vector3(side * 0.92f, -0.23f, axle * 1.2f);
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            wheel.transform.localScale = new Vector3(0.28f, 0.16f, 0.28f);
            RemoveCollider(wheel);
        }
        return car;
    }

    private static void AddPart(Transform parent, string label, Vector3 position, Vector3 scale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = label;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null) renderer.sharedMaterial = new Material(shader) { color = color };
        }
        RemoveCollider(part);
    }

    private static void RemoveCollider(GameObject target)
    {
        Collider collider = target.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
    }
}
#endif
