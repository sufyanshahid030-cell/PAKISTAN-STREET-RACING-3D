from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]

def read(path):
    return (ROOT / path).read_text(encoding="utf-8")

def test_fuel_tank_consumes_fuel_and_cuts_engine_when_empty():
    fuel = read("Assets/Scripts/Vehicle/FuelTankController.cs")
    vehicle = read("Assets/Scripts/Vehicle/ArcadeVehicleController.cs")
    assert "litresPer100Km" in fuel
    assert "idleLitresPerMinute" in fuel
    assert "vehicle.SetFuelCutoff(!HasFuel)" in fuel
    assert "SetFuelCutoff(bool enabled)" in vehicle
    assert "if (fuelCutoff || (engine != null && !engine.CanDrive)) throttleInput = 0f;" in vehicle

def test_petrol_station_requires_stopped_vehicle_and_charges_player():
    station = read("Assets/Scripts/World/PetrolStation.cs")
    assert "maximumRefuelSpeedKph" in station
    assert "nearbyVehicle.SpeedKph <= maximumRefuelSpeedKph" in station
    assert "QuoteToFill()" in station
    assert "progression.TrySpendCash(totalCost)" in station
    assert "nearbyTank.AddFuel(litres)" in station

def test_shops_have_stock_price_and_persistent_inventory():
    shop = read("Assets/Scripts/World/RoadsideShop.cs")
    assert "RoadsideShopCategory" in shop
    assert "public int price" in shop
    assert "public int stock" in shop
    assert "PlayerPrefs.SetInt" in shop
    assert "progression.TrySpendCash(product.price)" in shop

def test_police_checkpoint_checks_all_documents_and_holds_vehicle():
    docs = read("Assets/Scripts/World/VehicleDocumentProfile.cs")
    police = read("Assets/Scripts/World/TrafficPoliceCheckpoint.cs")
    for token in ("HasDrivingLicence", "HasRegistration", "HasInsurance", "HasVehicleFitness", "AllClear"):
        assert token in docs
    assert "vehicle.SetTrafficStop(true)" in police
    assert "documents.AllClear" in police
    assert "missingDocumentFine" in police
    assert "SetDocuments" in docs

def test_all_city_contract_includes_roadside_services():
    contract = read("Assets/Scripts/World/PakistanCityExperienceContract.cs")
    for token in ("Local Shops and Roadside Businesses", "Petrol Stations and Fuel Refilling", "Traffic Police Document Checkpoints"):
        assert token in contract

def test_mobile_hud_and_city_generator_wire_roadside_services():
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    city_builder = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    roadside_builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    prototype = read("Assets/Editor/PrototypeSceneBuilder.cs")
    assert "TryRefuelToFull(progression)" in hud
    assert "nearbyShop.TryBuy(i, progression, inventory)" in hud
    assert "nearbyCheckpoint.Status" in hud
    assert "PakistanRoadsideServiceBuilder.BuildCity(city);" in city_builder
    assert "BuildShops(city)" in roadside_builder
    assert "BuildPetrolStations(city)" in roadside_builder
    assert "BuildPoliceCheckpoint(city)" in roadside_builder
    assert "AddComponent<RoadsideInteractionHUD>()" in prototype


def test_city_services_are_generated_once_and_placed_off_the_main_junction():
    city_builder = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    service_builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    assert city_builder.count("PakistanRoadsideServiceBuilder.BuildCity(city);") == 1
    assert "city.worldSize * 0.36f" in service_builder
    assert "city.worldSize * 0.24f" in service_builder
    assert "roadEdge + 18f" in service_builder
    assert "Petrol Station Forecourt" in service_builder
    assert "city.roadWidth * 1.45f" in service_builder


def test_petrol_station_supports_partial_and_full_refuelling():
    station = read("Assets/Scripts/World/PetrolStation.cs")
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "GetRefuelLitres(float requestedLitres)" in station
    assert "public int Quote(float requestedLitres)" in station
    assert "TryRefuel(float requestedLitres, PlayerProgression progression)" in station
    assert "Mathf.Min(Mathf.Max(0f, requestedLitres), nearbyTank.GetRefillLitres())" in station
    assert "TryRefuel(10f, progression)" in hud
    assert "TryRefuelToFull(progression)" in hud


def test_unlimited_money_survives_spending_and_profile_saves():
    progression = read("Assets/Scripts/Progression/PlayerProgression.cs")
    assert "public const bool UnlimitedMoneyEnabled = true;" in progression
    assert "Cash = UnlimitedMoneyEnabled ? UnlimitedCashDisplay" in progression
    assert "if (!UnlimitedMoneyEnabled) Cash -= amount;" in progression
    assert "PlayerPrefs.SetInt(CashKey, UnlimitedMoneyEnabled ? UnlimitedCashDisplay : Cash);" in progression


def test_toll_plaza_is_generated_for_every_city_and_requires_stop():
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    toll = read("Assets/Scripts/World/TollPlaza.cs")
    assert "BuildTollPlaza(city);" in builder
    assert "Toll Booth Lane" in builder
    assert "Toll Canopy Lane" in builder
    assert "vehicle.SpeedKph > stopSpeedKph" in toll
    assert "progression.TrySpendCash(tollFee)" in toll
    assert "Toll paid Rs " in toll

def test_city_shopfronts_have_windows_shutters_awning_and_safe_trigger():
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    for token in ("BuildShopFront(shop.transform", "Shop Sign Fascia", "Shop Display Window",
                  "Shop Roller Shutter", "Shop Awning", "Shop Entrance Door",
                  "PSR Shop Display Glass", "PSR Shop Shutter Metal",
                  "GameObjectUtility.SetStaticEditorFlags",
                  "Collider visualCollider = shop.GetComponent<Collider>()",
                  "visualCollider != null) Object.DestroyImmediate(visualCollider)",
                  "shopRange.isTrigger = true"):
        assert token in builder
    assert "private static void BuildShopFront" in builder

def test_fuel_pumps_have_display_nozzle_hose_and_shared_color_materials():
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    for token in ("BuildFuelDispenserDetails(pump.transform)",
                  "Fuel Display Glass", "Fuel Display Bezel",
                  "Fuel Grade Button Panel", "Fuel Nozzle Handle",
                  "Fuel Hose Vertical", "PSR Fuel Display Glass",
                  "PSR Fuel Hose Rubber", "ColorMaterials",
                  "ColorMaterials.TryGetValue", "renderer.sharedMaterial = material"):
        assert token in builder
    assert "Object.DestroyImmediate(collider)" in builder

def test_police_checkpoint_has_detailed_booth_barrier_cones_and_warning_beacons():
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    police = read("Assets/Scripts/World/TrafficPoliceCheckpoint.cs")
    for token in ("Police Booth Front Glass", "Police Booth Roof",
                  "Traffic Police Boom Barrier", "Police Checkpoint Traffic Cone",
                  "Police Checkpoint Warning Beacon", "PSR Police Booth Glass",
                  "PSR Police Warning Beacon", "_EMISSION",
                  "TRAFFIC POLICE - DOCUMENT CHECK"):
        assert token in builder
    assert "BuildPoliceCheckpoint(city);" in builder
    assert "vehicle.SetTrafficStop(true)" in police
    assert "documents.AllClear" in police
    assert "vehicle.SetTrafficStop(false)" in police


def test_speeding_through_checkpoint_triggers_police_pursuit_and_station_arrest():
    checkpoint = read("Assets/Scripts/World/TrafficPoliceCheckpoint.cs")
    pursuit = read("Assets/Scripts/World/PolicePursuitController.cs")
    station = read("Assets/Scripts/World/PoliceStationFacility.cs")
    assert "evasionSpeedKph" in checkpoint
    assert "found.SpeedKph >= evasionSpeedKph" in checkpoint
    assert "pursuit.StartPursuit(found)" in checkpoint
    assert "POLICE PURSUIT" in pursuit
    assert "target.SetTrafficStop(true)" in pursuit
    assert "ArrestAtStation()" in pursuit
    assert "evasionFine" in pursuit
    assert "progression.TrySpendCash(evasionFine)" in pursuit
    assert "CompleteStationArrival(destination)" in pursuit
    assert "body.position = arrival" in pursuit
    assert "ReleaseAtStation()" in pursuit
    assert "ReleasePlayer()" in station
    assert "ResetAfterRelease()" in station
    assert "public void ResetAfterRelease()" in checkpoint


def test_every_city_generates_three_police_station_types_and_two_hospitals():
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    assert "BuildPoliceStations(city)" in builder
    assert "PoliceStationType.PunjabPolice" in builder
    assert "PoliceStationType.TrafficPolice" in builder
    assert "PoliceStationType.Commando" in builder
    assert "BuildHospitals(city)" in builder
    assert "station.transform.localScale = Vector3.one" in builder
    assert "hospital.transform.localScale = Vector3.one" in builder
    assert "BuildPoliceStationInterior(station.transform, stationColor, labels[i])" in builder
    assert "Police Station Left Exterior Wall" in builder
    assert "BuildHospitalShell(hospital.transform, shellColor)" in builder
    assert "Hospital Rear Exterior Wall" in builder
    assert "HospitalType.Government" in builder
    assert "HospitalType.Private" in builder
    assert "PakistanRoadsideServiceBuilder.BuildCity(city);" in read("Assets/Editor/PakistanCityWorldBuilder.cs")


def test_hospital_checkup_treatment_surgery_and_crash_injury_system():
    medical = read("Assets/Scripts/World/PlayerMedicalProfile.cs")
    hospital = read("Assets/Scripts/World/HospitalFacility.cs")
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    prototype = read("Assets/Editor/PrototypeSceneBuilder.cs")
    assert "OnCollisionEnter(Collision collision)" in medical
    assert "RegisterCrashInjury" in medical
    assert "PerformSurgery()" in medical
    assert "public bool Checkup()" in hospital
    assert "public bool Treat()" in hospital
    assert "public bool Surgery()" in hospital
    assert "DOCTOR CHECKUP" in hud
    assert "EMERGENCY TREATMENT" in hud
    assert "SURGERY / OPERATION" in hud
    assert "DISCHARGE FROM HOSPITAL" in hud
    assert "AddComponent<PlayerMedicalProfile>()" in prototype


def test_city_gameplay_contract_includes_police_and_hospital_features():
    contract = read("Assets/Scripts/World/PakistanCityExperienceContract.cs")
    for feature in ("Police Evasion Pursuit and Arrest",
                    "Punjab Police, Traffic Police and Commando Stations",
                    "Government and Private Hospitals",
                    "Hospital Checkup, Emergency Treatment and Surgery"):
        assert feature in contract


def test_ambulance_dispatch_pickup_transport_and_hospital_triage():
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    hospital = read("Assets/Scripts/World/HospitalFacility.cs")
    prototype = read("Assets/Editor/PrototypeSceneBuilder.cs")
    for token in ("RequestAmbulance()", "SpawnAmbulance()", "CreateSirenClip()",
                  "ReadyForPickup", "LOAD PATIENT - GO TO HOSPITAL",
                  "MoveAlongRoadPath()", "BuildRoadPath(ambulance.position, GetHospitalAccessPoint(destination))",
                  "CompleteHospitalTransfer()", "SetTrafficStop(true)"):
        assert token in ambulance
    assert "ReceiveAmbulance(PlayerMedicalProfile arrivingPatient)" in hospital
    assert "patient.NeedsSurgery" in hospital
    assert "patient.PerformSurgery()" in hospital
    assert "patient.Treat()" in hospital
    assert "DischargePatient()" in hospital
    assert "patient.SetHospitalized(true)" in hospital
    assert "operationInProgress" in hospital
    assert "OperationDurationSeconds = 8f" in hospital
    assert "operationRemaining -= Time.deltaTime" in hospital
    assert "ConfigureOperatingTheatreLight" in hospital
    assert "operatingTheatreLight.enabled = operationInProgress" in hospital
    assert "AddComponent<AmbulanceResponseController>()" in prototype
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "AddComponent<PlayerMedicalProfile>()" in hud
    assert "AddComponent<AmbulanceResponseController>()" in hud
    assert "patient.IsHospitalized" in ambulance


def test_hospitals_generate_visible_emergency_ward_and_operating_theatre():
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    for token in ("BuildHospitalShell(hospital.transform, shellColor)",
                  "Hospital Front Left Wing", "Hospital Front Right Wing",
                  "Emergency Patient Bed", "Operating Theatre Table",
                  "Operating Theatre Lamp", "Hospital Reception Counter",
                  "Hospital Entrance Lintel"):
        assert token in builder
    assert builder.count("private static Material CreateSharedMaterial") == 1
    assert builder.count("private static void CreateDetailCube") == 1


def test_ambulance_and_hospital_systems_are_part_of_all_city_contract():
    contract = read("Assets/Scripts/World/PakistanCityExperienceContract.cs")
    assert "Ambulance Dispatch, Pickup and Hospital Transport" in contract
    assert "Hospital Emergency Triage and Treatment Rooms" in contract
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    assert "BuildHospitals(city);" in builder


def test_ambulance_arrival_moves_player_into_hospital_service_area():
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    assert "hospitalArrival = destination.transform.position + new Vector3(0f, -2.2f, -5f)" in ambulance
    assert "patientBody.position = hospitalArrival" in ambulance
    assert "destination.ReceiveAmbulance(patient)" in ambulance
    assert "patientBody.position = hospitalArrival" in ambulance


def test_hospital_surgical_light_and_ambulance_bay_are_generated_per_hospital():
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    assert "ConfigureOperatingTheatreLight(theatreLight)" in builder
    assert "Operating Theatre Surgical Light" in builder
    assert "Ambulance Emergency Bay Pad" in builder
    assert "Ambulance Bay Left Marking" in builder
    assert "Ambulance Bay Right Marking" in builder


def test_admission_prevents_ambulance_loop_and_requires_discharge():
    medical = read("Assets/Scripts/World/PlayerMedicalProfile.cs")
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    hospital = read("Assets/Scripts/World/HospitalFacility.cs")
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "HospitalizedKey" in medical
    assert "IsHospitalized" in medical
    assert "patient.IsHospitalized" in ambulance
    assert "public bool DischargePatient()" in hospital
    assert "patient.SetHospitalized(false)" in hospital
    assert "DISCHARGE FROM HOSPITAL" in hud


def test_police_pursuit_cruiser_has_siren_red_blue_lights_and_real_vehicle_parts():
    pursuit = read("Assets/Scripts/World/PolicePursuitController.cs")
    for token in ("CreatePoliceSirenClip()", "Punjab Police Siren",
                  "Police Red Beacon", "Police Blue Beacon",
                  "UpdateEmergencyLights()", "Police Cruiser Tyre",
                  "POLICE Roof Bar", "siren.Play()"):
        assert token in pursuit


def test_hospitals_generate_receptionist_doctor_nurse_surgeon_and_patient_monitor():
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    for token in ("BuildHospitalStaff(hospital);", "CreatePatientMonitor(hospital);",
                  '"Hospital Receptionist"', '"Emergency Doctor"', '"Emergency Nurse"',
                  '"Operating Surgeon"', '"Medical Face Mask"', '"Emergency Patient Monitor"',
                  '"Monitor ECG Trace"', "CreateHospitalStaffMember", "CreateStaffPart"):
        assert token in builder
    assert "Object.DestroyImmediate(collider)" in builder


def test_ambulance_uses_connected_road_graph_and_shortest_path():
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    assert "[System.Serializable]" in ambulance
    assert "struct AmbulanceRoadLink" in ambulance
    assert "Transform pointA" in ambulance and "Transform pointB" in ambulance
    assert "AmbulanceRoadLink[] roadLinks" in ambulance
    assert "GetOrAddRoadNode" in ambulance
    assert "AddRoadEdge(ai, bi, distance" in ambulance
    assert "AddRoadEdge(bi, ai, distance" in ambulance
    assert "float[] distances = new float[count]" in ambulance
    assert "int[] previous = new int[count]" in ambulance
    assert "bool[] visited = new bool[count]" in ambulance
    assert "if (distances[endIndex] == float.MaxValue) return false;" in ambulance
    assert "BuildRoadPath(GetHospitalAccessPoint(candidate), transform.position)" in ambulance
    assert "BuildRoadPath(ambulance.position, GetHospitalAccessPoint(destination))" in ambulance
    assert "startIndex == endIndex" in ambulance
    assert "45f * 45f" in ambulance
    assert "activeRoadPath.Add(end);" in ambulance
    assert "activeRoadPath.Add(start)" in ambulance
    assert "MoveAlongRoadPath();" in ambulance
    assert "roadLinks.Length > 4096" in ambulance
    assert "MoveAmbulanceTowards" not in ambulance



def test_ambulance_obeys_red_yellow_and_green_traffic_signals():
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    signal = read("Assets/Scripts/AI/TrafficSignalController.cs")
    assert "TrafficSignalController signal" in ambulance
    assert "TryFindSignalAhead(direction, out signal, out signalHit)" in ambulance
    assert "signal.RequiresStop" in ambulance
    assert "signalStopDistance" in ambulance
    assert "signalDetectionRadius" in ambulance
    assert "Physics.SphereCastNonAlloc" in ambulance
    assert "QueryTriggerInteraction.Ignore" in ambulance
    assert "GetComponentInParent<TrafficSignalController>()" in ambulance
    assert "waitingAtSignal = true" in ambulance
    assert "waitingAtSignal = false" in ambulance
    assert "TrafficSignalState.Green" in signal
    assert "TrafficSignalState.Yellow" in signal
    assert "TrafficSignalState.Red" in signal
    assert "public bool RequiresStop => State != TrafficSignalState.Green" in signal








def test_police_stations_generate_open_front_reception_booking_and_holding_cells():
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    for token in ("BuildPoliceStationInterior", "Police Station Left Exterior Wall",
                  "Police Station Right Exterior Wall", "Police Station Rear Wall",
                  "Police Reception Counter", "Police Booking Desk", "Police Booking Monitor",
                  "Police Holding Cell Back Wall", "Holding Cell Steel Bar",
                  "Police Holding Bench", "Police Station Interior Sign"):
        assert token in builder
    assert "CreateInteriorCube(station" in builder
    assert "Object.DestroyImmediate(stationMarker)" in builder
    assert "Object.DestroyImmediate(stationMarkerCollider)" in builder

def test_police_pursuit_uses_spatial_siren_traffic_awareness_and_cleanup():
    pursuit = read("Assets/Scripts/World/PolicePursuitController.cs")
    assert "siren.spatialBlend = 1f" in pursuit
    assert "siren.rolloffMode = AudioRolloffMode.Linear" in pursuit
    assert "siren.maxDistance = 120f" in pursuit
    assert "HasTrafficVehicleAhead(delta)" in pursuit
    assert "Physics.SphereCastNonAlloc" in pursuit
    assert "other != target" in pursuit
    assert "CleanupCruiser()" in pursuit
    assert "vehicle unavailable" in pursuit
    assert "AudioClip generated = siren.clip" in pursuit

def test_walkable_player_has_mobile_exit_and_safe_spawn_checks():
    controller = read("Assets/Scripts/World/PlayerVehicleExitController.cs")
    on_foot = read("Assets/Scripts/World/PlayerOnFootController.cs")
    assert 'GUI.Button(button, "EXIT VEHICLE")' in controller
    assert "Physics.CheckSphere" in controller
    assert "transform.right * 1.8f" in controller
    assert "Physics.Raycast(spawn + Vector3.up * 2f" in controller
    assert "vehicle.SpeedKph > 2f" in controller
    assert 'GUI.Button(new Rect(Screen.width - 180f' in on_foot
    assert "mobileMove" in on_foot
    assert "GUI.RepeatButton" in on_foot



def test_ambulance_and_police_beacon_meshes_alternate_with_light_components():
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    police = read("Assets/Scripts/World/PolicePursuitController.cs")
    for source in (ambulance, police):
        assert "private Renderer redBeaconRenderer" in source
        assert "private Renderer blueBeaconRenderer" in source
        assert "redBeaconRenderer.enabled = redOn" in source
        assert "blueBeaconRenderer.enabled = !redOn" in source
        assert 'if (label.Contains("Red")) redBeaconRenderer = renderer;' in source
        assert 'else if (label.Contains("Blue")) blueBeaconRenderer = renderer;' in source

def test_ambulance_mobile_ui_can_cancel_and_releases_player_vehicle():
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    assert 'GUILayout.Button("CANCEL AMBULANCE"' in ambulance
    assert 'ResetDispatch("Ambulance request cancelled - vehicle released")' in ambulance
    assert "if (vehicle != null) vehicle.SetTrafficStop(false);" in ambulance
    assert "StopSirenAndReleaseClip();" in ambulance
    assert "if (ambulance != null) Destroy(ambulance.gameObject);" in ambulance
    assert "patient.InjurySeverity" in ambulance

def test_ambulance_waits_for_traffic_vehicles_before_proceeding():
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    assert "TryFindTrafficVehicleAhead(direction, out blockingVehicle, out vehicleHit)" in ambulance
    assert "Physics.SphereCastNonAlloc" in ambulance
    assert "trafficDetectionRadius" in ambulance
    assert "trafficStopDistance" in ambulance
    assert "GetComponentInParent<ArcadeVehicleController>()" in ambulance
    assert "vehicleHit.distance - trafficStopDistance" in ambulance


