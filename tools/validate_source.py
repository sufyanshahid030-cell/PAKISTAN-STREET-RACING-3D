#!/usr/bin/env python3
"""Lightweight repository checks; this is not a substitute for Unity compilation."""
from pathlib import Path
import re
import sys

root = Path(__file__).resolve().parents[1]
sources = sorted((root / "Assets").rglob("*.cs"))
errors = []
classes = {}

def strip_comments_and_literals(source):
    source = re.sub(r'/\*.*?\*/', '', source, flags=re.S)
    source = re.sub(r'//[^\n]*', '', source)
    source = re.sub(r'@"(?:""|[^"])*"', '""', source)
    source = re.sub(r'"(?:\\.|[^"\\])*"', '""', source)
    source = re.sub(r"'(?:\\.|[^'\\])*'", "''", source)
    return source

for path in sources:
    raw = path.read_text(encoding="utf-8")
    clean = strip_comments_and_literals(raw)
    depth = 0
    for line_no, line in enumerate(clean.splitlines(), 1):
        depth += line.count("{") - line.count("}")
        if depth < 0:
            errors.append(f"{path.relative_to(root)}:{line_no}: closing brace without opener")
            break
    if depth != 0:
        errors.append(f"{path.relative_to(root)}: unbalanced braces (final depth {depth})")
    for match in re.finditer(r'\b(?:class|struct|enum)\s+(\w+)', clean):
        name = match.group(1)
        classes.setdefault(name, []).append(str(path.relative_to(root)))

for name, paths in classes.items():
    if len(paths) > 1:
        errors.append(f"duplicate type '{name}': " + ", ".join(paths))

required = [
    "Assets/Scripts/Vehicle/ArcadeVehicleController.cs",
    "Assets/Scripts/Vehicle/VehicleHeadlightController.cs",
    "Assets/Scripts/World/DayNightCycle.cs",
    "Assets/Editor/PrototypeSceneBuilder.cs",
]
for relative in required:
    if not (root / relative).is_file():
        errors.append(f"missing required source: {relative}")

if errors:
    print("\n".join("ERROR: " + item for item in errors))
    sys.exit(1)

print(f"Source hygiene checks passed for {len(sources)} C# files.")
print("Note: Unity Editor compilation and Android runtime tests are still required.")
