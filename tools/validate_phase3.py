#!/usr/bin/env python3
"""Static Phase 3 garage/catalog contract checks; not Unity runtime validation."""
from pathlib import Path
import re
import sys

root = Path(__file__).resolve().parents[1]
catalog_path = root / "Assets/Scripts/Garage/GarageCatalog.cs"
selection_path = root / "Assets/Scripts/Garage/GarageSelection.cs"
visual_path = root / "Assets/Scripts/Garage/ProceduralCarVisual.cs"
hud_path = root / "Assets/Scripts/Garage/GarageHUD.cs"
upgrade_path = root / "Assets/Scripts/Garage/VehicleUpgradeSystem.cs"
builder_path = root / "Assets/Editor/PrototypeSceneBuilder.cs"
errors = []

for path in (catalog_path, selection_path, visual_path, hud_path, upgrade_path, builder_path):
    if not path.is_file():
        errors.append(f"missing garage source: {path.relative_to(root)}")

if catalog_path.is_file():
    source = catalog_path.read_text(encoding="utf-8")
    for token in ("VehicleCount = 90", "GetMakeName", "GetVehiclesByMake", "GetPakistaniMarketVehicles",
                  "ValidateCatalog", "GetVehicleCountByMake", "Suzuki", "Toyota", "Honda", "WheelFinishNames", "WheelFinishes", "WindowTintNames", "WindowTints", "UnderglowNames", "UnderglowColors"):
        if token not in source:
            errors.append(f"garage catalog contract missing: {token}")
    entries = re.findall(r'new VehicleDefinition\("([^"]+)"', source)
    if len(entries) != 90:
        errors.append(f"expected 90 vehicle definitions, found {len(entries)}")
    if len(set(entries)) != len(entries):
        errors.append("vehicle catalog contains duplicate IDs")
    paint_block = source.split("public static readonly Color[] Paints", 1)[1].split("public static readonly string[] WheelFinishNames", 1)[0] if "public static readonly Color[] Paints" in source and "public static readonly string[] WheelFinishNames" in source else ""
    if paint_block.count("new Color32(") != 20:
        errors.append("expected exactly 20 paint colour entries")
    wheel_block = source.split("public static readonly Color[] WheelFinishes", 1)[1].split("private static readonly VehicleDefinition[] Vehicles", 1)[0] if "public static readonly Color[] WheelFinishes" in source and "private static readonly VehicleDefinition[] Vehicles" in source else ""
    if wheel_block.count("new Color32(") != 8:
        errors.append("expected exactly 8 wheel finish colour entries")
    for make, expected in (("Suzuki", 12), ("Toyota", 10), ("Honda", 8)):
        actual = len(re.findall(r'new VehicleDefinition\("pk-\d+","' + make + r' ', source))
        if actual != expected:
            errors.append(f"expected {expected} {make} entries, found {actual}")

if selection_path.is_file():
    source = selection_path.read_text(encoding="utf-8")
    for token in ("BuySelectedVehicle", "TryPurchaseUnlock", "PlayerPrefs.Save()", "ApplySelection", "SelectPaint", "SelectWheelFinish", "WheelFinishPrefix", "SelectSpoilerStyle", "SpoilerPrefix", "PlatePrefix", "SetPlateText", "TintPrefix", "GlowPrefix", "SelectWindowTint", "SelectUnderglow", "ExhaustPrefix", "BodyKitPrefix", "SelectExhaustStyle", "SelectBodyKitStyle", "data.handling"):
        if token not in source:
            errors.append(f"garage ownership/paint persistence missing: {token}")
    if "upgrades.ApplyTo(vehicleController, SelectedVehicle)" not in source:
        errors.append("garage selection does not apply persistent vehicle upgrades")
    if "MaterialPropertyBlock" not in source or "target.SetPropertyBlock(paintBlock)" not in source:
        errors.append("garage paint updates should use property blocks rather than instantiate renderer materials")
    if "target.materials" in source:
        errors.append("garage paint updates must not instantiate renderer materials repeatedly")

if upgrade_path.is_file():
    source = upgrade_path.read_text(encoding="utf-8")
    for token in ("TryUpgrade", "TryPurchaseUpgrade", "EngineLevel", "HandlingLevel", "BrakesLevel", "ApplyTo", "UpgradeType", "System.Enum.IsDefined(typeof(UpgradeType), type)", "string.IsNullOrWhiteSpace(vehicleId)"):
        if token not in source:
            errors.append(f"vehicle upgrade contract missing: {token}")

