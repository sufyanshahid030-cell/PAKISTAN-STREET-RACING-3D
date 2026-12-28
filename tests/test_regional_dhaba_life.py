import pathlib
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
DHABA = ROOT / "Assets/Scripts/World/RoadsideDhaba.cs"
CUSTOMER = ROOT / "Assets/Scripts/World/RegionalDhabaCustomerAnimation.cs"
WORKER = ROOT / "Assets/Scripts/World/RegionalDhabaWorkerAnimation.cs"
COOKING = ROOT / "Assets/Scripts/World/RegionalDhabaCookingVisuals.cs"
TABLE_SERVICE = ROOT / "Assets/Scripts/World/RegionalDhabaTableService.cs"
BUSINESS = ROOT / "Assets/Scripts/World/RegionalDhabaBusinessManager.cs"
BUILDER = ROOT / "Assets/Editor/PakistanRegionalRouteBuilder.cs"


class RegionalDhabaLifeTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.dhaba = DHABA.read_text(encoding="utf-8")
        cls.customer = CUSTOMER.read_text(encoding="utf-8")
        cls.worker = WORKER.read_text(encoding="utf-8")
        cls.cooking = COOKING.read_text(encoding="utf-8")
        cls.table_service = TABLE_SERVICE.read_text(encoding="utf-8")
        cls.business = BUSINESS.read_text(encoding="utf-8")
        cls.builder = BUILDER.read_text(encoding="utf-8")

    def test_dhaba_orders_add_to_shared_player_consumable_bag(self):
        self.assertIn('"PSR_VENDOR_INVENTORY_0"', self.dhaba)
        self.assertIn('"PSR_VENDOR_INVENTORY_1"', self.dhaba)
        self.assertIn("PlayerPrefs.SetInt(\"PSR_VENDOR_INVENTORY_1\"", self.dhaba)
        self.assertIn("PlayerPrefs.SetInt(\"PSR_VENDOR_INVENTORY_0\"", self.dhaba)

    def test_dhaba_supports_drinking_and_eating_to_restore_needs(self):
        self.assertIn("playerNeeds.ConsumeWater()", self.dhaba)
        self.assertIn("playerNeeds.ConsumeSnack()", self.dhaba)
        self.assertIn('GUILayout.Button("DRINK")', self.dhaba)
        self.assertIn('GUILayout.Button("EAT MEAL")', self.dhaba)

    def test_multi_collider_player_presence_does_not_close_early(self):
        self.assertIn("colliderCount++", self.dhaba)
        self.assertIn("if (colliderCount > 0) return", self.dhaba)

    def test_bag_capacity_is_checked_before_wallet_charge(self):
        self.assertIn("Your bag is full for this item.", self.dhaba)
        self.assertLess(self.dhaba.index("Your bag is full for this item."), self.dhaba.index("nearbyPlayer.TrySpendCash(price)"))
        self.assertIn('mealsSold = PlayerPrefs.GetInt(Key("meals"), 0)', self.dhaba)

    def test_service_area_has_dining_tables_stools_and_seated_customers(self):
        self.assertIn("Dining Table ", self.builder)
        self.assertIn("Dining Stool ", self.builder)
        self.assertIn("Table Serving Mat ", self.builder)
        self.assertIn("Meal Plate ", self.builder)
        self.assertIn("Chai Glass ", self.builder)
        self.assertIn("Dhaba Cooking Stove", self.builder)
        self.assertIn("Cooking Pot", self.builder)
        self.assertIn("Dhaba Serving Shelf", self.builder)
        self.assertIn("Seated Dhaba Customer ", self.builder)
        self.assertIn("AddComponent<RegionalDhabaCustomerAnimation>()", self.builder)

    def test_seated_customers_have_idle_and_eating_gestures(self):
        self.assertIn('transform.Find("Eating Arm")', self.customer)
        self.assertIn('transform.Find("Head")', self.customer)
        self.assertIn("Mathf.Sin(t * 1.7f)", self.customer)
        self.assertIn("Mathf.Max(0f, Mathf.Sin(t * 1.7f))", self.customer)
        self.assertIn("MoveTo(entryPosition)", self.customer)
        self.assertIn("MoveTo(seatPosition)", self.customer)
        self.assertIn("eatingSeconds", self.customer)

    def test_worker_carries_tray_between_counter_and_tables(self):
        self.assertIn("WalkTo(tables[order.tableIndex])", self.worker)
        self.assertIn("WalkTo(counterPosition)", self.worker)
        self.assertIn("ServeAtTable(order.meal)", self.worker)
        self.assertIn("PrepareOrder(order.meal)", self.worker)
        self.assertIn("Serving Tray", self.builder)
        self.assertIn('servingTray.name = "Serving Tray"', self.builder)
        self.assertIn("RegionalDhabaWorkerAnimation", self.builder)
        self.assertIn("workerRoutine.Configure(workerCounter, servingPoints)", self.builder)


    def test_player_can_order_chai_or_meal_at_each_table(self):
        self.assertIn("RegionalDhabaTableService", self.builder)
        self.assertIn("Table Service Zone ", self.builder)
        self.assertIn("tableService.Configure(stop.name + \" Dhaba Table \"", self.builder)
        self.assertIn('GUILayout.Button("CHAI Rs " + chaiPrice', self.table_service)
        self.assertIn('GUILayout.Button("MEAL Rs " + mealPrice', self.table_service)

    def test_table_order_charges_once_and_delivers_to_shared_bag(self):
        self.assertIn("if (orderPending) return", self.table_service)
        self.assertIn("player.TrySpendCash(price)", self.table_service)
        self.assertIn("StartCoroutine(DeliverAfterDelay(meal, key))", self.table_service)
        self.assertIn("WaitForSeconds(deliverySeconds)", self.table_service)
        self.assertIn("PlayerPrefs.SetInt(inventoryKey", self.table_service)
        self.assertIn("Your bag is full.", self.table_service)

    def test_table_service_tracks_multiple_player_colliders(self):
        self.assertIn("overlapCount++", self.table_service)
        self.assertIn("overlapCount = Mathf.Max(0, overlapCount - 1)", self.table_service)
        self.assertIn("if (overlapCount > 0) return", self.table_service)

    def test_dhaba_counter_has_animated_worker(self):
        self.assertIn("Dhaba Counter Worker", self.builder)
        self.assertIn("AddComponent<RegionalVendorIdleAnimation>()", self.builder)

    def test_player_orders_are_queued_for_waiter_and_delivered_at_their_table(self):
        self.assertIn("waiter.EnqueueOrder(this, tableIndex, meal)", self.table_service)
        self.assertIn("BindWaiter(RegionalDhabaWorkerAnimation worker, int index)", self.table_service)
        self.assertIn("EnqueueOrder(this, tableIndex, meal)", self.table_service)
        self.assertIn("order.table.CompleteDelivery(order.meal)", self.worker)
        self.assertIn("WalkTo(tables[order.tableIndex])", self.worker)
        self.assertIn("WalkTo(counterPosition)", self.worker)
        self.assertIn("tableService.BindWaiter(workerRoutine, tableIndex)", self.builder)
        self.assertIn("CancelWaiterDelivery()", self.table_service)

    def test_waiter_tray_shows_the_ordered_chai_or_meal_prop(self):
        self.assertIn('tray.Find("Tray Chai Glass")', self.worker)
        self.assertIn('tray.Find("Tray Meal Plate")', self.worker)
        self.assertIn("chaiVisual.gameObject.SetActive(!meal)", self.worker)
        self.assertIn("mealVisual.gameObject.SetActive(meal)", self.worker)
        self.assertIn('trayChai.name = "Tray Chai Glass"', self.builder)
        self.assertIn('trayMeal.name = "Tray Meal Plate"', self.builder)

    def test_dhaba_stove_has_procedural_flame_steam_and_pot_motion(self):
        self.assertIn("RegionalDhabaCookingVisuals", self.builder)
        self.assertIn("cookingVisuals.Configure(cookingPot.transform)", self.builder)
        self.assertIn("Stove Flame Visual", self.cooking)
        self.assertIn("Cooking Steam", self.cooking)
        self.assertIn("emission.rateOverTime", self.cooking)
        self.assertIn("pot.localPosition", self.cooking)

    def test_dhaba_business_ledger_tracks_stock_sales_costs_and_profit(self):
        self.assertIn("RegionalDhabaBusinessManager", self.builder)
        self.assertIn("dhabaBusiness.Configure(route + \"_\" + stop.name)", self.builder)
        self.assertIn("tableService.BindBusiness(dhabaBusiness)", self.builder)
        self.assertIn("TrySell(PlayerProgression player, bool meal, int price)", self.business)
        self.assertIn("chaiStock--", self.business)
        self.assertIn("mealStock--", self.business)
        self.assertIn("GrossRevenue", self.business)
        self.assertIn("OperatingCosts", self.business)
        self.assertIn("NetProfit", self.business)
        self.assertIn("DateTime.UtcNow", self.business)

    def test_table_order_creates_visible_chai_or_meal_model_after_delivery(self):
        self.assertIn("ShowServedFood(meal)", self.table_service)
        self.assertIn("Served Dhaba Meal", self.table_service)
        self.assertIn("Curry Bowl", self.table_service)
        self.assertIn("Rice Serving", self.table_service)
        self.assertIn("Served Dhaba Chai", self.table_service)
        self.assertIn("Chai Surface", self.table_service)

    def test_player_can_consume_a_delivered_table_serving_and_restore_needs(self):
        self.assertIn("hasServedFood = true", self.table_service)
        self.assertIn("ConsumeServedFood()", self.table_service)
        self.assertIn('GUILayout.Button(servedMeal ? "EAT SERVED MEAL" : "DRINK SERVED CHAI"', self.table_service)
        self.assertIn("PlayerPrefs.SetInt(key, count - 1)", self.table_service)
        self.assertIn("needs.ConsumeSnack()", self.table_service)
        self.assertIn("needs.ConsumeWater()", self.table_service)
        self.assertIn("hasServedFood = false", self.table_service)

    def test_empty_dhaba_tables_start_without_food_props(self):
        self.assertIn("plate.SetActive(false)", self.builder)
        self.assertIn("teaGlass.SetActive(false)", self.builder)
        self.assertIn("Food appears only after a paid table order is delivered", self.builder)

    def test_interrupted_paid_orders_refund_exactly_once(self):
        self.assertIn("paidOrderPlayer = player", self.table_service)
        self.assertIn("paidOrderPrice = price", self.table_service)
        self.assertIn("private void RefundPendingOrder()", self.table_service)
        self.assertIn("paidOrderPlayer.RefundCash(paidOrderPrice)", self.table_service)
        self.assertIn("if (!orderPending) return", self.table_service)
        self.assertIn("RefundPendingOrder();", self.table_service)
        self.assertIn("Your payment was refunded", self.table_service)

    def test_waiter_skips_table_orders_after_service_zone_is_disabled(self):
        self.assertIn("!order.table.isActiveAndEnabled", self.worker)
        self.assertIn("order.table.CompleteDelivery(order.meal)", self.worker)
        self.assertIn("activeTable = null", self.worker)

    def test_dhaba_delivery_is_paid_order_only_and_rechecks_bag_capacity(self):
        self.assertIn("public bool CompleteDelivery(bool meal)", self.table_service)
        self.assertIn("if (!orderPending || paidOrderPlayer == null) return false", self.table_service)
        self.assertIn("if (currentCount >= 99)", self.table_service)
        self.assertIn("RefundPendingOrder();", self.table_service)
        self.assertIn("PlayerPrefs.SetInt(inventoryKey, currentCount + 1)", self.table_service)
        self.assertIn("return true", self.table_service)

    def test_dhaba_guests_have_two_arms_and_two_legs_with_seated_gestures(self):
        for limb in ("Resting Arm", "Left Leg", "Right Leg"):
            self.assertIn(f'transform.Find("{limb}")', self.customer)
            self.assertIn(f'{limb}', self.builder)
        self.assertIn("eatingArm.localRotation", self.customer)
        self.assertIn("restingArm.localRotation", self.customer)
        self.assertIn("leftLeg.localRotation", self.customer)
        self.assertIn("rightLeg.localRotation", self.customer)
        self.assertIn("ResetLimbPose()", self.customer)


    def test_interrupted_table_order_reverses_business_ledger_and_stock(self):
        self.assertIn("paidOrderBusiness = business", self.table_service)
        self.assertIn("paidOrderBusinessDate = business != null ? business.StockDate : null", self.table_service)
        self.assertIn("paidOrderBusiness.RefundSale(paidOrderMeal, paidOrderPrice, paidOrderBusinessDate)", self.table_service)
        self.assertIn("public void RefundSale(bool meal, int price, string saleDate)", self.business)
        self.assertIn("grossRevenue = Mathf.Max(0, grossRevenue - price)", self.business)
        self.assertIn("cashBalance = Mathf.Max(0, cashBalance - price)", self.business)
        self.assertIn("operatingCosts = Mathf.Max(0, operatingCosts - (meal ? 165 : 48))", self.business)
        self.assertIn("mealStock = Mathf.Min(mealStockLimit, mealStock + 1)", self.business)
        self.assertIn("chaiStock = Mathf.Min(chaiStockLimit, chaiStock + 1)", self.business)

    def test_refund_after_utc_stock_rollover_does_not_restore_old_stock_to_new_day(self):
        self.assertIn("saleDate == stockDate", self.business)
        self.assertIn("Never add yesterday's returned stock", self.business)

    def test_successful_delivery_clears_refund_transaction_without_reversing_sale(self):
        self.assertIn("ClearPaidOrder();", self.table_service)
        self.assertIn("private void ClearPaidOrder()", self.table_service)
        self.assertIn("paidOrderBusiness = null;", self.table_service)

if __name__ == "__main__":
    unittest.main()
