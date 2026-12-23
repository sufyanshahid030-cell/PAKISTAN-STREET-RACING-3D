using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Local estate perimeter alarm. Armed state persists; intruder alerts remain latched until disarmed.</summary>
    public sealed class PakistanHomeSecuritySystem : MonoBehaviour
    {
        private const string ArmedKey = "PSR_PlayerHome_SecurityArmed";
        private Light alarmLight;
        private bool armed;
        private bool alarmActive;

        public bool IsArmed => armed;
        public bool AlarmActive => alarmActive;

        public void Configure(Light beacon)
        {
            alarmLight = beacon;
            armed = PlayerPrefs.GetInt(ArmedKey, 0) == 1;
            if (alarmLight != null) alarmLight.enabled = false;
        }

        public void SetArmed(bool value)
        {
            armed = value;
            if (!armed) alarmActive = false;
            PlayerPrefs.SetInt(ArmedKey, armed ? 1 : 0);
            PlayerPrefs.Save();
            UpdateBeacon();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!armed || other == null) return;
            if (other.transform.root == transform.root) return;
            if (other.GetComponentInParent<PakistanHomeSecurityGuard>() != null) return;
            if (other.GetComponentInParent<PlayerVehicleExitController>() != null ||
                other.GetComponentInParent<PlayerOnFootController>() != null ||
                other.GetComponentInParent<ArcadeVehicleController>() != null) return;
            alarmActive = true;
            UpdateBeacon();
        }

        private void Update()
        {
            if (alarmLight == null) return;
            if (!armed || !alarmActive)
            {
                alarmLight.enabled = false;
                return;
            }
            alarmLight.enabled = true;
            alarmLight.intensity = 1.5f + Mathf.PingPong(Time.time * 5f, 2.5f);
        }

        private void UpdateBeacon()
        {
            if (alarmLight != null) alarmLight.enabled = armed && alarmActive;
        }
    }
}