using UnityEngine;

namespace PakistanStreetRacing
{
    public enum HospitalType { Government, Private }

    [RequireComponent(typeof(Collider))]
    public sealed class HospitalFacility : MonoBehaviour
    {
        [SerializeField] private HospitalType hospitalType;
        private PlayerMedicalProfile patient;
        private bool operationInProgress;
        private float operationRemaining;
        private string procedureStatus = "";
        private Light operatingTheatreLight;
        private const float OperationDurationSeconds = 8f;
        public bool IsOperating => operationInProgress;
        public string HospitalName { get; private set; } = "Pakistan Hospital";
        public HospitalType Type => hospitalType;
        public string Status => patient == null ? "Park and enter hospital area" :
            operationInProgress ? "Operation in progress - " + Mathf.CeilToInt(operationRemaining) + "s remaining" :
            !string.IsNullOrEmpty(procedureStatus) ? procedureStatus : patient.Condition;

        public void Configure(string displayName, HospitalType type)
        {
            HospitalName = string.IsNullOrWhiteSpace(displayName) ? "Pakistan Hospital" : displayName;
            hospitalType = type;
        }

        public void ConfigureOperatingTheatreLight(Light theatreLight)
        {
            operatingTheatreLight = theatreLight;
            if (operatingTheatreLight != null) operatingTheatreLight.enabled = false;
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerMedicalProfile found = other.GetComponentInParent<PlayerMedicalProfile>();
            if (found != null) patient = found;
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerMedicalProfile found = other.GetComponentInParent<PlayerMedicalProfile>();
            if (found != null && found == patient && !operationInProgress) patient = null;
        }

        public bool Checkup()
        {
            if (patient == null) return false;
            procedureStatus = patient.Condition;
            if (patient.Checkup()) patient.SetHospitalized(true);
            return patient.Checkup();
        }

        public bool Treat()
        {
            if (patient == null) return false;
            bool treated = patient.Treat();
            if (treated) patient.SetHospitalized(true);
            procedureStatus = treated ? "Emergency treatment completed" : "No treatment required";
            return treated;
        }

        public bool Surgery()
        {
            if (patient == null || !patient.NeedsSurgery || operationInProgress) return false;
            patient.SetHospitalized(true);
            operationInProgress = true;
            operationRemaining = OperationDurationSeconds;
            procedureStatus = "Operation started - please wait";
            return true;
        }

        public bool ReceiveAmbulance(PlayerMedicalProfile arrivingPatient)
        {
            if (arrivingPatient == null) return false;
            patient = arrivingPatient;
            patient.SetHospitalized(true);
            procedureStatus = "Ambulance patient admitted - emergency triage";
            if (patient.NeedsSurgery) return Surgery();
            return Treat();
        }

        public bool DischargePatient()
        {
            if (patient == null || operationInProgress) return false;
            patient.SetHospitalized(false);
            patient = null;
            procedureStatus = "Patient discharged";
            return true;
        }

        private void Update()
        {
            if (operatingTheatreLight != null) operatingTheatreLight.enabled = operationInProgress;
            if (!operationInProgress || patient == null) return;
            operationRemaining -= Time.deltaTime;
            if (operationRemaining > 0f) return;
            operationInProgress = false;
            bool completed = patient.PerformSurgery();
            procedureStatus = completed ? "Operation completed - recovery started" : "Operation ended - doctor review required";
        }
    }
}
