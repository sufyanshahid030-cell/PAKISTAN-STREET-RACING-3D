using UnityEngine;

namespace PakistanStreetRacing
{
    public enum HospitalType { Government, Private }

    [RequireComponent(typeof(Collider))]
    public sealed class HospitalFacility : MonoBehaviour
    {
        [SerializeField] private HospitalType hospitalType;
        private PlayerMedicalProfile patient;
        public string HospitalName { get; private set; } = "Pakistan Hospital";
        public HospitalType Type => hospitalType;
        public string Status => patient == null ? "Park and enter hospital area" : patient.Condition;

        public void Configure(string displayName, HospitalType type)
        {
            HospitalName = string.IsNullOrWhiteSpace(displayName) ? "Pakistan Hospital" : displayName;
            hospitalType = type;
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerMedicalProfile found = other.GetComponentInParent<PlayerMedicalProfile>();
            if (found != null) patient = found;
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerMedicalProfile found = other.GetComponentInParent<PlayerMedicalProfile>();
            if (found != null && found == patient) patient = null;
        }

        public bool Checkup() => patient != null && patient.Checkup();
        public bool Treat() => patient != null && patient.Treat();
        public bool Surgery() => patient != null && patient.PerformSurgery();

        public bool ReceiveAmbulance(PlayerMedicalProfile arrivingPatient)
        {
            if (arrivingPatient == null) return false;
            patient = arrivingPatient;
            if (patient.NeedsSurgery) return patient.PerformSurgery();
            return patient.Treat();
        }
    }
}
