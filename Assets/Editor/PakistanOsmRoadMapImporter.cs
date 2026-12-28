#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

[Serializable] public class PakistanRoadMapData { public int schemaVersion; public string cityId; public string coordinateSystem; public string source; public string attribution; public int roadCount; public PakistanRoadFeature[] roads; }
[Serializable] public class PakistanRoadFeature { public string osmWayId; public string name; public string highway; public float widthMeters; public string oneway; public string surface; public float[][] points; }

public static class PakistanOsmRoadMapImporter
{
    [MenuItem("PSR/Maps/Import OSM Roads From Unity JSON...")]
    public static void ImportRoads()
    {
        string path=EditorUtility.OpenFilePanel("Select converted OSM road map JSON",Application.dataPath,"json");
        if(string.IsNullOrEmpty(path)) return;
        PakistanRoadMapData data;
        try { data=JsonUtility.FromJson<PakistanRoadMapData>(File.ReadAllText(path)); }
        catch(Exception ex) { EditorUtility.DisplayDialog("Map import failed",ex.Message,"OK"); return; }
        if(data==null || data.schemaVersion!=1 || data.roads==null || string.IsNullOrEmpty(data.cityId)) { EditorUtility.DisplayDialog("Invalid map","Expected schemaVersion 1 road map JSON.","OK"); return; }
        GameObject root=new GameObject("OSM Verified Road Data - "+data.cityId);
        root.transform.position=Vector3.zero;
        int created=0;
        foreach(var road in data.roads) { if(road==null || road.points==null || road.points.Length<2) continue; GameObject go=BuildRoad(road); if(go!=null) { go.transform.SetParent(root.transform,false); created++; } }
        var attribution=new GameObject("Map Attribution - © OpenStreetMap contributors"); attribution.transform.SetParent(root.transform,false);
        Undo.RegisterCreatedObjectUndo(root,"Import OSM city roads");
        Selection.activeGameObject=root;
        Debug.Log("Imported "+created+" OSM road ways for "+data.cityId+". Verify source coverage, scale, city boundary clipping and intersections before release. Attribution: "+data.attribution);
        EditorUtility.DisplayDialog("OSM road import complete","Imported "+created+" road ways. This is source geometry only; junction topology, sidewalks, markings and city completeness are not guaranteed.","OK");
    }
    private static GameObject BuildRoad(PakistanRoadFeature road)
    {
        int n=road.points.Length; Vector3[] vertices=new Vector3[n*2];
        for(int i=0;i<n;i++) { Vector2 prev=ToV2(road.points[Mathf.Max(0,i-1)]); Vector2 next=ToV2(road.points[Mathf.Min(n-1,i+1)]); Vector2 dir=(next-prev).normalized; if(dir.sqrMagnitude<0.0001f) dir=Vector2.right; Vector2 side=new Vector2(-dir.y,dir.x)*(Mathf.Max(2f,road.widthMeters)*0.5f); Vector2 p=ToV2(road.points[i]); vertices[i*2]=new Vector3(p.x+side.x,0f,p.y+side.y); vertices[i*2+1]=new Vector3(p.x-side.x,0f,p.y-side.y); }
        int[] triangles=new int[(n-1)*6]; for(int i=0;i<n-1;i++){ int k=i*6,v=i*2; triangles[k]=v; triangles[k+1]=v+2; triangles[k+2]=v+1; triangles[k+3]=v+1; triangles[k+4]=v+2; triangles[k+5]=v+3; }
        Mesh mesh=new Mesh(); mesh.name="OSM Road "+road.osmWayId; mesh.indexFormat=vertices.Length>65535?UnityEngine.Rendering.IndexFormat.UInt32:UnityEngine.Rendering.IndexFormat.UInt16; mesh.vertices=vertices; mesh.triangles=triangles; mesh.RecalculateNormals(); mesh.RecalculateBounds();
        GameObject go=new GameObject("OSM "+road.highway+" - "+(string.IsNullOrEmpty(road.name)?road.osmWayId:road.name)); var filter=go.AddComponent<MeshFilter>(); filter.sharedMesh=mesh; var renderer=go.AddComponent<MeshRenderer>(); renderer.sharedMaterial=GetRoadMaterial(); go.AddComponent<MeshCollider>().sharedMesh=mesh; go.isStatic=true; return go;
    }
    private static Vector2 ToV2(float[] p) { return p==null||p.Length<2?Vector2.zero:new Vector2(p[0],p[1]); }
    private static Material roadMaterial;
    private static Material GetRoadMaterial() { if(roadMaterial!=null)return roadMaterial; Shader s=Shader.Find("Universal Render Pipeline/Lit"); if(s==null)s=Shader.Find("Standard"); roadMaterial=new Material(s); roadMaterial.name="OSM Road Asphalt - Imported"; roadMaterial.color=new Color(0.105f,0.11f,0.12f); return roadMaterial; }
}
#endif