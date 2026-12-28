import pathlib
import re
import unittest


ROOT = pathlib.Path(__file__).resolve().parents[1]
ROUTES = ROOT / "Assets/Scripts/World/PakistanRouteCatalog.cs"


class PakistanRouteConnectivityTests(unittest.TestCase):
    def test_all_sixteen_city_hubs_are_connected(self):
        source = ROUTES.read_text(encoding="utf-8")
        pattern = re.compile(
            r'new PakistanTravelRoute\("([^"]+)",\s*"([^"]+)",\s*"([^"]+)"'
        )
        edges = pattern.findall(source)
        self.assertGreaterEqual(len(edges), 9, "Expected a connected set of inter-city route legs")

        hubs = {
            "lahore", "islamabad", "karachi", "faisalabad", "sahiwal",
            "samundri", "murree", "multan", "peshawar", "rawalpindi", "gujranwala",
            "hyderabad", "quetta", "bahawalpur", "sialkot", "abbottabad",
        }
        graph = {hub: set() for hub in hubs}
        for route_id, origin, destination in edges:
            self.assertIn(origin, hubs, f"{route_id} has unknown origin {origin}")
            self.assertIn(destination, hubs, f"{route_id} has unknown destination {destination}")
            graph[origin].add(destination)
            graph[destination].add(origin)

        visited = set()
        pending = ["sahiwal"]
        while pending:
            current = pending.pop()
            if current in visited:
                continue
            visited.add(current)
            pending.extend(graph[current] - visited)

        self.assertEqual(visited, hubs, "Every city hub must be reachable from Sahiwal")
        self.assertIn("sahiwal-samundri", {edge[0] for edge in edges})
        self.assertIn("samundri-faisalabad", {edge[0] for edge in edges})


if __name__ == "__main__":
    unittest.main()
