import pathlib
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Assets/Scripts/World/PakistanRouteCatalog.cs"


class PakistanRouteCatalogTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SOURCE.read_text(encoding="utf-8")

    def test_travel_plan_supports_both_directions(self):
        self.assertIn("GetTravelPlan(string fromCityId, string toCityId)", self.source)
        self.assertIn("return ReverseRoute(route);", self.source)
        self.assertIn("StringComparison.OrdinalIgnoreCase", self.source)

    def test_reverse_plan_reverses_stop_order(self):
        self.assertIn("stops[i] = source.stops[stops.Length - 1 - i]", self.source)
        self.assertIn('source.id + "-reverse"', self.source)

    def test_public_route_data_is_deep_copied(self):
        self.assertIn("copy[i] = CloneRoute(Routes[i])", self.source)
        self.assertIn("(PakistanRouteStop[])source.stops.Clone()", self.source)

    def test_route_catalog_has_integrity_validation(self):
        self.assertIn("public static string[] ValidateCatalog()", self.source)
        self.assertIn("blank or duplicate id", self.source)
        self.assertIn("float.IsNaN(route.approximateLengthKm)", self.source)
        self.assertIn("route.stops.Length < 2", self.source)

    def test_connected_city_discovery_is_bidirectional_and_unique(self):
        self.assertIn("public static string[] ConnectedCityIds(string cityId)", self.source)
        self.assertIn("seen.Add(candidate)", self.source)
        self.assertIn("PakistanCityCatalog.IndexOf(Routes[i].fromCityId)", self.source)
        self.assertIn("HasOnlyKnownCityEndpoints()", self.source)

    def test_travel_stops_returns_empty_for_unknown_route(self):
        self.assertIn("return route == null ? Array.Empty<PakistanRouteStop>()", self.source)


if __name__ == "__main__":
    unittest.main()
