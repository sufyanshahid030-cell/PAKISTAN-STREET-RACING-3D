using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Creates a small visible customer queue outside the Makkah Auto showroom.</summary>
    public sealed class MakkahAutoCustomerQueue : MonoBehaviour
    {
        private static readonly string[] Names = { "Customer - Ali", "Customer - Bilal", "Customer - Usman" };
        private static readonly string[] Cars = { "Customer Car - Sedan", "Customer Car - Hatchback", "Customer Car - SUV" };
        private static readonly Color[] Paint = {
            new Color(0.12f, 0.28f, 0.62f), new Color(0.68f, 0.16f, 0.10f), new Color(0.16f, 0.18f, 0.20f)
        };
        private Transform queueRoot;

        private void Start()
        {
            if (queueRoot != null) return;
            GameObject root = new GameObject("Makkah Auto Customer Queue - Railway Road");
            queueRoot = root.transform;
            queueRoot.SetParent(transform, false);
            queueRoot.localPosition = new Vector3(0f, 0f, -13.4f);

            for (int i = 0; i < Names.Length; i++)
            {
                float x = -11f + i * 11f;
                CreateCustomer(i, x);
                CreateCustomerCar(i, x, -3.4f);
                CreateQueueMarker(i, x, -1.0f);
            }
        }

        private void CreateCustomer(int index, float x)
        {
            GameObject person = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            person.name = Names[index] + " - Waiting";
            person.transform.SetParent(queueRoot, false);
            person.transform.localPosition = new Vector3(x, 0.95f, 0f);
            person.transform.localScale = new Vector3(0.62f, 0.95f, 0.62f);
            Collider collider = person.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Renderer body = person.GetComponent<Renderer>();
            if (body != null) body.material.color = index == 0 ? new Color(0.18f, 0.38f, 0.58f) :
                index == 1 ? new Color(0.42f, 0.28f, 0.16f) : new Color(0.18f, 0.42f, 0.28f);

            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Customer Head";
            head.transform.SetParent(person.transform, false);
            head.transform.localPosition = new Vector3(0f, 0.78f, 0f);
            head.transform.localScale = new Vector3(0.62f, 0.62f, 0.62f);
            Collider headCollider = head.GetComponent<Collider>();
            if (headCollider != null) Destroy(headCollider);
            Renderer face = head.GetComponent<Renderer>();
            if (face != null) face.material.color = new Color(0.62f, 0.43f, 0.31f);

            GameObject label = new GameObject("Customer Queue Nameplate");
            label.transform.SetParent(person.transform, false);
            label.transform.localPosition = new Vector3(0f, 1.15f, 0f);
            TextMesh text = label.AddComponent<TextMesh>();
            text.text = Names[index].Replace("Customer - ", "") + "\\nWAITING";
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 40;
            text.characterSize = 0.065f;
            text.color = Color.white;
            text.fontStyle = FontStyle.Bold;
            label.AddComponent<MakkahAutoNpcNameplate>();
        }

        private void CreateCustomerCar(int index, float x, float z)
        {
            GameObject car = new GameObject(Cars[index]);
            car.transform.SetParent(queueRoot, false);
            car.transform.localPosition = new Vector3(x, 0.52f, z);
            car.transform.localScale = Vector3.one;
            AddCarPart(car.transform, "Body", new Vector3(0f, 0.1f, 0f),
                index == 2 ? new Vector3(2.25f, 0.75f, 4.1f) : new Vector3(2.0f, 0.62f, 3.8f), Paint[index]);
            AddCarPart(car.transform, "Cabin", new Vector3(0f, 0.68f, -0.12f),
                index == 1 ? new Vector3(1.55f, 0.65f, 1.75f) : new Vector3(1.55f, 0.72f, 1.9f),
                new Color(0.10f, 0.14f, 0.18f));
            for (int side = -1; side <= 1; side += 2)
            for (int axle = -1; axle <= 1; axle += 2)
            {
                GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.name = "Customer Car Wheel";
                wheel.transform.SetParent(car.transform, false);
                wheel.transform.localPosition = new Vector3(side * 1.02f, -0.20f, axle * 1.22f);
                wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                wheel.transform.localScale = new Vector3(0.32f, 0.16f, 0.32f);
                Collider wheelCollider = wheel.GetComponent<Collider>();
                if (wheelCollider != null) Destroy(wheelCollider);
                Renderer wheelRenderer = wheel.GetComponent<Renderer>();
                if (wheelRenderer != null) wheelRenderer.material.color = new Color(0.045f, 0.05f, 0.055f);
            }
        }

        private void CreateQueueMarker(int index, float x, float z)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.name = "Customer Queue Parking Bay " + (index + 1);
            marker.transform.SetParent(queueRoot, false);
            marker.transform.localPosition = new Vector3(x, 0.025f, z - 3.4f);
            marker.transform.localScale = new Vector3(4.0f, 0.05f, 7.0f);
            Collider markerCollider = marker.GetComponent<Collider>();
            if (markerCollider != null) Destroy(markerCollider);
            Renderer renderer = marker.GetComponent<Renderer>();
            if (renderer != null) renderer.material.color = new Color(0.85f, 0.55f, 0.08f);
        }

        private static void AddCarPart(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null) renderer.material.color = color;
        }
    }
}
