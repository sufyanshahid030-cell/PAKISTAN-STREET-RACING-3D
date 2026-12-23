using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Runtime identity used by the Makkah Auto proximity interaction system.</summary>
    public sealed class MakkahAutoNpcIdentity : MonoBehaviour
    {
        public string role;
        public string displayName;
        public int age;
        public string assignedDuty = "General shop duty";
        public int dailyWage;
        public bool isOnDuty = true;

        public void Configure(string npcRole, string npcDisplayName, int npcAge)
        {
            role = npcRole;
            displayName = npcDisplayName;
            age = npcAge;
        }
    }
}
