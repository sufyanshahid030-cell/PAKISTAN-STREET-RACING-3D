#!/usr/bin/env python3
"""Static Phase 4 open-world source checks; does not compile or run Unity."""
from pathlib import Path
import sys

root = Path(__file__).resolve().parents[1]
builder_path = root / "Assets/Editor/PakistanCityBlockoutBuilder.cs"
streamer_path = root / "Assets/Scripts/World/WorldChunkStreamer.cs"
district_path = root / "Assets/Scripts/World/PakistanDistrictCatalog.cs"
errors = []

for path in (builder_path, streamer_path, district_path):
    if not path.is_file():
        errors.append(f"missing Phase 4 source: {path.relative_to(root)}")

if builder_path.is_file():
    source = builder_path.read_text(encoding="utf-8")
    for token in ("920f, 1f, 920f", "Outer Ring North", "Outer Ring South",
                  "Outer Ring East", "Outer Ring West", "districtChunks",
                  "WorldChunkStreamer", "CreateStreetLamp", "Road Markings", "Boulevard West Sidewalk", "Cross Avenue North Sidewalk", "North Zebra Crossing", "West Lane Edge", "AddSurface"):
        if token not in source:
            errors.append(f"world builder missing feature: {token}")
    if source.count("new Vector3(42f, height, 42f)") != 1:
        errors.append("expected district-local building generation")

if streamer_path.is_file():
    source = streamer_path.read_text(encoding="utf-8")
    for token in ("loadDistance", "unloadBuffer", "refreshInterval", "private void OnValidate()",
                  "private static float SafeFinite", "float.IsNaN(value)", "float.IsInfinity(value)",
                  "followTarget.IsChildOf(chunk)", "transform.IsChildOf(chunk)",
                  "SetActive(shouldBeActive)", "FindGameObjectWithTag", "Camera.main"):
        if token not in source:
            errors.append(f"world chunk streaming contract missing: {token}")

if district_path.is_file():
    source = district_path.read_text(encoding="utf-8")
    for token in ('"old-city"', '"modern-centre"', '"residential"', '"industrial"',
                  '"canal-road"', '"university"', '"outskirts"', '"ring-road"', '"hill-view"'):
        if token not in source:
            errors.append(f"district catalog entry missing: {token}")
    if source.count("new PakistanDistrictDefinition(") != 9:
        errors.append("expected exactly nine Pakistan-inspired district definitions")

if errors:
    print("\\n".join("ERROR: " + item for item in errors))
    sys.exit(1)
print("Phase 4 static checks passed: nine district definitions, expanded road/blockout layout and distance-based chunk streaming.")
print("Note: this is a greybox authoring pipeline; detailed art, terrain, navigation and Unity/device play tests remain outstanding.")
