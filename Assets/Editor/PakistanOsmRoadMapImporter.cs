#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

[Serializable] public class PakistanRoadMapData { public int schemaVersion; public string cityId; public string coordinateSystem; public string source; public string attribution; public int roadCount; public PakistanRoadFeature[] roads; public PakistanRoadGraph graph; }
[Serializable] public class PakistanRoadGraph { public PakistanRoadNode[] nodes; public PakistanRoadEdge[] edges; public int directedEdgeCount; public int connectedComponentCount; public int largestComponentNodes; }
[Serializable] public class PakistanRoadNode { public string id; public float x; public float z; }
[Serializable] public class PakistanRoadEdge { public string fromNode; public string toNode; public string osmWayId; public string name; public string highway; public float widthMeters; public string surface; }
[Serializable] public class PakistanRoadFeature { public string osmWayId; public string name; public string highway; public float widthMeters; public string oneway; public string surface; public float[][] points; }

public static class PakistanOsmRoadMapImporter
{
    [MenuItem("PSR/Maps/Import OSM Roads From Unity JSON...")]
    public static void ImportRoads()
    {
        string path=EditorUtility.OpenFilePanel("Select converted OSM road map JSON",Application.dataPath,"json"); if(string.IsNullOrEmpty(path))return;
        PakistanRoadMapData data; try{data=JsonUtility.FromJson<PakistanRoadMapData>(File.ReadAllText(path));}catch(Exception ex){EditorUtility.DisplayDialog("Map import failed",ex.Message,"OK");return;}
        if(data==null || data.schemaVersion!=2 || data.roads==null || data.graph==null || string.IsNullOrEmpty(data.cityId)){EditorUtility.DisplayDialog("Invalid map","Expected schemaVersion 2 road and graph data.","OK");return;}
        GameObject root=new GameObject("OSM Verified Road Data - "+data.cityId); int created=0;
        foreach(var road in data.roads){if(road==null||road.points==null||road.points.Length<2)continue;GameObject go=BuildRoad(road);if(go!=null){go.transform.SetParent(root.transform,false);created++;}}
        GameObject graphRoot=new GameObject("Directed Road Graph - "+data.cityId);graphRoot.transform.SetParent(root.transform,false);
        var graphComponent=graphRoot.AddComponent<PakistanImportedRoadGraph>();graphComponent.Initialize(data.graph);
        var attribution=new GameObject("Map Attribution - © OpenStreetMap contributors");attribution.transform.SetParent(root.transform,false);
        Undo.RegisterCreatedObjectUndo(root,"Import OSM city roads");Selection.activeGameObject=root;
        Debug.Log("Imported "+created+" OSM road ways and "+data.graph.nodes.Length+" graph nodes / "+data.graph.edges.Length+" directed edges for "+data.cityId+". Validate topology and coverage in Unity. Attribution: "+data.attribution);
        EditorUtility.DisplayDialog("OSM road import complete","Road meshes: "+created+"\nGraph nodes: "+data.graph.nodes.Length+"\nDirected edges: "+data.graph.edges.Length+"\nConnected components: "+data.graph.connectedComponentCount+"\nGeometry/topology still requires visual validation.","OK");
    }
    private static GameObject BuildRoad(PakistanRoadFeature road){int n=road.points.Length;Vector3[] v=new Vector3[n*2];for(int i=0;i<n;i++){Vector2 prev=ToV2(road.points[Mathf.Max(0,i-1)]),next=ToV2(road.points[Mathf.Min(n-1,i+1)]);Vector2 dir=(next-prev).normalized;if(dir.sqrMagnitude<0.0001f)dir=Vector2.right;Vector2 side=new Vector2(-dir.y,dir.x)*(Mathf.Max(2f,road.widthMeters)*0.5f);Vector2 p=ToV2(road.points[i]);v[i*2]=new Vector3(p.x+side.x,0,p.y+side.y);v[i*2+1]=new Vector3(p.x-side.x,0,p.y-side.y);}int[] t=new int[(n-1)*6];for(int i=0;i<n-1;i++){int k=i*6,j=i*2;t[k]=j;t[k+1]=j+2;t[k+2]=j+1;t[k+3]=j+1;t[k+4]=j+2;t[k+5]=j+3;}Mesh m=new Mesh();m.name="OSM Road "+road.osmWayId;m.indexFormat=v.Length>65535?UnityEngine.Rendering.IndexFormat.UInt32:UnityEngine.Rendering.IndexFormat.UInt16;m.vertices=v;m.triangles=t;m.RecalculateNormals();m.RecalculateBounds();GameObject go=new GameObject("OSM "+road.highway+" - "+(string.IsNullOrEmpty(road.name)?road.osmWayId:road.name));go.AddComponent<MeshFilter>().sharedMesh=m;go.AddComponent<MeshRenderer>().sharedMaterial=GetRoadMaterial();go.AddComponent<MeshCollider>().sharedMesh=m;go.isStatic=true;return go;}
    private static Vector2 ToV2(float[] p){return p==null||p.Length<2?Vector2.zero:new Vector2(p[0],p[1]);}
    private static Material roadMaterial;private static Material GetRoadMaterial(){if(roadMaterial!=null)return roadMaterial;Shader s=Shader.Find("Universal Render Pipeline/Lit");if(s==null)s=Shader.Find("Standard");roadMaterial=new Material(s);roadMaterial.name="OSM Road Asphalt - Imported";roadMaterial.color=new Color(.105f,.11f,.12f);return roadMaterial;}
}
public sealed class PakistanImportedRoadGraph:MonoBehaviour{[SerializeField] private PakistanRoadGraph graph;public PakistanRoadNode[] Nodes=>graph==null?Array.Empty<PakistanRoadNode>():graph.nodes;public PakistanRoadEdge[] Edges=>graph==null?Array.Empty<PakistanRoadEdge>():graph.edges;public int ConnectedComponentCount=>graph==null?0:graph.connectedComponentCount;public void Initialize(PakistanRoadGraph value){graph=value;}}
#endif