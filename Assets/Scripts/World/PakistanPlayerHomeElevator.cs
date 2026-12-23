using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Two-stop residential lift with sliding cabin doors and local floor selection.</summary>
    public sealed class PakistanPlayerHomeElevator : MonoBehaviour
    {
        private Transform cabin;
        private Transform leftDoor;
        private Transform rightDoor;
        private Vector3 leftClosed;
        private Vector3 rightClosed;
        private bool playerNearby;
        private bool moving;
        private bool doorsOpen;
        private int currentFloor;
        private int targetFloor;
        private float doorTimer;
        private readonly HashSet<Transform> nearbyPlayers = new HashSet<Transform>();
        private readonly Dictionary<int,Transform> playerColliders = new Dictionary<int,Transform>();
        private readonly Dictionary<Transform,Transform> originalParents = new Dictionary<Transform,Transform>();
        private readonly List<Transform> ridingPlayers = new List<Transform>();
        private const float FloorHeight = 13.95f;

        public void Configure(Transform cabinTransform, Transform left, Transform right)
        {
            cabin = cabinTransform;
            leftDoor = left;
            rightDoor = right;
            leftClosed = leftDoor.localPosition;
            rightClosed = rightDoor.localPosition;
            currentFloor = PlayerPrefs.GetInt("PSR_PlayerHome_LiftFloor",0) == 1 ? 1 : 0;
            targetFloor = currentFloor;
            if (cabin != null) cabin.localPosition = new Vector3(0f,0.25f+currentFloor*FloorHeight,0f);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (IsPlayer(other))
            {
                playerNearby = true;
                Transform playerRoot = other.transform.root;
                playerColliders[other.GetInstanceID()] = playerRoot;
                nearbyPlayers.Add(playerRoot);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (IsPlayer(other))
            {
                int colliderId = other.GetInstanceID();
                if (playerColliders.TryGetValue(colliderId,out Transform playerRoot))
                {
                    playerColliders.Remove(colliderId);
                    bool stillInside = false;
                    foreach (Transform remaining in playerColliders.Values)
                        if (remaining == playerRoot) { stillInside = true; break; }
                    if (!stillInside) nearbyPlayers.Remove(playerRoot);
                }
                playerNearby = playerColliders.Count > 0;
            }
        }

        private static bool IsPlayer(Collider other)
        {
            return other != null && (other.GetComponentInParent<PlayerVehicleExitController>() != null ||
                other.GetComponentInParent<PlayerOnFootController>() != null ||
                other.GetComponentInParent<ArcadeVehicleController>() != null);
        }

        public void CallFloor(int floor)
        {
            if (cabin == null || moving) return;
            targetFloor = Mathf.Clamp(floor,0,1);
            leftDoor.localPosition = leftClosed;
            rightDoor.localPosition = rightClosed;
            ridingPlayers.Clear();
            originalParents.Clear();
            foreach (Transform player in nearbyPlayers)
            {
                if (player == null) continue;
                Vector3 local = cabin.InverseTransformPoint(player.position);
                if (Mathf.Abs(local.x) <= 2.15f && Mathf.Abs(local.z) <= 2.15f && local.y >= 0f && local.y <= 4.8f)
                {
                    originalParents[player] = player.parent;
                    player.SetParent(cabin,true);
                    ridingPlayers.Add(player);
                }
            }
            doorsOpen = false;
            doorTimer = 0f;
            moving = true;
        }

        private void Update()
        {
            if (moving && cabin != null)
            {
                Vector3 target = new Vector3(0f,0.25f+targetFloor*FloorHeight,0f);
                cabin.localPosition = Vector3.MoveTowards(cabin.localPosition,target,4.2f*Time.deltaTime);
                if (Vector3.Distance(cabin.localPosition,target) < 0.01f)
                {
                    cabin.localPosition = target;
                    currentFloor = targetFloor;
                    moving = false;
                    for (int i = ridingPlayers.Count-1; i >= 0; i--)
                        if (ridingPlayers[i] != null)
                        {
                            originalParents.TryGetValue(ridingPlayers[i],out Transform originalParent);
                            ridingPlayers[i].SetParent(originalParent,true);
                        }
                    ridingPlayers.Clear();
                    originalParents.Clear();
                    doorsOpen = true;
                    PlayerPrefs.SetInt("PSR_PlayerHome_LiftFloor",currentFloor);
                    PlayerPrefs.Save();
                }
            }
            if (doorsOpen)
            {
                doorTimer += Time.deltaTime;
                leftDoor.localPosition = Vector3.MoveTowards(leftDoor.localPosition,leftClosed+Vector3.left*1.85f,3.5f*Time.deltaTime);
                rightDoor.localPosition = Vector3.MoveTowards(rightDoor.localPosition,rightClosed+Vector3.right*1.85f,3.5f*Time.deltaTime);
                if (doorTimer > 5f)
                {
                    leftDoor.localPosition = Vector3.MoveTowards(leftDoor.localPosition,leftClosed,3.5f*Time.deltaTime);
                    rightDoor.localPosition = Vector3.MoveTowards(rightDoor.localPosition,rightClosed,3.5f*Time.deltaTime);
                }
            }
        }

        private void OnGUI()
        {
            if (!playerNearby) return;
            float width = Mathf.Min(320f,Screen.width-32f);
            float x = (Screen.width-width)*0.5f;
            float y = Screen.height*0.70f;
            GUI.Box(new Rect(x,y,width,104f),"PRIVATE HOME ELEVATOR");
            GUI.Label(new Rect(x+12f,y+27f,width-24f,22f),moving?"Elevator moving...":"Current floor: "+(currentFloor==0?"GROUND":"UPPER"));
            if (GUI.Button(new Rect(x+12f,y+56f,(width-30f)*0.5f,32f),"GROUND FLOOR"))
                CallFloor(0);
            if (GUI.Button(new Rect(x+18f+(width-30f)*0.5f,y+56f,(width-30f)*0.5f,32f),"UPPER FLOOR"))
                CallFloor(1);
        }
    }
}