def test_ambulance_visual_has_windows_doors_lights_and_rescue_identity():
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    for token in ("Front Windscreen", "Left Cabin Window", "Right Cabin Window",
                  "Rear Ambulance Doors", "Rear Medical Cross", "Front Grille",
                  "Left Headlamp", "Right Headlamp", "Roof Lightbar Base",
                  "CreateAmbulanceSideLabel", "EMERGENCY 1122"):
        assert token in ambulance

def test_city_scenes_generate_connected_ambulance_road_network_and_hospital_access():
    builder = read("Assets/Editor/PakistanAmbulanceRoadNetworkBuilder.cs")
    city_builder = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    network = read("Assets/Scripts/World/AmbulanceRoadNetwork.cs")
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    assert "PakistanAmbulanceRoadNetworkBuilder.BuildCity(city);" in city_builder
    assert "new Transform[5, 5]" in builder
    assert "MaximumNodeSpacing = 25f" in builder
    assert "AddRoadConnection" in builder
    assert "HospitalFacility[] hospitals" in builder
    assert "Ambulance Entrance Node" in builder
    assert "BuildAccessRoad" in builder
    assert "public sealed class AmbulanceRoadNetwork" in network
    assert "network.Configure(links.ToArray())" in builder
    assert "FindObjectsOfType<AmbulanceRoadNetwork>()" in ambulance
    assert "roadLinks = network.Links" in ambulance
    assert "network.ValidateGraph(out validation)" in ambulance


def test_ambulance_uses_hospital_emergency_entrance_for_both_legs():
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    assert "GetHospitalAccessPoint(candidate)" in ambulance
    assert "GetHospitalAccessPoint(destination)" in ambulance
    assert "hospital.transform.position - hospital.transform.forward * 12f" in ambulance

def test_ambulance_dispatch_drives_from_hospital_to_player_before_pickup():
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    request = ambulance[ambulance.index("public bool RequestAmbulance()"):
                        ambulance.index("private void SpawnAmbulance()")]
    assert "BuildRoadPath(GetHospitalAccessPoint(candidate), transform.position)" in request
    assert "SpawnAmbulance();" in request
    assert "state = ResponseState.Responding" in request
    assert "state = ResponseState.ReadyForPickup" in ambulance
    assert "Ambulance arrived - stop safely to board" in ambulance


def test_ambulance_selects_nearest_reachable_hospital_by_road_distance():
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    assert "MeasureActivePathDistance()" in ambulance
    assert "bestRoadDistance" in ambulance
    assert "bestRoute.AddRange(activeRoadPath)" in ambulance
    assert "No connected ambulance road route to a hospital" in ambulance


def test_ambulance_response_and_transport_have_timeout_and_full_cleanup():
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    assert "maximumLegSeconds" in ambulance
    assert "Ambulance response timed out" in ambulance
    assert "Hospital transport timed out" in ambulance
    assert "ResetDispatch(string reason)" in ambulance
    assert "StopSirenAndReleaseClip()" in ambulance
    assert "generatedClip != null) Destroy(generatedClip)" in ambulance
    assert "activeRoadPath.Clear()" in ambulance

def test_ambulance_siren_uses_world_space_distance_audio():
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    assert "source.spatialBlend = 1f" in ambulance
    assert "source.rolloffMode = AudioRolloffMode.Linear" in ambulance
    assert "source.minDistance = 8f" in ambulance
    assert "source.maxDistance = 110f" in ambulance
    assert "source.dopplerLevel = 0.15f" in ambulance

def test_ambulance_requests_and_releases_emergency_signal_priority():
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    signal = read("Assets/Scripts/AI/TrafficSignalController.cs")
    assert "private TrafficSignalController prioritySignal" in ambulance
    assert "signal.RequestEmergencyPriority(this)" in ambulance
    assert "prioritySignal.ReleaseEmergencyPriority(this)" in ambulance
    assert "if (prioritySignal != null && (!hasSignal || prioritySignal != signal))" in ambulance
    assert "private static TrafficSignalController prioritySignal" in signal
    assert "private static UnityEngine.Object priorityOwner" in signal
    assert "junctionGroupId" in signal
    assert "SetJunctionGroup" in signal
    assert "prioritySignal.junctionGroupId == junctionGroupId" in signal
    assert 'controller.SetJunctionGroup("city-central-arterial")' in read("Assets/Editor/PakistanCityVisualDetailBuilder.cs")
    assert "public bool RequestEmergencyPriority(UnityEngine.Object owner)" in signal
    assert "public void ReleaseEmergencyPriority(UnityEngine.Object owner)" in signal
    assert "prioritySignal == this ? TrafficSignalState.Green : TrafficSignalState.Red" in signal
    assert "RefreshRegisteredSignals();" in signal
    assert "if (prioritySignal == this)" in signal
    assert "private void OnDisable()" in signal
    assert "private void OnDestroy()" in ambulance


def test_police_pursuit_uses_connected_city_road_graph_and_refreshes_target_route():
    police = read("Assets/Scripts/World/PolicePursuitController.cs")
    assert "AmbulanceRoadNetwork[] networks = FindObjectsOfType<AmbulanceRoadNetwork>()" in police
    assert "TryBuildRoadPursuitPath();" in police
    assert "roadRouteRefreshSeconds" in police
    assert "pursuitRoadPath" in police
    assert "NearestRoadNode" in police
    assert "distance[current] + costs[current][e]" in police
    assert "pursuitPathIndex++" in police
    assert "pursuitRoadPath.Clear();" in police
    assert "if (roadLinks == null || roadLinks.Length == 0 || roadLinks.Length > 4096)" in police


def test_police_arrest_escorts_player_vehicle_to_station_over_road_graph():
    police = read("Assets/Scripts/World/PolicePursuitController.cs")
    assert "private bool escortingToStation;" in police
    assert "UpdateStationEscort();" in police
    assert "TryBuildRoadPath(destination.position);" in police
    assert "stationEscortSpeed" in police
    assert "body.MovePosition(escortedPosition);" in police
    assert "CompleteStationArrival(destination);" in police
    assert "Police escort reached station" in police


def test_police_station_withholds_release_until_evasion_fine_is_paid():
    pursuit = read("Assets/Scripts/World/PolicePursuitController.cs")
    station = read("Assets/Scripts/World/PoliceStationFacility.cs")
    assert "evasionFinePaid = progression != null && progression.TrySpendCash(evasionFine)" in pursuit
    assert "public bool ReleaseAtStation()" in pursuit
    assert "Station release denied - outstanding fine Rs " in pursuit
    assert "if (!pursuit.ReleaseAtStation())" in station
    assert "Status = pursuit.Status;" in station


def test_police_station_cannot_release_player_before_escort_arrives():
    pursuit = read("Assets/Scripts/World/PolicePursuitController.cs")
    station = read("Assets/Scripts/World/PoliceStationFacility.cs")
    assert "if (escortingToStation)" in pursuit
    assert "Station release unavailable - police escort has not arrived yet." in pursuit
    assert "arrestedPursuit.IsReadyForStationRelease" in station


def test_police_station_mobile_hud_shows_actual_release_refusal_reason():
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert 'nearbyPoliceStation.ReleasePlayer() ? "Released - drive safely" : nearbyPoliceStation.Status' in hud


def test_every_police_station_generates_reception_duty_and_constable_staff():
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    assert "BuildPoliceStationStaff(station.transform, i)" in builder
    assert "private static void BuildPoliceStationStaff" in builder
    assert "Police Reception Officer" in builder
    assert "Police Duty Officer" in builder
    assert "Elite Commando Guard" in builder
    assert "Police Constable" in builder


def test_checkpoint_boom_barrier_opens_after_clear_documents_or_paid_fine():
    checkpoint = read("Assets/Scripts/World/TrafficPoliceCheckpoint.cs")
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    assert "ConfigureBarrier(Transform barrier)" in checkpoint
    assert "barrierOpenLocalPosition = barrierClosedLocalPosition + Vector3.up * 3.5f" in checkpoint
    assert "barrierOpen ? barrierOpenLocalPosition : barrierClosedLocalPosition" in checkpoint
    assert "SetBarrierOpen(true)" in checkpoint
    assert "checkpointController.ConfigureBarrier(barrier.transform)" in builder
    assert "barrier.transform.SetParent(checkpoint.transform, true)" in builder


def test_city_traffic_checkpoints_generate_visible_constable_and_inspector():
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    assert "BuildCheckpointOfficers(checkpoint.transform, city.roadWidth)" in builder
    assert "private static void BuildCheckpointOfficers" in builder
    assert "Traffic Police Constable" in builder
    assert "Traffic Police Inspector" in builder


def test_police_station_can_renew_missing_vehicle_documents_for_fee():
    profile = read("Assets/Scripts/World/VehicleDocumentProfile.cs")
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "TryPurchaseMissingDocuments(PlayerProgression wallet)" in profile
    assert "(!HasDrivingLicence ? 1500 : 0)" in profile
    assert "(!HasRegistration ? 2500 : 0)" in profile
    assert "(!HasInsurance ? 2000 : 0)" in profile
    assert "(!HasVehicleFitness ? 1200 : 0)" in profile
    assert "SetDocuments(true, true, true, true)" in profile
    assert "RENEW ALL VEHICLE DOCUMENTS - Rs 7200" in hud
    assert "documents.TryPurchaseMissingDocuments(progression)" in hud


def test_police_escort_arrival_registers_arrest_with_station_directly():
    pursuit = read("Assets/Scripts/World/PolicePursuitController.cs")
    station = read("Assets/Scripts/World/PoliceStationFacility.cs")
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    assert "destination.GetComponentInParent<PoliceStationFacility>()" in pursuit
    assert "facility.RegisterArrest(this)" in pursuit
    assert "public void RegisterArrest(PolicePursuitController arrestedPursuit)" in station
    assert "arrival.transform.SetParent(station.transform, true)" in builder

class RoadsideServiceRegressionTests(unittest.TestCase):
    def test_source_01_fuel_tank_consumes_fuel_and_cuts_engine_when_empty(self):
        test_fuel_tank_consumes_fuel_and_cuts_engine_when_empty()

    def test_source_02_petrol_station_requires_stopped_vehicle_and_charges_player(self):
        test_petrol_station_requires_stopped_vehicle_and_charges_player()

    def test_source_03_shops_have_stock_price_and_persistent_inventory(self):
        test_shops_have_stock_price_and_persistent_inventory()

    def test_source_04_police_checkpoint_checks_all_documents_and_holds_vehicle(self):
        test_police_checkpoint_checks_all_documents_and_holds_vehicle()

    def test_source_05_all_city_contract_includes_roadside_services(self):
        test_all_city_contract_includes_roadside_services()

    def test_source_06_mobile_hud_and_city_generator_wire_roadside_services(self):
        test_mobile_hud_and_city_generator_wire_roadside_services()

    def test_source_07_city_services_are_generated_once_and_placed_off_the_main_junction(self):
        test_city_services_are_generated_once_and_placed_off_the_main_junction()

    def test_source_08_petrol_station_supports_partial_and_full_refuelling(self):
        test_petrol_station_supports_partial_and_full_refuelling()

    def test_source_09_unlimited_money_survives_spending_and_profile_saves(self):
        test_unlimited_money_survives_spending_and_profile_saves()

    def test_source_10_toll_plaza_is_generated_for_every_city_and_requires_stop(self):
        test_toll_plaza_is_generated_for_every_city_and_requires_stop()

    def test_source_11_city_shopfronts_have_windows_shutters_awning_and_safe_trigger(self):
        test_city_shopfronts_have_windows_shutters_awning_and_safe_trigger()

    def test_source_12_fuel_pumps_have_display_nozzle_hose_and_shared_color_materials(self):
        test_fuel_pumps_have_display_nozzle_hose_and_shared_color_materials()

    def test_source_13_police_checkpoint_has_detailed_booth_barrier_cones_and_warning_beacons(self):
        test_police_checkpoint_has_detailed_booth_barrier_cones_and_warning_beacons()

    def test_source_14_speeding_through_checkpoint_triggers_police_pursuit_and_station_arrest(self):
        test_speeding_through_checkpoint_triggers_police_pursuit_and_station_arrest()

    def test_source_15_every_city_generates_three_police_station_types_and_two_hospitals(self):
        test_every_city_generates_three_police_station_types_and_two_hospitals()

    def test_source_16_hospital_checkup_treatment_surgery_and_crash_injury_system(self):
        test_hospital_checkup_treatment_surgery_and_crash_injury_system()

    def test_source_17_city_gameplay_contract_includes_police_and_hospital_features(self):
        test_city_gameplay_contract_includes_police_and_hospital_features()

    def test_source_18_ambulance_dispatch_pickup_transport_and_hospital_triage(self):
        test_ambulance_dispatch_pickup_transport_and_hospital_triage()

    def test_source_19_hospitals_generate_visible_emergency_ward_and_operating_theatre(self):
        test_hospitals_generate_visible_emergency_ward_and_operating_theatre()

    def test_source_20_ambulance_and_hospital_systems_are_part_of_all_city_contract(self):
        test_ambulance_and_hospital_systems_are_part_of_all_city_contract()

    def test_source_21_ambulance_arrival_moves_player_into_hospital_service_area(self):
        test_ambulance_arrival_moves_player_into_hospital_service_area()

    def test_source_22_hospital_surgical_light_and_ambulance_bay_are_generated_per_hospital(self):
        test_hospital_surgical_light_and_ambulance_bay_are_generated_per_hospital()

    def test_source_23_admission_prevents_ambulance_loop_and_requires_discharge(self):
        test_admission_prevents_ambulance_loop_and_requires_discharge()

    def test_source_24_police_pursuit_cruiser_has_siren_red_blue_lights_and_real_vehicle_parts(self):
        test_police_pursuit_cruiser_has_siren_red_blue_lights_and_real_vehicle_parts()

    def test_source_25_hospitals_generate_visible_medical_staff_and_patient_monitor(self):
        test_hospitals_generate_receptionist_doctor_nurse_surgeon_and_patient_monitor()

    def test_source_26_ambulance_uses_connected_road_graph_and_shortest_path(self):
        test_ambulance_uses_connected_road_graph_and_shortest_path()

    def test_source_27_ambulance_stops_for_red_and_yellow_signals(self):
        test_ambulance_obeys_red_yellow_and_green_traffic_signals()

    def test_source_28_ambulance_emergency_signal_priority_is_released(self):
        test_ambulance_requests_and_releases_emergency_signal_priority()

    def test_source_29_ambulance_siren_is_spatial_audio(self):
        test_ambulance_siren_uses_world_space_distance_audio()

    def test_source_30_police_stations_have_interactive_interior_spaces(self):
        test_police_stations_generate_open_front_reception_booking_and_holding_cells()

    def test_source_31_police_pursuit_has_spatial_siren_and_traffic_awareness(self):
        test_police_pursuit_uses_spatial_siren_traffic_awareness_and_cleanup()

    def test_source_32_walkable_character_has_mobile_exit_controls(self):
        test_walkable_player_has_mobile_exit_and_safe_spawn_checks()

    def test_source_33_ambulance_and_police_beacon_meshes_flash(self):
        test_ambulance_and_police_beacon_meshes_alternate_with_light_components()

    def test_source_34_ambulance_mobile_ui_can_cancel_dispatch(self):
        test_ambulance_mobile_ui_can_cancel_and_releases_player_vehicle()

    def test_source_35_ambulance_stops_for_traffic_vehicles(self):
        test_ambulance_waits_for_traffic_vehicles_before_proceeding()

    def test_source_36_ambulance_visual_details_are_present(self):
        test_ambulance_visual_has_windows_doors_lights_and_rescue_identity()

    def test_source_37_city_ambulance_road_network_is_generated(self):
        test_city_scenes_generate_connected_ambulance_road_network_and_hospital_access()

    def test_source_38_ambulance_uses_hospital_emergency_entrance(self):
        test_ambulance_uses_hospital_emergency_entrance_for_both_legs()

    def test_source_39_ambulance_dispatch_path_is_patient_first(self):
        test_ambulance_dispatch_drives_from_hospital_to_player_before_pickup()

    def test_source_40_ambulance_selects_reachable_hospital_by_road_distance(self):
        test_ambulance_selects_nearest_reachable_hospital_by_road_distance()

    def test_source_41_ambulance_timeout_and_cleanup_are_complete(self):
        test_ambulance_response_and_transport_have_timeout_and_full_cleanup()

    def test_source_42_police_pursuit_follows_connected_city_roads(self):
        test_police_pursuit_uses_connected_city_road_graph_and_refreshes_target_route()

    def test_source_43_police_arrest_escorts_player_vehicle_to_station(self):
        test_police_arrest_escorts_player_vehicle_to_station_over_road_graph()

    def test_source_44_police_station_requires_fine_settlement_before_release(self):
        test_police_station_withholds_release_until_evasion_fine_is_paid()

    def test_source_45_station_release_waits_for_police_escort_arrival(self):
        test_police_station_cannot_release_player_before_escort_arrives()

    def test_source_46_police_hud_displays_station_release_reason(self):
        test_police_station_mobile_hud_shows_actual_release_refusal_reason()

    def test_source_47_all_police_stations_generate_visible_staff(self):
        test_every_police_station_generates_reception_duty_and_constable_staff()

    def test_source_48_checkpoint_barrier_opens_when_inspection_clears(self):
        test_checkpoint_boom_barrier_opens_after_clear_documents_or_paid_fine()

    def test_source_49_checkpoint_has_visible_traffic_police_staff(self):
        test_city_traffic_checkpoints_generate_visible_constable_and_inspector()

    def test_source_50_police_station_renews_missing_vehicle_documents(self):
        test_police_station_can_renew_missing_vehicle_documents_for_fee()

    def test_source_51_station_registers_completed_police_escort(self):
        test_police_escort_arrival_registers_arrest_with_station_directly()



def test_police_station_only_registers_arrests_after_escort_arrival():
    pursuit = read("Assets/Scripts/World/PolicePursuitController.cs")
    station = read("Assets/Scripts/World/PoliceStationFacility.cs")
    assert "IsReadyForStationRelease => arrested && !active && !escortingToStation && target != null" in pursuit
    assert "arrestedPursuit.IsReadyForStationRelease" in station
    assert "pursuits[i].IsReadyForStationRelease" in station
    assert 'Status.Contains("Police escort reached station")' not in station


def test_police_arrest_can_only_register_at_assigned_station():
    pursuit = read("Assets/Scripts/World/PolicePursuitController.cs")
    station = read("Assets/Scripts/World/PoliceStationFacility.cs")
    assert "IsAssignedToStation(Transform arrival)" in pursuit
    assert "!arrestedPursuit.IsAssignedToStation(releasePoint)" in station
    assert "pursuits[i].IsAssignedToStation(releasePoint)" in station


def test_arrested_driver_exits_vehicle_after_police_station_arrival():
    pursuit = read("Assets/Scripts/World/PolicePursuitController.cs")
    arrival = pursuit[pursuit.index("private void CompleteStationArrival"):pursuit.index("private void OnDestroy")]
    assert "GetComponent<PlayerVehicleExitController>()" in arrival
    assert "exitController.ExitVehicle()" in arrival
    assert arrival.index("CompleteStationArrival") < arrival.index("RegisterArrest(this)")


def test_police_station_requires_case_registration_before_release():
    station = read("Assets/Scripts/World/PoliceStationFacility.cs")
    assert "public bool RegisterCase()" in station
    assert "caseNumber = nextCaseNumber++" in station
    release = station[station.index("public bool ReleasePlayer"):]
    assert "if (pursuit == null || !caseRegistered)" in release
    assert "register the arrest case first" in release


def test_police_station_hud_exposes_case_booking_and_gated_release():
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "REGISTER ARREST CASE / CUSTODY" in hud
    assert "nearbyPoliceStation.RegisterCase()" in hud
    assert "GUI.enabled = nearbyPoliceStation.HasRegisteredCase" in hud


def test_traffic_checkpoint_requires_explicit_fine_payment():
    checkpoint = read("Assets/Scripts/World/TrafficPoliceCheckpoint.cs")
    assert "public int OutstandingFine" in checkpoint
    assert "public bool TryPayInspectionFine()" in checkpoint
    update = checkpoint[checkpoint.index("private void Update()"):checkpoint.index("public bool TryPayInspectionFine()")]
    assert "Pay checkpoint fine Rs " in update
    assert "progression.TrySpendCash(missingDocumentFine)" not in update
    pay = checkpoint[checkpoint.index("public bool TryPayInspectionFine()"):checkpoint.index("public void ResetAfterRelease()")]
    assert "progression.TrySpendCash(missingDocumentFine)" in pay
    assert "vehicle.SetTrafficStop(false)" in pay


def test_traffic_checkpoint_hud_has_explicit_fine_payment_button():
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "PAY CHECKPOINT FINE - Rs " in hud
    assert "nearbyCheckpoint.TryPayInspectionFine()" in hud


def test_police_fine_ledger_persists_receipts_and_caps_history():
    ledger = read("Assets/Scripts/World/PoliceFineLedger.cs")
    assert "PlayerPrefs.SetString(StorageKey, JsonUtility.ToJson(Store))" in ledger
    assert "MaximumReceipts = 40" in ledger
    assert "public static PoliceFineReceipt Latest" in ledger
    assert "public static int TotalPaid" in ledger
    assert "receiptNumber = number" in ledger
    assert "paidAt = DateTime.Now.ToString" in ledger


