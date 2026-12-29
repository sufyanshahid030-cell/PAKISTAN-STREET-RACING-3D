using System;
using UnityEngine;
using System.Collections.Generic;

namespace PakistanStreetRacing
{
    /// <summary>Local persistent stock, operating costs, upgrades and customer review ledger for Makkah Auto.</summary>
    public sealed class MakkahAutoBusinessManager : MonoBehaviour
    {
        private static readonly string[] Items =
        {
            "LED / HID Light Set", "Seat Covers + Floor Mats", "Android HD Panel",
            "Ambient Cabin Lighting", "Spoiler + Exterior Trim", "Full Interior + Exterior"
        };
        private static readonly int[] Wholesale =
        {
            6500, 9500, 14500, 4800, 8200, 33000
        };
        private readonly int[] stock = new int[6];
        private readonly int[] sold = new int[6];
        private readonly int[] damagedStock = new int[6];
        private readonly int[] overflowBinStock = new int[6];
        private readonly int[] supplierShortage = new int[6];
        private const int StockAdjustmentHistoryCapacity = 20;
        private readonly int[] adjustmentItem = new int[StockAdjustmentHistoryCapacity];
        private readonly int[] adjustmentDelta = new int[StockAdjustmentHistoryCapacity];
        private readonly string[] adjustmentReason = new string[StockAdjustmentHistoryCapacity];
        private readonly string[] adjustmentUtc = new string[StockAdjustmentHistoryCapacity];
        private int adjustmentSequence;
        private static readonly string[] BinCodes = { "LED-A01", "INT-B02", "ELE-C03", "CAB-D04", "EXT-E05", "KIT-F06" };
        private readonly int[] supplierPending = new int[6];
        private readonly int[] supplierArrived = new int[6];
        private readonly long[] supplierDeliveryUtcTicks = new long[6];
        private const int SupplierDeliverySeconds = 45;
        private int receivingNoteNumber;
        private int acceptedReceivingActionCount;
        private int rejectedReceivingActionCount;
        private int latestReceivingItem = -1;
        private int latestReceivingQuantity;
        private string latestReceivingUtc = "";
        private const int ReceivingHistoryCapacity = 30;
        private readonly int[] receivingHistoryItem = new int[ReceivingHistoryCapacity];
        private readonly int[] receivingHistoryQuantity = new int[ReceivingHistoryCapacity];
        private readonly string[] receivingHistoryUtc = new string[ReceivingHistoryCapacity];
        private const string Prefix = "PSR_MakkahBusiness_";
        private const string CashKey = Prefix + "Cash";
        private const string ExpenseKey = Prefix + "Expenses";
        private const string RevenueKey = Prefix + "Revenue";
        private const string JobsKey = Prefix + "Jobs";
        private const string ReviewsKey = Prefix + "Reviews";
        private const string RatingKey = Prefix + "RatingTotal";
        private const string UpgradeKey = Prefix + "Upgrade";
        private const string DayKey = Prefix + "Day";
        private const string PayrollDayKey = Prefix + "PayrollDay";
        private const string PayrollPayableKey = Prefix + "PayrollPayable";
        private int businessCash;
        private int expenses;
        private int grossRevenue;
        private int jobs;
        private int reviews;
        private int ratingTotal;
        private int upgradeLevel;
        private int dailyJobs;
        private int dailyRevenue;
        private int payrollPayable;
        private string payrollDay = "";
        private readonly string[] staffNames = { "Mahad", "Shop Worker", "Hamza", "Ahmar" };
        private readonly string[] staffRoles = { "Counter & sales", "Inventory & customer help", "LED / electrical fitter", "Interior & exterior fitter" };
        private readonly int[] staffWages = { 1800, 1500, 2200, 2200 };
        private readonly bool[] staffOnDuty = { true, true, true, true };
        private readonly string[] dutyChoices = { "Counter & sales", "Inventory & customer help", "LED / electrical fitter", "Interior & exterior fitter", "Cleaning & display" };
        private Transform upgradeVisualRoot;
        private int selectedRestock;
        private bool playerNearby;
        private readonly HashSet<int> nearbyPlayerColliders = new HashSet<int>();
        private Vector2 scroll;

        public int BusinessCash { get { return businessCash; } }
        public int CompletedJobs { get { return jobs; } }
        public int UpgradeLevel { get { return upgradeLevel; } }
        public int AverageReview { get { return reviews == 0 ? 0 : Mathf.Clamp(Mathf.RoundToInt((float)ratingTotal / reviews), 1, 5); } }
        public int LatestReceivingNoteNumber { get { return receivingNoteNumber; } }
        public int AcceptedReceivingActionCount { get { return acceptedReceivingActionCount; } }
        public int RejectedReceivingActionCount { get { return rejectedReceivingActionCount; } }
        public string LatestReceivingNote { get { return latestReceivingItem < 0 ? "No supplier delivery received yet." : "GRN-" + receivingNoteNumber.ToString("D5") + " | " + Items[latestReceivingItem] + " | Qty " + latestReceivingQuantity + " | " + latestReceivingUtc + " UTC"; } }

