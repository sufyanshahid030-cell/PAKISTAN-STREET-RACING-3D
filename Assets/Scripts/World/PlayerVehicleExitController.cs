using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Switches between the existing drivable car and a walkable human character.</summary>
    public sealed class PlayerVehicleExitController : MonoBehaviour
    {
        [SerializeField] private ArcadeVehicleController vehicle;
        [SerializeField] private Rigidbody body;
        [SerializeField] private Collider vehicleCollider;
        [SerializeField] private ProceduralCarVisual carVisual;
        [SerializeField] private GarageSelection garage;
        [SerializeField] private MobileVehicleInput mobileInput;
        [SerializeField] private VehicleAccessPanelController accessPanels;
        private GameObject human;
        private PlayerOnFootController onFoot;
        private bool walking;
        private bool hospitalVehicleLock;
        private bool policeCustodyLock;
        private PlayerMedicalProfile medical;
        public bool IsWalking => walking;
        public bool IsHospitalVehicleLocked => hospitalVehicleLock;
        public bool IsPoliceCustodyLocked => policeCustodyLock;

        public void SetPoliceCustodyLock(bool locked)
        {
            policeCustodyLock = locked;
            if (onFoot != null) onFoot.SetCustodyLocked(locked);
        }
        public Transform HumanTransform => human != null ? human.transform : null;

        private void Awake()
        {
            if (vehicle == null) vehicle = GetComponent<ArcadeVehicleController>();
            if (body == null) body = GetComponent<Rigidbody>();
            if (vehicleCollider == null) vehicleCollider = GetComponent<Collider>();
            if (carVisual == null) carVisual = GetComponent<ProceduralCarVisual>();
            if (garage == null) garage = GetComponent<GarageSelection>();
            if (mobileInput == null) mobileInput = GetComponent<MobileVehicleInput>();
            if (medical == null) medical = GetComponent<PlayerMedicalProfile>();
            if (accessPanels == null) accessPanels = GetComponent<VehicleAccessPanelController>();
            if (accessPanels == null) accessPanels = gameObject.AddComponent<VehicleAccessPanelController>();
        }

        private void Update()
        {
            if (!walking && medical != null)
            {
                bool shouldLock = medical.IsHospitalized;
                if (shouldLock != hospitalVehicleLock)
                {
                    hospitalVehicleLock = shouldLock;
                    if (vehicle != null) vehicle.enabled = !shouldLock;
                    if (mobileInput != null) mobileInput.enabled = !shouldLock;
                    if (body != null && shouldLock)
                    {
                        body.velocity = Vector3.zero;
                        body.angularVelocity = Vector3.zero;
                    }
                }
            }
#if UNITY_EDITOR || UNITY_STANDALONE
            if (!walking && Input.GetKeyDown(KeyCode.E)) ExitVehicle();
#endif
        }

        public void ExitVehicle()
        {
            if (walking || vehicle == null || vehicle.SpeedKph > 2f) return;
            Vector3 side = transform.right * -1.8f;
            Vector3 spawn = transform.position + side + Vector3.up * 0.2f;
            if (Physics.CheckSphere(spawn + Vector3.up * 0.9f, 0.42f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                side = transform.right * 1.8f;
                spawn = transform.position + side + Vector3.up * 0.2f;
                if (Physics.CheckSphere(spawn + Vector3.up * 0.9f, 0.42f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return;
            }
            RaycastHit groundHit;
            if (Physics.Raycast(spawn + Vector3.up * 2f, Vector3.down, out groundHit, 5f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                spawn.y = groundHit.point.y + 0.08f;
            if (accessPanels != null)
            {
                if (side == transform.right * -1.8f) accessPanels.OpenLeftDoor();
                else accessPanels.OpenRightDoor();
            }
            human = new GameObject("Player Human Character");
            human.transform.position = spawn;
            human.transform.rotation = transform.rotation;
            CharacterController characterCollider = human.AddComponent<CharacterController>();
            characterCollider.height = 1.75f; characterCollider.radius = 0.32f; characterCollider.center = new Vector3(0f, 0.88f, 0f);
            BuildHuman(human.transform);
            PlayerMedicalProfile humanMedical = human.AddComponent<PlayerMedicalProfile>();
            TransferHospitalPatientProfile(GetComponent<PlayerMedicalProfile>(), humanMedical);
            onFoot = human.AddComponent<PlayerOnFootController>();
            onFoot.Configure(garage, this);
            if (policeCustodyLock) onFoot.SetCustodyLocked(true);
            PlayerOnFootServiceHUD serviceHud = human.AddComponent<PlayerOnFootServiceHUD>();
            RoadsideInteractionHUD vehicleServices = GetComponent<RoadsideInteractionHUD>();
            serviceHud.Configure(GetComponent<PlayerProgression>(), humanMedical,
                vehicleServices != null ? vehicleServices.NearbyHospital : null,
                vehicleServices != null ? vehicleServices.NearbyPoliceStation : null,
                vehicleServices != null ? vehicleServices.NearbyShop : null,
                vehicleServices != null ? vehicleServices.NearbyWorkshop : null,
                GetComponent<VehicleConditionController>(), transform);
            SetVehicleVisible(false);
            vehicle.enabled = false;
            if (mobileInput != null) mobileInput.enabled = false;
            if (body != null) { body.velocity = Vector3.zero; body.angularVelocity = Vector3.zero; body.isKinematic = true; }
            walking = true;
            SetCameraTarget(human.transform);
        }

        public void EnterVehicle()
        {
            if (!walking || policeCustodyLock || human == null ||
                Vector3.Distance(human.transform.position, transform.position) > 5f) return;
            PlayerMedicalProfile walkingMedical = human.GetComponent<PlayerMedicalProfile>();
            PlayerMedicalProfile vehicleMedical = GetComponent<PlayerMedicalProfile>();
            if (walkingMedical != null && walkingMedical.IsHospitalized) return;
            if (walkingMedical != null) walkingMedical.CopyStateTo(vehicleMedical);
            hospitalVehicleLock = vehicleMedical != null && vehicleMedical.IsHospitalized;
            Destroy(human); human = null; onFoot = null;
            if (body != null) body.isKinematic = false;
            if (vehicleCollider != null) vehicleCollider.enabled = true;
            SetVehicleVisible(true);
            if (accessPanels != null) accessPanels.CloseAllDoors();
            vehicle.enabled = !hospitalVehicleLock;
            if (mobileInput != null) mobileInput.enabled = !hospitalVehicleLock;
            walking = false;
            SetCameraTarget(transform);
        }

        private void OnGUI()
        {
            if (walking || vehicle == null || vehicle.SpeedKph > 2f) return;
            float width = 170f;
            Rect button = new Rect(Screen.width - width - 22f, Screen.height - 104f, width, 62f);
            if (GUI.Button(button, "EXIT VEHICLE"))
                ExitVehicle();
        }

        private static void TransferHospitalPatientProfile(PlayerMedicalProfile from, PlayerMedicalProfile to)
        {
            if (from == null || to == null) return;
            HospitalFacility[] hospitals = FindObjectsOfType<HospitalFacility>();
            for (int i = 0; i < hospitals.Length; i++)
                if (hospitals[i] != null) hospitals[i].TransferPatientProfile(from, to);
        }

        private void SetVehicleVisible(bool visible)
        {
            if (carVisual != null)
            {
                Renderer[] renderers = carVisual.GetComponentsInChildren<Renderer>(true);
                for (int i = 0; i < renderers.Length; i++) renderers[i].enabled = visible;
            }
            if (accessPanels != null)
            {
                Renderer[] panelRenderers = accessPanels.GetComponentsInChildren<Renderer>(true);
                for (int i = 0; i < panelRenderers.Length; i++) panelRenderers[i].enabled = visible;
            }
            if (vehicleCollider != null) vehicleCollider.enabled = visible;
        }
        private static void SetCameraTarget(Transform target)
        {
            if (Camera.main == null) return;
            VehicleCameraFollow follow = Camera.main.GetComponent<VehicleCameraFollow>();
            if (follow != null) follow.SetTarget(target);
        }
        private static void BuildHuman(Transform root)
        {
            Material skin = MakeMaterial(new Color(0.62f, 0.40f, 0.27f));
            Material shirt = MakeMaterial(new Color(0.08f, 0.22f, 0.38f));
            Material trousers = MakeMaterial(new Color(0.10f, 0.12f, 0.16f));
            Material hair = MakeMaterial(new Color(0.035f, 0.025f, 0.02f));
            Part(root, "Body", PrimitiveType.Capsule, new Vector3(0f, 1.05f, 0f), new Vector3(0.48f, 0.52f, 0.25f), shirt);
            Part(root, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.83f, 0f), new Vector3(0.34f, 0.40f, 0.32f), skin);
            Part(root, "Hair", PrimitiveType.Sphere, new Vector3(0f, 2.00f, -0.025f), new Vector3(0.35f, 0.20f, 0.34f), hair);
            for (int s = -1; s <= 1; s += 2)
            {
                Part(root, s < 0 ? "Left Arm" : "Right Arm", PrimitiveType.Capsule, new Vector3(s * 0.34f, 1.12f, 0f), new Vector3(0.14f, 0.43f, 0.14f), shirt);
                Part(root, s < 0 ? "Left Leg" : "Right Leg", PrimitiveType.Capsule, new Vector3(s * 0.14f, 0.42f, 0f), new Vector3(0.16f, 0.43f, 0.16f), trousers);
                Part(root, "Shoe", PrimitiveType.Cube, new Vector3(s * 0.14f, 0.10f, 0.08f), new Vector3(0.22f, 0.13f, 0.34f), hair);
            }
        }
        private static void Part(Transform parent, string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
        {
            // A dedicated pivot keeps arm/leg rotation centred at the shoulder/hip,
            // instead of swinging the whole limb around the character origin.
            GameObject pivot = new GameObject(name);
            pivot.transform.SetParent(parent, false);
            pivot.transform.localPosition = position;
            GameObject mesh = GameObject.CreatePrimitive(type);
            mesh.name = name + " Mesh";
            mesh.transform.SetParent(pivot.transform, false);
            mesh.transform.localPosition = Vector3.zero;
            mesh.transform.localScale = scale;
            Renderer r = mesh.GetComponent<Renderer>(); if (r != null) r.sharedMaterial = material;
            Collider c = mesh.GetComponent<Collider>(); if (c != null) Object.Destroy(c);
        }
        private static Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader); material.color = color; return material;
        }
    }
}