def test_checkpoint_creates_receipt_only_after_successful_payment():
    checkpoint = read("Assets/Scripts/World/TrafficPoliceCheckpoint.cs")
    pay = checkpoint[checkpoint.index("public bool TryPayInspectionFine()"):checkpoint.index("public void ResetAfterRelease()")]
    assert pay.index("progression.TrySpendCash(missingDocumentFine)") < pay.index("PoliceFineLedger.Record")
    assert "LastReceipt = PoliceFineLedger.Record" in pay


def test_roadside_hud_displays_fine_receipt_and_lifetime_totals():
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "FINE RECEIPT #" in hud
    assert "PoliceFineLedger.Count" in hud
    assert "PoliceFineLedger.TotalPaid" in hud


def test_hospitals_charge_distinct_government_and_private_medical_fees():
    hospital = read("Assets/Scripts/World/HospitalFacility.cs")
    assert "governmentTreatmentFee = 1200" in hospital
    assert "privateTreatmentFee = 3500" in hospital
    assert "governmentSurgeryFee = 8000" in hospital
    assert "privateSurgeryFee = 20000" in hospital
    assert "privateTreatmentFee : governmentTreatmentFee" in hospital
    assert "privateSurgeryFee : governmentSurgeryFee" in hospital


def test_hospital_refuses_treatment_and_surgery_without_successful_payment():
    hospital = read("Assets/Scripts/World/HospitalFacility.cs")
    treat = hospital[hospital.index("public bool Treat()"):hospital.index("public bool Surgery()")]
    surgery = hospital[hospital.index("public bool Surgery()"):hospital.index("public bool ReceiveAmbulance(")]
    assert "if (!TryCharge(TreatmentFee, \"treatment\")) return false;" in treat
    assert "if (!TryCharge(SurgeryFee, \"surgery\")) return false;" in surgery
    assert "wallet.TrySpendCash(amount)" in hospital
    assert "Insufficient cash" in hospital


def test_hospital_mobile_ui_displays_cost_before_treatment_or_surgery():
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "EMERGENCY TREATMENT - Rs " in hud
    assert "SURGERY / OPERATION - Rs " in hud
    assert "Last hospital bill: Rs " in hud


def test_hospital_visit_ledger_persists_bounded_admission_history():
    ledger = read("Assets/Scripts/World/HospitalVisitLedger.cs")
    assert "StorageKey = \"PSR_HOSPITAL_VISITS_V1\"" in ledger
    assert "MaximumEntries = 50" in ledger
    assert "PlayerPrefs.SetString(StorageKey, JsonUtility.ToJson(Store))" in ledger
    assert "public static HospitalVisitEntry Latest" in ledger
    assert "recordedAt = DateTime.Now.ToString" in ledger


def test_hospital_records_admission_checkup_treatment_surgery_and_discharge():
    hospital = read("Assets/Scripts/World/HospitalFacility.cs")
    for event_name in ["Admission", "Doctor checkup", "Treatment", "Surgery started",
                       "Discharge", "Surgery completed"]:
        assert 'HospitalVisitLedger.Record(HospitalName, Type.ToString(), "' + event_name + '"' in hospital
    assert "public int AdmissionNumber => admissionNumber" in hospital
    assert 'EnsureAdmission("Ambulance admission")' in hospital


def test_ambulance_handover_confirms_admission_even_if_payment_is_pending():
    hospital = read("Assets/Scripts/World/HospitalFacility.cs")
    handover = hospital[hospital.index("public bool ReceiveAmbulance"):hospital.index("private bool TryCharge")]
    assert "Patient admitted - surgery pending" in handover
    assert "Patient admitted - treatment pending" in handover
    assert handover.count("return true;") >= 3


def test_hospital_hud_shows_admission_number_and_latest_visit_record():
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "ADMISSION #" in hud
    assert "PATIENT HISTORY:" in hud
    assert "HospitalVisitLedger.Count" in hud


def test_hospital_history_exposes_recent_entries_and_total_billed():
    ledger = read("Assets/Scripts/World/HospitalVisitLedger.cs")
    assert "public static int TotalBilled" in ledger
    assert "public static HospitalVisitEntry Recent(int newestFirstIndex)" in ledger
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "PATIENT HISTORY:" in hud
    assert "HospitalVisitLedger.TotalBilled" in hud
    assert "HospitalVisitLedger.Recent(historyIndex)" in hud
    assert "Mathf.Min(3, HospitalVisitLedger.Count)" in hud


def test_hospital_recovery_restores_full_health_and_injury_before_discharge():
    medical = read("Assets/Scripts/World/PlayerMedicalProfile.cs")
    assert "public bool IsFullyRecovered => health >= 100 && injurySeverity <= 0" in medical
    assert "public bool CompleteHospitalRecovery()" in medical
    assert "health = 100;" in medical
    assert "injurySeverity = 0;" in medical
    hospital = read("Assets/Scripts/World/HospitalFacility.cs")
    assert "RecoveryDurationSeconds = 10f" in hospital
    assert "public bool BeginRecovery()" in hospital
    assert "patient.CompleteHospitalRecovery()" in hospital
    assert "patient == null || IsBusy || !patient.IsFullyRecovered" in hospital
    assert "recoveryInProgress" in hospital


def test_hospital_keeps_patient_during_recovery_and_blocks_other_procedures():
    hospital = read("Assets/Scripts/World/HospitalFacility.cs")
    exit_method = hospital[hospital.index("private void OnTriggerExit"):hospital.index("private void EnsureAdmission")]
    assert "&& !IsBusy" in exit_method
    treat = hospital[hospital.index("public bool Treat()"):hospital.index("public bool Surgery()")]
    assert "patient == null || IsBusy" in treat
    surgery = hospital[hospital.index("public bool Surgery()"):hospital.index("public bool ReceiveAmbulance(")]
    assert "IsBusy" in surgery
    assert "public bool CanDischarge" in hospital


def test_hospital_hud_requires_recovery_before_discharge():
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "START SUPERVISED RECOVERY" in hud
    assert "nearbyHospital.BeginRecovery()" in hud
    assert "nearbyHospital.CanDischarge" in hud
    assert "Discharge locked: full recovery is required." in hud


def test_hospital_creates_admission_record_for_direct_treatment_and_surgery():
    hospital = read("Assets/Scripts/World/HospitalFacility.cs")
    assert "private void EnsureAdmission(string source)" in hospital
    assert 'EnsureAdmission("Treatment admission")' in hospital
    assert 'EnsureAdmission("Surgery admission")' in hospital
    assert 'EnsureAdmission("Ambulance admission")' in hospital


def test_on_foot_player_receives_medical_profile_and_service_hud():
    exit_controller = read("Assets/Scripts/World/PlayerVehicleExitController.cs")
    assert "human.AddComponent<PlayerMedicalProfile>()" in exit_controller
    assert "human.AddComponent<PlayerOnFootServiceHUD>()" in exit_controller
    assert "serviceHud.Configure(GetComponent<PlayerProgression>(), humanMedical)" in exit_controller


def test_on_foot_service_hud_supports_hospital_and_police_custody_actions():
    hud = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    for control in ["DOCTOR CHECKUP", "TREATMENT - Rs ", "SURGERY - Rs ",
                    "START RECOVERY", "DISCHARGE - FIT TO LEAVE",
                    "REGISTER ARREST CASE", "RELEASE FROM CUSTODY"]:
        assert control in hud
    assert "hospital.CanDischarge" in hud
    assert "policeStation.HasRegisteredCase" in hud
    assert "GetComponentInParent<HospitalFacility>()" in hud
    assert "GetComponentInParent<PoliceStationFacility>()" in hud


def test_checkpoint_fine_is_hidden_and_unpayable_until_inspection_finishes():
    checkpoint = read("Assets/Scripts/World/TrafficPoliceCheckpoint.cs")
    assert "private bool inspectionComplete" in checkpoint
    assert "vehicle != null && inspectionComplete && !released" in checkpoint
    pay = checkpoint[checkpoint.index("public bool TryPayInspectionFine()"):checkpoint.index("public void ResetAfterRelease()")]
    assert "!inspectionComplete" in pay
    update = checkpoint[checkpoint.index("private void Update()"):checkpoint.index("public bool TryPayInspectionFine()")]
    assert "inspectionComplete = false;" in update
    assert "inspectionComplete = true;" in update


def test_checkpoint_resets_inspection_state_between_vehicles():
    checkpoint = read("Assets/Scripts/World/TrafficPoliceCheckpoint.cs")
    reset = checkpoint[checkpoint.index("public void ResetAfterRelease()"):checkpoint.index("private void OnTriggerExit")]
    exit_method = checkpoint[checkpoint.index("private void OnTriggerExit"):checkpoint.index("#if UNITY_EDITOR")]
    assert "inspectionComplete = false;" in reset
    assert "inspectionComplete = false;" in exit_method


def test_hospital_recovery_requires_paid_treatment_or_completed_surgery():
    hospital = read("Assets/Scripts/World/HospitalFacility.cs")
    treat = hospital[hospital.index("public bool Treat()"):hospital.index("public bool Surgery()")]
    assert "patient.NeedsSurgery" in treat
    assert "careProcedureCompleted = true" in treat
    surgery = hospital[hospital.index("public bool Surgery()"):hospital.index("public bool ReceiveAmbulance(")]
    assert "careProcedureCompleted = false" in surgery
    recovery = hospital[hospital.index("public bool BeginRecovery()"):hospital.index("public bool DischargePatient()")]
    assert "!careProcedureCompleted" in recovery
    update = hospital[hospital.index("private void Update()"):]
    assert "careProcedureCompleted = completed" in update


def test_hospital_does_not_replace_another_admitted_patient():
    hospital = read("Assets/Scripts/World/HospitalFacility.cs")
    enter = hospital[hospital.index("private void OnTriggerEnter"):hospital.index("private void OnTriggerExit")]
    assert "patient == null || patient == found" in enter
    exit_method = hospital[hospital.index("private void OnTriggerExit"):hospital.index("private void EnsureAdmission")]
    assert "!patient.IsHospitalized" in exit_method


def test_police_case_ledger_persists_bounded_booking_and_release_history():
    ledger = read("Assets/Scripts/World/PoliceCaseLedger.cs")
    assert "StorageKey = \"PSR_POLICE_CASE_LEDGER_V1\"" in ledger
    assert "MaximumCases = 50" in ledger
    assert "PlayerPrefs.SetString(StorageKey, JsonUtility.ToJson(Store))" in ledger
    assert "public static int Register(" in ledger
    assert "public static bool Close(" in ledger
    assert "openedAt = DateTime.Now.ToString" in ledger
    assert "closedAt = DateTime.Now.ToString" in ledger


def test_police_station_registers_and_closes_persistent_case_records():
    station = read("Assets/Scripts/World/PoliceStationFacility.cs")
    assert "PoliceCaseLedger.Register(StationName, StationType.ToString())" in station
    assert "PoliceCaseLedger.Close(caseNumber" in station
    assert "nextCaseNumber" not in station


def test_on_foot_police_station_hud_shows_saved_case_history():
    hud = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    assert "SAVED POLICE CASES:" in hud
    assert "PoliceCaseLedger.Latest" in hud
    assert "LATEST CASE #" in hud


def test_on_foot_medical_changes_sync_back_to_vehicle_before_character_destroy():
    medical = read("Assets/Scripts/World/PlayerMedicalProfile.cs")
    assert "public void CopyStateTo(PlayerMedicalProfile target)" in medical
    assert "target.health = health" in medical
    assert "target.injurySeverity = injurySeverity" in medical
    assert "target.IsHospitalized = IsHospitalized" in medical
    exit_controller = read("Assets/Scripts/World/PlayerVehicleExitController.cs")
    enter = exit_controller[exit_controller.index("public void EnterVehicle()"):exit_controller.index("private void OnGUI()")]
    assert "walkingMedical.CopyStateTo(vehicleMedical)" in enter
    assert enter.index("CopyStateTo") < enter.index("Destroy(human)")


def test_on_foot_service_hud_inherits_facilities_detected_before_exit():
    vehicle_hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "public HospitalFacility NearbyHospital => nearbyHospital" in vehicle_hud
    assert "public PoliceStationFacility NearbyPoliceStation => nearbyPoliceStation" in vehicle_hud
    foot_hud = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    assert "HospitalFacility nearbyHospital = null, PoliceStationFacility nearbyPoliceStation = null" in foot_hud
    assert "hospital = nearbyHospital" in foot_hud
    assert "policeStation = nearbyPoliceStation" in foot_hud
    exit_controller = read("Assets/Scripts/World/PlayerVehicleExitController.cs")
    assert "vehicleServices.NearbyHospital" in exit_controller
    assert "vehicleServices.NearbyPoliceStation" in exit_controller


def test_ambulance_route_skips_hospitals_that_cannot_accept_patient():
    hospital = read("Assets/Scripts/World/HospitalFacility.cs")
    assert "public bool CanAcceptAmbulance(PlayerMedicalProfile arrivingPatient)" in hospital
    assert "patient == null || patient == arrivingPatient" in hospital
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    assert "candidate.CanAcceptAmbulance(patient)" in ambulance


def test_ambulance_does_not_teleport_patient_when_hospital_rejects_handover():
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    transfer = ambulance[ambulance.index("private void CompleteHospitalTransfer()"):ambulance.index("private void OnDestroy()")]
    assert "if (!admitted)" in transfer
    assert transfer.index("if (!admitted)") < transfer.index("patientBody.position = hospitalArrival")
    assert "Hospital unavailable - admission could not be completed" in transfer


def test_hospital_vehicle_is_locked_until_patient_is_discharged():
    exit_controller = read("Assets/Scripts/World/PlayerVehicleExitController.cs")
    assert "bool shouldLock = medical.IsHospitalized" in exit_controller
    assert "vehicle.enabled = !shouldLock" in exit_controller
    assert "mobileInput.enabled = !shouldLock" in exit_controller
    enter = exit_controller[exit_controller.index("public void EnterVehicle()"):exit_controller.index("private void OnGUI()")]
    assert "walkingMedical != null && walkingMedical.IsHospitalized) return" in enter


def test_hospital_patient_profile_follows_player_from_car_to_walking_character():
    hospital = read("Assets/Scripts/World/HospitalFacility.cs")
    assert "public bool TransferPatientProfile(PlayerMedicalProfile from, PlayerMedicalProfile to)" in hospital
    transfer = hospital[hospital.index("public bool TransferPatientProfile"):hospital.index("public string Status")]
    assert "patient != from" in transfer
    assert "patient = to" in transfer
    assert "IsBusy" not in transfer
    exit_controller = read("Assets/Scripts/World/PlayerVehicleExitController.cs")
    assert "TransferHospitalPatientProfile(GetComponent<PlayerMedicalProfile>(), humanMedical)" in exit_controller
    assert "hospitals[i].TransferPatientProfile(from, to)" in exit_controller


def test_police_custody_locks_vehicle_reentry_until_successful_release():
    exit_controller = read("Assets/Scripts/World/PlayerVehicleExitController.cs")
    assert "private bool policeCustodyLock" in exit_controller
    assert "public void SetPoliceCustodyLock(bool locked)" in exit_controller
    enter = exit_controller[exit_controller.index("public void EnterVehicle()"):exit_controller.index("private void OnGUI()")]
    assert "policeCustodyLock || human == null" in enter
    pursuit = read("Assets/Scripts/World/PolicePursuitController.cs")
    assert "exitController.SetPoliceCustodyLock(true)" in pursuit
    assert "exitController.SetPoliceCustodyLock(false)" in pursuit
    assert pursuit.index("SetPoliceCustodyLock(false)") < pursuit.index("target.SetTrafficStop(false)")


def test_police_custody_prevents_on_foot_escape_before_case_release():
    on_foot = read("Assets/Scripts/World/PlayerOnFootController.cs")
    assert "private bool custodyLocked" in on_foot
    assert "public void SetCustodyLocked(bool locked)" in on_foot
    update = on_foot[on_foot.index("private void Update()"):on_foot.index("private void AnimateCharacter")]
    assert "if (custodyLocked)" in update
    assert "return;" in update
    assert "!custodyLocked && vehicleOwner != null" in on_foot
    exit_controller = read("Assets/Scripts/World/PlayerVehicleExitController.cs")
    assert "if (policeCustodyLock) onFoot.SetCustodyLocked(true)" in exit_controller
    assert "if (onFoot != null) onFoot.SetCustodyLocked(locked)" in exit_controller


def test_on_foot_player_can_browse_and_buy_roadside_shop_products():
    vehicle_hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "public RoadsideShop NearbyShop => nearbyShop" in vehicle_hud
    assert "gameObject.AddComponent<PlayerRoadsideInventory>()" in vehicle_hud
    foot_hud = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    assert "RoadsideShop nearbyShop = null" in foot_hud
    assert "shop = nearbyShop" in foot_hud
    assert "shop.Products" in foot_hud
    assert "inventory.Count(product.itemId)" in foot_hud
    assert "shop.TryBuy(i, wallet, inventory)" in foot_hud
    assert "BUY " in foot_hud


def test_vehicle_to_onfoot_transition_preserves_nearby_shop_and_inventory():
    exit_controller = read("Assets/Scripts/World/PlayerVehicleExitController.cs")
    assert "vehicleServices.NearbyShop" in exit_controller
    vehicle_hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "inventory = GetComponent<PlayerRoadsideInventory>()" in vehicle_hud
    assert "gameObject.AddComponent<PlayerRoadsideInventory>()" in vehicle_hud
    foot_hud = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    assert "GetComponent<PlayerRoadsideInventory>()" in foot_hud
    assert "gameObject.AddComponent<PlayerRoadsideInventory>()" in foot_hud


def test_hospitalized_on_foot_player_is_confined_until_medical_discharge():
    on_foot = read("Assets/Scripts/World/PlayerOnFootController.cs")
    assert "private bool hospitalizedLocked" in on_foot
    assert "private PlayerMedicalProfile medical" in on_foot
    assert "medical = GetComponent<PlayerMedicalProfile>()" in on_foot
    assert "medical.IsHospitalized != hospitalizedLocked" in on_foot
    assert "if (custodyLocked || hospitalizedLocked)" in on_foot
    assert "!hospitalizedLocked && vehicleOwner != null" in on_foot
    assert "Medical discharge complete - you are free to move" in on_foot


def test_hospitalized_player_cannot_escape_by_walking_out_or_entering_car():
    on_foot = read("Assets/Scripts/World/PlayerOnFootController.cs")
    assert "if (custodyLocked || hospitalizedLocked)" in on_foot
    exit_controller = read("Assets/Scripts/World/PlayerVehicleExitController.cs")
    enter = exit_controller[exit_controller.index("public void EnterVehicle()"):exit_controller.index("private void OnGUI()")]
    assert "walkingMedical != null && walkingMedical.IsHospitalized) return" in enter


def test_vehicle_roadside_services_panel_uses_scroll_view_for_long_history_and_actions():
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "private Vector2 serviceScroll" in hud
    assert "GUILayout.BeginScrollView(serviceScroll" in hud
    assert "GUILayout.EndScrollView()" in hud
    assert hud.index("GUILayout.BeginScrollView") < hud.index("PATIENT HISTORY:")
    assert hud.index("GUILayout.EndScrollView") < hud.index("GUILayout.EndArea")


def test_on_foot_services_panel_scrolls_hospital_shop_and_police_controls():
    hud = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    assert "private Vector2 serviceScroll" in hud
    assert "GUILayout.BeginScrollView(serviceScroll" in hud
    assert "GUILayout.EndScrollView()" in hud
    assert hud.index("GUILayout.BeginScrollView") < hud.index("DOCTOR CHECKUP")
    assert hud.index("GUILayout.EndScrollView") < hud.index("GUILayout.EndArea")


def test_roadside_shop_stock_persists_per_shop_and_product():
    shop = read("Assets/Scripts/World/RoadsideShop.cs")
    assert "private bool stockLoaded" in shop
    assert "private void EnsureStockLoaded()" in shop
    assert "PlayerPrefs.HasKey(key)" in shop
    assert "private string StockKey(string itemId)" in shop
    assert "shopName + \"|\" + category" in shop
    assert "Mathf.RoundToInt(p.x * 10f)" in shop
    assert "Mathf.RoundToInt(p.z * 10f)" in shop
    assert "PlayerPrefs.SetInt(StockKey(product.itemId), product.stock)" in shop
    assert "PlayerPrefs.Save();" in shop


def test_roadside_shop_reloads_saved_stock_before_allowing_purchase():
    shop = read("Assets/Scripts/World/RoadsideShop.cs")
    products = shop[shop.index("public IReadOnlyList<RoadsideShopProduct> Products"):shop.index("public void Configure")]
    assert "EnsureStockLoaded()" in products
    buy = shop[shop.index("public bool TryBuy"):shop.index("#if UNITY_EDITOR")]
    assert buy.index("EnsureStockLoaded()") < buy.index("product.stock < 1")
    assert "product.stock--;" in buy
    assert "PlayerPrefs.SetInt(StockKey(product.itemId), product.stock)" in buy


