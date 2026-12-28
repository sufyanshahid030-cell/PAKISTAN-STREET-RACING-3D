#!/usr/bin/env python3
"""Extract OSM roads, clipped to supplied verified city boundary polygons."""
from __future__ import annotations
import argparse, json
from collections import defaultdict, deque
from pathlib import Path
from typing import Any

CITY_IDS={"lahore","islamabad","karachi","faisalabad","sahiwal","samundri","murree","multan","peshawar","rawalpindi","gujranwala","hyderabad","quetta","bahawalpur","sialkot","abbottabad"}
ROAD_CLASSES={"motorway","motorway_link","trunk","trunk_link","primary","primary_link","secondary","secondary_link","tertiary","tertiary_link","unclassified","residential","living_street","service","pedestrian","track","road","busway"}
def _line_parts(geometry):
    if geometry.is_empty:return []
    if geometry.geom_type=="LineString":return [geometry] if len(geometry.coords)>=2 else []
    if geometry.geom_type in ("MultiLineString","GeometryCollection"):
        parts=[]
        for item in geometry.geoms:parts.extend(_line_parts(item))
        return parts
    return []
def load_boundaries(path:Path):
    try:from shapely.geometry import shape
    except ImportError as exc:raise SystemExit("Missing dependency: install tools/requirements-osm.txt") from exc
    data=json.loads(path.read_text(encoding="utf-8"))
    if data.get("type")!="FeatureCollection":raise ValueError("Boundary input must be a GeoJSON FeatureCollection")
    boundaries={}
    for feature in data.get("features",[]):
        city_id=str((feature.get("properties") or {}).get("city_id","")).lower()
        if city_id not in CITY_IDS:raise ValueError(f"Unknown/missing city_id on boundary feature: {city_id!r}")
        if city_id in boundaries:raise ValueError(f"Duplicate boundary for {city_id}")
        polygon=shape(feature["geometry"])
        if polygon.is_empty or not polygon.is_valid or polygon.geom_type not in ("Polygon","MultiPolygon"):raise ValueError(f"Invalid polygon boundary for {city_id}")
        boundaries[city_id]=polygon
    if not boundaries:raise ValueError("No city boundaries supplied; do not substitute invented rectangles")
    return boundaries
def road_features(way,coords,city_id,polygon,node_ids=None):
    from shapely.geometry import LineString
    if len(coords)<2:return []
    line=LineString(coords)
    if not line.is_valid or line.is_empty or not line.intersects(polygon):return []
    tags=way.tags; highway=tags.get("highway","")
    if highway not in ROAD_CLASSES:return []
    clipped=line.intersection(polygon); parts=_line_parts(clipped); output=[]
    # Keep repeated coordinates distinct: OSM can contain different node IDs at
    # the same location. A plain coordinate->ID dict silently overwrites them.
    source_nodes=defaultdict(deque)
    for (x,y),node_id in zip(coords,node_ids or []):
        if node_id is not None:
            source_nodes[(round(float(x),10),round(float(y),10))].append(int(node_id))
    for segment_index,part in enumerate(parts):
        retained_ids=[]
        for x,y in part.coords:
            key=(round(float(x),10),round(float(y),10))
            retained_ids.append(source_nodes[key].popleft() if source_nodes.get(key) else None)
        output.append({"type":"Feature","geometry":part.__geo_interface__,"properties":{"city_id":city_id,"osm_way_id":int(way.id),"segment_index":segment_index,"osm_node_ids":retained_ids,"name":tags.get("name",""),"name_en":tags.get("name:en",""),"name_ur":tags.get("name:ur",""),"highway":highway,"ref":tags.get("ref",""),"oneway":tags.get("oneway","no"),"lanes":tags.get("lanes",""),"surface":tags.get("surface",""),"maxspeed":tags.get("maxspeed",""),"bridge":tags.get("bridge","no"),"tunnel":tags.get("tunnel","no"),"layer":tags.get("layer",""),"access":tags.get("access",""),"service":tags.get("service",""),"source":"OpenStreetMap"}})
    return output
def extract(pbf:Path,boundaries:dict,output:Path):
    try:import osmium
    except ImportError as exc:raise SystemExit("Missing dependency: install tools/requirements-osm.txt") from exc
    features=[]
    class Handler(osmium.SimpleHandler):
        def way(self,way):
            if way.tags.get("highway","") not in ROAD_CLASSES or not way.nodes:return
            try:
                nodes=list(way.nodes)
                if any(not n.location.valid() for n in nodes):return
                coords=[(float(n.lon),float(n.lat)) for n in nodes]
                node_ids=[int(n.ref) for n in nodes]
            except Exception:return
            for city_id,polygon in boundaries.items():features.extend(road_features(way,coords,city_id,polygon,node_ids))
    Handler().apply_file(str(pbf),locations=True)
    output.parent.mkdir(parents=True,exist_ok=True)
    collection={"type":"FeatureCollection","name":"PakistanCityRoads","features":features,"metadata":{"source":"OpenStreetMap contributors","license":"ODbL 1.0","attribution":"© OpenStreetMap contributors","boundary_source":"User-supplied verified GeoJSON","geometry_note":"Road ways are clipped and split at supplied city polygon boundaries; intersection topology still requires node-aware validation."}}
    output.write_text(json.dumps(collection,ensure_ascii=False,separators=(",",":")),encoding="utf-8")
    return {city:sum(1 for f in features if f["properties"]["city_id"]==city) for city in boundaries}
def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument("--pbf",required=True,type=Path);p.add_argument("--boundaries",required=True,type=Path);p.add_argument("--output",required=True,type=Path);a=p.parse_args()
    if not a.pbf.is_file():raise SystemExit(f"PBF not found: {a.pbf}")
    print(json.dumps({"output":str(a.output),"road_features_by_city":extract(a.pbf,load_boundaries(a.boundaries),a.output)},indent=2))
if __name__=="__main__":main()