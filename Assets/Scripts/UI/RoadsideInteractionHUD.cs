using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Touch-friendly roadside interaction panel for nearby shops and petrol pumps.</summary>
    public sealed class RoadsideInteractionHUD : MonoBehaviour
    {
        private PetrolStation nearbyStation;
        private RoadsideShop nearbyShop;
        private TrafficPoliceCheckpoint nearbyCheckpoint;
        private PlayerProgression progression;
        private PlayerRoadsideInventory inventory;
        private string feedback = "";

        private void Awake()
        {
            progression = GetComponent<PlayerProgression>();
            inventory = GetComponent<PlayerRoadsideInventory>();
        }

        private void OnTriggerEnter(Collider other)
        {
            PetrolStation station = other.GetComponentInParent<PetrolStation>();
            if (station != null) nearbyStation = station;
            RoadsideShop shop = other.GetComponentInParent<RoadsideShop>();
            if (shop != null) nearbyShop = shop;
            TrafficPoliceCheckpoint checkpoint = other.GetComponentInParent<TrafficPoliceCheckpoint>();
            if (checkpoint != null) nearbyCheckpoint = checkpoint;
        }

        private void OnTriggerExit(Collider other)
        {
            PetrolStation station = other.GetComponentInParent<PetrolStation>();
            if (station != null && station == nearbyStation) nearbyStation = null;
            RoadsideShop shop = other.GetComponentInParent<RoadsideShop>();
            if (shop != null && shop == nearbyShop) nearbyShop = null;
            TrafficPoliceCheckpoint checkpoint = other.GetComponentInParent<TrafficPoliceCheckpoint>();
            if (checkpoint != null && checkpoint == nearbyCheckpoint) nearbyCheckpoint = null;
            if (nearbyStation == null && nearbyShop == null && nearbyCheckpoint == null) feedback = "";
        }

        private void OnGUI()
        {
            if (nearbyStation == null && nearbyShop == null && nearbyCheckpoint == null) return;
            float width = Mathf.Min(340f, Screen.width * 0.42f);
            float x = Screen.width - width - 18f;
            float y = Screen.height * 0.34f;
            GUI.Box(new Rect(x, y, width, 220f), "ROADSIDE SERVICES");
            GUILayout.BeginArea(new Rect(x + 10f, y + 28f, width - 20f, 184f));
            if (nearbyCheckpoint != null) GUILayout.Label(nearbyCheckpoint.Status);
            if (nearbyStation != null)
            {
                GUILayout.Label(nearbyStation.StationName);
                string fuelText = nearbyStation.CanRefuel
                    ? "Refuel full tank - Rs " + nearbyStation.QuoteToFill()
                    : "Stop vehicle to refuel";
                GUI.enabled = nearbyStation.CanRefuel;
                if (GUILayout.Button(fuelText, GUILayout.Height(42f)))
                    feedback = nearbyStation.TryRefuelToFull(progression) ? "Fuel tank filled" : "Not enough cash or vehicle not stopped";
                GUI.enabled = true;
            }
            if (nearbyShop != null)
            {
                GUILayout.Label(nearbyShop.ShopName);
                var products = nearbyShop.Products;
                int shown = Mathf.Min(products.Count, 2);
                for (int i = 0; i < shown; i++)
                {
                    RoadsideShopProduct product = products[i];
                    if (product == null) continue;
                    if (GUILayout.Button(product.displayName + " - Rs " + product.price, GUILayout.Height(34f)))
                        feedback = nearbyShop.TryBuy(i, progression, inventory) ? "Purchased " + product.displayName : "Purchase failed: check cash or stock";
                }
            }
            if (!string.IsNullOrEmpty(feedback)) GUILayout.Label(feedback);
            GUILayout.EndArea();
        }
    }
}
