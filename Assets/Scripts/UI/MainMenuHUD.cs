using UnityEngine;
using UnityEngine.UI;
using System.Text;

namespace PakistanStreetRacing
{
    /// <summary>Premium front-end overlay for the generated prototype scene.</summary>
    public sealed class MainMenuHUD : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Text sectionTitle;
        [SerializeField] private Text sectionDescription;
        [SerializeField] private Button playButton;
        [SerializeField] private GameObject garagePanel;
        [SerializeField] private GameObject careerPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject modesPanel;
        [SerializeField] private VisualQualityHUD qualitySettings;
        [SerializeField] private WeatherHUD weatherSettings;
        [SerializeField] private CanvasGroup canvasGroup;
        private bool menuOpen = true;
        private float previousTimeScale = 1f;
        private bool lifecycleInitialized;
        public GameObject GaragePanel => garagePanel;
        public GameObject CareerPanel => careerPanel;
        public GameObject SettingsPanel => settingsPanel;
        public GameObject ModesPanel => modesPanel;

        public void Configure(Transform player, RaceSessionManager race, GameObject garageScreen, GameObject careerScreen, GameObject settingsScreen, GameObject modesScreen, VisualQualityHUD quality, WeatherHUD weather)
        {
            if (root != null) return;
            garagePanel = garageScreen;
            careerPanel = careerScreen;
            settingsPanel = settingsScreen;
            modesPanel = modesScreen;
            qualitySettings = quality;
            weatherSettings = weather;
            if (garagePanel != null) garagePanel.SetActive(false);
            if (careerPanel != null) careerPanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(false);
            if (modesPanel != null) modesPanel.SetActive(false);
            Build();
            BuildModeCatalog();
            if (garagePanel != null)
            {
                Button back = MakeButton(garagePanel.transform, "BACK TO MENU", new Vector2(0.72f, 0.08f), new Vector2(0.94f, 0.16f), true);
                back.onClick.AddListener(ReturnFromGarage);
            }
            if (careerPanel != null)
            {
                Button back = MakeButton(careerPanel.transform, "BACK TO MENU", new Vector2(0.72f, 0.08f), new Vector2(0.94f, 0.16f), true);
                back.onClick.AddListener(ReturnFromCareer);
            }
            if (modesPanel != null)
            {
                Button back = MakeButton(modesPanel.transform, "BACK TO MENU", new Vector2(0.72f, 0.08f), new Vector2(0.94f, 0.16f), true);
                back.onClick.AddListener(ReturnFromModes);
            }
            if (settingsPanel != null)
            {
                Button graphics = MakeButton(settingsPanel.transform, "CYCLE GRAPHICS QUALITY", new Vector2(0.30f, 0.56f), new Vector2(0.70f, 0.66f), true);
                graphics.onClick.AddListener(() => { if (qualitySettings != null) qualitySettings.CycleQuality(); });
                Button automatic = MakeButton(settingsPanel.transform, "AUTO GRAPHICS", new Vector2(0.30f, 0.43f), new Vector2(0.70f, 0.53f), false);
                automatic.onClick.AddListener(() => { if (qualitySettings != null) qualitySettings.ResetAutomatic(); });
                Button weather = MakeButton(settingsPanel.transform, "CYCLE WEATHER", new Vector2(0.30f, 0.30f), new Vector2(0.70f, 0.40f), false);
                weather.onClick.AddListener(() => { if (weatherSettings != null) weatherSettings.CycleWeather(); });
                Button back = MakeButton(settingsPanel.transform, "BACK TO MENU", new Vector2(0.72f, 0.08f), new Vector2(0.94f, 0.16f), true);
                back.onClick.AddListener(ReturnFromSettings);
            }
            SetSection("WELCOME TO SAHIWAL", "Your Pakistan road trip starts in Sahiwal. Drive through real towns, villages and highways to reach the other city worlds.\n\nFREE ROAM  •  CAREER  •  STORY  •  DRIFT  •  DRAG");
        }

