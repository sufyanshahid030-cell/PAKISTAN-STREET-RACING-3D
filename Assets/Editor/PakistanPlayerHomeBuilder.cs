#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>Builds the player's permanent luxury estate in the Sahiwal starting hub.</summary>
public static class PakistanPlayerHomeBuilder
{
    [MenuItem("PSR/Worlds/Build Player Luxury Home - Sahiwal")]
    public static void BuildSahiwal()
    {
        if (GameObject.Find("PLAYER OWNED ESTATE - SAHIWAL") != null)
            Object.DestroyImmediate(GameObject.Find("PLAYER OWNED ESTATE - SAHIWAL"));
        GameObject root = new GameObject("PLAYER OWNED ESTATE - SAHIWAL");
        Vector3 plot = new Vector3(150f, 0f, -145f);
        BuildPart(root.transform, "Estate Plot", plot + Vector3.down * 0.72f, new Vector3(104f, 0.35f, 94f), new Color(0.20f,0.30f,0.19f));
        BuildPart(root.transform, "Grand House Main Structure", plot + new Vector3(0f, 7f, 8f), new Vector3(42f,14f,30f), new Color(0.78f,0.73f,0.63f));
        BuildPart(root.transform, "Upper Floor", plot + new Vector3(0f, 15f, 8f), new Vector3(34f,4f,24f), new Color(0.84f,0.80f,0.70f));
        BuildPart(root.transform, "Front Entrance Portico", plot + new Vector3(0f,5f,-10f), new Vector3(18f,10f,8f), new Color(0.68f,0.62f,0.52f));
        BuildPart(root.transform, "Main Roof", plot + new Vector3(0f,17.4f,8f), new Vector3(44f,1.2f,32f), new Color(0.16f,0.19f,0.22f));
        for(int side=-1;side<=1;side+=2)
        {
            BuildPart(root.transform,"Grand Pillar "+side,plot+new Vector3(side*8f,5f,-14.5f),new Vector3(1.2f,10f,1.2f),new Color(0.91f,0.87f,0.76f));
            BuildPart(root.transform,"Balcony Wing "+side,plot+new Vector3(side*13f,12f,0f),new Vector3(8f,1f,12f),new Color(0.60f,0.63f,0.62f));
            BuildPart(root.transform,"Balcony Glass "+side,plot+new Vector3(side*13f,13.3f,0f),new Vector3(7.5f,1.5f,0.12f),new Color(0.18f,0.48f,0.57f));
            BuildPart(root.transform,"Garage Bay "+side,plot+new Vector3(side*15f,3.2f,-13f),new Vector3(10f,6.4f,0.4f),new Color(0.12f,0.15f,0.18f));
        }
        for(int i=-1;i<=1;i++)
        {
            BuildPart(root.transform,"Front Window "+i,plot+new Vector3(i*11f,9f,-7.15f),new Vector3(5f,4f,0.18f),new Color(0.10f,0.30f,0.38f));
            BuildPart(root.transform,"Upper Window "+i,plot+new Vector3(i*9f,15f,-4.2f),new Vector3(4.2f,2.5f,0.18f),new Color(0.10f,0.30f,0.38f));
        }
        BuildPart(root.transform,"Grand Driveway",plot+new Vector3(0f,-0.42f,-35f),new Vector3(34f,0.18f,42f),new Color(0.25f,0.27f,0.28f));
        BuildPart(root.transform,"Circular Fountain Base",plot+new Vector3(0f,-0.35f,-42f),new Vector3(12f,0.35f,12f),new Color(0.63f,0.67f,0.68f),PrimitiveType.Cylinder);
        BuildPart(root.transform,"Fountain Water",plot+new Vector3(0f,0.05f,-42f),new Vector3(8f,0.12f,8f),new Color(0.10f,0.48f,0.65f),PrimitiveType.Cylinder);
        BuildPart(root.transform,"Swimming Pool",plot+new Vector3(30f,-0.35f,15f),new Vector3(15f,0.45f,27f),new Color(0.05f,0.39f,0.58f));
        BuildPart(root.transform,"Pool Deck",plot+new Vector3(30f,-0.52f,15f),new Vector3(20f,0.22f,32f),new Color(0.68f,0.65f,0.57f));
        BuildPart(root.transform,"Boundary Wall Front",plot+new Vector3(0f,2f,-46f),new Vector3(104f,4f,1.4f),new Color(0.72f,0.69f,0.60f));
        BuildPart(root.transform,"Boundary Wall Rear",plot+new Vector3(0f,2f,46f),new Vector3(104f,4f,1.4f),new Color(0.72f,0.69f,0.60f));
        for(int side=-1;side<=1;side+=2)
            BuildPart(root.transform,"Boundary Side Wall "+side,plot+new Vector3(side*51f,2f,0f),new Vector3(1.4f,4f,92f),new Color(0.72f,0.69f,0.60f));
        BuildPart(root.transform,"Estate Main Gate",plot+new Vector3(0f,2.2f,-46f),new Vector3(16f,4.4f,0.7f),new Color(0.10f,0.13f,0.16f));
        BuildPart(root.transform,"Estate Gate Sign",plot+new Vector3(0f,5.5f,-46f),new Vector3(20f,1.2f,0.6f),new Color(0.06f,0.08f,0.10f));
        BuildPart(root.transform,"Guard House",plot+new Vector3(-43f,2.2f,-39f),new Vector3(8f,4.4f,7f),new Color(0.68f,0.65f,0.57f));
        for(int i=0;i<10;i++)
        {
            float x=-38f+i*8.4f;
            BuildPart(root.transform,"Garden Tree Trunk "+i,plot+new Vector3(x,2f,32f),new Vector3(0.8f,4f,0.8f),new Color(0.30f,0.18f,0.09f),PrimitiveType.Cylinder);
            BuildPart(root.transform,"Garden Tree Crown "+i,plot+new Vector3(x,5f,32f),new Vector3(4f,4f,4f),new Color(0.12f,0.34f,0.16f),PrimitiveType.Sphere);
        }
        GameObject trigger = new GameObject("Player Home Interaction Zone");
        trigger.transform.SetParent(root.transform,false);
        trigger.transform.position = plot + new Vector3(0f,1.5f,-28f);
        BoxCollider zone=trigger.AddComponent<BoxCollider>();
        zone.isTrigger=true;
        zone.size=new Vector3(38f,5f,24f);
        trigger.AddComponent<PakistanPlayerHome>();
        GameObject label=new GameObject("PLAYER HOME - SAHIWAL NAMEPLATE");
        label.transform.position=plot+new Vector3(0f,7f,-48f);
        TextMesh text=label.AddComponent<TextMesh>();
        text.text="YOUR HOME";
        text.fontSize=72;
        text.characterSize=0.12f;
        text.anchor=TextAnchor.MiddleCenter;
        text.color=new Color(0.95f,0.83f,0.48f);
        Debug.Log("Built player-owned luxury estate greybox in Sahiwal.");
    }

    private static void BuildPart(Transform parent,string name,Vector3 position,Vector3 scale,Color color,PrimitiveType type=PrimitiveType.Cube)
    {
        GameObject part=GameObject.CreatePrimitive(type);
        part.name=name;
        part.transform.SetParent(parent,true);
        part.transform.position=position;
        part.transform.localScale=scale;
        Renderer renderer=part.GetComponent<Renderer>();
        if(renderer!=null)
        {
            Material material=new Material(Shader.Find("Universal Render Pipeline/Lit"));
            if(material.shader==null) material=new Material(Shader.Find("Standard"));
            material.color=color;
            renderer.sharedMaterial=material;
        }
        Collider collider=part.GetComponent<Collider>();
        if(collider!=null && name!="Player Home Interaction Zone") Object.DestroyImmediate(collider);
    }
}
#endif
