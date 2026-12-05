using UnityEngine;
using UnityEngine.InputSystem;

namespace EchoMountain.Riding
{
    [RequireComponent(typeof(MountainRun))]
    public sealed class SessionMarker : MonoBehaviour
    {
        public bool HasMarker { get; private set; }
        public Vector3 Position { get; private set; }
        public Quaternion Rotation { get; private set; }
        public string Notice { get; private set; } = "M / D-pad Up: set marker | T / D-pad Down: retry";
        private MountainRun run;
        private LabRider rider;
        private LabHud hud;
        private InputAction place, retry, clear;
        private LineRenderer ring;
        private Material material;

        private void Awake()
        {
            run = GetComponent<MountainRun>(); rider = GetComponent<LabRider>(); hud = GetComponent<LabHud>();
            place = new InputAction("Set session marker", InputActionType.Button, "<Keyboard>/m");
            place.AddBinding("<Gamepad>/dpad/up");
            retry = new InputAction("Retry session marker", InputActionType.Button, "<Keyboard>/t");
            retry.AddBinding("<Gamepad>/dpad/down");
            clear = new InputAction("Clear session marker", InputActionType.Button, "<Keyboard>/delete");
        }
        private void OnEnable() { place.Enable(); retry.Enable(); clear.Enable(); }
        private void OnDisable() { place.Disable(); retry.Disable(); clear.Disable(); }
        private void Update()
        {
            if (!CanUse) return;
            if (place.WasPressedThisFrame()) Place();
            if (retry.WasPressedThisFrame()) Retry();
            if (clear.WasPressedThisFrame()) Clear();
        }
        private bool CanUse => run.IsFreeRoam && run.Phase == MountainPhase.Riding && !run.BootMenuVisible && !hud.IsPaused;

        public bool Place()
        {
            if (!CanUse || rider.IsRecovering) return false;
            // A supported board pose is a valid restart; avoid introducing an airborne checkpoint or burying it under a rail.
            if (!rider.IsGrounded || rider.IsGrinding) { Notice = "Set marker on snow after landing."; return false; }
            Position = GetComponent<Rigidbody>().position; Rotation = GetComponent<Rigidbody>().rotation;
            HasMarker = true; Notice = "MARKER SET / T or D-pad Down to retry / Delete to clear";
            if (!ring)
            {
                ring = new GameObject("Session marker ring").AddComponent<LineRenderer>();
                material = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? GetComponent<MeshRenderer>().sharedMaterial.shader);
                material.color = MountainUiTheme.Accent; ring.sharedMaterial = material;
                ring.startWidth = ring.endWidth = 0.045f; ring.loop = true; ring.positionCount = 32;
                ring.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            ring.gameObject.SetActive(true);
            for (int i = 0; i < 32; i++)
            {
                float angle = i * Mathf.PI * 2f / 32f;
                ring.SetPosition(i, Position + Rotation * new Vector3(Mathf.Cos(angle), -0.09f, Mathf.Sin(angle)));
            }
            return true;
        }
        public bool Retry()
        {
            if (!CanUse || !HasMarker) return false;
            run.RetrySessionMarker(Position, Rotation);
            Notice = "BACK AT MARKER / M to replace / Delete to clear";
            return true;
        }
        public void Clear()
        {
            if (HasMarker)
            {
                var map = FindFirstObjectByType<FreeRoamMap>();
                if (map)
                {
                    var original = map.DropIn(run.SelectedDropIn);
                    rider.SetResetPoint(original.position, original.rotation);
                }
            }
            HasMarker = false;
            Notice = "M / D-pad Up: set marker | T / D-pad Down: retry";
            if (ring) ring.gameObject.SetActive(false);
        }
        private void OnDestroy()
        {
            place.Dispose(); retry.Dispose(); clear.Dispose();
            if (ring) Destroy(ring.gameObject);
            if (material) Destroy(material);
        }
    }
}
