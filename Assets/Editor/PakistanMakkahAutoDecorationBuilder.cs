#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public static class PakistanMakkahAutoDecorationBuilder
{
    public static void BuildSahiwal()
    {
        GameObject root = new GameObject("MAKKAH AUTO - Railway Road Flagship Decoration Centre");
        root.transform.position = new Vector3(38f, 0f, -18f);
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

        // Fictionalized, non-photorealistic shop NPCs based on the user's requested roles.
        CreatePerson(root.transform, "Owner - Dari wala uncle", new Vector3(-5f, 0f, 0f), true, 1.0f, new Color(0.22f, 0.25f, 0.28f), true);
        CreatePerson(root.transform, "Owner ka jawan beta", new Vector3(-2.8f, 0f, 0f), false, 0.96f, new Color(0.08f, 0.28f, 0.52f), false);
        CreatePerson(root.transform, "Shop worker - thora heavy", new Vector3(-0.5f, 0f, 1f), false, 1.08f, new Color(0.30f, 0.36f, 0.22f), false);
        CreatePerson(root.transform, "Hamza - slim fitter", new Vector3(5f, 0f, 5f), false, 0.92f, new Color(0.10f, 0.32f, 0.42f), false);
        CreatePerson(root.transform, "Ahmar - average fitter", new Vector3(7.5f, 0f, 5f), false, 1.0f, new Color(0.50f, 0.20f, 0.12f), false);
        AddPart(root.transform, "Fitting bay work platform", new Vector3(6f, 0.12f, 10f), new Vector3(13f, 0.24f, 8f), new Color(0.22f, 0.24f, 0.26f));
    }

    private static void CreatePerson(Transform parent, string label, Vector3 position, bool beard, float scale, Color shirt, bool cap)
    {
        GameObject person = new GameObject(label);
        person.transform.SetParent(parent, false);
        person.transform.localPosition = position;
        person.transform.localScale = Vector3.one * scale;
        if (label.Contains("fitter")) person.AddComponent<PakistanStreetRacing.MakkahAutoFitterAnimation>();
        AddPart(person.transform, "Body", new Vector3(0f, 1.0f, 0f), new Vector3(0.58f, 1.0f, 0.32f), shirt);
        AddPart(person.transform, "Head", new Vector3(0f, 1.85f, 0f), new Vector3(0.42f, 0.48f, 0.40f), new Color(0.62f, 0.42f, 0.30f));
        AddPart(person.transform, beard ? "Full beard" : "Hair", new Vector3(0f, 1.68f, -0.12f), new Vector3(0.36f, 0.25f, 0.25f), new Color(0.08f, 0.06f, 0.045f));
        if (cap) AddPart(person.transform, "Traditional cap", new Vector3(0f, 2.12f, 0f), new Vector3(0.48f, 0.13f, 0.44f), new Color(0.12f, 0.12f, 0.13f));
        for (int side = -1; side <= 1; side += 2)
        {
            AddPart(person.transform, "Arm", new Vector3(side * 0.38f, 1.05f, 0f), new Vector3(0.16f, 0.78f, 0.16f), shirt);
            AddPart(person.transform, "Leg", new Vector3(side * 0.16f, 0.35f, 0f), new Vector3(0.19f, 0.70f, 0.19f), new Color(0.12f, 0.13f, 0.15f));
        }
    }

    private static void AddPart(Transform parent, string name, Vector3 localPosition, Vector3 localScale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        ColorPart(part, color);
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
    }

    private static void ColorPart(GameObject target, Color color)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer == null) return;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader != null) { Material material = new Material(shader); material.color = color; renderer.sharedMaterial = material; }
    }
}
#endif
