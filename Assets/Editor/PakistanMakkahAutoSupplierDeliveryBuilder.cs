#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class PakistanMakkahAutoSupplierDeliveryBuilder
{
    private const string RootName = "MAKKAH AUTO - Railway Road Flagship Decoration Centre";

    [MenuItem("PSR/Businesses/Build Makkah Auto Supplier Delivery Bay")]
    public static void BuildDeliveryBay()
    {
        GameObject shop = GameObject.Find(RootName);
        if (shop == null)
        {
            EditorUtility.DisplayDialog("Makkah Auto not found", "Build the Sahiwal Railway Road Makkah Auto shop first.", "OK");
            return;
        }

        Transform existing = shop.transform.Find("SUPPLIER DELIVERY BAY - VAN AND STORAGE");
        if (existing != null)
        {
            Selection.activeGameObject = existing.gameObject;
            EditorUtility.DisplayDialog("Delivery bay already exists", "Existing supplier delivery bay selected; no duplicate was created.", "OK");
            return;
        }

        GameObject bay = new GameObject("SUPPLIER DELIVERY BAY - VAN AND STORAGE");
        Undo.RegisterCreatedObjectUndo(bay, "Build Makkah Auto Supplier Delivery Bay");
        bay.transform.SetParent(shop.transform, false);
        bay.transform.localPosition = new Vector3(19f, 0f, 17f);

        Part(bay.transform, "Receiving dock concrete pad", new Vector3(0f, 0.12f, 0f), new Vector3(17f, 0.24f, 13f), new Color(0.28f, 0.30f, 0.32f));
        Part(bay.transform, "Yellow unloading safety line", new Vector3(-5.8f, 0.26f, 0f), new Vector3(0.12f, 0.04f, 11f), new Color(1f, 0.72f, 0.08f));
        Part(bay.transform, "Receiving dock wall", new Vector3(0f, 2.4f, 6.2f), new Vector3(16f, 4.8f, 0.3f), new Color(0.16f, 0.21f, 0.25f));
        Part(bay.transform, "SUPPLIER RECEIVING sign", new Vector3(0f, 5.2f, 5.98f), new Vector3(8f, 0.75f, 0.16f), new Color(0.04f, 0.42f, 0.62f));

        GameObject van = new GameObject("Makkah Auto supplier delivery van");
        van.transform.SetParent(bay.transform, false);
        van.transform.localPosition = new Vector3(0f, 0f, -3.2f);
        Part(van.transform, "Van cargo body", new Vector3(0f, 1.65f, 0.3f), new Vector3(5.5f, 2.6f, 6.2f), new Color(0.88f, 0.89f, 0.87f));
        Part(van.transform, "Van front cab", new Vector3(0f, 1.55f, -3.25f), new Vector3(5.35f, 2.3f, 2.0f), new Color(0.12f, 0.28f, 0.38f));
        Part(van.transform, "Van windscreen", new Vector3(0f, 2.05f, -4.28f), new Vector3(4.3f, 1.0f, 0.08f), new Color(0.12f, 0.35f, 0.48f));
        Part(van.transform, "Van Makkah Auto supplier decal", new Vector3(0f, 1.85f, -0.1f), new Vector3(4.6f, 0.48f, 0.06f), new Color(0.04f, 0.48f, 0.68f));
        for (int side = -1; side <= 1; side += 2)
        {
            for (int axle = 0; axle < 2; axle++)
            {
                GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.name = "Delivery van rubber wheel";
                wheel.transform.SetParent(van.transform, false);
                wheel.transform.localPosition = new Vector3(side * 2.72f, 0.68f, axle == 0 ? -3.1f : 2.0f);
                wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                wheel.transform.localScale = new Vector3(1.25f, 0.34f, 1.25f);
                RemoveCollider(wheel);
                Paint(wheel, new Color(0.07f, 0.08f, 0.09f));
            }
        }

        GameObject storage = new GameObject("Auto accessories receiving shelves");
        storage.transform.SetParent(bay.transform, false);
        storage.transform.localPosition = new Vector3(5.3f, 0f, 1.3f);
        for (int level = 0; level < 3; level++)
        {
            Part(storage.transform, "Steel shelf level " + (level + 1), new Vector3(0f, 0.8f + level * 1.35f, 0f), new Vector3(4.6f, 0.12f, 2.0f), new Color(0.25f, 0.31f, 0.36f));
            for (int bin = 0; bin < 4; bin++)
            {
                Part(storage.transform, "Parts storage bin " + level + "-" + bin, new Vector3(-1.65f + bin * 1.1f, 1.15f + level * 1.35f, -0.15f), new Vector3(0.82f, 0.55f, 1.25f), new Color(0.12f, 0.36f + 0.04f * level, 0.48f));
                string[] binCodes = { "LED-A01", "INT-B02", "ELE-C03", "CAB-D04", "EXT-E05", "KIT-F06" };
                GameObject codeLabel = new GameObject("Bin code label " + level + "-" + bin);
                codeLabel.transform.SetParent(storage.transform, false);
                codeLabel.transform.localPosition = new Vector3(-1.65f + bin * 1.1f, 1.15f + level * 1.35f, -0.81f);
                TextMesh label = codeLabel.AddComponent<TextMesh>();
                label.text = binCodes[(level * 4 + bin) % binCodes.Length];
                label.fontSize = 38;
                label.characterSize = 0.035f;
                label.anchor = TextAnchor.MiddleCenter;
                label.alignment = TextAlignment.Center;
                label.color = Color.white;
            }
        }

        GameObject cartons = new GameObject("Delivery Cartons");
        cartons.transform.SetParent(bay.transform, false);
        cartons.transform.localPosition = new Vector3(0f, 0.3f, -0.2f);
        for (int i = 0; i < 6; i++)
        {
            GameObject carton = GameObject.CreatePrimitive(PrimitiveType.Cube);
            carton.name = "Auto parts carton " + (i + 1);
            carton.transform.SetParent(cartons.transform, false);
            carton.transform.localPosition = new Vector3(-1.6f + (i % 3) * 1.6f, 0.45f + (i / 3) * 0.95f, 0.5f);
            carton.transform.localScale = new Vector3(1.35f, 0.82f, 1.15f);
            RemoveCollider(carton);
            Paint(carton, new Color(0.62f, 0.43f, 0.23f));
        }

        GameObject palletJack = new GameObject("Manual pallet jack");
        palletJack.transform.SetParent(bay.transform, false);
        palletJack.transform.localPosition = new Vector3(-5.3f, 0f, 1.5f);
        Part(palletJack.transform, "Pallet jack forks", new Vector3(0f, 0.22f, -0.9f), new Vector3(0.22f, 0.12f, 2.2f), new Color(0.75f, 0.12f, 0.08f));
        Part(palletJack.transform, "Pallet jack handle", new Vector3(0f, 0.85f, 0.45f), new Vector3(0.12f, 1.3f, 0.12f), new Color(0.75f, 0.12f, 0.08f));
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = "Pallet jack wheel";
            wheel.transform.SetParent(palletJack.transform, false);
            wheel.transform.localPosition = new Vector3(side * 0.28f, 0.16f, -0.72f);
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            wheel.transform.localScale = new Vector3(0.32f, 0.12f, 0.32f);
            RemoveCollider(wheel);
            Paint(wheel, new Color(0.08f, 0.09f, 0.1f));
        }

        GameObject driver = new GameObject("Supplier Delivery Driver");
        driver.transform.SetParent(bay.transform, false);
        driver.transform.localPosition = new Vector3(-6.2f, 0f, 1.8f);
        Part(driver.transform, "Driver torso - navy work shirt", new Vector3(0f, 1.15f, 0f), new Vector3(0.72f, 1.05f, 0.42f), new Color(0.08f, 0.18f, 0.28f));
        Part(driver.transform, "Driver high visibility yellow safety vest", new Vector3(0f, 1.22f, -0.225f), new Vector3(0.78f, 0.78f, 0.055f), new Color(0.88f, 0.9f, 0.12f));
        GameObject dutyTag = new GameObject("Receiving and put-away staff duty label");
        dutyTag.transform.SetParent(driver.transform, false);
        dutyTag.transform.localPosition = new Vector3(0f, 2.55f, 0f);
        TextMesh dutyText = dutyTag.AddComponent<TextMesh>();
        dutyText.text = "RECEIVING / PUT-AWAY";
        dutyText.fontSize = 42;
        dutyText.characterSize = 0.045f;
        dutyText.anchor = TextAnchor.MiddleCenter;
        dutyText.alignment = TextAlignment.Center;
        dutyText.color = new Color(0.95f, 0.95f, 0.88f);
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Driver head";
        head.transform.SetParent(driver.transform, false);
        head.transform.localPosition = new Vector3(0f, 2.0f, 0f);
        head.transform.localScale = new Vector3(0.48f, 0.55f, 0.46f);
        RemoveCollider(head);
        Paint(head, new Color(0.55f, 0.36f, 0.25f));
        Part(driver.transform, "Driver left arm", new Vector3(-0.48f, 1.25f, 0.12f), new Vector3(0.22f, 0.9f, 0.24f), new Color(0.08f, 0.18f, 0.28f));
        Part(driver.transform, "Driver right arm", new Vector3(0.48f, 1.25f, 0.12f), new Vector3(0.22f, 0.9f, 0.24f), new Color(0.08f, 0.18f, 0.28f));
        Part(driver.transform, "Driver left trouser leg", new Vector3(-0.2f, 0.42f, 0f), new Vector3(0.27f, 0.85f, 0.32f), new Color(0.12f, 0.14f, 0.18f));
        Part(driver.transform, "Driver right trouser leg", new Vector3(0.2f, 0.42f, 0f), new Vector3(0.27f, 0.85f, 0.32f), new Color(0.12f, 0.14f, 0.18f));
        GameObject cap = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        cap.name = "Driver dark work cap";
        cap.transform.SetParent(driver.transform, false);
        cap.transform.localPosition = new Vector3(0f, 2.28f, 0f);
        cap.transform.localScale = new Vector3(0.5f, 0.18f, 0.48f);
        RemoveCollider(cap);
        Paint(cap, new Color(0.04f, 0.06f, 0.08f));

        // Dedicated inspection bench between unloading and storage.
        GameObject inspection = new GameObject("INCOMING PARTS INSPECTION STATION");
        inspection.transform.SetParent(bay.transform, false);
        inspection.transform.localPosition = new Vector3(-1.0f, 0f, 3.0f);
        Part(inspection.transform, "Inspection worktop stainless steel", new Vector3(0f, 1.05f, 0f), new Vector3(4.0f, 0.16f, 1.55f), new Color(0.56f, 0.61f, 0.64f));
        for (int leg = -1; leg <= 1; leg += 2)
        {
            for (int depth = -1; depth <= 1; depth += 2)
                Part(inspection.transform, "Inspection bench leg", new Vector3(leg * 1.72f, 0.48f, depth * 0.62f), new Vector3(0.13f, 0.96f, 0.13f), new Color(0.22f, 0.26f, 0.29f));
        }
        Part(inspection.transform, "Inspection checklist clipboard", new Vector3(-1.05f, 1.17f, -0.12f), new Vector3(0.72f, 0.035f, 0.95f), new Color(0.16f, 0.22f, 0.25f));
        Part(inspection.transform, "Inspection sample auto part", new Vector3(0.15f, 1.28f, 0.08f), new Vector3(0.62f, 0.28f, 0.48f), new Color(0.12f, 0.32f, 0.42f));
        Part(inspection.transform, "Inspection weighing scale", new Vector3(1.25f, 1.18f, 0.12f), new Vector3(0.72f, 0.12f, 0.62f), new Color(0.12f, 0.14f, 0.16f));
        Label(inspection.transform, "Inspection station checklist", "CHECK PO  /  COUNT QTY  /  CHECK DAMAGE", new Vector3(0f, 2.15f, -0.78f), 30, new Color(0.95f, 0.96f, 0.92f));

        // Red, physically separated quarantine cage for rejected or suspect cartons.
        GameObject quarantine = new GameObject("RED QUARANTINE AND REJECTED STOCK CAGE");
        quarantine.transform.SetParent(bay.transform, false);
        quarantine.transform.localPosition = new Vector3(-6.0f, 0f, 4.1f);
        Color cageRed = new Color(0.72f, 0.12f, 0.10f);
        for (int x = -1; x <= 1; x += 2)
        {
            for (int z = -1; z <= 1; z += 2)
                Part(quarantine.transform, "Quarantine cage red corner post", new Vector3(x * 1.35f, 1.25f, z * 0.95f), new Vector3(0.12f, 2.5f, 0.12f), cageRed);
            Part(quarantine.transform, "Quarantine cage upper rail", new Vector3(x * 1.35f, 2.45f, 0f), new Vector3(0.12f, 0.12f, 1.9f), cageRed);
            Part(quarantine.transform, "Quarantine cage lower rail", new Vector3(x * 1.35f, 0.25f, 0f), new Vector3(0.12f, 0.12f, 1.9f), cageRed);
        }
        for (int z = -1; z <= 1; z += 2)
        {
            Part(quarantine.transform, "Quarantine cage side top rail", new Vector3(0f, 2.45f, z * 0.95f), new Vector3(2.7f, 0.12f, 0.12f), cageRed);
            Part(quarantine.transform, "Quarantine cage side lower rail", new Vector3(0f, 0.25f, z * 0.95f), new Vector3(2.7f, 0.12f, 0.12f), cageRed);
            for (int bar = -2; bar <= 2; bar++)
                Part(quarantine.transform, "Quarantine mesh vertical bar", new Vector3(bar * 0.45f, 1.3f, z * 0.95f), new Vector3(0.045f, 2.1f, 0.045f), new Color(0.42f, 0.45f, 0.47f));
        }
        for (int bar = -2; bar <= 2; bar++)
            Part(quarantine.transform, "Quarantine mesh front bar", new Vector3(bar * 0.45f, 1.3f, -0.95f), new Vector3(0.045f, 2.1f, 0.045f), new Color(0.42f, 0.45f, 0.47f));
        Part(quarantine.transform, "Quarantine red warning header", new Vector3(0f, 2.75f, -1.02f), new Vector3(2.9f, 0.48f, 0.12f), cageRed);
        Label(quarantine.transform, "QUARANTINE sign", "HOLD  /  REJECTED", new Vector3(0f, 2.78f, -1.10f), 34, Color.white);
        Part(quarantine.transform, "Quarantine isolated carton", new Vector3(0f, 0.55f, 0.1f), new Vector3(1.1f, 0.9f, 0.9f), new Color(0.52f, 0.34f, 0.20f));

        // Green acceptance staging rack: accepted goods wait here before put-away.
        GameObject accepted = new GameObject("GREEN ACCEPTED STOCK STAGING RACK");
        accepted.transform.SetParent(bay.transform, false);
        accepted.transform.localPosition = new Vector3(4.2f, 0f, 4.0f);
        Color acceptedGreen = new Color(0.12f, 0.48f, 0.27f);
        for (int level = 0; level < 2; level++)
        {
            Part(accepted.transform, "Accepted staging shelf " + level, new Vector3(0f, 0.45f + level * 1.05f, 0f), new Vector3(3.1f, 0.12f, 1.45f), acceptedGreen);
            for (int box = 0; box < 3; box++)
                Part(accepted.transform, "Accepted stock carton " + level + "-" + box, new Vector3(-0.95f + box * 0.95f, 0.78f + level * 1.05f, 0f), new Vector3(0.72f, 0.5f, 0.95f), new Color(0.64f, 0.46f, 0.25f));
        }
        for (int side = -1; side <= 1; side += 2)
            Part(accepted.transform, "Accepted rack upright", new Vector3(side * 1.48f, 1.05f, 0f), new Vector3(0.12f, 2.1f, 1.35f), acceptedGreen);
        Part(accepted.transform, "Accepted stock green header", new Vector3(0f, 2.45f, -0.78f), new Vector3(3.2f, 0.48f, 0.12f), acceptedGreen);
        Label(accepted.transform, "Accepted stock sign", "ACCEPTED  /  PUT-AWAY", new Vector3(0f, 2.48f, -0.86f), 32, Color.white);

        PakistanStreetRacing.MakkahAutoSupplierDeliveryBay delivery = bay.AddComponent<PakistanStreetRacing.MakkahAutoSupplierDeliveryBay>();
        delivery.Configure(van.transform, cartons.transform, storage.transform);
        Selection.activeGameObject = bay;
        EditorSceneManager.MarkSceneDirty(shop.scene);
    }

    private static void Label(Transform parent, string name, string value, Vector3 position, int fontSize, Color color)
    {
        GameObject labelObject = new GameObject(name);
        labelObject.transform.SetParent(parent, false);
        labelObject.transform.localPosition = position;
        TextMesh label = labelObject.AddComponent<TextMesh>();
        label.text = value;
        label.fontSize = fontSize;
        label.characterSize = 0.04f;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.color = color;
    }

    private static GameObject Part(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        RemoveCollider(part);
        Paint(part, color);
        return part;
    }

    private static void RemoveCollider(GameObject target)
    {
        Collider collider = target.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
    }

    private static void Paint(GameObject target, Color color)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (renderer == null || shader == null) return;
        Material material = new Material(shader);
        material.color = color;
        renderer.sharedMaterial = material;
    }
}
#endif
