using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Hospital and custody interactions while the player is outside the vehicle.</summary>
    public sealed class PlayerOnFootServiceHUD : MonoBehaviour
    {
        private HospitalFacility hospital;
        private PoliceStationFacility policeStation;
        private RoadsideShop shop;
        private VehicleWorkshopService workshop;
        private readonly Dictionary<int, VehicleWorkshopService> workshopsInRange =
            new Dictionary<int, VehicleWorkshopService>();
        private readonly List<int> staleWorkshopColliderIds = new List<int>();
        private VehicleConditionController parkedVehicleCondition;
        private Transform playerVehicleRoot;
        private PlayerProgression wallet;
        private PlayerRoadsideInventory inventory;
        private PlayerNeedsController needs;
        private PlayerMedicalProfile medical;
        private string feedback = "";
        private Vector2 serviceScroll;

        public void Configure(PlayerProgression playerWallet, PlayerMedicalProfile profile,
            HospitalFacility nearbyHospital = null, PoliceStationFacility nearbyPoliceStation = null,
            RoadsideShop nearbyShop = null, VehicleWorkshopService nearbyWorkshop = null,
            VehicleConditionController vehicleCondition = null, Transform vehicleRoot = null)
        {
            wallet = playerWallet;
            medical = profile;
            inventory = GetComponent<PlayerRoadsideInventory>();
            if (inventory == null) inventory = gameObject.AddComponent<PlayerRoadsideInventory>();
            needs = GetComponent<PlayerNeedsController>();
            if (needs == null) needs = gameObject.AddComponent<PlayerNeedsController>();
            hospital = nearbyHospital;
            policeStation = nearbyPoliceStation;
            shop = nearbyShop;
            workshop = nearbyWorkshop;
            parkedVehicleCondition = vehicleCondition;
            playerVehicleRoot = vehicleRoot;
        }

        private void OnTriggerEnter(Collider other)
        {
            HospitalFacility foundHospital = other.GetComponentInParent<HospitalFacility>();
            if (foundHospital != null) hospital = foundHospital;
            PoliceStationFacility foundStation = other.GetComponentInParent<PoliceStationFacility>();
            if (foundStation != null) policeStation = foundStation;
            RoadsideShop foundShop = other.GetComponentInParent<RoadsideShop>();
            if (foundShop != null) shop = foundShop;
            TrackWorkshopCollider(other);
        }

        private void OnTriggerStay(Collider other)
        {
            TrackWorkshopCollider(other);
        }

        private void OnTriggerExit(Collider other)
        {
            HospitalFacility foundHospital = other.GetComponentInParent<HospitalFacility>();
            if (foundHospital != null && foundHospital == hospital && !foundHospital.IsBusy) hospital = null;
            PoliceStationFacility foundStation = other.GetComponentInParent<PoliceStationFacility>();
            if (foundStation != null && foundStation == policeStation) policeStation = null;
            RoadsideShop foundShop = other.GetComponentInParent<RoadsideShop>();
            if (foundShop != null && foundShop == shop) shop = null;
            if (other != null) workshopsInRange.Remove(other.GetInstanceID());
            RefreshNearestWorkshop();
        }

        private void TrackWorkshopCollider(Collider other)
        {
            if (other == null) return;
            VehicleWorkshopService found = other.GetComponentInParent<VehicleWorkshopService>();
            int colliderId = other.GetInstanceID();
            if (found == null) workshopsInRange.Remove(colliderId);
            else workshopsInRange[colliderId] = found;
            RefreshNearestWorkshop();
        }

        private void RefreshNearestWorkshop()
        {
            workshop = null;
            float nearestDistance = float.PositiveInfinity;
            staleWorkshopColliderIds.Clear();
            foreach (KeyValuePair<int, VehicleWorkshopService> entry in workshopsInRange)
            {
                VehicleWorkshopService candidate = entry.Value;
                if (candidate == null || !candidate.isActiveAndEnabled)
                {
                    staleWorkshopColliderIds.Add(entry.Key);
                    continue;
                }
                float distance = (candidate.transform.position - transform.position).sqrMagnitude;
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    workshop = candidate;
                }
            }
            for (int i = 0; i < staleWorkshopColliderIds.Count; i++)
                workshopsInRange.Remove(staleWorkshopColliderIds[i]);
        }

        private void OnDisable()
        {
            workshopsInRange.Clear();
            workshop = null;
        }

        private void OnGUI()
        {
            if (hospital == null && policeStation == null && shop == null && workshop == null && playerVehicleRoot == null) return;
            float width = Mathf.Min(360f, Screen.width * 0.46f);
            float x = Screen.width - width - 16f;
            float y = Screen.height * 0.30f;
            GUI.Box(new Rect(x, y, width, Screen.height * 0.56f), "ON-FOOT SERVICES");
            GUILayout.BeginArea(new Rect(x + 10f, y + 28f, width - 20f, Screen.height * 0.56f - 38f));
            serviceScroll = GUILayout.BeginScrollView(serviceScroll, GUILayout.Width(width - 20f),
                GUILayout.Height(Screen.height * 0.56f - 38f));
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
            if (workshop != null && parkedVehicleCondition != null)
            {
                GUILayout.Label(workshop.ServiceName + " | PARKED VEHICLE");
                GUILayout.Label("BODY " + Mathf.RoundToInt(parkedVehicleCondition.BodyHealth) + "% | TYRES " +
                    Mathf.RoundToInt(parkedVehicleCondition.TyreHealth) + "%");
                GUILayout.Label("OIL " + Mathf.RoundToInt(parkedVehicleCondition.OilHealth) + "% | COOLANT " +
                    Mathf.RoundToInt(parkedVehicleCondition.CoolantHealth) + "% | TEMP " +
                    Mathf.RoundToInt(parkedVehicleCondition.EngineTemperatureC) + " C");
                GUI.enabled = workshop.CanServiceVehicle(parkedVehicleCondition) && parkedVehicleCondition.NeedsRepair;
                if (GUILayout.Button("REPAIR BODY - Rs " + parkedVehicleCondition.RepairQuote(), GUILayout.Height(34f)))
                    feedback = workshop.TryRepairVehicle(parkedVehicleCondition, wallet) ? "Parked vehicle repaired" : "Repair failed - stop near workshop";
                GUI.enabled = workshop.CanServiceVehicle(parkedVehicleCondition) && workshop.OffersTyres && parkedVehicleCondition.NeedsTyres;
                if (GUILayout.Button("REPLACE TYRES - Rs " + parkedVehicleCondition.TyreQuote(), GUILayout.Height(34f)))
                    feedback = workshop.TryReplaceTyresVehicle(parkedVehicleCondition, wallet) ? "Parked vehicle tyres replaced" : "Tyre service failed";
                GUI.enabled = workshop.CanServiceVehicle(parkedVehicleCondition) && parkedVehicleCondition.NeedsOilService;
                if (GUILayout.Button("CHANGE ENGINE OIL - Rs " + parkedVehicleCondition.OilChangeQuote(), GUILayout.Height(34f)))
                    feedback = workshop.TryChangeOilVehicle(parkedVehicleCondition, wallet) ? "Parked vehicle oil changed" : "Oil service failed";
                GUI.enabled = workshop.CanServiceVehicle(parkedVehicleCondition) && parkedVehicleCondition.NeedsCoolingService;
                if (GUILayout.Button("SERVICE RADIATOR / COOLANT - Rs " + parkedVehicleCondition.CoolingSystemQuote(), GUILayout.Height(34f)))
                    feedback = workshop.TryServiceCoolingSystemVehicle(parkedVehicleCondition, wallet) ? "Parked vehicle cooling system serviced" : "Cooling service failed";
                VehicleEngineController parkedEngine = parkedVehicleCondition.GetComponent<VehicleEngineController>();
                VehicleLightingFaultProfile parkedLighting = parkedVehicleCondition.GetComponent<VehicleLightingFaultProfile>();
                if (parkedEngine != null)
                {
                    GUILayout.Label("BATTERY " + Mathf.RoundToInt(parkedEngine.BatteryChargePercent) +
                        "% | ALTERNATOR " + Mathf.RoundToInt(parkedEngine.AlternatorHealth) +
                        "% | WIRING " + Mathf.RoundToInt(parkedEngine.WiringHealth) + "%");
                    GUI.enabled = workshop.CanServiceVehicle(parkedVehicleCondition) &&
                        parkedEngine.BatteryChargePercent < 99.5f &&
                        parkedEngine.State != VehicleEngineState.Running && parkedEngine.State != VehicleEngineState.Starting;
                    if (GUILayout.Button("REPLACE BATTERY - Rs " + VehicleEngineController.BatteryReplacementPrice, GUILayout.Height(34f)))
                        feedback = workshop.TryReplaceBatteryVehicle(parkedVehicleCondition, wallet) ?
                            "Parked vehicle battery replaced" : "Battery replacement failed - stop engine and check cash";
                    GUI.enabled = workshop.CanServiceVehicle(parkedVehicleCondition) &&
                        parkedEngine.BatteryChargePercent < 8f && parkedEngine.State != VehicleEngineState.Running;
                    if (GUILayout.Button("JUMP START - Rs " + VehicleEngineController.JumpStartPrice, GUILayout.Height(34f)))
                        feedback = workshop.TryJumpStartBatteryVehicle(parkedVehicleCondition, wallet) ?
                            "Parked vehicle jump-started" : "Jump start failed - check engine, fuel and cash";
                    GUI.enabled = workshop.CanServiceVehicle(parkedVehicleCondition) && parkedEngine.HasElectricalFault;
                    if (GUILayout.Button("REPAIR ALTERNATOR / WIRING - Rs " + VehicleEngineController.ElectricalRepairPrice, GUILayout.Height(34f)))
                        feedback = workshop.TryRepairElectricalSystemVehicle(parkedVehicleCondition, wallet) ?
                            "Alternator and wiring repaired" : "Electrical repair failed - check cash";
                }
                if (parkedLighting != null)
                {
                    GUILayout.Label("LIGHTS / FUSES: " + (parkedLighting.HasFault ? "FAULT DETECTED" : "OK"));
                    GUI.enabled = workshop.CanServiceVehicle(parkedVehicleCondition) && parkedLighting.HasFault;
                    if (GUILayout.Button("REPAIR LIGHTS / FUSES - Rs " + VehicleLightingFaultProfile.RepairPrice, GUILayout.Height(34f)))
                        feedback = workshop.TryRepairLightingFaultsVehicle(parkedVehicleCondition, wallet) ?
                            "Lights and fuses repaired" : "Lighting repair failed - check cash";
                }
                GUI.enabled = true;
                int fullQuote = parkedVehicleCondition.RepairQuote() + parkedVehicleCondition.TyreQuote() +
                    parkedVehicleCondition.OilChangeQuote() + parkedVehicleCondition.CoolingSystemQuote();
                GUI.enabled = workshop.CanServiceVehicle(parkedVehicleCondition) &&
                    (parkedVehicleCondition.NeedsRepair || parkedVehicleCondition.NeedsTyres ||
                     parkedVehicleCondition.NeedsOilService || parkedVehicleCondition.NeedsCoolingService);
                if (GUILayout.Button("FULL SERVICE - Rs " + fullQuote, GUILayout.Height(34f)))
                    feedback = workshop.TryFullServiceVehicle(parkedVehicleCondition, wallet) ? "Parked vehicle full service complete" : "Full service failed";
                GUI.enabled = true;
            }
            if (playerVehicleRoot != null)
            {
                VehicleRoadsideRecovery recovery = playerVehicleRoot.GetComponent<VehicleRoadsideRecovery>();
                if (recovery != null && (recovery.IsBreakdown || recovery.IsRecoveryInProgress ||
                    recovery.IsRecoveryComplete || recovery.HasRecoveryFailed))
                {
                    GUILayout.Label("VEHICLE BREAKDOWN | " + recovery.BreakdownReason);
                    GUILayout.Label("TOW STATUS: " + recovery.RecoveryStatus);
                    if (recovery.IsRecoveryInProgress || recovery.IsRecoveryComplete)
                    {
                        float progress = recovery.RecoveryProgress01;
                        GUILayout.Label("RECOVERY PROGRESS " + Mathf.RoundToInt(progress * 100f) + "%");
                        GUI.enabled = false;
                        GUILayout.HorizontalSlider(progress, 0f, 1f, GUILayout.Height(18f));
                        GUI.enabled = true;
                    }
                    if (recovery.HasRecoveryFailed)
                        GUILayout.Label("Dispatch failed safely. Recovery fee has been refunded; check road access and retry.");
                    GUI.enabled = recovery.CanRequestRecovery(wallet) &&
                        Vector3.Distance(transform.position, playerVehicleRoot.position) <= 8f;
                    if (GUILayout.Button("CALL TOW TRUCK - Rs " + recovery.RecoveryFee, GUILayout.Height(38f)))
                        feedback = recovery.TryRequestRecovery(wallet) ?
                            "Tow truck dispatched - follow live recovery status" : recovery.RecoveryStatus;
                    GUI.enabled = true;
                }
            }
            if (parkedVehicleCondition != null && playerVehicleRoot != null)
            {
                ArcadeVehicleController nearbyVehicle = playerVehicleRoot.GetComponent<ArcadeVehicleController>();
                bool closeToParkedCar = Vector3.Distance(transform.position, playerVehicleRoot.position) <= 5f &&
                    nearbyVehicle != null && nearbyVehicle.SpeedKph <= 2f;
                if (closeToParkedCar)
                {
                    GUILayout.Label("ROADSIDE FIELD REPAIR | BASIC TOOLKITS " +
                        (inventory != null ? inventory.Count("basic_toolkit") : 0));
                    GUI.enabled = inventory != null && inventory.Count("basic_toolkit") > 0 &&
                        (parkedVehicleCondition.NeedsRepair || parkedVehicleCondition.NeedsTyres);
                    if (GUILayout.Button("USE TOOLKIT - BODY +15 / TYRES +10", GUILayout.Height(34f)))
                        feedback = parkedVehicleCondition.TryUseBasicToolkit(inventory) ?
                            "Toolkit used - vehicle condition improved" : "Toolkit repair failed";
                    GUI.enabled = true;
                }
            }
            if (VehicleServiceLedger.Count > 0)
            {
                GUILayout.Label("VEHICLE SERVICE HISTORY: " + VehicleServiceLedger.Count +
                    " receipts | Total Rs " + VehicleServiceLedger.TotalSpent);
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
            if (ShopPurchaseLedger.Count > 0)
            {
                GUILayout.Label("SHOP RECEIPTS: " + ShopPurchaseLedger.Count +
                    " | Total spent Rs " + ShopPurchaseLedger.TotalSpent);
                int purchaseRows = Mathf.Min(3, ShopPurchaseLedger.Count);
                for (int purchaseIndex = 0; purchaseIndex < purchaseRows; purchaseIndex++)
                {
                    ShopPurchaseReceipt purchase = ShopPurchaseLedger.Recent(purchaseIndex);
                    if (purchase == null) continue;
                    GUILayout.Label("#" + purchase.receiptNumber + " " + purchase.itemName +
                        " | Rs " + purchase.amount + " | " + purchase.purchasedAt);
                    GUILayout.Label(purchase.shopName);
                }
            }
            if (medical != null && inventory != null)
            {
                GUILayout.Label("MEDICAL | " + medical.Condition + " | HEALTH " + medical.Health +
                    "% | INJURY " + medical.InjurySeverity + "%");
                GUI.enabled = !medical.IsHospitalized && inventory.Count("first_aid_kit") > 0 &&
                    (medical.Health < 100 || medical.InjurySeverity > 0);
                if (GUILayout.Button("USE FIRST AID KIT (" + inventory.Count("first_aid_kit") + ")", GUILayout.Height(34f)))
                    feedback = medical.TryUseFirstAidKit(inventory) ? "First aid applied" : "First aid unavailable";
                GUI.enabled = true;
            }
            if (needs != null)
            {
                GUILayout.Label("PLAYER NEEDS | HUNGER " + Mathf.RoundToInt(needs.Hunger) +
                    "% | THIRST " + Mathf.RoundToInt(needs.Thirst) + "%");
                GUILayout.Label(needs.Condition);
                GUI.enabled = inventory != null && inventory.Count("water_bottle") > 0 && needs.Thirst < 99.5f;
                if (GUILayout.Button("DRINK WATER (" + (inventory != null ? inventory.Count("water_bottle") : 0) + ")", GUILayout.Height(34f)))
                    feedback = needs.TryDrinkWater(inventory) ? "Water used - thirst restored" : "Cannot use water right now";
                GUI.enabled = inventory != null && inventory.Count("snack_pack") > 0 && needs.Hunger < 99.5f;
                if (GUILayout.Button("EAT SNACK (" + (inventory != null ? inventory.Count("snack_pack") : 0) + ")", GUILayout.Height(34f)))
                    feedback = needs.TryEatSnack(inventory) ? "Snack used - hunger restored" : "Cannot eat right now";
                GUI.enabled = true;
            }
            if (shop != null)
            {
                GUILayout.Label(shop.ShopName + " | " + shop.Category);
                var products = shop.Products;
                int shown = Mathf.Min(products.Count, 4);
                for (int i = 0; i < shown; i++)
                {
                    RoadsideShopProduct product = products[i];
                    if (product == null) continue;
                    int owned = inventory != null ? inventory.Count(product.itemId) : 0;
                    GUILayout.Label(product.displayName + " | Stock " + product.stock + " | Owned " + owned);
                    GUI.enabled = product.stock > 0 && wallet != null && wallet.Cash >= product.price;
                    if (GUILayout.Button("BUY " + product.displayName + " - Rs " + product.price, GUILayout.Height(34f)))
                        feedback = shop.TryBuy(i, wallet, inventory) ? "Purchased " + product.displayName : "Purchase failed - check cash or stock";
                    GUI.enabled = true;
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
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
    }
}
