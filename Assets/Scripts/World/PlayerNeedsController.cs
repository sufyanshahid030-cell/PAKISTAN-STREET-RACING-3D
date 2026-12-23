using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Persistent hunger and thirst needs for on-foot free-roam play.</summary>
    public sealed class PlayerNeedsController : MonoBehaviour
    {
        private const string HungerKey = "PSR_Player_Hunger";
        private const string ThirstKey = "PSR_Player_Thirst";
        [SerializeField, Range(0f, 100f)] private float hunger = 100f;
        [SerializeField, Range(0f, 100f)] private float thirst = 100f;
        [SerializeField, Min(0f)] private float hungerDrainPerMinute = 0.08f;
        [SerializeField, Min(0f)] private float thirstDrainPerMinute = 0.12f;
        private float saveTimer;

        public float Hunger => Mathf.Clamp(hunger, 0f, 100f);
        public float Thirst => Mathf.Clamp(thirst, 0f, 100f);
        public string Condition => Hunger < 20f || Thirst < 20f ? "Needs attention" :
            Hunger < 45f || Thirst < 45f ? "Getting hungry or thirsty" : "Feeling fine";

        private void Awake()
        {
            hunger = Mathf.Clamp(PlayerPrefs.GetFloat(HungerKey, 100f), 0f, 100f);
            thirst = Mathf.Clamp(PlayerPrefs.GetFloat(ThirstKey, 100f), 0f, 100f);
        }

        private void Update()
        {
            float dt = Mathf.Max(0f, Time.deltaTime);
            if (dt <= 0f) return;
            hunger = Mathf.Max(0f, hunger - hungerDrainPerMinute * dt / 60f);
            thirst = Mathf.Max(0f, thirst - thirstDrainPerMinute * dt / 60f);
            saveTimer += dt;
            if (saveTimer >= 15f) { Save(); saveTimer = 0f; }
        }

        public bool TryEatSnack(PlayerRoadsideInventory inventory)
        {
            if (inventory == null || hunger >= 99.5f || !inventory.TryRemove("snack_pack", 1)) return false;
            hunger = Mathf.Min(100f, hunger + 35f);
            Save();
            return true;
        }

        public bool TryDrinkWater(PlayerRoadsideInventory inventory)
        {
            if (inventory == null || thirst >= 99.5f || !inventory.TryRemove("water_bottle", 1)) return false;
            thirst = Mathf.Min(100f, thirst + 45f);
            Save();
            return true;
        }

        private void Save()
        {
            PlayerPrefs.SetFloat(HungerKey, Hunger);
            PlayerPrefs.SetFloat(ThirstKey, Thirst);
            PlayerPrefs.Save();
        }

        private void OnApplicationPause(bool paused) { if (paused) Save(); }
        private void OnApplicationQuit() { Save(); }
    }
}
