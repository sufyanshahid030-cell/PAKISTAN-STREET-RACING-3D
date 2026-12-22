using UnityEngine;

namespace PakistanStreetRacing
{
    public enum HospitalType { Government, Private }

    [RequireComponent(typeof(Collider))]
    public sealed class HospitalFacility : MonoBehaviour
    {
        [SerializeField] private HospitalType hospitalType;
        private PlayerMedicalProfile patient;
        private PlayerProgression wallet;
        private bool operationInProgress;
        private bool recoveryInProgress;
        private bool careProcedureCompleted;
        private float recoveryRemaining;
        private const float RecoveryDurationSeconds = 10f;
        [SerializeField, Min(0)] private int governmentTreatmentFee = 1200;
        [SerializeField, Min(0)] private int privateTreatmentFee = 3500;
        [SerializeField, Min(0)] private int governmentSurgeryFee = 8000;
        [SerializeField, Min(0)] private int privateSurgeryFee = 20000;
        private int lastBill;
        private int admissionNumber;
        public int LastBill => lastBill;
        public int AdmissionNumber => admissionNumber;
        public int TreatmentFee => hospitalType == HospitalType.Government ? governmentTreatmentFee : privateTreatmentFee;
        public int SurgeryFee => hospitalType == HospitalType.Government ? governmentSurgeryFee : privateSurgeryFee;
        private float operationRemaining;
        private string procedureStatus = "";
        private Light operatingTheatreLight;
        private const float OperationDurationSeconds = 8f;
        public bool IsOperating => operationInProgress;
        public bool IsRecovering => recoveryInProgress;
        public bool IsBusy => operationInProgress || recoveryInProgress;
        public bool CanDischarge => patient != null && !IsBusy && patient.IsFullyRecovered;
        public bool CanAcceptAmbulance(PlayerMedicalProfile arrivingPatient) =>
            arrivingPatient != null && !IsBusy && (patient == null || patient == arrivingPatient);

        public bool TransferPatientProfile(PlayerMedicalProfile from, PlayerMedicalProfile to)
        {
            if (from == null || to == null || patient != from || IsBusy) return false;
            patient = to;
            PlayerProgression transferredWallet = to.GetComponent<PlayerProgression>();
            if (transferredWallet != null) wallet = transferredWallet;
            return true;
        }
        public string HospitalName { get; private set; } = "Pakistan Hospital";
        public HospitalType Type => hospitalType;
        public string Status => patient == null ? "Park and enter hospital area" :
            operationInProgress ? "Operation in progress - " + Mathf.CeilToInt(operationRemaining) + "s remaining" :
            recoveryInProgress ? "Hospital recovery in progress - " + Mathf.CeilToInt(recoveryRemaining) + "s remaining" :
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
            if (found != null && (patient == null || patient == found))
            {
                if (patient == null)
                {
                    careProcedureCompleted = false;
                    admissionNumber = 0;
                }
                patient = found;
                wallet = found.GetComponent<PlayerProgression>();
                if (wallet == null) wallet = FindObjectOfType<PlayerProgression>();
            }
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerMedicalProfile found = other.GetComponentInParent<PlayerMedicalProfile>();
            if (found != null && found == patient && !IsBusy &&
                (patient == null || !patient.IsHospitalized))
            {
                patient = null;
                wallet = null;
                careProcedureCompleted = false;
                admissionNumber = 0;
            }
        }

        private void EnsureAdmission(string source)
        {
            if (patient == null || admissionNumber != 0) return;
            patient.SetHospitalized(true);
            HospitalVisitEntry entry = HospitalVisitLedger.Record(HospitalName, Type.ToString(),
                "Admission", source + ": " + patient.Condition);
            admissionNumber = entry != null ? entry.recordNumber : 0;
        }

        public bool Checkup()
        {
            if (patient == null || IsBusy) return false;
            procedureStatus = patient.Condition;
            bool needsCare = patient.Checkup();
            if (needsCare)
            {
                EnsureAdmission("Walk-in admission");
                HospitalVisitLedger.Record(HospitalName, Type.ToString(), "Doctor checkup",
                    "Health " + patient.Health + "/100; injury " + patient.InjurySeverity + "/100");
            }
            return needsCare;
        }

        public bool Treat()
        {
            if (patient == null || IsBusy || patient.NeedsSurgery) return false;
            if (!patient.Checkup()) return false;
            EnsureAdmission("Treatment admission");
            if (!TryCharge(TreatmentFee, "treatment")) return false;
            bool treated = patient.Treat();
            if (treated)
            {
                patient.SetHospitalized(true);
                careProcedureCompleted = true;
            }
            procedureStatus = treated ? "Emergency treatment completed" : "No treatment required";
            if (treated) HospitalVisitLedger.Record(HospitalName, Type.ToString(), "Treatment",
                "Emergency treatment completed", lastBill);
            return treated;
        }