def test_in_vehicle_shop_ui_displays_stock_and_disables_unavailable_purchases():
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    shop = hud[hud.index("if (nearbyShop != null)"):hud.index("if (!string.IsNullOrEmpty(feedback))")]
    assert '" | Stock " + product.stock' in shop
    assert "GUI.enabled = product.stock > 0" in shop
    assert "progression.Cash >= product.price" in shop
    assert "GUI.enabled = true;" in shop


def test_vehicle_collision_damage_persists_per_selected_car_and_affects_handling():
    condition = read("Assets/Scripts/World/VehicleConditionController.cs")
    assert "HealthPrefix = \"PSR_VehicleCondition_\"" in condition
    assert "TyrePrefix = \"PSR_VehicleTyres_\"" in condition
    assert "PlayerPrefs.GetFloat(HealthPrefix + vehicleId" in condition
    assert "PlayerPrefs.GetFloat(TyrePrefix + vehicleId" in condition
    assert "PlayerPrefs.SetFloat(HealthPrefix + vehicleId, bodyHealth)" in condition
    assert "PlayerPrefs.SetFloat(TyrePrefix + vehicleId, tyreHealth)" in condition
    assert "public void ApplyImpact(float impactSpeedKph)" in condition
    assert "impactSpeedKph >= impactThresholdKph * 1.65f" in condition
    assert "vehicle.ApplyConditionMultipliers" in condition
    arcade = read("Assets/Scripts/Vehicle/ArcadeVehicleController.cs")
    assert "gameObject.AddComponent<VehicleConditionController>()" in arcade
    assert "private void OnCollisionEnter(Collision collision)" in arcade
    assert "condition.ApplyImpact(collision.relativeVelocity.magnitude * 3.6f)" in arcade
    assert "bodyConditionMultiplier" in arcade and "tyreConditionMultiplier" in arcade


def test_vehicle_condition_repairs_and_tyre_replacement_require_payment():
    condition = read("Assets/Scripts/World/VehicleConditionController.cs")
    assert "public int RepairQuote()" in condition
    assert "public int TyreQuote()" in condition
    assert "public bool TryRepair(PlayerProgression progression)" in condition
    assert "public bool TryReplaceTyres(PlayerProgression progression)" in condition
    assert "public bool TryFullService(PlayerProgression progression)" in condition
    for method in ["TryRepair", "TryReplaceTyres", "TryFullService"]:
        start = condition.index("public bool " + method)
        end = condition.find("\n        public ", start + 12)
        if end < 0: end = condition.index("private void ApplyHandling", start)
        assert "progression.TrySpendCash" in condition[start:end]


def test_workshop_and_tyre_shops_are_generated_in_each_city_and_require_stopped_car():
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    assert "RoadsideShopCategory.Workshop" in builder
    assert "RoadsideShopCategory.TyreAndPuncture" in builder
    assert "shop.AddComponent<VehicleWorkshopService>()" in builder
    service = read("Assets/Scripts/World/VehicleWorkshopService.cs")
    assert "controller.SpeedKph <= 1.5f" in service
    assert "Vector3.Distance(transform.position, target.transform.position) > 28f" in service
    assert "TryReplaceTyresVehicle" in service
    assert "TryFullServiceVehicle" in service


def test_vehicle_and_onfoot_huds_offer_body_repair_and_tyre_replacement():
    vehicle_hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "public VehicleWorkshopService NearbyWorkshop => nearbyWorkshop" in vehicle_hud
    assert "BODY CONDITION:" in vehicle_hud
    assert "REPLACE TYRES" in vehicle_hud
    assert "FULL VEHICLE SERVICE" in vehicle_hud
    exit_controller = read("Assets/Scripts/World/PlayerVehicleExitController.cs")
    assert "vehicleServices.NearbyWorkshop" in exit_controller
    assert "GetComponent<VehicleConditionController>()" in exit_controller
    foot_hud = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    assert "VehicleWorkshopService nearbyWorkshop = null" in foot_hud
    assert "VehicleConditionController vehicleCondition = null" in foot_hud
    assert "TryRepairVehicle(parkedVehicleCondition, wallet)" in foot_hud
    assert "TryReplaceTyresVehicle(parkedVehicleCondition, wallet)" in foot_hud


def test_vehicle_service_ledger_persists_bounded_repair_receipts_and_totals():
    ledger = read("Assets/Scripts/World/VehicleServiceLedger.cs")
    assert "StorageKey = \"PSR_VEHICLE_SERVICE_LEDGER_V1\"" in ledger
    assert "MaximumReceipts = 40" in ledger
    assert "public static int Count" in ledger
    assert "public static long TotalSpent" in ledger
    assert "public static VehicleServiceReceipt Recent(int newestFirstIndex)" in ledger
    assert "public static void Record(" in ledger
    assert "PlayerPrefs.SetString(StorageKey, JsonUtility.ToJson(Store))" in ledger
    assert "servicedAt = DateTime.Now.ToString" in ledger


def test_workshop_records_receipt_only_after_successful_paid_service():
    workshop = read("Assets/Scripts/World/VehicleWorkshopService.cs")
    for method, receipt in [("TryRepairVehicle", "Body repair"),
                            ("TryReplaceTyresVehicle", "Tyre replacement"),
                            ("TryFullServiceVehicle", "Full vehicle service")]:
        start = workshop.index("public bool " + method)
        end = workshop.find("\n        public ", start + 12)
        if end < 0: end = workshop.index("\n    }", start)
        body = workshop[start:end]
        assert "if (!target." in body
        assert "VehicleServiceLedger.Record" in body
        assert body.index("if (!target.") < body.index("VehicleServiceLedger.Record")
    assert "target.VehicleId" in workshop


def test_vehicle_service_history_is_visible_in_vehicle_and_onfoot_huds():
    for path in ["Assets/Scripts/UI/RoadsideInteractionHUD.cs",
                 "Assets/Scripts/World/PlayerOnFootServiceHUD.cs"]:
        hud = read(path)
        assert "VEHICLE SERVICE HISTORY:" in hud
        assert "VehicleServiceLedger.Count" in hud
        assert "VehicleServiceLedger.TotalSpent" in hud
        assert "VehicleServiceLedger.Latest" in hud


def test_driving_hud_shows_live_vehicle_body_and_tyre_condition_warning():
    hud = read("Assets/Scripts/UI/VehicleHUD.cs")
    assert "private VehicleConditionController condition" in hud
    assert "condition = GetComponent<VehicleConditionController>()" in hud
    assert "private void OnGUI()" in hud
    assert '"BODY " + Mathf.RoundToInt(body)' in hud
    assert 'condition.HasPuncture ? "PUNCTURE"' in hud
    assert "body < 35f || tyres < 25f" in hud


def test_vehicle_engine_oil_wears_with_distance_and_is_serviceable():
    condition = read("Assets/Scripts/World/VehicleConditionController.cs")
    vehicle = read("Assets/Scripts/Vehicle/ArcadeVehicleController.cs")
    workshop = read("Assets/Scripts/World/VehicleWorkshopService.cs")
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "OdometerPrefix" in condition and "oilWearPerKm" in condition
    assert "OilChangeQuote()" in condition and "TryChangeOil(PlayerProgression progression)" in condition
    assert "ApplyEngineConditionMultiplier" in condition and "engineConditionMultiplier" in vehicle
    assert "TryChangeOil(PlayerProgression wallet)" in workshop
    assert "ENGINE OIL:" in hud and "ODOMETER:" in hud and "OIL CHANGE - Rs " in hud


def test_full_vehicle_service_includes_engine_oil():
    condition = read("Assets/Scripts/World/VehicleConditionController.cs")
    workshop = read("Assets/Scripts/World/VehicleWorkshopService.cs")
    assert "RepairQuote() + TyreQuote() + OilChangeQuote()" in condition
    assert "target.NeedsRepair || target.NeedsTyres || target.NeedsOilService" in workshop


def test_vehicle_odometer_and_oil_flush_on_disable_and_mobile_pause():
    condition = read("Assets/Scripts/World/VehicleConditionController.cs")
    assert "private void OnDisable()" in condition
    assert "private void OnApplicationPause(bool paused)" in condition
    assert "if (paused) Save();" in condition


def test_engine_overheating_uses_load_coolant_and_speed_cooling():
    condition = read("Assets/Scripts/World/VehicleConditionController.cs")
    vehicle = read("Assets/Scripts/Vehicle/ArcadeVehicleController.cs")
    assert "UpdateEngineCooling()" in condition
    assert "overheatThresholdC" in condition and "overheatDamagePerSecond" in condition
    assert "CoolantPrefix" in condition and "EngineLoad01" in condition
    assert "speedCooling" in condition and "CoolingSystemQuote()" in condition
    assert "EngineLoad01 =>" in vehicle


def test_workshop_can_service_radiator_and_full_service_includes_coolant():
    workshop = read("Assets/Scripts/World/VehicleWorkshopService.cs")
    condition = read("Assets/Scripts/World/VehicleConditionController.cs")
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "TryServiceCoolingSystem" in workshop
    assert "NeedsCoolingService" in workshop
    assert "CoolingSystemQuote()" in condition
    assert "RADIATOR / COOLANT SERVICE" in hud


def test_severe_collision_can_damage_cooling_system_and_full_service_restores_it():
    condition = read("Assets/Scripts/World/VehicleConditionController.cs")
    impact = condition[condition.index("public void ApplyImpact"):condition.index("public int RepairQuote")]
    full_service = condition[condition.index("public bool TryFullService"):condition.index("private void OnDisable")]
    assert "coolantHealth = Mathf.Max(0f, coolantHealth -" in impact
    assert "coolantHealth = 100f;" in full_service
    assert "engineTemperatureC = 25f;" in full_service


def test_engine_cooling_update_is_invoked_and_coolant_loads_for_each_vehicle():
    condition = read("Assets/Scripts/World/VehicleConditionController.cs")
    update = condition[condition.index("private void Update()"):condition.index("public void ApplyImpact")]
    start = condition[condition.index("private void Start()"):condition.index("private void Update()")]
    assert "UpdateEngineCooling();" in update
    assert "CoolantPrefix + vehicleId" in start
    assert "CoolantPrefix + vehicleId" in update


def test_vehicle_overheating_and_coolant_leak_have_world_space_visual_effects():
    condition = read("Assets/Scripts/World/VehicleConditionController.cs")
    effects = read("Assets/Scripts/World/VehicleThermalEffects.cs")
    assert "GetComponent<VehicleThermalEffects>()" in condition
    assert "gameObject.AddComponent<VehicleThermalEffects>()" in condition
    assert "SetThermalState(engineTemperatureC, coolantHealth, overheatThresholdC)" in condition
    assert "Engine_Overheat_Steam" in effects
    assert "Radiator_Coolant_Mist" in effects
    assert "ParticleSystemSimulationSpace.World" in effects
    assert "coolant < 65f && temperatureC > 82f" in effects


def test_vehicle_cooling_fan_animation_uses_temperature_load_and_optional_model_anchor():
    effects = read("Assets/Scripts/World/VehicleThermalEffects.cs")
    assert "Transform coolingFan" in effects
    assert "coolingFan.Rotate" in effects
    assert "fanIdleRpm" in effects and "fanMaxRpm" in effects
    assert "n.Contains(\"radiatorfan\")" in effects
    assert "engineBayAnchor" in effects

 
def test_driving_hud_displays_live_engine_temperature_coolant_and_stop_warning():
    hud = read("Assets/Scripts/UI/VehicleHUD.cs")
    assert "condition.EngineTemperatureC" in hud
    assert "condition.CoolantHealth" in hud
    assert "OVERHEATING - STOP" in hud
    assert "COOLANT LOW" in hud
    assert 'new Rect(Screen.width - 205f, 42f' in hud


def test_every_drivable_vehicle_attaches_procedural_spatial_engine_and_fan_audio():
    vehicle = read("Assets/Scripts/Vehicle/ArcadeVehicleController.cs")
    audio = read("Assets/Scripts/Vehicle/VehicleEngineAudio.cs")
    assert "GetComponent<VehicleEngineAudio>()" in vehicle
    assert "gameObject.AddComponent<VehicleEngineAudio>()" in vehicle
    assert "PSR_Procedural_Engine_Loop" in audio
    assert "PSR_Procedural_Radiator_Fan" in audio
    assert "engineSource.pitch" in audio and "engineSource.volume" in audio
    assert "fanSource.pitch" in audio and "fanSource.volume" in audio
    assert "source.spatialBlend = 1f" in audio
    assert "source.minDistance = 4f" in audio
    assert "source.maxDistance = 65f" in audio
    assert "baseFrequency * 2f" in audio
    assert "baseFrequency * 4f" in audio


def test_vehicle_audio_tracks_speed_throttle_overheat_and_oil_condition():
    audio = read("Assets/Scripts/Vehicle/VehicleEngineAudio.cs")
    assert "vehicle.SpeedKph" in audio
    assert "vehicle.EngineLoad01" in audio
    assert "condition.IsOverheating" in audio
    assert "condition.OilHealth" in audio
    assert "condition.EngineTemperatureC" in audio
    assert "OnDestroy()" in audio and "Destroy(engineClip)" in audio


def test_vehicle_transmission_supports_automatic_manual_gears_reverse_neutral_and_rpm():
    gearbox = read("Assets/Scripts/Vehicle/VehicleTransmissionController.cs")
    arcade = read("Assets/Scripts/Vehicle/ArcadeVehicleController.cs")
    assert "forwardGearCount = 6" in gearbox
    assert "public bool IsAutomatic" in gearbox
    assert "public int CurrentGear" in gearbox
    assert "public float EngineRpm" in gearbox
    assert "shiftUpSpeedKph" in gearbox and "shiftDownSpeedKph" in gearbox
    assert "if (speed < 2f && throttle < -0.1f) gear = -1" in gearbox
    assert "public bool SelectNeutral()" in gearbox
    assert "public bool ShiftUp()" in gearbox and "public bool ShiftDown()" in gearbox
    assert "transmission.TorqueMultiplier" in arcade
    assert "transmission.GearSpeedLimitKph(maxSpeedKph)" in arcade


def test_driving_hud_shows_gear_rpm_and_manual_shift_buttons():
    hud = read("Assets/Scripts/UI/VehicleHUD.cs")
    assert "VehicleTransmissionController transmission" in hud
    assert '"GEAR " + transmission.GearLabel' in hud
    assert '"RPM " + new string' in hud
    assert 'transmission.IsAutomatic ? "AUTO" : "MANUAL"' in hud
    assert "transmission.ShiftDown()" in hud and "transmission.ShiftUp()" in hud


def test_engine_audio_follows_transmission_rpm_and_plays_shift_sound():
    audio = read("Assets/Scripts/Vehicle/VehicleEngineAudio.cs")
    assert "transmission.EngineRpm" in audio
    assert "transmission.CurrentGear != previousGear" in audio
    assert "engineSource.PlayOneShot(shiftClip" in audio
    assert "CreateShiftClip()" in audio
    assert "Destroy(shiftClip)" in audio


def test_manual_transmission_requires_clutch_and_uses_per_vehicle_gear_ratios():
    gearbox = read("Assets/Scripts/Vehicle/VehicleTransmissionController.cs")
    assert "forwardGearRatios" in gearbox and "finalDriveRatio" in gearbox
    assert "ConfigureGearRatios(float[] ratios" in gearbox
    assert "manualClutchPressed" in gearbox
    assert "automatic || !manualClutchPressed" in gearbox
    assert "public bool SetClutchPedal(bool pressed)" in gearbox
    assert "public bool ToggleClutch()" in gearbox
    assert "public float ClutchEngagement" in gearbox
    assert "automaticClutchTimer" in gearbox


def test_transmission_rpm_limiter_reduces_engine_torque_and_limits_engine_speed():
    gearbox = read("Assets/Scripts/Vehicle/VehicleTransmissionController.cs")
    arcade = read("Assets/Scripts/Vehicle/ArcadeVehicleController.cs")
    assert "limiterStartRpm" in gearbox and "redlineRpm" in gearbox
    assert "public bool IsRevLimiterActive" in gearbox
    assert "public float RpmTorqueMultiplier" in gearbox
    assert "clutchEngagement * RpmTorqueMultiplier" in gearbox
    assert "engineRpm = Mathf.Clamp(engineRpm, idleRpm, redlineRpm + 250f)" in gearbox
    assert "transmission.TorqueMultiplier" in arcade


def test_mobile_driving_hud_has_clutch_neutral_reverse_and_limiter_controls():
    hud = read("Assets/Scripts/UI/VehicleHUD.cs")
    assert "transmission.ToggleClutch()" in hud
    assert 'transmission.IsClutchPressed ? "CLUTCH IN" : "CLUTCH"' in hud
    assert "transmission.SelectNeutral()" in hud
    assert "transmission.SelectReverse()" in hud
    assert "RPM LIMITER ACTIVE" in hud


def test_engine_audio_has_one_shift_sound_event_per_gear_change():
    audio = read("Assets/Scripts/Vehicle/VehicleEngineAudio.cs")
    assert audio.count("transmission.CurrentGear != previousGear") == 1
    assert "engineSource.PlayOneShot(shiftClip" in audio


def test_neutral_gear_coasts_without_forcing_vehicle_speed_to_zero():
    gearbox = read("Assets/Scripts/Vehicle/VehicleTransmissionController.cs")
    assert "if (gear == 0) return vehicleMaxSpeed;" in gearbox
    assert "if (gear <= 0) return 0f;" in gearbox


def test_reverse_drive_torque_obeys_clutch_and_rpm_limiter():
    arcade = read("Assets/Scripts/Vehicle/ArcadeVehicleController.cs")
    assert "transmission.ClutchEngagement * transmission.RpmTorqueMultiplier" in arcade
    assert "reverseAcceleration" in arcade


def test_vehicle_engine_has_off_starting_running_and_stalled_states():
    engine = read("Assets/Scripts/Vehicle/VehicleEngineController.cs")
    arcade = read("Assets/Scripts/Vehicle/ArcadeVehicleController.cs")
    assert "enum VehicleEngineState { Off, Starting, Running, Stalled }" in engine
    assert "public bool StartEngine()" in engine and "public bool StopEngine()" in engine
    assert "starterDuration" in engine and "startTimer" in engine
    assert "enableManualStall" in engine and "stallDelay" in engine
    assert "gameObject.AddComponent<VehicleEngineController>()" in arcade
    assert "engine != null && !engine.CanDrive" in arcade


def test_engine_state_controls_drivetrain_audio_and_mobile_start_stop():
    gearbox = read("Assets/Scripts/Vehicle/VehicleTransmissionController.cs")
    audio = read("Assets/Scripts/Vehicle/VehicleEngineAudio.cs")
    hud = read("Assets/Scripts/UI/VehicleHUD.cs")
    assert "engine.IsStarting ? 260f : 0f" in gearbox
    assert "engine.State == VehicleEngineState.Starting" in audio
    assert "CreateStarterClip()" in audio
    assert '"ENGINE " + engine.StatusLabel' in hud
    assert "engine.ToggleEngine()" in hud


def test_engine_cannot_be_stopped_while_moving_and_stall_requires_manual_lugging():
    engine = read("Assets/Scripts/Vehicle/VehicleEngineController.cs")
    assert "vehicle.SpeedKph > 1.5f" in engine
    assert "transmission.IsAutomatic" in engine
    assert "vehicle.SpeedKph <= stallSpeedKph" in engine
    assert "!transmission.IsClutchPressed" in engine


def test_engine_requires_fuel_and_battery_for_starter_and_stalls_when_empty():
    engine = read("Assets/Scripts/Vehicle/VehicleEngineController.cs")
    fuel = read("Assets/Scripts/Vehicle/FuelTankController.cs")
    assert "minimumStartChargePercent" in engine
    assert "starterChargeCostPercent" in engine
    assert "batteryChargePercent = Mathf.Max(0f, batteryChargePercent - starterChargeCostPercent)" in engine
    assert "if (!fuelAvailable || (fuelTank != null && !fuelTank.HasFuel)) return false;" in engine
    assert "SetFuelAvailable(bool available)" in engine
    assert "State = VehicleEngineState.Stalled;" in engine
    assert "engine.SetFuelAvailable(HasFuel)" in fuel


def test_fuel_is_consumed_only_while_engine_runs_and_battery_recharges_from_alternator():
    fuel = read("Assets/Scripts/Vehicle/FuelTankController.cs")
    engine = read("Assets/Scripts/Vehicle/VehicleEngineController.cs")
    assert "if (!engineRunning) return;" in fuel
    assert "alternatorChargePerMinute * Time.deltaTime / 60f" in engine
    assert "BatteryChargePercent" in engine


def test_driving_hud_displays_fuel_level_and_battery_charge():
    hud = read("Assets/Scripts/UI/VehicleHUD.cs")
    assert '"FUEL " + fuel.ToString("0")' in hud
    assert '" | BATTERY " + engine.BatteryChargePercent.ToString("0")' in hud
    assert "fuelTank.Fuel01" in hud