        private void Update()
        {
            // Android hardware Back is commonly surfaced by Unity as Escape.
            if (!Input.GetKeyDown(KeyCode.Escape)) return;
            if (garagePanel != null && garagePanel.activeSelf) ReturnFromGarage();
            else if (careerPanel != null && careerPanel.activeSelf) ReturnFromCareer();
            else if (modesPanel != null && modesPanel.activeSelf) ReturnFromModes();
            else if (settingsPanel != null && settingsPanel.activeSelf) ReturnFromSettings();
            else if (menuOpen) CloseMenu();
            else OpenMenu();
        }

        private void Start()
        {
            previousTimeScale = Mathf.Max(0f, Time.timeScale);
            lifecycleInitialized = true;
            Time.timeScale = 0f;
        }

        private void OnEnable()
        {
            // Re-enabling this HUD must restore its pause behavior without
            // replacing the time scale captured during the previous disable.
            if (!lifecycleInitialized || !menuOpen) return;
            previousTimeScale = Mathf.Max(0f, Time.timeScale);
            Time.timeScale = 0f;
        }

        private void OnDisable()
        {
            if (lifecycleInitialized && menuOpen)
                Time.timeScale = previousTimeScale;
        }

        private void OnDestroy()
        {
            if (lifecycleInitialized && menuOpen)
                Time.timeScale = previousTimeScale;
        }

