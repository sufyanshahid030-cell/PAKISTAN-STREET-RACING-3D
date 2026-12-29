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

        PakistanStreetRacing.MakkahAutoSupplierDeliveryBay delivery = bay.AddComponent<PakistanStreetRacing.MakkahAutoSupplierDeliveryBay>();
        delivery.Configure(van.transform, cartons.transform, storage.transform);
        Selection.activeGameObject = bay;
        EditorSceneManager.MarkSceneDirty(shop.scene);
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
