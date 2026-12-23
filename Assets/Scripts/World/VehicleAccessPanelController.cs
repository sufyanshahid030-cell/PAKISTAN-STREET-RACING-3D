using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Lightweight hinged access panels for the procedural vehicle prototype.</summary>
    public sealed class VehicleAccessPanelController : MonoBehaviour
    {
        [SerializeField] private float animationSpeed = 5.5f;
        [SerializeField] private float doorOpenAngle = 62f;
        [SerializeField] private float bonnetOpenAngle = 48f;
        [SerializeField] private float bootOpenAngle = 42f;
        private readonly List<Panel> panels = new List<Panel>();
        private readonly List<WindowPanel> windows = new List<WindowPanel>();
        private sealed class Panel { public Transform pivot; public Quaternion open; public bool isOpen; }
        private sealed class WindowPanel { public Transform glass; public Vector3 raised; public bool isOpen; }
        public bool AnyDoorOpen => panels.Count >= 4 && (panels[0].isOpen || panels[1].isOpen || panels[2].isOpen || panels[3].isOpen);

        private void Awake() { if (panels.Count == 0) BuildPanels(); }
        private void Update()
        {
            float blend = 1f - Mathf.Exp(-animationSpeed * Time.deltaTime);
            for (int i = 0; i < panels.Count; i++)
                if (panels[i].pivot != null)
                    panels[i].pivot.localRotation = Quaternion.Slerp(panels[i].pivot.localRotation,
                        panels[i].isOpen ? panels[i].open : Quaternion.identity, blend);
            for (int i = 0; i < windows.Count; i++)
                if (windows[i].glass != null)
                    windows[i].glass.localPosition = Vector3.Lerp(windows[i].glass.localPosition,
                        windows[i].raised + (windows[i].isOpen ? Vector3.down * 0.28f : Vector3.zero), blend);
        }
        public void OpenLeftDoor() => SetDoor(0, true);
        public void CloseLeftDoor() => SetDoor(0, false);
        public void OpenRightDoor() => SetDoor(1, true);
        public void CloseRightDoor() => SetDoor(1, false);
        public void OpenRearLeftDoor() => SetDoor(2, true);
        public void OpenRearRightDoor() => SetDoor(3, true);
        public void CloseAllDoors() { for (int i = 0; i < 4 && i < panels.Count; i++) panels[i].isOpen = false; }
        public void OpenBonnet() { if (panels.Count > 4) panels[4].isOpen = true; }
        public void CloseBonnet() { if (panels.Count > 4) panels[4].isOpen = false; }
        public void OpenBoot() { if (panels.Count > 5) panels[5].isOpen = true; }
        public void CloseBoot() { if (panels.Count > 5) panels[5].isOpen = false; }
        public void SetWindowsOpen(bool open) { for (int i = 0; i < windows.Count; i++) windows[i].isOpen = open; }
        private void SetDoor(int index, bool open) { if (index >= 0 && index < 4 && index < panels.Count) panels[index].isOpen = open; }

        private void BuildPanels()
        {
            Material paint = MakeMaterial(new Color(0.07f, 0.19f, 0.36f));
            Material glass = MakeMaterial(new Color(0.12f, 0.22f, 0.30f, 0.58f));
            BuildHingedPanel("Front Left Door", new Vector3(-0.88f, 0.43f, 0.43f), new Vector3(0f, 0f, 0.43f), new Vector3(0.08f, 0.62f, 0.88f), Vector3.up, -doorOpenAngle, paint);
            BuildHingedPanel("Front Right Door", new Vector3(0.88f, 0.43f, 0.43f), new Vector3(0f, 0f, 0.43f), new Vector3(0.08f, 0.62f, 0.88f), Vector3.up, doorOpenAngle, paint);
            BuildHingedPanel("Rear Left Door", new Vector3(-0.88f, 0.43f, -0.48f), new Vector3(0f, 0f, -0.43f), new Vector3(0.08f, 0.58f, 0.78f), Vector3.up, -doorOpenAngle, paint);
            BuildHingedPanel("Rear Right Door", new Vector3(0.88f, 0.43f, -0.48f), new Vector3(0f, 0f, -0.43f), new Vector3(0.08f, 0.58f, 0.78f), Vector3.up, doorOpenAngle, paint);
            BuildHingedPanel("Bonnet", new Vector3(0f, 0.51f, 1.52f), new Vector3(0f, 0f, 0.48f), new Vector3(1.55f, 0.09f, 0.92f), Vector3.right, -bonnetOpenAngle, paint);
            BuildHingedPanel("Boot Lid", new Vector3(0f, 0.49f, -1.58f), new Vector3(0f, 0f, -0.46f), new Vector3(1.48f, 0.09f, 0.78f), Vector3.right, bootOpenAngle, paint);
            BuildWindow("Front Left Window", new Vector3(-0.84f, 0.78f, 0.43f), new Vector3(0.035f, 0.34f, 0.70f), glass);
            BuildWindow("Front Right Window", new Vector3(0.84f, 0.78f, 0.43f), new Vector3(0.035f, 0.34f, 0.70f), glass);
            BuildWindow("Rear Left Window", new Vector3(-0.84f, 0.76f, -0.48f), new Vector3(0.035f, 0.30f, 0.62f), glass);
            BuildWindow("Rear Right Window", new Vector3(0.84f, 0.76f, -0.48f), new Vector3(0.035f, 0.30f, 0.62f), glass);
        }
        private void BuildHingedPanel(string label, Vector3 hingePosition, Vector3 offset, Vector3 size, Vector3 axis, float angle, Material material)
        {
            GameObject hinge = new GameObject(label + " Hinge");
            hinge.transform.SetParent(transform, false); hinge.transform.localPosition = hingePosition;
            GameObject mesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mesh.name = label; mesh.transform.SetParent(hinge.transform, false);
            mesh.transform.localPosition = offset; mesh.transform.localScale = size;
            Renderer renderer = mesh.GetComponent<Renderer>(); if (renderer != null) renderer.sharedMaterial = material;
            Collider collider = mesh.GetComponent<Collider>(); if (collider != null) Destroy(collider);
            panels.Add(new Panel { pivot = hinge.transform, open = Quaternion.AngleAxis(angle, axis) });
        }
        private void BuildWindow(string label, Vector3 position, Vector3 size, Material material)
        {
            GameObject pane = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pane.name = label; pane.transform.SetParent(transform, false);
            pane.transform.localPosition = position; pane.transform.localScale = size;
            Renderer renderer = pane.GetComponent<Renderer>(); if (renderer != null) renderer.sharedMaterial = material;
            Collider collider = pane.GetComponent<Collider>(); if (collider != null) Destroy(collider);
            windows.Add(new WindowPanel { glass = pane.transform, raised = position });
        }
        private static Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader); material.color = color; return material;
        }
    }
}