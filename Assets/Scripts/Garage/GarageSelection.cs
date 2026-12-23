using System;
using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class GarageSelection : MonoBehaviour
    {
        private const string SelectedKey = "PSR_Garage_SelectedVehicle";
        private const string PaintKey = "PSR_Garage_SelectedPaint";
        private const string VehiclePaintPrefix = "PSR_Garage_Paint_";
        private const string WheelFinishPrefix = "PSR_Garage_WheelFinish_";
        private const string SpoilerPrefix = "PSR_Garage_Spoiler_";
        private const string PlatePrefix = "PSR_Garage_Plate_";
        private const string TintPrefix = "PSR_Garage_WindowTint_";
        private const string GlowPrefix = "PSR_Garage_Underglow_";
        private const string ExhaustPrefix = "PSR_Garage_Exhaust_";
        private const string BodyKitPrefix = "PSR_Garage_BodyKit_";
        private const string InteriorPrefix = "PSR_Garage_Interior_";
        private const string CabinLightPrefix = "PSR_Garage_CabinLight_";
        private const string OwnedPrefix = "PSR_Garage_Owned_";
        [SerializeField] private ArcadeVehicleController vehicleController;
        [SerializeField] private Renderer[] paintRenderers;
        [SerializeField] private ProceduralCarVisual carVisual;
        [SerializeField] private PlayerProgression progression;
        [SerializeField] private VehicleUpgradeSystem upgrades;
        [SerializeField] private int selectedVehicleIndex;
        [SerializeField] private int selectedPaintIndex;
        [SerializeField] private int selectedWheelFinishIndex;
        [SerializeField] private int selectedSpoilerStyle;
        [SerializeField] private string selectedPlateText = "PSR 0001";
        [SerializeField] private int selectedWindowTintIndex;
        [SerializeField] private int selectedUnderglowIndex;
        [SerializeField] private int selectedExhaustStyle;
        [SerializeField] private int selectedBodyKitStyle;
        [SerializeField] private int selectedInteriorStyle;
        [SerializeField] private int selectedCabinLightStyle;
        private MaterialPropertyBlock paintBlock;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int LegacyColorId = Shader.PropertyToID("_Color");
        public event Action<VehicleDefinition, int> SelectionChanged;
        public VehicleDefinition SelectedVehicle => GarageCatalog.GetVehicle(selectedVehicleIndex);
        public int SelectedPaintIndex => selectedPaintIndex;
        public int SelectedWheelFinishIndex => selectedWheelFinishIndex;
        public int SelectedSpoilerStyle => selectedSpoilerStyle;
        public string SelectedPlateText => selectedPlateText;
        public int SelectedWindowTintIndex => selectedWindowTintIndex;
        public int SelectedUnderglowIndex => selectedUnderglowIndex;
        public int SelectedExhaustStyle => selectedExhaustStyle;
        public int SelectedBodyKitStyle => selectedBodyKitStyle;
        public int SelectedInteriorStyle => selectedInteriorStyle;
        public int SelectedCabinLightStyle => selectedCabinLightStyle;
        public int SelectedVehicleIndex => selectedVehicleIndex;
        public bool SelectedVehicleOwned => IsOwned(selectedVehicleIndex);
        public int Cash => progression != null ? progression.Cash : 0;

        private void Awake()
        {
            paintBlock = new MaterialPropertyBlock();
            selectedVehicleIndex = Mathf.Clamp(PlayerPrefs.GetInt(SelectedKey, 60), 0, GarageCatalog.VehicleCount - 1);
            if (carVisual == null) carVisual = GetComponent<ProceduralCarVisual>();
            if (progression == null) progression = GetComponent<PlayerProgression>();
            if (upgrades == null) upgrades = GetComponent<VehicleUpgradeSystem>();
            if (!PlayerPrefs.HasKey(OwnedPrefix + GarageCatalog.GetVehicle(0).id))
                PlayerPrefs.SetInt(OwnedPrefix + GarageCatalog.GetVehicle(0).id, 1);
            if (!IsOwned(selectedVehicleIndex)) selectedVehicleIndex = 60;
            LoadPaintForSelectedVehicle(true);
            LoadWheelFinishForSelectedVehicle();
            LoadCosmeticsForSelectedVehicle();
            if (PlayerPrefs.GetInt(SelectedKey, -1) != selectedVehicleIndex) PlayerPrefs.SetInt(SelectedKey, selectedVehicleIndex);
            PlayerPrefs.SetInt(PaintKey, selectedPaintIndex);
            PlayerPrefs.Save();
            ApplySelection();
        }

        public void SelectNextVehicle() => SelectVehicle(selectedVehicleIndex + 1);
        public void SelectPreviousVehicle() => SelectVehicle(selectedVehicleIndex - 1);

        public void SelectVehicle(int index)
        {
            selectedVehicleIndex = (index % GarageCatalog.VehicleCount + GarageCatalog.VehicleCount) % GarageCatalog.VehicleCount;
            LoadPaintForSelectedVehicle(false);
            LoadWheelFinishForSelectedVehicle();
            LoadCosmeticsForSelectedVehicle();
            if (IsOwned(selectedVehicleIndex))
            {
                PlayerPrefs.SetInt(SelectedKey, selectedVehicleIndex);
                PlayerPrefs.Save();
                ApplySelection();
            }
            else SelectionChanged?.Invoke(SelectedVehicle, selectedPaintIndex);
        }

        public int OwnedVehicleCount
        {
            get { int count = 0; for (int i = 0; i < GarageCatalog.VehicleCount; i++) if (IsOwned(i)) count++; return count; }
        }

        public int SelectedVehicleResaleValue
        {
            get { VehicleDefinition data = SelectedVehicle; return data == null || data.unlockCost <= 0 || !SelectedVehicleOwned ? 0 : Mathf.Max(1, Mathf.RoundToInt(data.unlockCost * 0.5f)); }
        }

        public bool SellSelectedVehicle()
        {
            VehicleDefinition data = SelectedVehicle;
            int resale = SelectedVehicleResaleValue;
            if (data == null || resale <= 0 || OwnedVehicleCount <= 1 || progression == null) return false;
            int replacement = -1;
            for (int i = 0; i < GarageCatalog.VehicleCount; i++) if (i != selectedVehicleIndex && IsOwned(i)) { replacement = i; break; }
            if (replacement < 0 || !progression.TrySellOwnedVehicle(resale, OwnedPrefix + data.id)) return false;
            selectedVehicleIndex = replacement;
            PlayerPrefs.SetInt(SelectedKey, selectedVehicleIndex);
            LoadPaintForSelectedVehicle(false);
            LoadWheelFinishForSelectedVehicle();
            LoadCosmeticsForSelectedVehicle();
            PlayerPrefs.Save();
            ApplySelection();
            return true;
        }

        public bool BuySelectedVehicle()
        {
            VehicleDefinition data = SelectedVehicle;
            if (IsOwned(selectedVehicleIndex)) return true;
            if (progression == null || !progression.TryPurchaseUnlock(data.unlockCost, OwnedPrefix + data.id)) return false;
            PlayerPrefs.SetInt(SelectedKey, selectedVehicleIndex);
            SaveSelectedPaint();
            ApplySelection();
            return true;
        }

        public int GetUpgradeLevel(UpgradeType type)
        {
            if (upgrades == null) return 0;
            string id = SelectedVehicle.id;
            switch (type)
            {
                case UpgradeType.Engine: return upgrades.EngineLevel(id);
                case UpgradeType.Handling: return upgrades.HandlingLevel(id);
                case UpgradeType.Brakes: return upgrades.BrakesLevel(id);
                case UpgradeType.Suspension: return upgrades.SuspensionLevel(id);
                default: return 0;
            }
        }

        public int GetUpgradeCost(UpgradeType type) =>
            upgrades == null ? 0 : upgrades.NextUpgradeCost(SelectedVehicle.id, type);

        public bool BuyUpgrade(UpgradeType type)
        {
            if (!SelectedVehicleOwned || upgrades == null || progression == null) return false;
            bool purchased = upgrades.TryUpgrade(SelectedVehicle.id, type, progression);
            if (purchased) ApplySelection();
            return purchased;
        }

        public bool IsOwned(int index)
        {
            VehicleDefinition data = GarageCatalog.GetVehicle(index);
            return data.unlockCost <= 0 || PlayerPrefs.GetInt(OwnedPrefix + data.id, 0) == 1;
        }

        public void SelectPaint(int index)
        {
            selectedPaintIndex = (index % GarageCatalog.Paints.Length + GarageCatalog.Paints.Length) % GarageCatalog.Paints.Length;
            SaveSelectedPaint();
            ApplyPaint();
            SelectionChanged?.Invoke(SelectedVehicle, selectedPaintIndex);
        }

        public void SelectWheelFinish(int index)
        {
            selectedWheelFinishIndex = (index % GarageCatalog.WheelFinishes.Length + GarageCatalog.WheelFinishes.Length) % GarageCatalog.WheelFinishes.Length;
            SaveSelectedWheelFinish();
            ApplyWheelFinish();
            SelectionChanged?.Invoke(SelectedVehicle, selectedPaintIndex);
        }

public void SelectSpoilerStyle(int index)
        {
            selectedSpoilerStyle = (index % 5 + 5) % 5;
            PlayerPrefs.SetInt(SpoilerPrefix + SelectedVehicle.id, selectedSpoilerStyle);
            PlayerPrefs.Save();
            ApplySpoilerStyle();
            SelectionChanged?.Invoke(SelectedVehicle, selectedPaintIndex);
        }

        public void SetPlateText(string value)
        {
            selectedPlateText = SanitizePlate(value);
            PlayerPrefs.SetString(PlatePrefix + SelectedVehicle.id, selectedPlateText);
            PlayerPrefs.Save();
            ApplyPlateText();
            SelectionChanged?.Invoke(SelectedVehicle, selectedPaintIndex);
        }

        private static string SanitizePlate(string value)
        {
            if (string.IsNullOrEmpty(value)) return "PSR 0001";
            System.Text.StringBuilder result = new System.Text.StringBuilder(8);
            for (int i = 0; i < value.Length && result.Length < 8; i++)
            {
                char ch = char.ToUpperInvariant(value[i]);
                if ((ch >= 'A' && ch <= 'Z') || (ch >= '0' && ch <= '9') || ch == ' ' || ch == '-') result.Append(ch);
            }
            return result.Length == 0 ? "PSR 0001" : result.ToString();
        }

        public void SelectWindowTint(int index)
        {
            selectedWindowTintIndex = (index % GarageCatalog.WindowTints.Length + GarageCatalog.WindowTints.Length) % GarageCatalog.WindowTints.Length;
            PlayerPrefs.SetInt(TintPrefix + SelectedVehicle.id, selectedWindowTintIndex);
            PlayerPrefs.Save();
            ApplyWindowTint();
            SelectionChanged?.Invoke(SelectedVehicle, selectedPaintIndex);
        }

        public void SelectUnderglow(int index)
        {
            selectedUnderglowIndex = (index % GarageCatalog.UnderglowColors.Length + GarageCatalog.UnderglowColors.Length) % GarageCatalog.UnderglowColors.Length;
            PlayerPrefs.SetInt(GlowPrefix + SelectedVehicle.id, selectedUnderglowIndex);
            PlayerPrefs.Save();
            ApplyUnderglow();
            SelectionChanged?.Invoke(SelectedVehicle, selectedPaintIndex);
        }

        public void SelectInteriorStyle(int index)
        {
            selectedInteriorStyle = (index % 5 + 5) % 5;
            PlayerPrefs.SetInt(InteriorPrefix + SelectedVehicle.id, selectedInteriorStyle);
            PlayerPrefs.Save();
            ApplyInteriorStyle();
            SelectionChanged?.Invoke(SelectedVehicle, selectedPaintIndex);
        }

        public void SelectCabinLightStyle(int index)
        {
            selectedCabinLightStyle = (index % 5 + 5) % 5;
            PlayerPrefs.SetInt(CabinLightPrefix + SelectedVehicle.id, selectedCabinLightStyle);
            PlayerPrefs.Save();
            ApplyCabinLighting();
            SelectionChanged?.Invoke(SelectedVehicle, selectedPaintIndex);
        }

        public void SelectExhaustStyle(int index)
        {
            selectedExhaustStyle = (index % 5 + 5) % 5;
            PlayerPrefs.SetInt(ExhaustPrefix + SelectedVehicle.id, selectedExhaustStyle);
            PlayerPrefs.Save();
            ApplyExhaustStyle();
            SelectionChanged?.Invoke(SelectedVehicle, selectedPaintIndex);
        }

        public void SelectBodyKitStyle(int index)
        {
            selectedBodyKitStyle = (index % 5 + 5) % 5;
            PlayerPrefs.SetInt(BodyKitPrefix + SelectedVehicle.id, selectedBodyKitStyle);
            PlayerPrefs.Save();
            ApplyBodyKitStyle();
            SelectionChanged?.Invoke(SelectedVehicle, selectedPaintIndex);
        }

        public void Configure(ArcadeVehicleController controller, Renderer[] renderers)
        {
            vehicleController = controller;
            paintRenderers = renderers;
            if (carVisual == null) carVisual = GetComponent<ProceduralCarVisual>();
            if (progression == null) progression = GetComponent<PlayerProgression>();
            if (upgrades == null) upgrades = GetComponent<VehicleUpgradeSystem>();
            ApplySelection();
        }

        private void LoadPaintForSelectedVehicle(bool migrateLegacyPaint)
        {
            string key = VehiclePaintPrefix + SelectedVehicle.id;
            int fallback = migrateLegacyPaint ? PlayerPrefs.GetInt(PaintKey, 0) : 0;
            selectedPaintIndex = Mathf.Clamp(PlayerPrefs.GetInt(key, fallback), 0, GarageCatalog.Paints.Length - 1);
            if (!PlayerPrefs.HasKey(key))
            {
                PlayerPrefs.SetInt(key, selectedPaintIndex);
                PlayerPrefs.Save();
            }
        }

        private void LoadWheelFinishForSelectedVehicle()
        {
            string key = WheelFinishPrefix + SelectedVehicle.id;
            selectedWheelFinishIndex = Mathf.Clamp(PlayerPrefs.GetInt(key, 0), 0, GarageCatalog.WheelFinishes.Length - 1);
            if (!PlayerPrefs.HasKey(key))
            {
                PlayerPrefs.SetInt(key, selectedWheelFinishIndex);
                PlayerPrefs.Save();
            }
        }

private void LoadCosmeticsForSelectedVehicle()
        {
            string id = SelectedVehicle.id;
            selectedSpoilerStyle = Mathf.Clamp(PlayerPrefs.GetInt(SpoilerPrefix + id, 0), 0, 4);
            selectedPlateText = SanitizePlate(PlayerPrefs.GetString(PlatePrefix + id, "PSR " + (selectedVehicleIndex + 1).ToString("0000")));
            selectedWindowTintIndex = Mathf.Clamp(PlayerPrefs.GetInt(TintPrefix + id, 0), 0, GarageCatalog.WindowTints.Length - 1);
            selectedUnderglowIndex = Mathf.Clamp(PlayerPrefs.GetInt(GlowPrefix + id, 0), 0, GarageCatalog.UnderglowColors.Length - 1);
            selectedExhaustStyle = Mathf.Clamp(PlayerPrefs.GetInt(ExhaustPrefix + id, 0), 0, 4);
            selectedBodyKitStyle = Mathf.Clamp(PlayerPrefs.GetInt(BodyKitPrefix + id, 0), 0, 4);
            selectedInteriorStyle = Mathf.Clamp(PlayerPrefs.GetInt(InteriorPrefix + id, 0), 0, 4);
            selectedCabinLightStyle = Mathf.Clamp(PlayerPrefs.GetInt(CabinLightPrefix + id, 0), 0, 4);
            PlayerPrefs.SetString(PlatePrefix + id, selectedPlateText);
            PlayerPrefs.Save();
        }

        private void SaveSelectedWheelFinish()
        {
            PlayerPrefs.SetInt(WheelFinishPrefix + SelectedVehicle.id, selectedWheelFinishIndex);
            PlayerPrefs.Save();
        }

        private void SaveSelectedPaint()
        {
            string key = VehiclePaintPrefix + SelectedVehicle.id;
            PlayerPrefs.SetInt(key, selectedPaintIndex);
            PlayerPrefs.SetInt(PaintKey, selectedPaintIndex);
            PlayerPrefs.Save();
        }

        private void ApplySelection()
        {
            VehicleDefinition data = SelectedVehicle;
            if (upgrades != null) upgrades.ApplyTo(vehicleController, SelectedVehicle);
            else if (vehicleController != null)
                vehicleController.ApplyGarageStats(Mathf.Lerp(6500f, 14500f, data.acceleration),
                    Mathf.Lerp(140f, 330f, data.topSpeed), data.handling);
            if (carVisual != null) carVisual.ApplyDefinition(data, GarageCatalog.Paints[selectedPaintIndex]);
            if (carVisual != null) paintRenderers = carVisual.GetPaintRenderers();
            ApplyPaint();
            ApplyWheelFinish();
            ApplySpoilerStyle();
            ApplyPlateText();
            ApplyWindowTint();
            ApplyUnderglow();
            ApplyExhaustStyle();
            ApplyBodyKitStyle();
            ApplyInteriorStyle();
            ApplyCabinLighting();
            SelectionChanged?.Invoke(SelectedVehicle, selectedPaintIndex);
        }

private void ApplyWindowTint()
        {
            if (carVisual != null) carVisual.SetWindowTint(GarageCatalog.WindowTints[selectedWindowTintIndex]);
        }

        private void ApplyInteriorStyle()
        {
            if (carVisual != null) carVisual.SetInteriorStyle(selectedInteriorStyle);
        }

        private void ApplyCabinLighting()
        {
            Color[] lights =
            {
                new Color(0.08f, 0.42f, 0.95f), new Color(0.05f, 0.85f, 0.95f),
                new Color(0.58f, 0.12f, 0.95f), new Color(0.95f, 0.12f, 0.08f),
                new Color(0.95f, 0.55f, 0.12f)
            };
            if (carVisual != null) carVisual.SetCabinLighting(lights[selectedCabinLightStyle]);
        }

        private void ApplyExhaustStyle()
        {
            if (carVisual != null) carVisual.SetExhaustStyle(selectedExhaustStyle);
        }

        private void ApplyBodyKitStyle()
        {
            if (carVisual != null) carVisual.SetBodyKitStyle(selectedBodyKitStyle);
        }

        private void ApplyUnderglow()
        {
            if (carVisual != null) carVisual.SetUnderglow(GarageCatalog.UnderglowColors[selectedUnderglowIndex]);
        }

        private void ApplySpoilerStyle()
        {
            if (carVisual != null) carVisual.SetSpoilerStyle(selectedSpoilerStyle);
        }

        private void ApplyPlateText()
        {
            if (carVisual != null) carVisual.SetPlateText(selectedPlateText);
        }

        private void ApplyWheelFinish()
        {
            if (carVisual != null) carVisual.SetWheelFinish(GarageCatalog.WheelFinishes[selectedWheelFinishIndex]);
        }

        private void ApplyPaint()
        {
            if (paintRenderers == null) return;
            Color color = GarageCatalog.Paints[selectedPaintIndex];
            if (carVisual != null) carVisual.SetPaint(color);
            if (paintBlock == null) paintBlock = new MaterialPropertyBlock();
            foreach (Renderer target in paintRenderers)
            {
                if (target == null) continue;
                target.GetPropertyBlock(paintBlock);
                paintBlock.SetColor(BaseColorId, color);
                paintBlock.SetColor(LegacyColorId, color);
                target.SetPropertyBlock(paintBlock);
            }
        }
    }
}