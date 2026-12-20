using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class ProceduralCarVisual : MonoBehaviour
    {
        [SerializeField] private Color bodyColor = new Color(0.08f, 0.28f, 0.62f);
        private readonly List<Renderer> paintParts = new List<Renderer>();
        private Transform visualRoot;
        private string builtStyle = string.Empty;

        private void Awake()
        {
            if (visualRoot == null)
            {
                Build("Street");
                SetPaint(bodyColor);
            }
        }

        public Renderer[] GetPaintRenderers() => paintParts.ToArray();

        public void ApplyDefinition(VehicleDefinition definition, Color paint)
        {
            string style = definition == null ? "Street" : definition.className;
            if (visualRoot == null || visualRoot.childCount == 0) Build(style);
            else ResizeForStyle(style);
            SetPaint(paint);
        }

        public void SetPaint(Color paint)
        {
            bodyColor = paint;
            for (int i = 0; i < paintParts.Count; i++)
                if (paintParts[i] != null && paintParts[i].material.HasProperty("_Color"))
                    paintParts[i].material.color = paint;
        }

        private void Build(string style)
        {
            if (visualRoot != null) Destroy(visualRoot.gameObject);
            GameObject root = new GameObject("Car Visual");
            visualRoot = root.transform;
            visualRoot.SetParent(transform, false);
            paintParts.Clear();

            float length = style.Contains("Pickup") || style.Contains("SUV") || style.Contains("Offroad") ? 4.0f : (style.Contains("Hatchback") || style.Contains("Kei") ? 3.35f : 3.65f);
            float width = style.Contains("SUV") || style.Contains("Offroad") ? 1.95f : 1.78f;
            float height = style.Contains("Van") ? 1.55f : (style.Contains("SUV") || style.Contains("Offroad") ? 1.35f : (style.Contains("Hatchback") ? 1.02f : 1.12f));
            CreatePart("Lower Body", PrimitiveType.Cube, new Vector3(0f, 0.02f, 0f), new Vector3(width, 0.48f, length), bodyColor, true);
            CreatePart("Upper Cabin", PrimitiveType.Cube, new Vector3(0f, 0.48f, -0.12f), new Vector3(width * 0.78f, height * 0.58f, length * 0.48f), bodyColor, true);
            CreatePart("Front Windshield", PrimitiveType.Cube, new Vector3(0f, 0.69f, length * 0.18f), new Vector3(width * 0.72f, 0.025f, 0.52f), new Color(0.08f,0.16f,0.22f), false);
            CreatePart("Rear Windshield", PrimitiveType.Cube, new Vector3(0f, 0.69f, -length * 0.34f), new Vector3(width * 0.7f, 0.025f, 0.38f), new Color(0.08f,0.16f,0.22f), false);
            CreatePart("Front Bumper", PrimitiveType.Cube, new Vector3(0f, -0.13f, length * 0.49f), new Vector3(width * 0.94f, 0.18f, 0.16f), new Color(0.12f,0.13f,0.15f), false);
            CreatePart("Rear Bumper", PrimitiveType.Cube, new Vector3(0f, -0.13f, -length * 0.49f), new Vector3(width * 0.94f, 0.18f, 0.16f), new Color(0.12f,0.13f,0.15f), false);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * width * 0.5f;
                CreatePart("Side Window", PrimitiveType.Cube, new Vector3(x * 0.79f, 0.68f, -0.10f), new Vector3(0.025f, 0.30f, length * 0.36f), new Color(0.06f,0.13f,0.19f), false);
                CreatePart("Headlamp", PrimitiveType.Cube, new Vector3(side * width * 0.34f, 0.02f, length * 0.49f), new Vector3(0.34f,0.13f,0.035f), new Color(0.92f,0.9f,0.72f), false);
                CreatePart("Tail Lamp", PrimitiveType.Cube, new Vector3(side * width * 0.34f, 0.03f, -length * 0.49f), new Vector3(0.3f,0.13f,0.04f), new Color(0.72f,0.04f,0.03f), false);
                for (int axle = -1; axle <= 1; axle += 2)
                    CreateWheel(new Vector3(side * width * 0.51f, -0.20f, axle * length * 0.32f));
            }
            CreatePart("Front Grille", PrimitiveType.Cube, new Vector3(0f,-0.01f,length*0.505f), new Vector3(width*0.28f,0.12f,0.04f), new Color(0.035f,0.04f,0.05f), false);
            if (style.Contains("Pickup"))
            {
                CreatePart("Pickup Bed Floor", PrimitiveType.Cube, new Vector3(0f,0.29f,-length*0.34f), new Vector3(width*0.82f,0.08f,length*0.27f), new Color(0.16f,0.17f,0.18f), false);
                CreatePart("Pickup Bed Left Rail", PrimitiveType.Cube, new Vector3(-width*0.40f,0.43f,-length*0.34f), new Vector3(0.08f,0.28f,length*0.27f), bodyColor, true);
                CreatePart("Pickup Bed Right Rail", PrimitiveType.Cube, new Vector3(width*0.40f,0.43f,-length*0.34f), new Vector3(0.08f,0.28f,length*0.27f), bodyColor, true);
            }
            visualRoot.localPosition = Vector3.zero;
            visualRoot.localRotation = Quaternion.identity;
        }

        private void ResizeForStyle(string style)
        {
            float length = style.Contains("Pickup") || style.Contains("SUV") || style.Contains("Offroad") ? 4.0f : (style.Contains("Hatchback") || style.Contains("Kei") ? 3.35f : 3.65f);
            float width = style.Contains("SUV") || style.Contains("Offroad") ? 1.95f : 1.78f;
            Transform body = visualRoot.Find("Lower Body");
            Transform cabin = visualRoot.Find("Upper Cabin");
            if (body != null) body.localScale = new Vector3(width,0.48f,length);
            if (cabin != null) cabin.localScale = new Vector3(width*0.78f, style.Contains("SUV") || style.Contains("Offroad") ? 0.78f : (style.Contains("Hatchback") ? 0.58f : 0.65f),length*0.48f);
        }

        private void CreateWheel(Vector3 position)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = "Alloy Wheel";
            wheel.transform.SetParent(visualRoot, false);
            wheel.transform.localPosition = position;
            wheel.transform.localRotation = Quaternion.Euler(0f,0f,90f);
            wheel.transform.localScale = new Vector3(0.72f,0.16f,0.72f);
            Renderer renderer = wheel.GetComponent<Renderer>();
            renderer.material.color = new Color(0.035f,0.04f,0.05f);
            Collider collider = wheel.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            CreatePart("Wheel Hub", PrimitiveType.Cylinder, position + new Vector3(Mathf.Sign(position.x)*0.09f,0f,0f), new Vector3(0.30f,0.17f,0.30f), new Color(0.48f,0.5f,0.53f), false);
        }

        private void CreatePart(string label, PrimitiveType type, Vector3 position, Vector3 scale, Color color, bool paintable)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = label;
            part.transform.SetParent(visualRoot, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Renderer renderer = part.GetComponent<Renderer>();
            renderer.material.color = color;
            if (paintable) paintParts.Add(renderer);
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
        }
    }
}