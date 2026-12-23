using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Persistent interaction point for the player's Sahiwal luxury home.</summary>
    public sealed class PakistanPlayerHome : MonoBehaviour
    {
        private const string VisitsKey = "PSR_PlayerHome_Visits";
        private bool playerNearby;
        private bool gateOpen;
        private string message = "Welcome home.";

        public int Visits => PlayerPrefs.GetInt(VisitsKey, 0);

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerVehicleExitController>() == null &&
                other.GetComponentInParent<PlayerOnFootController>() == null &&
                other.GetComponentInParent<ArcadeVehicleController>() == null) return;
            playerNearby = true;
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<PlayerVehicleExitController>() != null ||
                other.GetComponentInParent<PlayerOnFootController>() != null ||
                other.GetComponentInParent<ArcadeVehicleController>() != null)
                playerNearby = false;
        }

        private void OnGUI()
        {
            if (!playerNearby) return;
            float width = Mathf.Min(390f, Screen.width - 32f);
            float x = (Screen.width - width) * 0.5f;
            float y = Screen.height * 0.16f;
            GUI.Box(new Rect(x,y,width,245f),"YOUR LUXURY HOME - SAHIWAL");
            GUI.Label(new Rect(x+16f,y+34f,width-32f,24f),"Grand estate | Private garage | Garden | Swimming pool");
            GUI.Label(new Rect(x+16f,y+60f,width-32f,24f),"Home visits: "+Visits+" | Gate: "+(gateOpen?"OPEN":"CLOSED"));
            GUI.Label(new Rect(x+16f,y+88f,width-32f,36f),message);
            if(GUI.Button(new Rect(x+16f,y+128f,width-32f,36f),gateOpen?"CLOSE MAIN GATE":"OPEN MAIN GATE"))
            {
                gateOpen=!gateOpen;
                PlayerPrefs.SetInt("PSR_PlayerHome_GateOpen",gateOpen?1:0);
                PlayerPrefs.Save();
                message=gateOpen?"Main gate opened.":"Main gate closed.";
            }
            if(GUI.Button(new Rect(x+16f,y+172f,width-32f,36f),"SAVE HOME VISIT"))
            {
                PlayerPrefs.SetInt(VisitsKey,Visits+1);
                PlayerPrefs.Save();
                message="Home visit saved successfully.";
            }
        }
    }
}
