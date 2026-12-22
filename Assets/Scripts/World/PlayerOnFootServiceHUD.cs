using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Hospital and custody interactions while the player is outside the vehicle.</summary>
    public sealed class PlayerOnFootServiceHUD : MonoBehaviour
    {
        private HospitalFacility hospital;
        private PoliceStationFacility policeStation;
        private PlayerProgression wallet;
        private PlayerMedicalProfile medical;
        private string feedback = "";

        public void Configure(PlayerProgression playerWallet, PlayerMedicalProfile profile,
            HospitalFacility nearbyHospital = null, PoliceStationFacility nearbyPoliceStation = null)
        {
            wallet = playerWallet;
            medical = profile;
            hospital = nearbyHospital;
            policeStation = nearbyPoliceStation;
        }

        private void OnTriggerEnter(Collider other)
        {
            HospitalFacility foundHospital = other.GetComponentInParent<HospitalFacility>();
            if (foundHospital != null) hospital = foundHospital;
            PoliceStationFacility foundStation = other.GetComponentInParent<PoliceStationFacility>();
            if (foundStation != null) policeStation = foundStation;
        }

        private void OnTriggerExit(Collider other)
        {
            HospitalFacility foundHospital = other.GetComponentInParent<HospitalFacility>();
            if (foundHospital != null && foundHospital == hospital && !foundHospital.IsBusy) hospital = null;
            PoliceStationFacility foundStation = other.GetComponentInParent<PoliceStationFacility>();
            if (foundStation != null && foundStation == policeStation) policeStation = null;
        }

        private void OnGUI()
        {
            if (hospital == null && policeStation == null) return;
            float width = Mathf.Min(360f, Screen.width * 0.46f);
            float x = Screen.width - width - 16f;
            float y = Screen.height * 0.30f;
            GUI.Box(new Rect(x, y, width, Screen.height * 0.56f), "ON-FOOT SERVICES");
            GUILayout.BeginArea(new Rect(x + 10f, y + 28f, width - 20f, Screen.height * 0.56f - 38f));
            if (hospital != null)
            {
                GUILayout.Label(hospital.HospitalName + " | " + hospital.Type);
                GUILayout.Label(hospital.Status);
                GUILayout.Label("Health " + (medical != null ? medical.Health : 0) +
                    "/100 | Injury " + (medical != null ? medical.InjurySeverity : 0) + "/100");
                if (hospital.IsBusy) GUILayout.Label("Medical staff are attending the patient.");
                else
                {
                    if (GUILayout.Button("DOCTOR CHECKUP", GUILayout.Height(34f)))
                        feedback = hospital.Checkup() ? "Checkup completed" : hospital.Status;
                    if (GUILayout.Button("TREATMENT - Rs " + hospital.TreatmentFee, GUILayout.Height(34f)))
                        feedback = hospital.Treat() ? "Treatment completed" : hospital.Status;
                    if (GUILayout.Button("SURGERY - Rs " + hospital.SurgeryFee, GUILayout.Height(34f)))
                        feedback = hospital.Surgery() ? "Operation started" : hospital.Status;
                    if (GUILayout.Button("START RECOVERY", GUILayout.Height(34f)))
                        feedback = hospital.BeginRecovery() ? "Recovery started - remain in hospital" : hospital.Status;
                    if (hospital.CanDischarge)
                    {
                        if (GUILayout.Button("DISCHARGE - FIT TO LEAVE", GUILayout.Height(34f)))
                            feedback = hospital.DischargePatient() ? "Discharged - fully recovered" : hospital.Status;
                    }
                    else GUILayout.Label("Discharge locked until full recovery.");
                }
            }
            if (policeStation != null)
            {
                GUILayout.Label(policeStation.StationName + " | " + policeStation.Status);
                GUILayout.Label("SAVED POLICE CASES: " + PoliceCaseLedger.Count);
                PoliceCaseRecord latestCase = PoliceCaseLedger.Latest;
                if (latestCase != null)
                    GUILayout.Label("LATEST CASE #" + latestCase.caseNumber + " | " +
                        latestCase.status + " | " + latestCase.openedAt);
                if (policeStation.HasRegisteredCase)
                {
                    GUILayout.Label("CASE #" + policeStation.CaseNumber + " | DRIVER IN CUSTODY");
                    if (GUILayout.Button("RELEASE FROM CUSTODY", GUILayout.Height(38f)))
                        feedback = policeStation.ReleasePlayer() ? "Released - return to your vehicle" : policeStation.Status;
                }
                else if (GUILayout.Button("REGISTER ARREST CASE", GUILayout.Height(38f)))
                    feedback = policeStation.RegisterCase() ? policeStation.Status : "No assigned arrest awaiting booking";
            }
            if (!string.IsNullOrEmpty(feedback)) GUILayout.Label(feedback);
            GUILayout.EndArea();
        }
    }
}
