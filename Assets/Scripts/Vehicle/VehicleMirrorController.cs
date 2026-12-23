using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Procedural side mirrors with adjustable aim and powered fold/unfold.</summary>
    [DisallowMultipleComponent]
    public sealed class VehicleMirrorController : MonoBehaviour
    {
        [SerializeField] private bool mirrorsFolded;
        [SerializeField, Range(-25f, 25f)] private float horizontalAim;
        [SerializeField, Range(-15f, 15f)] private float verticalAim;
        [SerializeField] private float movementSpeed = 7f;
        private Transform leftHousing;
        private Transform rightHousing;
        private Transform leftGlass;
        private Transform rightGlass;
        private Quaternion leftTarget;
        private Quaternion rightTarget;
        private Material housingMaterial;
        private Material glassMaterial;
        public bool MirrorsFolded => mirrorsFolded;
        public float HorizontalAim => horizontalAim;
        public float VerticalAim => verticalAim;

        private void Awake()
        {
            BuildMirrors();
            UpdateTargets(true);
        }

        private void Update()
        {
            UpdateTargets(false);
        }

        private void UpdateTargets(bool immediate)
        {
            float fold = mirrorsFolded ? 72f : 0f;
            leftTarget = Quaternion.Euler(verticalAim, -horizontalAim - fold, -fold * 0.35f);
            rightTarget = Quaternion.Euler(verticalAim, horizontalAim + fold, fold * 0.35f);
            float blend = immediate ? 1f : 1f - Mathf.Exp(-movementSpeed * Time.deltaTime);
            if (leftHousing != null) leftHousing.localRotation = Quaternion.Slerp(leftHousing.localRotation, leftTarget, blend);
            if (rightHousing != null) rightHousing.localRotation = Quaternion.Slerp(rightHousing.localRotation, rightTarget, blend);
        }

        public void ToggleFold() { mirrorsFolded = !mirrorsFolded; }
        public void FoldMirrors() { mirrorsFolded = true; }
        public void UnfoldMirrors() { mirrorsFolded = false; }
        public void AdjustHorizontal(float delta) { horizontalAim = Mathf.Clamp(horizontalAim + delta, -25f, 25f); }
        public void AdjustVertical(float delta) { verticalAim = Mathf.Clamp(verticalAim + delta, -15f, 15f); }
        public void ResetMirrorAim() { horizontalAim = 0f; verticalAim = 0f; }
        public void SetMirrorAim(float horizontal, float vertical)
        {
            horizontalAim = Mathf.Clamp(horizontal, -25f, 25f);
            verticalAim = Mathf.Clamp(vertical, -15f, 15f);
        }

        private void BuildMirrors()
        {
            housingMaterial = MakeMaterial(new Color(0.035f, 0.045f, 0.055f));
            glassMaterial = MakeMaterial(new Color(0.22f, 0.34f, 0.42f));
            leftHousing = BuildMirror("Left Side Mirror", -1f);
            rightHousing = BuildMirror("Right Side Mirror", 1f);
        }

        private Transform BuildMirror(string label, float side)
        {
            GameObject root = new GameObject(label);
            root.transform.SetParent(transform, false);
            root.transform.localPosition = new Vector3(side * 0.96f, 0.66f, 0.72f);
            GameObject arm = GameObject.CreatePrimitive(PrimitiveType.Cube);
            arm.name = label + " Support";
            arm.transform.SetParent(root.transform, false);
            arm.transform.localPosition = new Vector3(side * 0.12f, -0.06f, 0f);
            arm.transform.localScale = new Vector3(0.25f, 0.07f, 0.12f);
            SetMaterialAndRemoveCollider(arm, housingMaterial);
            GameObject shell = GameObject.CreatePrimitive(PrimitiveType.Cube);
            shell.name = label + " Housing";
            shell.transform.SetParent(root.transform, false);
            shell.transform.localPosition = new Vector3(side * 0.28f, 0.01f, 0f);
            shell.transform.localScale = new Vector3(0.34f, 0.22f, 0.42f);
            SetMaterialAndRemoveCollider(shell, housingMaterial);
            GameObject glass = GameObject.CreatePrimitive(PrimitiveType.Cube);
            glass.name = label + " Reflective Glass";
            glass.transform.SetParent(root.transform, false);
            glass.transform.localPosition = new Vector3(side * 0.28f, 0.01f, 0.215f);
            glass.transform.localScale = new Vector3(0.29f, 0.16f, 0.018f);
            SetMaterialAndRemoveCollider(glass, glassMaterial);
            if (side < 0f) leftGlass = glass.transform; else rightGlass = glass.transform;
            return root.transform;
        }

        private static void SetMaterialAndRemoveCollider(GameObject target, Material material)
        {
            Renderer renderer = target.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
            Collider collider = target.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
        }

        private void OnGUI()
        {
            if (GetComponent<PlayerVehicleExitController>() == null) return;
            float x = Screen.width - 158f;
            float y = 18f;
            if (GUI.Button(new Rect(x, y, 140f, 42f), mirrorsFolded ? "MIRRORS: FOLDED" : "FOLD MIRRORS"))
                ToggleFold();
            if (GUI.Button(new Rect(x, y + 48f, 66f, 40f), "AIM -"))
                AdjustHorizontal(-2f);
            if (GUI.Button(new Rect(x + 72f, y + 48f, 68f, 40f), "AIM +"))
                AdjustHorizontal(2f);
            if (GUI.Button(new Rect(x, y + 94f, 66f, 40f), "UP"))
                AdjustVertical(2f);
            if (GUI.Button(new Rect(x + 72f, y + 94f, 68f, 40f), "DOWN"))
                AdjustVertical(-2f);
        }

        private static Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            return material;
        }
    }
}