def test_vehicle_battery_persists_per_selected_garage_vehicle():
    engine = read("Assets/Scripts/Vehicle/VehicleEngineController.cs")
    assert 'BatterySavePrefix = "PSR_VehicleBattery_"' in engine
    assert "garage.SelectedVehicle.id" in engine
    assert "PlayerPrefs.GetFloat(BatterySavePrefix + vehicleId" in engine
    assert "PlayerPrefs.SetFloat(BatterySavePrefix + vehicleId" in engine
    assert "OnApplicationPause(bool paused)" in engine


def test_workshop_supports_paid_jump_start_and_battery_replacement():
    engine = read("Assets/Scripts/Vehicle/VehicleEngineController.cs")
    workshop = read("Assets/Scripts/World/VehicleWorkshopService.cs")
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "public bool TryJumpStart(PlayerProgression wallet)" in engine
    assert "public bool TryReplaceBattery(PlayerProgression wallet)" in engine
    assert "batteryChargePercent = 25f" in engine
    assert "batteryChargePercent = 100f" in engine
    assert "engine.TryJumpStart(wallet)" in workshop
    assert "engine.TryReplaceBattery(wallet)" in workshop
    assert "JUMP START BATTERY - Rs " in hud
    assert "REPLACE BATTERY - Rs " in hud


def test_jump_start_and_battery_replacement_require_stopped_vehicle_and_payment():
    engine = read("Assets/Scripts/Vehicle/VehicleEngineController.cs")
    assert "vehicle.SpeedKph > 1.5f" in engine
    assert "wallet.TrySpendCash(JumpStartPrice)" in engine
    assert "wallet.TrySpendCash(BatteryReplacementPrice)" in engine
    assert "batteryChargePercent >= minimumStartChargePercent" in engine


def test_alternator_and_wiring_faults_damage_on_collision_and_persist_per_vehicle():
    engine = read("Assets/Scripts/Vehicle/VehicleEngineController.cs")
    condition = read("Assets/Scripts/World/VehicleConditionController.cs")
    assert 'AlternatorSavePrefix = "PSR_VehicleAlternator_"' in engine
    assert 'WiringSavePrefix = "PSR_VehicleWiring_"' in engine
    assert "ApplyElectricalImpact(impactSpeedKph)" in condition
    assert "alternatorHealth = Mathf.Max(0f, alternatorHealth - damage)" in engine
    assert "wiringHealth = Mathf.Max(0f, wiringHealth - damage * 0.65f)" in engine
    assert "PlayerPrefs.SetFloat(AlternatorSavePrefix + vehicleId" in engine
    assert "PlayerPrefs.SetFloat(WiringSavePrefix + vehicleId" in engine


def test_alternator_failure_stops_charging_and_parked_wiring_fault_drains_battery():
    engine = read("Assets/Scripts/Vehicle/VehicleEngineController.cs")
    assert "alternatorChargePerMinute * (alternatorHealth / 100f) * (wiringHealth / 100f)" in engine
    assert "parkedBatteryDrainPerHour" in engine
    assert "ALTERNATOR FAULT" in engine
    assert "WIRING FAULT - BATTERY DRAIN" in engine


def test_workshop_can_repair_alternator_and_wiring_faults():
    engine = read("Assets/Scripts/Vehicle/VehicleEngineController.cs")
    workshop = read("Assets/Scripts/World/VehicleWorkshopService.cs")
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "TryRepairElectricalSystem(PlayerProgression wallet)" in engine
    assert "alternatorHealth = 100f" in engine and "wiringHealth = 100f" in engine
    assert "engine.TryRepairElectricalSystem(wallet)" in workshop
    assert "REPAIR ALTERNATOR / WIRING - Rs " in hud
    assert "engine.ElectricalWarning" in hud


def test_vehicle_lighting_controller_generates_headlights_tail_brake_and_four_way_indicators():
    lighting = read("Assets/Scripts/Vehicle/VehicleLightingController.cs")
    controller = read("Assets/Scripts/Vehicle/ArcadeVehicleController.cs")
    hud = read("Assets/Scripts/UI/VehicleHUD.cs")
    assert 'CreatePair("Headlight"' in lighting
    assert 'CreatePair("TailLight"' in lighting
    assert 'CreatePair("BrakeLight"' in lighting
    assert 'CreateLamp("FrontLeftIndicator"' in lighting
    assert 'CreateLamp("FrontRightIndicator"' in lighting
    assert 'CreateLamp("RearLeftIndicator"' in lighting
    assert 'CreateLamp("RearRightIndicator"' in lighting
    assert "vehicle.BrakeInput > 0.08f" in lighting
    assert "ToggleHeadlights()" in hud and "ToggleHazards()" in hud
    assert "ToggleLeftIndicator()" in hud and "ToggleRightIndicator()" in hud
    assert "lighting.Honk()" in hud
    assert "gameObject.AddComponent<VehicleLightingController>()" in controller


def test_vehicle_horn_is_3d_procedural_audio_and_indicator_flash_is_time_based():
    lighting = read("Assets/Scripts/Vehicle/VehicleLightingController.cs")
    assert "spatialBlend = 1f" in lighting
    assert "AudioClip.Create(\"PSR3D_Horn\"" in lighting
    assert "PlayOneShot(hornClip)" in lighting
    assert "Mathf.Repeat(indicatorClock * indicatorFlashRate, 1f)" in lighting
    assert "SetEnabled(brakeLights, braking)" in lighting


def test_vehicle_lighting_supports_reverse_lamps_and_high_low_beams():
    lighting = read("Assets/Scripts/Vehicle/VehicleLightingController.cs")
    hud = read("Assets/Scripts/UI/VehicleHUD.cs")
    assert 'CreatePair("ReverseLight"' in lighting
    assert "transmission.CurrentGear == -1" in lighting
    assert "ToggleHighBeam()" in lighting
    assert "highBeamOn ? 28f : 18f" in lighting
    assert "highBeamOn ? 58f : 38f" in lighting
    assert "lighting.ToggleHighBeam()" in hud
    assert 'lighting.HighBeamOn ? "HIGH BEAM" : "LOW BEAM"' in hud


def test_turn_indicators_use_one_lamp_per_corner_and_auto_cancel_after_turn():
    lighting = read("Assets/Scripts/Vehicle/VehicleLightingController.cs")
    assert "CreateLamp(string label" in lighting
    assert "BeginIndicatorTurn()" in lighting
    assert "Vector3.SignedAngle(indicatorStartForward, transform.forward, Vector3.up)" in lighting
    assert "turnAngle >= 65f" in lighting
    assert "Time.time - indicatorStartedAt >= 12f" in lighting
    assert "travelledWhileIndicating >= 0.18f" in lighting


def test_lights_consume_parked_battery_and_dim_when_voltage_is_low():
    lighting = read("Assets/Scripts/Vehicle/VehicleLightingController.cs")
    engine = read("Assets/Scripts/Vehicle/VehicleEngineController.cs")
    assert "UpdateAccessoryPower()" in lighting
    assert "engine.ConsumeAccessoryPower(drainPerMinute * Time.deltaTime / 60f)" in lighting
    assert "engine.BatteryChargePercent < 15f" in lighting
    assert "public void ConsumeAccessoryPower(float batteryPercent)" in engine
    assert "State == VehicleEngineState.Running" in lighting


def test_driving_dashboard_displays_electrical_fault_warning():
    hud = read("Assets/Scripts/UI/VehicleHUD.cs")
    assert "engine.ElectricalWarning" in hud
    assert "new Rect(Screen.width - 205f, 166f, 205f, 20f)" in hud


def test_vehicle_lighting_fuses_bulbs_and_indicator_relay_fail_and_persist_per_vehicle():
    faults = read("Assets/Scripts/Vehicle/VehicleLightingFaultProfile.cs")
    assert "HeadlightFuseGood" in faults and "SignalFuseGood" in faults and "RearFuseGood" in faults
    assert "IndicatorRelayHealth" in faults
    assert "failedBulbMask" in faults and "IsBulbWorking(int index)" in faults
    assert 'SavePrefix = "PSR_LightingFaults_"' in faults
    assert "garage.SelectedVehicle.id" in faults
    assert "ApplyImpact(float impactSpeedKph)" in faults


def test_collision_damage_disables_vehicle_lights_and_workshop_repairs_them():
    lighting = read("Assets/Scripts/Vehicle/VehicleLightingController.cs")
    condition = read("Assets/Scripts/World/VehicleConditionController.cs")
    workshop = read("Assets/Scripts/World/VehicleWorkshopService.cs")
    hud = read("Assets/Scripts/UI/RoadsideInteractionHUD.cs")
    assert "faults.HeadlightFuseGood" in lighting
    assert "faults.HeadlightFuseGood && faults.IsBulbWorking" not in lighting
    assert "faults.SignalFuseGood" in lighting
    assert "faults.RearFuseGood" in lighting
    assert "faults.IndicatorRelayHealth > 5f" in lighting
    assert "lighting.ApplyImpact(impactSpeedKph)" in condition
    assert "TryRepairLightingFaults(PlayerProgression wallet)" in workshop
    assert "lighting.TryRepair(wallet)" in workshop
    assert "REPAIR LIGHTS / FUSES / RELAY - Rs " in hud


def test_lighting_fault_repair_requires_cash_and_restores_all_circuits():
    faults = read("Assets/Scripts/Vehicle/VehicleLightingFaultProfile.cs")
    assert "public const int RepairPrice = 2200" in faults
    assert "wallet.TrySpendCash(RepairPrice)" in faults
    assert "headlightFuse = true" in faults
    assert "signalFuse = true" in faults
    assert "rearFuse = true" in faults
    assert "indicatorRelayHealth = 100f" in faults
    assert "failedBulbMask = 0" in faults


def test_vehicle_lights_create_visible_emissive_lens_meshes_for_all_lamp_groups():
    lighting = read("Assets/Scripts/Vehicle/VehicleLightingController.cs")
    assert "CreateVisibleLens(lamp.transform, label, color, bounds.extents.x)" in lighting
    assert "PrimitiveType.Sphere" in lighting
    assert '"_VisibleLens"' in lighting
    assert '"Universal Render Pipeline/Lit"' in lighting
    assert '"_EmissionColor"' in lighting
    assert "lampLenses" in lighting and "SetLensState(lamp, enabled)" in lighting
    assert "sharedLensMaterials" in lighting and "GetOrCreateLensMaterial" in lighting
    assert "renderer.sharedMaterial = material" in lighting
    assert "renderer.enabled = enabled" in lighting
    assert "Destroy(material)" in lighting


def test_vehicle_lighting_prefers_authored_per_car_lamp_anchors_with_bounds_fallback():
    lighting = read("Assets/Scripts/Vehicle/VehicleLightingController.cs")
    assert "FindAuthoredLampAnchor(string label)" in lighting
    assert "GetComponentsInChildren<Transform>(true)" in lighting
    assert "authoredAnchor != null" in lighting
    assert "lamp.transform.SetParent(authoredAnchor, false)" in lighting
    assert "bounds.extents.x" in lighting and "bounds.extents.z" in lighting
    assert "candidateKey = candidateName.Replace(\"left\", \"\").Replace(\"right\", \"\")" in lighting


def test_shared_lamp_material_emission_does_not_cross_dim_other_active_indicators():
    lighting = read("Assets/Scripts/Vehicle/VehicleLightingController.cs")
    set_state = lighting[lighting.index("private void SetLensState(Light lamp"):lighting.index("private void SetLensState(Light[] lamps")]
    assert "renderer.enabled = enabled" in set_state
    assert 'SetColor("_EmissionColor"' not in set_state
    assert 'material.SetColor("_EmissionColor", color * 1.8f)' in lighting


def test_vehicle_front_fog_lights_have_independent_mobile_toggle_and_battery_draw():
    lighting = read("Assets/Scripts/Vehicle/VehicleLightingController.cs")
    hud = read("Assets/Scripts/UI/VehicleHUD.cs")
    assert 'CreatePair("FogLight"' in lighting
    assert "public bool FogLightsOn => fogLightsOn" in lighting
    assert "ToggleFogLights()" in lighting
    assert "fogLightsOn && HasElectricalPower()" in lighting
    assert "(fogLightsOn ? 0.4f : 0f)" in lighting
    assert "lighting.FogLightsOn ? \"FOG LIGHTS ON\" : \"FOG LIGHTS\"" in hud
    assert "lighting.ToggleFogLights()" in hud


def test_automatic_headlights_follow_ambient_light_with_hysteresis_and_mobile_toggle():
    lighting = read("Assets/Scripts/Vehicle/VehicleLightingController.cs")
    hud = read("Assets/Scripts/UI/VehicleHUD.cs")
    assert "automaticHeadlightsOn" in lighting
    assert "autoHeadlightDarkThreshold = 0.22f" in lighting
    assert "autoHeadlightBrightThreshold = 0.32f" in lighting
    assert "RenderSettings.ambientLight.grayscale" in lighting
    assert "0.35f * Mathf.Clamp01(RenderSettings.sun.intensity)" in lighting
    assert "RenderSettings.sun.enabled && RenderSettings.sun.intensity > 0.5f" in lighting
    assert "ambient <= autoHeadlightDarkThreshold" in lighting
    assert "ambient >= autoHeadlightBrightThreshold" in lighting
    assert "(headlightsOn || AutomaticHeadlightsActive)" in lighting
    assert "lighting.ToggleAutomaticHeadlights()" in hud
    assert "lighting.AutomaticHeadlightsActive" in hud


def test_vehicle_has_third_high_mount_brake_light_with_brake_pressure_intensity():
    lighting = read("Assets/Scripts/Vehicle/VehicleLightingController.cs")
    assert 'CreateLamp("HighMountBrakeLight"' in lighting
    assert "SetLamp(highMountBrakeLight, braking" in lighting
    assert "float brakeLoad = vehicle != null ? Mathf.Clamp01(vehicle.BrakeInput) : 0f" in lighting
    assert "2.2f + brakeLoad * 4.8f" in lighting
    assert "2.5f + brakeLoad * 5.5f" in lighting
    assert "private void SetLamp(Light lamp, bool enabled)" in lighting


def test_high_beam_only_toggles_on_button_press_not_every_hud_repaint():
    hud = read("Assets/Scripts/UI/VehicleHUD.cs")
    block = hud[hud.index('lighting.HighBeamOn ? "HIGH BEAM"'):hud.index('lighting.FogLightsOn ? "FOG LIGHTS ON"')]
    assert 'if (GUI.Button' in block
    assert 'lighting.ToggleHighBeam();' in block
    assert block.index('lighting.ToggleHighBeam();') > block.index('if (GUI.Button')
    assert 'if (GUI.Button' not in block[block.index('lighting.ToggleHighBeam();'):]

def test_rear_fog_lamp_and_weather_visibility_adaptation():
    lighting = read("Assets/Scripts/Vehicle/VehicleLightingController.cs")
    hud = read("Assets/Scripts/UI/VehicleHUD.cs")
    assert 'CreateLamp("RearFogLight"' in lighting
    assert "public void ToggleRearFogLight()" in lighting
    assert "rearFogLightOn && HasElectricalPower()" in lighting
    assert "private float GetWeatherVisibilityFactor()" in lighting
    assert "RenderSettings.fogMode == FogMode.Linear" in lighting
    assert "RenderSettings.fogDensity * densityScale" in lighting
    assert "headlights[i].range = (highBeamOn ? 58f : 38f) * visibility" in lighting
    assert "lighting.ToggleRearFogLight()" in hud


def test_mobile_lighting_controls_keep_rear_fog_button_inside_screen_bounds():
    hud = read("Assets/Scripts/UI/VehicleHUD.cs")
    assert 'new Rect(204f, Screen.height - 160f, 92f, 30f), lighting.HighBeamOn' in hud
    assert 'new Rect(204f, Screen.height - 124f, 92f, 30f), lighting.FogLightsOn' in hud
    assert 'new Rect(204f, Screen.height - 88f, 92f, 30f), lighting.AutomaticHeadlightsOn' in hud
    assert 'new Rect(204f, Screen.height - 52f, 92f, 30f), lighting.RearFogLightOn' in hud



def test_all_paid_workshop_services_write_receipts_only_after_success():
    workshop = read("Assets/Scripts/World/VehicleWorkshopService.cs")
    expected = {
        "TryRepairVehicle": "Body repair",
        "TryReplaceTyresVehicle": "Tyre replacement",
        "TryChangeOil": "Engine oil change",
        "TryServiceCoolingSystem": "Radiator / coolant service",
        "TryJumpStartBattery": "Battery jump start",
        "TryRepairLightingFaults": "Lighting and fuse repair",
        "TryRepairElectricalSystem": "Alternator and wiring repair",
        "TryReplaceBattery": "Battery replacement",
        "TryFullServiceVehicle": "Full vehicle service",
    }
    for method, receipt in expected.items():
        start = workshop.index("public bool " + method)
        end = workshop.find("\n        public ", start + 12)
        if end < 0:
            end = workshop.find("\n        private ", start + 12)
        if end < 0:
            end = workshop.index("\n    }", start)
        body = workshop[start:end]
        assert receipt in body
        assert "RecordService(" in body
        assert "if (!" in body
        assert body.index("if (!") < body.index("RecordService(")
    assert "VehicleServiceLedger.Record(serviceName, target.VehicleId, service, amount)" in workshop


def test_workshop_receipts_capture_vehicle_workshop_service_name_and_paid_amount():
    workshop = read("Assets/Scripts/World/VehicleWorkshopService.cs")
    assert "RecordService(VehicleConditionController target, string service, int amount)" in workshop
    assert "VehicleServiceLedger.Record(serviceName, target.VehicleId, service, amount)" in workshop
    assert "int amount = target.RepairQuote() + target.TyreQuote()" in workshop
    assert "VehicleEngineController.BatteryReplacementPrice" in workshop
    assert "VehicleLightingFaultProfile.RepairPrice" in workshop



def test_onfoot_parked_vehicle_supports_oil_and_cooling_services():
    foot = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    workshop = read("Assets/Scripts/World/VehicleWorkshopService.cs")
    assert "TryChangeOilVehicle(parkedVehicleCondition, wallet)" in foot
    assert "TryServiceCoolingSystemVehicle(parkedVehicleCondition, wallet)" in foot
    assert "parkedVehicleCondition.NeedsOilService" in foot
    assert "parkedVehicleCondition.NeedsCoolingService" in foot
    assert "public bool TryChangeOilVehicle(VehicleConditionController target" in workshop
    assert "public bool TryServiceCoolingSystemVehicle(VehicleConditionController target" in workshop


def test_onfoot_full_service_quote_and_eligibility_include_all_maintenance():
    foot = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    assert "parkedVehicleCondition.OilChangeQuote() + parkedVehicleCondition.CoolingSystemQuote()" in foot
    assert "parkedVehicleCondition.NeedsOilService || parkedVehicleCondition.NeedsCoolingService" in foot
    assert "TryFullServiceVehicle(parkedVehicleCondition, wallet)" in foot


def test_service_history_shows_three_latest_receipts_and_workshop_names_in_both_huds():
    for path in ["Assets/Scripts/UI/RoadsideInteractionHUD.cs",
                 "Assets/Scripts/World/PlayerOnFootServiceHUD.cs"]:
        hud = read(path)
        assert "Mathf.Min(3, VehicleServiceLedger.Count)" in hud
        assert "VehicleServiceLedger.Recent(serviceIndex)" in hud
        assert "serviceReceipt.workshopName" in hud
        assert "serviceReceipt.serviceType" in hud


def test_onfoot_workshop_supports_battery_electrical_and_lighting_repairs():
    workshop = read("Assets/Scripts/World/VehicleWorkshopService.cs")
    foot = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    for method in ["TryJumpStartBatteryVehicle", "TryRepairLightingFaultsVehicle",
                   "TryRepairElectricalSystemVehicle", "TryReplaceBatteryVehicle"]:
        assert "public bool " + method in workshop
        assert "workshop." + method + "(parkedVehicleCondition, wallet)" in foot
    assert "parkedEngine.BatteryChargePercent" in foot
    assert "parkedEngine.AlternatorHealth" in foot
    assert "parkedEngine.WiringHealth" in foot
    assert "parkedLighting.HasFault" in foot


def test_target_specific_electrical_services_record_correct_vehicle_receipts():
    workshop = read("Assets/Scripts/World/VehicleWorkshopService.cs")
    checks = {
        "TryJumpStartBatteryVehicle": '"Battery jump start", VehicleEngineController.JumpStartPrice',
        "TryRepairLightingFaultsVehicle": '"Lighting and fuse repair", VehicleLightingFaultProfile.RepairPrice',
        "TryRepairElectricalSystemVehicle": '"Alternator and wiring repair", VehicleEngineController.ElectricalRepairPrice',
        "TryReplaceBatteryVehicle": '"Battery replacement", VehicleEngineController.BatteryReplacementPrice',
    }
    for method, receipt in checks.items():
        start = workshop.index("public bool " + method)
        end = workshop.find("\n        public ", start + 12)
        if end < 0: end = workshop.find("\n        private ", start + 12)
        body = workshop[start:end]
        assert receipt in body
        assert "RecordService(target" in body


