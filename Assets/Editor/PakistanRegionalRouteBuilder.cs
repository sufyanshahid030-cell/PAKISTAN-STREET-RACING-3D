#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using PakistanStreetRacing;

/// <summary>
/// Adds clearly-labelled regional route greyboxes to the Sahiwal scene.
/// Stop order comes from the route catalog; positions are illustrative only,
/// not surveyed coordinates or road geometry.
/// </summary>
public static class PakistanRegionalRouteBuilder
{
    private static readonly Color Asphalt = new Color(0.105f, 0.115f, 0.125f);
    private static readonly Color Shoulder = new Color(0.34f, 0.32f, 0.27f);
    private static readonly Color SignFace = new Color(0.035f, 0.19f, 0.12f);
    private static readonly Color SignText = new Color(0.95f, 0.93f, 0.78f);

    public static void BuildSahiwal(PakistanCityDefinition city)
    {
        if (city.id != "sahiwal") return;
        BuildCorridor("Lahore / N-5 Regional Exit", "sahiwal", "lahore", false, city.worldSize * 0.46f);
        BuildCorridor("Faisalabad / Samundri Regional Exit", "sahiwal", "faisalabad", true, city.worldSize * 0.46f);
    }

    private static void BuildCorridor(string label, string origin, string destination, bool eastbound, float reach)
    {
        PakistanTravelRoute route = PakistanRouteCatalog.GetTravelPlan(origin, destination);
        if (route == null || route.stops == null || route.stops.Length < 2) return;
        Vector3 axis = eastbound ? Vector3.right : Vector3.forward;
        Vector3 side = eastbound ? Vector3.forward : Vector3.right;
        float start = 52f;
        float end = reach;
        float width = 13f;
        int segments = Mathf.Max(1, route.stops.Length - 1);
        for (int i = 0; i < segments; i++)
        {
            float a = Mathf.Lerp(start, end, i / (float)segments);
            float b = Mathf.Lerp(start, end, (i + 1) / (float)segments);
            Vector3 mid = axis * ((a + b) * 0.5f);
            CreateCube(label + " Road Segment " + (i + 1), mid + Vector3.down * 0.49f,
                eastbound ? new Vector3(b - a + 1f, 0.12f, width) : new Vector3(width, 0.12f, b - a + 1f),
                Asphalt, true);
            CreateCube(label + " Gravel Shoulder L " + i, mid + side * (width * 0.62f) + Vector3.down * 0.51f,
                eastbound ? new Vector3(b - a + 1f, 0.08f, 2.2f) : new Vector3(2.2f, 0.08f, b - a + 1f),
                Shoulder, false);
            CreateCube(label + " Gravel Shoulder R " + i, mid - side * (width * 0.62f) + Vector3.down * 0.51f,
                eastbound ? new Vector3(b - a + 1f, 0.08f, 2.2f) : new Vector3(2.2f, 0.08f, b - a + 1f),
                Shoulder, false);
        }

        for (int i = 1; i < route.stops.Length; i++)
        {
            PakistanRouteStop stop = route.stops[i];
            float distance = Mathf.Lerp(start, end, i / (float)(route.stops.Length - 1));
            Vector3 centre = axis * distance;
            if (i < route.stops.Length - 1)
                BuildRoadsideSettlement(stop, centre, side, label, i);
            BuildDestinationSign(stop, centre - axis * 5f, side, label, i);
        }

        GameObject marker = new GameObject(label + " ROUTE GREYBOX - NOT SURVEYED");
        marker.transform.position = axis * (end + 8f);
        marker.AddComponent<RouteGreyboxIdentity>().Configure(route.id, route.roadName, route.stops.Length);
    }

    private static void BuildRoadsideSettlement(PakistanRouteStop stop, Vector3 centre, Vector3 side, string route, int index)
    {
        Vector3 plot = centre + side * 17f;
        int count = stop.kind == PakistanSettlementKind.VillageBelt ? 3 : 5;
        for (int i = 0; i < count; i++)
        {
            float offset = (i - (count - 1) * 0.5f) * 5.5f;
            Vector3 p = plot + side * offset;
            float height = stop.kind == PakistanSettlementKind.VillageBelt ? 3.5f + (i % 2) : 5f + (i % 3) * 1.2f;
            CreateCube(route + " " + stop.name + " Placeholder Building " + i,
                p + Vector3.up * (height * 0.5f), new Vector3(4.2f, height, 5.2f),
                i % 2 == 0 ? new Color(0.61f, 0.53f, 0.41f) : new Color(0.49f, 0.48f, 0.43f), true);
        }
        GameObject name = new GameObject(route + " Settlement Label - " + stop.name);
        name.transform.position = plot + Vector3.up * 7f;
        TextMesh text = name.AddComponent<TextMesh>();
        text.text = stop.name;
        text.fontSize = 48;
        text.characterSize = 0.11f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = new Color(0.16f, 0.13f, 0.09f);
    }

    private static void BuildDestinationSign(PakistanRouteStop stop, Vector3 position, Vector3 side, string route, int index)
    {
        Vector3 signPosition = position + side * 9f + Vector3.up * 3.2f;
        CreateCube(route + " Sign Post " + index, signPosition + Vector3.down * 1.4f,
            new Vector3(0.18f, 2.8f, 0.18f), new Color(0.36f, 0.37f, 0.34f), false);
        CreateCube(route + " Sign Panel " + index, signPosition,
            new Vector3(4.8f, 1.1f, 0.18f), SignFace, false);
        GameObject label = new GameObject(route + " Road Sign Text " + stop.name);
        label.transform.position = signPosition + Vector3.forward * 0.12f;
        TextMesh text = label.AddComponent<TextMesh>();
        text.text = stop.name;
        text.fontSize = 54;
        text.characterSize = 0.055f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = SignText;
    }

    private static void CreateCube(string name, Vector3 position, Vector3 scale, Color color, bool collider)
    {
        GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
        item.name = name;
        item.transform.position = position;
        item.transform.localScale = scale;
        Renderer renderer = item.GetComponent<Renderer>();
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
        if (!collider)
        {
            Collider c = item.GetComponent<Collider>();
            if (c != null) Object.DestroyImmediate(c);
        }
        GameObjectUtility.SetStaticEditorFlags(item, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
    }
}

public sealed class RouteGreyboxIdentity : MonoBehaviour
{
    [SerializeField] private string routeId;
    [SerializeField] private string roadName;
    [SerializeField] private int stopCount;
    public void Configure(string id, string road, int count)
    {
        routeId = id;
        roadName = road;
        stopCount = count;
    }
}
#endif
