import importlib.util, json, sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
SPEC=importlib.util.spec_from_file_location("export_unity_roads",ROOT/"tools"/"export_unity_roads.py")
MOD=importlib.util.module_from_spec(SPEC); sys.modules[SPEC.name]=MOD; SPEC.loader.exec_module(MOD)

def test_exports_selected_city_to_local_meters():
    data={"type":"FeatureCollection","features":[
      {"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":7,"highway":"primary","name":"Multan Road"},"geometry":{"type":"LineString","coordinates":[[73.1,30.67],[73.101,30.67]]}},
      {"type":"Feature","properties":{"city_id":"lahore","osm_way_id":8,"highway":"residential"},"geometry":{"type":"LineString","coordinates":[[73.1,30.67],[73.102,30.67]]}}]}
    result=MOD.export(data,"sahiwal",73.1,30.67)
    assert result["roadCount"]==1 and result["cityId"]=="sahiwal"
    road=result["roads"][0]; assert road["name"]=="Multan Road" and road["widthMeters"]==12.0
    assert road["points"][0]==[0.0,0.0] and road["points"][1][0]>100

def test_empty_city_stays_empty():
    assert MOD.export({"type":"FeatureCollection","features":[]},"sahiwal",73.1,30.67)["roads"]==[]
