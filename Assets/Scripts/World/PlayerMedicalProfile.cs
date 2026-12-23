using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Arcade injury state used by hospital checkup, treatment and surgery.</summary>
    public sealed class PlayerMedicalProfile : MonoBehaviour
    {
        private const string HealthKey = "PSR_Medical_Health";
        private const string InjuryKey = "PSR_Medical_Injury";
        private const string HospitalizedKey = "PSR_Medical_Hospitalized";
        private float lastInjuryTime = -10f;
        [SerializeField, Range(0, 100)] private int health = 100;
        [SerializeField, Range(0, 100)] private int injurySeverity;
        public int Health => Mathf.Clamp(health, 0, 100);
        public int InjurySeverity => Mathf.Clamp(injurySeverity, 0, 100);
        public bool IsHospitalized { get; private set; }
        public bool IsFullyRecovered => health >= 100 && injurySeverity <= 0;
        public bool NeedsSurgery => injurySeverity >= 65;
        public string Condition => injurySeverity >= 65 ? "Critical injury - surgery advised" :
            injurySeverity >= 25 ? "Injured - treatment required" :
            health < 100 ? "Minor injury - checkup advised" : "Healthy";

        private void Awake()
        {
            health = Mathf.Clamp(PlayerPrefs.GetInt(HealthKey, 100), 0, 100);
            injurySeverity = Mathf.Clamp(PlayerPrefs.GetInt(InjuryKey, 0), 0, 100);
            IsHospitalized = PlayerPrefs.GetInt(HospitalizedKey, 0) == 1;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (Time.time - lastInjuryTime < 3.5f || collision == null) return;
            float impactSpeed = collision.relativeVelocity.magnitude;
            if (impactSpeed < 8f) return;
            lastInjuryTime = Time.time;
            RegisterCrashInjury(Mathf.Clamp(Mathf.RoundToInt((impactSpeed - 6f) * 1.4f), 1, 35));
        }

        public void RegisterCrashInjury(int severity)
        {
            int amount = Mathf.Clamp(severity, 1, 40);
            injurySeverity = Mathf.Clamp(injurySeverity + amount, 0, 100);
            health = Mathf.Clamp(health - amount, 0, 100);
            Save();
        }

        public void SetHospitalized(bool hospitalized)
        {
            IsHospitalized = hospitalized;
            Save();
        }

        public bool Checkup()
        {
            return health < 100 || injurySeverity > 0;
        }

        public bool Treat()
        {
            if (!Checkup()) return false;
            health = Mathf.Min(100, health + 35);
            injurySeverity = Mathf.Max(0, injurySeverity - 35);
            Save();
            return true;
        }

        public bool PerformSurgery()
        {
            if (!NeedsSurgery) return false;
            health = Mathf.Min(100, health + 75);
            injurySeverity = Mathf.Max(0, injurySeverity - 75);
            Save();
            return true;
        }

        public bool TryUseFirstAidKit(PlayerRoadsideInventory inventory)
        {
            if (inventory == null || IsHospitalized || (health >= 100 && injurySeverity <= 0) ||
                !inventory.TryRemove("first_aid_kit", 1)) return false;
            health = Mathf.Min(100, health + 20);
            injurySeverity = Mathf.Max(0, injurySeverity - 15);
            Save();
            return true;
        }

        public bool CompleteHospitalRecovery()
        {
            if (!IsHospitalized || IsFullyRecovered) return false;
            health = 100;
            injurySeverity = 0;
            Save();
            return true;
        }

        public void CopyStateTo(PlayerMedicalProfile target)
        {
            if (target == null || target == this) return;
            target.health = health;
            target.injurySeverity = injurySeverity;
            target.IsHospitalized = IsHospitalized;
            target.Save();
        }

        private void Save()
        {
            PlayerPrefs.SetInt(HealthKey, health);
            PlayerPrefs.SetInt(InjuryKey, injurySeverity);
            PlayerPrefs.SetInt(HospitalizedKey, IsHospitalized ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