def test_successful_shop_purchase_writes_persistent_bounded_receipt():
    shop = read("Assets/Scripts/World/RoadsideShop.cs")
    ledger = read("Assets/Scripts/World/ShopPurchaseLedger.cs")
    assert "ShopPurchaseLedger.Record(shopName, product.itemId, product.displayName, product.price)" in shop
    assert shop.index("inventory.Add(product.itemId, 1)") < shop.index("ShopPurchaseLedger.Record")
    assert "MaximumReceipts = 50" in ledger
    assert "PlayerPrefs.SetString(StorageKey, JsonUtility.ToJson(Store))" in ledger
    assert "public static ShopPurchaseReceipt Recent(int newestFirstIndex)" in ledger


def test_onfoot_shop_panel_displays_recent_purchase_receipts():
    hud = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    assert "ShopPurchaseLedger.Count" in hud
    assert "ShopPurchaseLedger.TotalSpent" in hud
    assert "ShopPurchaseLedger.Recent(purchaseIndex)" in hud
    assert "purchase.shopName" in hud
    assert "purchase.itemName" in hud


def test_player_inventory_can_consume_owned_items_without_negative_stock():
    shop = read("Assets/Scripts/World/RoadsideShop.cs")
    assert "public bool TryRemove(string itemId, int quantity)" in shop
    assert "Count(itemId) < quantity" in shop
    assert "PlayerPrefs.SetInt(KeyPrefix + itemId, Count(itemId) - quantity)" in shop


def test_shop_food_and_water_restore_persistent_player_needs():
    needs = read("Assets/Scripts/World/PlayerNeedsController.cs")
    hud = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    assert "TryEatSnack(PlayerRoadsideInventory inventory)" in needs
    assert "TryDrinkWater(PlayerRoadsideInventory inventory)" in needs
    assert 'inventory.TryRemove("snack_pack", 1)' in needs
    assert 'inventory.TryRemove("water_bottle", 1)' in needs
    assert "hungerDrainPerMinute" in needs and "thirstDrainPerMinute" in needs
    assert "PlayerPrefs.SetFloat(HungerKey, Hunger)" in needs
    assert "PlayerPrefs.SetFloat(ThirstKey, Thirst)" in needs
    assert "needs.TryDrinkWater(inventory)" in hud
    assert "needs.TryEatSnack(inventory)" in hud


def test_first_aid_kit_is_stocked_and_consumed_for_player_injury():
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    medical = read("Assets/Scripts/World/PlayerMedicalProfile.cs")
    hud = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    assert 'itemId = "first_aid_kit"' in builder
    assert "TryUseFirstAidKit(PlayerRoadsideInventory inventory)" in medical
    assert 'inventory.TryRemove("first_aid_kit", 1)' in medical
    assert "health = Mathf.Min(100, health + 20)" in medical
    assert "injurySeverity = Mathf.Max(0, injurySeverity - 15)" in medical
    assert "medical.TryUseFirstAidKit(inventory)" in hud
    assert "!medical.IsHospitalized" in medical


def test_basic_toolkit_is_consumed_only_for_successful_parked_vehicle_repair():
    inventory = read("Assets/Scripts/World/RoadsideShop.cs")
    condition = read("Assets/Scripts/World/VehicleConditionController.cs")
    hud = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    assert "public bool TryRemove(string itemId, int quantity)" in inventory
    assert "if (current < quantity) return false;" in inventory
    assert 'inventory.TryRemove("basic_toolkit", 1)' in condition
    assert "bodyHealth = Mathf.Min(100f, bodyHealth + 15f);" in condition
    assert "tyreHealth = Mathf.Min(100f, tyreHealth + 10f);" in condition
    assert "workshop.CanServiceVehicle(parkedVehicleCondition)" in hud
    assert "USE BASIC TOOLKIT - BODY +15 / TYRES +10" in hud


def test_basic_toolkit_field_repair_is_available_beside_stopped_car_without_workshop():
    hud = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    exit_controller = read("Assets/Scripts/World/PlayerVehicleExitController.cs")
    assert "Transform playerVehicleRoot" in hud
    assert "nearbyVehicle.SpeedKph <= 2f" in hud
    assert "Vector3.Distance(transform.position, playerVehicleRoot.position) <= 5f" in hud
    assert "GetComponent<VehicleConditionController>(), transform);" in exit_controller
    assert "ROADSIDE FIELD REPAIR" in hud


def test_vehicle_breakdown_detects_fuel_engine_battery_tyres_body_and_overheat():
    recovery = read("Assets/Scripts/World/VehicleRoadsideRecovery.cs")
    for token in ['"OUT OF FUEL"', '"ENGINE STALLED"', '"BATTERY DEAD"',
                  '"TYRE FAILURE"', '"CRITICAL BODY DAMAGE"', '"ENGINE OVERHEATED"']:
        assert token in recovery
    assert "fuel.HasFuel" in recovery
    assert "engine.State == VehicleEngineState.Stalled" in recovery
    assert "condition.HasPuncture" in recovery
    assert "condition.EngineTemperatureC >= 120f" in recovery


def test_tow_recovery_requires_scene_authored_safe_point_and_stopped_broken_vehicle():
    recovery = read("Assets/Scripts/World/VehicleRoadsideRecovery.cs")
    assert "safeRecoveryPoint == null" in recovery
    assert "IsBreakdown" in recovery
    assert "vehicle.SpeedKph <= Mathf.Max(0f, stoppedSpeedKph)" in recovery
    assert "ConfigureRecoveryPoint(Transform point)" in recovery
    assert "NO SAFE TOW DESTINATION CONFIGURED" in recovery


def test_tow_recovery_charges_only_on_success_and_resets_vehicle_motion():
    recovery = read("Assets/Scripts/World/VehicleRoadsideRecovery.cs")
    assert "DefaultRecoveryFee = 2500" in recovery
    assert "if (!CanRequestRecovery(wallet)) return false;" in recovery
    assert "if (!wallet.TrySpendCash(RecoveryFee)) return false;" in recovery
    assert "body.velocity = Vector3.zero;" in recovery
    assert "body.angularVelocity = Vector3.zero;" in recovery
    assert "body.position = destination;" in recovery
    assert "recoveryCompleted = true;" in recovery


def test_player_vehicle_has_recovery_component_and_onfoot_hud_exposes_tow_call():
    vehicle = read("Assets/Scripts/Vehicle/ArcadeVehicleController.cs")
    hud = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    assert "AddComponent<VehicleRoadsideRecovery>()" in vehicle
    assert "GetComponent<VehicleRoadsideRecovery>()" in hud
    assert "CALL TOW TRUCK - Rs " in hud
    assert "Vector3.Distance(transform.position, playerVehicleRoot.position) <= 8f" in hud
    assert "recovery.TryRequestRecovery(wallet)" in hud


def test_all_city_builds_generate_three_safe_authored_tow_bays():
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    point = read("Assets/Scripts/World/VehicleRecoveryPoint.cs")
    assert "BuildVehicleRecoveryPoints(city);" in builder
    assert "float[] roadPositions = { -city.worldSize * 0.31f, 0f, city.worldSize * 0.31f };" in builder
    assert "Roadside Recovery Bay " in builder
    assert "point.Configure(city.id + \"-recovery-\" + (i + 1), true);" in builder
    assert "IsSafeForVehiclePlacement" in point


def test_vehicle_selects_nearest_safe_authored_recovery_bay_without_fabricated_target():
    recovery = read("Assets/Scripts/World/VehicleRoadsideRecovery.cs")
    assert "FindObjectsOfType<VehicleRecoveryPoint>()" in recovery
    assert "points[i].IsSafeForVehiclePlacement" in recovery
    assert "bestDistance" in recovery
    assert "safeRecoveryPoint = points[i].transform;" in recovery
    assert "ConfigureRecoveryPoint(Transform point)" in recovery


def test_each_recovery_bay_generates_tow_truck_visual_with_winch_and_beacons():
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    beacon = read("Assets/Scripts/World/TowTruckBeaconController.cs")
    assert "BuildTowTruckDisplay(city, marker.transform, i + 1);" in builder
    for token in ("Tow Truck Chassis", "Tow Truck Cab", "Tow Truck Windscreen",
                  "Tow Truck Flatbed", "Tow Truck Wheel Lift Beam",
                  "Tow Truck Winch Mast", "Tow Truck Winch Arm",
                  "Tow Truck Cable", "Tow Truck Hook",
                  "Tow Truck Amber Beacon Left", "Tow Truck Amber Beacon Right",
                  "TowTruckBeaconController"):
        assert token in builder
    assert "leftActive = !leftActive;" in beacon
    assert "SetBeacon(leftBeacon, leftActive);" in beacon
    assert "SetBeacon(rightBeacon, !leftActive);" in beacon
    assert "EmissionId" in beacon


def test_tow_truck_visual_uses_bounded_runtime_material_updates():
    beacon = read("Assets/Scripts/World/TowTruckBeaconController.cs")
    assert "MaterialPropertyBlock" in beacon
    assert "GetPropertyBlock(block)" in beacon
    assert "SetPropertyBlock(block)" in beacon
    assert "flashInterval" in beacon
    assert "Time.time < nextToggle" in beacon


def test_tow_truck_has_configured_deck_anchor_hook_and_vehicle_loading_sequence():
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    recovery = read("Assets/Scripts/World/VehicleRoadsideRecovery.cs")
    winch = read("Assets/Scripts/World/TowTruckWinchController.cs")
    assert "TowTruckWinchController winch = truck.AddComponent<TowTruckWinchController>();" in builder
    assert "winch.Configure(hook, deck.transform);" in builder
    assert "Tow Truck Vehicle Loading Anchor" in builder
    assert "winch.BeginLoadingSequence(transform);" in recovery
    for token in ("AnimateHook(", "MoveVehicle(", "deckAnchor.position",
                  "isKinematic = true", "controller.enabled = false",
                  "controller.enabled = wasControllerEnabled",
                  "unloadPosition", "busy = false"):
        assert token in winch


def test_tow_winch_restores_vehicle_physics_and_controller_after_sequence():
    winch = read("Assets/Scripts/World/TowTruckWinchController.cs")
    assert "bool wasKinematic = targetBody != null && targetBody.isKinematic;" in winch
    assert "bool wasControllerEnabled = controller != null && controller.enabled;" in winch
    assert "targetBody.isKinematic = wasKinematic;" in winch
    assert "controller.enabled = wasControllerEnabled;" in winch
    assert "targetBody.velocity = Vector3.zero;" in winch
    assert "targetBody.angularVelocity = Vector3.zero;" in winch



def test_tow_recovery_requires_available_winch_before_spending_cash():
    recovery = read("Assets/Scripts/World/VehicleRoadsideRecovery.cs")
    winch = read("Assets/Scripts/World/TowTruckWinchController.cs")
    assert "if (winch == null || !winch.CanAcceptVehicle) return false;" in recovery
    assert recovery.index("if (winch == null || !winch.CanAcceptVehicle) return false;") < recovery.index("wallet.TrySpendCash(RecoveryFee)")
    assert "public bool CanAcceptVehicle => !busy && deckAnchor != null;" in winch
    assert "if (!winch.BeginLoadingSequence(transform)) return false;" in recovery


def test_tow_winch_restores_vehicle_state_when_component_is_disabled():
    winch = read("Assets/Scripts/World/TowTruckWinchController.cs")
    assert "private void RestoreVehicleState()" in winch
    assert "private void OnDisable()" in winch
    assert "activeBody.isKinematic = previousKinematic;" in winch
    assert "activeController.enabled = previousControllerEnabled;" in winch
    assert "busy = false;" in winch


def test_tow_dispatch_route_planner_uses_connected_road_graph_and_fails_closed():
    planner = read("Assets/Scripts/World/TowTruckRoadRoutePlanner.cs")
    assert "public static class TowTruckRoadRoutePlanner" in planner
    assert "AmbulanceRoadLink[] links" in planner
    assert "MaximumRoadLinks = 4096" in planner
    assert "MaximumEndpointSnapDistance = 45f" in planner
    assert "if (links == null || links.Length == 0 || links.Length > MaximumRoadLinks) return false;" in planner
    assert "float.IsInfinity(distances[target])" in planner
    assert "output.Clear();" in planner
    assert "routeLength += Vector3.Distance" in planner


def test_tow_dispatch_planner_never_substitutes_straight_line_for_missing_road_route():
    planner = read("Assets/Scripts/World/TowTruckRoadRoutePlanner.cs")
    assert "Vector3.Distance(start, end)" not in planner
    assert "if (float.IsInfinity(distances[target])) return false;" in planner
    assert "MaximumEndpointSnapDistance" in planner


def test_tow_truck_dispatch_follows_connected_road_path_and_uses_winch_at_arrival():
    dispatch = read("Assets/Scripts/World/TowTruckRoadDispatchController.cs")
    recovery = read("Assets/Scripts/World/VehicleRoadsideRecovery.cs")
    builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    assert "TowTruckRoadRoutePlanner.TryBuildPath" in dispatch
    assert "MoveAlongRoute();" in dispatch
    assert "winch.BeginLoadingSequence(target)" in dispatch
    assert "TowTruckRoadDispatchController" in builder
    assert "dispatch.BeginDispatch(transform)" in recovery
    assert "body.position = destination;" not in recovery


def test_tow_truck_obeys_traffic_and_waits_for_winch_before_returning():
    dispatch = read("Assets/Scripts/World/TowTruckRoadDispatchController.cs")
    assert 'status = "Tow truck waiting at red/yellow traffic signal";' in dispatch
    assert "signal.RequiresStop" in dispatch
    assert "FindTraffic(direction, out trafficHit)" in dispatch
    assert "if (winch != null && winch.IsBusy) return;" in dispatch
    assert "TowTruckRoadRoutePlanner.TryBuildPath(ResolveRoadLinks(), transform.position," in dispatch


def test_tow_recovery_validates_dispatch_before_deducting_fee():
    recovery = read("Assets/Scripts/World/VehicleRoadsideRecovery.cs")
    assert "if (!dispatch.BeginDispatch(transform)) return false;" in recovery
    assert recovery.index("if (!dispatch.BeginDispatch(transform)) return false;") < recovery.index("if (!wallet.TrySpendCash(RecoveryFee))")
    assert "dispatch.CancelDispatch(\"Tow cancelled - insufficient cash\");" in recovery


def test_tow_winch_secures_vehicle_on_flatbed_for_transport_then_unloads():
    winch = read("Assets/Scripts/World/TowTruckWinchController.cs")
    dispatch = read("Assets/Scripts/World/TowTruckRoadDispatchController.cs")
    assert "BeginLoadingForTransport" in winch
    assert "target.SetParent(deckAnchor, true);" in winch
    assert "public bool HasSecuredVehicle" in winch
    assert "public bool UnloadSecuredVehicle()" in winch
    assert "target.SetParent(originalParent, true);" in winch
    assert "winch.BeginLoadingForTransport(target)" in dispatch
    assert "winch.HasSecuredVehicle" in dispatch
    assert "winch.UnloadSecuredVehicle()" in dispatch
    assert "waitingForUnload" in dispatch


def test_tow_car_remains_kinematic_and_player_controller_disabled_while_secured():
    winch = read("Assets/Scripts/World/TowTruckWinchController.cs")
    assert "activeBody.isKinematic = true;" in winch
    assert "activeController.enabled = false;" in winch
    assert "secured = true;" in winch
    assert "RestoreVehicleState();" in winch
    assert "private void OnDisable()" in winch


def test_tow_dispatch_exposes_live_progress_and_completion_or_failure_state():
    dispatch = read("Assets/Scripts/World/TowTruckRoadDispatchController.cs")
    recovery = read("Assets/Scripts/World/VehicleRoadsideRecovery.cs")
    hud = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    assert "public float Progress01" in dispatch
    assert "public bool IsComplete => completed;" in dispatch
    assert "public bool HasFailed => failed;" in dispatch
    assert "completed = true;" in dispatch
    assert "failed = true;" in dispatch
    assert "RecoveryProgress01" in recovery
    assert "IsRecoveryInProgress" in recovery
    assert "RECOVERY PROGRESS " in hud
    assert "TOW STATUS: " in hud


def test_tow_dispatch_retries_missing_return_route_without_dropping_secured_vehicle():
    dispatch = read("Assets/Scripts/World/TowTruckRoadDispatchController.cs")
    assert "waitingForReturnRoute" in dispatch
    assert "Vehicle secured - waiting for connected return road" in dispatch
    assert "nextReturnRouteRetry = Time.time + 2f;" in dispatch
    assert "winch.HasSecuredVehicle" in dispatch


def test_failed_tow_dispatch_refunds_fee_once_and_hud_reports_failure():
    recovery = read("Assets/Scripts/World/VehicleRoadsideRecovery.cs")
    progression = read("Assets/Scripts/Progression/PlayerProgression.cs")
    hud = read("Assets/Scripts/World/PlayerOnFootServiceHUD.cs")
    assert "paidWallet.RefundCash(RecoveryFee);" in recovery
    assert "if (activeDispatch == null || !activeDispatch.HasFailed || failureRefunded) return;" in recovery
    assert "public void RefundCash(int amount)" in progression
    assert "HasRecoveryFailed" in hud
    assert "Recovery fee has been refunded" in hud


def test_city_ambulance_and_tow_road_graph_validates_all_links_and_connectivity():
    network = read("Assets/Scripts/World/AmbulanceRoadNetwork.cs")
    builder = read("Assets/Editor/PakistanAmbulanceRoadNetworkBuilder.cs")
    assert "public bool ValidateGraph(out string report" in network
    assert "link.pointA == null || link.pointB == null" in network
    assert "Road graph disconnected" in network
    assert "graphConnected = reached == nodes.Count;" in network
    assert "network.ValidateGraph(out validation)" in builder
    assert "road graph validation failed" in builder


def test_city_road_graph_validation_rejects_invalid_coordinates_and_zero_length_edges():
    network = read("Assets/Scripts/World/AmbulanceRoadNetwork.cs")
    assert "IsFinite(a)" in network and "IsFinite(b)" in network
    assert "float.IsNaN(value)" in network
    assert "float.IsInfinity(value)" in network
    assert "toleranceSquared * 0.01f" in network
    assert "invalid > 0" in network


def test_city_road_graph_validation_reports_node_and_link_counts():
    network = read("Assets/Scripts/World/AmbulanceRoadNetwork.cs")
    assert "Road graph connected: " in network
    assert "nodes.Count + \" nodes / \" + links.Length + \" links\"" in network
    assert "ValidationReport => validationReport" in network
    assert "IsGraphConnected => graphConnected" in network


def test_ambulance_and_tow_only_select_runtime_validated_connected_road_graphs():
    ambulance = read("Assets/Scripts/World/AmbulanceResponseController.cs")
    tow = read("Assets/Scripts/World/TowTruckRoadDispatchController.cs")
    for source in (ambulance, tow):
        assert "network.ValidateGraph(out validation)" in source
        assert "network.isActiveAndEnabled" in source
        assert "network.Links.Length == 0" in source
        assert "routing disabled: " in source.lower()


def test_tow_component_disable_does_not_turn_completed_delivery_into_failure():
    tow = read("Assets/Scripts/World/TowTruckRoadDispatchController.cs")
    assert "if (active) Abort(\"Tow dispatch stopped\");" in tow
    assert "completed = true;" in tow
    assert "failed = true;" in tow


def test_generated_city_road_graph_matches_city_district_road_grid_offsets():
    builder = read("Assets/Editor/PakistanAmbulanceRoadNetworkBuilder.cs")
    city_builder = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    assert "float[] offsets = { -0.23f, -0.115f, 0f, 0.115f, 0.23f };" in builder
    assert "lane * city.worldSize * 0.115f" in city_builder
    assert "PakistanAmbulanceRoadNetworkBuilder.BuildCity(city);" in city_builder
    assert "network.ValidateGraph(out validation)" in builder


def test_all_city_scenes_generate_phased_stop_line_signals_for_each_district_junction():
    builder = read("Assets/Editor/PakistanCityTrafficSignalBuilder.cs")
    city_builder = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    assert "PakistanCityTrafficSignalBuilder.BuildCity(city);" in city_builder
    assert "RoadOffsets = { -0.23f, -0.115f, 0f, 0.115f, 0.23f }" in builder
    assert "for (int x = 0; x < RoadOffsets.Length; x++)" in builder
    assert "for (int z = 0; z < RoadOffsets.Length; z++)" in builder
    assert 'BuildApproach(root.transform, city, group, "Northbound"' in builder
    assert 'BuildApproach(root.transform, city, group, "Southbound"' in builder
    assert 'BuildApproach(root.transform, city, group, "Eastbound"' in builder
    assert 'BuildApproach(root.transform, city, group, "Westbound"' in builder
    assert "signal.Configure(10f, 3f, 10f, green, yellow, red, phaseOffset);" in builder
    assert "signal.SetJunctionGroup(group);" in builder
    assert "QueryTriggerInteraction.Ignore" in read("Assets/Scripts/AI/WaypointAIDriver.cs")


def test_generated_traffic_signal_stop_lines_have_physical_colliders_and_nonblocking_lamp_meshes():
    builder = read("Assets/Editor/PakistanCityTrafficSignalBuilder.cs")
    assert "GameObject stopLine = GameObject.CreatePrimitive(PrimitiveType.Cube);" in builder
    assert "stopRenderer.enabled = false;" in builder
    assert "stopLine.AddComponent<TrafficSignalController>()" in builder
    assert "Object.DestroyImmediate(collider);" in builder
    assert "StaticEditorFlags.BatchingStatic" in builder


