using UnityEngine;
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;

namespace EchoMountain.Riding
{
    public sealed class LabCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(1f)] private float followDistance = 2.6f;
        [SerializeField, Min(0.5f)] private float followHeight = 1.7f;
        private Transform followedTarget;
        private Rigidbody targetBody;
        private LabRider rider;
        private uint lastReset;
        private float travelHeading, heading, headingRate, lookHeading, lookRate, lookSpeed;
        private Vector3 lastTargetPosition;
        private bool forceSnap, replayTravel;
        private Vector3 recordedVelocity;
        private readonly RaycastHit[] obstructionHits = new RaycastHit[32];
        private readonly Collider[] overlaps = new Collider[32];
        private const float CameraRadius = 0.33f;
        private bool useCinemachine;
        private CinemachineCamera virtualCamera;
        private Transform travelTarget, aimTarget;
        private Camera outputCamera;
        public bool UsingCinemachine => useCinemachine;
        public bool Follows(Transform value) => target == value;

        public void UseCinemachine(bool enabled)
        {
            if (useCinemachine == enabled) return;
            useCinemachine = enabled;
            forceSnap = true;
        }

        private void CreateCinemachine()
        {
            travelTarget = new GameObject("Travel heading target").transform;
            aimTarget = new GameObject("Landing look-ahead target").transform;
            virtualCamera = new GameObject("Cinemachine riding camera").AddComponent<CinemachineCamera>();
            virtualCamera.Follow = travelTarget;
            virtualCamera.LookAt = aimTarget;
            var follow = virtualCamera.gameObject.AddComponent<CinemachineFollow>();
            follow.FollowOffset = new Vector3(0f, followHeight, -followDistance);
            follow.TrackerSettings = new TrackerSettings
            {
                BindingMode = BindingMode.LockToTargetWithWorldUp,
                PositionDamping = new Vector3(0.12f, 0.16f, 0.12f)
            };
            virtualCamera.gameObject.AddComponent<CinemachineHardLookAt>();
        }

        private void Awake()
        {
            outputCamera = GetComponent<Camera>();
        }

        private void OnDestroy()
        {
            if (virtualCamera) Destroy(virtualCamera.gameObject);
            if (travelTarget) Destroy(travelTarget.gameObject);
            if (aimTarget) Destroy(aimTarget.gameObject);
        }

        public void SnapNextFrame() => forceSnap = true;
        public void SetReplayTravel(Vector3 velocity) { replayTravel = true; recordedVelocity = velocity; }
        public void ClearReplayTravel() => replayTravel = false;

        public void SetTarget(Transform value) => target = value;

        private void LateUpdate()
        {
            if (!target) return;

            bool changed = target != followedTarget;
            bool snap = changed || forceSnap;
            forceSnap = false;
            if (changed)
            {
                followedTarget = target;
                targetBody = target.GetComponent<Rigidbody>();
                rider = target.GetComponent<LabRider>();
            }

            if (rider && lastReset != rider.ResetCount)
            {
                lastReset = rider.ResetCount;
                snap = true;
            }

            Vector3 trackingPosition = targetBody ? targetBody.position : target.position;
            // Course menu transitions can teleport the board without a rider reset.
            snap |= (trackingPosition - lastTargetPosition).sqrMagnitude > 32f * 32f;
            lastTargetPosition = trackingPosition;

            Vector3 travel = replayTravel ? Vector3.ProjectOnPlane(recordedVelocity, Vector3.up) : targetBody && !targetBody.isKinematic
                ? Vector3.ProjectOnPlane(targetBody.linearVelocity, Vector3.up)
                : Vector3.zero;
            float speed = travel.magnitude;
            float deltaTime = Time.unscaledDeltaTime;
            float damping = 1f - Mathf.Exp(-5f * deltaTime);
            float trackingDeltaTime = replayTravel ? deltaTime : Time.deltaTime;
            if (speed > 1f)
                travelHeading = Mathf.Atan2(travel.x, travel.z) * Mathf.Rad2Deg;
            else if (snap)
            {
                Vector3 forward = (targetBody ? targetBody.rotation : target.rotation) * Vector3.forward;
                travelHeading = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
            }

            if (snap)
            {
                heading = lookHeading = travelHeading;
                headingRate = lookRate = 0f;
                lookSpeed = speed;
            }
            else if (trackingDeltaTime > 0f)
            {
                // Keep aim and orbit continuous through edge releases. Aim follows travel a little sooner.
                heading = Mathf.SmoothDampAngle(heading, travelHeading, ref headingRate, 0.17f, 110f, trackingDeltaTime);
                lookHeading = Mathf.SmoothDampAngle(lookHeading, travelHeading, ref lookRate, 0.075f, 150f, trackingDeltaTime);
                lookSpeed = Mathf.Lerp(lookSpeed, speed, damping);
            }

            Vector3 direction = Quaternion.Euler(0f, heading, 0f) * Vector3.forward;
            Vector3 position = snap ? trackingPosition : target.position;
            Vector3 desired = position - direction * (followDistance + GameSettings.Distance - 2.6f) + Vector3.up * followHeight;
            Vector3 candidate = snap ? desired : Vector3.Lerp(transform.position, desired, damping);
            // Constrain after damping: new obstacles must pull the view in immediately.
            // Moving back out remains damped, avoiding a sudden zoom when a tree clears.
            transform.position = ResolveObstruction(position + Vector3.up * 0.9f, candidate);
            float lookAhead = Mathf.Lerp(3.5f, 8f, Mathf.InverseLerp(2f, 22f, lookSpeed));
            float lead = Mathf.Clamp(Mathf.DeltaAngle(heading, lookHeading) * 1.6f, -10f, 10f);
            Vector3 lookDirection = Quaternion.Euler(0f, lookHeading + lead, 0f) * Vector3.forward;
            // Keep the board in the lower part of the view as the aim moves down the run.
            float aimHeight = Mathf.Lerp(0.2f, -0.25f, Mathf.InverseLerp(2f, 22f, lookSpeed));
            Vector3 aim = position + lookDirection * lookAhead + Vector3.up * aimHeight;
            transform.LookAt(aim, Vector3.up);
            if (useCinemachine)
            {
                if (!virtualCamera) CreateCinemachine();
                travelTarget.SetPositionAndRotation(position, Quaternion.Euler(0f, heading, 0f));
                aimTarget.position = aim;
                if (snap) virtualCamera.PreviousStateIsValid = false;
                // The existing output camera owns obstruction and reset. Evaluate a single CM pipeline manually.
                virtualCamera.GetComponent<CinemachineFollow>().FollowOffset = new Vector3(0f, followHeight, -(followDistance + GameSettings.Distance - 2.6f));
                virtualCamera.InternalUpdateCameraState(Vector3.up, snap ? -1f : trackingDeltaTime);
                transform.position = ResolveObstruction(position + Vector3.up * 0.9f,
                    virtualCamera.State.GetFinalPosition());
                transform.LookAt(aimTarget.position, Vector3.up);
            }
            if (outputCamera)
            {
                float baseFov = GameSettings.Fov;
                float fov = useCinemachine ? Mathf.Lerp(baseFov, baseFov + 8f,
                    Mathf.InverseLerp(4f, 25f, lookSpeed)) : baseFov;
                outputCamera.fieldOfView = snap ? fov : Mathf.Lerp(outputCamera.fieldOfView, fov, damping);
            }
        }

        private bool IsRider(Collider value) => value.transform == target ||
            value.transform.IsChildOf(target) || (targetBody && value.attachedRigidbody == targetBody);

        private Vector3 ResolveObstruction(Vector3 pivot, Vector3 candidate)
        {
            // Sphere casts do not reliably report an initial overlap. If the pivot is
            // obstructed, keep the view at the rider rather than casting through it.
            int count = Physics.OverlapSphereNonAlloc(pivot, CameraRadius, overlaps,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            if (count == overlaps.Length) return pivot;
            for (int i = 0; i < count; i++)
                if (!IsRider(overlaps[i])) return pivot;

            Vector3 offset = candidate - pivot;
            float distance = offset.magnitude;
            if (distance < 0.001f) return pivot;
            Vector3 direction = offset / distance;
            count = Physics.SphereCastNonAlloc(pivot, CameraRadius, direction, obstructionHits,
                distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            // Results are unordered; a saturated buffer may omit the nearest wall.
            if (count == obstructionHits.Length) return pivot;
            for (int i = 0; i < count; i++)
                if (!IsRider(obstructionHits[i].collider))
                    distance = Mathf.Min(distance, Mathf.Max(0f, obstructionHits[i].distance - 0.06f));
            return pivot + direction * distance;
        }
    }
}
