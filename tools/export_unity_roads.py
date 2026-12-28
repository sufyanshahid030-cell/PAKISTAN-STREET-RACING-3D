#!/usr/bin/env python3
"""Convert OSM road GeoJSON into a compact local-metre format for Unity."""
import argparse, json, math
from pathlib import Path

WIDTHS = {"motorway":18.0,"motorway_link":8.0,"trunk":14.0,"trunk_link":7.0,"primary":12.0,"primary_link":6.5,"secondary":9.0,"secondary_link":5.5,"tertiary":7.0,"tertiary_link":5.0,"unclassified":5.5,"residential":5.0,"living_street":4.0,"service":3.5,"pedestrian":3.0,"track":3.0,"road":5.0,"busway":7.0}
def export(data, city, origin_lon, origin_lat, scale=1.0):
    if data.get("type") != "FeatureCollection": raise ValueError("Expected GeoJSON FeatureCollection")
    cos_lat = math.cos(math.radians(origin_lat)); roads=[]; seen=set()
    for feature in data.get("features", []):
        p=feature.get("properties") or {}; g=feature.get("geometry") or {}
        if p.get("city_id") != city: continue
        if g.get("type") != "LineString": continue
        way=str(p.get("osm_way_id", "")); coords=g.get("coordinates") or []
        if len(coords)<2 or (way and way in seen): continue
        seen.add(way); points=[]
        for lon,lat,*_ in coords:
            x=(float(lon)-origin_lon)*111320.0*cos_lat*scale
            z=(float(lat)-origin_lat)*110540.0*scale
            if not points or (x-points[-1][0])**2+(z-points[-1][1])**2>0.01: points.append([round(x,3),round(z,3)])
        if len(points)<2: continue
        cls=p.get("highway","residential")
        roads.append({"osmWayId":way,"name":p.get("name") or p.get("name_en") or p.get("name_ur") or "","highway":cls,"widthMeters":WIDTHS.get(cls,5.0),"oneway":str(p.get("oneway","no")),"surface":p.get("surface",""),"points":points})
    return {"schemaVersion":1,"cityId":city,"coordinateSystem":"local-meters-xz-equirectangular","origin":{"longitude":origin_lon,"latitude":origin_lat},"metersScale":scale,"source":"OpenStreetMap contributors","license":"ODbL-1.0","attribution":"© OpenStreetMap contributors","roadCount":len(roads),"roads":roads}
def main():
    a=argparse.ArgumentParser(description=__doc__); a.add_argument("geojson",type=Path); a.add_argument("--city",required=True); a.add_argument("--origin-lon",required=True,type=float); a.add_argument("--origin-lat",required=True,type=float); a.add_argument("--scale",type=float,default=1.0); a.add_argument("--output",required=True,type=Path); o=a.parse_args()
    if o.scale<=0: raise SystemExit("--scale must be positive")
    result=export(json.loads(o.geojson.read_text(encoding="utf-8")),o.city,o.origin_lon,o.origin_lat,o.scale)
    o.output.parent.mkdir(parents=True,exist_ok=True); o.output.write_text(json.dumps(result,ensure_ascii=False,separators=(",",":")),encoding="utf-8")
    print(json.dumps({"city":o.city,"road_count":result["roadCount"],"output":str(o.output)},indent=2))
if __name__=="__main__": main()