def test_route_progress_projection_uses_previous_chainage_to_resolve_junction_ties():
    tracker = read("Assets/Scripts/World/PakistanRouteProgressTracker.cs")
    assert "float candidateKm = Mathf.Lerp(cumulativeRoadKm[i], cumulativeRoadKm[i + 1], t);" in tracker
    assert "bool nearTie = Mathf.Abs(sqr - bestSqr) <= 0.25f;" in tracker
    assert "bool moreContinuous = Mathf.Abs(candidateKm - routeProgressKm)" in tracker
    assert "clearlyCloser || (nearTie && moreContinuous)" in tracker


def test_route_progress_rejects_non_finite_waypoint_coordinates():
    tracker = read("Assets/Scripts/World/PakistanRouteProgressTracker.cs")
    assert "private static bool IsFinite(float value)" in tracker
    assert "!IsFinite(waypoints[i].position.x)" in tracker
    assert "!IsFinite(waypoints[i].position.y)" in tracker
    assert "!IsFinite(waypoints[i].position.z)" in tracker


def test_all_city_scenes_generate_ai_traffic_loops_on_the_district_road_grid():
    builder = read("Assets/Editor/PakistanCityTrafficNetworkBuilder.cs")
    city_builder = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    assert "PakistanCityTrafficNetworkBuilder.BuildCity(city);" in city_builder
    assert "for (int x = 0; x < Offsets.Length - 1; x++)" in builder
    assert "for (int z = 0; z < Offsets.Length - 1; z++)" in builder
    assert "BuildLoop(root.transform, city, x, z, x0, x1, z0, z1, LaneOffset)" in builder
    assert "BuildLoop(root.transform, city, x, z, x0, x1, z0, z1, -LaneOffset)" in builder
    assert 'CreateSpawner(root.transform, city, prefab, forwardRoute, "Forward", x, z);' in builder
    assert 'CreateSpawner(root.transform, city, prefab, reverseOrder, "Reverse", x, z);' in builder
    assert "spawner.Configure(prefab, route, VehiclesPerLoop, true);" in builder
    assert "private const int VehiclesPerLoop = 1;" in builder
    assert "prefab.SetActive(false);" in builder


def test_procedural_traffic_vehicle_has_physics_ai_and_visual_body_without_child_colliders():
    builder = read("Assets/Editor/PakistanCityTrafficNetworkBuilder.cs")
    assert "car.AddComponent<ArcadeVehicleController>();" in builder
    assert "car.AddComponent<WaypointAIDriver>();" in builder
    assert "car.AddComponent<Rigidbody>();" in builder
    assert 'BuildPart(car.transform, "Traffic Body"' in builder
    assert 'BuildPart(car.transform, "Traffic Cabin"' in builder
    assert "Object.DestroyImmediate(collider);" in builder
    assert "spawner.Configure(prefab, route, VehiclesPerLoop, true);" in builder


def test_city_traffic_loop_spawns_mid_block_and_reverses_all_waypoints_safely():
    builder = read("Assets/Editor/PakistanCityTrafficNetworkBuilder.cs")
    assert "float xMid = (x0 + x1) * 0.5f;" in builder
    assert "float zMid = (z0 + z1) * 0.5f;" in builder
    assert "new Vector3(xMid + laneOffset, 0.72f, z0 + laneOffset)" in builder
    assert "Transform[] reverseOrder = new Transform[reverseRoute.Length];" in builder
    assert "reverseOrder[0] = reverseRoute[0];" in builder
    assert "reverseRoute[reverseRoute.Length - i]" in builder


def test_ambient_traffic_skips_player_only_vehicle_systems_and_odometer_persistence():
    controller = read("Assets/Scripts/Vehicle/ArcadeVehicleController.cs")
    builder = read("Assets/Editor/PakistanCityTrafficNetworkBuilder.cs")
    assert "bool ambientTraffic = GetComponent<TrafficVehicleProfile>() != null;" in controller
    assert "if (!ambientTraffic)" in controller
    assert "if (GetComponent<TrafficVehicleProfile>() != null) return;" in controller
    assert "car.AddComponent<TrafficVehicleProfile>();" in builder
    for player_only in (
        "VehicleLightingController", "VehicleWiperController", "VehicleMirrorController",
        "VehicleEngineAudio", "VehicleConditionController", "VehicleRoadsideRecovery",
        "VehicleSuspensionController"
    ):
        assert "GetComponent<" + player_only + ">()" in controller


def test_pedestrians_are_generated_along_both_sides_of_every_city_district_arterial():
    builder = read("Assets/Editor/PakistanPedestrianBuilder.cs")
    city_builder = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    assert "PakistanPedestrianBuilder.BuildCity(city);" in city_builder
    assert "for (int i = 0; i < RoadOffsets.Length; i++)" in builder
    assert 'BuildSidewalkRoute(root, "Vertical Road " + i + " East Sidewalk"' in builder
    assert 'BuildSidewalkRoute(root, "Vertical Road " + i + " West Sidewalk"' in builder
    assert 'BuildSidewalkRoute(root, "Horizontal Road " + i + " North Sidewalk"' in builder
    assert 'BuildSidewalkRoute(root, "Horizontal Road " + i + " South Sidewalk"' in builder
    assert "CreatePedestrian(parent, label + \" Pedestrian A\"" in builder
    assert "CreatePedestrian(parent, label + \" Pedestrian B\"" in builder


def test_every_city_junction_receives_batched_zebra_crossings():
    builder = read("Assets/Editor/PakistanCityCrosswalkBuilder.cs")
    city_builder = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    assert "PakistanCityCrosswalkBuilder.BuildCity(city);" in city_builder
    assert "for (int x = 0; x < RoadOffsets.Length; x++)" in builder
    assert "for (int z = 0; z < RoadOffsets.Length; z++)" in builder
    assert "StripesPerCrossing = 6" in builder
    assert "AddCrossing(vertices, triangles, true" in builder
    assert "AddCrossing(vertices, triangles, false" in builder
    assert "mesh.SetVertices(vertices);" in builder
    assert "mesh.SetTriangles(triangles, 0);" in builder
    assert "AddQuad(vertices, triangles" in builder


def test_city_traffic_builder_creates_two_opposing_spawners_for_each_grid_cell():
    builder = read("Assets/Editor/PakistanCityTrafficNetworkBuilder.cs")
    assert "for (int x = 0; x < Offsets.Length - 1; x++)" in builder
    assert "for (int z = 0; z < Offsets.Length - 1; z++)" in builder
    assert 'CreateSpawner(root.transform, city, prefab, forwardRoute, "Forward", x, z);' in builder
    assert 'CreateSpawner(root.transform, city, prefab, reverseOrder, "Reverse", x, z);' in builder
    assert "loops += 2;" in builder


def test_city_traffic_and_signal_builders_replace_old_generated_roots_on_regeneration():
    traffic = read("Assets/Editor/PakistanCityTrafficNetworkBuilder.cs")
    signals = read("Assets/Editor/PakistanCityTrafficSignalBuilder.cs")
    for builder in (traffic, signals):
        assert "GameObject.Find(rootName)" in builder
        assert "Object.DestroyImmediate(previous)" in builder


def test_generated_traffic_waypoints_and_crosswalks_are_aligned_to_road_surface_elevation():
    traffic = read("Assets/Editor/PakistanCityTrafficNetworkBuilder.cs")
    crosswalk = read("Assets/Editor/PakistanCityCrosswalkBuilder.cs")
    assert "0.05f, z0 + laneOffset" in traffic
    assert "0.05f, z1 + laneOffset" in traffic
    assert "0.05f, zMid + laneOffset" in traffic
    assert "0.12f" not in crosswalk
    assert "0.42f" in crosswalk


def test_all_city_junctions_generate_ai_right_of_way_conflict_zones():
    builder = read("Assets/Editor/PakistanCityJunctionBuilder.cs")
    city_builder = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    assert "PakistanCityJunctionBuilder.BuildCity(city);" in city_builder
    assert "RoadOffsets = { -0.23f, -0.115f, 0f, 0.115f, 0.23f }" in builder
    assert "for (int x = 0; x < RoadOffsets.Length; x++)" in builder
    assert "for (int z = 0; z < RoadOffsets.Length; z++)" in builder
    assert "BoxCollider volume = zone.AddComponent<BoxCollider>();" in builder
    assert "volume.isTrigger = true;" in builder
    assert "zone.AddComponent<TrafficJunctionController>()" in builder
    assert "Object.DestroyImmediate(previous)" in builder


def test_junction_arbitration_releases_disabled_vehicles_and_ages_waiting_priority():
    junction = read("Assets/Scripts/AI/TrafficJunctionController.cs")
    assert "driver.SetJunctionPermission(false);" in junction
    assert "activeVehicle.SetJunctionPermission(true);" in junction
    assert "priorityAgingPerSecond" in junction
    assert "candidate.JunctionPriority +" in junction
    assert "overlapCounts.Remove" in junction
    assert "private void OnDisable()" in junction


def test_pedestrians_yield_to_approaching_vehicle_and_ignore_their_own_visual_colliders():
    pedestrian = read("Assets/Scripts/World/PedestrianWalker.cs")
    assert "Physics.OverlapSphereNonAlloc" in pedestrian
    assert "vehicle.SpeedKph < 4f" in pedestrian
    assert "Vector3.Dot(velocity.normalized, toPedestrian.normalized)" in pedestrian
    assert "private void AlignToGround()" in pedestrian
    assert "GetComponentInParent<ArcadeVehicleController>() != null" in pedestrian


def test_pedestrian_walker_clamps_non_finite_movement_and_detection_settings():
    pedestrian = read("Assets/Scripts/World/PedestrianWalker.cs")
    assert "private static float SafeRange(float value" in pedestrian
    assert "private void Awake() { NormalizeSettings(); }" in pedestrian
    assert "private void OnValidate() { NormalizeSettings(); }" in pedestrian
    assert "vehicleClearHoldSeconds = SafeRange" in pedestrian
    assert "obstacleDetectionDistance = SafeRange" in pedestrian
    assert "groundCheckDistance = SafeRange" in pedestrian
    assert "walkSpeed = SafeRange(speed, 1.25f, 0.4f, 2.2f);" in pedestrian
    assert "startAlongRoute = SafeRange(startAlongRoute, 0.5f, 0f, 1f);" in pedestrian


def test_pooled_ai_driver_resets_junction_permission_and_controls_on_disable():
    driver = read("Assets/Scripts/AI/WaypointAIDriver.cs")
    assert "private void OnDisable()" in driver
    assert "junctionAllowed = true;" in driver
    assert "if (vehicle != null) vehicle.ClearInputs();" in driver
    assert "stuckTimer = 0f;" in driver
    assert "reverseRecoveryTimer = 0f;" in driver
    assert "public void Configure(Transform[] route, bool shouldLoop = true)" in driver


def test_ai_traffic_hard_stops_for_pedestrians_in_forward_vehicle_path():
    driver = read("Assets/Scripts/AI/WaypointAIDriver.cs")
    assert "out bool pedestrianAhead" in driver
    assert "out pedestrianAhead);" in driver
    assert "if (pedestrianAhead)" in driver
    assert "vehicle.SetThrottle(0f);" in driver
    assert "vehicle.SetBrake(1f);" in driver
    assert "hitCollider.GetComponentInParent<PedestrianWalker>() != null" in driver
    assert "never an obstacle to overtake or steer around" in driver


def test_pedestrian_detection_is_checked_before_ai_obstacle_lane_change():
    driver = read("Assets/Scripts/AI/WaypointAIDriver.cs")
    pedestrian_check = driver.index("if (pedestrianAhead)")
    obstacle_lane_change = driver.index("if (obstacleDistance >= 0f)")
    assert pedestrian_check < obstacle_lane_change
    assert "ScanForward(out signal, out obstacleDistance, out obstacleSteering, out pedestrianAhead);" in driver


def test_waypoint_ai_driver_has_single_disable_handler_with_pool_state_cleanup():
    driver = read("Assets/Scripts/AI/WaypointAIDriver.cs")
    assert driver.count("private void OnDisable()") == 1
    assert "junctionAllowed = true;" in driver
    assert "stuckTimer = 0f;" in driver
    assert "reverseRecoveryTimer = 0f;" in driver
    assert "if (vehicle != null) vehicle.ClearInputs();" in driver


