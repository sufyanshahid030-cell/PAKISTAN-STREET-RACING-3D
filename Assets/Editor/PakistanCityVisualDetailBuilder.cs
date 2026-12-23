#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Adds a consistent visual-detail pass to all nine city greyboxes.
/// These are procedural placeholders; production photogrammetry/PBR asset packs
/// and surveyed placement still replace them before release.
/// </summary>
public static class PakistanCityVisualDetailBuilder
{
    private static Material asphaltMarking;
    private static Material concrete;
    private static Material lampMaterial;
    private static Material foliage;
    private static Material trunk;
    private static Material lampGlow;
    private static Material asphaltSurface;
    private static Material signalHousing;
    private static Material signalPole;
    private static readonly Dictionary<string, Material> MaterialCache = new Dictionary<string, Material>();

    public static void BuildCity(PakistanStreetRacing.PakistanCityDefinition city)
    {
        if (city == null) return;
        asphaltMarking = MakeMaterial("PSR Road Marking", new Color(0.88f, 0.82f, 0.58f), 0.05f);
        concrete = MakeMaterial("PSR Sidewalk Concrete", new Color(0.43f, 0.43f, 0.40f), 0.05f);
        lampMaterial = MakeMaterial("PSR Street Lamp Metal", new Color(0.12f, 0.14f, 0.15f), 0.72f);
        foliage = MakeMaterial("PSR Tree Foliage", new Color(0.13f, 0.29f, 0.16f), 0.02f);
        trunk = MakeMaterial("PSR Tree Trunk", new Color(0.27f, 0.18f, 0.11f), 0f);
        lampGlow = MakeEmissiveMaterial("PSR Warm Lamp Emission", new Color(1f, 0.72f, 0.38f));
        asphaltSurface = LoadOrCreateAsphaltMaterial();

        float half = city.worldSize * 0.5f;
        float roadHalf = city.roadWidth * 1.45f * 0.5f;
        ApplyRoadSurfaceMaterials();
        BuildArterialMarkings(city, half, roadHalf);
        BuildIntersectionMarkings(city, roadHalf);
        BuildTrafficSignals(city, roadHalf);
        BuildStreetFurniture(city, half, roadHalf);
        BuildDistrictWayfindingSigns(city, roadHalf);
        BuildPerimeterGreenery(city, half);
        BuildBuildingFacadeDetails(city);
    }