        public bool Surgery()
        {
            if (patient == null || !patient.NeedsSurgery || IsBusy) return false;
            EnsureAdmission("Surgery admission");
            if (!TryCharge(SurgeryFee, "surgery")) return false;
            patient.SetHospitalized(true);
            careProcedureCompleted = false;
            operationInProgress = true;
            operationRemaining = OperationDurationSeconds;
            procedureStatus = "Operation started - please wait";
            HospitalVisitLedger.Record(HospitalName, Type.ToString(), "Surgery started",
                "Operating theatre procedure started", lastBill);
            return true;
        }

        public bool ReceiveAmbulance(PlayerMedicalProfile arrivingPatient)
        {
            if (arrivingPatient == null || (patient != null && patient != arrivingPatient) || IsBusy) return false;
            patient = arrivingPatient;
            wallet = arrivingPatient.GetComponent<PlayerProgression>();
            if (wallet == null) wallet = FindObjectOfType<PlayerProgression>();
            patient.SetHospitalized(true);
            EnsureAdmission("Ambulance admission");
            HospitalVisitLedger.Record(HospitalName, Type.ToString(),
                "Ambulance handover", "Patient received from emergency ambulance: " + patient.Condition);
            procedureStatus = "Ambulance patient admitted - emergency triage";
            if (patient.NeedsSurgery)
            {
                if (Surgery()) return true;
                procedureStatus = "Patient admitted - surgery pending: " + procedureStatus;
                return true;
            }
            if (Treat()) return true;
            procedureStatus = "Patient admitted - treatment pending: " + procedureStatus;
            return true;
        }

        private bool TryCharge(int amount, string procedure)
        {
            if (amount <= 0) { lastBill = 0; return true; }
            if (wallet == null) wallet = FindObjectOfType<PlayerProgression>();
            if (wallet == null || !wallet.TrySpendCash(amount))
            {
                procedureStatus = "Insufficient cash - Rs " + amount + " required for " + procedure;
                return false;
            }
            lastBill = amount;
            return true;
        }

        public bool BeginRecovery()
        {
            if (patient == null || IsBusy || patient.IsFullyRecovered ||
                !patient.IsHospitalized || !careProcedureCompleted) return false;
            recoveryInProgress = true;
            recoveryRemaining = RecoveryDurationSeconds;
            procedureStatus = "Patient resting in recovery ward";
            HospitalVisitLedger.Record(HospitalName, Type.ToString(), "Recovery started",
                "Patient entered supervised hospital recovery", 0);
            return true;
        }

        public bool DischargePatient()
        {
            if (patient == null || IsBusy || !patient.IsFullyRecovered) return false;
            HospitalVisitLedger.Record(HospitalName, Type.ToString(), "Discharge",
                "Patient discharged from care; admission #" + admissionNumber, 0);
            patient.SetHospitalized(false);
            patient = null;
            wallet = null;
            admissionNumber = 0;
            careProcedureCompleted = false;
            procedureStatus = "Patient discharged - last bill Rs " + lastBill;
            return true;
        }

        private void Update()
        {
            if (operatingTheatreLight != null) operatingTheatreLight.enabled = operationInProgress;
            if (patient == null) return;
            if (operationInProgress)
            {
                operationRemaining -= Time.deltaTime;
                if (operationRemaining > 0f) return;
                operationInProgress = false;
                bool completed = patient.PerformSurgery();
                careProcedureCompleted = completed;
                procedureStatus = completed ? "Operation completed - recovery is required" : "Operation ended - doctor review required";
                HospitalVisitLedger.Record(HospitalName, Type.ToString(),
                    completed ? "Surgery completed" : "Surgery review required",
                    "Admission #" + admissionNumber + "; health " + patient.Health +
                    "/100; injury " + patient.InjurySeverity + "/100", 0);
                return;
            }
            if (recoveryInProgress)
            {
                recoveryRemaining -= Time.deltaTime;
                if (recoveryRemaining > 0f) return;
                recoveryInProgress = false;
                bool recovered = patient.CompleteHospitalRecovery();
                procedureStatus = recovered ? "Recovery complete - patient fit for discharge" :
                    "Recovery ended - doctor review required";
                HospitalVisitLedger.Record(HospitalName, Type.ToString(),
                    recovered ? "Recovery completed" : "Recovery review required",
                    "Admission #" + admissionNumber + "; health " + patient.Health +
                    "/100; injury " + patient.InjurySeverity + "/100", 0);
            }
        }
    }
}