def test_sahiwal_makkah_auto_flagship_has_negotiation_staff_and_fitting_flow():
    builder = read("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
    runtime = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    service_builder = read("Assets/Editor/PakistanRoadsideServiceBuilder.cs")
    assert 'if (city.id == "sahiwal") PakistanMakkahAutoDecorationBuilder.BuildSahiwal();' in service_builder
    assert "MAKKAH AUTO - Railway Road Flagship Decoration Centre" in builder
    for role in ["Owner - Mirza Maqsood (Dari wale uncle)", "Owner ka beta - Mahad", "Shop worker - age 25 - thora heavy", "Hamza - slim fitter - normal beard", "Ahmar - average fitter - dense rocky metal beard"]:
        assert role in builder
    assert "RATE FIX KARO" in runtime
    assert "RATE ACCEPT KARO AUR FITTING START" in runtime
    assert "TrySpendCash(agreedTotal)" in runtime
    assert "DateTime.UtcNow.AddSeconds(12).Ticks" in runtime
    assert "PendingFinishKey" in runtime
    assert "AddNpcNameplate(person.transform, label, age)" in builder
    assert "NPC Nameplate - " in builder
    assert "MakkahAutoNpcNameplate" in builder
    assert "text.text = displayName" in builder
    for name in ("displayName = \"Mirza Maqsood\"", "displayName = \"Mahad\"",
                 "displayName = \"Shop Worker\"", "displayName = \"Hamza\"",
                 "displayName = \"Ahmar\""):
        assert name in builder


def test_makkah_auto_fitting_installs_and_persists_decoration_on_the_player_car():
    shop = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    assert "nearbyVehicleRoot" in shop
    assert "ApplyDecoration(fittingVehicleRoot, fittingVehicleId, selectedJob)" in shop
    assert "PSR_MakkahAuto_Installed_" in shop
    assert "RestoreInstalledDecoration(vehicleRoot, nearbyVehicleId)" in shop
    assert "Makkah Auto Installed Decoration " in shop
    for token in ("Front LED Accent", "Seat Cover Accent Left", "HD Infotainment Display",
                  "Cabin Ambient Left Strip", "Sport Rear Spoiler"):
        assert token in shop
    assert 'ShopPurchaseLedger.Record("Makkah Auto - Railway Road"' in shop
    assert "ShopPurchaseLedger.Recent(0)" in shop


def test_makkah_auto_refuses_to_start_fitting_without_a_vehicle_and_charges_once():
    shop = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    assert 'if (nearbyVehicleRoot == null) status = "Pehle apni car' in shop
    assert "progression.TrySpendCash(agreedTotal)" in shop
    assert "fitting = true;" in shop
    assert "fittingVehicleRoot = nearbyVehicleRoot;" in shop


def test_makkah_auto_paid_fitting_job_survives_app_restart_without_losing_payment():
    shop = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    for key in ("PendingJobKey", "PendingVehicleKey", "PendingFinishKey", "PendingAmountKey"):
        assert key in shop
    assert "DateTime.UtcNow.Ticks < fittingEndsAtUtcTicks" in shop
    assert "CompleteFitting();" in shop
    assert "PlayerPrefs.DeleteKey(PendingAmountKey)" in shop
    assert "PlayerPrefs.SetInt(InstalledKey(vehicleId, job), 1)" in shop


def test_makkah_auto_restart_timer_rejects_corrupt_utc_ticks_safely():
    shop = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    assert "using System;" in shop
    assert "finishTicks <= DateTime.MaxValue.Ticks" in shop
    assert "Invalid pending fitting record safely reset." in shop
    assert "PlayerPrefs.DeleteKey(PendingAmountKey);" in shop


def test_makkah_auto_fitters_animate_only_during_paid_fitting():
    animation = read("Assets/Scripts/World/MakkahAutoFitterAnimation.cs")
    shop = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    builder = read("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
    assert "SetWorking(bool value)" in animation
    assert "Mathf.Sin(phase)" in animation
    assert 'label.Contains("fitter")' in builder
    assert "SetFittersWorking(true)" in shop
    assert "SetFittersWorking(false)" in shop
    assert "Hamza aur Ahmar ne fitting start kar di." in shop


def test_makkah_auto_allows_rate_negotiation_with_owner_or_son():
    shop = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    assert "MIRZA MAQSOOD SE RATE KARO" in shop
    assert "MAHAD SE RATE KARO" in shop
    assert 'ApplyNegotiation("Mirza Maqsood")' in shop
    assert 'ApplyNegotiation("Mahad")' in shop
    assert "MAZID NEGOTIATION" in shop
    assert "negotiationStep < 3" in shop
    assert "private void ApplyNegotiation(string negotiator)" in shop
    assert "negotiationStep >= 3" in shop
    assert "agreedTotal = Mathf.Max(chosen.parts, chosen.parts + chosen.labour - discount);" in shop
    assert "Parts cost se kam rate nahi hoga." in shop


def test_makkah_auto_receipt_count_is_shop_specific_not_global():
    ledger = read("Assets/Scripts/World/ShopPurchaseLedger.cs")
    shop = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    assert "CountForShop(string shopName)" in ledger
    assert "string.Equals(Store.receipts[i].shopName, shopName, StringComparison.Ordinal)" in ledger
    assert 'ShopPurchaseLedger.CountForShop("Makkah Auto - Railway Road")' in shop



def test_makkah_auto_flagship_workshop_has_tooling_and_customer_service_details():
    builder = read("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
    runtime = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    for prop in ("Mechanic workbench", "Tool trolley body", "Hydraulic floor jack base",
                 "Tyre display rack", "LED fitting inspection lamp", "Android panel demo screen",
                 "Seat cover sample stand", "Parts storage shelf", "Workshop safety floor marking"):
        assert prop in builder
    assert "BuildWorkshopEquipment(root.transform);" in builder
    assert "SHOP WORKER SE PARTS KI DETAIL LO" in runtime
    assert "HAMZA AUR AHMAR SE FITTING STATUS" in runtime
    assert "private void ApplyNegotiation(string negotiator)" in runtime
    assert "agreedTotal = Mathf.Max(chosen.parts, chosen.parts + chosen.labour - discount);" in runtime


def test_makkah_auto_trigger_tracks_all_actor_colliders_before_closing_shop_ui():
    shop = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    assert "HashSet<int> nearbyActorColliderIds" in shop
    assert "nearbyActorColliderIds.Add(other.GetInstanceID());" in shop
    assert "nearbyActorColliderIds.Remove(other.GetInstanceID());" in shop
    assert "if (nearbyActorColliderIds.Count == 0)" in shop
    assert "progression = null;" in shop


def test_makkah_auto_requires_car_inside_marked_fitting_bay_before_payment():
    shop = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    assert "private bool IsVehicleInFittingBay()" in shop
    assert "transform.InverseTransformPoint(nearbyVehicleRoot.position)" in shop
    assert "localPosition.x >= -0.5f && localPosition.x <= 12.5f" in shop
    assert "localPosition.z >= 6f && localPosition.z <= 14f" in shop
    assert 'else if (!IsVehicleInFittingBay()) status = "Car ko fitting bay ke yellow floor marks ke andar park karein.";\n                    else if (progression == null)' in shop


def test_makkah_auto_customer_panel_is_scrollable_and_responsive_to_landscape_height():
    shop = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    assert "Mathf.Min(470f, Screen.height * 0.82f)" in shop
    assert "GUILayout.BeginScrollView(uiScrollPosition)" in shop
    assert "GUILayout.EndScrollView();" in shop


def test_makkah_auto_fitting_bay_has_visible_parking_boundaries_and_wheel_stops():
    builder = read("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
    for prop in ("Fitting bay left yellow boundary", "Fitting bay right yellow boundary",
                 "Fitting bay entrance line", "Fitting bay rear line",
                 "Left wheel stop", "Right wheel stop", "PARK CAR HERE bay sign"):
        assert prop in builder


def test_makkah_auto_uses_user_confirmed_owner_and_son_names():
    builder = read("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
    shop = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    assert "Owner - Mirza Maqsood (Dari wale uncle)" in builder
    assert "Owner ka beta - Mahad" in builder
    assert "MIRZA MAQSOOD SE RATE KARO" in shop
    assert "MAHAD SE RATE KARO" in shop
    assert 'ApplyNegotiation("Mirza Maqsood")' in shop
    assert 'ApplyNegotiation("Mahad")' in shop


def test_makkah_auto_npc_ages_and_distinct_beard_styles_are_authored():
    builder = read("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
    assert '"Owner - Mirza Maqsood (Dari wale uncle)", 50, "owner-dari"' in builder
    assert '"Owner ka beta - Mahad", 22, "none"' in builder
    assert '"Shop worker - age 25 - thora heavy", 25, "none"' in builder
    assert '"Hamza - slim fitter - normal beard", 28, "normal"' in builder
    assert '"Ahmar - average fitter - dense rocky metal beard", 25, "rocky-metal"' in builder
    assert "Mirza Maqsood - mature full Dari" in builder
    assert "Hamza - normal natural Dari" in builder
    assert "Ahmar - dense rocky metal Dari" in builder
    assert "Rocky beard texture left" in builder
    assert 'age > 0 ? " - Age " + age : " - Age not specified"' in builder



def test_makkah_auto_staff_dialogue_is_role_specific_for_all_five_npcs():
    shop = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    assert "private void ShowStaffDialogue(string staffRole)" in shop
    for role in ('"owner"', '"son"', '"worker"', '"hamza"', '"ahmar"'):
        assert 'case ' + role + ':' in shop
    for token in ("Mirza Maqsood:", "Mahad:", "Shop worker:", "Hamza:", "Ahmar:"):
        assert token in shop
    for button in ("MIRZA MAQSOOD SE BAAT KAREIN", "MAHAD SE UPGRADE GUIDE LEIN",
                   "SHOP WORKER SE PARTS KI DETAIL LO", "HAMZA SE WIRING DETAIL LO",
                   "AHMAR SE FINISHING DETAIL LO"):
        assert button in shop
    assert 'ShowStaffDialogue("owner")' in shop
    assert 'ShowStaffDialogue("son")' in shop
    assert 'ShowStaffDialogue("worker")' in shop
    assert 'ShowStaffDialogue("hamza")' in shop
    assert 'ShowStaffDialogue("ahmar")' in shop


def test_makkah_auto_fitter_tools_are_attached_after_arms_and_toggled_with_work():
    builder = read("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
    animation = read("Assets/Scripts/World/MakkahAutoFitterAnimation.cs")
    create_person = builder[builder.index("private static void CreatePerson"):builder.index("private static void AddNpcNameplate")]
    assert create_person.index('AddFitterTool(arm.transform') < create_person.index('person.AddComponent<PakistanStreetRacing.MakkahAutoFitterAnimation>()')
    assert 'AddFitterTool(arm.transform, armIndex++ == 0 ? "Spanner" : "Screwdriver")' in create_person
    assert 'private static GameObject AddPart(' in builder
    assert 'return part;' in builder
    assert 'part.name.StartsWith("Fitter Tool -", System.StringComparison.Ordinal)' in animation
    assert 'handTools[i].SetActive(working)' in animation
    assert 'leftArm.localRotation = leftRest' in animation
    assert 'rightArm.localRotation = rightRest' in animation
    assert 'SetFittersWorking(true)' in read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    assert 'SetFittersWorking(false)' in read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")


def test_makkah_auto_opens_dialogue_only_for_the_nearest_staff_npc():
    shop = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    builder = read("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
    identity = read("Assets/Scripts/World/MakkahAutoNpcIdentity.cs")
    assert "private Transform nearbyActorRoot;" in shop
    assert "private MakkahAutoNpcIdentity nearestNpc;" in shop
    assert "private const float NpcInteractionRange = 3.5f;" in shop
    assert "private void RefreshNearestNpc()" in shop
    assert "Vector3.Distance(nearbyActorRoot.position, candidate.transform.position)" in shop
    assert "ShowStaffDialogue(nearestNpc.role)" in shop
    assert "MakkahAutoNpcIdentity identity = person.AddComponent" in builder
    assert "identity.Configure(role, displayName, age);" in builder
    assert "public void Configure(string npcRole, string npcDisplayName, int npcAge)" in identity
    assert "AHMAR SE FINISHING DETAIL LO" not in shop


def test_makkah_auto_staff_have_idle_patrol_and_attention_behaviour():
    builder = read("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
    behaviour = read("Assets/Scripts/World/MakkahAutoNpcBehaviour.cs")
    shop = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    assert "MakkahAutoNpcBehaviour behaviour = person.AddComponent" in builder
    assert "behaviour.Configure(!label.Contains(\"fitter\"), label.Contains(\"fitter\"));" in builder
    assert "private const float PatrolRadius = 0.42f;" in behaviour
    assert "private const float PatrolSpeed = 0.32f;" in behaviour
    assert "public void SetInteractionFocus(Transform target)" in behaviour
    assert "Quaternion.Slerp(transform.rotation, targetRotation" in behaviour
    assert "legs[i].localRotation" in behaviour
    assert "behaviour.SetInteractionFocus(candidate == nearestNpc ? nearbyActorRoot : null)" in shop


def test_makkah_auto_nearest_npc_refresh_has_no_duplicate_local_declaration():
    shop = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    method = shop.split("private void RefreshNearestNpc()", 1)[1].split("private void CompleteFitting()", 1)[0]
    assert method.count("MakkahAutoNpcIdentity[] candidates =") == 1


def test_makkah_auto_generates_visible_customer_queue_and_customer_cars():
    queue = read("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    builder = read("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
    for token in ("Customer - Ali", "Customer - Bilal", "Customer - Usman",
                  "Customer Car - Sedan", "Customer Car - Hatchback", "Customer Car - SUV",
                  "Customer Queue Parking Bay", "WAITING", "CreateCustomerCar"):
        assert token in queue
    assert "AddComponent<PakistanStreetRacing.MakkahAutoCustomerQueue>()" in builder


def test_makkah_auto_customer_order_negotiation_fitting_delivery_and_reviews():
    queue = read("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    for token in ("customerState", "NEGOTIATE RATE", "ACCEPT ORDER & START FITTING",
                  "DELIVER CAR & RECEIVE REVIEW", "READY FOR DELIVERY",
                  "PSR_MakkahAuto_CustomerReputation", "PSR_MakkahAuto_CustomerJobs",
                  "serviceRemaining", "FindPlayer"):
        assert token in queue


def test_makkah_auto_customer_orders_persist_and_decorate_customer_cars():
    queue = read("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    for token in ("SaveCustomer(int index)", "RestoreCustomer(int index)", "FinishUtc",
                  "ApplyCustomerDecoration(int index)", "Customer Decoration Package",
                  "PSR_MakkahAuto_CustomerRevenue", "Customer service revenue"):
        assert token in queue
    assert "DateTimeKind.Utc" in queue
    assert "DELIVER CAR & RECEIVE REVIEW" in queue


def test_sahiwal_has_large_persistent_player_owned_luxury_home():
    builder = read("Assets/Editor/PakistanPlayerHomeBuilder.cs")
    runtime = read("Assets/Scripts/World/PakistanPlayerHome.cs")
    city_builder = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    for token in ("Grand House Main Structure", "Garage Bay" , "Swimming Pool",
                  "Grand Driveway", "Boundary Wall Front", "Estate Main Gate",
                  "Player Home Interaction Zone", "BuildSahiwal"):
        assert token in builder
    assert "PakistanPlayerHome" in runtime
    assert "PSR_PlayerHome_Visits" in runtime
    assert 'if (city.id == \"sahiwal\") PakistanPlayerHomeBuilder.BuildSahiwal();' in city_builder


def test_player_luxury_home_has_furnished_ground_and_upper_floor_rooms():
    builder = read("Assets/Editor/PakistanPlayerHomeBuilder.cs")
    runtime = read("Assets/Scripts/World/PakistanPlayerHome.cs")
    for feature in ("BuildHouseWalls", "BuildLuxuryInteriors", "Lounge Sofa",
                    "Lounge Television", "Dining Table", "Kitchen Island",
                    "Master Bedroom Bed Base", "Gaming Desk", "Gym Treadmill",
                    "Home Bathroom Shower", "Swimming Pool", "Garage Bay"):
        assert feature in builder
    assert "EXPLORE HOUSE ROOMS" in runtime
    assert "HOUSE DIRECTORY" in runtime
    assert "private bool roomMenuOpen" in runtime


def test_player_home_has_walkable_stairwell_door_gaps_and_physical_colliders():
    builder = read("Assets/Editor/PakistanPlayerHomeBuilder.cs")
    assert "BuildStaircase(root, plot)" in builder
    assert "Grand Stair Tread" in builder
    assert "Stair Upper Landing" in builder
    assert "Upper Floor Front Landing Slab" in builder
    assert "Upper Floor Rear Slab" in builder
    assert "Interior Partition A Front" in builder
    assert "Interior Partition A Rear" in builder
    assert "Interior Partition B Front" in builder
    assert "Interior Partition B Rear" in builder
    assert "Keep primitive colliders" in builder
    assert "Object.DestroyImmediate(collider)" not in builder


def test_player_home_main_gate_animates_and_restores_saved_state():
    builder = read("Assets/Editor/PakistanPlayerHomeBuilder.cs")
    home = read("Assets/Scripts/World/PakistanPlayerHome.cs")
    gate = read("Assets/Scripts/World/PakistanPlayerHomeGate.cs")
    assert "GameObject mainGate = BuildPart" in builder
    assert "mainGate.AddComponent<PakistanPlayerHomeGate>()" in builder
    assert "private static GameObject BuildPart" in builder
    assert "return part;" in builder
    assert "gateController.SetOpen(gateOpen, true)" in home
    assert "gateController.SetOpen(gateOpen)" in home
    assert "Vector3.MoveTowards" in gate
    assert "slideDistance" in gate


def test_player_estate_driveway_has_opening_and_gate_collider_releases():
    builder = read("Assets/Editor/PakistanPlayerHomeBuilder.cs")
    gate = read("Assets/Scripts/World/PakistanPlayerHomeGate.cs")
    assert "Boundary Wall Front Left" in builder
    assert "Boundary Wall Front Right" in builder
    assert "gateCollider.enabled = !open" in gate
    assert "slideDistance" in gate


def test_player_home_has_owned_car_collection_display_bays_and_garage_browsing():
    builder = read("Assets/Editor/PakistanPlayerHomeBuilder.cs")
    garage = read("Assets/Scripts/World/PakistanPlayerHomeGarage.cs")
    home = read("Assets/Scripts/World/PakistanPlayerHome.cs")
    for token in ("Collection Parking Pad", "Player Collection Display Slot",
                  "Player Home Car Collection", "homeGarage.Configure(collectionSlots)"):
        assert token in builder
    for token in ("GarageCatalog.VehicleCount", "garage.IsOwned(i)",
                  "RefreshCollectionDisplay()", "ProceduralCarVisual",
                  "OwnedVehicleCount", "PREVIOUS OWNED", "NEXT OWNED",
                  "REFRESH 4 DISPLAY BAYS"):
        assert token in garage
    assert "homeGarage.SetPlayerNearby(true)" in home
    assert "homeGarage.SetPlayerNearby(false)" in home


def test_player_home_security_alarm_persists_and_cctv_cameras_sweep():
    builder = read("Assets/Editor/PakistanPlayerHomeBuilder.cs")
    home = read("Assets/Scripts/World/PakistanPlayerHome.cs")
    security = read("Assets/Scripts/World/PakistanHomeSecuritySystem.cs")
    camera = read("Assets/Scripts/World/PakistanHomeSecurityCamera.cs")
    for token in ("Player Home Security Detection Zone", "Estate Security Alarm Beacon",
                  "CCTV Camera Housing", "CCTV Camera Lens",
                  "security.Configure(alarmLight)", "PakistanHomeSecurityCamera"):
        assert token in builder
    assert "PSR_PlayerHome_SecurityArmed" in security
    assert "OnTriggerEnter(Collider other)" in security
    assert "other.transform.root == transform.root" in security
    assert "ALARM: PERIMETER INTRUSION DETECTED" in home
    assert "ARM ESTATE SECURITY" in home
    assert "Mathf.Sin(Time.time * sweepSpeed)" in camera
    assert "estateRoot.GetComponentInChildren<PakistanHomeSecuritySystem>()" in home


def test_player_home_has_two_floor_elevator_with_player_carry_and_saved_floor():
    builder = read("Assets/Editor/PakistanPlayerHomeBuilder.cs")
    lift = read("Assets/Scripts/World/PakistanPlayerHomeElevator.cs")
    assert "Luxury Home Elevator" in builder
    assert "liftTrigger.isTrigger = true" in builder
    assert "lift.Configure(liftCabin.transform,liftDoorLeft.transform,liftDoorRight.transform)" in builder
    assert "PSR_PlayerHome_LiftFloor" in lift
    assert "CallFloor(int floor)" in lift
    assert "player.SetParent(cabin,true)" in lift
    assert "originalParents.TryGetValue" in lift
    assert "playerColliderIds.Count > 0" in lift
    assert "GROUND FLOOR" in lift and "UPPER FLOOR" in lift


def test_player_home_pool_session_and_water_animation():
    builder = read("Assets/Editor/PakistanPlayerHomeBuilder.cs")
    pool = read("Assets/Scripts/World/PakistanPlayerHomePool.cs")
    assert 'GameObject poolWater = BuildPart' in builder
    assert "poolZone.AddComponent<PakistanPlayerHomePool>().Configure(poolWater.transform)" in builder
    assert "Player Home Pool Interaction Zone" in builder
    for token in ("Pool Basin Bottom","Pool Deck Left","Pool Deck Right","Pool Deck Front","Pool Deck Rear"):
        assert token in builder
    assert "START 30-SECOND POOL SESSION" in pool
    assert "PSR_PlayerHome_PoolSessions" in pool
    assert "Mathf.Sin(Time.time*1.7f)" in pool
    assert "playerColliderIds.Count > 0" in pool


def test_player_home_garage_shutters_open_and_save_state():
    builder = read("Assets/Editor/PakistanPlayerHomeBuilder.cs")
    home = read("Assets/Scripts/World/PakistanPlayerHome.cs")
    door = read("Assets/Scripts/World/PakistanPlayerHomeGarageDoor.cs")
    assert 'AddComponent<PakistanPlayerHomeGarageDoor>().Configure' in builder
    assert "Left Garage Header" in builder and "Right Garage Header" in builder
    assert "OPEN / CLOSE BOTH GARAGE DOORS" in home
    assert "PlayerPrefs.SetInt(saveKey,isOpen?1:0)" in door
    assert "Vector3.MoveTowards" in door


def test_player_home_guard_patrol_is_trusted_by_security_alarm():
    builder = read("Assets/Editor/PakistanPlayerHomeBuilder.cs")
    guard = read("Assets/Scripts/World/PakistanHomeSecurityGuard.cs")
    security = read("Assets/Scripts/World/PakistanHomeSecuritySystem.cs")
    assert "Player Home Security Guard" in builder
    assert "PakistanHomeSecurityGuard>().Configure" in builder
    assert "patrolA" in guard and "patrolB" in guard
    assert "Vector3.MoveTowards" not in guard
    assert "PakistanHomeSecurityGuard>() != null" in security


def test_player_home_lifestyle_lighting_and_guarded_visitor_decisions():
    builder = read("Assets/Editor/PakistanPlayerHomeBuilder.cs")
    home = read("Assets/Scripts/World/PakistanPlayerHome.cs")
    lifestyle = read("Assets/Scripts/World/PakistanPlayerHomeLifestyle.cs")
    assert "Ceiling Light - " in builder
    assert "PakistanPlayerHomeLifestyle" in builder
    assert "Configure(roomLights, guard.transform)" in builder
    assert "PSR_PlayerHome_RoomLights" in lifestyle
    assert "ToggleRoomLights()" in lifestyle
    assert "ApproveVisitor()" in lifestyle and "DenyVisitor()" in lifestyle
    assert "HOME LIGHTS & VISITOR CONTROL" in home
    assert "APPROVE WAITING VISITOR" in home
    assert "DENY WAITING VISITOR" in home
    assert "PSR_PlayerHome_VisitorsApproved" in lifestyle
    assert "PSR_PlayerHome_VisitorsDenied" in lifestyle


def test_player_home_interior_doors_slide_save_and_restore():
    builder = read("Assets/Editor/PakistanPlayerHomeBuilder.cs")
    door = read("Assets/Scripts/World/PakistanHomeInteriorDoor.cs")
    assert "BuildInteriorDoors(root.transform, plot)" in builder
    for room in ("Lounge Room Door", "Kitchen Room Door", "Master Suite Door", "Gaming Gym Door"):
        assert room in builder
    assert "PSR_PlayerHome_Door_" in builder
    assert "public void Toggle()" in door
    assert "Vector3.MoveTowards" in door
    assert "PlayerPrefs.SetInt(saveKey, isOpen ? 1 : 0)" in door
    assert "panelCollider.enabled = !isOpen" in door
    assert "CLOSE ROOM DOOR" in door and "OPEN ROOM DOOR" in door


def test_player_home_furniture_has_real_proximity_activity_interactions():
    builder = read("Assets/Editor/PakistanPlayerHomeBuilder.cs")
    furniture = read("Assets/Scripts/World/PakistanHomeFurnitureInteraction.cs")
    lifestyle = read("Assets/Scripts/World/PakistanPlayerHomeLifestyle.cs")
    for item in ("Lounge TV", "Gaming Desk", "Gym Equipment", "Master Bed"):
        assert item in builder
    assert "CreateFurnitureZone" in builder
    assert "USE " in furniture
    assert "lifestyle.UseActivity(activityName)" in furniture
    assert "PSR_PlayerHome_Activities" in lifestyle


def test_player_home_lifestyle_uses_explicit_gate_reference_for_visitor_approval():
    builder = read("Assets/Editor/PakistanPlayerHomeBuilder.cs")
    lifestyle = read("Assets/Scripts/World/PakistanPlayerHomeLifestyle.cs")
    assert "mainGate.GetComponent<PakistanPlayerHomeGate>()" in builder
    assert "PakistanPlayerHomeGate gate)" in lifestyle
    assert "gateController.SetOpen(true)" in lifestyle


def test_player_home_visitor_spawns_named_greybox_car_and_uses_explicit_gate_reference():
    lifestyle = read("Assets/Scripts/World/PakistanPlayerHomeLifestyle.cs")
    assert "SpawnVisitorAtGate()" in lifestyle
    assert 'new GameObject("Home Visitor - Ahmed")' in lifestyle
    assert 'visitorVehicle.name = "Visitor Sedan"' in lifestyle
    assert 'name.text = "AHMED - VISITOR"' in lifestyle
    assert "gateController.SetOpen(true)" in lifestyle
    assert "gateController.SetOpen(false)" in lifestyle
    assert "GetComponentInChildren<PakistanPlayerHomeGate>" not in lifestyle
    assert "ClearVisitor()" in lifestyle


def test_player_home_furniture_activities_trigger_distinct_visual_feedback():
    builder = read("Assets/Editor/PakistanPlayerHomeBuilder.cs")
    interaction = read("Assets/Scripts/World/PakistanHomeFurnitureInteraction.cs")
    visual = read("Assets/Scripts/World/PakistanHomeActivityVisual.cs")
    for target in ("Lounge Television", "Gaming Monitor", "Gym Treadmill", "Master Bedroom Mattress"):
        assert target in builder
    assert "CreateActivityVisual" in builder
    assert "activityVisual.Play()" in interaction
    assert "LightType.Point" in visual
    assert "ActivityKind.Gym" in visual and "ActivityKind.Rest" in visual
    assert "activeUntil = Time.time" in visual


def test_player_home_appliances_and_bathroom_water_controls_are_interactive_and_saved():
    builder = read("Assets/Editor/PakistanPlayerHomeBuilder.cs")
    controls = read("Assets/Scripts/World/PakistanHomeApplianceInteraction.cs")
    furniture = read("Assets/Scripts/World/PakistanHomeFurnitureInteraction.cs")
    for item in ("Kitchen Cooker", "Kitchen Microwave", "Kitchen Sink",
                 "Bathroom Sink Tap", "Bathroom Shower Head", "CreateHomeControlZone",
                 '"Fridge"', '"Cooker"', '"Microwave"', '"Kitchen Sink"',
                 '"Bathroom Sink"', '"Shower"'):
        assert item in builder
    for token in ("OnTriggerEnter(Collider other)", "OnTriggerExit(Collider other)",
                  "PlayerPrefs.SetInt(saveKey,isOn ? 1 : 0)", "PlayerPrefs.Save()",
                  "flowVisual.SetActive(isOn)", "TURN ON ", "TURN OFF "):
        assert token in controls
    assert "if (activityVisual != null) activityVisual.Play();" in furniture
    assert "lifestyle.UseActivity(activityName);" in furniture
    assert "            {\n                lifestyle.UseActivity(activityName);" in furniture


def test_player_home_pool_has_actual_swim_and_dive_movement():
    pool = read("Assets/Scripts/World/PakistanPlayerHomePool.cs")
    player = read("Assets/Scripts/World/PlayerOnFootController.cs")
    assert "Dictionary<int,PlayerOnFootController> swimmers" in pool
    assert "swimmer.SetSwimming(true,WaterSurfaceY)" in pool
    assert "swimmer.SetSwimming(false,WaterSurfaceY)" in pool
    assert "public void SetSwimming(bool active, float surfaceY)" in player
    assert "public void SetDive(bool active)" in player
    assert "controller.Move((swimVelocity + verticalCorrection) * Time.deltaTime);" in player
    assert "diving ? -0.42f : 0.08f" in player
    assert 'diving ? "UNDERWATER - DIVE MODE" : "SWIMMING - SURFACE MODE"' in player
    assert 'diving ? "SURFACE" : "DIVE"' in player

    assert "MaxDiveOxygen = 20f" in player
    assert "diveOxygen-Time.deltaTime" in player
    assert "diveOxygen+Time.deltaTime*1.8f" in player
    assert "OXYGEN " in player
