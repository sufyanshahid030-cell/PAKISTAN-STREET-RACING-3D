using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Lightweight third-person on-foot controller and walk-up showroom interaction.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerOnFootController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 4.2f;
        [SerializeField] private Transform cameraPivot;
        private CharacterController controller;
        private CarShowroom nearbyShowroom;
        private GarageSelection garage;
        private PlayerVehicleExitController vehicleOwner;
        private float yaw;
        private string message = "Walk to a showroom and choose a car";
        public void Configure(GarageSelection selection, PlayerVehicleExitController owner)
        {
            garage = selection; vehicleOwner = owner;
        }
        public void SetNearbyShowroom(CarShowroom showroom) { nearbyShowroom = showroom; if (showroom != null) message = showroom.ShowroomName; }
        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (cameraPivot == null && Camera.main != null) cameraPivot = Camera.main.transform;
            if (cameraPivot != null) yaw = cameraPivot.eulerAngles.y;
        }
        private void Update()
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            Vector3 input = new Vector3(h, 0f, v);
            if (input.sqrMagnitude > 1f) input.Normalize();
            if (cameraPivot != null) yaw = cameraPivot.eulerAngles.y;
            Vector3 forward = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            Vector3 right = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
            Vector3 move = forward * input.z + right * input.x;
            if (move.sqrMagnitude > 0.001f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), Time.deltaTime * 12f);
            controller.SimpleMove(move * moveSpeed);
#if UNITY_EDITOR || UNITY_STANDALONE
            if (Input.GetKeyDown(KeyCode.E) && vehicleOwner != null && Vector3.Distance(transform.position, vehicleOwner.transform.position) < 4f)
                vehicleOwner.EnterVehicle();
#endif
        }
        private void OnGUI()
        {
            float width = Mathf.Min(430f, Screen.width * 0.48f);
            GUI.Box(new Rect(16f, Screen.height - 165f, width, 145f), "ON FOOT");\n            if (Application.isMobilePlatform) GUI.Box(new Rect(18f, Screen.height - 260f, 125f, 82f), "MOVE");
            GUI.Label(new Rect(28f, Screen.height - 135f, width - 24f, 25f), message);
            if (nearbyShowroom != null && garage != null)
            {
                GUI.Label(new Rect(28f, Screen.height - 110f, width - 24f, 22f), nearbyShowroom.ShowroomName);
                int[] indices = nearbyShowroom.VehicleIndices;
                for (int i = 0; i < indices.Length; i++)
                {
                    VehicleDefinition car = GarageCatalog.GetVehicle(indices[i]);
                    string label = garage.IsOwned(indices[i]) ? "OWNED - SELECT" : "BUY";
                    if (GUI.Button(new Rect(28f + i * ((width - 42f) / 3f), Screen.height - 82f, (width - 48f) / 3f, 48f),
                        car.displayName + "\nRs " + car.unlockCost + "\n" + label))
                    {
                        if (nearbyShowroom.BuyVehicle(i, garage)) message = car.displayName + " added to your garage";
                        else message = "Purchase failed";
                    }
                }
            }
            if (vehicleOwner != null && GUI.Button(new Rect(Screen.width - 180f, Screen.height - 90f, 160f, 58f), "ENTER CAR"))
                vehicleOwner.EnterVehicle();
        }
    }
}
