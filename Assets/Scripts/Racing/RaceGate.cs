using UnityEngine;

namespace PakistanStreetRacing
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class RaceGate : MonoBehaviour
    {
        [SerializeField] private int gateIndex;
        [SerializeField] private RaceSessionManager race;

        public int GateIndex => gateIndex;
        public RaceSessionManager Race => race;

        public void Configure(int index, RaceSessionManager manager)
        {
            gateIndex = index;
            race = manager;
            BoxCollider box = GetComponent<BoxCollider>();
            box.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            ArcadeVehicleController vehicle = other.GetComponentInParent<ArcadeVehicleController>();
            if (vehicle != null && race != null)
                race.TryPassGate(gateIndex, vehicle.transform);
        }
    }
}