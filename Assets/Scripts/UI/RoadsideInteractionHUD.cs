using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Touch-friendly roadside interaction panel for nearby shops and petrol pumps.</summary>
    public sealed class RoadsideInteractionHUD : MonoBehaviour
    {
        private PetrolStation nearbyStation;
        private RoadsideShop nearbyShop;
        private TrafficPoliceCheckpoint nearbyCheckpoint;
        private TollPlaza nearbyToll;
        private HospitalFacility nearbyHospital;
        private VehicleWorkshopService nearbyWorkshop;
        private readonly Dictionary<int, VehicleWorkshopService> nearbyWorkshopColliders = new Dictionary<int, VehicleWorkshopService>();
        private readonly List<int> staleWorkshopColliderIds = new List<int>();
        private VehicleConditionController vehicleCondition;
        private PoliceStationFacility nearbyPoliceStation;
        private PlayerProgression progression;
        private PlayerRoadsideInventory inventory;
        private ArcadeVehicleController drivingVehicle;
        private VehicleDocumentProfile documents;
        private string feedback = "";
        private Vector2 serviceScroll;
        public HospitalFacility NearbyHospital => nearbyHospital;
        public PoliceStationFacility NearbyPoliceStation => nearbyPoliceStation;
        public RoadsideShop NearbyShop => nearbyShop;
        public VehicleWorkshopService NearbyWorkshop => nearbyWorkshop;

        private void Awake()
        {
            progression = GetComponent<PlayerProgression>();
            drivingVehicle = GetComponent<ArcadeVehicleController>();
            inventory = GetComponent<PlayerRoadsideInventory>();
            if (inventory == null) inventory = gameObject.AddComponent<PlayerRoadsideInventory>();
            vehicleCondition = GetComponent<VehicleConditionController>();
            if (vehicleCondition == null) vehicleCondition = gameObject.AddComponent<VehicleConditionController>();
            documents = GetComponent<VehicleDocumentProfile>();
            if (documents == null) documents = gameObject.AddComponent<VehicleDocumentProfile>();
            if (GetComponent<PlayerMedicalProfile>() == null) gameObject.AddComponent<PlayerMedicalProfile>();
            if (GetComponent<AmbulanceResponseController>() == null) gameObject.AddComponent<AmbulanceResponseController>();
        }

        private void OnTriggerEnter(Collider other)
        {
            PetrolStation station = other.GetComponentInParent<PetrolStation>();
            if (station != null) nearbyStation = station;
            RoadsideShop shop = other.GetComponentInParent<RoadsideShop>();
            if (shop != null) nearbyShop = shop;
            TrafficPoliceCheckpoint checkpoint = other.GetComponentInParent<TrafficPoliceCheckpoint>();
            if (checkpoint != null) nearbyCheckpoint = checkpoint;
            TollPlaza toll = other.GetComponentInParent<TollPlaza>();
            if (toll != null) nearbyToll = toll;
            TrackWorkshopCollider(other);
            HospitalFacility hospital = other.GetComponentInParent<HospitalFacility>();
            if (hospital != null) nearbyHospital = hospital;
            PoliceStationFacility stationFacility = other.GetComponentInParent<PoliceStationFacility>();
            if (stationFacility != null) nearbyPoliceStation = stationFacility;
        }

        private void OnTriggerExit(Collider other)
        {
            PetrolStation station = other.GetComponentInParent<PetrolStation>();
            if (station != null && station == nearbyStation) nearbyStation = null;
            RoadsideShop shop = other.GetComponentInParent<RoadsideShop>();
            if (shop != null && shop == nearbyShop) nearbyShop = null;
            TrafficPoliceCheckpoint checkpoint = other.GetComponentInParent<TrafficPoliceCheckpoint>();
            if (checkpoint != null && checkpoint == nearbyCheckpoint) nearbyCheckpoint = null;
            TollPlaza toll = other.GetComponentInParent<TollPlaza>();
            if (toll != null && toll == nearbyToll) nearbyToll = null;
            if (other != null) nearbyWorkshopColliders.Remove(other.GetInstanceID());
            RefreshNearbyWorkshop();
            HospitalFacility hospital = other.GetComponentInParent<HospitalFacility>();
            if (hospital != null && hospital == nearbyHospital) nearbyHospital = null;
            PoliceStationFacility stationFacility = other.GetComponentInParent<PoliceStationFacility>();
            if (stationFacility != null && stationFacility == nearbyPoliceStation) nearbyPoliceStation = null;
            if (nearbyStation == null && nearbyShop == null && nearbyCheckpoint == null && nearbyToll == null &&
                nearbyHospital == null && nearbyPoliceStation == null && nearbyWorkshop == null) feedback = "";
        }

        private void OnTriggerStay(Collider other)
        {
            TrackWorkshopCollider(other);
        }

        private void TrackWorkshopCollider(Collider other)
        {
            if (other == null) return;
            int colliderId = other.GetInstanceID();
            VehicleWorkshopService workshop = other.GetComponentInParent<VehicleWorkshopService>();
            if (workshop == null) nearbyWorkshopColliders.Remove(colliderId);
            else nearbyWorkshopColliders[colliderId] = workshop;
            RefreshNearbyWorkshop();
        }

        private void RefreshNearbyWorkshop()
        {
            nearbyWorkshop = null;
            float nearestDistance = float.PositiveInfinity;
            staleWorkshopColliderIds.Clear();
            foreach (KeyValuePair<int, VehicleWorkshopService> entry in nearbyWorkshopColliders)
            {
                VehicleWorkshopService candidate = entry.Value;
                if (candidate == null) { staleWorkshopColliderIds.Add(entry.Key); continue; }
                float distance = (candidate.transform.position - transform.position).sqrMagnitude;
                if (distance < nearestDistance) { nearestDistance = distance; nearbyWorkshop = candidate; }
            }
            for (int i = 0; i < staleWorkshopColliderIds.Count; i++) nearbyWorkshopColliders.Remove(staleWorkshopColliderIds[i]);
        }

        private void OnDisable()
        {
            nearbyWorkshopColliders.Clear();
            nearbyWorkshop = null;
        }
        private void OnGUI()
        {
            if (drivingVehicle != null)
            {
                float panelWidth = Mathf.Min(260f, Screen.width * 0.34f);
                float panelX = Screen.width - panelWidth - 18f;
                float panelY = 12f;
                GUI.Box(new Rect(panelX, panelY, panelWidth, 88f), "TRIP COMPUTER");
                GUI.Label(new Rect(panelX + 10f, panelY + 24f, panelWidth - 20f, 20f), "ODO  " + drivingVehicle.OdometerKm.ToString("0.0") + " km");
                GUI.Label(new Rect(panelX + 10f, panelY + 44f, panelWidth - 20f, 20f), "TRIP " + drivingVehicle.TripDistanceKm.ToString("0.00") + " km");
                if (GUI.Button(new Rect(panelX + panelWidth - 92f, panelY + 62f, 82f, 22f), "RESET TRIP"))
                    drivingVehicle.ResetTripMeter();
            }
            if (nearbyStation == null && nearbyShop == null && nearbyCheckpoint == null && nearbyToll == null &&
                nearbyHospital == null && nearbyPoliceStation == null && nearbyWorkshop == null) return;
            float width = Mathf.Min(340f, Screen.width * 0.42f);
            float x = Screen.width - width - 18f;
            float y = Screen.height * 0.34f;
            GUI.Box(new Rect(x, y, width, 390f), "ROADSIDE / EMERGENCY SERVICES");
            GUILayout.BeginArea(new Rect(x + 10f, y + 28f, width - 20f, 354f));
            serviceScroll = GUILayout.BeginScrollView(serviceScroll, GUILayout.Width(width - 20f), GUILayout.Height(354f));
            if (nearbyCheckpoint != null)
            {
                GUILayout.Label(nearbyCheckpoint.Status);
                if (nearbyCheckpoint.OutstandingFine > 0 &&
                    GUILayout.Button("PAY CHECKPOINT FINE - Rs " + nearbyCheckpoint.OutstandingFine, GUILayout.Height(36f)))
                    feedback = nearbyCheckpoint.TryPayInspectionFine() ? "Fine paid - checkpoint released" : nearbyCheckpoint.Status;
                if (nearbyCheckpoint.LastReceipt != null)
                {
                    PoliceFineReceipt receipt = nearbyCheckpoint.LastReceipt;
                    GUILayout.Label("FINE RECEIPT #" + receipt.receiptNumber);
                    GUILayout.Label(receipt.checkpointName + " | Rs " + receipt.amount);
                    GUILayout.Label(receipt.offence + " | " + receipt.missingDocuments);
                    GUILayout.Label(receipt.paidAt);
                }
                GUILayout.Label("Lifetime fines: " + PoliceFineLedger.Count + " receipts | Rs " + PoliceFineLedger.TotalPaid);
            }
            if (nearbyToll != null) GUILayout.Label(nearbyToll.PlazaName + " | " + nearbyToll.Status + " | Rs " + nearbyToll.TollFee);
            if (nearbyPoliceStation != null)
            {
                GUILayout.Label(nearbyPoliceStation.StationName + " | " + nearbyPoliceStation.Status);
                if (nearbyPoliceStation.HasRegisteredCase)
                    GUILayout.Label("CASE #" + nearbyPoliceStation.CaseNumber + " | DRIVER IN CUSTODY");
                else if (GUILayout.Button("REGISTER ARREST CASE / CUSTODY", GUILayout.Height(36f)))
                    feedback = nearbyPoliceStation.RegisterCase() ? nearbyPoliceStation.Status : "Case registration unavailable";
                if (documents != null && !documents.AllClear && GUILayout.Button("RENEW ALL VEHICLE DOCUMENTS - Rs 7200", GUILayout.Height(34f)))
                    feedback = documents.TryPurchaseMissingDocuments(progression) ? "All vehicle documents renewed" : "Document renewal failed - check cash";
                GUI.enabled = nearbyPoliceStation.HasRegisteredCase;
                if (GUILayout.Button("RELEASE FROM POLICE STATION", GUILayout.Height(36f)))
                    feedback = nearbyPoliceStation.ReleasePlayer() ? "Released - drive safely" : nearbyPoliceStation.Status;
                GUI.enabled = true;
            }
            if (nearbyWorkshop != null && vehicleCondition != null)
            {
                GUILayout.Label(nearbyWorkshop.ServiceName);
                GUILayout.Label("BODY CONDITION: " + Mathf.RoundToInt(vehicleCondition.BodyHealth) + "%");
                GUILayout.Label("TYRE CONDITION: " + Mathf.RoundToInt(vehicleCondition.TyreHealth) + "%" +
                    (vehicleCondition.HasPuncture ? " - PUNCTURE" : ""));
                GUILayout.Label("ENGINE OIL: " + Mathf.RoundToInt(vehicleCondition.OilHealth) + "% | ODOMETER: " + vehicleCondition.OdometerKm.ToString("0.0") + " KM");
                GUILayout.Label("ENGINE TEMP: " + Mathf.RoundToInt(vehicleCondition.EngineTemperatureC) + " C | COOLANT: " + Mathf.RoundToInt(vehicleCondition.CoolantHealth) + "%");
                VehicleEngineController engine = vehicleCondition.GetComponent<VehicleEngineController>();
                if (engine != null)
                {
                    GUILayout.Label("STARTER BATTERY: " + engine.BatteryChargePercent.ToString("0") + "%");
                    GUILayout.Label("ALTERNATOR: " + engine.AlternatorHealth.ToString("0") + "% | WIRING: " + engine.WiringHealth.ToString("0") + "%");
                    VehicleLightingFaultProfile lightingFaults = vehicleCondition.GetComponent<VehicleLightingFaultProfile>();
                    if (lightingFaults != null)
                    {
                        GUILayout.Label("LIGHT FUSES: H " + (lightingFaults.HeadlightFuseGood ? "OK" : "BLOWN") +
                            " | SIGNAL " + (lightingFaults.SignalFuseGood ? "OK" : "BLOWN") +
                            " | REAR " + (lightingFaults.RearFuseGood ? "OK" : "BLOWN"));
                        GUILayout.Label("INDICATOR RELAY: " + lightingFaults.IndicatorRelayHealth.ToString("0") + "%");
                        GUI.enabled = nearbyWorkshop.CanService && lightingFaults.HasFault;
                        if (GUILayout.Button("REPAIR LIGHTS / FUSES / RELAY - Rs " + VehicleLightingFaultProfile.RepairPrice, GUILayout.Height(34f)))
                            feedback = nearbyWorkshop.TryRepairLightingFaults(progression) ? "Lighting fuses, bulbs and relay repaired" : "Lighting repair failed - check cash";
                        GUI.enabled = true;
                    }
                    if (!string.IsNullOrEmpty(engine.ElectricalWarning)) GUILayout.Label("WARNING: " + engine.ElectricalWarning);
                    GUI.enabled = nearbyWorkshop.CanService && engine.HasElectricalFault;
                    if (GUILayout.Button("REPAIR ALTERNATOR / WIRING - Rs " + VehicleEngineController.ElectricalRepairPrice, GUILayout.Height(34f)))
                        feedback = nearbyWorkshop.TryRepairElectricalSystem(progression) ? "Electrical system repaired" : "Electrical repair failed - check cash";
                    GUI.enabled = nearbyWorkshop.CanService && engine.BatteryChargePercent < 8f;
                    if (GUILayout.Button("JUMP START BATTERY - Rs " + VehicleEngineController.JumpStartPrice, GUILayout.Height(34f)))
                        feedback = nearbyWorkshop.TryJumpStartBattery(progression) ? "Jump start successful - start engine manually" : "Jump start failed - check fuel, cash and battery";
                    GUI.enabled = nearbyWorkshop.CanService && engine.BatteryChargePercent < 99.5f;
                    if (GUILayout.Button("REPLACE BATTERY - Rs " + VehicleEngineController.BatteryReplacementPrice, GUILayout.Height(34f)))
                        feedback = nearbyWorkshop.TryReplaceBattery(progression) ? "New battery installed - 100% charge" : "Battery replacement failed - check cash";
                    GUI.enabled = true;
                }
                if (vehicleCondition.IsOverheating) GUI.color = Color.red;
                if (vehicleCondition.IsOverheating) GUILayout.Label("ENGINE OVERHEATING - STOP AND COOL DOWN");
                GUI.color = Color.white;
                if (!nearbyWorkshop.CanService) GUILayout.Label("Stop the car before servicing (max 1.5 km/h).");
                GUI.enabled = nearbyWorkshop.CanService && vehicleCondition.NeedsRepair;
                if (GUILayout.Button("BODY REPAIR - Rs " + vehicleCondition.RepairQuote(), GUILayout.Height(34f)))
                    feedback = nearbyWorkshop.TryRepair(progression) ? "Vehicle body repaired" : "Repair failed - check cash and speed";
                GUI.enabled = nearbyWorkshop.CanService && nearbyWorkshop.OffersTyres && vehicleCondition.NeedsTyres;
                if (GUILayout.Button("REPLACE TYRES - Rs " + vehicleCondition.TyreQuote(), GUILayout.Height(34f)))
                    feedback = nearbyWorkshop.TryReplaceTyres(progression) ? "Tyres replaced" : "Tyre service failed";
                GUI.enabled = nearbyWorkshop.CanService && vehicleCondition.NeedsCoolingService;
                if (GUILayout.Button("RADIATOR / COOLANT SERVICE - Rs " + vehicleCondition.CoolingSystemQuote(), GUILayout.Height(34f)))
                    feedback = nearbyWorkshop.TryServiceCoolingSystem(progression) ? "Cooling system serviced" : "Cooling service failed";
                GUI.enabled = nearbyWorkshop.CanService && vehicleCondition.NeedsOilService;
                if (GUILayout.Button("OIL CHANGE - Rs " + vehicleCondition.OilChangeQuote(), GUILayout.Height(34f)))
                    feedback = nearbyWorkshop.TryChangeOil(progression) ? "Engine oil changed" : "Oil change failed";
                GUI.enabled = nearbyWorkshop.CanService &&
                    (vehicleCondition.NeedsRepair || vehicleCondition.NeedsTyres ||
                     vehicleCondition.NeedsOilService || vehicleCondition.NeedsCoolingService);
                if (GUILayout.Button("FULL VEHICLE SERVICE - Rs " +
                    (vehicleCondition.RepairQuote() + vehicleCondition.TyreQuote() + vehicleCondition.OilChangeQuote() + vehicleCondition.CoolingSystemQuote()), GUILayout.Height(34f)))
                    feedback = nearbyWorkshop.TryFullService(progression) ? "Full service complete" : "Full service failed";
                GUI.enabled = true;
            }
            if (VehicleServiceLedger.Count > 0)
            {
                GUILayout.Label("RECENT RECEIPTS: " + VehicleServiceLedger.Count + "/40 | LIFETIME SERVICES: " +
                    VehicleServiceLedger.LifetimeCount + " | TOTAL SPENT Rs " + VehicleServiceLedger.TotalSpent);
                int serviceRows = Mathf.Min(3, VehicleServiceLedger.Count);
                for (int serviceIndex = 0; serviceIndex < serviceRows; serviceIndex++)
                {
                    VehicleServiceReceipt serviceReceipt = VehicleServiceLedger.Recent(serviceIndex);
                    if (serviceReceipt == null) continue;
                    GUILayout.Label("#" + serviceReceipt.receiptNumber + " " + serviceReceipt.serviceType +
                        " | " + serviceReceipt.vehicleId + " | Rs " + serviceReceipt.amount +
                        " | " + serviceReceipt.servicedAt);
                    GUILayout.Label(serviceReceipt.workshopName);
                }
            }
            if (nearbyHospital != null)
            {
                GUILayout.Label(nearbyHospital.HospitalName + " | " + nearbyHospital.Type);
                GUILayout.Label(nearbyHospital.Status);
                GUILayout.Label("Treatment Rs " + nearbyHospital.TreatmentFee + " | Surgery Rs " + nearbyHospital.SurgeryFee);
                if (nearbyHospital.AdmissionNumber > 0) GUILayout.Label("ADMISSION #" + nearbyHospital.AdmissionNumber);
                if (nearbyHospital.LastBill > 0) GUILayout.Label("Last hospital bill: Rs " + nearbyHospital.LastBill);
                GUILayout.Label("PATIENT HISTORY: " + HospitalVisitLedger.Count +
                    " records | Total billed Rs " + HospitalVisitLedger.TotalBilled);
                int historyRows = Mathf.Min(3, HospitalVisitLedger.Count);
                for (int historyIndex = 0; historyIndex < historyRows; historyIndex++)
                {
                    HospitalVisitEntry visit = HospitalVisitLedger.Recent(historyIndex);
                    if (visit == null) continue;
                    GUILayout.Label("#" + visit.recordNumber + " " + visit.eventName +
                        " | Rs " + visit.amount + " | " + visit.recordedAt);
                    GUILayout.Label(visit.details);
                }
                if (!nearbyHospital.IsBusy)
                {
                    if (GUILayout.Button("DOCTOR CHECKUP", GUILayout.Height(32f)))
                        feedback = nearbyHospital.Checkup() ? "Checkup complete - treatment advised" : "No injury detected";
                    if (GUILayout.Button("EMERGENCY TREATMENT - Rs " + nearbyHospital.TreatmentFee, GUILayout.Height(32f)))
                        feedback = nearbyHospital.Treat() ? "Treatment complete" : nearbyHospital.Status;
                    if (GUILayout.Button("SURGERY / OPERATION - Rs " + nearbyHospital.SurgeryFee, GUILayout.Height(32f)))
                        feedback = nearbyHospital.Surgery() ? "Operation started - wait for completion" : nearbyHospital.Status;
                    if (GUILayout.Button("START SUPERVISED RECOVERY", GUILayout.Height(32f)))
                        feedback = nearbyHospital.BeginRecovery() ? "Recovery started - stay in hospital" : nearbyHospital.Status;
                    if (nearbyHospital.CanDischarge)
                    {
                        if (GUILayout.Button("DISCHARGE FROM HOSPITAL", GUILayout.Height(32f)))
                            feedback = nearbyHospital.DischargePatient() ? "Patient discharged - fit to drive" : nearbyHospital.Status;
                    }
                    else GUILayout.Label("Discharge locked: full recovery is required.");
                }
                else GUILayout.Label(nearbyHospital.IsOperating ?
                    "Operation chal raha hai - please wait" : "Recovery ward mein rest - please wait");
            }
            if (nearbyStation != null)
            {
                GUILayout.Label(nearbyStation.StationName + " - Rs " + nearbyStation.PricePerLitre + "/L");
                if (nearbyStation.CanRefuel)
                {
                    int tenLitreQuote = nearbyStation.Quote(10f);
                    int fullQuote = nearbyStation.QuoteToFill();
                    if (GUILayout.Button("Add 10 Litres - Rs " + tenLitreQuote, GUILayout.Height(38f)))
                        feedback = nearbyStation.TryRefuel(10f, progression) ? "10 litres added" : "Not enough cash";
                    if (GUILayout.Button("Fill Tank - Rs " + fullQuote, GUILayout.Height(38f)))
                        feedback = nearbyStation.TryRefuelToFull(progression) ? "Fuel tank filled" : "Not enough cash";
                }
                else GUILayout.Label("Stop vehicle inside the pump area to refuel");
            }
            if (nearbyShop != null)
            {
                GUILayout.Label(nearbyShop.ShopName);
                var products = nearbyShop.Products;
                int shown = Mathf.Min(products.Count, 2);
                for (int i = 0; i < shown; i++)
                {
                    RoadsideShopProduct product = products[i];
                    if (product == null) continue;
                    GUILayout.Label(product.displayName + " | Stock " + product.stock + " | Rs " + product.price);
                    GUI.enabled = product.stock > 0 && progression != null && progression.Cash >= product.price;
                    if (GUILayout.Button("BUY " + product.displayName, GUILayout.Height(34f)))
                        feedback = nearbyShop.TryBuy(i, progression, inventory) ? "Purchased " + product.displayName : "Purchase failed: check cash or stock";
                    GUI.enabled = true;
                }
            }
            if (!string.IsNullOrEmpty(feedback)) GUILayout.Label(feedback);
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
    }
}
