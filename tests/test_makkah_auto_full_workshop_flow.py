from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


def source(path):
    return (ROOT / path).read_text(encoding="utf-8")


class MakkahAutoFullWorkshopFlowTests(unittest.TestCase):
    def test_npc_nameplates_use_real_line_breaks_not_visible_backslash_text(self):
        builder = source("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
        nameplate = source("Assets/Scripts/World/MakkahAutoNpcNameplate.cs")
        self.assertIn(r'displayName + "\nAge "', builder)
        self.assertIn(r'baseLabel + "\nWITH CUSTOMER"', nameplate)
        self.assertNotIn(r'\\nAge', builder)
        self.assertNotIn(r'\\nWITH CUSTOMER', nameplate)

    def test_shop_npc_blockout_has_face_landmarks_and_uses_shared_materials(self):
        builder = source("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
        self.assertIn("AddFaceDetails(person.transform)", builder)
        self.assertIn('AddSpherePart(parent, "Left eye white"', builder)
        self.assertIn('AddSpherePart(parent, "Right eye white"', builder)
        self.assertIn('AddSpherePart(parent, "Left pupil"', builder)
        self.assertIn('AddSpherePart(parent, "Right pupil"', builder)
        self.assertIn('AddSpherePart(parent, "Nose"', builder)
        self.assertIn('AddSpherePart(parent, "Mouth"', builder)
        self.assertIn("lifetime.GetOrCreate(color)", builder)
        self.assertIn("Object.DestroyImmediate(collider)", builder)

    def test_shop_staff_kameez_has_collar_placket_buttons_and_pocket_details(self):
        builder = source("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
        self.assertIn("BuildNpcShalwarKameezDetails(person.transform, shirt)", builder)
        self.assertIn("Kameez standing collar", builder)
        self.assertIn("Kameez front button placket", builder)
        self.assertIn('Kameez button " + (i + 1)', builder)
        self.assertIn("Kameez left chest pocket", builder)
        self.assertIn("Kameez lower hem piping", builder)

    def test_npc_hands_shalwar_cuffs_and_peshawari_shoes_are_built(self):
        builder = source("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
        self.assertIn('Hand palm', builder)
        self.assertIn('Hand finger " + (finger + 1)', builder)
        self.assertIn('Hand thumb', builder)
        self.assertIn('Kameez sleeve cuff', builder)
        self.assertIn('Shalwar trouser leg', builder)
        self.assertIn('Shalwar ankle cuff', builder)
        self.assertIn('Traditional dark Peshawari shoe', builder)
        self.assertIn('Shoe sole', builder)

    def test_mirza_maqsood_wears_traditional_prayer_topi(self):
        builder = source("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
        self.assertIn("Mirza Maqsood - fully round white prayer topi crown", builder)
        self.assertIn("Mirza Maqsood - circular woven topi rim", builder)
        self.assertIn("new Vector3(0.455f, 0.235f, 0.455f)", builder)
        self.assertIn("new Vector3(0.458f, 0.055f, 0.458f)", builder)
        self.assertIn("Color prayerCap = new Color(0.88f, 0.86f, 0.79f)", builder)
        self.assertIn('1.0f, new Color(0.22f, 0.25f, 0.28f), true)', builder)

    def test_mirza_has_long_tapered_dari_and_worker_has_neat_dari(self):
        builder = source("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
        self.assertIn('"worker-dari"', builder)
        self.assertIn("Shop worker - short neat Dari", builder)
        self.assertIn("Shop worker - Dari chin", builder)
        self.assertIn("Mirza Maqsood - long mature Dari upper", builder)
        self.assertIn("Mirza Maqsood - long Dari middle", builder)
        self.assertIn("Mirza Maqsood - tapered long beard tip", builder)
        self.assertIn("Mirza Maqsood - Dari left side", builder)
        self.assertIn("Mirza Maqsood - Dari right side", builder)
        self.assertIn("halka healthy - Dari", builder)

    def test_generated_shop_materials_are_shared_cached_and_destroyed_with_root(self):
        builder = source("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
        lifetime = source("Assets/Scripts/World/PakistanGeneratedMaterialLifetime.cs")
        self.assertIn("root.AddComponent<PakistanStreetRacing.PakistanGeneratedMaterialLifetime>()", builder)
        self.assertIn("lifetime.GetOrCreate(color)", builder)
        self.assertNotIn("new Material(shader)", builder)
        self.assertIn("Dictionary<Color, Material>", lifetime)
        self.assertIn("materials.TryGetValue(color, out existing)", lifetime)
        self.assertIn("private void OnDestroy()", lifetime)
        self.assertIn("DestroyImmediate(material)", lifetime)
        self.assertIn("Destroy(material)", lifetime)
        self.assertIn("materials.Clear();", lifetime)

    def test_makkah_auto_has_unity_menu_builder_with_duplicate_guard_and_undo(self):
        builder = source("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
        self.assertIn('[MenuItem("PSR/Businesses/Build Makkah Auto - Sahiwal Railway Road")]', builder)
        self.assertIn("GameObject existing = GameObject.Find(rootName)", builder)
        self.assertIn("Existing shop selected; no duplicate was created.", builder)
        self.assertIn('Undo.RegisterCreatedObjectUndo(created, "Build Makkah Auto Sahiwal")', builder)
        self.assertIn("EditorSceneManager.MarkSceneDirty(created.scene)", builder)
        self.assertIn("using UnityEditor;\nusing UnityEditor.SceneManagement;", builder)

    def test_makkah_auto_customer_jobs_reserve_two_distinct_bays(self):
        queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
        builder = source("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
        self.assertIn("FittingBayX = { 2.5f, 9.5f }", queue)
        self.assertIn("FindFreeFittingBay", queue)
        self.assertIn("fittingBayIndex[nearest] = freeBay", queue)
        self.assertIn("FITTING BAY 1", builder)
        self.assertIn("FITTING BAY 2", builder)

    def test_makkah_auto_limits_orders_to_available_fitters_and_shared_bays(self):
        queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
        shop = source("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
        self.assertIn("public int ActiveCustomerJobs", queue)
        self.assertIn("business.ActiveFitterCount", queue)
        self.assertIn("playerShop.IsFitting", queue)
        self.assertIn("customerQueue.ActiveCustomerJobs > 0", shop)

    def test_off_shift_staff_are_not_assigned_customer_conversations_or_fitting(self):
        queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
        fitter = source("Assets/Scripts/World/MakkahAutoFitterAnimation.cs")
        identity = source("Assets/Scripts/World/MakkahAutoNpcIdentity.cs")
        self.assertIn("!identity.isOnDuty", queue)
        self.assertIn("public bool IsOnDuty", fitter)
        self.assertIn("working = value && IsOnDuty", fitter)
        self.assertIn("public bool isOnDuty = true", identity)

    def test_player_decoration_orders_reserve_stock_refund_failed_payment_and_post_sale(self):
        shop = source("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
        manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        self.assertIn("business.TryReservePackage(selectedJob)", shop)
        self.assertIn("business.TryReleasePackageReservation(selectedJob)", shop)
        self.assertIn("business.RecordCustomerSale(selectedJob, agreedTotal", shop)
        self.assertIn("GetPackageStock(i)", shop)
        self.assertIn("TryReleasePackageReservation(int packageIndex)", manager)

    def test_player_decoration_completion_waits_until_business_manager_initializes(self):
        shop = source("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
        self.assertIn("if (!fitting) completeOnStart = true", shop)
        self.assertIn("if (completeOnStart) CompleteFitting()", shop)
        self.assertIn("PendingBusinessSaleKey", shop)

    def test_customer_vehicle_and_assigned_bay_are_restored_after_reload(self):
        queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
        self.assertIn('PlayerPrefs.GetInt(key + "Bay", 0)', queue)
        self.assertIn("customerState[index] == 2 || customerState[index] == 3", queue)
        self.assertIn("FittingBayX[Mathf.Clamp(fittingBayIndex[index], 0, 1)]", queue)

    def test_makkah_auto_builds_physical_bay_lines_and_numbered_labels(self):
        builder = source("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
        self.assertIn("Bay 1 left safety line", builder)
        self.assertIn("Bay 2 right safety line", builder)
        self.assertIn("AddBayNumber", builder)

    def test_only_hamza_and_ahmar_count_as_fitter_capacity(self):
        manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        fitter = source("Assets/Scripts/World/MakkahAutoFitterAnimation.cs")
        queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
        self.assertIn("for (int i = 2; i < staffNames.Length; i++)", manager)
        self.assertIn('identity.assignedDuty == "LED / electrical fitter"', fitter)
        self.assertIn("jobOrder >= availableFitters", queue)

    def test_fitters_turn_toward_their_assigned_customer_vehicle(self):
        fitter = source("Assets/Scripts/World/MakkahAutoFitterAnimation.cs")
        queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
        self.assertIn("public void SetWorkTarget(Transform target)", fitter)
        self.assertIn("workTarget.position - transform.position", fitter)
        self.assertIn("Quaternion.LookRotation(localDirection, Vector3.up)", fitter)
        self.assertIn("Transform firstWorkPoint = GetDecorationWorkTarget(firstJob)", queue)
        self.assertIn("SetWorkTarget(firstWorkPoint != null ? firstWorkPoint : firstCar)", queue)
        self.assertIn("Transform secondWorkPoint = GetDecorationWorkTarget(secondJob)", queue)
        self.assertIn("SetWorkTarget(secondWorkPoint != null ? secondWorkPoint : secondCar)", queue)
        self.assertIn("fitters[i].SetWorkTarget(null)", queue)

    def test_fitter_animation_changes_pose_for_inspection_exterior_interior_and_final_check(self):
        fitter = source("Assets/Scripts/World/MakkahAutoFitterAnimation.cs")
        queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
        self.assertIn("public void SetWorkStage(int stage)", fitter)
        self.assertIn("case 1: // Exterior lights and trim", fitter)
        self.assertIn("case 2: // Interior accessories", fitter)
        self.assertIn("case 3: // Final inspection", fitter)
        self.assertIn("GetDecorationWorkStage(firstJob)", queue)
        self.assertIn("GetDecorationWorkStage(secondJob)", queue)
        self.assertIn("private int GetDecorationWorkStage(int jobIndex)", queue)

    def test_fitters_aim_at_the_next_uninstalled_decoration_component(self):
        queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
        self.assertIn("private Transform GetDecorationWorkTarget(int jobIndex)", queue)
        self.assertIn("package.GetChild(partIndex)", queue)
        self.assertIn("SetWorkTarget(firstWorkPoint != null ? firstWorkPoint : firstCar)", queue)
        self.assertIn("SetWorkTarget(secondWorkPoint != null ? secondWorkPoint : secondCar)", queue)
        self.assertIn('partName.IndexOf("Spoiler"', queue)
        self.assertIn('partName.IndexOf("Ambient"', queue)

    def test_customer_decoration_parts_install_in_stages_during_fitting(self):
        queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
        self.assertIn("private readonly float[] serviceTotal = new float[3]", queue)
        self.assertIn("UpdateDecorationInstallProgress(i)", queue)
        self.assertIn("SetActive(false)", queue)
        self.assertIn("Mathf.CeilToInt(elapsed * total)", queue)
        self.assertIn("Parts installed:", queue)
        self.assertIn('key + "Duration"', queue)
        self.assertIn("GetInstalledDecorationPartCount", queue)

    def test_completed_customer_car_keeps_bay_reserved_until_delivery(self):
        queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
        self.assertIn("customerState[i] == 2 || customerState[i] == 3 || customerState[i] == 5", queue)
        self.assertIn("customerState[i] != 2 && customerState[i] != 3 && customerState[i] != 5", queue)

    def test_customer_exit_lane_clears_before_workshop_bay_can_be_rebooked(self):
        queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
        self.assertIn("customerState[i] == 6 && vehicleRouteStep[i] < 1", queue)
        self.assertIn("customerState[i] != 5 && !(customerState[i] == 6 && vehicleRouteStep[i] < 1)", queue)

    def test_paid_workshop_services_credit_business_ledger_on_completion(self):
        service = source("Assets/Scripts/World/MakkahAutoWorkshopService.cs")
        manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        self.assertIn("business.RecordWorkshopServiceSale(ServicePrices", service)
        self.assertIn("public bool RecordWorkshopServiceSale(int saleAmount)", manager)
        self.assertIn("grossRevenue = Mathf.Min(2000000000, grossRevenue + saleAmount)", manager)
        self.assertIn("expenses = Mathf.Min(2000000000, expenses + Mathf.Max(150, saleAmount / 4))", manager)

    def test_expired_paid_service_completes_after_business_manager_awake(self):
        service = source("Assets/Scripts/World/MakkahAutoWorkshopService.cs")
        self.assertIn("if (remaining <= 0f) completeOnStart = true", service)
        self.assertIn("if (completeOnStart) CompleteService()", service)


    def test_fitter_arm_body_and_tool_poses_blend_smoothly_between_work_stages(self):
        fitter = source("Assets/Scripts/World/MakkahAutoFitterAnimation.cs")
        self.assertIn("float poseBlend = 1f - Mathf.Exp(-8f * Time.deltaTime)", fitter)
        self.assertIn("Quaternion.Slerp(leftArm.localRotation", fitter)
        self.assertIn("Quaternion.Slerp(rightArm.localRotation", fitter)
        self.assertIn("Quaternion.Slerp(upperBody.localRotation", fitter)
        self.assertIn("Quaternion.Slerp(handTools[i].transform.localRotation", fitter)


    def test_customer_delivery_sale_and_reputation_are_guarded_per_order(self):
        queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
        self.assertIn("private readonly bool[] customerSaleRecorded = new bool[3]", queue)
        self.assertIn('key + "SaleRecorded"', queue)
        self.assertIn("if (!customerSaleRecorded[index])", queue)
        self.assertIn("customerSaleRecorded[index] = true;\n                    SaveCustomer(index);", queue)
        self.assertIn("customerSaleRecorded[index] = false;", queue)
        self.assertIn("business.RecordCustomerSale(customerPackage[index]", queue)
        self.assertIn('PlayerPrefs.SetInt("PSR_MakkahAuto_CustomerJobs"', queue)


    def test_delivered_customer_sees_itemized_final_payment_receipt(self):
        queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
        self.assertIn('customerState[nearest] == 4', queue)
        self.assertIn('MAKKAH AUTO - PAYMENT RECEIPT', queue)
        self.assertIn('int partsAmount = Mathf.RoundToInt(receiptTotal * 0.65f)', queue)
        self.assertIn('int fittingAmount = receiptTotal - partsAmount', queue)
        self.assertIn('Discount / tax: Rs 0', queue)
        self.assertIn('TOTAL PAID: Rs ', queue)
        self.assertIn('Payment status: RECEIVED', queue)
        self.assertIn('Delivery status: COMPLETED', queue)


    def test_delivery_receipts_are_snapshotted_persisted_and_numbered(self):
        queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
        self.assertIn("private readonly int[] receiptNumber = new int[3]", queue)
        self.assertIn('key + "ReceiptNumber"', queue)
        self.assertIn('key + "ReceiptAmount"', queue)
        self.assertIn('key + "ReceiptPackage"', queue)
        self.assertIn("PlayerPrefs.SetInt(ReceiptSequenceKey, nextReceipt)", queue)
        self.assertIn("ReceiptHistoryPrefix + (nextReceipt % ReceiptHistoryCapacity)", queue)
        self.assertIn("RECENT DELIVERY RECEIPTS", queue)
        self.assertIn("receiptAmount[nearest]", queue)
        self.assertIn("receiptPackage[nearest]", queue)
        self.assertIn("receiptNumber[index] = 0;", queue)


    def test_inventory_supplier_order_cost_never_charges_for_stock_cap_overflow(self):
        manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        self.assertIn("public int GetRestockQuantityAvailable(int index, int requestedQuantity)", manager)
        self.assertIn("99 - stock[index] - supplierPending[index]", manager)
        self.assertIn("public int GetRestockCost(int index, int requestedQuantity)", manager)
        self.assertIn("(long)Wholesale[index] * actualQuantity", manager)
        self.assertIn("supplierPending[index] = actualQuantity", manager)
        self.assertIn("if (businessCash < cost) return false", manager)

    def test_business_office_has_stock_alerts_and_supplier_order_controls(self):
        manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        self.assertIn('"OUT OF STOCK" : onHand + pending <= 2 ? "LOW STOCK" : "IN STOCK"', manager)
        self.assertIn('GUILayout.Button("ORDER +1 | Rs "', manager)
        self.assertIn('GUILayout.Button("ORDER +3 | Rs "', manager)
        self.assertIn('GUILayout.Button("ORDER +5 | Rs "', manager)
        self.assertIn('GUILayout.Button("ORDER TO 5")', manager)
        self.assertIn('GUILayout.Label("SUPPLIER DELIVERY ETA: "', manager)


    def test_supplier_purchase_orders_reserve_cash_and_stock_capacity(self):
        manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        self.assertIn("public bool TryPlaceSupplierOrder(int index, int quantity)", manager)
        self.assertIn("supplierPending[index] > 0", manager)
        self.assertIn("99 - stock[index] - supplierPending[index]", manager)
        self.assertIn("businessCash -= cost", manager)
        self.assertIn("supplierPending[index] = actualQuantity", manager)
        self.assertIn("DateTime.UtcNow.AddSeconds(SupplierDeliverySeconds).Ticks", manager)

    def test_supplier_delivery_persists_and_adds_stock_after_eta(self):
        manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        self.assertIn('Prefix + "SupplierPending" + i', manager)
        self.assertIn('Prefix + "SupplierDeliveryTicks" + i', manager)
        self.assertIn("public int GetSupplierDeliverySecondsRemaining(int index)", manager)
        self.assertIn("nowTicks < supplierDeliveryUtcTicks[i]", manager)
        self.assertIn("int receivedQuantity = supplierPending[i]", manager)
        self.assertIn("supplierArrived[i] = Mathf.Min(99, supplierArrived[i] + receivedQuantity)", manager)
        self.assertIn("supplierPending[i] = 0", manager)
        self.assertNotIn("stock[i] = Mathf.Min(99, stock[i] + receivedQuantity)", manager)
        self.assertIn('GUILayout.Label("SUPPLIER DELIVERY ETA: "', manager)
        self.assertIn('GUILayout.Button("ORDER TO 5")', manager)


    def test_supplier_delivery_bay_builder_creates_van_cartons_shelves_and_pallet_jack(self):
        builder = source("Assets/Editor/PakistanMakkahAutoSupplierDeliveryBuilder.cs")
        self.assertIn('Build Makkah Auto Supplier Delivery Bay', builder)
        self.assertIn('Makkah Auto supplier delivery van', builder)
        self.assertIn('Delivery Cartons', builder)
        self.assertIn('Auto accessories receiving shelves', builder)
        self.assertIn('Manual pallet jack', builder)
        self.assertIn('Supplier Delivery Driver', builder)
        self.assertIn('Driver torso - navy work shirt', builder)
        self.assertIn('no duplicate was created', builder)

    def test_supplier_delivery_cartons_animate_to_storage_near_saved_delivery_eta(self):
        delivery = source("Assets/Scripts/World/MakkahAutoSupplierDeliveryBay.cs")
        self.assertIn("GetSupplierDeliverySecondsRemaining(i) <= UnloadDuration", delivery)
        self.assertIn("Vector3.Lerp(vanParkedPosition, vanArrivalPosition, smooth)", delivery)
        self.assertIn("Vector3.Lerp(cartonStart[i], cartonEnd[i], smooth)", delivery)
        self.assertIn("GetSupplierPendingQuantity(unloadingPackage)", delivery)
        self.assertIn("private const float UnloadDuration = 12f", delivery)
        self.assertIn("workerLeftArm.localRotation = Quaternion.Euler", delivery)
        self.assertIn("workerRightArm.localRotation = Quaternion.Euler", delivery)


    def test_supplier_delivery_creates_persisted_goods_received_note(self):
        manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        self.assertIn("private int receivingNoteNumber", manager)
        self.assertIn('Prefix + "ReceivingNoteNumber"', manager)
        self.assertIn('Prefix + "LatestReceivingItem"', manager)
        self.assertIn('Prefix + "LatestReceivingQuantity"', manager)
        self.assertIn('Prefix + "LatestReceivingUtc"', manager)
        self.assertIn('public string LatestReceivingNote', manager)
        self.assertIn('int receivedQuantity = supplierPending[i]', manager)
        self.assertIn('latestReceivingUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")', manager)
        self.assertIn('GUILayout.Label("GOODS RECEIVED NOTE (GRN)")', manager)
        self.assertIn('GUILayout.Label(LatestReceivingNote)', manager)


    def test_supplier_goods_received_notes_keep_a_persisted_rolling_history(self):
        manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        self.assertIn("private const int ReceivingHistoryCapacity = 30", manager)
        self.assertIn("receivingHistoryItem = new int[ReceivingHistoryCapacity]", manager)
        self.assertIn("receivingHistoryQuantity = new int[ReceivingHistoryCapacity]", manager)
        self.assertIn("receivingHistoryUtc = new string[ReceivingHistoryCapacity]", manager)
        self.assertIn('Prefix + "GRNItem" + i', manager)
        self.assertIn('Prefix + "GRNQuantity" + i', manager)
        self.assertIn('Prefix + "GRNUtc" + i', manager)
        self.assertIn("int historySlot = receivingNoteNumber % ReceivingHistoryCapacity", manager)
        self.assertIn("int visibleReceipts = Mathf.Min(receivingNoteNumber, 5)", manager)
        self.assertIn('"GRN-" + receiptSequence.ToString("D5")', manager)


    def test_inventory_bin_codes_and_damaged_stock_quarantine_are_persisted(self):
        manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        self.assertIn('private static readonly string[] BinCodes = { "LED-A01", "INT-B02", "ELE-C03", "CAB-D04", "EXT-E05", "KIT-F06" }', manager)
        self.assertIn("private readonly int[] damagedStock = new int[6]", manager)
        self.assertIn('Prefix + "Damaged" + i', manager)
        self.assertIn("public bool TryQuarantineDamagedStock(int index, int quantity)", manager)
        self.assertIn("public bool TryReleaseQuarantinedStock(int index, int quantity)", manager)
        self.assertIn("stock[index] -= quantity", manager)
        self.assertIn("damagedStock[index] = Mathf.Min(99, damagedStock[index] + quantity)", manager)
        self.assertIn("damagedStock[index] -= quantity", manager)
        self.assertIn('GUILayout.Button("QUARANTINE DAMAGED -1")', manager)
        self.assertIn('GUILayout.Button("RELEASE CHECKED -1")', manager)
        self.assertIn('" | BIN " + BinCodes[i]', manager)


    def test_supplier_shortage_claims_reduce_usable_stock_and_persist(self):
        manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        self.assertIn("private readonly int[] supplierShortage = new int[6]", manager)
        self.assertIn('Prefix + "Shortage" + i', manager)
        self.assertIn("public bool ReportSupplierShortage(int index, int quantity)", manager)
        self.assertIn("supplierShortage[index] = Mathf.Min(2000000000, supplierShortage[index] + quantity)", manager)
        self.assertIn('"Supplier shortage claim"', manager)
        self.assertIn('GUILayout.Button("REPORT SUPPLIER SHORT -1")', manager)

    def test_physical_stocktake_adjustments_keep_a_persisted_rolling_audit_log(self):
        manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        self.assertIn("private const int StockAdjustmentHistoryCapacity = 20", manager)
        self.assertIn("public bool AdjustPhysicalStockCount(int index, int countedQuantity)", manager)
        self.assertIn("int delta = countedQuantity - stock[index]", manager)
        self.assertIn('"Physical stock count"', manager)
        self.assertIn('Prefix + "AdjustmentSequence"', manager)
        self.assertIn('Prefix + "AdjustmentItem" + i', manager)
        self.assertIn('Prefix + "AdjustmentDelta" + i', manager)
        self.assertIn('Prefix + "AdjustmentReason" + i', manager)
        self.assertIn('Prefix + "AdjustmentUtc" + i', manager)
        self.assertIn('GUILayout.Button("STOCKTAKE -1")', manager)
        self.assertIn('GUILayout.Button("STOCKTAKE +1")', manager)
        self.assertIn('RECENT STOCK ADJUSTMENT / SHORTAGE LOG', manager)


    def test_stock_can_transfer_between_main_and_overflow_bins_with_persisted_slips(self):
        manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        self.assertIn("private readonly int[] overflowBinStock = new int[6]", manager)
        self.assertIn('Prefix + "OverflowBin" + i', manager)
        self.assertIn("public bool TryTransferStockToOverflowBin(int index, int quantity)", manager)
        self.assertIn("public bool TryReturnStockFromOverflowBin(int index, int quantity)", manager)
        self.assertIn("GetPrimaryBinStock(index) < quantity", manager)
        self.assertIn("overflowBinStock[index] < quantity", manager)
        self.assertIn('"-OVR"', manager)
        self.assertIn('GUILayout.Button("TRANSFER TO OVERFLOW +1")', manager)
        self.assertIn('GUILayout.Button("RETURN TO MAIN +1")', manager)
        self.assertIn("Main bin: " + '" + GetPrimaryBinStock(i)', manager)
        self.assertIn("Overflow bin: " + '" + overflowBinStock[i]', manager)
        self.assertIn("RecordStockAdjustment(index, 0, " + '"Bin transfer "', manager)


    def test_supplier_delivery_worker_and_pallet_jack_perform_putaway_animation(self):
        controller = source("Assets/Scripts/World/MakkahAutoSupplierDeliveryBay.cs")
        builder = source("Assets/Editor/PakistanMakkahAutoSupplierDeliveryBuilder.cs")
        self.assertIn('palletJack = transform.Find("Manual pallet jack")', controller)
        self.assertIn("palletJackStartPosition", controller)
        self.assertIn("palletJackEndPosition", controller)
        self.assertIn("Vector3.Lerp(palletJackStartPosition, palletJackEndPosition, smooth)", controller)
        self.assertIn("palletJack.localPosition + new Vector3(-1.0f, 0f, -0.45f)", controller)
        self.assertIn("Driver high visibility yellow safety vest", builder)
        self.assertIn("RECEIVING / PUT-AWAY", builder)
        self.assertIn("Pallet jack wheel", builder)
        self.assertIn("Bin code label", builder)


    def test_supplier_delivery_waits_for_inspection_before_becoming_usable_stock(self):
        manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        self.assertIn("private readonly int[] supplierArrived = new int[6]", manager)
        self.assertIn('Prefix + "SupplierArrived" + i', manager)
        self.assertIn("supplierArrived[i] = Mathf.Min(99, supplierArrived[i] + receivedQuantity)", manager)
        self.assertIn("public int GetSupplierArrivedQuantity(int index)", manager)
        self.assertIn("public bool TryAcceptSupplierDelivery(int index, int acceptedQuantity)", manager)
        self.assertIn("stock[index] += acceptedQuantity", manager)
        self.assertIn("public bool ReportArrivedSupplierShortage(int index, int quantity)", manager)
        self.assertIn('"Supplier GRN accepted"', manager)
        self.assertIn('"Supplier delivery shortage / rejected"', manager)
        self.assertIn('GUILayout.Button("ACCEPT ALL (" + arrived + ")")', manager)
        self.assertIn('GUILayout.Button("REPORT SHORT / REJECT 1")', manager)
        self.assertIn('" | At receiving dock: " + arrived', manager)


    def test_arrived_supplier_stock_reserves_capacity_until_inspection_is_closed(self):
        manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        self.assertIn("99 - stock[index] - supplierPending[index] - supplierArrived[index]", manager)
        self.assertIn("supplierPending[index] > 0 || supplierArrived[index] > 0", manager)
        self.assertIn("Mathf.Max(0, Mathf.Min(requestedQuantity", manager)



    def test_supplier_receiving_has_separate_inspection_quarantine_and_accepted_staging_zones(self):
        builder = source("Assets/Editor/PakistanMakkahAutoSupplierDeliveryBuilder.cs")
        self.assertIn('INCOMING PARTS INSPECTION STATION', builder)
        self.assertIn('Inspection worktop stainless steel', builder)
        self.assertIn('CHECK PO  /  COUNT QTY  /  CHECK DAMAGE', builder)
        self.assertIn('RED QUARANTINE AND REJECTED STOCK CAGE', builder)
        self.assertIn('Quarantine mesh vertical bar', builder)
        self.assertIn('HOLD  /  REJECTED', builder)
        self.assertIn('GREEN ACCEPTED STOCK STAGING RACK', builder)
        self.assertIn('ACCEPTED  /  PUT-AWAY', builder)
        self.assertIn('private static void Label(Transform parent', builder)


    def test_supplier_accept_and_reject_actions_persist_visual_event_counters(self):
        manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        self.assertIn("private int acceptedReceivingActionCount", manager)
        self.assertIn("private int rejectedReceivingActionCount", manager)
        self.assertIn('Prefix + "AcceptedReceivingActions"', manager)
        self.assertIn('Prefix + "RejectedReceivingActions"', manager)
        self.assertIn("acceptedReceivingActionCount = Mathf.Min(2000000000, acceptedReceivingActionCount + 1)", manager)
        self.assertIn("rejectedReceivingActionCount = Mathf.Min(2000000000, rejectedReceivingActionCount + 1)", manager)
        self.assertIn("public int AcceptedReceivingActionCount", manager)
        self.assertIn("public int RejectedReceivingActionCount", manager)

    def test_supplier_cartons_stage_at_inspection_then_move_on_accept_or_reject(self):
        controller = source("Assets/Scripts/World/MakkahAutoSupplierDeliveryBay.cs")
        self.assertIn('transform.Find("INCOMING PARTS INSPECTION STATION")', controller)
        self.assertIn('transform.Find("GREEN ACCEPTED STOCK STAGING RACK")', controller)
        self.assertIn('transform.Find("RED QUARANTINE AND REJECTED STOCK CAGE")', controller)
        self.assertIn("QueueDispositionChanges()", controller)
        self.assertIn("UpdateDispositionAnimation()", controller)
        self.assertIn("business.AcceptedReceivingActionCount", controller)
        self.assertIn("business.RejectedReceivingActionCount", controller)
        self.assertIn("cartons.InverseTransformPoint(destination.TransformPoint(localTarget))", controller)
        self.assertIn("private const float DispositionDuration = 1.15f", controller)

if __name__ == "__main__":
    unittest.main()
