#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using PakistanStreetRacing;

/// <summary>
/// Adds clearly-labelled regional route greyboxes to the Sahiwal scene.
/// Stop order comes from the route catalog.
/// Positions are illustrative only, not surveyed coordinates or road geometry.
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

        BuildCorridorInfrastructure(axis, side, start, end, width, label);
        BuildRoadSafetyInfrastructure(axis, side, start, end, width, label);
        BuildHighwaySignalStops(axis, side, route.stops, start, end, width, label);
        BuildPedestrianCrossings(axis, side, route.stops, start, end, width, label);
        for (int i = 1; i < route.stops.Length; i++)
        {
            PakistanRouteStop stop = route.stops[i];
            float distance = Mathf.Lerp(start, end, i / (float)(route.stops.Length - 1));
            Vector3 centre = axis * distance;
            if (i < route.stops.Length - 1)
                BuildRoadsideSettlement(stop, centre, side, axis, label, i);
            if (i < route.stops.Length - 1 && (i % 2 == 0 || stop.kind == PakistanSettlementKind.Town))
                BuildRoadsideServiceStop(stop, centre, side, axis, label, i);
            BuildDestinationSign(stop, centre - axis * 5f, side, axis, label, i);
        }

        GameObject marker = new GameObject(label + " ROUTE GREYBOX - NOT SURVEYED");
        marker.transform.position = axis * (end + 8f);
    }


    private static void BuildCorridorInfrastructure(Vector3 axis, Vector3 side, float start, float end, float roadWidth, string route)
    {
        // Painted lane separators and edge lines are lightweight, collider-free meshes.
        int dashCount = Mathf.Clamp(Mathf.RoundToInt((end - start) / 13f), 4, 28);
        for (int i = 0; i < dashCount; i++)
        {
            float distance = Mathf.Lerp(start + 5f, end - 5f, i / (float)Mathf.Max(1, dashCount - 1));
            Vector3 centre = axis * distance;
            CreateCube(route + " Centre Lane Dash " + i, centre + Vector3.up * 0.018f,
                axis == Vector3.right ? new Vector3(4.2f, 0.025f, 0.16f) : new Vector3(0.16f, 0.025f, 4.2f),
                new Color(0.88f, 0.82f, 0.56f), false);
            for (int edge = -1; edge <= 1; edge += 2)
                CreateCube(route + " Edge Line " + i + " " + edge,
                    centre + side * (edge * (roadWidth * 0.43f)) + Vector3.up * 0.02f,
                    axis == Vector3.right ? new Vector3(4.5f, 0.025f, 0.13f) : new Vector3(0.13f, 0.025f, 4.5f),
                    new Color(0.86f, 0.84f, 0.76f), false);
        }

        // Regular roadside lighting and trees add scale without costly point lights.
        int furnishingCount = Mathf.Clamp(Mathf.RoundToInt((end - start) / 38f), 2, 12);
        for (int i = 0; i <= furnishingCount; i++)
        {
            float distance = Mathf.Lerp(start + 8f, end - 8f, i / (float)Mathf.Max(1, furnishingCount));
            Vector3 centre = axis * distance;
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Vector3 pole = centre + side * (sign * (roadWidth * 0.82f));
                CreateCube(route + " Streetlight Pole " + i + " " + sign,
                    pole + Vector3.up * 3.1f, new Vector3(0.16f, 6.2f, 0.16f),
                    new Color(0.20f, 0.22f, 0.23f), false);
                CreateCube(route + " Streetlight Arm " + i + " " + sign,
                    pole + side * (sign * 0.75f) + Vector3.up * 6.05f,
                    new Vector3(0.16f, 0.16f, 1.7f), new Color(0.20f, 0.22f, 0.23f), false);
                CreateCube(route + " Streetlight Head " + i + " " + sign,
                    pole + side * (sign * 1.45f) + Vector3.up * 5.9f,
                    new Vector3(0.65f, 0.18f, 0.42f), new Color(0.82f, 0.75f, 0.48f), false);

                if (i % 2 == 0)
                {
                    Vector3 tree = centre + side * (sign * 13f);
                    CreateCube(route + " Roadside Tree Trunk " + i + " " + sign,
                        tree + Vector3.up * 1.4f, new Vector3(0.45f, 2.8f, 0.45f),
                        new Color(0.30f, 0.20f, 0.12f), false);
                    CreateCube(route + " Roadside Tree Canopy " + i + " " + sign,
                        tree + Vector3.up * 3.4f, new Vector3(3.2f, 3.0f, 3.2f),
                        new Color(0.19f, 0.34f, 0.18f), false);
                }
            }
        }

        // Small junction/turn-in pads at corridor ends; they are visual road geometry.
        BuildRoadJunction(route + " Sahiwal Exit Junction", axis * start, axis, side, roadWidth);
        BuildRoadJunction(route + " Outer Corridor Junction", axis * end, axis, side, roadWidth);
    }

    private static void BuildRoadSafetyInfrastructure(Vector3 axis, Vector3 side, float start, float end, float roadWidth, string route)
    {
        // Repeated low-poly metal guardrails, reflector posts and emergency pull-off bays.
        int segments = Mathf.Clamp(Mathf.CeilToInt((end - start) / 18f), 3, 48);
        for (int i = 0; i < segments; i++)
        {
            float a = Mathf.Lerp(start + 4f, end - 4f, i / (float)segments);
            float b = Mathf.Lerp(start + 4f, end - 4f, (i + 1f) / segments);
            float mid = (a + b) * 0.5f;
            for (int edge = -1; edge <= 1; edge += 2)
            {
                Vector3 rail = axis * mid + side * (edge * (roadWidth * 0.72f));
                Vector3 railScale = axis == Vector3.right
                    ? new Vector3(b - a + 0.2f, 0.18f, 0.16f)
                    : new Vector3(0.16f, 0.18f, b - a + 0.2f);
                CreateCube(route + " Metal Guardrail " + i + " " + edge,
                    rail + Vector3.up * 0.82f, railScale, new Color(0.43f, 0.46f, 0.47f), false);
                if (i % 2 == 0)
                {
                    Vector3 post = axis * a + side * (edge * (roadWidth * 0.72f));
                    CreateCube(route + " Guardrail Support " + i + " " + edge,
                        post + Vector3.up * 0.42f, new Vector3(0.12f, 0.84f, 0.12f),
                        new Color(0.30f, 0.32f, 0.33f), false);
                }
            }
        }

        int delineators = Mathf.Clamp(Mathf.RoundToInt((end - start) / 11f), 4, 64);
        for (int i = 0; i <= delineators; i++)
        {
            float distance = Mathf.Lerp(start + 2f, end - 2f, i / (float)Mathf.Max(1, delineators));
            for (int edge = -1; edge <= 1; edge += 2)
            {
                Vector3 basePosition = axis * distance + side * (edge * (roadWidth * 0.88f));
                CreateCube(route + " Reflective Delineator Post " + i + " " + edge,
                    basePosition + Vector3.up * 0.58f, new Vector3(0.13f, 1.16f, 0.13f),
                    new Color(0.88f, 0.82f, 0.62f), false);
                CreateCube(route + " Red White Reflector " + i + " " + edge,
                    basePosition + Vector3.up * 0.82f,
                    new Vector3(0.16f, 0.22f, 0.16f), i % 2 == 0
                        ? new Color(0.78f, 0.12f, 0.08f) : new Color(0.92f, 0.91f, 0.78f), false);
            }
        }

        // Clearly marked emergency lay-by on the outer shoulder, not a playable service station.
        float laybyDistance = Mathf.Lerp(start, end, 0.58f);
        Vector3 layby = axis * laybyDistance + side * (roadWidth * 1.9f);
        CreateCube(route + " Emergency Layby Asphalt", layby + Vector3.down * 0.38f,
            axis == Vector3.right ? new Vector3(22f, 0.14f, 9f) : new Vector3(9f, 0.14f, 22f),
            new Color(0.17f, 0.18f, 0.18f), true);
        CreateCube(route + " Emergency Layby Border", layby + Vector3.up * 0.04f,
            axis == Vector3.right ? new Vector3(22f, 0.06f, 0.18f) : new Vector3(0.18f, 0.06f, 22f),
            new Color(0.91f, 0.86f, 0.66f), false);
        GameObject sign = new GameObject(route + " Emergency Layby Sign");
        sign.transform.position = layby + side * 5.5f + Vector3.up * 2.2f;
        TextMesh text = sign.AddComponent<TextMesh>();
        text.text = "EMERGENCY\nSTOPPING BAY";
        text.fontSize = 36;
        text.characterSize = 0.07f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = new Color(0.10f, 0.16f, 0.12f);
    }

    private static void BuildPedestrianCrossings(Vector3 axis, Vector3 side, PakistanRouteStop[] stops,
        float start, float end, float roadWidth, string route)
    {
        if (stops == null || stops.Length < 3) return;
        for (int i = 1; i < stops.Length - 1; i++)
        {
            PakistanRouteStop stop = stops[i];
            if (i % 2 != 0 && stop.kind != PakistanSettlementKind.Town) continue;
            float distance = Mathf.Lerp(start, end, i / (float)(stops.Length - 1));
            Vector3 centre = axis * distance;
            string crossing = route + " " + stop.name + " Pedestrian Crossing ";
            // Zebra stripes span the full carriageway; decorative meshes remain collider-free.
            int stripes = 9;
            for (int stripe = 0; stripe < stripes; stripe++)
            {
                float lateral = (stripe - (stripes - 1) * 0.5f) * 0.82f;
                Vector3 position = centre + side * lateral + Vector3.up * 0.035f;
                CreateCube(crossing + "Zebra Stripe " + stripe, position,
                    axis == Vector3.right ? new Vector3(2.8f, 0.035f, 0.48f)
                                          : new Vector3(0.48f, 0.035f, 2.8f),
                    new Color(0.91f, 0.90f, 0.82f), false);
            }
            // Raised refuge island divides the crossing and gives the greybox a visible pedestrian refuge.
            CreateCube(crossing + "Central Refuge", centre + axis * 1.9f + Vector3.up * 0.16f,
                axis == Vector3.right ? new Vector3(1.0f, 0.32f, 2.2f)
                                      : new Vector3(2.2f, 0.32f, 1.0f),
                new Color(0.62f, 0.59f, 0.48f), true);
            for (int edge = -1; edge <= 1; edge += 2)
            {
                Vector3 waiting = centre + side * (edge * (roadWidth * 0.78f));
                CreateCube(crossing + "Pedestrian Waiting Pad " + edge,
                    waiting + Vector3.down * 0.31f,
                    axis == Vector3.right ? new Vector3(4.8f, 0.12f, 3.0f)
                                          : new Vector3(3.0f, 0.12f, 4.8f),
                    new Color(0.48f, 0.46f, 0.40f), true);
                GameObject sign = new GameObject(crossing + "Pedestrian Sign " + edge);
                sign.transform.position = waiting + side * (edge * 2.1f) + Vector3.up * 2.0f;
                TextMesh text = sign.AddComponent<TextMesh>();
                text.text = "PEDESTRIAN\nCROSSING";
                text.fontSize = 30;
                text.characterSize = 0.055f;
                text.anchor = TextAnchor.MiddleCenter;
                text.alignment = TextAlignment.Center;
                text.color = new Color(0.12f, 0.15f, 0.12f);

                if (edge == -1)
                {
                    GameObject pedestrian = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                    pedestrian.name = crossing + " Pedestrian AI";
                    pedestrian.transform.position = waiting + Vector3.up * 0.9f;
                    pedestrian.transform.localScale = new Vector3(0.42f, 0.9f, 0.42f);
                    Collider pedestrianCollider = pedestrian.GetComponent<Collider>();
                    if (pedestrianCollider != null) Object.DestroyImmediate(pedestrianCollider);
                    Renderer pedestrianRenderer = pedestrian.GetComponent<Renderer>();
                    if (pedestrianRenderer != null)
                    {
                        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                        if (shader == null) shader = Shader.Find("Standard");
                        if (shader != null) pedestrianRenderer.sharedMaterial = new Material(shader) { color = new Color(0.22f, 0.34f, 0.58f) };
                    }
                    RegionalPedestrianCrossingAgent agent = pedestrian.AddComponent<RegionalPedestrianCrossingAgent>();
                    agent.Configure(centre - side * (edge * (roadWidth * 0.78f)) + Vector3.up * 0.9f);
                }
            }
        }
    }

    private static void BuildHighwaySignalStops(Vector3 axis, Vector3 side, PakistanRouteStop[] stops,
        float start, float end, float roadWidth, string route)
    {
        if (stops == null || stops.Length < 3) return;
        // Signalized settlement/service approaches: opposing traffic shares one phase.
        for (int i = 1; i < stops.Length - 1; i++)
        {
            PakistanRouteStop stop = stops[i];
            if (i % 2 != 0 && stop.kind != PakistanSettlementKind.Town) continue;
            float distance = Mathf.Lerp(start, end, i / (float)(stops.Length - 1));
            Vector3 centre = axis * distance;
            string group = route.Replace(" ", "-") + "-signal-" + i;
            for (int direction = -1; direction <= 1; direction += 2)
            {
                Vector3 linePosition = centre + axis * (direction * 3.2f) + Vector3.up * 0.68f;
                GameObject stopLine = new GameObject(route + " " + stop.name + " " + (direction > 0 ? "Outbound" : "Inbound") + " Signal Stop Line");
                stopLine.transform.position = linePosition;
                BoxCollider collider = stopLine.AddComponent<BoxCollider>();
                collider.size = axis == Vector3.right
                    ? new Vector3(0.38f, 1.35f, roadWidth * 0.9f)
                    : new Vector3(roadWidth * 0.9f, 1.35f, 0.38f);
                TrafficSignalController signal = stopLine.AddComponent<TrafficSignalController>();
                signal.SetJunctionGroup(group);
                signal.SetApproachId(direction > 0 ? "outbound" : "inbound");
                signal.Configure(16f, 3f, 16f, null, null, null, 0f);
            }
        }
    }

    private static void BuildRoadJunction(string name, Vector3 centre, Vector3 axis, Vector3 side, float roadWidth)
    {
        CreateCube(name + " Junction Apron", centre + Vector3.down * 0.39f,
            new Vector3(roadWidth * 2.1f, 0.16f, roadWidth * 2.1f),
            new Color(0.12f, 0.13f, 0.14f), true);
        for (int i = -1; i <= 1; i++)
        {
            Vector3 mark = centre + side * (i * 2.6f) + axis * (roadWidth * 0.72f) + Vector3.up * 0.02f;
            CreateCube(name + " Give Way Marking " + i, mark,
                axis == Vector3.right ? new Vector3(0.22f, 0.025f, 1.3f) : new Vector3(1.3f, 0.025f, 0.22f),
                new Color(0.91f, 0.88f, 0.78f), false);
        }
        CreateCube(name + " Direction Island", centre + axis * (roadWidth * 0.95f) + Vector3.up * 0.18f,
            new Vector3(roadWidth * 0.35f, 0.35f, 1.8f), new Color(0.72f, 0.68f, 0.54f), false);
    }

    private static void BuildVillageEntryGateway(string villageName, Vector3 centre, Vector3 side, Vector3 roadAxis, string route, int index)
    {
        Vector3 gate = centre + side * 25f;
        Quaternion facing = Quaternion.LookRotation(-roadAxis, Vector3.up);
        GameObject left = CreateCube(route + " " + villageName + " Entry Gate Left", gate - side * 4.8f + Vector3.up * 2.2f,
            new Vector3(0.55f, 4.4f, 0.55f), new Color(0.72f, 0.68f, 0.56f), true);
        GameObject right = CreateCube(route + " " + villageName + " Entry Gate Right", gate + side * 4.8f + Vector3.up * 2.2f,
            new Vector3(0.55f, 4.4f, 0.55f), new Color(0.72f, 0.68f, 0.56f), true);
        GameObject header = CreateCube(route + " " + villageName + " Entry Gate Header", gate + Vector3.up * 4.35f,
            new Vector3(10.2f, 0.65f, 0.7f), new Color(0.08f, 0.22f, 0.16f), false);
        left.transform.rotation = facing;
        right.transform.rotation = facing;
        header.transform.rotation = facing;
        GameObject textObject = new GameObject(route + " " + villageName + " Village Entry Sign");
        textObject.transform.position = gate + Vector3.up * 4.4f + roadAxis * 0.38f;
        textObject.transform.rotation = facing;
        TextMesh text = textObject.AddComponent<TextMesh>();
        text.text = villageName;
        text.fontSize = 48;
        text.characterSize = 0.065f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = new Color(0.96f, 0.92f, 0.77f);
    }

    private static void BuildRoadsideSettlement(PakistanRouteStop stop, Vector3 centre, Vector3 side, Vector3 axis, string route, int index)
    {
        Vector3 plot = centre + side * 17f;
        if (stop.kind == PakistanSettlementKind.VillageBelt)
            BuildVillageEntryGateway(stop.name, centre, side, axis, route, index);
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

        // Sidewalk pedestrians circulate within the settlement frontage, away from traffic lanes.
        for (int pedestrian = 0; pedestrian < 3; pedestrian++)
        {
            Vector3 lane = plot + side * ((pedestrian - 1) * 3.2f) - axis * 4f;
            GameObject walker = new GameObject(route + " " + stop.name + " Sidewalk Pedestrian " + pedestrian);
            walker.transform.position = lane;
            RegionalPedestrianWalker agent = walker.AddComponent<RegionalPedestrianWalker>();
            Color[] clothing = { new Color(0.22f, 0.34f, 0.55f), new Color(0.48f, 0.29f, 0.18f), new Color(0.28f, 0.42f, 0.31f) };
            agent.Configure(lane - axis * 5f, lane + axis * 5f, 0.65f + pedestrian * 0.12f, clothing[pedestrian]);
        }
    }


    private static void BuildRoadsideServiceStop(PakistanRouteStop stop, Vector3 centre, Vector3 side, Vector3 roadAxis, string route, int index)
    {
        Vector3 forecourt = centre - side * 15f;
        string prefix = route + " " + stop.name + " Service Area ";
        CreateCube(prefix + "Paved Parking Apron", forecourt + Vector3.down * 0.42f,
            new Vector3(22f, 0.14f, 18f), new Color(0.25f, 0.26f, 0.25f), true);

        // A small dhaba/shop cluster with a shaded seating canopy.
        GameObject dhaba = CreateCube(prefix + "DHABA Building", forecourt + side * 5f + Vector3.up * 2f,
            new Vector3(10f, 4f, 7f), new Color(0.62f, 0.43f, 0.25f), true);
        RegionalDhabaBusinessManager dhabaBusiness = dhaba.AddComponent<RegionalDhabaBusinessManager>();
        dhabaBusiness.Configure(route + "_" + stop.name);
        CreateCube(prefix + "Dhaba Awning", dhaba.transform.position + Vector3.up * 2.2f - roadAxis * 1.2f,
            new Vector3(11.5f, 0.22f, 4f), new Color(0.63f, 0.12f, 0.08f), false);
        CreateCube(prefix + "Dhaba Counter", forecourt + side * 5f - roadAxis * 3.2f + Vector3.up * 1f,
            new Vector3(5.5f, 1.4f, 0.8f), new Color(0.31f, 0.22f, 0.15f), false);
        CreateCube(prefix + "Dhaba Serving Shelf", forecourt + side * 5f - roadAxis * 3.2f + Vector3.up * 1.82f,
            new Vector3(5.8f, 0.12f, 1.0f), new Color(0.46f, 0.32f, 0.20f), false);
        GameObject cookingStove = CreateCube(prefix + "Dhaba Cooking Stove", forecourt + side * 5f + roadAxis * 0.8f + Vector3.up * 0.62f,
            new Vector3(2.3f, 1.15f, 1.6f), new Color(0.18f, 0.19f, 0.19f), true);
        GameObject cookingPot = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cookingPot.name = prefix + "Cooking Pot";
        cookingPot.transform.position = forecourt + side * 5f + roadAxis * 0.8f + Vector3.up * 1.35f;
        cookingPot.transform.localScale = new Vector3(0.62f, 0.36f, 0.62f);
        Collider potCollider = cookingPot.GetComponent<Collider>();
        if (potCollider != null) Object.DestroyImmediate(potCollider);
        RegionalDhabaCookingVisuals cookingVisuals = cookingStove.AddComponent<RegionalDhabaCookingVisuals>();
        cookingVisuals.Configure(cookingPot.transform);
        CreateCube(prefix + "Menu Board", forecourt + side * 5f - roadAxis * 4.5f + Vector3.up * 3.3f,
            new Vector3(3.4f, 1.1f, 0.12f), new Color(0.12f, 0.17f, 0.13f), false);

        for (int seat = -1; seat <= 1; seat++)
        {
            CreateCube(prefix + "Outdoor Bench " + seat, forecourt - side * 3f + roadAxis * (seat * 4f) + Vector3.up * 0.55f,
                new Vector3(2.6f, 0.16f, 0.55f), new Color(0.35f, 0.23f, 0.13f), false);
            CreateCube(prefix + "Bench Legs " + seat, forecourt - side * 3f + roadAxis * (seat * 4f) + Vector3.up * 0.27f,
                new Vector3(0.12f, 0.55f, 0.12f), new Color(0.16f, 0.16f, 0.15f), false);
        }

        // Three outdoor dhaba dining tables with stools and seated customers.
        for (int table = 0; table < 3; table++)
        {
            Vector3 dining = forecourt - side * 4.8f + roadAxis * ((table - 1) * 3.5f);
            GameObject tableServiceZone = new GameObject(prefix + "Table Service Zone " + table);
            tableServiceZone.transform.position = dining + Vector3.up * 1.15f;
            BoxCollider tableServiceTrigger = tableServiceZone.AddComponent<BoxCollider>();
            tableServiceTrigger.isTrigger = true;
            tableServiceTrigger.size = new Vector3(3.2f, 2.6f, 2.8f);
            RegionalDhabaTableService tableService = tableServiceZone.AddComponent<RegionalDhabaTableService>();
            tableService.Configure(stop.name + " Dhaba Table " + (table + 1), 120, 350);
            tableService.BindBusiness(dhabaBusiness);
            CreateCube(prefix + "Dining Table " + table, dining + Vector3.up * 0.92f,
                new Vector3(2.0f, 0.14f, 1.35f), new Color(0.36f, 0.23f, 0.14f), false);
            CreateCube(prefix + "Table Serving Mat " + table, dining + Vector3.up * 1.01f,
                new Vector3(1.55f, 0.025f, 0.92f), new Color(0.68f, 0.57f, 0.39f), false);
            GameObject plate = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            plate.name = prefix + "Meal Plate " + table;
            plate.transform.position = dining + new Vector3(-0.35f, 1.12f, 0f);
            plate.transform.localScale = new Vector3(0.38f, 0.045f, 0.38f);
            Collider plateCollider = plate.GetComponent<Collider>();
            if (plateCollider != null) Object.DestroyImmediate(plateCollider);
            plate.SetActive(false); // Food appears only after a paid table order is delivered.
            GameObject teaGlass = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            teaGlass.name = prefix + "Chai Glass " + table;
            teaGlass.transform.position = dining + new Vector3(0.42f, 1.18f, 0.12f);
            teaGlass.transform.localScale = new Vector3(0.12f, 0.16f, 0.12f);
            Collider teaCollider = teaGlass.GetComponent<Collider>();
            if (teaCollider != null) Object.DestroyImmediate(teaCollider);
            teaGlass.SetActive(false); // Avoid showing unpurchased food on empty tables.
            for (int seat = -1; seat <= 1; seat += 2)
            {
                Vector3 chair = dining + side * (seat * 1.25f);
                CreateCube(prefix + "Dining Stool " + table + " " + seat, chair + Vector3.up * 0.42f,
                    new Vector3(0.65f, 0.12f, 0.65f), new Color(0.24f, 0.19f, 0.14f), false);
                GameObject customer = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                customer.name = prefix + "Seated Dhaba Customer " + table + " " + seat;
                customer.transform.position = chair + Vector3.up * 0.95f - side * (seat * 0.08f);
                customer.transform.localScale = new Vector3(0.48f, 0.72f, 0.43f);
                customer.transform.rotation = Quaternion.LookRotation(-side * seat, Vector3.up);
                Collider customerCollider = customer.GetComponent<Collider>();
                if (customerCollider != null) Object.DestroyImmediate(customerCollider);
                Renderer customerRenderer = customer.GetComponent<Renderer>();
                if (customerRenderer != null)
                {
                    Shader customerShader = Shader.Find("Universal Render Pipeline/Lit");
                    if (customerShader == null) customerShader = Shader.Find("Standard");
                    if (customerShader != null) customerRenderer.sharedMaterial = new Material(customerShader)
                        { color = (table + seat) % 2 == 0 ? new Color(0.23f, 0.34f, 0.48f) : new Color(0.48f, 0.27f, 0.17f) };
                }
                GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                head.name = "Head";
                head.transform.SetParent(customer.transform, false);
                head.transform.localPosition = new Vector3(0f, 0.83f, 0f);
                head.transform.localScale = new Vector3(0.48f, 0.48f, 0.46f);
                Collider headCollider = head.GetComponent<Collider>();
                if (headCollider != null) Object.DestroyImmediate(headCollider);
                GameObject arm = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                arm.name = "Eating Arm";
                arm.transform.SetParent(customer.transform, false);
                arm.transform.localPosition = new Vector3(0.36f, 0.12f, 0.08f);
                arm.transform.localScale = new Vector3(0.15f, 0.37f, 0.15f);
                Collider armCollider = arm.GetComponent<Collider>();
                if (armCollider != null) Object.DestroyImmediate(armCollider);
                GameObject restingArm = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                restingArm.name = "Resting Arm";
                restingArm.transform.SetParent(customer.transform, false);
                restingArm.transform.localPosition = new Vector3(-0.36f, 0.12f, 0.08f);
                restingArm.transform.localScale = new Vector3(0.15f, 0.37f, 0.15f);
                Collider restingArmCollider = restingArm.GetComponent<Collider>();
                if (restingArmCollider != null) Object.DestroyImmediate(restingArmCollider);
                GameObject leftLeg = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                leftLeg.name = "Left Leg";
                leftLeg.transform.SetParent(customer.transform, false);
                leftLeg.transform.localPosition = new Vector3(-0.16f, -0.48f, 0.08f);
                leftLeg.transform.localScale = new Vector3(0.16f, 0.34f, 0.17f);
                Collider leftLegCollider = leftLeg.GetComponent<Collider>();
                if (leftLegCollider != null) Object.DestroyImmediate(leftLegCollider);
                GameObject rightLeg = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                rightLeg.name = "Right Leg";
                rightLeg.transform.SetParent(customer.transform, false);
                rightLeg.transform.localPosition = new Vector3(0.16f, -0.48f, 0.08f);
                rightLeg.transform.localScale = new Vector3(0.16f, 0.34f, 0.17f);
                Collider rightLegCollider = rightLeg.GetComponent<Collider>();
                if (rightLegCollider != null) Object.DestroyImmediate(rightLegCollider);
                Material outfitMaterial = customerRenderer != null ? customerRenderer.sharedMaterial : null;
                if (outfitMaterial != null)
                {
                    Renderer restingRenderer = restingArm.GetComponent<Renderer>();
                    Renderer leftLegRenderer = leftLeg.GetComponent<Renderer>();
                    Renderer rightLegRenderer = rightLeg.GetComponent<Renderer>();
                    if (restingRenderer != null) restingRenderer.sharedMaterial = outfitMaterial;
                    if (leftLegRenderer != null) leftLegRenderer.sharedMaterial = outfitMaterial;
                    if (rightLegRenderer != null) rightLegRenderer.sharedMaterial = outfitMaterial;
                }
                RegionalDhabaCustomerAnimation customerRoutine = customer.AddComponent<RegionalDhabaCustomerAnimation>();
                Vector3 seatPosition = chair + Vector3.up * 0.95f - side * (seat * 0.08f);
                Vector3 entryPosition = forecourt - side * 8.5f + roadAxis * ((table - 1) * 3.5f) + Vector3.up * 0.95f;
                customerRoutine.Configure(entryPosition, seatPosition, 0.85f + table * 0.12f, 14f + table * 4f);
            }
        }

        // Counter staff is a distinct animated greybox from the customer seating.
        GameObject dhabaWorker = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        dhabaWorker.name = prefix + "Dhaba Counter Worker";
        Vector3 workerCounter = forecourt + side * 5f - roadAxis * 3.2f + Vector3.up * 0.95f;
        dhabaWorker.transform.position = workerCounter;
        dhabaWorker.transform.localScale = new Vector3(0.48f, 0.9f, 0.48f);
        Collider workerCollider = dhabaWorker.GetComponent<Collider>();
        if (workerCollider != null) Object.DestroyImmediate(workerCollider);
        GameObject servingArm = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        servingArm.name = "Serving Arm";
        servingArm.transform.SetParent(dhabaWorker.transform, false);
        servingArm.transform.localPosition = new Vector3(0.36f, 0.22f, 0.04f);
        servingArm.transform.localScale = new Vector3(0.14f, 0.42f, 0.14f);
        Collider servingArmCollider = servingArm.GetComponent<Collider>();
        if (servingArmCollider != null) Object.DestroyImmediate(servingArmCollider);
        GameObject servingTray = CreateCube(prefix + "Worker Serving Tray", workerCounter + Vector3.up * 0.65f,
            new Vector3(0.72f, 0.06f, 0.48f), new Color(0.48f, 0.43f, 0.34f), false);
        servingTray.name = "Serving Tray";
        servingTray.transform.SetParent(dhabaWorker.transform, true);
        servingTray.transform.localPosition = new Vector3(0.42f, 0.25f, 0.12f);
        servingTray.transform.localScale = new Vector3(0.72f, 0.06f, 0.48f);
        GameObject trayChai = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trayChai.name = "Tray Chai Glass";
        trayChai.transform.SetParent(servingTray.transform, false);
        trayChai.transform.localPosition = new Vector3(-0.16f, 0.16f, 0f);
        trayChai.transform.localScale = new Vector3(0.11f, 0.16f, 0.11f);
        Collider trayChaiCollider = trayChai.GetComponent<Collider>();
        if (trayChaiCollider != null) Object.DestroyImmediate(trayChaiCollider);
        GameObject trayMeal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trayMeal.name = "Tray Meal Plate";
        trayMeal.transform.SetParent(servingTray.transform, false);
        trayMeal.transform.localPosition = new Vector3(0.14f, 0.09f, 0f);
        trayMeal.transform.localScale = new Vector3(0.26f, 0.035f, 0.26f);
        Collider trayMealCollider = trayMeal.GetComponent<Collider>();
        if (trayMealCollider != null) Object.DestroyImmediate(trayMealCollider);
        trayChai.SetActive(false);
        trayMeal.SetActive(false);
        RegionalDhabaWorkerAnimation workerRoutine = dhabaWorker.AddComponent<RegionalDhabaWorkerAnimation>();
        Vector3[] servingPoints = new Vector3[3];
        for (int tableIndex = 0; tableIndex < servingPoints.Length; tableIndex++)
        {
            Vector3 diningPoint = forecourt - side * 4.8f + roadAxis * ((tableIndex - 1) * 3.5f);
            servingPoints[tableIndex] = diningPoint + side * 2.0f + Vector3.up * 0.95f;
        }
        workerRoutine.Configure(workerCounter, servingPoints);
        workerRoutine.BindKitchen(cookingVisuals);
        for (int tableIndex = 0; tableIndex < servingPoints.Length; tableIndex++)
        {
            GameObject tableZone = GameObject.Find(prefix + "Table Service Zone " + tableIndex);
            if (tableZone == null) continue;
            RegionalDhabaTableService tableService = tableZone.GetComponent<RegionalDhabaTableService>();
            if (tableService != null) tableService.BindWaiter(workerRoutine, tableIndex);
        }

        // A simple covered bus stop and waiting pad, kept separate from the road.
        Vector3 bus = forecourt + side * 11f;
        CreateCube(prefix + "Bus Stop Waiting Pad", bus + Vector3.down * 0.35f,
            new Vector3(7f, 0.12f, 5f), new Color(0.48f, 0.46f, 0.40f), true);
        CreateCube(prefix + "Bus Shelter Roof", bus + Vector3.up * 2.6f,
            new Vector3(7.5f, 0.25f, 5.5f), new Color(0.12f, 0.18f, 0.20f), false);
        for (int post = -1; post <= 1; post += 2)
            CreateCube(prefix + "Bus Shelter Post " + post, bus + new Vector3(post * 3.2f, 1.3f, 2.2f),
                new Vector3(0.16f, 2.6f, 0.16f), new Color(0.24f, 0.26f, 0.27f), false);
        CreateCube(prefix + "Bus Shelter Bench", bus + new Vector3(0f, 0.62f, 1.65f),
            new Vector3(4.8f, 0.16f, 0.55f), new Color(0.35f, 0.25f, 0.16f), false);
        GameObject passengerZone = new GameObject(prefix + "Passenger Boarding Zone");
        passengerZone.transform.position = bus + Vector3.up * 1.1f;
        BoxCollider passengerTrigger = passengerZone.AddComponent<BoxCollider>();
        passengerTrigger.isTrigger = true;
        passengerTrigger.size = new Vector3(13f, 3f, 10f);
        BusPassengerStop passengerStop = passengerZone.AddComponent<BusPassengerStop>();
        passengerStop.Configure(stop.name + " Bus Stop", 4, 8);

        // Small customer/staff footfall loops between the dhaba counter and shelter walkway.
        for (int pedestrian = 0; pedestrian < 2; pedestrian++)
        {
            Vector3 lane = forecourt + side * (7f + pedestrian * 2.4f) - roadAxis * 1.5f;
            GameObject walker = new GameObject(prefix + "Service Customer Pedestrian " + pedestrian);
            walker.transform.position = lane;
            RegionalPedestrianWalker agent = walker.AddComponent<RegionalPedestrianWalker>();
            agent.Configure(lane - roadAxis * 3.5f, lane + roadAxis * 3.5f, 0.7f + pedestrian * 0.15f,
                pedestrian == 0 ? new Color(0.52f, 0.28f, 0.18f) : new Color(0.18f, 0.35f, 0.48f));
        }

        // Functional refuelling trigger with visual pump hardware.
        GameObject fuelRoot = new GameObject(prefix + "Functional Petrol Station");
        fuelRoot.transform.position = forecourt - side * 7f;
        PetrolStation station = fuelRoot.AddComponent<PetrolStation>();
        station.Configure(stop.name + " Highway Fuel", 280);
        BoxCollider fuelZone = fuelRoot.GetComponent<BoxCollider>();
        if (fuelZone == null) fuelZone = fuelRoot.AddComponent<BoxCollider>();
        fuelZone.isTrigger = true;
        fuelZone.size = new Vector3(15f, 3f, 13f);
        CreateCube(prefix + "Fuel Canopy", fuelRoot.transform.position + Vector3.up * 4.1f,
            new Vector3(15f, 0.35f, 13f), new Color(0.78f, 0.78f, 0.72f), false);
        for (int pump = -1; pump <= 1; pump++)
        {
            Vector3 pumpPosition = fuelRoot.transform.position + new Vector3(pump * 4.4f, 0.85f, 0f);
            CreateCube(prefix + "Fuel Dispenser " + pump, pumpPosition,
                new Vector3(1.15f, 1.7f, 0.9f), new Color(0.82f, 0.83f, 0.78f), false);
            CreateCube(prefix + "Fuel Dispenser Screen " + pump, pumpPosition + Vector3.up * 0.35f + Vector3.forward * 0.47f,
                new Vector3(0.68f, 0.34f, 0.035f), new Color(0.06f, 0.12f, 0.15f), false);
            CreateCube(prefix + "Fuel Hose " + pump, pumpPosition + Vector3.right * 0.72f + Vector3.up * 0.05f,
                new Vector3(0.08f, 1.15f, 0.08f), new Color(0.08f, 0.08f, 0.08f), false);
        }

        // Runtime food counter: trigger is separate from the solid building shell.
        GameObject dhabaZone = new GameObject(prefix + "Dhaba Customer Trigger");
        dhabaZone.transform.position = dhaba.transform.position + roadAxis * 5.2f + Vector3.up * 1.1f;
        dhabaZone.transform.SetParent(dhaba.transform, true);
        BoxCollider dhabaTrigger = dhabaZone.AddComponent<BoxCollider>();
        dhabaTrigger.isTrigger = true;
        dhabaTrigger.size = new Vector3(12f, 3f, 5f);
        RoadsideDhaba dhabaService = dhabaZone.AddComponent<RoadsideDhaba>();
        dhabaService.Configure(stop.name + " Highway Dhaba", 120, 350);

        // Roadside kiosk with a staffed counter and a separate interaction trigger.
        Vector3 kioskPosition = forecourt + side * 1.5f + roadAxis * 7.5f;
        CreateCube(prefix + "Kiosk Counter", kioskPosition + Vector3.up * 0.72f,
            new Vector3(3.8f, 1.35f, 1.25f), new Color(0.34f, 0.22f, 0.13f), true);
        CreateCube(prefix + "Kiosk Roof", kioskPosition + Vector3.up * 2.35f,
            new Vector3(4.4f, 0.18f, 2.5f), new Color(0.12f, 0.28f, 0.22f), false);
        for (int post = -1; post <= 1; post += 2)
            CreateCube(prefix + "Kiosk Support " + post, kioskPosition + new Vector3(post * 2f, 1.15f, 0f),
                new Vector3(0.12f, 2.3f, 0.12f), new Color(0.28f, 0.29f, 0.27f), false);
        CreateCube(prefix + "Kiosk Cold Drinks Display", kioskPosition + new Vector3(1.15f, 1.35f, -0.35f),
            new Vector3(0.75f, 1.1f, 0.65f), new Color(0.22f, 0.48f, 0.58f), false);
        GameObject vendor = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        vendor.name = prefix + "Kiosk Shopkeeper Greybox";
        vendor.transform.position = kioskPosition + new Vector3(0f, 1.05f, 0.8f);
        vendor.transform.localScale = new Vector3(0.48f, 0.95f, 0.48f);
        vendor.AddComponent<RegionalVendorIdleAnimation>();
        Collider vendorCollider = vendor.GetComponent<Collider>();
        if (vendorCollider != null) Object.DestroyImmediate(vendorCollider);
        Renderer vendorRenderer = vendor.GetComponent<Renderer>();
        if (vendorRenderer != null)
        {
            Shader vendorShader = Shader.Find("Universal Render Pipeline/Lit");
            if (vendorShader == null) vendorShader = Shader.Find("Standard");
            if (vendorShader != null) vendorRenderer.sharedMaterial = new Material(vendorShader) { color = new Color(0.45f, 0.28f, 0.18f) };
        }
        GameObject vendorZone = new GameObject(prefix + "Kiosk Purchase Trigger");
        vendorZone.transform.position = kioskPosition + new Vector3(0f, 1f, 2.3f);
        BoxCollider vendorTrigger = vendorZone.AddComponent<BoxCollider>();
        vendorTrigger.isTrigger = true;
        vendorTrigger.size = new Vector3(5.5f, 3f, 4f);
        RegionalRoadsideVendor vendorService = vendorZone.AddComponent<RegionalRoadsideVendor>();
        vendorService.Configure(stop.name + " Roadside Kiosk");

        GameObject sign = new GameObject(prefix + "Sign");
        sign.transform.position = bus + Vector3.up * 4.2f - roadAxis * 2.8f;
        TextMesh text = sign.AddComponent<TextMesh>();
        text.text = stop.name + "\\nDHABA  •  BUS STOP";
        text.fontSize = 42;
        text.characterSize = 0.075f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = new Color(0.12f, 0.10f, 0.07f);
    }

    private static void BuildDestinationSign(PakistanRouteStop stop, Vector3 position, Vector3 side, Vector3 roadAxis, string route, int index)
    {
        Vector3 signPosition = position + side * 9f + Vector3.up * 3.2f;
        CreateCube(route + " Sign Post " + index, signPosition + Vector3.down * 1.4f,
            new Vector3(0.18f, 2.8f, 0.18f), new Color(0.36f, 0.37f, 0.34f), false);
        GameObject panel = CreateCube(route + " Sign Panel " + index, signPosition,
            new Vector3(4.8f, 1.1f, 0.18f), SignFace, false);
        Quaternion facing = Quaternion.LookRotation(-roadAxis, Vector3.up);
        panel.transform.rotation = facing;
        GameObject label = new GameObject(route + " Road Sign Text " + stop.name);
        label.transform.position = signPosition + (-roadAxis) * 0.12f;
        label.transform.rotation = facing;
        TextMesh text = label.AddComponent<TextMesh>();
        text.text = stop.name;
        text.fontSize = 54;
        text.characterSize = 0.055f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = SignText;
    }

    private static GameObject CreateCube(string name, Vector3 position, Vector3 scale, Color color, bool collider)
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
        return item;
    }
}

#endif
