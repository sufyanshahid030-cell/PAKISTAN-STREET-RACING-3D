using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Third-person on-foot movement, procedural walk cycle and mobile touch pad.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerOnFootController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 4.2f;
        [SerializeField] private Transform cameraPivot;
        [SerializeField, Range(2f, 18f)] private float turnSpeed = 12f;
        private CharacterController controller;
        private CarShowroom nearbyShowroom;
        private GarageSelection garage;
        private PlayerVehicleExitController vehicleOwner;
        private Transform leftArm, rightArm, leftLeg, rightLeg, head;
        private float yaw, walkPhase;
        private bool custodyLocked;
        private bool hospitalizedLocked;
        private bool swimming;
        private bool diving;
        private float swimSurfaceY;
        private float diveOxygen = 20f;
        private const float MaxDiveOxygen = 20f;
        private PlayerMedicalProfile medical;
        private string message = "Walk to a showroom and choose a car";
        private Vector2 mobileMove;
        public bool IsMoving { get; private set; }

        public void SetSwimming(bool active, float surfaceY)
        {
            swimming = active;
            swimSurfaceY = surfaceY;
            diving = false;
            if (active) message = "SWIMMING - use MOVE controls; tap DIVE to go underwater";
            else if (!custodyLocked && !hospitalizedLocked) message = "You are out of the swimming pool";
        }

        public void SetDive(bool active) { if (swimming) diving = active; }

        public void SetCustodyLocked(bool locked)
        {
            custodyLocked = locked;
            if (locked) message = "POLICE CUSTODY - register case and complete release at station";
            else message = "You are free to leave the police station";
        }

        public void Configure(GarageSelection selection, PlayerVehicleExitController owner)
        {
            garage = selection; vehicleOwner = owner;
            medical = GetComponent<PlayerMedicalProfile>();
        }

        public void SetHospitalizedLocked(bool locked)
        {
            hospitalizedLocked = locked;
            if (locked) message = "HOSPITAL CARE - remain in the supervised recovery area";
            else if (!custodyLocked) message = "Medical discharge complete - you are free to move";
        }
        public void SetNearbyShowroom(CarShowroom showroom)
        {
            nearbyShowroom = showroom;
            if (showroom != null) message = showroom.ShowroomName;
        }
        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (cameraPivot == null && Camera.main != null) cameraPivot = Camera.main.transform;
            if (cameraPivot != null) yaw = cameraPivot.eulerAngles.y;
            CacheRig();
        }
        private void CacheRig()
        {
            Transform[] parts = GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < parts.Length; i++)
            {
                switch (parts[i].name)
                {
                    case "Left Arm": leftArm = parts[i]; break;
                    case "Right Arm": rightArm = parts[i]; break;
                    case "Left Leg": leftLeg = parts[i]; break;
                    case "Right Leg": rightLeg = parts[i]; break;
                    case "Head": head = parts[i]; break;
                }
            }
        }
        private void Update()
        {
            if (swimming)
            {
                if (diving)
                {
                    diveOxygen = Mathf.Max(0f,diveOxygen-Time.deltaTime);
                    if (diveOxygen <= 0f) { diving = false; message = "OXYGEN LOW - RETURNED TO SURFACE"; }
                }
                else diveOxygen = Mathf.Min(MaxDiveOxygen,diveOxygen+Time.deltaTime*1.8f);
            }
            if (medical != null && medical.IsHospitalized != hospitalizedLocked)
                SetHospitalizedLocked(medical.IsHospitalized);
            if (custodyLocked || hospitalizedLocked)
            {
                mobileMove = Vector2.zero;
                IsMoving = false;
                AnimateCharacter(0f);
                return;
            }
            Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (Application.isMobilePlatform && mobileMove.sqrMagnitude > input.sqrMagnitude) input = mobileMove;
            input = Vector2.ClampMagnitude(input, 1f);
            if (cameraPivot != null) yaw = cameraPivot.eulerAngles.y;
            Quaternion cameraYaw = Quaternion.Euler(0f, yaw, 0f);
            Vector3 move = cameraYaw * new Vector3(input.x, 0f, input.y);
            IsMoving = move.sqrMagnitude > 0.01f;
            if (IsMoving)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), Time.deltaTime * turnSpeed);
            if (swimming)
            {
                float targetY = swimSurfaceY + (diving ? -0.42f : 0.08f);
                Vector3 swimVelocity = move * (moveSpeed * 0.62f);
                Vector3 verticalCorrection = Vector3.up * Mathf.Clamp((targetY - transform.position.y) * 2.8f,-2.2f,2.2f);
                controller.Move((swimVelocity + verticalCorrection) * Time.deltaTime);
                IsMoving = IsMoving || Mathf.Abs(targetY-transform.position.y) > 0.08f;
            }
            else controller.SimpleMove(move * moveSpeed);
            AnimateCharacter(IsMoving ? input.magnitude : 0f);
