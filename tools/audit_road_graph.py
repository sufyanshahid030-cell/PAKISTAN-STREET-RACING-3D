#!/usr/bin/env python3
"""Validate exported city road graph integrity and report routing diagnostics."""
import argparse,json,math
from collections import defaultdict,deque
from pathlib import Path

def audit(data):
    errors=[];warnings=[]
    graph=data.get("graph") or {};nodes=graph.get("nodes") or [];edges=graph.get("edges") or []
    ids=[n.get("id") for n in nodes];known=set(ids)
    if len(known)!=len(ids):errors.append("duplicate node IDs")
    for n in nodes:
        if not isinstance(n.get("x"),(int,float)) or not isinstance(n.get("z"),(int,float)) or not math.isfinite(n["x"]) or not math.isfinite(n["z"]):errors.append("invalid node coordinate: "+str(n.get("id")))
    seen=set();adj=defaultdict(list);undirected=defaultdict(set);isolated=set(known)
    for i,e in enumerate(edges):
        a,b=e.get("fromNode"),e.get("toNode")
        if a not in known or b not in known:errors.append(f"edge {i} references missing endpoint");continue
        if a==b:errors.append(f"edge {i} is a self-loop");continue
        length=e.get("lengthMeters")
        if length is not None and (not isinstance(length,(int,float)) or not math.isfinite(length) or length<=0):errors.append(f"edge {i} has invalid lengthMeters");continue
        key=(a,b,str(e.get("osmWayId","")) )
        if key in seen:errors.append(f"duplicate directed edge {key}")
        seen.add(key);adj[a].append((b,float(e.get("lengthMeters",0) or 0)));undirected[a].add(b);undirected[b].add(a);isolated.discard(a);isolated.discard(b)
    if isolated:warnings.append(f"{len(isolated)} isolated graph nodes")
    unseen=set(known);components=[]
    while unseen:
        start=unseen.pop();q=[start];size=0
        while q:
            cur=q.pop();size+=1
            for nxt in undirected[cur]:
                if nxt in unseen:unseen.remove(nxt);q.append(nxt)
        components.append(size)
    if edges and components and max(components)<len(nodes):warnings.append(f"graph has {len(components)} disconnected components")
    if graph.get("directedEdgeCount")!=len(edges):errors.append("directedEdgeCount does not match edge array")
    if graph.get("connectedComponentCount")!=len(components):warnings.append("connectedComponentCount metadata does not match recomputed components")
    return {"valid":not errors,"cityId":data.get("cityId"),"nodeCount":len(nodes),"edgeCount":len(edges),"componentCount":len(components),"largestComponentNodes":max(components,default=0),"isolatedNodeCount":len(isolated),"errors":errors,"warnings":warnings}

def shortest_path(data,start,end):
    """Dijkstra route over directed edges; returns node IDs and metre cost."""
    import heapq
    graph=data.get("graph") or {};nodes={n["id"] for n in graph.get("nodes",[])}
    if start not in nodes or end not in nodes:raise ValueError("start/end node is absent")
    adj=defaultdict(list)
    node_by_id={n["id"]:n for n in graph.get("nodes",[])}
    for e in graph.get("edges",[]):
        if e.get("fromNode") in nodes and e.get("toNode") in nodes:
            a=node_by_id[e["fromNode"]];b=node_by_id[e["toNode"]]
            length=e.get("lengthMeters")
            if length is None:length=math.hypot(float(a["x"])-float(b["x"]),float(a["z"])-float(b["z"]))
            adj[e["fromNode"]].append((e["toNode"],float(length)))
    dist={start:0.0};prev={};heap=[(0.0,start)]
    while heap:
        cost,node=heapq.heappop(heap)
        if cost!=dist.get(node):continue
        if node==end:break
        for nxt,length in adj[node]:
            new=cost+length
            if new<dist.get(nxt,float("inf")):dist[nxt]=new;prev[nxt]=node;heapq.heappush(heap,(new,nxt))
    if end not in dist:return {"reachable":False,"nodePath":[],"distanceMeters":None}
    path=[end]
    while path[-1]!=start:path.append(prev[path[-1]])
    path.reverse()
    return {"reachable":True,"nodePath":path,"distanceMeters":round(dist[end],2)}

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument("map",type=Path);p.add_argument("--route",nargs=2,metavar=("START_NODE","END_NODE"));a=p.parse_args()
    data=json.loads(a.map.read_text(encoding="utf-8"));result=audit(data)
    if a.route:result["route"]=shortest_path(data,*a.route)
    print(json.dumps(result,indent=2))
    raise SystemExit(0 if result["valid"] else 1)
if __name__=="__main__":main()
