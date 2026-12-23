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
        private string message = "Welcome home.";
        private PakistanPlayerHomeGate gateController;
        private PakistanPlayerHomeGarage homeGarage;
        private PakistanHomeSecuritySystem securitySystem;

        private void Awake()
        {
            gateOpen = PlayerPrefs.GetInt("PSR_PlayerHome_GateOpen", 0) == 1;
            Transform estateRoot = transform.parent != null ? transform.parent : transform;
            gateController = estateRoot.GetComponentInChildren<PakistanPlayerHomeGate>();
            homeGarage = estateRoot.GetComponentInChildren<PakistanPlayerHomeGarage>();
            securitySystem = estateRoot.GetComponentInChildren<PakistanHomeSecuritySystem>();
            if (gateController != null) gateController.SetOpen(gateOpen, true);
        }

        public int Visits => PlayerPrefs.GetInt(VisitsKey, 0);

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerVehicleExitController>() == null &&
                other.GetComponentInParent<PlayerOnFootController>() == null &&
                other.GetComponentInParent<ArcadeVehicleController>() == null) return;
            playerNearby = true;
            if (homeGarage != null) homeGarage.SetPlayerNearby(true);
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<PlayerVehicleExitController>() != null ||
                other.GetComponentInParent<PlayerOnFootController>() != null ||
                other.GetComponentInParent<ArcadeVehicleController>() != null)
                playerNearby = false;
                if (homeGarage != null) homeGarage.SetPlayerNearby(false);
        }

        private void OnGUI()
        {
            if (!playerNearby) return;
            if (homeGarage != null && homeGarage.PanelOpen) return;
            float width = Mathf.Min(390f, Screen.width - 32f);
            float x = (Screen.width - width) * 0.5f;
            float y = Screen.height * 0.16f;
            GUI.Box(new Rect(x,y,width,344f),"YOUR LUXURY HOME - SAHIWAL");
            GUI.Label(new Rect(x+16f,y+34f,width-32f,24f),"Grand estate | Private garage | Garden | Swimming pool");
            GUI.Label(new Rect(x+16f,y+60f,width-32f,24f),"Home visits: "+Visits+" | Gate: "+(gateOpen?"OPEN":"CLOSED"));
            GUI.Label(new Rect(x+16f,y+88f,width-32f,36f),message);
            if(GUI.Button(new Rect(x+16f,y+128f,width-32f,36f),gateOpen?"CLOSE MAIN GATE":"OPEN MAIN GATE"))
            {
                gateOpen=!gateOpen;
                PlayerPrefs.SetInt("PSR_PlayerHome_GateOpen",gateOpen?1:0);
                if (gateController != null) gateController.SetOpen(gateOpen);
                PlayerPrefs.Save();
                message=gateOpen?"Main gate opened.":"Main gate closed.";
            }
            if(GUI.Button(new Rect(x+16f,y+172f,width-32f,36f),roomMenuOpen?"CLOSE ROOM DIRECTORY":"EXPLORE HOUSE ROOMS")) roomMenuOpen=!roomMenuOpen;
            if(roomMenuOpen)
            {
                GUI.Box(new Rect(x,y+250f,width,190f),"HOUSE DIRECTORY");
                GUI.Label(new Rect(x+16f,y+280f,width-32f,22f),"GROUND FLOOR: Grand lounge, dining hall, luxury kitchen");
                GUI.Label(new Rect(x+16f,y+306f,width-32f,22f),"UPPER FLOOR: Master bedroom, wardrobe and bathroom");
                GUI.Label(new Rect(x+16f,y+332f,width-32f,22f),"ENTERTAINMENT: Gaming room and private gym");
                GUI.Label(new Rect(x+16f,y+358f,width-32f,22f),"OUTSIDE: Pool, fountain, garden and two-car garage");
            }
            if(GUI.Button(new Rect(x+16f,y+218f,width-32f,36f),"SAVE HOME VISIT"))
            {
                PlayerPrefs.SetInt(VisitsKey,Visits+1);
                PlayerPrefs.Save();
                message="Home visit saved successfully.";
            }
        }
    }
}
