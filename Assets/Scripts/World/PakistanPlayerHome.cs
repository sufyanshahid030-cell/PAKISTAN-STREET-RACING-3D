using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Persistent interaction point for the player's Sahiwal luxury home.</summary>
    public sealed class PakistanPlayerHome : MonoBehaviour
    {
        private const string VisitsKey = "PSR_PlayerHome_Visits";
        private bool playerNearby;
        private bool gateOpen;
        private bool roomMenuOpen;
        private bool lifestyleMenuOpen;
        private PakistanPlayerHomeLifestyle lifestyle;
        private string message = "Welcome home.";
        private PakistanPlayerHomeGate gateController;
        private PakistanPlayerHomeGarage homeGarage;
        private PakistanHomeSecuritySystem securitySystem;
        private PakistanPlayerHomeGarageDoor[] garageDoors;
        private readonly HashSet<int> playerColliderIds = new HashSet<int>();

        private void Awake()
        {
            gateOpen = PlayerPrefs.GetInt("PSR_PlayerHome_GateOpen", 0) == 1;
            Transform estateRoot = transform.parent != null ? transform.parent : transform;
            gateController = estateRoot.GetComponentInChildren<PakistanPlayerHomeGate>();
            homeGarage = estateRoot.GetComponentInChildren<PakistanPlayerHomeGarage>();
            securitySystem = estateRoot.GetComponentInChildren<PakistanHomeSecuritySystem>();
            garageDoors = estateRoot.GetComponentsInChildren<PakistanPlayerHomeGarageDoor>();
            lifestyle = estateRoot.GetComponent<PakistanPlayerHomeLifestyle>();
            if (gateController != null) gateController.SetOpen(gateOpen, true);
        }

        public int Visits => PlayerPrefs.GetInt(VisitsKey, 0);

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerVehicleExitController>() == null &&
                other.GetComponentInParent<PlayerOnFootController>() == null &&
                other.GetComponentInParent<ArcadeVehicleController>() == null) return;
            playerColliderIds.Add(other.GetInstanceID());
            playerNearby = playerColliderIds.Count > 0;
            if (homeGarage != null) homeGarage.SetPlayerNearby(playerNearby);
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<PlayerVehicleExitController>() == null &&
                other.GetComponentInParent<PlayerOnFootController>() == null &&
                other.GetComponentInParent<ArcadeVehicleController>() == null) return;
            playerColliderIds.Remove(other.GetInstanceID());
            playerNearby = playerColliderIds.Count > 0;
            if (!playerNearby) { roomMenuOpen = false; lifestyleMenuOpen = false; }
            if (homeGarage != null) homeGarage.SetPlayerNearby(playerNearby);
        }

        private void OnGUI()
        {
            if (!playerNearby) return;
            if (homeGarage != null && homeGarage.PanelOpen) return;
            float width = Mathf.Min(390f, Screen.width - 32f);
            float x = (Screen.width - width) * 0.5f;
            float y = Mathf.Max(8f,(Screen.height-410f)*0.5f);

            if (lifestyleMenuOpen)
            {
                GUI.Box(new Rect(x,y,width,350f),"HOME LIGHTS & VISITOR CONTROL");
                if (lifestyle != null)
                {
                    GUI.Label(new Rect(x+16f,y+38f,width-32f,24f),"Room lights: "+(lifestyle.LightsOn?"ON":"OFF"));
                    if (GUI.Button(new Rect(x+16f,y+68f,width-32f,32f),lifestyle.LightsOn?"TURN ALL ROOM LIGHTS OFF":"TURN ALL ROOM LIGHTS ON"))
                        lifestyle.ToggleRoomLights();
                    GUI.Label(new Rect(x+16f,y+110f,width-32f,44f),lifestyle.VisitorStatus);
                    if (GUI.Button(new Rect(x+16f,y+158f,width-32f,32f),"APPROVE WAITING VISITOR"))
                        lifestyle.ApproveVisitor();
                    if (GUI.Button(new Rect(x+16f,y+196f,width-32f,32f),"DENY WAITING VISITOR"))
                        lifestyle.DenyVisitor();
                    GUI.Label(new Rect(x+16f,y+234f,width-32f,24f),"Approved: "+lifestyle.ApprovedVisitors+" | Denied: "+lifestyle.DeniedVisitors);
                    GUI.Label(new Rect(x+16f,y+260f,width-32f,24f),"Saved home activities: "+lifestyle.ActivityCount);
                }
                if (GUI.Button(new Rect(x+16f,y+302f,width-32f,32f),"BACK TO HOME MENU"))
                    lifestyleMenuOpen = false;
                return;
            }

            if (roomMenuOpen)
            {
                GUI.Box(new Rect(x,y,width,270f),"HOUSE DIRECTORY");
                GUI.Label(new Rect(x+16f,y+38f,width-32f,24f),"GROUND FLOOR: Grand lounge, dining hall, luxury kitchen");
                GUI.Label(new Rect(x+16f,y+70f,width-32f,24f),"UPPER FLOOR: Master bedroom, wardrobe and bathroom");
                GUI.Label(new Rect(x+16f,y+102f,width-32f,24f),"ENTERTAINMENT: Gaming room and private gym");
                GUI.Label(new Rect(x+16f,y+134f,width-32f,24f),"OUTSIDE: Pool, fountain, garden and two-car garage");
                GUI.Label(new Rect(x+16f,y+166f,width-32f,24f),"ACCESS: Two-floor private elevator and sliding garage shutters");
                GUI.Label(new Rect(x+16f,y+198f,width-32f,24f),"SECURITY: Patrolling guard, CCTV and perimeter alarm");
                if (GUI.Button(new Rect(x+16f,y+226f,width-32f,32f),"BACK TO HOME MENU"))
                    roomMenuOpen = false;
                return;
            }

            GUI.Box(new Rect(x,y,width,410f),"YOUR LUXURY HOME - SAHIWAL");
            GUI.Label(new Rect(x+16f,y+32f,width-32f,24f),"Grand estate | Private garage | Garden | Swimming pool");
            GUI.Label(new Rect(x+16f,y+58f,width-32f,24f),"Home visits: "+Visits+" | Gate: "+(gateOpen?"OPEN":"CLOSED"));
            GUI.Label(new Rect(x+16f,y+84f,width-32f,24f),message);
            if (GUI.Button(new Rect(x+16f,y+112f,width-32f,32f),gateOpen?"CLOSE MAIN GATE":"OPEN MAIN GATE"))
            {
                gateOpen = !gateOpen;
                PlayerPrefs.SetInt("PSR_PlayerHome_GateOpen",gateOpen?1:0);
                if (gateController != null) gateController.SetOpen(gateOpen);
                PlayerPrefs.Save();
                message = gateOpen ? "Main gate opened." : "Main gate closed.";
            }
            if (GUI.Button(new Rect(x+16f,y+152f,width-32f,32f),"EXPLORE HOUSE ROOMS"))
                roomMenuOpen = true;
            if (GUI.Button(new Rect(x+16f,y+232f,width-32f,32f),"SAVE HOME VISIT"))
            {
                PlayerPrefs.SetInt(VisitsKey,Visits+1);
                PlayerPrefs.Save();
                message = "Home visit saved successfully.";
            }
            if (homeGarage != null && GUI.Button(new Rect(x+16f,y+272f,width-32f,32f),"OPEN PRIVATE CAR COLLECTION"))
                homeGarage.SetPanelOpen(true);
            if (securitySystem != null && GUI.Button(new Rect(x+16f,y+312f,width-32f,32f),
                securitySystem.IsArmed ? "DISARM ESTATE SECURITY" : "ARM ESTATE SECURITY"))
            {
                securitySystem.SetArmed(!securitySystem.IsArmed);
                message = securitySystem.IsArmed ? "Security armed. Perimeter monitoring active." : "Security disarmed.";
            }
            if (garageDoors != null && garageDoors.Length > 0 && GUI.Button(new Rect(x+16f,y+352f,width-32f,32f),"OPEN / CLOSE BOTH GARAGE DOORS"))
            {
                bool shouldOpen = false;
                foreach (PakistanPlayerHomeGarageDoor door in garageDoors)
                    if (door != null && !door.IsOpen) shouldOpen = true;
                foreach (PakistanPlayerHomeGarageDoor door in garageDoors)
                    if (door != null && door.IsOpen != shouldOpen) door.Toggle();
                message = shouldOpen ? "Garage shutters opening." : "Garage shutters closing.";
            }
            if (securitySystem != null && securitySystem.AlarmActive)
                GUI.Label(new Rect(x+16f,y+386f,width-32f,20f),"ALARM: PERIMETER INTRUSION DETECTED");
        }
    }
}