        private void Build()
        {
            root = new GameObject("PSR Main Menu", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            root.transform.SetParent(transform, false);
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
            root.GetComponent<Image>().color = new Color(0.012f, 0.028f, 0.052f, 0.78f);
            canvasGroup = root.GetComponent<CanvasGroup>();

            Text brand = MakeText(root.transform, "PSR  /  PAKISTAN STREET RACING", 17, new Vector2(0.08f, 0.88f), new Vector2(0.58f, 0.96f), TextAnchor.MiddleLeft, new Color(0.35f, 0.9f, 1f));
            brand.fontStyle = FontStyle.Bold;
            Text title = MakeText(root.transform, "OWN THE\nSTREETS.", 58, new Vector2(0.08f, 0.48f), new Vector2(0.62f, 0.82f), TextAnchor.MiddleLeft, Color.white);
            title.fontStyle = FontStyle.Bold;
            MakeText(root.transform, "PAKISTAN • STREET • SPEED", 16, new Vector2(0.085f, 0.42f), new Vector2(0.62f, 0.49f), TextAnchor.MiddleLeft, new Color(0.35f, 0.9f, 1f));

            sectionTitle = MakeText(root.transform, "WELCOME TO PAKISTAN", 22, new Vector2(0.08f, 0.28f), new Vector2(0.62f, 0.36f), TextAnchor.MiddleLeft, new Color(1f, 0.78f, 0.35f));
            sectionTitle.fontStyle = FontStyle.Bold;
            sectionDescription = MakeText(root.transform, "Explore the city and make your name.", 15, new Vector2(0.08f, 0.13f), new Vector2(0.62f, 0.27f), TextAnchor.UpperLeft, new Color(0.78f, 0.85f, 0.91f));

            string[] labels = { "PLAY", "GARAGE", "CAREER", "GAME MODES", "SETTINGS" };
            string[] descriptions =
            {
                "Start in Sahiwal Free Roam. Travel through towns and villages toward the other Pakistan city worlds.",
                "90-car catalogue • 20 paint colours • Engine, handling and brake upgrades.\nPakistani-market Suzuki, Toyota and Honda entries included.",
                "24 events across 8 story chapters. Win races, earn cash and reputation.",
                "Free Roam • Quick Race • Circuit • Street Race • Drift • Drag • Time Trial • Police Chase • Championship • Parking and more.",
                "Graphics quality, weather, day/night and camera controls are available in the prototype HUD. Device-safe quality settings are planned for final tuning."
            };
            for (int i = 0; i < labels.Length; i++)
            {
                int index = i;
                Button button = MakeButton(root.transform, labels[i], new Vector2(0.70f, 0.76f - i * 0.115f), new Vector2(0.94f, 0.85f - i * 0.115f), i == 0);
                button.onClick.AddListener(() => SelectSection(index, descriptions[index]));
                if (i == 0) playButton = button;
            }
            Button close = MakeButton(root.transform, "START DRIVING", new Vector2(0.70f, 0.12f), new Vector2(0.94f, 0.21f), true);
            close.onClick.AddListener(CloseMenu);
        }

        private void BuildModeCatalog()
        {
            if (modesPanel == null) return;
            StringBuilder summary = new StringBuilder("ALL 15 GAME MODES\n");
            for (int i = 0; i < GameModeCatalog.All.Length; i++)
            {
                GameModeInfo mode = GameModeCatalog.All[i];
                string state = GameModeCatalog.GetAvailabilityLabel(mode.mode);
                summary.Append("• ").Append(mode.title).Append("  —  ").Append(state).Append('\n');
            }
            Text catalog = MakeText(modesPanel.transform, summary.ToString(), 13,
                new Vector2(0.035f, 0.22f), new Vector2(0.44f, 0.78f),
                TextAnchor.UpperLeft, new Color(0.82f, 0.9f, 0.96f));
            catalog.fontStyle = FontStyle.Normal;
        }

        private void SelectSection(int index, string description)
        {
            SetSection(index == 0 ? "READY TO RACE" : index == 1 ? "YOUR GARAGE" : index == 2 ? "CAREER & STORY" : index == 3 ? "CHOOSE YOUR MODE" : "SETTINGS", description);
            if (index == 0) CloseMenu();
            else if (index == 1 && garagePanel != null)
            {
                root.SetActive(false);
                garagePanel.SetActive(true);
            }
            else if (index == 2 && careerPanel != null)
            {
                root.SetActive(false);
                careerPanel.SetActive(true);
            }
            else if (index == 3 && modesPanel != null)
            {
                root.SetActive(false);
                modesPanel.SetActive(true);
            }
            else if (index == 4 && settingsPanel != null)
            {
                root.SetActive(false);
                settingsPanel.SetActive(true);
            }
        }

        private void SetSection(string title, string description)
        {
            if (sectionTitle != null) sectionTitle.text = title;
            if (sectionDescription != null) sectionDescription.text = description;
        }

        public void ReturnFromGarage()
        {
            if (garagePanel != null) garagePanel.SetActive(false);
            OpenMenu();
        }

        public void ReturnFromCareer()
        {
            if (careerPanel != null) careerPanel.SetActive(false);
            OpenMenu();
        }

        public void ReturnFromModes()
        {
            if (modesPanel != null) modesPanel.SetActive(false);
            OpenMenu();
        }

        public void ReturnFromSettings()
        {
            if (settingsPanel != null) settingsPanel.SetActive(false);
            OpenMenu();
        }

        public void OpenMenu()
        {
            if (root == null) Build();
            if (!menuOpen)
                previousTimeScale = Mathf.Max(0f, Time.timeScale);
            menuOpen = true;
            root.SetActive(true);
            if (canvasGroup != null) canvasGroup.alpha = 1f;
            Time.timeScale = 0f;
        }

        public void CloseMenu()
        {
            if (!menuOpen) return;
            menuOpen = false;
            if (root != null) root.SetActive(false);
            Time.timeScale = previousTimeScale;
        }

        private static Text MakeText(Transform parent, string value, int size, Vector2 min, Vector2 max, TextAnchor alignment, Color color)
        {
            GameObject go = new GameObject(value, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform r = go.GetComponent<RectTransform>(); r.anchorMin = min; r.anchorMax = max; r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
            Text text = go.GetComponent<Text>(); text.text = value; text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); if (text.font == null) text.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); text.fontSize = size; text.alignment = alignment; text.color = color; text.raycastTarget = false; text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static Button MakeButton(Transform parent, string label, Vector2 min, Vector2 max, bool primary)
        {
            GameObject go = new GameObject(label + " Menu Button", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform r = go.GetComponent<RectTransform>(); r.anchorMin = min; r.anchorMax = max; r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
            Image image = go.GetComponent<Image>(); image.color = primary ? new Color(0.04f, 0.55f, 0.68f, 0.95f) : new Color(0.07f, 0.12f, 0.18f, 0.96f);
            Button button = go.GetComponent<Button>(); button.targetGraphic = image;
            Text text = MakeText(go.transform, label, 16, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter, Color.white); text.fontStyle = FontStyle.Bold;
            return button;
        }
    }
}