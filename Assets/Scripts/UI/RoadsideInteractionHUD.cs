using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Touch-friendly roadside interaction panel for nearby shops and petrol pumps.</summary>
    public sealed class RoadsideInteractionHUD : MonoBehaviour
    {
        private PetrolStation nearbyStation;
        private RoadsideShop nearbyShop;
        private TrafficPoliceCheckpoint nearbyCheckpoint;
        private TollPlaza nearbyToll;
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
            TollPlaza toll = other.GetComponentInParent<TollPlaza>();
            if (toll != null) nearbyToll = toll;
        }

        private void OnTriggerExit(Collider other)
        {
            PetrolStation station = other.GetComponentInParent<PetrolStation>();
            if (station != null && station == nearbyStation) nearbyStation = null;
            RoadsideShop shop = other.GetComponentInParent<RoadsideShop>();
            if (shop != null && shop == nearbyShop) nearbyShop = null;
            TrafficPoliceCheckpoint checkpoint = other.GetComponentInParent<TrafficPoliceCheckpoint>();
            if (checkpoint != null && checkpoint == nearbyCheckpoint) nearbyCheckpoint = null;
            TollPlaza toll = other.GetComponentInParent<TollPlaza>();
            if (toll != null && toll == nearbyToll) nearbyToll = null;
            if (nearbyStation == null && nearbyShop == null && nearbyCheckpoint == null && nearbyToll == null) feedback = "";
        }

        private void OnGUI()
        {
            if (nearbyStation == null && nearbyShop == null && nearbyCheckpoint == null && nearbyToll == null) return;
            float width = Mathf.Min(340f, Screen.width * 0.42f);
            float x = Screen.width - width - 18f;
            float y = Screen.height * 0.34f;
            GUI.Box(new Rect(x, y, width, 270f), "ROADSIDE SERVICES");
            GUILayout.BeginArea(new Rect(x + 10f, y + 28f, width - 20f, 234f));
            if (nearbyCheckpoint != null) GUILayout.Label(nearbyCheckpoint.Status);
            if (nearbyToll != null) GUILayout.Label(nearbyToll.PlazaName + " | " + nearbyToll.Status + " | Rs " + nearbyToll.TollFee);
            if (nearbyStation != null)
            {
                GUILayout.Label(nearbyStation.StationName + " - Rs " + nearbyStation.PricePerLitre + "/L");
                if (nearbyStation.CanRefuel)
                {
                    int tenLitreQuote = nearbyStation.Quote(10f);
                    int fullQuote = nearbyStation.QuoteToFill();
                    if (GUILayout.Button("Add 10 Litres - Rs " + tenLitreQuote, GUILayout.Height(38f)))
                        feedback = nearbyStation.TryRefuel(10f, progression) ? "10 litres added" : "Not enough cash";
                    if (GUILayout.Button("Fill Tank - Rs " + fullQuote, GUILayout.Height(38f)))
                        feedback = nearbyStation.TryRefuelToFull(progression) ? "Fuel tank filled" : "Not enough cash";
                }
                else GUILayout.Label("Stop vehicle inside the pump area to refuel");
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