#if UNITY_EDITOR || UNITY_STANDALONE
            if (Input.GetKeyDown(KeyCode.E) && vehicleOwner != null && Vector3.Distance(transform.position, vehicleOwner.transform.position) < 4f)
                vehicleOwner.EnterVehicle();
#endif
        }
        private void AnimateCharacter(float movement)
        {
            if (movement > 0.05f) walkPhase += Time.deltaTime * 9f * movement;
            else walkPhase = Mathf.Lerp(walkPhase, 0f, Time.deltaTime * 7f);
            float swing = Mathf.Sin(walkPhase) * (swimming ? 48f : 32f) * movement;
            if (swimming) { walkPhase += Time.deltaTime * 5f; swing = Mathf.Sin(walkPhase) * 48f; }
            SetSwing(leftArm, swing); SetSwing(rightArm, -swing);
            SetSwing(leftLeg, -swing); SetSwing(rightLeg, swing);
            if (head != null)
                head.localRotation = Quaternion.Slerp(head.localRotation, Quaternion.identity, Time.deltaTime * 5f);
        }
        private static void SetSwing(Transform limb, float degrees)
        {
            if (limb != null) limb.localRotation = Quaternion.Euler(degrees, 0f, 0f);
        }
        private void OnGUI()
        {
            float width = Mathf.Min(430f, Screen.width * 0.48f);
            GUI.Box(new Rect(16f, Screen.height - 165f, width, 145f), "ON FOOT");
            if (Application.isMobilePlatform)
            {
                float x = 22f, y = Screen.height - 245f, size = 48f;
                GUI.Box(new Rect(x, y, 156f, 148f), "MOVE");
                mobileMove = Vector2.zero;
                if (GUI.RepeatButton(new Rect(x + 52f, y + 8f, size, size), "▲")) mobileMove.y = 1f;
                if (GUI.RepeatButton(new Rect(x + 52f, y + 94f, size, size), "▼")) mobileMove.y = -1f;
                if (GUI.RepeatButton(new Rect(x + 5f, y + 51f, size, size), "◀")) mobileMove.x = -1f;
                if (GUI.RepeatButton(new Rect(x + 99f, y + 51f, size, size), "▶")) mobileMove.x = 1f;
            }
            GUI.Label(new Rect(28f, Screen.height - 135f, width - 24f, 25f), swimming ? (diving ? "UNDERWATER - DIVE MODE" : "SWIMMING - SURFACE MODE") : message);
            if (swimming && GUI.Button(new Rect(Screen.width - 142f, Screen.height - 225f, 120f, 48f), diving ? "SURFACE" : "DIVE"))
                SetDive(!diving);
            if (nearbyShowroom != null && garage != null)
            {
                GUI.Label(new Rect(28f, Screen.height - 110f, width - 24f, 22f), nearbyShowroom.ShowroomName + "  |  CASH Rs " + garage.Cash);
                int[] indices = nearbyShowroom.VehicleIndices;
                for (int i = 0; i < indices.Length; i++)
                {
                    if (!nearbyShowroom.TryGetVehicle(i, out VehicleDefinition car)) continue;
                    bool owned = garage.IsOwned(indices[i]);
                    string status = nearbyShowroom.GetSlotStatus(i, garage);
                    string label = car.displayName + "\nRs " + car.unlockCost + "\n" + status;
                    if (GUI.Button(new Rect(28f + i * ((width - 42f) / 3f), Screen.height - 82f, (width - 48f) / 3f, 48f), label))
                    {
                        if (nearbyShowroom.BuyVehicle(i, garage)) message = owned ? car.displayName + " selected from your garage" : car.displayName + " purchased - added to garage";
                        else message = "Purchase failed - check cash and ownership";
                    }
                }
            }
            if (!custodyLocked && !hospitalizedLocked && vehicleOwner != null && GUI.Button(new Rect(Screen.width - 180f, Screen.height - 90f, 160f, 58f), "ENTER CAR"))
                vehicleOwner.EnterVehicle();
        }
    }
}
