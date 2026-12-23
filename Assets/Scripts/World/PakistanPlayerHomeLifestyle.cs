using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Local mansion lighting, furniture activities and a simple guarded visitor desk.</summary>
    public sealed class PakistanPlayerHomeLifestyle : MonoBehaviour
    {
        private const string LightsKey = "PSR_PlayerHome_RoomLights";
        private Light[] roomLights = new Light[0];
        private Transform guard;
        private PakistanPlayerHomeGate gateController;
        private bool lightsOn;
        private int activityCount;
        private int approvedVisitors;
        private int deniedVisitors;
        private string visitorStatus = "Gate is clear. No visitor waiting.";
        private float nextVisitorAt;
        private GameObject visitorRoot;
        private Transform visitorVehicle;
        private bool visitorApproved;
        private float visitorExitAt;
        private Vector3 visitorDestination;

        public bool LightsOn => lightsOn;
        public int ActivityCount => activityCount;
        public int ApprovedVisitors => approvedVisitors;
        public int DeniedVisitors => deniedVisitors;
        public string VisitorStatus => visitorStatus;

        public void Configure(Light[] lights, Transform securityGuard, PakistanPlayerHomeGate gate)
        {
            roomLights = lights ?? new Light[0];
            guard = securityGuard;
            gateController = gate;
            lightsOn = PlayerPrefs.GetInt(LightsKey, 1) == 1;
            ApplyLights();
        }

        private void Update()
        {
            UpdateVisitor();
            // A visitor request is a gameplay event, not an unsolicited real-time network call.
            if (nextVisitorAt <= 0f) nextVisitorAt = Time.time + 75f;
            if (Time.time >= nextVisitorAt)
            {
                SpawnVisitorAtGate();
                nextVisitorAt = Time.time + 75f;
            }
        }

        public void ToggleRoomLights()
        {
            lightsOn = !lightsOn;
            PlayerPrefs.SetInt(LightsKey, lightsOn ? 1 : 0);
            PlayerPrefs.Save();
            ApplyLights();
        }

        private void ApplyLights()
        {
            if (roomLights == null) return;
            foreach (Light roomLight in roomLights)
                if (roomLight != null) roomLight.enabled = lightsOn;
        }

        public void UseActivity(string activity)
        {
            if (string.IsNullOrEmpty(activity)) return;
            activityCount++;
            PlayerPrefs.SetInt("PSR_PlayerHome_Activities", activityCount);
            PlayerPrefs.Save();
            visitorStatus = activity + " used. Home activity saved.";
        }

        public void ApproveVisitor()
        {
            if (!visitorStatus.StartsWith("Visitor at main gate")) return;
            approvedVisitors++;
            PlayerPrefs.SetInt("PSR_PlayerHome_VisitorsApproved", approvedVisitors);
            PlayerPrefs.Save();
            visitorStatus = "Visitor approved. Guard is opening the main gate.";
            visitorApproved = true;
            visitorExitAt = Time.time + 24f;
            if (gateController != null) gateController.SetOpen(true);
            if (visitorVehicle == null) ClearVisitor();
            if (guard != null) guard.localScale = Vector3.one;
        }

        public void DenyVisitor()
        {
            if (!visitorStatus.StartsWith("Visitor at main gate")) return;
            deniedVisitors++;
            PlayerPrefs.SetInt("PSR_PlayerHome_VisitorsDenied", deniedVisitors);
            PlayerPrefs.Save();
            visitorStatus = "Visitor denied. Guard keeps the gate closed.";
            ClearVisitor();
            if (guard != null) guard.localScale = Vector3.one;
        }

        private void SpawnVisitorAtGate()
        {
            ClearVisitor();
            visitorApproved = false;
            visitorStatus = "Visitor at main gate. Guard is waiting for your decision.";
            if (guard != null) guard.localScale = new Vector3(1.08f, 1f, 1.08f);
            Vector3 gatePosition = gateController != null ? gateController.transform.position : transform.position;
            visitorRoot = new GameObject("Home Visitor - Ahmed");
            visitorRoot.transform.SetParent(transform, true);
            visitorRoot.transform.position = gatePosition + new Vector3(0f, 0f, -9f);
            visitorVehicle = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
            visitorVehicle.name = "Visitor Sedan";
            visitorVehicle.SetParent(visitorRoot.transform, false);
            visitorVehicle.localPosition = new Vector3(-2f, 0.85f, -1f);
            visitorVehicle.localScale = new Vector3(2.1f, 0.85f, 4f);
            Renderer carRenderer = visitorVehicle.GetComponent<Renderer>();
            if (carRenderer != null)
            {
                Material carMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                if (carMaterial.shader == null) carMaterial = new Material(Shader.Find("Standard"));
                carMaterial.color = new Color(0.16f, 0.28f, 0.48f);
                carRenderer.sharedMaterial = carMaterial;
            }
            for (int i = 0; i < 4; i++)
            {
                GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.name = "Visitor Car Wheel " + i;
                wheel.transform.SetParent(visitorRoot.transform, false);
                wheel.transform.localScale = new Vector3(0.24f, 0.18f, 0.72f);
                wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                wheel.transform.localPosition = new Vector3(i % 2 == 0 ? -3.05f : -0.95f, 0.45f, i < 2 ? -2.15f : 0.15f);
            }
            GameObject guest = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            guest.name = "Visitor Ahmed";
            guest.transform.SetParent(visitorRoot.transform, false);
            guest.transform.localPosition = new Vector3(1.4f, 1f, -1f);
            guest.transform.localScale = new Vector3(0.48f, 0.95f, 0.48f);
            GameObject label = new GameObject("Visitor Nameplate - Ahmed");
            label.transform.SetParent(visitorRoot.transform, false);
            label.transform.localPosition = new Vector3(1.4f, 3f, -1f);
            TextMesh name = label.AddComponent<TextMesh>();
            name.text = "AHMED - VISITOR";
            name.fontSize = 42;
            name.characterSize = 0.07f;
            name.anchor = TextAnchor.MiddleCenter;
            name.color = new Color(1f, 0.88f, 0.56f);
            visitorDestination = gatePosition + new Vector3(0f, 0f, 12f);
        }

        private void UpdateVisitor()
        {
            if (visitorRoot == null || !visitorApproved || visitorVehicle == null) return;
            Vector3 target = visitorDestination + new Vector3(-2f, 0.85f, -1f);
            visitorVehicle.position = Vector3.MoveTowards(visitorVehicle.position, target, 2.2f * Time.deltaTime);
            if (Vector3.Distance(visitorVehicle.position, target) < 0.12f && Time.time >= visitorExitAt)
            {
                ClearVisitor();
                visitorStatus = "Visitor Ahmed has arrived. Gate is ready to close.";
                if (gateController != null) gateController.SetOpen(false);
            }
        }

        private void ClearVisitor()
        {
            if (visitorRoot != null) Destroy(visitorRoot);
            visitorRoot = null;
            visitorVehicle = null;
            visitorApproved = false;
        }

        private void Awake()
        {
            activityCount = PlayerPrefs.GetInt("PSR_PlayerHome_Activities", 0);
            approvedVisitors = PlayerPrefs.GetInt("PSR_PlayerHome_VisitorsApproved", 0);
            deniedVisitors = PlayerPrefs.GetInt("PSR_PlayerHome_VisitorsDenied", 0);
        }
    }
}