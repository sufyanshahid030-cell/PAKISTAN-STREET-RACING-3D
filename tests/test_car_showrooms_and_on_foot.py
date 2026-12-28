from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def read(path):
    return (ROOT / path).read_text(encoding="utf-8")

def test_every_city_builds_three_showrooms_with_three_display_cars():
    builder = read("Assets/Editor/PakistanCarShowroomBuilder.cs")
    city_builder = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    showroom = read("Assets/Scripts/World/CarShowroom.cs")
    assert "ShowroomsPerCity = 3" in builder
    assert "CarsPerShowroom = 3" in builder
    assert "PakistanCarShowroomBuilder.BuildCity(city);" in city_builder
    assert "NEW CAR -" in builder
    assert "public bool BuyVehicle(int slot, GarageSelection garage)" in showroom

def test_showroom_stock_skips_starter_cars_and_maps_distinct_catalog_entries():
    showroom = read("Assets/Scripts/World/CarShowroom.cs")
    assert "VehicleIndexForSlot" in showroom
    assert "purchasableEntries = GarageCatalog.VehicleCount - 2" in showroom
    assert "slot % purchasableEntries" in showroom
    assert "return normalizedSlot < 59 ? normalizedSlot + 1 : normalizedSlot + 2" in showroom
    assert "garage.BuySelectedVehicle()" in showroom

def test_player_can_exit_walk_and_reenter_vehicle():
    exit_controller = read("Assets/Scripts/World/PlayerVehicleExitController.cs")
    on_foot = read("Assets/Scripts/World/PlayerOnFootController.cs")
    assert "public void ExitVehicle()" in exit_controller
    assert "public void EnterVehicle()" in exit_controller
    assert "CharacterController" in exit_controller
    assert "SetCameraTarget(human.transform)" in exit_controller
    assert "SetCameraTarget(transform)" in exit_controller
    assert "controller.SimpleMove" in on_foot
    assert "ENTER CAR" in on_foot
    assert "nearbyShowroom.BuyVehicle(i, garage)" in on_foot

def test_prototype_wires_walkable_character_and_city_contract():
    prototype = read("Assets/Editor/PrototypeSceneBuilder.cs")
    contract = read("Assets/Scripts/World/PakistanCityExperienceContract.cs")
    assert "AddComponent<PlayerVehicleExitController>()" in prototype
    assert "Three Car Showrooms Per City" in contract
    assert "Walkable Human Character and Vehicle Enter/Exit" in contract

def test_walkable_character_has_procedural_walk_cycle_and_mobile_pad():
    on_foot = read("Assets/Scripts/World/PlayerOnFootController.cs")
    exit_controller = read("Assets/Scripts/World/PlayerVehicleExitController.cs")
    for token in ("CacheRig()", "AnimateCharacter(", "walkPhase", "SetSwing(leftArm", "SetSwing(leftLeg", "GUI.RepeatButton", "mobileMove"):
        assert token in on_foot
    for token in ('"Left Arm"', '"Right Arm"', '"Left Leg"', '"Right Leg"'):
        assert token in exit_controller

def test_character_limb_parts_use_rotating_pivots():
    source = read("Assets/Scripts/World/PlayerVehicleExitController.cs")
    assert 'GameObject pivot = new GameObject(name)' in source
    assert 'mesh.transform.SetParent(pivot.transform, false)' in source
    assert 'mesh.transform.localPosition = Vector3.zero' in source

def test_procedural_cars_use_shared_pbr_surface_materials():
    source = read("Assets/Scripts/Garage/ProceduralCarVisual.cs")
    for token in ("PSR Vehicle Metallic Paint", "PSR Vehicle Tinted Glass",
                  "PSR Vehicle Tyre Rubber", "PSR Vehicle Machined Alloy",
                  "PSR Vehicle Headlamp Lens", "PSR Vehicle Tail Lamp Lens",
                  "SetEmission(headlampMaterial", "SetEmission(tailLampMaterial",
                  "renderer.sharedMaterial = rubberMaterial",
                  "ResolveSurfaceMaterial(label, paintable)",
                  "MaterialPropertyBlock", "renderer.SetPropertyBlock(colorBlock)"):
        assert token in source
    assert "renderer.material" not in source

def test_vehicle_glass_is_transparent_and_missing_surface_materials_are_safe():
    source = read("Assets/Scripts/Garage/ProceduralCarVisual.cs")
    for token in ("ConfigureTransparentGlass(glassMaterial)",
                  "UnityEngine.Rendering.BlendMode.SrcAlpha",
                  "BlendMode.OneMinusSrcAlpha",
                  "RenderQueue.Transparent",
                  "new Color(0.06f,0.13f,0.19f,0.58f)",
                  "if (surface != null) renderer.sharedMaterial = surface"):
        assert token in source


def test_city_showrooms_have_enclosed_glass_front_and_customer_display_bays():
    builder = read("Assets/Editor/PakistanCarShowroomBuilder.cs")
    for token in ("Left Showroom Wall", "Right Showroom Wall", "Rear Showroom Wall",
                  "Left Front Glass", "Right Front Glass", "Entrance Frame Pillar",
                  "Showroom Fascia", "Customer Display Bay", "CreatePanel("):
        assert token in builder
    assert "for (int bay = 0; bay < CarsPerShowroom; bay++)" in builder
    assert "collider.isTrigger = true;" in builder
