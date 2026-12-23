using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Local mansion lighting, furniture activities and a simple guarded visitor desk.</summary>
    public sealed class PakistanPlayerHomeLifestyle : MonoBehaviour
    {
        private const string LightsKey = "PSR_PlayerHome_RoomLights";
        private Light[] roomLights = new Light[0];
        private Transform guard;\n        private PakistanPlayerHomeGate gateController;
        private bool lightsOn;
        private int activityCount;
        private int approvedVisitors;
        private int deniedVisitors;
        private string visitorStatus = "Gate is clear. No visitor waiting.";
        private float nextVisitorAt;

        public bool LightsOn => lightsOn;
        public int ActivityCount => activityCount;
        public int ApprovedVisitors => approvedVisitors;
        public int DeniedVisitors => deniedVisitors;
        public string VisitorStatus => visitorStatus;

        public void Configure(Light[] lights, Transform securityGuard, PakistanPlayerHomeGate gate)
        {
            roomLights = lights ?? new Light[0];
            guard = securityGuard;\n            gateController = gate;
            lightsOn = PlayerPrefs.GetInt(LightsKey, 1) == 1;
            ApplyLights();
        }

        private void Update()
        {
            // A visitor request is a gameplay event, not an unsolicited real-time network call.
            if (nextVisitorAt <= 0f) nextVisitorAt = Time.time + 75f;
            if (Time.time >= nextVisitorAt)
            {
                visitorStatus = "Visitor at main gate. Guard is waiting for your decision.";
                if (guard != null) guard.localScale = new Vector3(1.08f, 1f, 1.08f);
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
            PakistanPlayerHomeGate gate = GetComponentInParent<Transform>() != null
                ? GetComponentInParent<Transform>().GetComponentInChildren<PakistanPlayerHomeGate>() : null;
            if (gate != null) gate.SetOpen(true);
            if (guard != null) guard.localScale = Vector3.one;
        }

        public void DenyVisitor()
        {
            if (!visitorStatus.StartsWith("Visitor at main gate")) return;
            deniedVisitors++;
            PlayerPrefs.SetInt("PSR_PlayerHome_VisitorsDenied", deniedVisitors);
            PlayerPrefs.Save();
            visitorStatus = "Visitor denied. Guard keeps the gate closed.";
            if (guard != null) guard.localScale = Vector3.one;
        }

        private void Awake()
        {
            activityCount = PlayerPrefs.GetInt("PSR_PlayerHome_Activities", 0);
            approvedVisitors = PlayerPrefs.GetInt("PSR_PlayerHome_VisitorsApproved", 0);
            deniedVisitors = PlayerPrefs.GetInt("PSR_PlayerHome_VisitorsDenied", 0);
        }
    }
}