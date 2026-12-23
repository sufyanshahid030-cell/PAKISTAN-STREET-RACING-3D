#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using PakistanStreetRacing;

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
        BuildPart(root.transform, "Ground Floor Interior Base", plot + new Vector3(0f,0.25f,8f), new Vector3(42f,0.5f,30f), new Color(0.55f,0.52f,0.46f));
        BuildHouseWalls(root.transform, plot, 0f, "Ground Floor");
        BuildPart(root.transform, "Upper Floor Front Landing Slab", plot + new Vector3(0f,14.2f,-1f), new Vector3(34f,0.5f,6f), new Color(0.62f,0.59f,0.53f));
        BuildPart(root.transform, "Upper Floor Rear Slab", plot + new Vector3(0f,14.2f,16f), new Vector3(34f,0.5f,8f), new Color(0.62f,0.59f,0.53f));
        BuildHouseWalls(root.transform, plot, 14f, "Upper Floor");
        BuildLuxuryInteriors(root.transform, plot);
        BuildInteriorDoors(root.transform, plot);
        BuildPart(root.transform, "Front Entrance Portico", plot + new Vector3(0f,5f,-10f), new Vector3(18f,10f,8f), new Color(0.68f,0.62f,0.52f));
        BuildPart(root.transform, "Main Roof", plot + new Vector3(0f,21.8f,8f), new Vector3(44f,1.2f,32f), new Color(0.16f,0.19f,0.22f));
        for(int side=-1;side<=1;side+=2)
        {
            BuildPart(root.transform,"Grand Pillar "+side,plot+new Vector3(side*8f,5f,-14.5f),new Vector3(1.2f,10f,1.2f),new Color(0.91f,0.87f,0.76f));
            BuildPart(root.transform,"Balcony Wing "+side,plot+new Vector3(side*13f,12f,0f),new Vector3(8f,1f,12f),new Color(0.60f,0.63f,0.62f));
            BuildPart(root.transform,"Balcony Glass "+side,plot+new Vector3(side*13f,13.3f,0f),new Vector3(7.5f,1.5f,0.12f),new Color(0.18f,0.48f,0.57f));

        }
        for(int i=-1;i<=1;i++)
        {
            BuildPart(root.transform,"Front Window "+i,plot+new Vector3(i*11f,9f,-7.15f),new Vector3(5f,4f,0.18f),new Color(0.10f,0.30f,0.38f));
            BuildPart(root.transform,"Upper Window "+i,plot+new Vector3(i*9f,15f,-4.2f),new Vector3(4.2f,2.5f,0.18f),new Color(0.10f,0.30f,0.38f));
        }
        BuildPart(root.transform,"Grand Driveway",plot+new Vector3(0f,-0.42f,-35f),new Vector3(34f,0.18f,42f),new Color(0.25f,0.27f,0.28f));
        BuildPart(root.transform,"Circular Fountain Base",plot+new Vector3(0f,-0.35f,-42f),new Vector3(12f,0.35f,12f),new Color(0.63f,0.67f,0.68f),PrimitiveType.Cylinder);
        BuildPart(root.transform,"Fountain Water",plot+new Vector3(0f,0.05f,-42f),new Vector3(8f,0.12f,8f),new Color(0.10f,0.48f,0.65f),PrimitiveType.Cylinder);
        BuildPart(root.transform,"Pool Basin Bottom",plot+new Vector3(30f,-1.15f,15f),new Vector3(15f,0.45f,27f),new Color(0.22f,0.35f,0.39f));
        GameObject poolWater = BuildPart(root.transform,"Swimming Pool",plot+new Vector3(30f,-0.60f,15f),new Vector3(14.5f,0.10f,26.5f),new Color(0.05f,0.39f,0.58f));
        // Four deck borders leave the water visible below deck height.
        BuildPart(root.transform,"Pool Deck Left",plot+new Vector3(20.5f,-0.52f,15f),new Vector3(2f,0.22f,32f),new Color(0.68f,0.65f,0.57f));
        BuildPart(root.transform,"Pool Deck Right",plot+new Vector3(39.5f,-0.52f,15f),new Vector3(2f,0.22f,32f),new Color(0.68f,0.65f,0.57f));
        BuildPart(root.transform,"Pool Deck Front",plot+new Vector3(30f,-0.52f,0.5f),new Vector3(20f,0.22f,3f),new Color(0.68f,0.65f,0.57f));
        BuildPart(root.transform,"Pool Deck Rear",plot+new Vector3(30f,-0.52f,29.5f),new Vector3(20f,0.22f,3f),new Color(0.68f,0.65f,0.57f));
        BuildPart(root.transform,"Boundary Wall Front Left",plot+new Vector3(-30.5f,2f,-46f),new Vector3(43f,4f,1.4f),new Color(0.72f,0.69f,0.60f));
        BuildPart(root.transform,"Boundary Wall Front Right",plot+new Vector3(30.5f,2f,-46f),new Vector3(43f,4f,1.4f),new Color(0.72f,0.69f,0.60f));
        BuildPart(root.transform,"Boundary Wall Rear",plot+new Vector3(0f,2f,46f),new Vector3(104f,4f,1.4f),new Color(0.72f,0.69f,0.60f));
        for(int side=-1;side<=1;side+=2)
            BuildPart(root.transform,"Boundary Side Wall "+side,plot+new Vector3(side*51f,2f,0f),new Vector3(1.4f,4f,92f),new Color(0.72f,0.69f,0.60f));
        GameObject mainGate = BuildPart(root.transform,"Estate Main Gate",plot+new Vector3(0f,2.2f,-46f),new Vector3(16f,4.4f,0.7f),new Color(0.10f,0.13f,0.16f));
        mainGate.AddComponent<PakistanPlayerHomeGate>();
        BuildPart(root.transform,"Estate Gate Sign",plot+new Vector3(0f,5.5f,-46f),new Vector3(20f,1.2f,0.6f),new Color(0.06f,0.08f,0.10f));
        BuildPart(root.transform,"Guard House",plot+new Vector3(-43f,2.2f,-39f),new Vector3(8f,4.4f,7f),new Color(0.68f,0.65f,0.57f));
        for(int i=0;i<10;i++)
        {
            float x=-38f+i*8.4f;
            BuildPart(root.transform,"Garden Tree Trunk "+i,plot+new Vector3(x,2f,32f),new Vector3(0.8f,4f,0.8f),new Color(0.30f,0.18f,0.09f),PrimitiveType.Cylinder);
            BuildPart(root.transform,"Garden Tree Crown "+i,plot+new Vector3(x,5f,32f),new Vector3(4f,4f,4f),new Color(0.12f,0.34f,0.16f),PrimitiveType.Sphere);
        }
        // Four private collection display bays sit inside the gated driveway.
        Transform[] collectionSlots = new Transform[4];
        for (int i = 0; i < collectionSlots.Length; i++)
        {
            int row = i / 2;
            int column = i % 2;
            float x = column == 0 ? -10f : 10f;
            float z = -18f - row * 11f;
            BuildPart(root.transform,"Collection Parking Pad "+(i+1),plot+new Vector3(x,-0.30f,z),new Vector3(7f,0.16f,9f),new Color(0.16f,0.18f,0.20f));
            GameObject slot = new GameObject("Player Collection Display Slot "+(i+1));
            slot.transform.SetParent(root.transform,false);
            slot.transform.position = plot + new Vector3(x,0.05f,z);
            collectionSlots[i] = slot.transform;
            CreateRoomLabel(root.transform,"COLLECTION BAY "+(i+1),plot+new Vector3(x,1.1f,z-4.2f));
        }
        GameObject collection = new GameObject("Player Home Car Collection");
        collection.transform.SetParent(root.transform,false);
        PakistanPlayerHomeGarage homeGarage = collection.AddComponent<PakistanPlayerHomeGarage>();
        homeGarage.Configure(collectionSlots);

        // Perimeter security trigger stays inside the compound walls.
        GameObject securityZone = new GameObject("Player Home Security Detection Zone");
        securityZone.transform.SetParent(root.transform,false);
        securityZone.transform.position = plot + new Vector3(0f,3f,0f);
        BoxCollider securityCollider = securityZone.AddComponent<BoxCollider>();
        securityCollider.isTrigger = true;
        securityCollider.size = new Vector3(96f,7f,86f);
        GameObject beacon = new GameObject("Estate Security Alarm Beacon");
        beacon.transform.SetParent(root.transform,false);
        beacon.transform.position = plot + new Vector3(-44f,5f,-34f);
        Light alarmLight = beacon.AddComponent<Light>();
        alarmLight.type = LightType.Point;
        alarmLight.range = 16f;
        alarmLight.intensity = 0f;
        alarmLight.color = new Color(1f,0.08f,0.04f);
        PakistanHomeSecuritySystem security = securityZone.AddComponent<PakistanHomeSecuritySystem>();
        security.Configure(alarmLight);

        // Four visible CCTV housings on the estate corners.
        for (int i = 0; i < 4; i++)
        {
            float sx = (i % 2 == 0 ? -1f : 1f) * 47f;
            float sz = (i < 2 ? -1f : 1f) * 40f;
            GameObject cameraHousing = BuildPart(root.transform,"CCTV Camera Housing "+(i+1),plot+new Vector3(sx,6f,sz),new Vector3(1.2f,0.7f,1.8f),new Color(0.08f,0.10f,0.12f));
            cameraHousing.AddComponent<PakistanHomeSecurityCamera>();
            GameObject cameraLens = BuildPart(cameraHousing.transform,"CCTV Camera Lens "+(i+1),cameraHousing.transform.position+new Vector3(0f,-0.2f,sz<0f?0.9f:-0.9f),new Vector3(0.42f,0.42f,0.3f),new Color(0.12f,0.52f,0.70f),PrimitiveType.Sphere);
        }

        // Two animated private garage shutters at the front of the mansion.
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject shutter = BuildPart(root.transform,"Private Garage Door "+side,
                plot + new Vector3(side*15f,3.2f,-6.5f),new Vector3(9.6f,5.8f,0.55f),
                new Color(0.10f,0.14f,0.18f));
            shutter.AddComponent<PakistanPlayerHomeGarageDoor>().Configure("PSR_PlayerHome_GarageDoor_"+side);
        }

        // Elevator cabin and shaft between ground and upper floor.
        GameObject liftRoot = new GameObject("Luxury Home Elevator");
        liftRoot.transform.SetParent(root.transform,false);
        liftRoot.transform.position = plot + new Vector3(-18f,0f,10f);
        BoxCollider liftTrigger = liftRoot.AddComponent<BoxCollider>();
        liftTrigger.isTrigger = true;
        liftTrigger.size = new Vector3(5.2f,22f,5.2f);
        BuildPart(liftRoot.transform,"Elevator Shaft Back",plot + new Vector3(-18f,10.5f,12.3f),new Vector3(4.8f,21f,0.35f),new Color(0.24f,0.28f,0.31f));
        BuildPart(liftRoot.transform,"Elevator Shaft Left",plot + new Vector3(-20.4f,10.5f,10f),new Vector3(0.35f,21f,4.6f),new Color(0.24f,0.28f,0.31f));
        BuildPart(liftRoot.transform,"Elevator Shaft Right",plot + new Vector3(-15.6f,10.5f,10f),new Vector3(0.35f,21f,4.6f),new Color(0.24f,0.28f,0.31f));
        GameObject liftCabin = new GameObject("Elevator Cabin Platform");
        liftCabin.transform.SetParent(liftRoot.transform,false);
        liftCabin.transform.localPosition = new Vector3(0f,0.25f,0f);
        BuildPart(liftCabin.transform,"Lift Cabin Floor",Vector3.zero,new Vector3(4.2f,0.35f,4.2f),new Color(0.60f,0.58f,0.53f));
        BuildPart(liftCabin.transform,"Lift Cabin Rear",plot + new Vector3(-18f,2.35f,11.95f),new Vector3(4.2f,4.2f,0.18f),new Color(0.18f,0.23f,0.27f));
        BuildPart(liftCabin.transform,"Lift Cabin Left",plot + new Vector3(-20f,2.35f,10f),new Vector3(0.18f,4.2f,4f),new Color(0.18f,0.23f,0.27f));
        BuildPart(liftCabin.transform,"Lift Cabin Right",plot + new Vector3(-16f,2.35f,10f),new Vector3(0.18f,4.2f,4f),new Color(0.18f,0.23f,0.27f));
        GameObject liftDoorLeft = BuildPart(liftCabin.transform,"Lift Door Left",plot + new Vector3(-19f,2.35f,8.05f),new Vector3(2f,4.2f,0.16f),new Color(0.40f,0.46f,0.49f));
        GameObject liftDoorRight = BuildPart(liftCabin.transform,"Lift Door Right",plot + new Vector3(-17f,2.35f,8.05f),new Vector3(2f,4.2f,0.16f),new Color(0.40f,0.46f,0.49f));
        PakistanPlayerHomeElevator lift = liftRoot.AddComponent<PakistanPlayerHomeElevator>();
        lift.Configure(liftCabin.transform,liftDoorLeft.transform,liftDoorRight.transform);

        // Poolside interaction area and a visible ladder.
        GameObject poolZone = new GameObject("Player Home Pool Interaction Zone");
        poolZone.transform.SetParent(root.transform,false);
        poolZone.transform.position = plot + new Vector3(30f,1.2f,15f);
        BoxCollider poolTrigger = poolZone.AddComponent<BoxCollider>();
        poolTrigger.isTrigger = true;
        poolTrigger.size = new Vector3(20f,4f,32f);
        poolZone.AddComponent<PakistanPlayerHomePool>().Configure(poolWater.transform);
        BuildPart(root.transform,"Pool Ladder Left",plot+new Vector3(24f,1.2f,1.8f),new Vector3(0.16f,2.4f,0.16f),new Color(0.72f,0.74f,0.75f));
        BuildPart(root.transform,"Pool Ladder Right",plot+new Vector3(26f,1.2f,1.8f),new Vector3(0.16f,2.4f,0.16f),new Color(0.72f,0.74f,0.75f));

        // Estate guard with a short patrol route by the main entrance.
        GameObject guard = new GameObject("Player Home Security Guard");
        guard.transform.SetParent(root.transform,false);
        guard.transform.position = plot + new Vector3(-43f,0.1f,-31f);
        BuildPart(guard.transform,"Guard Body",plot + new Vector3(-43f,1.2f,-31f),new Vector3(0.85f,1.35f,0.48f),new Color(0.08f,0.18f,0.28f),PrimitiveType.Capsule);
        BuildPart(guard.transform,"Guard Head",plot + new Vector3(-43f,2.15f,-31f),new Vector3(0.58f,0.62f,0.58f),new Color(0.66f,0.48f,0.36f),PrimitiveType.Sphere);
        BuildPart(guard.transform,"Guard Cap",plot + new Vector3(-43f,2.48f,-31f),new Vector3(0.68f,0.18f,0.68f),new Color(0.06f,0.10f,0.16f));
        BuildPart(guard.transform,"Guard Belt",plot + new Vector3(-43f,0.82f,-31f),new Vector3(0.9f,0.16f,0.52f),new Color(0.12f,0.12f,0.12f));
        guard.AddComponent<PakistanHomeSecurityGuard>().Configure(
            plot + new Vector3(-43f,0.1f,-31f),plot + new Vector3(-35f,0.1f,-31f));

        GameObject trigger = new GameObject("Player Home Interaction Zone");
        trigger.transform.SetParent(root.transform,false);
        trigger.transform.position = plot + new Vector3(0f,1.5f,-28f);
        BoxCollider zone=trigger.AddComponent<BoxCollider>();
        zone.isTrigger=true;
        zone.size=new Vector3(38f,5f,24f);
        // Room lighting groups: warm lounge, kitchen, master suite and entertainment spaces.
        Light[] roomLights = new Light[4];
        string[] roomNames = { "Lounge", "Kitchen", "Master Suite", "Gaming & Gym" };
        Vector3[] roomPositions = {
            plot + new Vector3(-10f,5.8f,5f), plot + new Vector3(15f,5.8f,17f),
            plot + new Vector3(-12f,19.5f,5f), plot + new Vector3(12f,19.5f,12f)
        };
        for (int i = 0; i < roomLights.Length; i++)
        {
            GameObject fixture = new GameObject("Ceiling Light - " + roomNames[i]);
            fixture.transform.SetParent(root.transform,false);
            fixture.transform.position = roomPositions[i];
            Light roomLight = fixture.AddComponent<Light>();
            roomLight.type = LightType.Point;
            roomLight.range = 13f;
            roomLight.intensity = 1.15f;
            roomLight.color = new Color(1f,0.82f,0.61f);
            roomLights[i] = roomLight;
        }
        PakistanPlayerHomeLifestyle lifestyle = root.AddComponent<PakistanPlayerHomeLifestyle>();
        lifestyle.Configure(roomLights, guard.transform, mainGate.GetComponent<PakistanPlayerHomeGate>());
        BuildFurnitureZones(root.transform, plot, lifestyle);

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



    private static void BuildInteriorDoors(Transform root, Vector3 plot)
    {
        CreateInteriorDoor(root, plot, "Lounge Room Door", 0f, 5.5f, 2.4f, 5.8f, "PSR_PlayerHome_Door_Lounge");
        CreateInteriorDoor(root, plot, "Kitchen Room Door", 10f, 5.5f, 2.4f, 5.8f, "PSR_PlayerHome_Door_Kitchen");
        CreateInteriorDoor(root, plot, "Master Suite Door", 0f, 19.5f, 2.4f, 5.8f, "PSR_PlayerHome_Door_Master");
        CreateInteriorDoor(root, plot, "Gaming Gym Door", 10f, 19.5f, 2.4f, 5.8f, "PSR_PlayerHome_Door_Gaming");
    }

    private static void CreateInteriorDoor(Transform root, Vector3 plot, string label,
        float x, float y, float width, float height, string saveKey)
    {
        GameObject panel = BuildPart(root, label + " Sliding Panel",
            plot + new Vector3(x, y, 5.5f), new Vector3(width, height, 0.22f),
            new Color(0.30f, 0.19f, 0.12f));
        GameObject zone = new GameObject(label + " Interaction");
        zone.transform.SetParent(root, false);
        zone.transform.position = plot + new Vector3(x, y, 5.5f);
        BoxCollider trigger = zone.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(4.2f, 5.5f, 4.2f);
        zone.AddComponent<PakistanHomeInteriorDoor>().Configure(panel.transform, saveKey);
    }

    private static void BuildFurnitureZones(Transform root, Vector3 plot, PakistanPlayerHomeLifestyle lifestyle)
    {
        CreateActivityVisual(root, "Lounge Television", PakistanHomeActivityVisual.ActivityKind.Television);
        CreateActivityVisual(root, "Gaming Monitor", PakistanHomeActivityVisual.ActivityKind.Gaming);
        CreateActivityVisual(root, "Gym Treadmill", PakistanHomeActivityVisual.ActivityKind.Gym);
        CreateActivityVisual(root, "Master Bedroom Mattress", PakistanHomeActivityVisual.ActivityKind.Rest);
        CreateFurnitureZone(root, plot, "Lounge TV", "Watch TV", plot + new Vector3(-10f, 1.2f, 17f), lifestyle, "Lounge Television");
        CreateFurnitureZone(root, plot, "Gaming Desk", "Gaming session", plot + new Vector3(7f, 15.5f, -2f), lifestyle, "Gaming Monitor");
        CreateFurnitureZone(root, plot, "Gym Equipment", "Gym workout", plot + new Vector3(15f, 15.2f, 11f), lifestyle, "Gym Treadmill");
        CreateFurnitureZone(root, plot, "Master Bed", "Rest on bed", plot + new Vector3(-12f, 15.2f, -3.5f), lifestyle, "Master Bedroom Mattress");
    }

    private static void CreateActivityVisual(Transform root, string objectName, PakistanHomeActivityVisual.ActivityKind kind)
    {
        Transform target = root.Find(objectName);
        if (target != null) target.gameObject.AddComponent<PakistanHomeActivityVisual>().Configure(kind);
        else Debug.LogWarning("Home activity visual target not found: " + objectName);
    }

    private static void CreateFurnitureZone(Transform root, Vector3 plot, string label,
        string activity, Vector3 position, PakistanPlayerHomeLifestyle lifestyle, string visualName)
    {
        GameObject zone = new GameObject(label + " Interaction Zone");
        zone.transform.SetParent(root, false);
        zone.transform.position = position;
        BoxCollider trigger = zone.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(4.5f, 3.5f, 4.5f);
        Transform visual = root.Find(visualName);
        zone.AddComponent<PakistanHomeFurnitureInteraction>().Configure(label, activity, lifestyle, visual);
    }

    private static void BuildHouseWalls(Transform root, Vector3 plot, float floorY, string level)
    {
        Color wall = new Color(0.82f,0.79f,0.71f);
        BuildPart(root,level+" Left Exterior Wall",plot+new Vector3(-20.5f,floorY+3.5f,8f),new Vector3(1f,7f,30f),wall);
        BuildPart(root,level+" Right Exterior Wall",plot+new Vector3(20.5f,floorY+3.5f,8f),new Vector3(1f,7f,30f),wall);
        BuildPart(root,level+" Rear Exterior Wall",plot+new Vector3(0f,floorY+3.5f,22.5f),new Vector3(42f,7f,1f),wall);
        if (floorY == 0f)
        {
            // Two wide ground-floor garage openings and the central entrance remain clear.
            BuildPart(root,level+" Front Left Outer Pier",plot+new Vector3(-20.5f,floorY+3.5f,-6.5f),new Vector3(1f,7f,1f),wall);
            BuildPart(root,level+" Front Left Inner Pier",plot+new Vector3(-9.5f,floorY+3.5f,-6.5f),new Vector3(1f,7f,1f),wall);
            BuildPart(root,level+" Front Right Inner Pier",plot+new Vector3(9.5f,floorY+3.5f,-6.5f),new Vector3(1f,7f,1f),wall);
            BuildPart(root,level+" Front Right Outer Pier",plot+new Vector3(20.5f,floorY+3.5f,-6.5f),new Vector3(1f,7f,1f),wall);
            BuildPart(root,level+" Left Garage Header",plot+new Vector3(-15f,floorY+6.6f,-6.5f),new Vector3(10f,0.8f,1f),wall);
            BuildPart(root,level+" Right Garage Header",plot+new Vector3(15f,floorY+6.6f,-6.5f),new Vector3(10f,0.8f,1f),wall);
            BuildPart(root,level+" Front Header",plot+new Vector3(0f,floorY+6.6f,-6.5f),new Vector3(18f,0.8f,1f),wall);
        }
        else
        {
            BuildPart(root,level+" Front Left Wall",plot+new Vector3(-15f,floorY+3.5f,-6.5f),new Vector3(12f,7f,1f),wall);
            BuildPart(root,level+" Front Right Wall",plot+new Vector3(15f,floorY+3.5f,-6.5f),new Vector3(12f,7f,1f),wall);
            BuildPart(root,level+" Front Header",plot+new Vector3(0f,floorY+6.6f,-6.5f),new Vector3(18f,0.8f,1f),wall);
        }
        if (floorY == 0f)
        {
            // Leave a clear stairwell opening above the staircase.
            BuildPart(root,level+" Ceiling Left",plot+new Vector3(-6f,floorY+7.1f,8f),new Vector3(30f,0.35f,30f),new Color(0.91f,0.89f,0.83f));
            BuildPart(root,level+" Ceiling Right",plot+new Vector3(19f,floorY+7.1f,8f),new Vector3(4f,0.35f,30f),new Color(0.91f,0.89f,0.83f));
        }
        else
            BuildPart(root,level+" Ceiling",plot+new Vector3(0f,floorY+7.1f,8f),new Vector3(42f,0.35f,30f),new Color(0.91f,0.89f,0.83f));
        // Partition walls are split around wide door openings to keep rooms connected.
        BuildPart(root,level+" Interior Partition A Front",plot+new Vector3(0f,floorY+3.5f,-2f),new Vector3(0.35f,7f,9f),wall);
        BuildPart(root,level+" Interior Partition A Rear",plot+new Vector3(0f,floorY+3.5f,18f),new Vector3(0.35f,7f,9f),wall);
        BuildPart(root,level+" Interior Partition B Front",plot+new Vector3(10f,floorY+3.5f,-2f),new Vector3(0.35f,7f,9f),wall);
        BuildPart(root,level+" Interior Partition B Rear",plot+new Vector3(10f,floorY+3.5f,18f),new Vector3(0.35f,7f,9f),wall);
    }

    private static void BuildLuxuryInteriors(Transform root, Vector3 plot)
    {
        Color wood = new Color(0.30f,0.18f,0.10f);
        Color fabric = new Color(0.64f,0.58f,0.49f);
        // Ground floor lounge with sofa, coffee table, TV wall and rug.
        BuildPart(root,"Lounge Area Rug",plot+new Vector3(-10f,0.58f,0f),new Vector3(15f,0.12f,10f),new Color(0.35f,0.25f,0.20f));
        BuildPart(root,"Lounge Sofa",plot+new Vector3(-14f,1.25f,1f),new Vector3(2f,1.4f,8f),fabric);
        BuildPart(root,"Lounge Sofa Return",plot+new Vector3(-10f,1.25f,-2f),new Vector3(8f,1.4f,2f),fabric);
        BuildPart(root,"Lounge Coffee Table",plot+new Vector3(-10f,0.95f,3f),new Vector3(5f,0.35f,2.5f),wood);
        BuildPart(root,"Lounge Television",plot+new Vector3(-10f,3f,21.8f),new Vector3(6f,3.2f,0.25f),new Color(0.025f,0.035f,0.05f));
        BuildPart(root,"Dining Table",plot+new Vector3(5f,1.1f,0f),new Vector3(7f,0.35f,4f),wood);
        for(int i=0;i<6;i++) BuildPart(root,"Dining Chair "+i,plot+new Vector3(1f+(i%3)*4f,0.95f,(i<3?-3f:3f)),new Vector3(1f,1.8f,1f),fabric);
        // Kitchen counters and island.
        BuildPart(root,"Kitchen Counter Rear",plot+new Vector3(15f,1.2f,18f),new Vector3(8f,1.5f,2f),new Color(0.35f,0.37f,0.39f));
        BuildPart(root,"Kitchen Island",plot+new Vector3(14f,1.2f,10f),new Vector3(6f,1.5f,3f),new Color(0.72f,0.70f,0.65f));
        BuildPart(root,"Kitchen Fridge",plot+new Vector3(18f,2.3f,17f),new Vector3(2f,4f,2f),new Color(0.72f,0.75f,0.77f));
        BuildPart(root,"Kitchen Cooker",plot+new Vector3(10f,1.8f,17f),new Vector3(2.2f,0.9f,1.8f),new Color(0.18f,0.20f,0.22f));
        BuildPart(root,"Kitchen Microwave",plot+new Vector3(14f,2.8f,17f),new Vector3(1.8f,1.1f,1.2f),new Color(0.22f,0.25f,0.28f));
        BuildPart(root,"Kitchen Sink",plot+new Vector3(15f,2.15f,18f),new Vector3(1.3f,0.18f,0.9f),new Color(0.55f,0.63f,0.66f));
        BuildPart(root,"Bathroom Sink Tap",plot+new Vector3(-5f,16.5f,18.2f),new Vector3(0.18f,0.55f,0.18f),new Color(0.68f,0.72f,0.75f));
        BuildPart(root,"Bathroom Shower Head",plot+new Vector3(2f,18.1f,19f),new Vector3(0.65f,0.18f,0.65f),new Color(0.68f,0.72f,0.75f));
        CreateHomeControlZone(root,plot,"Fridge",plot+new Vector3(18f,1.4f,14f),"PSR_Home_Fridge");
        CreateHomeControlZone(root,plot,"Cooker",plot+new Vector3(10f,1.3f,14f),"PSR_Home_Cooker");
        CreateHomeControlZone(root,plot,"Microwave",plot+new Vector3(14f,1.4f,14f),"PSR_Home_Microwave");
        CreateHomeControlZone(root,plot,"Kitchen Sink",plot+new Vector3(15f,1.3f,14f),"PSR_Home_KitchenSink",true);
        CreateHomeControlZone(root,plot,"Bathroom Sink",plot+new Vector3(-5f,15.5f,15f),"PSR_Home_BathroomSink",true);
        CreateHomeControlZone(root,plot,"Shower",plot+new Vector3(2f,15.5f,15f),"PSR_Home_Shower",true);
        // Open staircase connects both floors; the upper slab and ground ceiling leave matching stairwell clearance.
        BuildStaircase(root, plot);
        // Upper floor: master bedroom, gaming room and gym zones.
        BuildPart(root,"Master Bedroom Bed Base",plot+new Vector3(-12f,14.9f,1f),new Vector3(8f,1f,7f),wood);
        BuildPart(root,"Master Bedroom Mattress",plot+new Vector3(-12f,15.6f,1f),new Vector3(7.6f,0.5f,6.6f),new Color(0.86f,0.84f,0.78f));
        BuildPart(root,"Master Bedroom Headboard",plot+new Vector3(-12f,16.8f,4.5f),new Vector3(8f,2.5f,0.5f),wood);
        BuildPart(root,"Master Wardrobe",plot+new Vector3(-19f,16.5f,17f),new Vector3(2f,4f,8f),wood);
        BuildPart(root,"Gaming Desk",plot+new Vector3(7f,15.5f,1f),new Vector3(7f,0.4f,2f),wood);
        BuildPart(root,"Gaming Monitor",plot+new Vector3(7f,17f,2f),new Vector3(3.5f,2f,0.2f),new Color(0.04f,0.12f,0.18f));
        BuildPart(root,"Gaming Chair",plot+new Vector3(7f,15.9f,-2f),new Vector3(1.5f,2.5f,1.5f),new Color(0.08f,0.12f,0.17f));
        BuildPart(root,"Gym Treadmill",plot+new Vector3(15f,15.2f,15f),new Vector3(2f,1f,5f),new Color(0.12f,0.14f,0.16f));
        BuildPart(root,"Gym Weight Rack",plot+new Vector3(15f,16.4f,20f),new Vector3(6f,2.5f,1f),new Color(0.17f,0.18f,0.20f));
        BuildPart(root,"Home Bathroom Vanity",plot+new Vector3(-5f,15.5f,19f),new Vector3(5f,1.3f,1.8f),new Color(0.72f,0.74f,0.73f));
        BuildPart(root,"Home Bathroom Shower",plot+new Vector3(2f,16.5f,19f),new Vector3(3f,3f,3f),new Color(0.30f,0.55f,0.62f));
        // Room plaques make the layout readable in the greybox pass.
        CreateRoomLabel(root,"GROUND FLOOR - LOUNGE / DINING / KITCHEN",plot+new Vector3(0f,5.8f,-5.8f));
        CreateRoomLabel(root,"UPPER FLOOR - MASTER / GAMING / GYM",plot+new Vector3(0f,19.6f,-4.8f));
    }


    private static void CreateHomeControlZone(Transform root, Vector3 plot, string label, Vector3 position, string saveKey, bool waterMode = false)
    {
        GameObject zone = new GameObject("Home Control - " + label);
        zone.transform.SetParent(root,false);
        zone.transform.position = position;
        BoxCollider trigger = zone.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(3.8f,3.2f,3.8f);
        GameObject indicator = new GameObject(label + " Status Light");
        indicator.transform.SetParent(zone.transform,false);
        indicator.transform.localPosition = new Vector3(0f,1.55f,0f);
        Light light = indicator.AddComponent<Light>();
        light.type = LightType.Point;
        light.range = 3.5f;
        light.intensity = 1.1f;
        light.color = waterMode ? new Color(0.12f,0.65f,1f) : new Color(1f,0.68f,0.25f);
        GameObject flow = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        flow.name = label + (waterMode ? " Water Flow" : " Active Indicator");
        flow.transform.SetParent(zone.transform,false);
        flow.transform.localPosition = new Vector3(0f,-0.45f,0f);
        flow.transform.localScale = waterMode ? new Vector3(0.10f,0.55f,0.10f) : new Vector3(0.30f,0.08f,0.30f);
        Renderer renderer = flow.GetComponent<Renderer>();
        if(renderer != null)
        {
            Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            if(material.shader == null) material = new Material(Shader.Find("Standard"));
            material.color = waterMode ? new Color(0.12f,0.62f,0.95f,0.75f) : new Color(1f,0.55f,0.12f);
            renderer.sharedMaterial = material;
        }
        flow.SetActive(false);
        zone.AddComponent<PakistanHomeApplianceInteraction>().Configure(label,saveKey,light,flow);
    }

    private static void BuildStaircase(Transform root, Vector3 plot)
    {
        Color stone = new Color(0.48f,0.46f,0.42f);
        Color rail = new Color(0.12f,0.16f,0.19f);
        for (int i = 0; i < 14; i++)
        {
            float rise = 0.92f + i * 0.96f;
            float z = -2.8f + i * 1.02f;
            BuildPart(root,"Grand Stair Tread "+i,plot+new Vector3(14.2f,rise,z),
                new Vector3(4.2f,0.32f,1.08f),stone);
            BuildPart(root,"Stair Left Baluster "+i,plot+new Vector3(12.15f,rise+0.52f,z),
                new Vector3(0.12f,1.05f,0.12f),rail);
            BuildPart(root,"Stair Right Baluster "+i,plot+new Vector3(16.25f,rise+0.52f,z),
                new Vector3(0.12f,1.05f,0.12f),rail);
        }
        BuildPart(root,"Stair Upper Landing",plot+new Vector3(14.2f,14.15f,12.1f),
            new Vector3(5f,0.35f,3.5f),stone);
        BuildPart(root,"Stair Left Handrail",plot+new Vector3(12.15f,8.1f,4.2f),
            new Vector3(0.18f,0.18f,15f),rail);
        BuildPart(root,"Stair Right Handrail",plot+new Vector3(16.25f,8.1f,4.2f),
            new Vector3(0.18f,0.18f,15f),rail);
        CreateRoomLabel(root,"STAIRS TO UPPER FLOOR",plot+new Vector3(14.2f,5.8f,-4.2f));
    }

    private static void CreateRoomLabel(Transform root,string value,Vector3 position)
    {
        GameObject label=new GameObject(value);
        label.transform.SetParent(root,true);
        label.transform.position=position;
        TextMesh mesh=label.AddComponent<TextMesh>();
        mesh.text=value;
        mesh.fontSize=48;
        mesh.characterSize=0.07f;
        mesh.anchor=TextAnchor.MiddleCenter;
        mesh.color=new Color(0.95f,0.83f,0.48f);
    }

    private static GameObject BuildPart(Transform parent,string name,Vector3 position,Vector3 scale,Color color,PrimitiveType type=PrimitiveType.Cube)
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
        // Keep primitive colliders: walls, stairs and furniture must physically block/ support the player.
        return part;
    }
}
#endif
