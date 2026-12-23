from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


class CityVisualDetailTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = (ROOT / "Assets/Editor/PakistanCityVisualDetailBuilder.cs").read_text(encoding="utf-8")
        cls.city_builder = (ROOT / "Assets/Editor/PakistanCityWorldBuilder.cs").read_text(encoding="utf-8")
        cls.makkah_builder = (ROOT / "Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs").read_text(encoding="utf-8")
        cls.workshop_service = (ROOT / "Assets/Scripts/World/MakkahAutoWorkshopService.cs").read_text(encoding="utf-8")
        cls.workshop_effects = (ROOT / "Assets/Scripts/World/MakkahAutoWorkshopEffects.cs").read_text(encoding="utf-8")
        cls.customer_queue = (ROOT / "Assets/Scripts/World/MakkahAutoCustomerQueue.cs").read_text(encoding="utf-8")
        cls.fitter_animation = (ROOT / "Assets/Scripts/World/MakkahAutoFitterAnimation.cs").read_text(encoding="utf-8")

    def test_facade_detail_uses_four_sides_and_shared_materials(self):
        self.assertIn("Rear Facade Window", self.source)
        self.assertIn("Side Facade Window", self.source)
        self.assertIn("PSR Shared Facade Glass", self.source)
        self.assertIn("MaterialCache", self.source)

    def test_asphalt_material_is_generated_and_applied_to_city_roads(self):
        self.assertIn("LoadOrCreateAsphaltMaterial", self.source)
        self.assertIn("PSR_Asphalt_Albedo.asset", self.source)
        self.assertIn("PSR_Asphalt_Surface.mat", self.source)
        self.assertIn("ApplyRoadSurfaceMaterials();", self.source)
        self.assertIn('road.name.StartsWith("Primary ")', self.source)

    def test_road_texture_tiling_is_per_renderer_not_shared_material_mutation(self):
        self.assertIn("MaterialPropertyBlock", self.source)
        self.assertIn('properties.SetVector("_BaseMap_ST"', self.source)
        self.assertIn('properties.SetVector("_MainTex_ST"', self.source)
        self.assertNotIn("sharedMaterial.mainTextureScale", self.source)

    def test_main_intersections_have_zebra_crossings_and_stop_lines(self):
        self.assertIn("BuildIntersectionMarkings(city, roadHalf)", self.source)
        self.assertIn("Zebra Crossing NS", self.source)
        self.assertIn("Zebra Crossing EW", self.source)
        self.assertIn("Arterial Stop Line NS", self.source)
        self.assertIn("Arterial Stop Line EW", self.source)

    def test_decorative_meshes_are_static_and_have_no_colliders(self):
        self.assertIn("PrepareDecorative(obj)", self.source)
        self.assertIn("Object.DestroyImmediate(collider)", self.source)
        self.assertIn("StaticEditorFlags.BatchingStatic", self.source)

    def test_lamp_visual_uses_emission_not_disabled_point_lights(self):
        self.assertIn("MakeEmissiveMaterial", self.source)
        self.assertIn("Warm Lamp Lens - emissive", self.source)
        self.assertNotIn("AddComponent<Light>()", self.source)


    def test_buildings_have_roof_parapets_hvac_and_balconies(self):
        self.assertIn("BuildRoofDetails(p, size, trim)", self.source)
        self.assertIn("Roof Parapet Front", self.source)
        self.assertIn("Roof Parapet Rear", self.source)
        self.assertIn("Rooftop HVAC Unit", self.source)
        self.assertIn("Rooftop HVAC Fan", self.source)
        self.assertIn("BuildFacadeBalcony", self.source)
        self.assertIn("Balcony Front Rail", self.source)


    def test_four_way_traffic_signals_have_timed_lamps_and_ai_stopline_colliders(self):
        self.assertIn("BuildTrafficSignals(city, roadHalf)", self.source)
        self.assertIn("BuildTrafficSignalApproach", self.source)
        self.assertIn("Traffic Signal Stop Line - ", self.source)
        self.assertIn("BoxCollider detection = stopLine.AddComponent<BoxCollider>()", self.source)
        self.assertIn("detection.isTrigger = false", self.source)
        self.assertIn("AddComponent<TrafficSignalController>()", self.source)
        self.assertIn("controller.Configure(12f, 3f, 12f", self.source)
        self.assertIn("Red Signal Lamp", self.source)
        self.assertIn("Yellow Signal Lamp", self.source)
        self.assertIn("Green Signal Lamp", self.source)
        self.assertIn("phaseOffset", self.source)


    def test_all_city_scenes_generate_district_wayfinding_signs(self):
        self.assertIn("BuildDistrictWayfindingSigns(city, roadHalf);", self.source)
        self.assertIn("city.districts[i % city.districts.Length]", self.source)
        self.assertIn("District Wayfinding Sign - ", self.source)
        self.assertIn("District Sign Text", self.source)
        self.assertIn("TextAnchor.MiddleCenter", self.source)
        self.assertIn("PSR Wayfinding Sign Board", self.source)


    def test_makkah_auto_is_part_of_sahiwal_city_generation(self):
        self.assertIn('if (city.id == "sahiwal") PakistanMakkahAutoDecorationBuilder.BuildSahiwal();', self.city_builder)

    def test_makkah_auto_has_railway_road_forecourt_and_customer_parking(self):
        self.assertIn("BuildExteriorPresentation(root.transform);", self.makkah_builder)
        self.assertIn("Railway Road shopfront forecourt asphalt", self.makkah_builder)
        self.assertIn("Customer entrance canopy", self.makkah_builder)
        self.assertIn("Customer parking bay divider", self.makkah_builder)
        self.assertIn("Customer parking wheel stop", self.makkah_builder)
        self.assertIn("MAKKAH AUTO roadside pylon sign", self.makkah_builder)
        self.assertIn("Showroom exterior light pole", self.makkah_builder)


    def test_railway_road_commercial_strip_builds_five_named_shopfronts(self):
        self.assertIn("BuildRailwayRoadCommercialStrip(root.transform);", self.makkah_builder)
        for name in ("RAILWAY ROAD TYRE HOUSE", "CAR AUDIO & LED CENTRE",
                     "AUTO SPARE PARTS", "CAR ACCESSORIES", "WASH & DETAILING"):
            self.assertIn(name, self.makkah_builder)
        self.assertIn("Shop fascia signboard", self.makkah_builder)
        self.assertIn("Shop roller shutter", self.makkah_builder)
        self.assertIn("Shop glass display left", self.makkah_builder)
        self.assertIn("Shop canopy", self.makkah_builder)
        self.assertIn("Railway Road continuous commercial footpath", self.makkah_builder)
        self.assertIn("Railway Road commercial kerb", self.makkah_builder)


    def test_railway_road_street_life_has_lamps_vendors_furniture_and_display_cars(self):
        self.assertIn("BuildRailwayRoadStreetLife(root.transform);", self.makkah_builder)
        self.assertIn("Railway Road street lamp", self.makkah_builder)
        self.assertIn("Warm LED lamp head", self.makkah_builder)
        self.assertIn("Railway Road public bench", self.makkah_builder)
        self.assertIn("Railway Road litter bin", self.makkah_builder)
        for vendor in ("Chai & Snacks Cart", "Cold Drinks Cart", "Fruit Cart"):
            self.assertIn(vendor, self.makkah_builder)
        self.assertIn("BuildParkedDisplayCar", self.makkah_builder)
        self.assertIn("Railway Road parked silver sedan", self.makkah_builder)
        self.assertIn("Railway Road parked blue hatchback", self.makkah_builder)
        self.assertIn("Railway Road parked white compact", self.makkah_builder)
        self.assertIn("static visual", self.makkah_builder)


    def test_makkah_auto_workshop_service_is_integrated_and_charges_wallet(self):
        self.assertIn("BuildWorkshopServiceDesk(root.transform);", self.makkah_builder)
        self.assertIn("Makkah Auto Workshop Service Interaction Zone", self.makkah_builder)
        self.assertIn("AddComponent<PakistanStreetRacing.MakkahAutoWorkshopService>()", self.makkah_builder)
        for label in ("Exterior wash", "Premium detailing", "Tyre inspection"):
            self.assertIn(label, self.workshop_service)
        self.assertIn("progression.TrySpendCash(ServicePrices[index])", self.workshop_service)
        self.assertIn("DateTime.UtcNow.AddSeconds(remaining).Ticks", self.workshop_service)
        self.assertIn("CompletedKey", self.workshop_service)
        self.assertIn("actorColliderIds", self.workshop_service)
        self.assertIn("tyre inspection is a check, not a tyre replacement", self.workshop_service)


    def test_workshop_services_drive_vehicle_wash_detail_and_tyre_effects(self):
        self.assertIn("MakkahAutoWorkshopEffects", self.workshop_service)
        self.assertIn("effects.Begin(selectedService, Mathf.Max(1f, remaining))", self.workshop_service)
        self.assertIn("BeginVehicleEffects()", self.workshop_service)
        self.assertIn("Exterior Wash Water Spray", self.workshop_effects)
        self.assertIn("Premium Detailing Shine", self.workshop_effects)
        self.assertIn("wheelSpin = activeService == 2", self.workshop_effects)
        self.assertIn("StopEmittingAndClear", self.workshop_effects)
        self.assertIn("GetComponentInParent<ArcadeVehicleController>()", self.workshop_service)

    def test_customer_fitting_activates_hamza_and_ahmar_fitter_animations(self):
        self.assertIn("MakkahAutoFitterAnimation[] fitters", self.customer_queue)
        self.assertIn("RefreshFitterActivity();", self.customer_queue)
        self.assertIn("customerState[i] == 2", self.customer_queue)
        self.assertIn("fitters[i].SetWorking(fittersWorking)", self.customer_queue)
        self.assertIn("Fitter Tool -", self.fitter_animation)
        self.assertIn("leftArm.localRotation", self.fitter_animation)
        self.assertIn("rightArm.localRotation", self.fitter_animation)


    def test_makkah_auto_customer_queue_can_take_repeat_orders(self):
        self.assertIn("NEXT CUSTOMER ORDER", self.customer_queue)
        self.assertIn("StartNextCustomerOrder(nearest)", self.customer_queue)
        self.assertIn("customerState[index] != 4", self.customer_queue)
        self.assertIn("(customerPackage[index] + 1) % PackageNames.Length", self.customer_queue)
        self.assertIn("Destroy(oldPackage.gameObject)", self.customer_queue)
        self.assertIn("customerQuote[index] = 7500 + customerPackage[index] * 2400 + index * 1300", self.customer_queue)


    def test_makkah_auto_customer_cars_drive_into_bays_and_exit_railway_road(self):
        self.assertIn("VehicleDriveSpeed = 4.2f", self.customer_queue)
        self.assertIn("customerState[nearest] = 5", self.customer_queue)
        self.assertIn("customerState[nearest] = 6", self.customer_queue)
        self.assertIn("UpdateCustomerVehicleRoute(i)", self.customer_queue)
        self.assertIn("DRIVING INTO WORKSHOP", self.customer_queue)
        self.assertIn("EXITING TO RAILWAY ROAD", self.customer_queue)
        self.assertIn("new Vector3(6f, 0.52f, 23.4f)", self.customer_queue)
        self.assertIn("new Vector3(CustomerSpawnX[index], 0.52f, -15.4f)", self.customer_queue)
        self.assertIn("customerState[index] = 2", self.customer_queue)
        self.assertIn("customerState[index] = 4", self.customer_queue)
        self.assertIn("PSR_MakkahAuto_CustomerRevenue", self.customer_queue)
        self.assertIn("customerState[index] == 6", self.customer_queue)


    def test_makkah_auto_customer_cars_have_signal_lamps_and_fitters_move_to_bay(self):
        for lamp in ["Front Left Headlamp", "Front Right Headlamp", "Rear Left Tail Lamp",
                     "Rear Right Tail Lamp", "Left Front Indicator", "Right Front Indicator",
                     "Left Rear Indicator", "Right Rear Indicator", "Left Reverse Lamp", "Right Reverse Lamp"]:
            self.assertIn('"' + lamp + '"', self.customer_queue)
        self.assertIn("UpdateCustomerCarLights(car, delta, index)", self.customer_queue)
        self.assertIn("bool reversing = moving && Vector3.Dot(car.forward, delta.normalized)", self.customer_queue)
        self.assertIn("bool hazard = customerState[index] == 2", self.customer_queue)
        self.assertIn("UpdateFitterPositions()", self.customer_queue)
        self.assertIn("float firstX = FittingBayX[firstBay]", self.customer_queue)
        self.assertIn("firstFitter", self.customer_queue)
        self.assertIn("fitters[firstFitter].transform.localPosition", self.customer_queue)
        self.assertIn("fitters[secondFitter].transform.localPosition", self.customer_queue)
        self.assertIn("RestoreFitterPositions()", self.customer_queue)


    def test_makkah_auto_fitters_animate_body_and_hand_tools(self):
        self.assertIn('part.name == "Body"', self.fitter_animation)
        self.assertIn("upperBody.localRotation", self.fitter_animation)
        self.assertIn("toolRest[i]", self.fitter_animation)
        self.assertIn("toolTwist", self.fitter_animation)
        self.assertIn("toolRest[i] = handTools[i].transform.localRotation", self.fitter_animation)
        self.assertIn("upperBody.localRotation = bodyRest", self.fitter_animation)

    def test_all_city_scenes_run_the_visual_detail_pass(self):
        self.assertIn("PakistanCityVisualDetailBuilder.BuildCity(city);", self.city_builder)


if __name__ == "__main__":
    unittest.main()