        private void Awake()
        {
            businessCash = Mathf.Max(0, PlayerPrefs.GetInt(CashKey, 0));
            expenses = Mathf.Max(0, PlayerPrefs.GetInt(ExpenseKey, 0));
            grossRevenue = Mathf.Max(0, PlayerPrefs.GetInt(RevenueKey, 0));
            jobs = Mathf.Max(0, PlayerPrefs.GetInt(JobsKey, 0));
            reviews = Mathf.Max(0, PlayerPrefs.GetInt(ReviewsKey, 0));
            ratingTotal = Mathf.Max(0, PlayerPrefs.GetInt(RatingKey, 0));
            upgradeLevel = Mathf.Clamp(PlayerPrefs.GetInt(UpgradeKey, 0), 0, 3);
            receivingNoteNumber = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "ReceivingNoteNumber", 0));
            acceptedReceivingActionCount = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "AcceptedReceivingActions", 0));
            rejectedReceivingActionCount = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "RejectedReceivingActions", 0));
            latestReceivingItem = PlayerPrefs.GetInt(Prefix + "LatestReceivingItem", -1);
            if (latestReceivingItem < -1 || latestReceivingItem >= Items.Length) latestReceivingItem = -1;
            latestReceivingQuantity = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "LatestReceivingQuantity", 0));
            latestReceivingUtc = PlayerPrefs.GetString(Prefix + "LatestReceivingUtc", "");
            adjustmentSequence = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "AdjustmentSequence", 0));
            for (int i = 0; i < StockAdjustmentHistoryCapacity; i++)
            {
                adjustmentItem[i] = PlayerPrefs.GetInt(Prefix + "AdjustmentItem" + i, -1);
                adjustmentDelta[i] = PlayerPrefs.GetInt(Prefix + "AdjustmentDelta" + i, 0);
                adjustmentReason[i] = PlayerPrefs.GetString(Prefix + "AdjustmentReason" + i, "");
                adjustmentUtc[i] = PlayerPrefs.GetString(Prefix + "AdjustmentUtc" + i, "");
            }
            for (int i = 0; i < ReceivingHistoryCapacity; i++)
            {
                receivingHistoryItem[i] = PlayerPrefs.GetInt(Prefix + "GRNItem" + i, -1);
                receivingHistoryQuantity[i] = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "GRNQuantity" + i, 0));
                receivingHistoryUtc[i] = PlayerPrefs.GetString(Prefix + "GRNUtc" + i, "");
            }
            for (int i = 0; i < stock.Length; i++)
            {
                stock[i] = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "Stock" + i, i == 0 ? 3 : 2));
                sold[i] = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "Sold" + i, 0));
                damagedStock[i] = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Damaged" + i, 0), 0, 99);
                overflowBinStock[i] = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "OverflowBin" + i, 0), 0, stock[i]);
                supplierShortage[i] = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "Shortage" + i, 0));
                supplierPending[i] = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "SupplierPending" + i, 0), 0, 99);
                supplierArrived[i] = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "SupplierArrived" + i, 0), 0, 99);
                long.TryParse(PlayerPrefs.GetString(Prefix + "SupplierDeliveryTicks" + i, "0"), out supplierDeliveryUtcTicks[i]);
            }
            ResetDailyIfNeeded();
            payrollPayable = Mathf.Max(0, PlayerPrefs.GetInt(PayrollPayableKey, 0));
            payrollDay = PlayerPrefs.GetString(PayrollDayKey, "");
            dailyJobs = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "DailyJobs", 0));
            dailyRevenue = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "DailyRevenue", 0));
            for (int i = 0; i < staffNames.Length; i++) { staffRoles[i] = PlayerPrefs.GetString(Prefix + "Duty" + i, staffRoles[i]); staffOnDuty[i] = PlayerPrefs.GetInt(Prefix + "OnDuty" + i, 1) == 1; }
            ProcessPayroll();
        }

        private void ResetDailyIfNeeded()
        {
            string today = DateTime.UtcNow.ToString("yyyyMMdd");
            if (PlayerPrefs.GetString(DayKey, "") == today) return;
            dailyJobs = 0;
            dailyRevenue = 0;
            PlayerPrefs.SetString(DayKey, today);
            PlayerPrefs.SetInt(Prefix + "DailyJobs", 0);
            PlayerPrefs.SetInt(Prefix + "DailyRevenue", 0);
            PlayerPrefs.Save();
        }

        private void Start() { ApplyUpgradeVisuals(); ApplyStaffAssignments(); }

        private void OnTriggerEnter(Collider other)
        {
            if (!IsPlayer(other)) return;
            nearbyPlayerColliders.Add(other.GetInstanceID());
            playerNearby = nearbyPlayerColliders.Count > 0;
        }

        private void OnTriggerExit(Collider other)
        {
            if (!IsPlayer(other)) return;
            nearbyPlayerColliders.Remove(other.GetInstanceID());
            playerNearby = nearbyPlayerColliders.Count > 0;
        }

        private static bool IsPlayer(Collider other)
        {
            return other.GetComponentInParent<PlayerVehicleExitController>() != null ||
                   other.GetComponentInParent<PlayerOnFootController>() != null ||
                   other.GetComponentInParent<ArcadeVehicleController>() != null;
        }

        public int CustomerReviewForPackage(int packageIndex)
        {
            int score = 3 + upgradeLevel;
            if (packageIndex < 0 || packageIndex >= stock.Length || stock[packageIndex] <= 1) score--;
            if (upgradeLevel >= 2) score++;
            return Mathf.Clamp(score, 1, 5);
        }

        private void ProcessPayroll()
        {
            string today = DateTime.UtcNow.ToString("yyyyMMdd");
            if (payrollDay == today) return;
            DateTime previous;
            int days = DateTime.TryParseExact(payrollDay, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out previous)
                ? Mathf.Clamp((DateTime.UtcNow.Date - previous.Date).Days, 1, 30) : 1;
            int dailyWages = 0;
            for (int i = 0; i < staffWages.Length; i++) if (staffOnDuty[i]) dailyWages += staffWages[i];
            int due = dailyWages * days;
            int paid = Mathf.Min(businessCash, due);
            businessCash -= paid;
            payrollPayable = Mathf.Min(2000000000, payrollPayable + due - paid);
            expenses = Mathf.Min(2000000000, expenses + due);
            payrollDay = today;
            PlayerPrefs.SetString(PayrollDayKey, payrollDay);
            PlayerPrefs.SetInt(Prefix + "AdjustmentSequence", adjustmentSequence);
            for (int i = 0; i < StockAdjustmentHistoryCapacity; i++)
            {
                PlayerPrefs.SetInt(Prefix + "AdjustmentItem" + i, adjustmentItem[i]);
                PlayerPrefs.SetInt(Prefix + "AdjustmentDelta" + i, adjustmentDelta[i]);
                PlayerPrefs.SetString(Prefix + "AdjustmentReason" + i, adjustmentReason[i] ?? "");
                PlayerPrefs.SetString(Prefix + "AdjustmentUtc" + i, adjustmentUtc[i] ?? "");
            }
            PlayerPrefs.SetInt(PayrollPayableKey, payrollPayable);
            SaveAll();
        }

        private void SetStaffDuty(int index, int duty)
        {
            if (index < 0 || index >= staffNames.Length) return;
            staffRoles[index] = dutyChoices[Mathf.Clamp(duty, 0, dutyChoices.Length - 1)];
            PlayerPrefs.SetString(Prefix + "Duty" + index, staffRoles[index]);
            PlayerPrefs.Save();
            ApplyStaffAssignments();
        }

        private void ToggleStaffShift(int index)
        {
            if (index < 0 || index >= staffOnDuty.Length) return;
            staffOnDuty[index] = !staffOnDuty[index];
            PlayerPrefs.SetInt(Prefix + "OnDuty" + index, staffOnDuty[index] ? 1 : 0);
            PlayerPrefs.Save();
            ApplyStaffAssignments();
        }

        private void ApplyStaffAssignments()
        {
            MakkahAutoNpcIdentity[] identities = GetComponentsInChildren<MakkahAutoNpcIdentity>(true);
            for (int i = 0; i < identities.Length; i++)
            {
                MakkahAutoNpcIdentity identity = identities[i];
                if (identity == null) continue;
                int staffIndex = Array.IndexOf(staffNames, identity.displayName);
                if (staffIndex < 0) continue;
                identity.assignedDuty = staffRoles[staffIndex];
                identity.dailyWage = staffWages[staffIndex];
                identity.isOnDuty = staffOnDuty[staffIndex];
                MakkahAutoNpcBehaviour behaviour = identity.GetComponent<MakkahAutoNpcBehaviour>();
                if (behaviour != null) behaviour.RefreshDuty();
            }
        }

        private void ApplyUpgradeVisuals()
        {
            if (upgradeVisualRoot != null) Destroy(upgradeVisualRoot.gameObject);
            GameObject visuals = new GameObject("Makkah Auto Upgrade Visuals - Level " + upgradeLevel);
            visuals.transform.SetParent(transform, false);
            upgradeVisualRoot = visuals.transform;
            if (upgradeLevel >= 1)
            {
                CreateUpgradePart(visuals.transform, "Premium LED fascia extension", new Vector3(0f, 7.75f, -10.25f), new Vector3(24f, 0.18f, 0.22f), new Color(0.1f, 0.85f, 1f));
                CreateUpgradePart(visuals.transform, "Premium accessory display rack", new Vector3(-13f, 1.4f, 5f), new Vector3(2f, 2.8f, 5f), new Color(0.12f, 0.22f, 0.30f));
            }
            if (upgradeLevel >= 2)
            {
                CreateUpgradePart(visuals.transform, "Second fitting bay canopy", new Vector3(14f, 4.2f, 12f), new Vector3(10f, 0.3f, 8f), new Color(0.08f, 0.30f, 0.38f));
                CreateUpgradePart(visuals.transform, "Second fitting bay floor marking", new Vector3(14f, 0.06f, 12f), new Vector3(9f, 0.08f, 7f), new Color(0.95f, 0.72f, 0.12f));
            }
            if (upgradeLevel >= 3)
            {
                CreateUpgradePart(visuals.transform, "Premium customer lounge", new Vector3(-14f, 1.2f, -1f), new Vector3(5f, 2.4f, 5f), new Color(0.12f, 0.16f, 0.22f));
                CreateUpgradePart(visuals.transform, "Customer lounge LED sign", new Vector3(-14f, 2.7f, -3.55f), new Vector3(4f, 0.35f, 0.12f), new Color(0.1f, 0.8f, 1f));
            }
        }

        private static void CreateUpgradePart(Transform parent, string label, Vector3 position, Vector3 scale, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = label;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Renderer renderer = part.GetComponent<Renderer>();
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (renderer != null && shader != null)
            {
                Material material = new Material(shader);
                material.color = color;
                renderer.sharedMaterial = material;
            }
        }

        public float GetFittingDuration(float baseSeconds)
        {
            int activeFitters = 0;
            for (int i = 2; i < staffNames.Length; i++)
                if (staffOnDuty[i] && (staffRoles[i] == "LED / electrical fitter" || staffRoles[i] == "Interior & exterior fitter")) activeFitters++;
            float staffing = activeFitters >= 2 ? 1f : activeFitters == 1 ? 1.3f : 1.8f;
            float upgradeBonus = upgradeLevel == 0 ? 1f : upgradeLevel == 1 ? 0.92f : upgradeLevel == 2 ? 0.82f : 0.72f;
            return Mathf.Max(5f, baseSeconds * staffing * upgradeBonus);
        }

        public int ActiveFitterCount
        {
            get
            {
                int count = 0;
                for (int i = 2; i < staffNames.Length; i++)
                    if (staffOnDuty[i] && (staffRoles[i] == "LED / electrical fitter" || staffRoles[i] == "Interior & exterior fitter")) count++;
                return count;
            }
        }

        public bool CanFulfilPackage(int packageIndex)
        {
            return packageIndex >= 0 && packageIndex < stock.Length && stock[packageIndex] > 0;
        }

        public int GetSupplierShortage(int index)
        {
            return index >= 0 && index < supplierShortage.Length ? supplierShortage[index] : 0;
        }

        private void RecordStockAdjustment(int index, int delta, string reason)
        {
            int slot = adjustmentSequence % StockAdjustmentHistoryCapacity;
            adjustmentItem[slot] = index;
            adjustmentDelta[slot] = delta;
            adjustmentReason[slot] = reason;
            adjustmentUtc[slot] = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            adjustmentSequence++;
        }

        public bool ReportSupplierShortage(int index, int quantity)
        {
            if (index < 0 || index >= stock.Length || quantity < 1 || stock[index] < quantity) return false;
            stock[index] -= quantity;
            overflowBinStock[index] = Mathf.Max(0, overflowBinStock[index] - quantity);
            supplierShortage[index] = Mathf.Min(2000000000, supplierShortage[index] + quantity);
            RecordStockAdjustment(index, -quantity, "Supplier shortage claim");
            SaveAll();
            return true;
        }

        public int GetPrimaryBinStock(int index)
        {
            return index >= 0 && index < stock.Length ? stock[index] - overflowBinStock[index] : 0;
        }

        public int GetOverflowBinStock(int index)
        {
            return index >= 0 && index < overflowBinStock.Length ? overflowBinStock[index] : 0;
        }

        public bool TryTransferStockToOverflowBin(int index, int quantity)
        {
            if (index < 0 || index >= stock.Length || quantity < 1 || GetPrimaryBinStock(index) < quantity) return false;
            overflowBinStock[index] += quantity;
            RecordStockAdjustment(index, 0, "Bin transfer " + BinCodes[index] + " -> " + BinCodes[index] + "-OVR");
            SaveAll();
            return true;
        }

        public bool TryReturnStockFromOverflowBin(int index, int quantity)
        {
            if (index < 0 || index >= stock.Length || quantity < 1 || overflowBinStock[index] < quantity) return false;
            overflowBinStock[index] -= quantity;
            RecordStockAdjustment(index, 0, "Bin transfer " + BinCodes[index] + "-OVR -> " + BinCodes[index]);
            SaveAll();
            return true;
        }

        public bool AdjustPhysicalStockCount(int index, int countedQuantity)
        {
            if (index < 0 || index >= stock.Length || countedQuantity < 0 || countedQuantity > 99) return false;
            int delta = countedQuantity - stock[index];
            if (delta == 0) return false;
            stock[index] = countedQuantity;
            overflowBinStock[index] = Mathf.Min(overflowBinStock[index], countedQuantity);
            RecordStockAdjustment(index, delta, "Physical stock count");
            SaveAll();
            return true;
        }

        public int GetStockAdjustmentCount() { return adjustmentSequence; }

        public int GetDamagedStock(int index)
        {
            return index >= 0 && index < damagedStock.Length ? damagedStock[index] : 0;
        }

        public bool TryQuarantineDamagedStock(int index, int quantity)
        {
            if (index < 0 || index >= stock.Length || quantity < 1 || stock[index] < quantity) return false;
            stock[index] -= quantity;
            overflowBinStock[index] = Mathf.Max(0, overflowBinStock[index] - quantity);
            damagedStock[index] = Mathf.Min(99, damagedStock[index] + quantity);
            SaveAll();
            return true;
        }

        public bool TryReleaseQuarantinedStock(int index, int quantity)
        {
            if (index < 0 || index >= stock.Length || quantity < 1 || damagedStock[index] < quantity || stock[index] + quantity > 99) return false;
            damagedStock[index] -= quantity;
            stock[index] += quantity;
            SaveAll();
            return true;
        }

        public int GetPackageStock(int packageIndex)
        {
            return packageIndex >= 0 && packageIndex < stock.Length ? stock[packageIndex] : 0;
        }

        public bool TryReleasePackageReservation(int packageIndex)
        {
            if (packageIndex < 0 || packageIndex >= stock.Length) return false;
            stock[packageIndex] = Mathf.Min(99, stock[packageIndex] + 1);
            SaveAll();
            return true;
        }

        public bool TryReservePackage(int packageIndex)
        {
            if (!CanFulfilPackage(packageIndex)) return false;
            stock[packageIndex]--;
            if (overflowBinStock[packageIndex] > 0 && stock[packageIndex] < overflowBinStock[packageIndex]) overflowBinStock[packageIndex]--;
            SaveAll();
            return true;
        }

        public bool RecordCustomerSale(int packageIndex, int saleAmount, int starRating)
        {
            if (packageIndex < 0 || packageIndex >= stock.Length || saleAmount <= 0) return false;
            int cost = Wholesale[packageIndex];
            sold[packageIndex]++;
            businessCash = Mathf.Min(2000000000, businessCash + saleAmount);
            grossRevenue = Mathf.Min(2000000000, grossRevenue + saleAmount);
            expenses = Mathf.Min(2000000000, expenses + cost + 350);
            jobs++;
            reviews++;
            ratingTotal += Mathf.Clamp(starRating, 1, 5);
            int salaryPayment = Mathf.Min(businessCash, payrollPayable);
            businessCash -= salaryPayment;
            payrollPayable -= salaryPayment;
            // Payroll expense is recognized when accrued, not again when arrears are paid.
            dailyJobs++;
            dailyRevenue += saleAmount;
            SaveAll();
            return true;
        }

        public bool RecordWorkshopServiceSale(int saleAmount)
        {
            if (saleAmount <= 0) return false;
            businessCash = Mathf.Min(2000000000, businessCash + saleAmount);
            grossRevenue = Mathf.Min(2000000000, grossRevenue + saleAmount);
            expenses = Mathf.Min(2000000000, expenses + Mathf.Max(150, saleAmount / 4));
            jobs++;
            reviews++;
            ratingTotal += 4;
            dailyJobs++;
            dailyRevenue = Mathf.Min(2000000000, dailyRevenue + saleAmount);
            int salaryPayment = Mathf.Min(businessCash, payrollPayable);
            businessCash -= salaryPayment;
            payrollPayable -= salaryPayment;
            SaveAll();
            return true;
        }

        public int GetRestockQuantityAvailable(int index, int requestedQuantity)
        {
            if (index < 0 || index >= stock.Length || requestedQuantity < 1) return 0;
            return Mathf.Max(0, Mathf.Min(requestedQuantity, 99 - stock[index] - supplierPending[index] - supplierArrived[index]));
        }

        public int GetRestockCost(int index, int requestedQuantity)
        {
            int actualQuantity = GetRestockQuantityAvailable(index, requestedQuantity);
            if (actualQuantity <= 0) return 0;
            long cost = (long)Wholesale[index] * actualQuantity;
            return cost >= int.MaxValue ? int.MaxValue : (int)cost;
        }

        public bool TryPlaceSupplierOrder(int index, int quantity)
        {
            if (index < 0 || index >= stock.Length || supplierPending[index] > 0 || supplierArrived[index] > 0) return false;
            int actualQuantity = GetRestockQuantityAvailable(index, quantity);
            if (actualQuantity <= 0) return false;
            int cost = GetRestockCost(index, actualQuantity);
            if (businessCash < cost) return false;
            businessCash -= cost;
            expenses = (int)Math.Min(2000000000L, (long)expenses + cost);
            supplierPending[index] = actualQuantity;
            supplierDeliveryUtcTicks[index] = DateTime.UtcNow.AddSeconds(SupplierDeliverySeconds).Ticks;
            SaveAll();
            return true;
        }

        public int GetSupplierPendingQuantity(int index)
        {
            return index >= 0 && index < supplierPending.Length ? supplierPending[index] : 0;
        }

        public int GetSupplierArrivedQuantity(int index)
        {
            return index >= 0 && index < supplierArrived.Length ? supplierArrived[index] : 0;
        }

        public bool TryAcceptSupplierDelivery(int index, int acceptedQuantity)
        {
            if (index < 0 || index >= supplierArrived.Length || acceptedQuantity < 1 ||
                acceptedQuantity > supplierArrived[index] || stock[index] + acceptedQuantity > 99) return false;
            stock[index] += acceptedQuantity;
            supplierArrived[index] -= acceptedQuantity;
            acceptedReceivingActionCount = Mathf.Min(2000000000, acceptedReceivingActionCount + 1);
            receivingNoteNumber = Mathf.Min(2000000000, receivingNoteNumber + 1);
            latestReceivingItem = index;
            latestReceivingQuantity = acceptedQuantity;
            latestReceivingUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            int historySlot = receivingNoteNumber % ReceivingHistoryCapacity;
            receivingHistoryItem[historySlot] = index;
            receivingHistoryQuantity[historySlot] = acceptedQuantity;
            receivingHistoryUtc[historySlot] = latestReceivingUtc;
            RecordStockAdjustment(index, acceptedQuantity, "Supplier GRN accepted");
            SaveAll();
            return true;
        }

        public bool ReportArrivedSupplierShortage(int index, int quantity)
        {
            if (index < 0 || index >= supplierArrived.Length || quantity < 1 || supplierArrived[index] < quantity) return false;
            supplierArrived[index] -= quantity;
            rejectedReceivingActionCount = Mathf.Min(2000000000, rejectedReceivingActionCount + 1);
            supplierShortage[index] = Mathf.Min(2000000000, supplierShortage[index] + quantity);
            RecordStockAdjustment(index, -quantity, "Supplier delivery shortage / rejected");
            SaveAll();
            return true;
        }

        public int GetSupplierDeliverySecondsRemaining(int index)
        {
            if (index < 0 || index >= supplierPending.Length || supplierPending[index] <= 0) return 0;
            long ticksRemaining = supplierDeliveryUtcTicks[index] - DateTime.UtcNow.Ticks;
            if (ticksRemaining <= 0) return 0;
            return Mathf.CeilToInt((float)(ticksRemaining / (double)TimeSpan.TicksPerSecond));
        }

        private void Update()
        {
            bool deliveredAny = false;
            long nowTicks = DateTime.UtcNow.Ticks;
            for (int i = 0; i < supplierPending.Length; i++)
            {
                if (supplierPending[i] <= 0 || supplierDeliveryUtcTicks[i] <= 0 || nowTicks < supplierDeliveryUtcTicks[i]) continue;
                int receivedQuantity = supplierPending[i];
                supplierArrived[i] = Mathf.Min(99, supplierArrived[i] + receivedQuantity);
                supplierPending[i] = 0;
                supplierDeliveryUtcTicks[i] = 0;
                deliveredAny = true;
            }
            if (deliveredAny) SaveAll();
        }

        private void BuyUpgrade()
        {
            int[] prices = { 25000, 60000, 120000 };
            if (upgradeLevel >= prices.Length || businessCash < prices[upgradeLevel]) return;
            businessCash -= prices[upgradeLevel];
            expenses = Mathf.Min(2000000000, expenses + prices[upgradeLevel]);
            upgradeLevel++;
            SaveAll();
            ApplyUpgradeVisuals();
        }

        private void SaveAll()
        {
            PlayerPrefs.SetInt(CashKey, businessCash);
            PlayerPrefs.SetInt(ExpenseKey, expenses);
            PlayerPrefs.SetInt(RevenueKey, grossRevenue);
            PlayerPrefs.SetInt(JobsKey, jobs);
            PlayerPrefs.SetInt(ReviewsKey, reviews);
            PlayerPrefs.SetInt(RatingKey, ratingTotal);
            PlayerPrefs.SetInt(UpgradeKey, upgradeLevel);
            PlayerPrefs.SetInt(Prefix + "ReceivingNoteNumber", receivingNoteNumber);
            PlayerPrefs.SetInt(Prefix + "AcceptedReceivingActions", acceptedReceivingActionCount);
            PlayerPrefs.SetInt(Prefix + "RejectedReceivingActions", rejectedReceivingActionCount);
            PlayerPrefs.SetInt(Prefix + "LatestReceivingItem", latestReceivingItem);
            PlayerPrefs.SetInt(Prefix + "LatestReceivingQuantity", latestReceivingQuantity);
            PlayerPrefs.SetString(Prefix + "LatestReceivingUtc", latestReceivingUtc);
            for (int i = 0; i < ReceivingHistoryCapacity; i++)
            {
                PlayerPrefs.SetInt(Prefix + "GRNItem" + i, receivingHistoryItem[i]);
                PlayerPrefs.SetInt(Prefix + "GRNQuantity" + i, receivingHistoryQuantity[i]);
                PlayerPrefs.SetString(Prefix + "GRNUtc" + i, receivingHistoryUtc[i] ?? "");
            }
            PlayerPrefs.SetInt(PayrollPayableKey, payrollPayable);
            PlayerPrefs.SetString(PayrollDayKey, payrollDay);
            PlayerPrefs.SetInt(Prefix + "DailyJobs", dailyJobs);
            PlayerPrefs.SetInt(Prefix + "DailyRevenue", dailyRevenue);
            for (int i = 0; i < stock.Length; i++)
            {
                PlayerPrefs.SetInt(Prefix + "Stock" + i, stock[i]);
                PlayerPrefs.SetInt(Prefix + "Sold" + i, sold[i]);
                PlayerPrefs.SetInt(Prefix + "Damaged" + i, damagedStock[i]);
                PlayerPrefs.SetInt(Prefix + "OverflowBin" + i, overflowBinStock[i]);
                PlayerPrefs.SetInt(Prefix + "Shortage" + i, supplierShortage[i]);
                PlayerPrefs.SetInt(Prefix + "SupplierPending" + i, supplierPending[i]);
                PlayerPrefs.SetInt(Prefix + "SupplierArrived" + i, supplierArrived[i]);
                PlayerPrefs.SetString(Prefix + "SupplierDeliveryTicks" + i, supplierDeliveryUtcTicks[i].ToString());
            }
            PlayerPrefs.Save();
        }

        private void OnGUI()
        {
            if (!playerNearby) return;
            float width = Mathf.Min(430f, Screen.width * 0.48f);
            float height = Mathf.Min(540f, Screen.height * 0.88f);
            float x = 14f;
            float y = Screen.height * 0.06f;
            GUI.Box(new Rect(x, y, width, height), "MAKKAH AUTO - BUSINESS OFFICE");
            GUILayout.BeginArea(new Rect(x + 10f, y + 28f, width - 20f, height - 38f));
            scroll = GUILayout.BeginScrollView(scroll);
            GUILayout.Label("BUSINESS CASH BALANCE: Rs " + businessCash.ToString("N0"));
            GUILayout.Label("Total sales revenue: Rs " + grossRevenue.ToString("N0"));
            GUILayout.Label("Wholesale, wages & operating expenses: Rs " + expenses.ToString("N0"));
            GUILayout.Label("NET PROFIT: Rs " + (grossRevenue - expenses).ToString("N0"));
            GUILayout.Label("Completed customer jobs: " + jobs + " | Daily: " + dailyJobs);
            GUILayout.Label("Today's sales: Rs " + dailyRevenue.ToString("N0"));
            GUILayout.Label("Customer reviews: " + reviews + " | Average: " + (reviews == 0 ? "N/A" : ((float)ratingTotal / reviews).ToString("0.0") + "/5"));
            GUILayout.Label("Shop upgrade level: " + upgradeLevel + "/3");
            GUILayout.Label("Staff payroll payable: Rs " + payrollPayable.ToString("N0"));
            GUILayout.Space(6f);
            GUILayout.Label("STAFF DUTIES / DAILY PAYROLL");
            for (int i = 0; i < staffNames.Length; i++)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(staffNames[i] + " | Rs " + staffWages[i].ToString("N0") + "/day", GUILayout.Width(150f));
                if (GUILayout.Button(staffOnDuty[i] ? "ON" : "OFF", GUILayout.Width(42f))) ToggleStaffShift(i);
                int current = Array.IndexOf(dutyChoices, staffRoles[i]);
                int next = GUILayout.Toolbar(Mathf.Max(0, current), new[] { "Counter", "Stock", "LED", "Interior", "Clean" }, GUILayout.Width(width - 230f));
                if (next != current) SetStaffDuty(i, next);
                GUILayout.EndHorizontal();
            }
            GUILayout.Space(8f);
            GUILayout.Label("GOODS RECEIVED NOTE (GRN)");
            GUILayout.Label(LatestReceivingNote);
            GUILayout.Label("Total supplier receipts recorded: " + receivingNoteNumber);
            int visibleReceipts = Mathf.Min(receivingNoteNumber, 5);
            for (int receiptOffset = 0; receiptOffset < visibleReceipts; receiptOffset++)
            {
                int receiptSequence = receivingNoteNumber - receiptOffset;
                int receiptSlot = receiptSequence % ReceivingHistoryCapacity;
                int receiptItem = receivingHistoryItem[receiptSlot];
                if (receiptItem < 0 || receiptItem >= Items.Length) continue;
                GUILayout.Label("GRN-" + receiptSequence.ToString("D5") + " | " + Items[receiptItem] + " | Qty " + receivingHistoryQuantity[receiptSlot] + " | " + receivingHistoryUtc[receiptSlot] + " UTC");
            }
            GUILayout.Space(4f);
            GUILayout.Label("INVENTORY / STOCK CONTROL");
            GUILayout.Label("Green = healthy stock | Amber = reorder soon | Red = out of stock");
            for (int i = 0; i < Items.Length; i++)
            {
                int onHand = stock[i];
                int pending = supplierPending[i];
                int arrived = supplierArrived[i];
                int suggested = Mathf.Max(0, 5 - onHand - pending - arrived);
                int unitCost = Wholesale[i];
                string stockState = onHand == 0 && pending == 0 ? "OUT OF STOCK" : onHand + pending <= 2 ? "LOW STOCK" : "IN STOCK";
                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.Label(Items[i] + " | " + stockState + " | BIN " + BinCodes[i]);
                GUILayout.Label("On hand: " + onHand + " | Main bin: " + GetPrimaryBinStock(i) + " | Overflow bin: " + overflowBinStock[i] + " | Damaged: " + damagedStock[i] + " | Supplier shortage claims: " + supplierShortage[i] + " | On order: " + pending + " | At receiving dock: " + arrived + " | Sold: " + sold[i] + " | Wholesale/unit: Rs " + unitCost.ToString("N0"));
                if (arrived > 0)
                {
                    GUILayout.Label("RECEIVING INSPECTION: count cartons, check condition, then accept or report shortage.");
                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button("ACCEPT ALL (" + arrived + ")")) TryAcceptSupplierDelivery(i, arrived);
                    if (GUILayout.Button("ACCEPT 1")) TryAcceptSupplierDelivery(i, 1);
                    if (GUILayout.Button("REPORT SHORT / REJECT 1")) ReportArrivedSupplierShortage(i, 1);
                    GUILayout.EndHorizontal();
                }
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("QUARANTINE DAMAGED -1") && stock[i] > 0) TryQuarantineDamagedStock(i, 1);
                if (GUILayout.Button("RELEASE CHECKED -1") && damagedStock[i] > 0) TryReleaseQuarantinedStock(i, 1);
                if (GUILayout.Button("TRANSFER TO OVERFLOW +1") && GetPrimaryBinStock(i) > 0) TryTransferStockToOverflowBin(i, 1);
                if (GUILayout.Button("RETURN TO MAIN +1") && overflowBinStock[i] > 0) TryReturnStockFromOverflowBin(i, 1);
                if (GUILayout.Button("REPORT SUPPLIER SHORT -1") && stock[i] > 0) ReportSupplierShortage(i, 1);
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("STOCKTAKE -1") && stock[i] > 0) AdjustPhysicalStockCount(i, stock[i] - 1);
                if (GUILayout.Button("STOCKTAKE +1") && stock[i] < 99) AdjustPhysicalStockCount(i, stock[i] + 1);
                GUILayout.EndHorizontal();
                if (pending > 0)
                    GUILayout.Label("SUPPLIER DELIVERY ETA: " + GetSupplierDeliverySecondsRemaining(i) + " sec");
                if (arrived > 0) GUILayout.Label("Stock is NOT usable until receiving inspection accepts it.");
                else
                {
                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button("ORDER +1 | Rs " + GetRestockCost(i, 1).ToString("N0"))) TryPlaceSupplierOrder(i, 1);
                    if (GUILayout.Button("ORDER +3 | Rs " + GetRestockCost(i, 3).ToString("N0"))) TryPlaceSupplierOrder(i, 3);
                    if (GUILayout.Button("ORDER +5 | Rs " + GetRestockCost(i, 5).ToString("N0"))) TryPlaceSupplierOrder(i, 5);
                    GUILayout.EndHorizontal();
                    if (suggested > 0)
                    {
                        int suggestedCost = GetRestockCost(i, suggested);
                        GUILayout.Label("Suggested supplier order to reach 5: +" + GetRestockQuantityAvailable(i, suggested) + " | Rs " + suggestedCost.ToString("N0"));
                        if (GUILayout.Button("ORDER TO 5")) TryPlaceSupplierOrder(i, suggested);
                        if (businessCash < suggestedCost) GUILayout.Label("Insufficient business cash for suggested supplier order.");
                    }
                    else GUILayout.Label("Stock target reached.");
                }
                GUILayout.EndVertical();
            }
            GUILayout.Space(8f);
            GUILayout.Label("RECENT STOCK ADJUSTMENT / SHORTAGE LOG");
            int visibleAdjustments = Mathf.Min(adjustmentSequence, 5);
            for (int offset = 0; offset < visibleAdjustments; offset++)
            {
                int sequence = adjustmentSequence - 1 - offset;
                int slot = sequence % StockAdjustmentHistoryCapacity;
                int item = adjustmentItem[slot];
                if (item < 0 || item >= Items.Length) continue;
                string sign = adjustmentDelta[slot] > 0 ? "+" : "";
                GUILayout.Label(Items[item] + " | " + sign + adjustmentDelta[slot] + " | " + adjustmentReason[slot] + " | " + adjustmentUtc[slot] + " UTC");
            }
            GUILayout.Space(8f);
            if (upgradeLevel < 3)
            {
                int[] prices = { 25000, 60000, 120000 };
                if (GUILayout.Button("UPGRADE SHOP LEVEL " + (upgradeLevel + 1) + " | Rs " + prices[upgradeLevel].ToString("N0")))
                    BuyUpgrade();
            }
            else GUILayout.Label("MAXIMUM SHOP UPGRADE REACHED");
            GUILayout.Label("Business ledger is separate from player's racing wallet.");
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
    }
}
