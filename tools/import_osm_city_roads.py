#!/usr/bin/env python3
"""Extract OSM roads, clipped to supplied verified city boundary polygons."""
from __future__ import annotations
import argparse, json, math
from collections import defaultdict, deque
from pathlib import Path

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

def _validate_wgs84_bounds(polygon, city_id):
    minx,miny,maxx,maxy=polygon.bounds
    if not all(math.isfinite(v) for v in (minx,miny,maxx,maxy)):
        raise ValueError(f"Non-finite boundary coordinates for {city_id}")
    if minx < -180 or maxx > 180 or miny < -90 or maxy > 90:
        raise ValueError(f"Boundary coordinates for {city_id} are outside WGS84 longitude/latitude ranges")
    if minx == maxx or miny == maxy:
        raise ValueError(f"Boundary for {city_id} has zero geographic width or height")

def load_boundaries(path:Path):
    try:from shapely.geometry import shape
    except ImportError as exc:raise SystemExit("Missing dependency: install tools/requirements-osm.txt") from exc
    data=json.loads(path.read_text(encoding="utf-8"))
    if data.get("type")!="FeatureCollection":raise ValueError("Boundary input must be a GeoJSON FeatureCollection")
    if data.get("features") is None:raise ValueError("Boundary FeatureCollection must include a features array")
    boundaries={}
    for index,feature in enumerate(data.get("features",[])):
        city_id=str((feature.get("properties") or {}).get("city_id","")).strip().lower()
        if city_id not in CITY_IDS:raise ValueError(f"Unknown/missing city_id on boundary feature {index}: {city_id!r}")
        if city_id in boundaries:raise ValueError(f"Duplicate boundary for {city_id}")
        try:polygon=shape(feature["geometry"])
        except (KeyError,TypeError,ValueError) as exc:raise ValueError(f"Missing or malformed geometry for {city_id}") from exc
        if polygon.is_empty or not polygon.is_valid or polygon.geom_type not in ("Polygon","MultiPolygon"):
            raise ValueError(f"Invalid polygon boundary for {city_id}")
        _validate_wgs84_bounds(polygon,city_id)
        boundaries[city_id]=polygon
    if not boundaries:raise ValueError("No city boundaries supplied; do not substitute invented rectangles")
    return boundaries

def require_city_boundaries(boundaries, required_city_ids):
    required=sorted({str(city).strip().lower() for city in required_city_ids})
    unknown=sorted(set(required)-CITY_IDS)
    if unknown:raise ValueError("Unknown required city IDs: " + ", ".join(unknown))
    missing=sorted(set(required)-set(boundaries))
    if missing:raise ValueError("Missing verified boundary polygons for required cities: " + ", ".join(missing))
    return boundaries

def road_features(way,coords,city_id,polygon,node_ids=None,prepared_polygon=None):
    from shapely.geometry import LineString
    if len(coords)<2:return []
    if any(len(point)<2 or not all(math.isfinite(float(v)) for v in point[:2]) for point in coords):
        raise ValueError(f"Malformed or non-finite OSM coordinates in way {way.id}")
    if any(not (-180<=float(point[0])<=180 and -90<=float(point[1])<=90) for point in coords):
        raise ValueError(f"OSM coordinates outside WGS84 range in way {way.id}")
    line=LineString(coords)
    if not line.is_valid or line.is_empty:return []
    if not (prepared_polygon.intersects(line) if prepared_polygon is not None else polygon.intersects(line)):return []
    tags=way.tags; highway=tags.get("highway","")
    if highway not in ROAD_CLASSES:return []
    clipped=line.intersection(polygon); parts=_line_parts(clipped); output=[]
    source_nodes=defaultdict(deque)
    for (x,y),node_id in zip(coords,node_ids or []):
        if node_id is not None:source_nodes[(round(float(x),10),round(float(y),10))].append(int(node_id))
    for segment_index,part in enumerate(parts):
        retained_ids=[]
        for x,y in part.coords:
            key=(round(float(x),10),round(float(y),10))
            retained_ids.append(source_nodes[key].popleft() if source_nodes.get(key) else None)
        output.append({"type":"Feature","geometry":part.__geo_interface__,"properties":{"city_id":city_id,"osm_way_id":int(way.id),"segment_index":segment_index,"osm_node_ids":retained_ids,"name":tags.get("name",""),"name_en":tags.get("name:en",""),"name_ur":tags.get("name:ur",""),"highway":highway,"ref":tags.get("ref",""),"oneway":tags.get("oneway","no"),"lanes":tags.get("lanes",""),"surface":tags.get("surface",""),"maxspeed":tags.get("maxspeed",""),"bridge":tags.get("bridge","no"),"tunnel":tags.get("tunnel","no"),"layer":tags.get("layer",""),"access":tags.get("access",""),"service":tags.get("service",""),"source":"OpenStreetMap"}})
    return output

def validate_city_road_counts(per_city, require_road_features=False):
    if require_road_features:
        empty=[city for city,count in per_city.items() if count==0]
        if empty:raise ValueError("No road features extracted for required city boundaries: "+", ".join(sorted(empty)))
    return per_city

