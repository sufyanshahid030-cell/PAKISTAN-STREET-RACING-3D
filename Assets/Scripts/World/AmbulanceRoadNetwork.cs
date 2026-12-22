using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Scene-authored connected road graph used by ambulance routing.</summary>
    public sealed class AmbulanceRoadNetwork : MonoBehaviour
    {
        [SerializeField] private AmbulanceRoadLink[] links = new AmbulanceRoadLink[0];
        public AmbulanceRoadLink[] Links => links;

        public void Configure(AmbulanceRoadLink[] configuredLinks)
        {
            links = configuredLinks ?? new AmbulanceRoadLink[0];
        }
    }
}
