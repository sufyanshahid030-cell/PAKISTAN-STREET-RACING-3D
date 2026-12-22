using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Simple toll checkpoint. Player stops, pays the configured fee, then is released.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class TollPlaza : MonoBehaviour
    {
        [SerializeField] private string plazaName = "Pakistan Toll Plaza";
        [SerializeField, Min(0)] private int tollFee = 0;
        [SerializeField, Min(0.1f)] private float stopSpeedKph = 1.5f;
        [SerializeField, Min(0.1f)] private float inspectionSeconds = 0.8f;
        private ArcadeVehicleController vehicle;
        private PlayerProgression progression;
        private float stoppedTimer;
        private bool released;
        private bool charged;
        public string PlazaName => plazaName;
        public int TollFee => tollFee;
        public string Status { get; private set; } = "Toll plaza ahead";

        public void Configure(string displayName, int fee)
        {
            plazaName = string.IsNullOrWhiteSpace(displayName) ? "Pakistan Toll Plaza" : displayName;
            tollFee = Mathf.Max(0, fee);
        }

        private void Reset()
        {
            Collider trigger = GetComponent<Collider>();
            if (trigger != null) trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            ArcadeVehicleController found = other.GetComponentInParent<ArcadeVehicleController>();
            if (found == null || vehicle != null) return;
            vehicle = found;
            progression = FindObjectOfType<PlayerProgression>();
            stoppedTimer = 0f;
            released = false;
            charged = false;
            Status = "Please stop at " + plazaName;
        }

        private void Update()
        {
            if (vehicle == null || released) return;
            vehicle.SetTrafficStop(true);
            if (vehicle.SpeedKph > stopSpeedKph)
            {
                stoppedTimer = 0f;
                Status = "Slow down and stop at toll booth";
                return;
            }
            stoppedTimer += Time.deltaTime;
            if (stoppedTimer < inspectionSeconds)
            {
                Status = "Toll booth checking...";
                return;
            }
            if (!charged)
            {
                if (progression == null || !progression.TrySpendCash(tollFee))
                {
                    Status = "Toll payment unavailable";
                    return;
                }
                charged = true;
            }
            Status = tollFee == 0 ? "Toll cleared - have a safe journey" :
                "Toll paid Rs " + tollFee + " - barrier open";
            vehicle.SetTrafficStop(false);
            released = true;
        }

        private void OnTriggerExit(Collider other)
        {
            ArcadeVehicleController found = other.GetComponentInParent<ArcadeVehicleController>();
            if (found == null || found != vehicle || !released) return;
            vehicle.SetTrafficStop(false);
            vehicle = null;
            progression = null;
            released = false;
            charged = false;
        }
#if UNITY_EDITOR
        private void OnValidate()
        {
            tollFee = Mathf.Max(0, tollFee);
            stopSpeedKph = Mathf.Clamp(stopSpeedKph, 0.1f, 5f);
            inspectionSeconds = Mathf.Clamp(inspectionSeconds, 0.1f, 10f);
        }
#endif
    }
}
