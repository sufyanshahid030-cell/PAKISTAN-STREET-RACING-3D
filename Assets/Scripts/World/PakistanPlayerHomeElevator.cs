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
        private const float FloorHeight = 14f;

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
            if (IsPlayer(other)) playerNearby = true;
        }

        private void OnTriggerExit(Collider other)
        {
            if (IsPlayer(other)) playerNearby = false;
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