def extract(pbf:Path,boundaries:dict,output:Path,require_road_features=False):
    try:import osmium
    except ImportError as exc:raise SystemExit("Missing dependency: install tools/requirements-osm.txt") from exc
    from shapely.prepared import prep
    prepared_boundaries={city:prep(polygon) for city,polygon in boundaries.items()}
    features=[]
    stats={"ways_seen":0,"road_ways_considered":0,"ways_with_invalid_locations":0,"boundary_intersection_checks":0,"road_features_written":0}
    class Handler(osmium.SimpleHandler):
        def way(self,way):
            stats["ways_seen"]+=1
            if way.tags.get("highway","") not in ROAD_CLASSES or not way.nodes:return
            stats["road_ways_considered"]+=1
            try:
                nodes=list(way.nodes)
                if any(not n.location.valid() for n in nodes):
                    stats["ways_with_invalid_locations"]+=1
                    return
                coords=[(float(n.lon),float(n.lat)) for n in nodes]
                node_ids=[int(n.ref) for n in nodes]
            except Exception:
                stats["ways_with_invalid_locations"]+=1
                return
            for city_id,polygon in boundaries.items():
                stats["boundary_intersection_checks"]+=1
                extracted=road_features(way,coords,city_id,polygon,node_ids,prepared_boundaries[city_id])
                features.extend(extracted)
                stats["road_features_written"]+=len(extracted)
    Handler().apply_file(str(pbf),locations=True)
    per_city={city:sum(1 for f in features if f["properties"]["city_id"]==city) for city in sorted(boundaries)}
    validate_city_road_counts(per_city,require_road_features)
    output.parent.mkdir(parents=True,exist_ok=True)
    collection={"type":"FeatureCollection","name":"PakistanCityRoads","features":features,"metadata":{"source":"OpenStreetMap contributors","license":"ODbL 1.0","attribution":"© OpenStreetMap contributors","boundary_source":"User-supplied verified GeoJSON","boundary_city_ids":sorted(boundaries),"coordinate_reference":"WGS84 longitude/latitude (GeoJSON coordinates)","geometry_note":"Road ways are clipped and split at supplied city polygon boundaries; intersection topology still requires node-aware validation.","extraction_stats":stats}}
    output.write_text(json.dumps(collection,ensure_ascii=False,separators=(",",":")),encoding="utf-8")
    return {"road_features_by_city":per_city,"extraction_stats":stats}

def build_city_coverage_report(pbf:Path, boundaries:dict, extraction_result:dict):
    """Describe extraction output without claiming that feature presence is complete coverage."""
    counts=extraction_result["road_features_by_city"]
    cities={}
    for city in sorted(boundaries):
        count=int(counts.get(city,0))
        cities[city]={"boundary_supplied":True,"road_feature_count":count,"status":"ROAD_FEATURES_EXTRACTED_COMPLETENESS_UNVERIFIED" if count else "BOUNDARY_SUPPLIED_NO_ROAD_FEATURES_EXTRACTED"}
    return {"source_pbf":pbf.name,"source":"OpenStreetMap contributors","license":"ODbL 1.0","attribution":"© OpenStreetMap contributors","boundary_city_ids":sorted(boundaries),"cities":cities,"extraction_stats":extraction_result["extraction_stats"],"warnings":["A zero-feature city may indicate a boundary mismatch, missing PBF coverage, or no matching highway features.","A positive feature count does not prove complete or geographically accurate city-road coverage.","Review boundary identity, feature counts, topology audit, and Unity placement before replacing greybox roads."]}

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument("--pbf",required=True,type=Path);p.add_argument("--boundaries",required=True,type=Path);p.add_argument("--output",required=True,type=Path);p.add_argument("--require-city",action="append",default=[],help="Require a verified boundary for this city ID; repeat for multiple cities.");p.add_argument("--report",type=Path,help="Write a per-city extraction coverage report JSON.");p.add_argument("--require-road-features",action="store_true",help="Fail if any selected city extracts zero road features.");a=p.parse_args()
    if not a.pbf.is_file():raise SystemExit(f"PBF not found: {a.pbf}")
    if a.pbf.stat().st_size==0:raise SystemExit(f"PBF is empty: {a.pbf}")
    boundaries=require_city_boundaries(load_boundaries(a.boundaries),a.require_city)
    try:result=extract(a.pbf,boundaries,a.output,require_road_features=a.require_road_features)
    except ValueError as exc:raise SystemExit(str(exc)) from exc
    report=build_city_coverage_report(a.pbf,boundaries,result)
    if a.report:
        a.report.parent.mkdir(parents=True,exist_ok=True)
        a.report.write_text(json.dumps(report,ensure_ascii=False,indent=2)+"\n",encoding="utf-8")
    print(json.dumps({"output":str(a.output),"report":str(a.report) if a.report else None,**result},indent=2))
if __name__=="__main__":main()
