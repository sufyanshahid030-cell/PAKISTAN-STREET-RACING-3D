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
        self.assertIn("for (int i = 0; i < RoadOffsets.Length; i++)", builder)
        self.assertIn('BuildSidewalkRoute(root, "Vertical Road " + i + " East Sidewalk"', builder)
        self.assertIn('BuildSidewalkRoute(root, "Vertical Road " + i + " West Sidewalk"', builder)
        self.assertIn('BuildSidewalkRoute(root, "Horizontal Road " + i + " North Sidewalk"', builder)
        self.assertIn('BuildSidewalkRoute(root, "Horizontal Road " + i + " South Sidewalk"', builder)

    def test_city_gets_forty_walking_characters_and_shared_materials(self):
        builder = read("Assets/Editor/PakistanPedestrianBuilder.cs")
        self.assertIn('CreatePedestrian(parent, label + " Pedestrian A"', builder)
        self.assertIn('CreatePedestrian(parent, label + " Pedestrian B"', builder)
        self.assertIn("MaterialCache.TryGetValue(key, out cached)", builder)
        self.assertIn("private static readonly float[] RoadOffsets = { -0.23f, -0.115f, 0f, 0.115f, 0.23f }", builder)
        self.assertIn("MaterialCache[key] = material", builder)

    def test_pedestrian_walks_between_sidewalk_waypoints_and_animates_limbs(self):
        walker = read("Assets/Scripts/World/PedestrianWalker.cs")
        self.assertIn("Vector3.MoveTowards(transform.position, destination, walkSpeed * Time.deltaTime)", walker)
        self.assertIn("Quaternion.Slerp(transform.rotation, facing", walker)
        self.assertIn("Mathf.Sin(Time.time * 6.5f + animationPhase)", walker)
        self.assertIn("leftArm.localRotation", walker)
        self.assertIn("rightLeg.localRotation", walker)


    def test_pedestrians_have_single_simple_collider_for_ai_traffic_detection(self):
        builder = read("Assets/Editor/PakistanPedestrianBuilder.cs")
        driver = read("Assets/Scripts/AI/WaypointAIDriver.cs")
        self.assertIn("CapsuleCollider pedestrianCollider = person.AddComponent<CapsuleCollider>()", builder)
        self.assertIn("pedestrianCollider.radius = 0.28f", builder)
        self.assertIn("pedestrianCollider.height = 1.8f", builder)
        self.assertIn("QueryTriggerInteraction.Ignore", driver)
        self.assertIn("ScanForward(out signal, out obstacleDistance, out obstacleSteering, out pedestrianAhead)", driver)
        self.assertIn("hitCollider.GetComponentInParent<PedestrianWalker>() != null", driver)
        self.assertIn("if (pedestrianAhead)", driver)


    def test_city_pedestrian_and_crosswalk_builders_replace_previous_generated_roots(self):
        pedestrian = read("Assets/Editor/PakistanPedestrianBuilder.cs")
        crosswalk = read("Assets/Editor/PakistanCityCrosswalkBuilder.cs")
        self.assertIn('GameObject.Find(rootName)', pedestrian)
        self.assertIn("Object.DestroyImmediate(previous)", pedestrian)
        self.assertIn('GameObject.Find(rootName)', crosswalk)
        self.assertIn("Object.DestroyImmediate(previous)", crosswalk)



    def test_every_generated_junction_has_two_pedestrian_crossing_routes(self):
        builder = read("Assets/Editor/PakistanPedestrianBuilder.cs")
        world = read("Assets/Editor/PakistanCityWorldBuilder.cs")
        self.assertIn("BuildCrossingRoute(root", builder)
        self.assertIn("RoadOffsets.Length * RoadOffsets.Length * 2", builder)
        self.assertIn("Vertical Crossing", builder)
        self.assertIn("Horizontal Crossing", builder)
        self.assertIn('CreatePedestrian(parent, label + " Walker"', builder)
        self.assertIn("PakistanPedestrianBuilder.BuildCity(city)", world)

    def test_crossing_walkers_wait_for_matching_traffic_phase_to_turn_red(self):
        walker = read("Assets/Scripts/World/PedestrianWalker.cs")
        signal = read("Assets/Scripts/AI/TrafficSignalController.cs")
        builder = read("Assets/Editor/PakistanPedestrianBuilder.cs")
        world = read("Assets/Editor/PakistanCityWorldBuilder.cs")
        self.assertIn("SetCrossingSignal(TrafficSignalController signal)", walker)
        self.assertIn("crossingSignal.State != TrafficSignalState.Red", walker)
        self.assertIn("crossingSignalRequired && !crossingReservationActive", walker)
        self.assertIn("crossingSignalRequired = true", walker)
        self.assertIn("TrafficSignalController.HasEmergencyPriorityInGroup(crossingSignal.JunctionGroupId)", walker)
        self.assertIn("HasEmergencyPriorityInGroup(string groupId)", signal)
        self.assertIn("FindApproach(group, approach)", builder)
        self.assertIn("public static TrafficSignalController FindApproach", signal)
        self.assertIn("signal.SetApproachId(direction)", read("Assets/Editor/PakistanCityTrafficSignalBuilder.cs"))
        self.assertLess(world.index("PakistanCityTrafficSignalBuilder.BuildCity(city)"),
                        world.index("PakistanPedestrianBuilder.BuildCity(city)"))

    def test_generated_signal_approach_tags_distinguish_each_junction_axis(self):
        signal = read("Assets/Editor/PakistanCityTrafficSignalBuilder.cs")
        builder = read("Assets/Editor/PakistanPedestrianBuilder.cs")
        self.assertIn('BuildApproach(root.transform, city, group, "Northbound"', signal)
        self.assertIn('BuildApproach(root.transform, city, group, "Eastbound"', signal)
        self.assertIn('label.Contains("Vertical Crossing") ? "Northbound" : "Eastbound"', builder)
        self.assertIn("cityId + \"-junction-\"", builder)

    def test_crossing_walkers_use_two_endpoints_across_both_road_axes(self):
        builder = read("Assets/Editor/PakistanPedestrianBuilder.cs")
        self.assertIn("junctionX - crossingReach", builder)
        self.assertIn("junctionX + crossingReach", builder)
        self.assertIn("junctionZ - crossingReach", builder)
        self.assertIn("junctionZ + crossingReach", builder)
        self.assertIn("Transform[] route = { a, b };", builder)
        self.assertIn("index % 2 == 0 ? 1 : -1", builder)
        self.assertIn("float startProgress = index % 2 == 0 ? 0.05f : 0.95f", builder)
        self.assertIn("route, startProgress", builder)


    def test_pedestrian_crossing_reservation_holds_all_vehicle_approaches_red_until_clear(self):
        signal = read("Assets/Scripts/AI/TrafficSignalController.cs")
        walker = read("Assets/Scripts/World/PedestrianWalker.cs")
        self.assertIn("TryAcquirePedestrianCrossing(PedestrianWalker owner)", signal)
        self.assertIn("HasPedestrianReservation(junctionGroupId)", signal)
        self.assertIn("crossingSignal.TryAcquirePedestrianCrossing(this)", walker)
        self.assertIn("crossingReservationActive = true", walker)
        self.assertIn("ReleaseCrossingReservation()", walker)

    def test_crossing_reservation_is_released_at_sidewalk_endpoint_and_on_disable(self):
        walker = read("Assets/Scripts/World/PedestrianWalker.cs")
        signal = read("Assets/Scripts/AI/TrafficSignalController.cs")
        self.assertIn("ReleasePedestrianCrossing(this)", walker)
        self.assertIn("ReleaseCrossingReservation();", walker)
        self.assertIn("private void OnDisable()", walker)
        self.assertIn("owners.Count == 0", signal)

    def test_pedestrian_reservation_blocks_emergency_priority_until_crossing_clears(self):
        signal = read("Assets/Scripts/AI/TrafficSignalController.cs")
        self.assertIn("HasPedestrianReservation(junctionGroupId)", signal)
        self.assertLess(signal.index("HasPedestrianReservation(junctionGroupId)"),
                        signal.index("prioritySignal != null &&"))

    def test_emergency_priority_request_is_rejected_while_pedestrian_reservation_exists(self):
        signal = read("Assets/Scripts/AI/TrafficSignalController.cs")
        self.assertIn("owner == null || HasPedestrianReservation(junctionGroupId)", signal)

    def test_reconfiguring_walker_releases_previous_crossing_reservation(self):
        walker = read("Assets/Scripts/World/PedestrianWalker.cs")
        configure = walker[walker.index("public void Configure("):walker.index("private void Update()")]
        self.assertIn("ReleaseCrossingReservation();", configure)

    def test_pedestrian_vehicle_and_ground_physics_queries_are_throttled(self):
        walker = read("Assets/Scripts/World/PedestrianWalker.cs")
        self.assertIn("vehicleScanInterval = SafeRange(vehicleScanInterval, 0.16f, 0.05f, 0.5f)", walker)
        self.assertIn("groundAlignInterval = SafeRange(groundAlignInterval, 0.28f, 0.05f, 1f)", walker)
        self.assertIn("vehicleScanTimer -= Time.deltaTime", walker)
        self.assertIn("vehicleApproachingCached = IsVehicleApproaching()", walker)
        self.assertIn("groundAlignTimer -= Time.deltaTime", walker)
        self.assertIn("if (groundAlignTimer <= 0f)", walker)

    def test_pedestrian_physics_scan_timers_are_staggered_on_configuration(self):
        walker = read("Assets/Scripts/World/PedestrianWalker.cs")
        configure = walker[walker.index("public void Configure("):walker.index("private void Update()")]
        self.assertIn("Random.Range(0f, vehicleScanInterval)", configure)
        self.assertIn("Random.Range(0f, groundAlignInterval)", configure)
        self.assertIn("vehicleApproachingCached = false", configure)

    def test_saturated_pedestrian_vehicle_overlap_buffer_fails_safe(self):
        walker = read("Assets/Scripts/World/PedestrianWalker.cs")
        approach = walker[walker.index("private bool IsVehicleApproaching"):walker.index("private void AlignToGround")]
        self.assertIn("if (count >= nearbyVehicles.Length) return true", approach)
        self.assertIn("Physics.OverlapSphereNonAlloc", approach)

if __name__ == "__main__":
    unittest.main()
