using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class GarageHUD : MonoBehaviour
    {
        [SerializeField] private GarageSelection garage;
        [SerializeField] private Text vehicleText;
        [SerializeField] private Text paintText;
        [SerializeField] private Text wheelFinishText;
        [SerializeField] private Text spoilerText;
        [SerializeField] private Text windowTintText;
        [SerializeField] private Text underglowText;
        [SerializeField] private Text exhaustText;
        [SerializeField] private Text bodyKitText;
        [SerializeField] private Text interiorText;
        [SerializeField] private Text cabinLightText;
        [SerializeField] private InputField plateInput;
        [SerializeField] private Text cashText;
        [SerializeField] private Button buyButton;
        [SerializeField] private Button sellButton;
        [SerializeField] private Text upgradeText;
        [SerializeField] private Button engineUpgradeButton;
        [SerializeField] private Button handlingUpgradeButton;
        [SerializeField] private Button brakesUpgradeButton;
        [SerializeField] private Button suspensionUpgradeButton;

        public void Configure(GarageSelection selection, Text vehicleLabel, Text paintLabel, Text cashLabel = null, Button purchaseButton = null, Text upgradesLabel = null)
        {
            if (isActiveAndEnabled && garage != null) garage.SelectionChanged -= OnSelectionChanged;
            garage = selection;
            if (isActiveAndEnabled && garage != null) garage.SelectionChanged += OnSelectionChanged;
            vehicleText = vehicleLabel;
            paintText = paintLabel;
            cashText = cashLabel;
            buyButton = purchaseButton;
            upgradeText = upgradesLabel;
            Refresh();
        }

        public void BindSellButton(Button button) { sellButton = button; Refresh(); }

        public void BindUpgradeButtons(Button engine, Button handling, Button brakes)
        {
            engineUpgradeButton = engine;
            handlingUpgradeButton = handling;
            brakesUpgradeButton = brakes;
            Refresh();
        }

        public void BindSuspensionUpgradeButton(Button suspension)
        {
            suspensionUpgradeButton = suspension;
            Refresh();
        }

        private void OnEnable()
        {
            if (garage != null) garage.SelectionChanged += OnSelectionChanged;
            if (plateInput != null) plateInput.onEndEdit.AddListener(ApplyPlateInput);
            Refresh();
        }

        private void OnDisable()
        {
            if (garage != null) garage.SelectionChanged -= OnSelectionChanged;
            if (plateInput != null) plateInput.onEndEdit.RemoveListener(ApplyPlateInput);
        }

        public void NextVehicle() { if (garage != null) garage.SelectNextVehicle(); }
        public void PreviousVehicle() { if (garage != null) garage.SelectPreviousVehicle(); }
        public void NextPaint() { if (garage != null) garage.SelectPaint(garage.SelectedPaintIndex + 1); }
        public void NextWheelFinish() { if (garage != null) garage.SelectWheelFinish(garage.SelectedWheelFinishIndex + 1); }

        public void BindWheelFinishText(Text label) { wheelFinishText = label; Refresh(); }
        public void BindSpoilerText(Text label) { spoilerText = label; Refresh(); }
        public void BindWindowTintText(Text label) { windowTintText = label; Refresh(); }
        public void BindUnderglowText(Text label) { underglowText = label; Refresh(); }
        public void BindPlateInput(InputField field)
        {
            if (plateInput != null) plateInput.onEndEdit.RemoveListener(ApplyPlateInput);
            plateInput = field;
            if (plateInput != null) plateInput.onEndEdit.AddListener(ApplyPlateInput);
            Refresh();
        }
        private void ApplyPlateInput(string value) { if (garage != null) garage.SetPlateText(value); }
        public void NextSpoilerStyle() { if (garage != null) garage.SelectSpoilerStyle(garage.SelectedSpoilerStyle + 1); }
        public void NextWindowTint() { if (garage != null) garage.SelectWindowTint(garage.SelectedWindowTintIndex + 1); }
        public void NextUnderglow() { if (garage != null) garage.SelectUnderglow(garage.SelectedUnderglowIndex + 1); }
        public void NextExhaust() { if (garage != null) garage.SelectExhaustStyle(garage.SelectedExhaustStyle + 1); }
        public void NextBodyKit() { if (garage != null) garage.SelectBodyKitStyle(garage.SelectedBodyKitStyle + 1); }
        public void NextInteriorStyle() { if (garage != null) garage.SelectInteriorStyle(garage.SelectedInteriorStyle + 1); }
        public void NextCabinLight() { if (garage != null) garage.SelectCabinLightStyle(garage.SelectedCabinLightStyle + 1); }
        public void BindInteriorText(Text label) { interiorText = label; Refresh(); }
        public void BindCabinLightText(Text label) { cabinLightText = label; Refresh(); }
        public void BindExhaustText(Text label) { exhaustText = label; Refresh(); }
        public void BindBodyKitText(Text label) { bodyKitText = label; Refresh(); }

        public void BuySelected()
        {
            if (garage == null) return;
            bool purchased = garage.BuySelectedVehicle();
            if (!purchased) Debug.Log("Not enough cash to purchase this vehicle.");
            Refresh();
        }

        public void SellSelected()
        {
            if (garage == null) return;
            if (!garage.SellSelectedVehicle()) Debug.Log("Vehicle sale unavailable: keep at least one car and sell only a purchased vehicle.");
            Refresh();
        }

        public void UpgradeEngine() => BuyUpgrade(UpgradeType.Engine);
        public void UpgradeHandling() => BuyUpgrade(UpgradeType.Handling);
        public void UpgradeBrakes() => BuyUpgrade(UpgradeType.Brakes);
        public void UpgradeSuspension() => BuyUpgrade(UpgradeType.Suspension);

        private void BuyUpgrade(UpgradeType type)
        {
            if (garage == null) return;
            if (!garage.BuyUpgrade(type)) Debug.Log("Upgrade unavailable: vehicle must be owned and sufficient cash is required.");
            Refresh();
        }

        private void OnSelectionChanged(VehicleDefinition vehicle, int paintIndex) => Refresh();

        private void Refresh()
        {
            if (garage == null) return;
            VehicleDefinition data = garage.SelectedVehicle;
            bool owned = garage.SelectedVehicleOwned;
            if (vehicleText != null)
                vehicleText.text = data.displayName + " | " + data.className + " | " + (garage.SelectedVehicleIndex + 1) + "/" + GarageCatalog.VehicleCount + (owned ? " | OWNED" : " | LOCKED Rs " + data.unlockCost);
            if (paintText != null) paintText.text = "PAINT " + (garage.SelectedPaintIndex + 1) + "/20";
            if (wheelFinishText != null) wheelFinishText.text = "RIMS " + GarageCatalog.WheelFinishNames[garage.SelectedWheelFinishIndex];
            if (spoilerText != null) spoilerText.text = "SPOILER " + new string[] { "NONE", "LIP", "DUCKTAIL", "GT WING", "RALLY WING" }[garage.SelectedSpoilerStyle];
            if (windowTintText != null) windowTintText.text = "WINDOW TINT " + GarageCatalog.WindowTintNames[garage.SelectedWindowTintIndex];
            if (underglowText != null) underglowText.text = "UNDERGLOW " + GarageCatalog.UnderglowNames[garage.SelectedUnderglowIndex];
            if (exhaustText != null) exhaustText.text = "EXHAUST " + new string[] { "STOCK", "SINGLE", "DUAL", "QUAD", "SPORT ANGLED" }[garage.SelectedExhaustStyle];
            if (bodyKitText != null) bodyKitText.text = "BODY KIT " + new string[] { "STOCK", "STREET LIP", "WIDE BODY", "TRACK", "RALLY" }[garage.SelectedBodyKitStyle];
            if (interiorText != null) interiorText.text = "INTERIOR " + new string[] { "BLACK", "TAN", "RED SPORT", "BLUE SPORT", "CREAM" }[garage.SelectedInteriorStyle];
            if (cabinLightText != null) cabinLightText.text = "CABIN LIGHT " + new string[] { "BLUE", "CYAN", "PURPLE", "RED", "AMBER" }[garage.SelectedCabinLightStyle];
            if (plateInput != null && !plateInput.isFocused && plateInput.text != garage.SelectedPlateText) plateInput.text = garage.SelectedPlateText;
            if (cashText != null) cashText.text = "CASH Rs " + garage.Cash;
            if (buyButton != null)
            {
                buyButton.interactable = !owned && garage.Cash >= data.unlockCost;
                Text label = buyButton.GetComponentInChildren<Text>();
                if (label != null) label.text = owned ? "OWNED" : "BUY Rs " + data.unlockCost;
            }
            if (sellButton != null)
            {
                int resale = garage.SelectedVehicleResaleValue;
                sellButton.interactable = resale > 0 && garage.OwnedVehicleCount > 1;
                Text sellLabel = sellButton.GetComponentInChildren<Text>();
                if (sellLabel != null) sellLabel.text = resale > 0 && garage.OwnedVehicleCount > 1 ? "SELL FOR Rs " + resale : "KEEP LAST / FREE CAR";
            }
            if (upgradeText != null)
            {
                upgradeText.text = owned
                    ? "UPGRADES  ENGINE " + garage.GetUpgradeLevel(UpgradeType.Engine) + "/5  HANDLING " + garage.GetUpgradeLevel(UpgradeType.Handling) + "/5  BRAKES " + garage.GetUpgradeLevel(UpgradeType.Brakes) + "/5"
                    : "BUY VEHICLE TO UNLOCK UPGRADES";
            }
            RefreshUpgradeButton(engineUpgradeButton, UpgradeType.Engine, owned, "ENGINE");
            RefreshUpgradeButton(handlingUpgradeButton, UpgradeType.Handling, owned, "HANDLING");
            RefreshUpgradeButton(brakesUpgradeButton, UpgradeType.Brakes, owned, "BRAKES");
            RefreshUpgradeButton(suspensionUpgradeButton, UpgradeType.Suspension, owned, "SUSPENSION");
        }

        private void RefreshUpgradeButton(Button button, UpgradeType type, bool owned, string label)
        {
            if (button == null) return;
            int cost = garage.GetUpgradeCost(type);
            button.interactable = owned && cost > 0 && garage.Cash >= cost;
            Text buttonLabel = button.GetComponentInChildren<Text>();
            if (buttonLabel != null)
                buttonLabel.text = !owned ? label + " LOCKED" : cost <= 0 ? label + " MAX" : label + " Rs " + cost;
        }
    }
}