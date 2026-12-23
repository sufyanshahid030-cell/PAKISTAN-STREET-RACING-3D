from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


class GarageAtomicPurchaseTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.progression = (ROOT / "Assets/Scripts/Progression/PlayerProgression.cs").read_text(encoding="utf-8")
        cls.selection = (ROOT / "Assets/Scripts/Garage/GarageSelection.cs").read_text(encoding="utf-8")
        cls.upgrades = (ROOT / "Assets/Scripts/Garage/VehicleUpgradeSystem.cs").read_text(encoding="utf-8")

    def test_vehicle_unlock_and_payment_share_one_save(self):
        method = self.progression.split("public bool TryPurchaseUnlock", 1)[1].split("public bool TryPurchaseUpgrade", 1)[0]
        self.assertIn("PlayerPrefs.SetInt(ownershipKey, 1)", method)
        self.assertIn("Save();", method)
        self.assertIn("TryPurchaseUnlock(data.unlockCost, OwnedPrefix + data.id)", self.selection)
        self.assertNotIn("PlayerPrefs.SetInt(OwnedPrefix + data.id, 1)", self.selection)

    def test_invalid_or_unowned_saved_selection_is_normalized_and_persisted(self):
        self.assertIn("if (!IsOwned(selectedVehicleIndex)) selectedVehicleIndex = 60;", self.selection)
        self.assertIn("PlayerPrefs.GetInt(SelectedKey, -1) != selectedVehicleIndex", self.selection)
        self.assertIn("PlayerPrefs.SetInt(PaintKey, selectedPaintIndex)", self.selection)
        self.assertIn("LoadPaintForSelectedVehicle(true)", self.selection)
        self.assertIn("PlayerPrefs.SetInt(SelectedKey, selectedVehicleIndex)", self.selection)

    def test_upgrade_level_and_payment_share_one_save(self):
        method = self.progression.split("public bool TryPurchaseUpgrade", 1)[1].split("public bool TrySpendCash", 1)[0]
        self.assertIn("PlayerPrefs.SetInt(upgradeKey, newLevel)", method)
        self.assertIn("Save();", method)
        self.assertIn("TryPurchaseUpgrade(Costs[level], prefix + vehicleId, level + 1)", self.upgrades)
        self.assertNotIn("PlayerPrefs.SetInt(prefix + vehicleId, level + 1)", self.upgrades)

    def test_suspension_upgrade_is_persisted_and_applied_to_physics(self):
        self.assertIn("SuspensionPrefix", self.upgrades)
        self.assertIn("SuspensionLevel(string vehicleId)", self.upgrades)
        self.assertIn("UpgradeType.Suspension", self.upgrades)
        suspension = (ROOT / "Assets/Scripts/Vehicle/VehicleSuspensionController.cs").read_text(encoding="utf-8")
        self.assertIn("ApplyGarageUpgradeLevel(int level)", suspension)
        self.assertIn("suspension.ApplyGarageUpgradeLevel(suspensionLevel)", self.upgrades)
        self.assertIn("case UpgradeType.Suspension: return upgrades.SuspensionLevel(id);", self.selection)

    def test_paint_is_persisted_independently_for_each_vehicle(self):
        self.assertIn("VehiclePaintPrefix", self.selection)
        self.assertIn("PSR_Garage_Paint_", self.selection)
        self.assertIn("LoadPaintForSelectedVehicle(true);", self.selection)
        self.assertIn("LoadPaintForSelectedVehicle(false);", self.selection)
        self.assertIn("PlayerPrefs.GetInt(key, fallback)", self.selection)
        self.assertIn("PlayerPrefs.SetInt(key, selectedPaintIndex)", self.selection)
        self.assertIn("SaveSelectedPaint();", self.selection)
        self.assertIn("GarageCatalog.Paints[selectedPaintIndex]", self.selection)

    def test_wheel_finish_is_saved_per_vehicle_and_applied_to_preview(self):
        catalog = (ROOT / "Assets/Scripts/Garage/GarageCatalog.cs").read_text(encoding="utf-8")
        visual = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        hud = (ROOT / "Assets/Scripts/Garage/GarageHUD.cs").read_text(encoding="utf-8")
        scene = (ROOT / "Assets/Editor/PrototypeSceneBuilder.cs").read_text(encoding="utf-8")
        self.assertIn("WheelFinishPrefix", self.selection)
        self.assertIn("LoadWheelFinishForSelectedVehicle();", self.selection)
        self.assertIn("SaveSelectedWheelFinish();", self.selection)
        self.assertIn("PlayerPrefs.SetInt(WheelFinishPrefix + SelectedVehicle.id, selectedWheelFinishIndex)", self.selection)
        self.assertIn("ApplyWheelFinish();", self.selection)
        self.assertIn("WheelFinishNames", catalog)
        self.assertIn("WheelFinishes", catalog)
        self.assertIn("wheelFinishParts", visual)
        self.assertIn("SetWheelFinish(Color finish)", visual)
        self.assertIn("NextWheelFinish()", hud)
        self.assertIn("NEXT RIM FINISH", scene)
        self.assertIn("garageHud.NextWheelFinish", scene)

    def test_spoiler_styles_and_registration_plate_are_saved_per_vehicle(self):
        visual = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        hud = (ROOT / "Assets/Scripts/Garage/GarageHUD.cs").read_text(encoding="utf-8")
        scene = (ROOT / "Assets/Editor/PrototypeSceneBuilder.cs").read_text(encoding="utf-8")
        self.assertIn("SpoilerPrefix", self.selection)
        self.assertIn("PlatePrefix", self.selection)
        self.assertGreaterEqual(self.selection.count("LoadCosmeticsForSelectedVehicle();"), 2)
        apply_selection = self.selection.split("private void ApplySelection()", 1)[1].split("private void ApplySpoilerStyle()", 1)[0]
        self.assertIn("ApplySpoilerStyle();", apply_selection)
        self.assertIn("ApplyPlateText();", apply_selection)
        self.assertIn("SetPlateText(string value)", self.selection)
        self.assertIn("SelectSpoilerStyle(int index)", self.selection)
        self.assertIn("PlayerPrefs.SetString(PlatePrefix + SelectedVehicle.id, selectedPlateText)", self.selection)
        self.assertIn("PlayerPrefs.SetInt(SpoilerPrefix + SelectedVehicle.id, selectedSpoilerStyle)", self.selection)
        self.assertIn("SetSpoilerStyle(int style)", visual)
        self.assertIn("CreatePlateText", visual)
        self.assertIn("SanitizePlate", visual)
        self.assertIn("InputField", hud)
        self.assertIn("NextSpoilerStyle()", hud)
        self.assertIn("CreateInputField", scene)
        self.assertIn("NEXT SPOILER", scene)
        self.assertIn("garageHud.BindPlateInput(plateInput)", scene)

    def test_window_tint_and_underglow_profiles_are_saved_and_rendered(self):
        catalog = (ROOT / "Assets/Scripts/Garage/GarageCatalog.cs").read_text(encoding="utf-8")
        visual = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        hud = (ROOT / "Assets/Scripts/Garage/GarageHUD.cs").read_text(encoding="utf-8")
        scene = (ROOT / "Assets/Editor/PrototypeSceneBuilder.cs").read_text(encoding="utf-8")
        self.assertIn("TintPrefix", self.selection)
        self.assertIn("GlowPrefix", self.selection)
        self.assertIn("SelectWindowTint(int index)", self.selection)
        self.assertIn("SelectUnderglow(int index)", self.selection)
        self.assertIn("WindowTints", catalog)
        self.assertIn("UnderglowColors", catalog)
        self.assertIn("glassParts", visual)
        self.assertIn("SetWindowTint(Color tint)", visual)
        self.assertIn("SetUnderglow(Color glow)", visual)
        self.assertIn("EmissionColorId", visual)
        self.assertIn("NextWindowTint()", hud)
        self.assertIn("NextUnderglow()", hud)
        self.assertIn("NEXT WINDOW TINT", scene)
        self.assertIn("NEXT UNDERGLOW", scene)

    def test_exhaust_and_body_kit_profiles_are_saved_and_applied_per_vehicle(self):
        visual = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        hud = (ROOT / "Assets/Scripts/Garage/GarageHUD.cs").read_text(encoding="utf-8")
        scene = (ROOT / "Assets/Editor/PrototypeSceneBuilder.cs").read_text(encoding="utf-8")
        self.assertIn("ExhaustPrefix", self.selection)
        self.assertIn("BodyKitPrefix", self.selection)
        self.assertIn("SelectExhaustStyle(int index)", self.selection)
        self.assertIn("SelectBodyKitStyle(int index)", self.selection)
        self.assertIn("selectedExhaustStyle = Mathf.Clamp(PlayerPrefs.GetInt(ExhaustPrefix + id, 0), 0, 4)", self.selection)
        self.assertIn("selectedBodyKitStyle = Mathf.Clamp(PlayerPrefs.GetInt(BodyKitPrefix + id, 0), 0, 4)", self.selection)
        self.assertIn("SetExhaustStyle(int style)", visual)
        self.assertIn("SetBodyKitStyle(int style)", visual)
        self.assertIn("bodyKitPaintParts", visual)
        self.assertIn("SetRendererColor(bodyKitPaintParts[i], paint)", visual)
        self.assertIn("NextExhaust()", hud)
        self.assertIn("NextBodyKit()", hud)
        self.assertIn("NEXT EXHAUST", scene)
        self.assertIn("NEXT BODY KIT", scene)
        self.assertIn("ApplyExhaustStyle();", self.selection)
        self.assertIn("ApplyBodyKitStyle();", self.selection)

    def test_neon_underglow_has_pulsing_emission_without_light_objects(self):
        visual = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        self.assertIn("neonPulsePhase", visual)
        self.assertIn("Mathf.Sin(neonPulsePhase)", visual)
        self.assertIn("SetUnderglow(Color glow)", visual)
        self.assertIn("underglowRenderers", visual)
        self.assertNotIn('AddComponent<Light>()', visual)

    def test_interior_dashboard_seats_steering_and_gear_are_generated(self):
        visual = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        self.assertIn("CreateInteriorDetails", visual)
        for token in ("Full Dashboard", "Front Seat Cushion", "Front Seat Backrest", "Front Headrest",
                      "Steering Wheel Rim", "Gear Lever", "Gear Knob", "HD Infotainment LED Screen", "Cabin Ambient Light Strip"):
            self.assertIn(token, visual)
        self.assertIn("SetInteriorStyle(int style)", visual)
        self.assertIn("SetCabinLighting(Color color)", visual)

    def test_interior_profiles_persist_per_vehicle_and_restore_on_selection(self):
        self.assertIn("InteriorPrefix", self.selection)
        self.assertIn("CabinLightPrefix", self.selection)
        self.assertIn("SelectInteriorStyle(int index)", self.selection)
        self.assertIn("SelectCabinLightStyle(int index)", self.selection)
        self.assertIn("ApplyInteriorStyle();", self.selection)
        self.assertIn("ApplyCabinLighting();", self.selection)
        apply_selection = self.selection[self.selection.index("private void ApplySelection()"):]
        self.assertIn("ApplyExhaustStyle();", apply_selection)
        self.assertIn("ApplyBodyKitStyle();", apply_selection)
        self.assertIn("ApplyInteriorStyle();", apply_selection)
        self.assertIn("ApplyCabinLighting();", apply_selection)

    def test_garage_controls_are_inside_mobile_scroll_view(self):
        scene = (ROOT / "Assets/Editor/PrototypeSceneBuilder.cs").read_text(encoding="utf-8")
        self.assertIn('typeof(ScrollRect)', scene)
        self.assertIn('typeof(Mask)', scene)
        self.assertIn('scroll.viewport = viewportRect', scene)
        self.assertIn('scroll.content = contentRect', scene)
        self.assertIn('scroll.vertical = true', scene)
        self.assertIn('garagePaintText.transform.SetParent(garageContent.transform, false)', scene)
        self.assertIn('suspensionUpgradeButton.transform.SetParent(garageContent.transform, false)', scene)

    def test_purchase_methods_reject_invalid_or_duplicate_transactions(self):
        self.assertIn("PlayerPrefs.GetInt(ownershipKey, 0) > 0", self.progression)
        self.assertIn("newLevel != Mathf.Max(0, PlayerPrefs.GetInt(upgradeKey, 0)) + 1 || newLevel > 5", self.progression)
        self.assertIn("amount < 0", self.progression)
        self.assertIn("Mathf.Max(0, PlayerPrefs.GetInt(upgradeKey, 0))", self.progression)

    def test_vehicle_sale_refunds_cash_and_removes_ownership_in_one_save(self):
        method = self.progression.split("public bool TrySellOwnedVehicle", 1)[1].split("public bool TryPurchaseUpgrade", 1)[0]
        self.assertIn("PlayerPrefs.SetInt(ownershipKey, 0)", method)
        self.assertIn("AddNonNegative(Cash, resaleAmount)", method)
        self.assertIn("Save();", method)

    def test_garage_sale_keeps_last_car_and_free_starter_safe(self):
        self.assertIn("OwnedVehicleCount <= 1", self.selection)
        self.assertIn("SelectedVehicleResaleValue", self.selection)
        self.assertIn("data.unlockCost <= 0", self.selection)
        self.assertIn("TrySellOwnedVehicle(resale, OwnedPrefix + data.id)", self.selection)

    def test_garage_sale_switches_to_another_owned_car_before_finishing(self):
        method = self.selection.split("public bool SellSelectedVehicle()", 1)[1].split("public bool BuySelectedVehicle()", 1)[0]
        self.assertIn("selectedVehicleIndex = replacement", method)
        self.assertIn("ApplySelection();", method)

    def test_sell_button_is_connected_and_reflects_sale_eligibility(self):
        scene = (ROOT / "Assets/Editor/PrototypeSceneBuilder.cs").read_text(encoding="utf-8")
        hud = (ROOT / "Assets/Scripts/Garage/GarageHUD.cs").read_text(encoding="utf-8")
        self.assertIn("garageHud.BindSellButton(sellCarButton.GetComponent<Button>())", scene)
        self.assertIn("sellButton.interactable = resale > 0 && garage.OwnedVehicleCount > 1", hud)


if __name__ == "__main__":
    unittest.main()