if hud_path.is_file():
    source = hud_path.read_text(encoding="utf-8")
    for token in ("UpgradeEngine", "UpgradeHandling", "UpgradeBrakes", "GetUpgradeLevel",
                  "NextVehicle", "PreviousVehicle", "NextPaint", "BuySelected", "SelectionChanged",
                  "BindUpgradeButtons", "NextWheelFinish", "BindWheelFinishText", "NextSpoilerStyle", "BindSpoilerText", "BindPlateInput", "NextWindowTint", "NextUnderglow", "NextExhaust", "NextBodyKit", "NextInteriorStyle", "NextCabinLight", "BindInteriorText", "BindCabinLightText", "BindExhaustText", "BindBodyKitText", "BindWindowTintText", "BindUnderglowText", "if (isActiveAndEnabled && garage != null) garage.SelectionChanged -= OnSelectionChanged", "if (isActiveAndEnabled && garage != null) garage.SelectionChanged += OnSelectionChanged", "RefreshUpgradeButton", "button.interactable = owned && cost > 0 && garage.Cash >= cost"):
        if token not in source:
            errors.append(f"garage HUD action missing: {token}")

if builder_path.is_file():
    source = builder_path.read_text(encoding="utf-8")
    for token in ("ENGINE UPGRADE", "HANDLING UPGRADE", "BRAKES UPGRADE",
                  "garageHud.UpgradeEngine", "garageHud.UpgradeHandling", "garageHud.UpgradeBrakes",
                  "garageHud.BindUpgradeButtons(engineUpgradeButton.GetComponent<Button>(), handlingUpgradeButton.GetComponent<Button>(), brakesUpgradeButton.GetComponent<Button>())", "NEXT RIM FINISH", "garageHud.NextWheelFinish", "NEXT SPOILER", "garageHud.NextSpoilerStyle", "CreateInputField", "garageHud.BindPlateInput(plateInput)", "typeof(ScrollRect)", "typeof(Mask)", "scroll.viewport = viewportRect", "scroll.content = contentRect", "scroll.vertical = true", "NEXT WINDOW TINT", "NEXT UNDERGLOW", "NEXT EXHAUST", "NEXT BODY KIT", "NEXT INTERIOR", "NEXT CABIN LIGHT", "garageHud.NextInteriorStyle", "garageHud.NextCabinLight", "garageHud.NextWindowTint", "garageHud.NextUnderglow", "garageHud.NextExhaust", "garageHud.NextBodyKit"):
        if token not in source:
            errors.append(f"prototype garage HUD wiring missing: {token}")

if visual_path.is_file():
    source = visual_path.read_text(encoding="utf-8")
    for token in ("ApplyDefinition", "CreateWheel", "SetWheelFinish(Color finish)", "wheelFinishParts", "SetSpoilerStyle(int style)", "CreatePlateText", "SetWindowTint(Color tint)", "SetUnderglow(Color glow)", "SetExhaustStyle(int style)", "SetBodyKitStyle(int style)", "SetInteriorStyle(int style)", "SetCabinLighting(Color color)", "CreateInteriorDetails", "Steering Wheel Rim", "Full Dashboard", "neonPulsePhase", "glassParts", "EmissionColorId", "Front Windshield", "Front Bonnet", "Rear Deck", "Roof Panel", "Door Handle", "Fog Lamp", "Grille Slat", "Front Number Plate", "Roof Rail Left", "Pickup Bed"):
        if token not in source:
            errors.append(f"procedural vehicle visual feature missing: {token}")
    if "MaterialPropertyBlock" not in source or "renderer.SetPropertyBlock(colorBlock)" not in source:
        errors.append("procedural car parts must use MaterialPropertyBlock for color changes")
    if "renderer.material" in source:
        errors.append("procedural car visuals must not instantiate per-part materials")
    if "private static void DestroyObject" not in source or "DestroyImmediate(target)" not in source:
        errors.append("procedural car visual rebuilds must safely remove generated objects in edit mode")

if visual_path.is_file():
    source = visual_path.read_text(encoding="utf-8")
    for token in ("PSR Vehicle Metallic Paint", "PSR Vehicle Tinted Glass",
                  "PSR Vehicle Tyre Rubber", "PSR Vehicle Machined Alloy",
                  "PSR Vehicle Headlamp Lens", "PSR Vehicle Tail Lamp Lens",
                  "SetEmission(headlampMaterial", "SetEmission(tailLampMaterial,",
                  "ResolveSurfaceMaterial(label, paintable)"):
        if token not in source:
            errors.append(f"procedural vehicle PBR material missing: {token}")

if errors:
    print("\\n".join("ERROR: " + item for item in errors))
    sys.exit(1)
print("Phase 3 garage/catalog static checks passed: 90 entries, 20 paints, Pakistani make allocation, ownership, upgrades and prototype HUD wiring.")
print("Note: procedural silhouettes are prototypes; licensed detailed car models and Unity/device tests remain outstanding.")
