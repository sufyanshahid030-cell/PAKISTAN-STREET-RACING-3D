#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class PakistanMakkahAutoDecorationBuilder
{
    [MenuItem("PSR/Businesses/Build Makkah Auto - Sahiwal Railway Road")]
    public static void BuildSahiwalFromMenu()
    {
        const string rootName = "MAKKAH AUTO - Railway Road Flagship Decoration Centre";
        GameObject existing = GameObject.Find(rootName);
        if (existing != null)
        {
            Selection.activeGameObject = existing;
            EditorUtility.DisplayDialog("Makkah Auto already exists",
                "The Sahiwal flagship shop is already in this scene. Existing shop selected; no duplicate was created.", "OK");
            return;
        }

        BuildSahiwal();
        GameObject created = GameObject.Find(rootName);
        if (created != null)
        {
            Undo.RegisterCreatedObjectUndo(created, "Build Makkah Auto Sahiwal");
            Selection.activeGameObject = created;
            EditorSceneManager.MarkSceneDirty(created.scene);
        }
    }

    public static void BuildSahiwal()
    {
        GameObject root = new GameObject("MAKKAH AUTO - Railway Road Flagship Decoration Centre");
        root.transform.position = new Vector3(38f, 0f, -18f);
        root.AddComponent<PakistanStreetRacing.PakistanGeneratedMaterialLifetime>();
        GameObject shell = GameObject.CreatePrimitive(PrimitiveType.Cube);
        shell.name = "Large Decoration Showroom";
        shell.transform.SetParent(root.transform, false);
        shell.transform.localPosition = new Vector3(0f, 3.2f, 0f);
        shell.transform.localScale = new Vector3(34f, 6.4f, 20f);
        ColorPart(shell, new Color(0.10f, 0.16f, 0.22f));
        AddPart(root.transform, "Large illuminated MAKKAH AUTO fascia", new Vector3(0f, 6.8f, -10.2f), new Vector3(31f, 1.5f, 0.35f), new Color(0.05f, 0.55f, 0.78f));
        AddPart(root.transform, "Glass display frontage", new Vector3(0f, 2.7f, -10.15f), new Vector3(28f, 4.3f, 0.18f), new Color(0.20f, 0.48f, 0.58f));
        AddPart(root.transform, "Customer negotiation counter", new Vector3(0f, 1.2f, 2f), new Vector3(8f, 1.3f, 1.5f), new Color(0.32f, 0.20f, 0.12f));
        AddPart(root.transform, "LED and Android panel display wall", new Vector3(-10f, 2.2f, 6f), new Vector3(1f, 3.5f, 10f), new Color(0.05f, 0.22f, 0.32f));
        AddPart(root.transform, "Seat cover and mat display", new Vector3(10f, 2.2f, 6f), new Vector3(1f, 3.5f, 10f), new Color(0.35f, 0.22f, 0.16f));
        BoxCollider zone = root.AddComponent<BoxCollider>();
        zone.isTrigger = true;
        zone.size = new Vector3(38f, 5f, 26f);
        root.AddComponent<PakistanStreetRacing.MakkahAutoDecorationShop>();
        root.AddComponent<PakistanStreetRacing.MakkahAutoCustomerQueue>();
        root.AddComponent<PakistanStreetRacing.MakkahAutoBusinessManager>();

        // Fictionalized, non-photorealistic shop NPCs based on the user's requested roles.
        CreatePerson(root.transform, "Owner - Mirza Maqsood (Dari wale uncle)", 50, "owner-dari", new Vector3(-5f, 0f, 0f), 1.0f, new Color(0.22f, 0.25f, 0.28f), true);
        CreatePerson(root.transform, "Owner ka beta - Mahad", 22, "none", new Vector3(-2.8f, 0f, 0f), 0.96f, new Color(0.08f, 0.28f, 0.52f), false);
        CreatePerson(root.transform, "Shop worker - age 25 - halka healthy - Dari", 25, "worker-dari", new Vector3(-0.5f, 0f, 1f), 1.08f, new Color(0.30f, 0.36f, 0.22f), false);
        CreatePerson(root.transform, "Hamza - slim fitter - normal beard", 28, "normal", new Vector3(5f, 0f, 5f), 0.92f, new Color(0.10f, 0.32f, 0.42f), false);
        CreatePerson(root.transform, "Ahmar - average fitter - dense rocky metal beard", 25, "rocky-metal", new Vector3(7.5f, 0f, 5f), 1.0f, new Color(0.50f, 0.20f, 0.12f), false);
        AddPart(root.transform, "Fitting bay work platform", new Vector3(6f, 0.12f, 10f), new Vector3(13f, 0.24f, 8f), new Color(0.22f, 0.24f, 0.26f));
        AddPart(root.transform, "Bay 1 left safety line", new Vector3(0.2f, 0.27f, 10f), new Vector3(0.08f, 0.025f, 7.2f), new Color(0.98f, 0.72f, 0.08f));
        AddPart(root.transform, "Bay 1 right safety line", new Vector3(4.8f, 0.27f, 10f), new Vector3(0.08f, 0.025f, 7.2f), new Color(0.98f, 0.72f, 0.08f));
        AddPart(root.transform, "Bay 2 left safety line", new Vector3(7.2f, 0.27f, 10f), new Vector3(0.08f, 0.025f, 7.2f), new Color(0.98f, 0.72f, 0.08f));
        AddPart(root.transform, "Bay 2 right safety line", new Vector3(11.8f, 0.27f, 10f), new Vector3(0.08f, 0.025f, 7.2f), new Color(0.98f, 0.72f, 0.08f));
        AddPart(root.transform, "Bay 1 numbered post", new Vector3(0.25f, 1.25f, 6.1f), new Vector3(0.25f, 2.5f, 0.25f), new Color(0.08f, 0.38f, 0.52f));
        AddPart(root.transform, "Bay 2 numbered post", new Vector3(11.75f, 1.25f, 6.1f), new Vector3(0.25f, 2.5f, 0.25f), new Color(0.08f, 0.38f, 0.52f));
        AddBayNumber(root.transform, "FITTING BAY 1", new Vector3(2.5f, 0.32f, 6.35f));
        AddBayNumber(root.transform, "FITTING BAY 2", new Vector3(9.5f, 0.32f, 6.35f));
        BuildWorkshopEquipment(root.transform);
        BuildWorkshopServiceDesk(root.transform);
        BuildExteriorPresentation(root.transform);
        BuildRailwayRoadCommercialStrip(root.transform);
        BuildRailwayRoadStreetLife(root.transform);
    }

    private static void BuildRailwayRoadCommercialStrip(Transform root)
    {
        string[] shopNames =
        {
            "RAILWAY ROAD TYRE HOUSE",
            "CAR AUDIO & LED CENTRE",
            "AUTO SPARE PARTS",
            "CAR ACCESSORIES",
            "WASH & DETAILING"
        };
        Color[] shopColors =
        {
            new Color(0.20f, 0.25f, 0.28f),
            new Color(0.08f, 0.28f, 0.38f),
            new Color(0.34f, 0.25f, 0.16f),
            new Color(0.18f, 0.31f, 0.25f),
            new Color(0.28f, 0.23f, 0.32f)
        };
        for (int i = 0; i < shopNames.Length; i++)
        {
            float x = 25f + i * 11.2f;
            float width = 9.8f;
            GameObject shop = new GameObject("Railway Road Commercial Shop - " + shopNames[i]);
            shop.transform.SetParent(root, false);
            shop.transform.localPosition = new Vector3(x, 0f, -1.0f);

            AddPart(shop.transform, "Shop building shell", new Vector3(0f, 2.85f, 0f),
                new Vector3(width, 5.7f, 12f), shopColors[i]);
            AddPart(shop.transform, "Shop fascia signboard", new Vector3(0f, 5.35f, -6.12f),
                new Vector3(width - 0.35f, 0.82f, 0.18f), new Color(0.035f, 0.12f, 0.17f));
            AddPart(shop.transform, "Shop glass display left", new Vector3(-2.25f, 2.35f, -6.12f),
                new Vector3(3.8f, 2.8f, 0.12f), new Color(0.15f, 0.39f, 0.49f));
            AddPart(shop.transform, "Shop glass display right", new Vector3(2.25f, 2.35f, -6.12f),
                new Vector3(3.8f, 2.8f, 0.12f), new Color(0.15f, 0.39f, 0.49f));
            AddPart(shop.transform, "Shop roller shutter", new Vector3(0f, 1.55f, -6.23f),
                new Vector3(2.1f, 2.85f, 0.14f), new Color(0.48f, 0.51f, 0.52f));
            AddPart(shop.transform, "Shop entrance step", new Vector3(0f, 0.12f, -6.55f),
                new Vector3(4.6f, 0.24f, 0.9f), new Color(0.48f, 0.47f, 0.43f));
            AddPart(shop.transform, "Shop canopy", new Vector3(0f, 4.45f, -7.0f),
                new Vector3(width + 0.5f, 0.18f, 1.8f), new Color(0.05f, 0.38f, 0.48f));

            GameObject sign = new GameObject("Shop Name Text");
            sign.transform.SetParent(shop.transform, false);
            sign.transform.localPosition = new Vector3(0f, 5.34f, -6.24f);
            TextMesh text = sign.AddComponent<TextMesh>();
            text.text = shopNames[i];
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 34;
            text.characterSize = 0.052f;
            text.color = new Color(0.96f, 0.91f, 0.76f);
            text.fontStyle = FontStyle.Bold;

            AddPart(shop.transform, "Shopfront sidewalk", new Vector3(0f, -0.36f, -7.7f),
                new Vector3(width + 1.2f, 0.18f, 2.2f), new Color(0.47f, 0.46f, 0.42f));
            for (int step = 0; step < 3; step++)
                AddPart(shop.transform, "Sidewalk tactile paving tile " + step,
                    new Vector3(-3.4f + step * 3.4f, -0.255f, -8.45f),
                    new Vector3(1.0f, 0.035f, 0.55f), new Color(0.78f, 0.68f, 0.48f));
        }

        AddPart(root, "Railway Road continuous commercial footpath",
            new Vector3(47.4f, -0.39f, -9.8f), new Vector3(57f, 0.16f, 2.4f),
            new Color(0.43f, 0.43f, 0.40f));
        AddPart(root, "Railway Road commercial kerb",
            new Vector3(47.4f, -0.45f, -11.15f), new Vector3(57f, 0.22f, 0.22f),
            new Color(0.70f, 0.68f, 0.60f));
    }

    private static void BuildRailwayRoadStreetLife(Transform root)
    {
        Color steel = new Color(0.17f, 0.20f, 0.22f);
        Color rubber = new Color(0.055f, 0.06f, 0.065f);
        Color warmLight = new Color(1.0f, 0.78f, 0.42f);

        // Roadside lighting is decorative emissive geometry; no expensive point lights.
        for (int i = 0; i < 4; i++)
        {
            float x = 24f + i * 15.5f;
            GameObject lamp = new GameObject("Railway Road street lamp " + (i + 1));
            lamp.transform.SetParent(root, false);
            lamp.transform.localPosition = new Vector3(x, 0f, -12.1f);
            AddPart(lamp.transform, "Galvanized lamp pole", new Vector3(0f, 3.7f, 0f),
                new Vector3(0.14f, 7.4f, 0.14f), steel);
            AddPart(lamp.transform, "Lamp outreach arm", new Vector3(-0.65f, 7.1f, 0f),
                new Vector3(1.35f, 0.10f, 0.10f), steel);
            AddPart(lamp.transform, "Warm LED lamp head", new Vector3(-1.25f, 7.0f, 0f),
                new Vector3(0.62f, 0.18f, 0.38f), warmLight);
        }

        // Benches and litter bins are kept at the ends of the walkway, not across shop doors.
        for (int i = 0; i < 2; i++)
        {
            float x = 24f + i * 47f;
            GameObject bench = new GameObject("Railway Road public bench " + (i + 1));
            bench.transform.SetParent(root, false);
            bench.transform.localPosition = new Vector3(x, 0f, -9.4f);
            AddPart(bench.transform, "Bench seat slats", new Vector3(0f, 0.62f, 0f),
                new Vector3(2.1f, 0.14f, 0.62f), new Color(0.38f, 0.22f, 0.12f));
            AddPart(bench.transform, "Bench back rest", new Vector3(0f, 1.12f, 0.27f),
                new Vector3(2.1f, 0.82f, 0.12f), new Color(0.34f, 0.19f, 0.11f));
            for (int leg = -1; leg <= 1; leg += 2)
                AddPart(bench.transform, "Bench metal leg", new Vector3(leg * 0.78f, 0.30f, 0f),
                    new Vector3(0.10f, 0.62f, 0.52f), steel);
        }

        for (int i = 0; i < 3; i++)
        {
            float x = 29f + i * 22f;
            GameObject bin = new GameObject("Railway Road litter bin " + (i + 1));
            bin.transform.SetParent(root, false);
            bin.transform.localPosition = new Vector3(x, 0f, -10.3f);
            AddPart(bin.transform, "Bin body", new Vector3(0f, 0.48f, 0f),
                new Vector3(0.62f, 0.92f, 0.58f), new Color(0.16f, 0.30f, 0.24f));
            AddPart(bin.transform, "Bin lid", new Vector3(0f, 0.98f, 0f),
                new Vector3(0.72f, 0.12f, 0.68f), steel);
        }

        // Small vendor carts sit behind the shop row so the pavement and entrances remain open.
        string[] vendorNames = { "Chai & Snacks Cart", "Cold Drinks Cart", "Fruit Cart" };
        Color[] awnings = { new Color(0.58f, 0.12f, 0.08f), new Color(0.08f, 0.32f, 0.42f), new Color(0.20f, 0.42f, 0.18f) };
        for (int i = 0; i < vendorNames.Length; i++)
        {
            float x = 30f + i * 20f;
            GameObject cart = new GameObject("Railway Road Vendor - " + vendorNames[i]);
            cart.transform.SetParent(root, false);
            cart.transform.localPosition = new Vector3(x, 0f, 8.0f);
            AddPart(cart.transform, "Vendor counter cart", new Vector3(0f, 0.92f, 0f),
                new Vector3(2.7f, 1.1f, 1.25f), new Color(0.35f, 0.22f, 0.13f));
            AddPart(cart.transform, "Vendor awning canopy", new Vector3(0f, 1.82f, 0f),
                new Vector3(3.2f, 0.16f, 1.8f), awnings[i]);
            AddPart(cart.transform, "Vendor front display lip", new Vector3(0f, 1.22f, -0.66f),
                new Vector3(2.45f, 0.12f, 0.10f), new Color(0.76f, 0.65f, 0.42f));
            for (int wheel = -1; wheel <= 1; wheel += 2)
                AddPart(cart.transform, "Vendor cart wheel", new Vector3(wheel * 1.0f, 0.28f, 0.58f),
                    new Vector3(0.42f, 0.42f, 0.16f), rubber);
            GameObject label = new GameObject("Vendor sign");
            label.transform.SetParent(cart.transform, false);
            label.transform.localPosition = new Vector3(0f, 2.05f, -0.93f);
            TextMesh text = label.AddComponent<TextMesh>();
            text.text = vendorNames[i];
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 32;
            text.characterSize = 0.055f;
            text.color = Color.white;
            text.fontStyle = FontStyle.Bold;
        }

        // Static display/customer vehicles are non-interactive visual placeholders.
        BuildParkedDisplayCar(root, "Railway Road parked silver sedan", new Vector3(28f, 0f, -15.0f),
            new Color(0.56f, 0.60f, 0.63f));
        BuildParkedDisplayCar(root, "Railway Road parked blue hatchback", new Vector3(49f, 0f, -15.0f),
            new Color(0.08f, 0.24f, 0.52f));
        BuildParkedDisplayCar(root, "Railway Road parked white compact", new Vector3(69f, 0f, -15.0f),
            new Color(0.78f, 0.77f, 0.70f));
    }

    private static void BuildParkedDisplayCar(Transform root, string name, Vector3 position, Color bodyColor)
    {
        GameObject car = new GameObject(name + " - static visual");
        car.transform.SetParent(root, false);
        car.transform.localPosition = position;
        AddPart(car.transform, "Vehicle lower body", new Vector3(0f, 0.62f, 0f),
            new Vector3(4.2f, 0.78f, 1.85f), bodyColor);
        AddPart(car.transform, "Vehicle cabin", new Vector3(0.12f, 1.22f, 0.04f),
            new Vector3(2.15f, 0.72f, 1.55f), new Color(0.12f, 0.19f, 0.23f));
        AddPart(car.transform, "Front windscreen", new Vector3(0.72f, 1.25f, -0.75f),
            new Vector3(0.72f, 0.56f, 0.035f), new Color(0.18f, 0.32f, 0.38f));
        AddPart(car.transform, "Rear windscreen", new Vector3(-0.62f, 1.25f, -0.75f),
            new Vector3(0.62f, 0.56f, 0.035f), new Color(0.18f, 0.32f, 0.38f));
        for (int axle = -1; axle <= 1; axle += 2)
        for (int side = -1; side <= 1; side += 2)
            AddPart(car.transform, "Display car tyre", new Vector3(axle * 1.25f, 0.36f, side * 0.91f),
                new Vector3(0.72f, 0.72f, 0.22f), new Color(0.045f, 0.05f, 0.055f));
        AddPart(car.transform, "Front registration plate", new Vector3(1.94f, 0.62f, -0.02f),
            new Vector3(0.06f, 0.22f, 0.78f), new Color(0.88f, 0.86f, 0.74f));
    }

    private static void BuildExteriorPresentation(Transform root)
    {
        Color asphalt = new Color(0.12f, 0.13f, 0.14f);
        Color line = new Color(0.92f, 0.78f, 0.24f);
        Color canopy = new Color(0.035f, 0.24f, 0.34f);
        Color steel = new Color(0.16f, 0.19f, 0.22f);

        AddPart(root, "Railway Road shopfront forecourt asphalt", new Vector3(0f, -0.56f, -16.8f),
            new Vector3(36f, 0.18f, 13f), asphalt);
        AddPart(root, "Customer entrance canopy", new Vector3(0f, 5.1f, -11.9f),
            new Vector3(26f, 0.28f, 3.2f), canopy);
        AddPart(root, "Canopy front fascia", new Vector3(0f, 4.85f, -13.45f),
            new Vector3(26f, 0.32f, 0.16f), new Color(0.04f, 0.42f, 0.58f));
        AddPart(root, "Main entrance door frame", new Vector3(0f, 2.15f, -10.32f),
            new Vector3(3.4f, 4.1f, 0.16f), steel);
        AddPart(root, "Main entrance door glass", new Vector3(0f, 2.1f, -10.43f),
            new Vector3(2.9f, 3.75f, 0.08f), new Color(0.24f, 0.57f, 0.66f));

        for (int bay = 0; bay < 4; bay++)
        {
            float x = -13.2f + bay * 8.8f;
            AddPart(root, "Customer parking bay divider " + (bay + 1),
                new Vector3(x, -0.455f, -18.7f), new Vector3(0.10f, 0.025f, 6.0f), line);
            AddPart(root, "Customer parking wheel stop " + (bay + 1),
                new Vector3(x + 4.1f, -0.35f, -21.2f), new Vector3(1.0f, 0.22f, 0.24f), steel);
        }
        AddPart(root, "Customer parking front boundary", new Vector3(0f, -0.455f, -22.0f),
            new Vector3(35f, 0.025f, 0.10f), line);

        for (int side = -1; side <= 1; side += 2)
        {
            GameObject post = new GameObject("Showroom exterior light pole");
            post.transform.SetParent(root, false);
            post.transform.localPosition = new Vector3(side * 17f, 0f, -13f);
            AddPart(post.transform, "Pole", new Vector3(0f, 3.0f, 0f),
                new Vector3(0.12f, 6.0f, 0.12f), steel);
            AddPart(post.transform, "Lamp head", new Vector3(0f, 6.05f, -0.35f),
                new Vector3(0.65f, 0.16f, 0.42f), new Color(0.72f, 0.88f, 1f));
        }
        AddPart(root, "Railway Road curb", new Vector3(0f, -0.48f, -23.0f),
            new Vector3(36f, 0.16f, 0.32f), new Color(0.48f, 0.48f, 0.44f));
        AddPart(root, "MAKKAH AUTO roadside pylon sign", new Vector3(17.2f, 2.2f, -20.8f),
            new Vector3(0.35f, 4.4f, 1.0f), new Color(0.04f, 0.34f, 0.48f));
    }

    private static void BuildWorkshopServiceDesk(Transform root)
    {
        Color steel = new Color(0.18f, 0.22f, 0.26f);
        Color safety = new Color(0.95f, 0.48f, 0.06f);
        AddPart(root, "Workshop service reception counter", new Vector3(11.2f, 0.92f, 9.0f),
            new Vector3(2.2f, 1.0f, 0.85f), new Color(0.12f, 0.20f, 0.26f));
        AddPart(root, "Workshop service desk top", new Vector3(11.2f, 1.48f, 9.0f),
            new Vector3(2.5f, 0.12f, 1.0f), steel);
        AddPart(root, "Workshop service sign", new Vector3(11.2f, 2.35f, 8.45f),
            new Vector3(2.7f, 0.55f, 0.12f), safety);
        AddPart(root, "Wash bay overhead frame", new Vector3(-5.0f, 3.0f, 15.4f),
            new Vector3(7.5f, 0.16f, 0.16f), steel);
        for (int side = -1; side <= 1; side += 2)
            AddPart(root, "Wash bay support post", new Vector3(-5.0f + side * 3.6f, 1.5f, 15.4f),
                new Vector3(0.16f, 3.0f, 0.16f), steel);
        AddPart(root, "Wash bay hose reel", new Vector3(-10.8f, 1.65f, 11.0f),
            new Vector3(0.55f, 0.65f, 0.55f), safety);
        AddPart(root, "Wash bay floor drain", new Vector3(-5.0f, 0.035f, 17.0f),
            new Vector3(6.5f, 0.05f, 0.16f), steel);
        AddPart(root, "Tyre inspection rack", new Vector3(12.0f, 1.1f, 12.4f),
            new Vector3(0.55f, 2.2f, 2.4f), steel);
        AddPart(root, "Tyre inspection safety marking", new Vector3(6.0f, 0.035f, 15.0f),
            new Vector3(12.0f, 0.05f, 0.12f), safety);

        GameObject trigger = new GameObject("Makkah Auto Workshop Service Interaction Zone");
        trigger.transform.SetParent(root, false);
        trigger.transform.localPosition = new Vector3(6f, 1.5f, 10f);
        BoxCollider zone = trigger.AddComponent<BoxCollider>();
        zone.isTrigger = true;
        zone.size = new Vector3(15f, 4f, 12f);
        trigger.AddComponent<PakistanStreetRacing.MakkahAutoWorkshopService>();
    }

    private static void BuildWorkshopEquipment(Transform root)
    {
        Color steel = new Color(0.18f, 0.22f, 0.26f);
        Color rubber = new Color(0.07f, 0.08f, 0.09f);
        Color safety = new Color(0.95f, 0.48f, 0.06f);

        AddPart(root, "Mechanic workbench", new Vector3(5.5f, 1.05f, 7.1f), new Vector3(4.2f, 0.22f, 1.0f), steel);
        AddPart(root, "Workbench lower cabinet", new Vector3(5.5f, 0.55f, 7.1f), new Vector3(3.8f, 0.8f, 0.75f), new Color(0.12f, 0.16f, 0.19f));
        AddPart(root, "Tool trolley body", new Vector3(10.2f, 0.72f, 7.4f), new Vector3(1.25f, 1.0f, 0.75f), new Color(0.72f, 0.12f, 0.08f));
        for (int drawer = 0; drawer < 3; drawer++)
            AddPart(root, "Tool trolley drawer " + drawer, new Vector3(10.2f, 0.95f - drawer * 0.27f, 7.0f), new Vector3(1.05f, 0.045f, 0.04f), steel);
        AddPart(root, "Hydraulic floor jack base", new Vector3(2.0f, 0.22f, 10.2f), new Vector3(1.2f, 0.18f, 0.55f), safety);
        AddPart(root, "Hydraulic floor jack handle", new Vector3(2.0f, 0.75f, 10.2f), new Vector3(0.08f, 1.1f, 0.08f), steel);
        AddPart(root, "Tyre display rack", new Vector3(12.2f, 1.25f, 3.8f), new Vector3(0.35f, 2.5f, 3.4f), steel);
        AddPart(root, "LED fitting inspection lamp", new Vector3(5.0f, 3.2f, 10.0f), new Vector3(4.5f, 0.12f, 0.12f), new Color(0.55f, 0.85f, 1f));
        AddPart(root, "Android panel demo screen", new Vector3(-10.55f, 2.7f, 4.0f), new Vector3(0.12f, 1.1f, 2.4f), new Color(0.04f, 0.65f, 0.92f));
        AddPart(root, "Seat cover sample stand", new Vector3(10.55f, 2.0f, 5.5f), new Vector3(0.12f, 1.4f, 2.8f), new Color(0.42f, 0.25f, 0.16f));
        AddPart(root, "Wheel alignment guide", new Vector3(6.0f, 0.28f, 12.8f), new Vector3(9.0f, 0.08f, 0.12f), safety);
        AddPart(root, "Parts storage shelf", new Vector3(-7.0f, 1.6f, 8.5f), new Vector3(3.5f, 0.12f, 1.2f), steel);
        AddPart(root, "Parts storage upper shelf", new Vector3(-7.0f, 2.5f, 8.5f), new Vector3(3.5f, 0.12f, 1.2f), steel);
        AddPart(root, "Workshop safety floor marking", new Vector3(6.0f, 0.015f, 14.2f), new Vector3(12.0f, 0.025f, 0.12f), safety);
        AddPart(root, "Fitting bay left yellow boundary", new Vector3(-0.35f, 0.025f, 10f), new Vector3(0.12f, 0.035f, 8f), safety);
        AddPart(root, "Fitting bay right yellow boundary", new Vector3(12.35f, 0.025f, 10f), new Vector3(0.12f, 0.035f, 8f), safety);
        AddPart(root, "Fitting bay entrance line", new Vector3(6f, 0.025f, 6.05f), new Vector3(12.7f, 0.035f, 0.12f), safety);
        AddPart(root, "Fitting bay rear line", new Vector3(6f, 0.025f, 13.95f), new Vector3(12.7f, 0.035f, 0.12f), safety);
        AddPart(root, "Left wheel stop", new Vector3(2.6f, 0.16f, 13.1f), new Vector3(1.1f, 0.3f, 0.22f), rubber);
        AddPart(root, "Right wheel stop", new Vector3(9.4f, 0.16f, 13.1f), new Vector3(1.1f, 0.3f, 0.22f), rubber);
        AddPart(root, "PARK CAR HERE bay sign", new Vector3(6f, 2.9f, 5.9f), new Vector3(4.8f, 0.55f, 0.12f), safety);
    }

    private static void CreatePerson(Transform parent, string label, int age, string beardStyle, Vector3 position, float scale, Color shirt, bool cap)
    {
        GameObject person = new GameObject(label + (age > 0 ? " - Age " + age : " - Age not specified"));
        person.transform.SetParent(parent, false);
        person.transform.localPosition = position;
        person.transform.localScale = Vector3.one * scale;
        AddPart(person.transform, "Body", new Vector3(0f, 1.0f, 0f), new Vector3(0.58f, 1.0f, 0.32f), shirt);
        BuildNpcShalwarKameezDetails(person.transform, shirt);
        AddPart(person.transform, "Head", new Vector3(0f, 1.85f, 0f), new Vector3(0.42f, 0.48f, 0.40f), new Color(0.62f, 0.42f, 0.30f));
        AddFaceDetails(person.transform);
        if (beardStyle == "owner-dari")
        {
            Color saltPepper = new Color(0.20f, 0.19f, 0.17f);
            AddPart(person.transform, "Mirza Maqsood - long mature Dari upper", new Vector3(0f, 1.61f, -0.15f), new Vector3(0.39f, 0.34f, 0.29f), saltPepper);
            AddPart(person.transform, "Mirza Maqsood - long Dari middle", new Vector3(0f, 1.37f, -0.19f), new Vector3(0.32f, 0.34f, 0.25f), saltPepper);
            AddPart(person.transform, "Mirza Maqsood - tapered long beard tip", new Vector3(0f, 1.13f, -0.20f), new Vector3(0.19f, 0.22f, 0.18f), saltPepper);
            AddPart(person.transform, "Mirza Maqsood - Dari left side", new Vector3(-0.17f, 1.52f, -0.16f), new Vector3(0.12f, 0.34f, 0.22f), saltPepper);
            AddPart(person.transform, "Mirza Maqsood - Dari right side", new Vector3(0.17f, 1.52f, -0.16f), new Vector3(0.12f, 0.34f, 0.22f), saltPepper);
            AddPart(person.transform, "Mirza Maqsood - grey streak left", new Vector3(-0.12f, 1.62f, -0.305f), new Vector3(0.055f, 0.19f, 0.025f), new Color(0.48f, 0.46f, 0.42f));
            AddPart(person.transform, "Mirza Maqsood - grey streak right", new Vector3(0.12f, 1.62f, -0.305f), new Vector3(0.055f, 0.19f, 0.025f), new Color(0.48f, 0.46f, 0.42f));
        }
        else if (beardStyle == "worker-dari")
        {
            Color naturalBlack = new Color(0.12f, 0.095f, 0.075f);
            AddPart(person.transform, "Shop worker - short neat Dari", new Vector3(0f, 1.62f, -0.14f), new Vector3(0.35f, 0.25f, 0.25f), naturalBlack);
            AddPart(person.transform, "Shop worker - Dari chin", new Vector3(0f, 1.47f, -0.19f), new Vector3(0.22f, 0.12f, 0.16f), naturalBlack);
        }
        else if (beardStyle == "normal")
        {
            AddPart(person.transform, "Hamza - normal natural Dari", new Vector3(0f, 1.66f, -0.13f), new Vector3(0.34f, 0.22f, 0.24f), new Color(0.08f, 0.06f, 0.045f));
        }
        else if (beardStyle == "rocky-metal")
        {
            Color darkMetal = new Color(0.12f, 0.13f, 0.14f);
            AddPart(person.transform, "Ahmar - dense rocky metal Dari", new Vector3(0f, 1.61f, -0.14f), new Vector3(0.42f, 0.38f, 0.30f), darkMetal);
            AddPart(person.transform, "Rocky beard texture left", new Vector3(-0.17f, 1.68f, -0.29f), new Vector3(0.13f, 0.22f, 0.08f), new Color(0.20f, 0.21f, 0.22f));
            AddPart(person.transform, "Rocky beard texture right", new Vector3(0.17f, 1.68f, -0.29f), new Vector3(0.13f, 0.22f, 0.08f), new Color(0.20f, 0.21f, 0.22f));
            AddPart(person.transform, "Rocky beard chin", new Vector3(0f, 1.43f, -0.25f), new Vector3(0.22f, 0.20f, 0.12f), darkMetal);
        }
        else
        {
            AddPart(person.transform, "Hair", new Vector3(0f, 2.08f, 0f), new Vector3(0.40f, 0.13f, 0.38f), new Color(0.08f, 0.06f, 0.045f));
        }
        if (cap)
        {
            Color prayerCap = new Color(0.88f, 0.86f, 0.79f);
            // A circular, rounded prayer cap (not a flat oval or Jinnah-style cap).
            AddSpherePart(person.transform, "Mirza Maqsood - fully round white prayer topi crown", new Vector3(0f, 2.105f, 0f), new Vector3(0.455f, 0.235f, 0.455f), prayerCap);
            AddSpherePart(person.transform, "Mirza Maqsood - circular woven topi rim", new Vector3(0f, 2.035f, 0f), new Vector3(0.458f, 0.055f, 0.458f), new Color(0.76f, 0.73f, 0.65f));
        }
        AddNpcNameplate(person.transform, label, age);
        PakistanStreetRacing.MakkahAutoNpcIdentity identity = person.AddComponent<PakistanStreetRacing.MakkahAutoNpcIdentity>();
        string role = label.Contains("Mirza Maqsood") ? "owner" : label.Contains("Mahad") ? "son" : label.Contains("Shop worker") ? "worker" : label.Contains("Hamza") ? "hamza" : "ahmar";
        string displayName = role == "owner" ? "Mirza Maqsood" : role == "son" ? "Mahad" : role == "worker" ? "Shop Worker" : role == "hamza" ? "Hamza" : "Ahmar";
        identity.Configure(role, displayName, age);
        PakistanStreetRacing.MakkahAutoNpcBehaviour behaviour = person.AddComponent<PakistanStreetRacing.MakkahAutoNpcBehaviour>();
        behaviour.Configure(!label.Contains("fitter"), label.Contains("fitter"));
        int armIndex = 0;
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject arm = AddPart(person.transform, "Arm", new Vector3(side * 0.38f, 1.05f, 0f), new Vector3(0.16f, 0.78f, 0.16f), shirt);
            AddPart(arm.transform, "Kameez sleeve cuff", new Vector3(0f, -0.43f, 0f),
                new Vector3(0.18f, 0.075f, 0.18f), Color.Lerp(shirt, Color.white, 0.22f));
            AddSpherePart(arm.transform, "Hand palm", new Vector3(0f, -0.53f, -0.015f),
                new Vector3(0.15f, 0.17f, 0.12f), new Color(0.62f, 0.42f, 0.30f));
            for (int finger = 0; finger < 4; finger++)
                AddSpherePart(arm.transform, "Hand finger " + (finger + 1),
                    new Vector3(-0.052f + finger * 0.035f, -0.635f, -0.055f),
                    new Vector3(0.032f, 0.095f, 0.035f), new Color(0.62f, 0.42f, 0.30f));
            AddSpherePart(arm.transform, "Hand thumb", new Vector3(side > 0 ? -0.105f : 0.105f, -0.55f, -0.06f),
                new Vector3(0.045f, 0.085f, 0.045f), new Color(0.62f, 0.42f, 0.30f));

            AddPart(person.transform, "Shalwar trouser leg", new Vector3(side * 0.16f, 0.35f, 0f),
                new Vector3(0.19f, 0.70f, 0.19f), new Color(0.12f, 0.13f, 0.15f));
            AddPart(person.transform, "Shalwar ankle cuff", new Vector3(side * 0.16f, 0.045f, -0.015f),
                new Vector3(0.205f, 0.07f, 0.205f), new Color(0.18f, 0.19f, 0.20f));
            AddPart(person.transform, "Traditional dark Peshawari shoe", new Vector3(side * 0.16f, 0.055f, -0.12f),
                new Vector3(0.25f, 0.12f, 0.40f), new Color(0.12f, 0.085f, 0.055f));
            AddPart(person.transform, "Shoe sole", new Vector3(side * 0.16f, 0.012f, -0.12f),
                new Vector3(0.255f, 0.025f, 0.405f), new Color(0.055f, 0.05f, 0.045f));
            if (label.Contains("fitter"))
                AddFitterTool(arm.transform, armIndex++ == 0 ? "Spanner" : "Screwdriver");
        }
        if (label.Contains("fitter"))
            person.AddComponent<PakistanStreetRacing.MakkahAutoFitterAnimation>();
    }

    private static void BuildNpcShalwarKameezDetails(Transform person, Color shirt)
    {
        Color seam = Color.Lerp(shirt, Color.white, 0.22f);
        Color button = new Color(0.82f, 0.78f, 0.66f);
        // Subtle Pakistani kurta collar, front placket, buttons and chest pocket.
        AddPart(person, "Kameez standing collar", new Vector3(0f, 1.455f, -0.172f),
            new Vector3(0.23f, 0.105f, 0.055f), seam);
        AddPart(person, "Kameez front button placket", new Vector3(0f, 1.17f, -0.169f),
            new Vector3(0.075f, 0.47f, 0.025f), seam);
        for (int i = 0; i < 4; i++)
            AddSpherePart(person, "Kameez button " + (i + 1),
                new Vector3(0f, 1.34f - i * 0.115f, -0.188f),
                new Vector3(0.027f, 0.027f, 0.012f), button);
        AddPart(person, "Kameez left chest pocket", new Vector3(-0.17f, 1.22f, -0.174f),
            new Vector3(0.15f, 0.19f, 0.025f), seam);
        AddPart(person, "Kameez pocket top seam", new Vector3(-0.17f, 1.315f, -0.19f),
            new Vector3(0.15f, 0.018f, 0.018f), button);
        // Light fabric piping on the lower hem keeps details restrained at game scale.
        AddPart(person, "Kameez lower hem piping", new Vector3(0f, 0.535f, -0.166f),
            new Vector3(0.55f, 0.025f, 0.025f), seam);
    }

    private static void AddFaceDetails(Transform parent)
    {
        Color skin = new Color(0.62f, 0.42f, 0.30f);
        Color dark = new Color(0.08f, 0.055f, 0.04f);
        Color white = new Color(0.88f, 0.86f, 0.80f);
        AddSpherePart(parent, "Left ear", new Vector3(-0.215f, 1.86f, -0.005f), new Vector3(0.075f, 0.12f, 0.07f), skin);
        AddSpherePart(parent, "Right ear", new Vector3(0.215f, 1.86f, -0.005f), new Vector3(0.075f, 0.12f, 0.07f), skin);
        AddSpherePart(parent, "Left eye white", new Vector3(-0.095f, 1.91f, -0.185f), new Vector3(0.075f, 0.052f, 0.025f), white);
        AddSpherePart(parent, "Right eye white", new Vector3(0.095f, 1.91f, -0.185f), new Vector3(0.075f, 0.052f, 0.025f), white);
        AddSpherePart(parent, "Left pupil", new Vector3(-0.095f, 1.91f, -0.211f), new Vector3(0.027f, 0.037f, 0.014f), dark);
        AddSpherePart(parent, "Right pupil", new Vector3(0.095f, 1.91f, -0.211f), new Vector3(0.027f, 0.037f, 0.014f), dark);
        AddSpherePart(parent, "Left eyebrow", new Vector3(-0.095f, 1.995f, -0.183f), new Vector3(0.095f, 0.025f, 0.025f), dark);
        AddSpherePart(parent, "Right eyebrow", new Vector3(0.095f, 1.995f, -0.183f), new Vector3(0.095f, 0.025f, 0.025f), dark);
        AddSpherePart(parent, "Nose", new Vector3(0f, 1.82f, -0.205f), new Vector3(0.065f, 0.10f, 0.075f), skin);
        AddSpherePart(parent, "Mouth", new Vector3(0f, 1.735f, -0.185f), new Vector3(0.09f, 0.025f, 0.022f), dark);
    }

    private static GameObject AddSpherePart(Transform parent, string name, Vector3 localPosition, Vector3 localScale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        Renderer renderer = part.GetComponent<Renderer>();
        PakistanStreetRacing.PakistanGeneratedMaterialLifetime lifetime =
            parent.GetComponentInParent<PakistanStreetRacing.PakistanGeneratedMaterialLifetime>();
        if (lifetime == null)
            throw new System.InvalidOperationException("Generated Makkah Auto character parts must belong to a material lifetime root.");
        renderer.sharedMaterial = lifetime.GetOrCreate(color);
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        return part;
    }

    private static void AddFitterTool(Transform arm, string toolName)
    {
        GameObject tool = new GameObject("Fitter Tool - " + toolName);
        tool.transform.SetParent(arm, false);
        tool.transform.localPosition = new Vector3(0f, -0.43f, 0f);
        tool.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        AddPart(tool.transform, toolName + " Handle", Vector3.zero, new Vector3(0.045f, 0.30f, 0.045f), new Color(0.16f, 0.18f, 0.20f));
        AddPart(tool.transform, toolName + " Head", new Vector3(0f, 0.16f, 0f), new Vector3(toolName == "Spanner" ? 0.16f : 0.10f, 0.07f, 0.07f), new Color(0.68f, 0.72f, 0.76f));
    }


    private static void AddNpcNameplate(Transform parent, string label, int age)
    {
        string displayName;
        if (label.Contains("Mirza Maqsood")) displayName = "Mirza Maqsood";
        else if (label.Contains("Mahad")) displayName = "Mahad";
        else if (label.Contains("Shop worker")) displayName = "Shop Worker";
        else if (label.Contains("Hamza")) displayName = "Hamza";
        else if (label.Contains("Ahmar")) displayName = "Ahmar";
        else displayName = label.Split('-')[0].Trim();
        GameObject plate = new GameObject("NPC Nameplate - " + displayName);
        plate.transform.SetParent(parent, false);
        plate.transform.localPosition = new Vector3(0f, 2.55f, 0f);
        TextMesh text = plate.AddComponent<TextMesh>();
        text.text = displayName + "\nAge " + age;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.fontSize = 48;
        text.characterSize = 0.075f;
        text.color = Color.white;
        text.fontStyle = FontStyle.Bold;
        text.richText = false;
        plate.AddComponent<PakistanStreetRacing.MakkahAutoNpcNameplate>();
    }


    private static void AddBayNumber(Transform parent, string label, Vector3 position)
    {
        GameObject textObject = new GameObject(label);
        textObject.transform.SetParent(parent, false);
        textObject.transform.localPosition = position;
        TextMesh text = textObject.AddComponent<TextMesh>();
        text.text = label;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.fontSize = 48;
        text.characterSize = 0.075f;
        text.color = new Color(1f, 0.82f, 0.18f);
        text.fontStyle = FontStyle.Bold;
    }

    private static GameObject AddPart(Transform parent, string name, Vector3 localPosition, Vector3 localScale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        ColorPart(part, color);
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        return part;
    }

    private static void ColorPart(GameObject target, Color color)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer == null) return;
        PakistanStreetRacing.PakistanGeneratedMaterialLifetime lifetime =
            target.GetComponentInParent<PakistanStreetRacing.PakistanGeneratedMaterialLifetime>();
        if (lifetime == null)
            throw new System.InvalidOperationException("Generated Makkah Auto geometry must belong to a material lifetime root.");
        renderer.sharedMaterial = lifetime.GetOrCreate(color);
    }
}
#endif
