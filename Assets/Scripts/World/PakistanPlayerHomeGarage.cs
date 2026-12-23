using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Shows up to four owned vehicle models in the player's private estate display bays.</summary>
    public sealed class PakistanPlayerHomeGarage : MonoBehaviour
    {
        private Transform[] displaySlots = new Transform[0];
        private GameObject[] displayCars = new GameObject[0];
        private GarageSelection garage;
        private int browseIndex;
        private bool playerNearby;
        private bool panelOpen;
        public bool PanelOpen => panelOpen;

        public void Configure(Transform[] slots)
        {
            displaySlots = slots ?? new Transform[0];
            displayCars = new GameObject[displaySlots.Length];
        }

        private void Start()
        {
            garage = FindFirstObjectByType<GarageSelection>();
            if (garage != null) browseIndex = garage.SelectedVehicleIndex;
            RefreshCollectionDisplay();
        }

        public void SetPlayerNearby(bool nearby) { playerNearby = nearby; if (!nearby) panelOpen = false; }
        public void SetPanelOpen(bool open) => panelOpen = playerNearby && open;

        public int OwnedVehicleCount
        {
            get
            {
                if (garage == null) garage = FindFirstObjectByType<GarageSelection>();
                if (garage == null) return 0;
                int count = 0;
                for (int i = 0; i < GarageCatalog.VehicleCount; i++)
                    if (garage.IsOwned(i)) count++;
                return count;
            }
        }

        public void RefreshCollectionDisplay()
        {
            if (garage == null) garage = FindFirstObjectByType<GarageSelection>();
            if (garage == null || displaySlots == null) return;
            for (int i = 0; i < displaySlots.Length; i++)
            {
                if (displayCars[i] != null) Destroy(displayCars[i]);
                displayCars[i] = null;
                int vehicleIndex = FindOwnedIndex(i);
                if (vehicleIndex < 0 || displaySlots[i] == null) continue;
                VehicleDefinition definition = GarageCatalog.GetVehicle(vehicleIndex);
                GameObject display = new GameObject("Owned Display - " + definition.displayName);
                display.transform.SetParent(displaySlots[i], false);
                display.transform.localPosition = Vector3.zero;
                display.transform.localRotation = Quaternion.identity;
                display.AddComponent<ProceduralCarVisual>().ApplyDefinition(definition, GarageCatalog.Paints[0]);
                displayCars[i] = display;
            }
        }

        private int FindOwnedIndex(int ordinal)
        {
            int found = 0;
            for (int i = 0; i < GarageCatalog.VehicleCount; i++)
            {
                if (!garage.IsOwned(i)) continue;
                if (found++ == ordinal) return i;
            }
            return -1;
        }

        private int FindOwnedFrom(int start, int direction)
        {
            for (int step = 1; step <= GarageCatalog.VehicleCount; step++)
            {
                int candidate = (start + direction * step) % GarageCatalog.VehicleCount;
                if (candidate < 0) candidate += GarageCatalog.VehicleCount;
                if (garage.IsOwned(candidate)) return candidate;
            }
            return start;
        }

        private void OnGUI()
        {
            if (!playerNearby || !panelOpen) return;
            if (garage == null) garage = FindFirstObjectByType<GarageSelection>();
            if (garage == null) return;
            float width = Mathf.Min(390f, Screen.width - 32f);
            float x = (Screen.width - width) * 0.5f;
            float y = Mathf.Max(10f, (Screen.height - 182f) * 0.5f);
            GUI.Box(new Rect(x,y,width,182f),"PRIVATE CAR COLLECTION");
            VehicleDefinition selected = garage.SelectedVehicle;
            GUI.Label(new Rect(x+14f,y+28f,width-28f,22f),"Owned cars: "+OwnedVehicleCount+" / "+GarageCatalog.VehicleCount);
            GUI.Label(new Rect(x+14f,y+52f,width-28f,24f),"Selected: "+selected.displayName+" | "+(garage.SelectedVehicleOwned?"OWNED":"LOCKED"));
            if (GUI.Button(new Rect(x+14f,y+82f,(width-38f)*0.5f,32f),"PREVIOUS OWNED"))
            {
                browseIndex = FindOwnedFrom(garage.SelectedVehicleIndex,-1);
                garage.SelectVehicle(browseIndex);
            }
            if (GUI.Button(new Rect(x+24f+(width-38f)*0.5f,y+82f,(width-38f)*0.5f,32f),"NEXT OWNED"))
            {
                browseIndex = FindOwnedFrom(garage.SelectedVehicleIndex,1);
                garage.SelectVehicle(browseIndex);
            }
            if (GUI.Button(new Rect(x+14f,y+120f,width-28f,32f),"REFRESH 4 DISPLAY BAYS"))
                RefreshCollectionDisplay();
            if (GUI.Button(new Rect(x+14f,y+148f,width-28f,26f),"CLOSE COLLECTION"))
                panelOpen = false;
        }
    }
}