    private static void ApplyRoadSurfaceMaterials()
    {
        GameObject[] objects = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        for (int i = 0; i < objects.Length; i++)
        {
            GameObject road = objects[i];
            if (road == null || !(road.name.StartsWith("Primary ") || road.name.Contains(" District Road ")))
                continue;
            Renderer renderer = road.GetComponent<Renderer>();
            if (renderer == null) continue;
            renderer.sharedMaterial = asphaltSurface;
            Vector2 tiling = road.transform.localScale.x > road.transform.localScale.z
                ? new Vector2(75f, 3f) : new Vector2(3f, 75f);
            MaterialPropertyBlock properties = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(properties);
            Vector4 textureTransform = new Vector4(tiling.x, tiling.y, 0f, 0f);
            properties.SetVector("_BaseMap_ST", textureTransform);
            properties.SetVector("_MainTex_ST", textureTransform);
            renderer.SetPropertyBlock(properties);
            GameObjectUtility.SetStaticEditorFlags(road,
                StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
        }
    }

    private static Material LoadOrCreateAsphaltMaterial()
    {
        const string folder = "Assets/Art/Generated";
        const string texturePath = folder + "/PSR_Asphalt_Albedo.asset";
        const string materialPath = folder + "/PSR_Asphalt_Surface.mat";
        if (!AssetDatabase.IsValidFolder("Assets/Art")) AssetDatabase.CreateFolder("Assets", "Art");
        if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets/Art", "Generated");

        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        if (texture == null)
        {
            const int resolution = 256;
            texture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, true, true);
            texture.name = "PSR Asphalt Fine Aggregate";
            texture.wrapMode = TextureWrapMode.Repeat;
            texture.filterMode = FilterMode.Trilinear;
            texture.anisoLevel = 8;
            Color32[] pixels = new Color32[resolution * resolution];
            for (int y = 0; y < resolution; y++)
            for (int x = 0; x < resolution; x++)
            {
                uint hash = (uint)x * 374761393u + (uint)y * 668265263u;
                hash = (hash ^ (hash >> 13)) * 1274126177u;
                hash ^= hash >> 16;
                int grain = (int)(hash & 15u) - 7;
                int aggregate = ((hash >> 8) & 31u) == 0u ? -13 : 0;
                byte value = (byte)Mathf.Clamp(48 + grain + aggregate, 20, 72);
                pixels[y * resolution + x] = new Color32(value, (byte)(value + 1), (byte)(value + 2), 255);
            }
            texture.SetPixels32(pixels);
            texture.Apply(true, false);
            AssetDatabase.CreateAsset(texture, texturePath);
        }

        Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) return MakeMaterial("PSR Asphalt Fallback", new Color(0.12f, 0.13f, 0.14f), 0.02f);
            material = new Material(shader);
            material.name = "PSR Asphalt Surface";
            material.color = Color.white;
            material.mainTexture = texture;
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.02f);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.12f);
            AssetDatabase.CreateAsset(material, materialPath);
        }
        return material;
    }

    private static void BuildArterialMarkings(PakistanStreetRacing.PakistanCityDefinition city, float half, float roadHalf)
    {
        float y = -0.425f;
        // Dashed centre lines on the two principal roads.
        for (float z = -half + 14f; z < half - 8f; z += 16f)
            Cube("Road Marking - NS", new Vector3(0f, y, z), new Vector3(0.22f, 0.025f, 7f), asphaltMarking);
        for (float x = -half + 14f; x < half - 8f; x += 16f)
            Cube("Road Marking - EW", new Vector3(x, y, 0f), new Vector3(7f, 0.025f, 0.22f), asphaltMarking);

        // Raised sidewalks along the outside edges of the main cross roads.
        float sidewalkWidth = 2.1f;
        for (int side = -1; side <= 1; side += 2)
        {
            Cube("Arterial Sidewalk NS", new Vector3(side * (roadHalf + sidewalkWidth * 0.5f), -0.36f, 0f),
                new Vector3(sidewalkWidth, 0.22f, city.worldSize), concrete);
            Cube("Arterial Sidewalk EW", new Vector3(0f, -0.34f, side * (roadHalf + sidewalkWidth * 0.5f)),
                new Vector3(city.worldSize, 0.22f, sidewalkWidth), concrete);
        }
    }

    private static void BuildIntersectionMarkings(PakistanStreetRacing.PakistanCityDefinition city, float roadHalf)
    {
        float y = -0.405f;
        float crossingWidth = Mathf.Max(5f, city.roadWidth * 0.62f);
        float stripeDepth = 0.72f;
        float gap = 0.62f;
        float start = roadHalf + 1.5f;
        for (int side = -1; side <= 1; side += 2)
        {
            for (int stripe = 0; stripe < 7; stripe++)
            {
                float z = side * (start + stripe * (stripeDepth + gap));
                Cube("Zebra Crossing NS", new Vector3(0f, y, z),
                    new Vector3(crossingWidth, 0.035f, stripeDepth), asphaltMarking);
                float x = side * (start + stripe * (stripeDepth + gap));
                Cube("Zebra Crossing EW", new Vector3(x, y, 0f),
                    new Vector3(stripeDepth, 0.035f, crossingWidth), asphaltMarking);
            }
            float stopOffset = roadHalf + 1.1f;
            Cube("Arterial Stop Line NS", new Vector3(0f, y, side * stopOffset),
                new Vector3(crossingWidth + 2f, 0.035f, 0.32f), asphaltMarking);
            Cube("Arterial Stop Line EW", new Vector3(side * stopOffset, y, 0f),
                new Vector3(0.32f, 0.035f, crossingWidth + 2f), asphaltMarking);
        }
    }

    private static void BuildTrafficSignals(PakistanStreetRacing.PakistanCityDefinition city, float roadHalf)
    {
        signalHousing = MakeMaterial("PSR Traffic Signal Housing", new Color(0.055f, 0.065f, 0.07f), 0.72f);
        signalPole = MakeMaterial("PSR Traffic Signal Pole", new Color(0.16f, 0.17f, 0.18f), 0.78f);
        Material red = MakeEmissiveMaterial("PSR Traffic Signal Red", new Color(1f, 0.025f, 0.012f));
        Material yellow = MakeEmissiveMaterial("PSR Traffic Signal Yellow", new Color(1f, 0.58f, 0.015f));
        Material green = MakeEmissiveMaterial("PSR Traffic Signal Green", new Color(0.02f, 0.95f, 0.12f));
        float stopOffset = Mathf.Max(2f, roadHalf - 1.2f);
        float poleOffset = roadHalf + 2.3f;
        float laneWidth = city.roadWidth * 0.72f;

        // Two opposing approaches share a phase; cross traffic starts red while they pass.
        BuildTrafficSignalApproach("Northbound", new Vector3(0f, 0f, -stopOffset),
            new Vector3(laneWidth, 1.2f, 0.42f), new Vector3(-poleOffset, 0f, -stopOffset), 0f, red, yellow, green);
        BuildTrafficSignalApproach("Southbound", new Vector3(0f, 0f, stopOffset),
            new Vector3(laneWidth, 1.2f, 0.42f), new Vector3(poleOffset, 0f, stopOffset), 0f, red, yellow, green);
        BuildTrafficSignalApproach("Eastbound", new Vector3(-stopOffset, 0f, 0f),
            new Vector3(0.42f, 1.2f, laneWidth), new Vector3(-stopOffset, 0f, poleOffset), 15f, red, yellow, green);
        BuildTrafficSignalApproach("Westbound", new Vector3(stopOffset, 0f, 0f),
            new Vector3(0.42f, 1.2f, laneWidth), new Vector3(stopOffset, 0f, -poleOffset), 15f, red, yellow, green);
    }

    private static void BuildTrafficSignalApproach(string approach, Vector3 stopPosition, Vector3 stopColliderSize,
        Vector3 polePosition, float phaseOffset, Material red, Material yellow, Material green)
    {
        GameObject stopLine = new GameObject("Traffic Signal Stop Line - " + approach);
        stopLine.transform.position = stopPosition + Vector3.up * 0.6f;
        BoxCollider detection = stopLine.AddComponent<BoxCollider>();
        detection.size = stopColliderSize;
        detection.isTrigger = false;
        TrafficSignalController controller = stopLine.AddComponent<TrafficSignalController>();
        controller.SetJunctionGroup("city-central-arterial");

        GameObject pole = new GameObject("Traffic Signal Pole - " + approach);
        pole.transform.position = polePosition;
        Cylinder(pole.transform, "Signal Support Pole", new Vector3(0f, 2.2f, 0f),
            new Vector3(0.16f, 2.2f, 0.16f), signalPole);
        CubeChild(pole.transform, "Signal Head Housing", new Vector3(0f, 4.15f, 0f),
            new Vector3(0.78f, 2.15f, 0.48f), signalHousing);

        GameObject redLamp = CreateSignalLamp(pole.transform, "Red Signal Lamp", new Vector3(0f, 4.78f, -0.255f), red);
        GameObject yellowLamp = CreateSignalLamp(pole.transform, "Yellow Signal Lamp", new Vector3(0f, 4.15f, -0.255f), yellow);
        GameObject greenLamp = CreateSignalLamp(pole.transform, "Green Signal Lamp", new Vector3(0f, 3.52f, -0.255f), green);
        controller.Configure(12f, 3f, 12f, greenLamp, yellowLamp, redLamp, phaseOffset);
    }

    private static GameObject CreateSignalLamp(Transform parent, string name, Vector3 localPosition, Material material)
    {
        GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        lamp.name = name;
        lamp.transform.SetParent(parent, false);
        lamp.transform.localPosition = localPosition;
        lamp.transform.localScale = Vector3.one * 0.38f;
        Renderer renderer = lamp.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
        PrepareDecorative(lamp);
        return lamp;
    }

    private static void BuildDistrictWayfindingSigns(PakistanStreetRacing.PakistanCityDefinition city, float roadHalf)
    {
        if (city.districts == null || city.districts.Length == 0) return;
        float offset = roadHalf + 6.8f;
        float half = city.worldSize * 0.5f;
        for (int i = 0; i < 4; i++)
        {
            string district = city.districts[i % city.districts.Length];
            Vector3 position = i == 0 ? new Vector3(-offset, 0f, -offset) :
                i == 1 ? new Vector3(offset, 0f, -offset) :
                i == 2 ? new Vector3(-offset, 0f, offset) : new Vector3(offset, 0f, offset);
            position.x = Mathf.Clamp(position.x, -half + 8f, half - 8f);
            position.z = Mathf.Clamp(position.z, -half + 8f, half - 8f);
            BuildWayfindingSign(city.displayName + " | " + district, position, i);
        }
    }

    private static void BuildWayfindingSign(string label, Vector3 position, int index)
    {
        GameObject root = new GameObject("District Wayfinding Sign - " + index);
        root.transform.position = position;
        Material post = MakeMaterial("PSR Wayfinding Sign Post", new Color(0.12f, 0.14f, 0.15f), 0.68f);
        Material board = MakeMaterial("PSR Wayfinding Sign Board", new Color(0.035f, 0.19f, 0.24f), 0.32f);
        Material border = MakeMaterial("PSR Wayfinding Sign Border", new Color(0.86f, 0.78f, 0.49f), 0.25f);
        Cylinder(root.transform, "Sign Support Left", new Vector3(-1.55f, 1.8f, 0f), new Vector3(0.10f, 1.8f, 0.10f), post);
        Cylinder(root.transform, "Sign Support Right", new Vector3(1.55f, 1.8f, 0f), new Vector3(0.10f, 1.8f, 0.10f), post);
        CubeChild(root.transform, "Sign Board Back", new Vector3(0f, 3.35f, 0f), new Vector3(3.45f, 1.05f, 0.16f), board);
        CubeChild(root.transform, "Sign Board Top Border", new Vector3(0f, 3.90f, -0.09f), new Vector3(3.55f, 0.07f, 0.035f), border);
        CubeChild(root.transform, "Sign Board Bottom Border", new Vector3(0f, 2.80f, -0.09f), new Vector3(3.55f, 0.07f, 0.035f), border);
        GameObject textObject = new GameObject("District Sign Text");
        textObject.transform.SetParent(root.transform, false);
        textObject.transform.localPosition = new Vector3(0f, 3.32f, -0.095f);
        TextMesh text = textObject.AddComponent<TextMesh>();
        text.text = label.ToUpperInvariant();
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.fontSize = 42;
        text.characterSize = 0.075f;
        text.color = new Color(0.96f, 0.91f, 0.72f);
        text.fontStyle = FontStyle.Bold;
        MeshRenderer renderer = textObject.GetComponent<MeshRenderer>();
        if (renderer != null) renderer.sharedMaterial = MakeMaterial("PSR Wayfinding Sign Lettering", Color.white, 0f);
        GameObjectUtility.SetStaticEditorFlags(root, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
    }

    private static void BuildStreetFurniture(PakistanStreetRacing.PakistanCityDefinition city, float half, float roadHalf)
    {
        float offset = roadHalf + 5.5f;
        for (int i = 0; i < 8; i++)
        {
            float along = -half + 48f + i * ((city.worldSize - 96f) / 7f);
            BuildLamp(new Vector3(offset, -0.22f, along), "NS East");
            BuildLamp(new Vector3(-offset, -0.22f, along), "NS West");
            BuildLamp(new Vector3(along, -0.22f, offset), "EW North");
            BuildLamp(new Vector3(along, -0.22f, -offset), "EW South");
        }
    }

    private static void BuildLamp(Vector3 basePosition, string side)
    {
        GameObject root = new GameObject("Street Light - " + side);
        root.transform.position = basePosition;
        Cylinder(root.transform, "Pole", new Vector3(0f, 4.2f, 0f), new Vector3(0.11f, 4.2f, 0.11f), lampMaterial);
        CubeChild(root.transform, "Arm", new Vector3(0.55f, 8.25f, 0f), new Vector3(1.15f, 0.09f, 0.09f), lampMaterial);
        CubeChild(root.transform, "Lamp Housing", new Vector3(1.08f, 8.12f, 0f), new Vector3(0.5f, 0.16f, 0.34f), asphaltMarking);
        GameObject bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bulb.name = "Warm Lamp Lens - emissive";
        bulb.transform.SetParent(root.transform, false);
        bulb.transform.localPosition = new Vector3(1.08f, 7.98f, 0f);
        bulb.transform.localScale = new Vector3(0.28f, 0.09f, 0.22f);
        bulb.GetComponent<Renderer>().sharedMaterial = lampGlow;
        PrepareDecorative(bulb);
    }

    private static void BuildPerimeterGreenery(PakistanStreetRacing.PakistanCityDefinition city, float half)
    {
        float edge = half - 18f;
        for (int i = 0; i < 18; i++)
        {
            float along = -edge + i * (edge * 2f / 17f);
            if (Mathf.Abs(along) < city.roadWidth * 2f) continue;
            BuildTree(new Vector3(-edge, 0f, along), i);
            BuildTree(new Vector3(edge, 0f, along), i + 18);
        }
    }

    private static void BuildTree(Vector3 position, int seed)
    {
        GameObject root = new GameObject("Roadside Tree - " + seed);
        root.transform.position = position;
        float height = 3.4f + (seed % 3) * 0.35f;
        Cylinder(root.transform, "Trunk", new Vector3(0f, height * 0.5f, 0f),
            new Vector3(0.22f, height * 0.5f, 0.22f), trunk);
        GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        crown.name = "Leaf Canopy";
        crown.transform.SetParent(root.transform, false);
        crown.transform.localPosition = new Vector3(0f, height + 0.35f, 0f);
        crown.transform.localScale = new Vector3(2.3f, 2.6f, 2.3f);
        crown.GetComponent<Renderer>().sharedMaterial = foliage;
    }

    private static void BuildBuildingFacadeDetails(PakistanStreetRacing.PakistanCityDefinition city)
    {
        GameObject[] buildings = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        for (int i = 0; i < buildings.Length; i++)
        {
            GameObject building = buildings[i];
            if (building == null || !building.name.StartsWith(city.displayName + " - ") ||
                !building.name.Contains(" - Building ")) continue;
            Vector3 size = building.transform.localScale;
            Vector3 p = building.transform.position;
            float floorHeight = 2.8f;
            int floors = Mathf.Clamp(Mathf.FloorToInt(size.y / floorHeight), 1, 8);
            Material window = MakeMaterial("PSR Shared Facade Glass", new Color(0.12f, 0.23f, 0.29f), 0.82f);
            Material trim = MakeMaterial("PSR Shared Facade Trim", new Color(0.72f, 0.68f, 0.57f), 0.1f);
            float frontZ = p.z - size.z * 0.5f - 0.04f;
            for (int floor = 0; floor < floors; floor++)
            {
                float y = p.y - size.y * 0.5f + 1.45f + floor * floorHeight;
                for (int column = -1; column <= 1; column++)
                {
                    float x = p.x + column * size.x * 0.27f;
                    Cube("Facade Window", new Vector3(x, y, frontZ),
                        new Vector3(size.x * 0.17f, 1.15f, 0.07f), window);
                    Cube("Window Sill", new Vector3(x, y - 0.63f, frontZ - 0.035f),
                        new Vector3(size.x * 0.2f, 0.09f, 0.12f), trim);
                    Cube("Rear Facade Window", new Vector3(x, y, p.z + size.z * 0.5f + 0.035f),
                        new Vector3(size.x * 0.17f, 1.15f, 0.07f), window);
                    if (size.y > 6f && floor > 0 && column == 1 && floor % 2 == 1)
                        BuildFacadeBalcony(x, y - 0.72f, frontZ - 0.34f, size.x * 0.28f, trim);
                }
                for (int column = -1; column <= 1; column++)
                {
                    float z = p.z + column * size.z * 0.27f;
                    Cube("Side Facade Window", new Vector3(p.x - size.x * 0.5f - 0.035f, y, z),
                        new Vector3(0.07f, 1.15f, size.z * 0.17f), window);
                    Cube("Side Facade Window", new Vector3(p.x + size.x * 0.5f + 0.035f, y, z),
                        new Vector3(0.07f, 1.15f, size.z * 0.17f), window);
                }
            }
            BuildRoofDetails(p, size, trim);
        }
    }

    private static void BuildFacadeBalcony(float x, float y, float frontZ, float width, Material trim)
    {
        Cube("Balcony Concrete Slab", new Vector3(x, y, frontZ),
            new Vector3(width, 0.14f, 0.72f), trim);
        Cube("Balcony Front Rail", new Vector3(x, y + 0.48f, frontZ - 0.32f),
            new Vector3(width, 0.07f, 0.07f), trim);
        for (int post = -1; post <= 1; post++)
            Cube("Balcony Rail Post", new Vector3(x + post * width * 0.46f, y + 0.25f, frontZ - 0.32f),
                new Vector3(0.055f, 0.48f, 0.055f), trim);
    }

    private static void BuildRoofDetails(Vector3 p, Vector3 size, Material trim)
    {
        float roofY = p.y + size.y * 0.5f + 0.16f;
        float thickness = 0.22f;
        Cube("Roof Parapet Front", new Vector3(p.x, roofY, p.z - size.z * 0.5f),
            new Vector3(size.x + thickness, 0.32f, thickness), trim);
        Cube("Roof Parapet Rear", new Vector3(p.x, roofY, p.z + size.z * 0.5f),
            new Vector3(size.x + thickness, 0.32f, thickness), trim);
        Cube("Roof Parapet Left", new Vector3(p.x - size.x * 0.5f, roofY, p.z),
            new Vector3(thickness, 0.32f, size.z), trim);
        Cube("Roof Parapet Right", new Vector3(p.x + size.x * 0.5f, roofY, p.z),
            new Vector3(thickness, 0.32f, size.z), trim);

        float unitX = p.x + size.x * 0.22f;
        float unitZ = p.z + size.z * 0.18f;
        float unitY = p.y + size.y * 0.5f + 0.32f;
        Material equipment = MakeMaterial("PSR Rooftop HVAC Metal", new Color(0.32f, 0.35f, 0.36f), 0.58f);
        Cube("Rooftop HVAC Unit", new Vector3(unitX, unitY, unitZ),
            new Vector3(Mathf.Clamp(size.x * 0.22f, 0.9f, 1.8f), 0.48f, Mathf.Clamp(size.z * 0.2f, 0.8f, 1.5f)), equipment);
        CylinderTop("Rooftop HVAC Fan", new Vector3(unitX, unitY + 0.27f, unitZ),
            new Vector3(0.42f, 0.035f, 0.42f), trim);
    }

    private static void CylinderTop(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        PrepareDecorative(obj);
    }

    private static Material MakeMaterial(string name, Color color, float metallic)
    {
        if (MaterialCache.TryGetValue(name, out Material cached)) return cached;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader) { name = name, color = color };
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.35f);
        MaterialCache.Add(name, material);
        return material;
    }

    private static Material MakeEmissiveMaterial(string name, Color color)
    {
        Material material = MakeMaterial(name, color, 0.05f);
        material.EnableKeyword("_EMISSION");
        if (material.HasProperty("_EmissionColor")) material.SetColor("_EmissionColor", color * 1.6f);
        return material;
    }

    private static void PrepareDecorative(GameObject obj)
    {
        Collider collider = obj.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        GameObjectUtility.SetStaticEditorFlags(obj,
            StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic | StaticEditorFlags.OccluderStatic);
    }

    private static void Cube(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        PrepareDecorative(obj);
    }

    private static void CubeChild(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        PrepareDecorative(obj);
    }

    private static void Cylinder(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        PrepareDecorative(obj);
    }
}
#endif
