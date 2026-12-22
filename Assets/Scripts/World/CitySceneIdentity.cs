using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class CitySceneIdentity : MonoBehaviour
    {
        [SerializeField] private string cityId;
        [SerializeField] private string cityName;
        public string CityId => cityId;
        public string CityName => cityName;
        public void Configure(string id, string name) { cityId = id; cityName = name; }
    }
}
