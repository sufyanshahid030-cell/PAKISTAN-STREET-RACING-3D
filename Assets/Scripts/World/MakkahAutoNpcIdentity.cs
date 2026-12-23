using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Runtime identity used by the Makkah Auto proximity interaction system.</summary>
    public sealed class MakkahAutoNpcIdentity : MonoBehaviour
    {
        public string role;
        public string displayName;
        public int age;

        public void Configure(string npcRole, string npcDisplayName, int npcAge)
        {
            role = npcRole;
            displayName = npcDisplayName;
            age = npcAge;
        }
    }
}
