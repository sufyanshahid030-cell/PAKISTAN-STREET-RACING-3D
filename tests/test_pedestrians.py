from pathlib import Path
import unittest


ROOT = Path(__file__).resolve().parents[1]


def read(path):
    return (ROOT / path).read_text(encoding="utf-8")


class PedestrianGenerationTests(unittest.TestCase):
    def test_pedestrian_builder_is_wired_into_every_generated_city(self):
        world = read("Assets/Editor/PakistanCityWorldBuilder.cs")
        builder = read("Assets/Editor/PakistanPedestrianBuilder.cs")
        self.assertIn("PakistanPedestrianBuilder.BuildCity(city)", world)
        self.assertIn("BuildSidewalkRoute(root, \"North Sidewalk\"", builder)
        self.assertIn("BuildSidewalkRoute(root, \"South Sidewalk\"", builder)
        self.assertIn("BuildSidewalkRoute(root, \"East Sidewalk\"", builder)
        self.assertIn("BuildSidewalkRoute(root, \"West Sidewalk\"", builder)

    def test_city_gets_eight_walking_characters_and_shared_materials(self):
        builder = read("Assets/Editor/PakistanPedestrianBuilder.cs")
        self.assertIn('CreatePedestrian(parent, label + " Pedestrian A"', builder)
        self.assertIn('CreatePedestrian(parent, label + " Pedestrian B"', builder)
        self.assertIn("MaterialCache.TryGetValue(key, out cached)", builder)
        self.assertIn("MaterialCache[key] = material", builder)

    def test_pedestrian_walks_between_sidewalk_waypoints_and_animates_limbs(self):
        walker = read("Assets/Scripts/World/PedestrianWalker.cs")
        self.assertIn("Vector3.MoveTowards(transform.position, destination, walkSpeed * Time.deltaTime)", walker)
        self.assertIn("Quaternion.Slerp(transform.rotation, facing", walker)
        self.assertIn("Mathf.Sin(Time.time * 6.5f + animationPhase)", walker)
        self.assertIn("leftArm.localRotation", walker)
        self.assertIn("rightLeg.localRotation", walker)


if __name__ == "__main__":
    unittest.main()
