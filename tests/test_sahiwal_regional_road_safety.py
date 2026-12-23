import pathlib
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
BUILDER = ROOT / "Assets/Editor/PakistanRegionalRouteBuilder.cs"


class RegionalRoadSafetyTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = BUILDER.read_text(encoding="utf-8")

    def test_safety_infrastructure_is_part_of_each_route_corridor(self):
        self.assertIn("BuildRoadSafetyInfrastructure(axis, side, start, end, width, label)", self.source)

    def test_guardrails_and_supports_are_generated_on_both_edges(self):
        self.assertIn('route + " Metal Guardrail "', self.source)
        self.assertIn('route + " Guardrail Support "', self.source)
        self.assertIn("for (int edge = -1; edge <= 1; edge += 2)", self.source)

    def test_reflective_delineator_posts_are_generated(self):
        self.assertIn('route + " Reflective Delineator Post "', self.source)
        self.assertIn('route + " Red White Reflector "', self.source)

    def test_emergency_layby_is_marked_and_has_collision_surface(self):
        self.assertIn('route + " Emergency Layby Asphalt"', self.source)
        self.assertIn('route + " Emergency Layby Sign"', self.source)
        self.assertIn('"EMERGENCY\\nSTOPPING BAY"', self.source)

    def test_safety_props_use_low_cost_cube_geometry(self):
        self.assertIn("private static void BuildRoadSafetyInfrastructure", self.source)
        self.assertIn("CreateCube(", self.source)


if __name__ == "__main__":
    unittest.main()
