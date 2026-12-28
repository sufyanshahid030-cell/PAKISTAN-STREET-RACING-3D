#!/usr/bin/env python3
"""Convert clipped OSM roads into local metres and a directed graph."""
import argparse,json,math
from pathlib import Path
WIDTHS={"motorway":18.0,"motorway_link":8.0,"trunk":14.0,"trunk_link":7.0,"primary":12.0,"primary_link":6.5,"secondary":9.0,"secondary_link":5.5,"tertiary":7.0,"tertiary_link":5.0,"unclassified":5.5,"residential":5.0,"living_street":4.0,"service":3.5,"pedestrian":3.0,"track":3.0,"road":5.0,"busway":7.0}
def _graph(roads):
    nodes={};edges=[];seen=set()
    def node_id(p,level,osm_node_id=None):
        x,z=round(p[0],1),round(p[1],1)
        key=f"osm_{osm_node_id}_l{level}" if osm_node_id is not None else f"n_{x:.1f}_{z:.1f}_l{level}"
        nodes.setdefault(key,{"id":key,"x":x,"z":z,"layer":level});return key
    for road in roads:
        level=int(road.get("layer",0));osm_ids=road.get("osmNodeIds") or [];ids=[node_id(p,level,osm_ids[i] if i<len(osm_ids) else None) for i,p in enumerate(road["points"])]
        for a,b in zip(ids,ids[1:]):
            if a==b:continue
            direction=road["oneway"].strip().lower();pairs=[(a,b)] if direction in ("yes","1","true") else [(b,a)] if direction=="-1" else [(a,b),(b,a)]
            for start,end in pairs:
                key=(start,end,road["osmWayId"])
                if key in seen:continue
                seen.add(key);edges.append({"fromNode":start,"toNode":end,"osmWayId":road["osmWayId"],"name":road["name"],"highway":road["highway"],"widthMeters":road["widthMeters"],"surface":road["surface"],"layer":level})
    adjacency={k:set() for k in nodes}
    for e in edges:
        adjacency[e["fromNode"]].add(e["toNode"]);adjacency[e["toNode"]].add(e["fromNode"])
    unseen=set(nodes);sizes=[]
    while unseen:
        stack=[unseen.pop()];size=0
        while stack:
            cur=stack.pop();size+=1
            for nxt in adjacency[cur]:
                if nxt in unseen:unseen.remove(nxt);stack.append(nxt)
        sizes.append(size)
    return {"nodes":list(nodes.values()),"edges":edges,"directedEdgeCount":len(edges),"connectedComponentCount":len(sizes),"largestComponentNodes":max(sizes,default=0)}
def export(data,city,origin_lon,origin_lat,scale=1.0):
    if data.get("type")!="FeatureCollection":raise ValueError("Expected GeoJSON FeatureCollection")
    cos_lat=math.cos(math.radians(origin_lat));roads=[]
    for feature in data.get("features",[]):
        p=feature.get("properties") or {};g=feature.get("geometry") or {}
        if p.get("city_id")!=city or g.get("type")!="LineString":continue
        coords=g.get("coordinates") or []
        if len(coords)<2:continue
        points=[]
        for lon,lat,*_ in coords:
            x=(float(lon)-origin_lon)*111320*cos_lat*scale;z=(float(lat)-origin_lat)*110540*scale
            if not points or (x-points[-1][0])**2+(z-points[-1][1])**2>.01:points.append([round(x,3),round(z,3)])
        if len(points)<2:continue
        cls=p.get("highway","residential");way=str(p.get("osm_way_id",""));segment=int(p.get("segment_index",0))
        roads.append({"osmWayId":way,"segmentIndex":segment,"name":p.get("name") or p.get("name_en") or p.get("name_ur") or "","highway":cls,"widthMeters":WIDTHS.get(cls,5.0),"oneway":str(p.get("oneway","no")),"surface":p.get("surface",""),"bridge":p.get("bridge","no"),"tunnel":p.get("tunnel","no"),"layer":int(p.get("layer") or (1 if p.get("bridge","no") not in ("no","",None) else -1 if p.get("tunnel","no") not in ("no","",None) else 0)),"ref":p.get("ref",""),"lanes":p.get("lanes",""),"maxspeed":p.get("maxspeed",""),"access":p.get("access",""),"osmNodeIds":p.get("osm_node_ids") or [],"points":points})
    graph=_graph(roads)
    return {"schemaVersion":3,"cityId":city,"coordinateSystem":"local-meters-xz-equirectangular","origin":{"longitude":origin_lon,"latitude":origin_lat},"metersScale":scale,"source":"OpenStreetMap contributors","license":"ODbL-1.0","attribution":"© OpenStreetMap contributors","roadCount":len(roads),"roads":roads,"graph":graph}
def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument("geojson",type=Path);p.add_argument("--city",required=True);p.add_argument("--origin-lon",required=True,type=float);p.add_argument("--origin-lat",required=True,type=float);p.add_argument("--scale",type=float,default=1);p.add_argument("--output",required=True,type=Path);a=p.parse_args()
    if a.scale<=0:raise SystemExit("--scale must be positive")
    out=export(json.loads(a.geojson.read_text(encoding="utf-8")),a.city,a.origin_lon,a.origin_lat,a.scale);a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(out,ensure_ascii=False,separators=(",",":")),encoding="utf-8")
    print(json.dumps({"city":a.city,"roads":out["roadCount"],"nodes":len(out["graph"]["nodes"]),"directed_edges":out["graph"]["directedEdgeCount"],"components":out["graph"]["connectedComponentCount"]},indent=2))
if __name__=="__main__":main()