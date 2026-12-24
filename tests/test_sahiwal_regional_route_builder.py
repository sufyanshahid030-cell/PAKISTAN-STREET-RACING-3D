import pathlib
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
BUILDER = ROOT / "Assets/Editor/PakistanRegionalRouteBuilder.cs"
CITY_BUILDER = ROOT / "Assets/Editor/PakistanCityWorldBuilder.cs"


class PakistanRegionalRouteBuilderTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = BUILDER.read_text(encoding="utf-8")
        cls.city_source = CITY_BUILDER.read_text(encoding="utf-8")

    def test_sahiwal_generates_two_regional_corridors(self):
        self.assertIn('BuildCorridor("Lahore / N-5 Regional Exit", "sahiwal", "lahore"', self.source)
        self.assertIn('BuildCorridor("Faisalabad / Samundri Regional Exit", "sahiwal", "faisalabad"', self.source)

    def test_corridors_use_route_catalog_order(self):
        self.assertIn("PakistanRouteCatalog.GetTravelPlan(origin, destination)", self.source)
        self.assertIn("route.stops[i]", self.source)
        self.assertIn("Mathf.Lerp(start, end, i / (float)(route.stops.Length - 1))", self.source)

    def test_scene_labels_do_not_claim_surveyed_gps_accuracy(self):
        self.assertIn("ROUTE GREYBOX - NOT SURVEYED", self.source)
        self.assertIn("Positions are illustrative only", self.source)
        self.assertNotIn("RouteGreyboxIdentity", self.source)

    def test_roadside_settlements_and_signs_are_created(self):
        self.assertIn("BuildRoadsideSettlement(stop, centre, side, axis, label, i)", self.source)
        self.assertIn("BuildDestinationSign(stop, centre - axis * 5f, side, axis, label, i)", self.source)
        self.assertIn("Settlement Label - ", self.source)

    def test_route_corridors_have_junctions_markings_lights_and_trees(self):
        self.assertIn("BuildCorridorInfrastructure(axis, side, start, end, width, label)", self.source)
        self.assertIn("Centre Lane Dash", self.source)
        self.assertIn("Streetlight Pole", self.source)
        self.assertIn("Roadside Tree Canopy", self.source)
        self.assertIn("BuildRoadJunction", self.source)

    def test_village_belts_have_entry_gateways(self):
        self.assertIn("BuildVillageEntryGateway(stop.name, centre, side, axis, route, index)", self.source)
        self.assertIn("Village Entry Sign", self.source)
        self.assertIn("Entry Gate Header", self.source)

    def test_route_stops_receive_dhaba_and_bus_stop_service_areas(self):
        self.assertIn("BuildRoadsideServiceStop(stop, centre, side, axis, label, i)", self.source)
        self.assertIn("DHABA Building", self.source)
        self.assertIn("Bus Stop Waiting Pad", self.source)
        self.assertIn("Bus Shelter Roof", self.source)
        self.assertIn("Outdoor Bench", self.source)

    def test_service_areas_include_functional_petrol_and_dhaba_interactions(self):
        self.assertIn("AddComponent<PetrolStation>()", self.source)
        self.assertIn("fuelZone.isTrigger = true", self.source)
        self.assertIn("Fuel Dispenser", self.source)
        self.assertIn("dhabaZone.AddComponent<RoadsideDhaba>()", self.source)
        self.assertIn("dhabaService.Configure", self.source)

    def test_village_gateways_follow_corridor_orientation(self):
        self.assertIn("BuildVillageEntryGateway(stop.name, centre, side, axis, route, index)", self.source)
        self.assertIn("Quaternion.LookRotation(-roadAxis, Vector3.up)", self.source)

    def test_road_signs_face_approaching_traffic(self):
        self.assertIn("Quaternion.LookRotation(-roadAxis, Vector3.up)", self.source)
        self.assertIn("label.transform.rotation = facing", self.source)

    def test_roadside_facilities_are_documented_as_visual_only(self):
        docs = (ROOT / "docs/SAHIWAL_REGIONAL_ROADS.md").read_text(encoding="utf-8")
        self.assertIn("not a surveyed GIS road network", docs)
        self.assertIn("visual placeholders", docs)
        self.assertIn("Unity compilation", docs)

    def test_sahiwal_route_builder_is_called_by_city_generation(self):
        self.assertIn("PakistanRegionalRouteBuilder.BuildSahiwal(city)", self.city_source)


if __name__ == "__main__":
    unittest.main()
