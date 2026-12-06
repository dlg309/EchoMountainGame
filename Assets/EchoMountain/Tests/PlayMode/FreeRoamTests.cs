#if UNITY_EDITOR
using System.Collections;
using EchoMountain.Riding;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace EchoMountain.Tests
{
    public sealed class FreeRoamTests
    {
        private Scene basin;
        private static readonly int[] NarrowRails = { 1, 2 };
        private static readonly float[] CarveSpeeds = { 6f, 16f };
        private bool loadedStartup;

        [UnityTearDown]
        public IEnumerator UnloadBasin()
        {
            if (loadedStartup)
            {
                loadedStartup = false;
                Scene active = SceneManager.GetActiveScene();
                SceneManager.SetActiveScene(SceneManager.CreateScene("Free Roam test cleanup"));
                yield return SceneManager.UnloadSceneAsync(active);
            }
            if (basin.IsValid() && basin.isLoaded) yield return SceneManager.UnloadSceneAsync(basin);
        }

        [UnityTest]
        public IEnumerator PlayerStartsInBasinWithSharedRidePresentation()
        {
            var buildScenes = EditorBuildSettings.scenes;
            Assert.That(buildScenes, Has.Length.EqualTo(1));
            Assert.That(buildScenes[0].enabled);
            Assert.That(buildScenes[0].path, Is.EqualTo(FreeRoamMap.ScenePath));
            Assert.That(Application.CanStreamedLevelBeLoaded(FreeRoamMap.MainMenuPath), Is.False);
            loadedStartup = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(FreeRoamMap.MainMenuPath,
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var course = Object.FindFirstObjectByType<MountainRun>();
            Assert.That(course.Phase, Is.EqualTo(MountainPhase.Ready));
            var deck = course.GetComponent<MeshFilter>().sharedMesh;
            var finish = course.GetComponent<MeshRenderer>().sharedMaterial;
            var jacket = SharedRiderJacket(course);
            Assert.That(deck.name, Is.EqualTo("Twin-tip"));

            course.SelectLine(MountainLine.Pine);
            course.StartRun();
            yield return null;
            AssertRidePresentation(course, deck, finish, jacket);
            course.ShowStart();
            course.SelectLine(MountainLine.Summit);
            course.StartRun();
            yield return null;
            AssertRidePresentation(course, deck, finish, jacket);
            course.ShowStart();
            course.StartPractice();
            yield return null;
            Assert.That(course.IsPractice);
            AssertRidePresentation(course, deck, finish, jacket);
            course.ShowStart();

            yield return SceneManager.LoadSceneAsync(FreeRoamMap.ScenePath);
            yield return null;
            basin = SceneManager.GetSceneByPath(FreeRoamMap.ScenePath);
            var roam = Object.FindFirstObjectByType<MountainRun>();
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(FreeRoamMap.ScenePath));
            Assert.That(roam.IsFreeRoam);
            Assert.That(roam.Phase, Is.EqualTo(MountainPhase.Riding));
            Assert.That(roam.Replay, Is.Not.Null);
            Assert.That(roam.GetComponent<AccountPanel>(), Is.Null);
            Assert.That(roam.Elapsed, Is.Zero);
            AssertRidePresentation(roam, deck, finish, jacket);

            roam.ShowStart();
            yield return null;
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(FreeRoamMap.ScenePath));
            Assert.That(roam.Phase, Is.EqualTo(MountainPhase.Riding));
        }

        private static Color SharedRiderJacket(MountainRun run) =>
            run.transform.parent.Find("Segmented rider/Jacket").GetComponent<Renderer>().sharedMaterial.color;

        [UnityTest]
        public IEnumerator RailSplinesMeetThePhysicalFeatureEndpoints()
        {
            yield return LoadBasin();
            var map = FindInBasin<FreeRoamMap>();
            foreach (var rail in map.Rails)
            {
                Assert.That(rail.path, Is.Not.Null);
                Vector3 start = rail.path.EvaluatePosition(0f);
                Vector3 end = rail.path.EvaluatePosition(1f);
                Assert.That(Vector3.Distance(start, rail.start), Is.LessThan(0.001f));
                Assert.That(Vector3.Distance(end, rail.end), Is.LessThan(0.001f));
                Assert.That(rail.surface.enabled, Is.True);
                Assert.That(rail.surface.isTrigger, Is.False);
            }
        }

        [UnityTest]
        public IEnumerator PausedKeyboardDropInResumesRidingAndResetsToTheSelectedStart()
        {
            yield return LoadBasin();
            var rider = FindInBasin<LabRider>();
            var map = FindInBasin<FreeRoamMap>();
            var body = rider.GetComponent<Rigidbody>();
            var background = InputSystem.settings.backgroundBehavior;
            var routing = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            try
            {
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Escape));
                yield return null;
                Assert.That(Time.timeScale, Is.Zero);

                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Digit2));
                yield return null;
                Assert.That(Time.timeScale, Is.GreaterThan(0f));
                Assert.That(Vector3.Distance(body.position, map.DropIn(1).position), Is.LessThan(0.1f));

                body.position += Vector3.up * 2f;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.R));
                yield return null;
                Assert.That(Vector3.Distance(body.position, map.DropIn(1).position), Is.LessThan(0.1f));
                Assert.That(rider.LandingCount, Is.Zero);
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.editorInputBehaviorInPlayMode = routing;
                InputSystem.settings.backgroundBehavior = background;
            }
        }

        private static void AssertRidePresentation(MountainRun run, Mesh deck, Material finish, Color jacket)
        {
            Assert.That(run.Phase, Is.EqualTo(MountainPhase.Riding));
            Assert.That(run.GetComponent<LabHud>().enabled);
            Assert.That(run.GetComponent<MeshFilter>().sharedMesh, Is.SameAs(deck));
            Assert.That(run.GetComponent<MeshRenderer>().sharedMaterial, Is.SameAs(finish));
            Assert.That(SharedRiderJacket(run), Is.EqualTo(jacket));
            var pose = new SerializedObject(run.GetComponent<LabRiderVisual>());
            Assert.That(pose.FindProperty("twinTipDeck").boolValue, "Use the mount offset for the lower deck surface.");
            var binding = run.transform.parent.Find("Segmented rider/Front binding");
            Assert.That(binding.localPosition.y - binding.localScale.y * 0.5f, Is.EqualTo(0.10f).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator DropInsAccelerateAndOutOfBoundsAndInvertedBoardsRecover()
        {
            yield return LoadBasin();
            var map = FindInBasin<FreeRoamMap>();
            var run = FindInBasin<MountainRun>();
            var rider = run.GetComponent<LabRider>();
            var body = rider.GetComponent<Rigidbody>();
            Assert.That(map.Terrain.terrainData.size.x, Is.EqualTo(600f));
            Assert.That(map.Terrain.terrainData.size.z, Is.EqualTo(980f));
            Assert.That(run.DropInCount, Is.EqualTo(3));

            for (int index = 0; index < run.DropInCount; index++)
            {
                run.MoveToDropIn(index);
                uint reset = rider.ResetCount;
                for (int tick = 0; tick < 300; tick++) yield return new WaitForFixedUpdate();
                Debug.Log($"Basin {run.DropInName(index)}: {body.position}, {rider.SpeedKmh:F1} km/h, resets {rider.ResetCount - reset}");
                Assert.That(rider.ResetCount, Is.EqualTo(reset), run.DropInName(index));
                Assert.That(rider.SpeedKmh, Is.GreaterThan(18f), run.DropInName(index));
                Assert.That(body.position.z - map.DropIn(index).position.z, Is.GreaterThan(15f), run.DropInName(index));
            }

            uint before = rider.ResetCount;
            body.position = new Vector3(302f, 210f, 450f);
            yield return new WaitForFixedUpdate();
            Assert.That(rider.ResetCount, Is.GreaterThan(before));
            Assert.That(Vector3.Distance(body.position, map.DropIn(2).position), Is.LessThan(0.3f));

            before = rider.ResetCount;
            Vector3 inverted = map.DropIn(2).position;
            body.position = inverted;
            body.rotation = Quaternion.Euler(0f, 0f, 180f);
            yield return new WaitForFixedUpdate();
            Assert.That(rider.ResetCount, Is.GreaterThan(before));
            Assert.That(Vector3.Dot(body.rotation * Vector3.up, Vector3.up), Is.GreaterThan(0.8f));
            Assert.That(run.Phase, Is.EqualTo(MountainPhase.Riding));
            Assert.That(run.Elapsed, Is.Zero);
        }

        [UnityTest]
        public IEnumerator RailRequiresAlignmentAndBanksAfterRideOffAndLanding()
        {
            yield return LoadBasin();
            var map = FindInBasin<FreeRoamMap>();
            var run = FindInBasin<MountainRun>();
            var rider = run.GetComponent<LabRider>();
            var body = rider.GetComponent<Rigidbody>();
            var rail = map.Rails[0];
            Assert.That(rail.surface, Is.Not.Null);
            Assert.That(rail.surface.isTrigger, Is.False);
            Vector3 axis = (rail.end - rail.start).normalized;

            Vector3 aboveRail = Vector3.Lerp(rail.start, rail.end, 0.30f) + Vector3.up * 0.85f;
            Vector3 across = Vector3.Cross(Vector3.up, axis).normalized;
            body.position = aboveRail;
            body.rotation = Quaternion.LookRotation(across);
            body.linearVelocity = across * 6f + Vector3.down;
            for (int i = 0; i < 30; i++)
            {
                yield return new WaitForFixedUpdate();
                Assert.That(rider.IsGrinding, Is.False, "A transverse approach must not snap onto the rail.");
            }

            run.MoveToDropIn(2);
            // The taller pop needs an earlier approach to descend onto this short box.
            float takeoffZ = rail.start.z - 15f;
            for (int i = 0; i < 530 && body.position.z < takeoffZ; i++) yield return new WaitForFixedUpdate();
            Assert.That(body.position.z, Is.GreaterThanOrEqualTo(takeoffZ));
            Assert.That(rider.IsGrounded);
            rider.RequestJump();
            for (int i = 0; i < 140 && !rider.IsGrinding; i++) yield return new WaitForFixedUpdate();
            Assert.That(rider.IsGrinding, $"Popped from the Switchyard approach, board at {body.position}");
            Assert.That(run.Tricks.Points, Is.Zero);
            Assert.That(body.useGravity, Is.True);
            Assert.That(body.isKinematic, Is.False);
            for (int i = 0; i < 140 && rider.IsGrinding; i++) yield return new WaitForFixedUpdate();
            Assert.That(rider.IsGrinding, Is.False);
            Assert.That(body.useGravity);
            Assert.That(body.isKinematic, Is.False);
            Assert.That(run.Tricks.Points, Is.Zero);

            for (int i = 0; i < 100 && rider.LandingCount == 0; i++) yield return new WaitForFixedUpdate();
            Assert.That(rider.LandingCount, Is.EqualTo(1));
            Assert.That(rider.LastLanding, Is.Not.EqualTo(LandingOutcome.Bail));
            Assert.That(run.Tricks.Points, Is.GreaterThan(0));
            Assert.That(run.Tricks.Feedback, Does.Contain("Grind"));
            int bank = run.Tricks.Points;
            run.RestartRun();
            Assert.That(run.Tricks.Points, Is.EqualTo(bank));
            Assert.That(run.Tricks.PendingPoints, Is.Zero);
            Assert.That(run.Elapsed, Is.Zero);
        }

        [UnityTest]
        public IEnumerator ControlledSlopeLinkedTurns([ValueSource(nameof(CarveSpeeds))] float speed)
        {
            yield return LoadBasin();
            var map = FindInBasin<FreeRoamMap>();
            var rider = FindInBasin<LabRider>();
            // Keep this historical r5 handling benchmark at its original speed preset.
            rider.SpeedMultiplier = 1f;
            var body = rider.GetComponent<Rigidbody>();
            var visual = rider.GetComponent<LabRiderVisual>();
            var camera = FindInBasin<LabCamera>();
            float oldCapture = Time.captureDeltaTime;
            var oldBackground = InputSystem.settings.backgroundBehavior;
            var oldRouting = InputSystem.settings.editorInputBehaviorInPlayMode;
            Time.captureDeltaTime = Time.fixedDeltaTime;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var pad = InputSystem.AddDevice<Gamepad>();
            try
            {
                // Keep the measured r5 fixture fixed when player-facing drop-ins move.
                Vector3 benchmark = new(0f, 0f, 31f);
                benchmark.y = map.Terrain.SampleHeight(benchmark) + 0.17f;
                Vector3 ahead = benchmark + Vector3.forward * 1.5f;
                Vector3 behind = benchmark - Vector3.forward * 1.5f;
                ahead.y = map.Terrain.SampleHeight(ahead);
                behind.y = map.Terrain.SampleHeight(behind);
                rider.SetSpawn(benchmark, Quaternion.LookRotation(ahead - behind));
                for (int frame = 0; frame < 32; frame++) yield return null;
                Assert.That(rider.IsGrounded);
                Vector3 aim = Vector3.ProjectOnPlane(body.rotation * Vector3.forward, rider.ContactNormal).normalized;
                body.linearVelocity = aim * speed;
                float startHeight = body.position.y;
                int boardReversal = -1, leanReversal = -1, support = 0;
                float cameraLag = 0f, firstTurn = 0f, peakCameraStep = 0f;
                uint resets = rider.ResetCount;
                var output = camera.GetComponent<Camera>();
                for (int leg = 0; leg < 4; leg++)
                {
                    float steer = leg % 2 == 0 ? 1f : -1f;
                    InputSystem.QueueStateEvent(pad, new GamepadState { leftStick = Vector2.right * steer });
                    for (int frame = 0; frame < 36; frame++)
                    {
                        Vector3 previousView = Vector3.ProjectOnPlane(camera.transform.forward, Vector3.up);
                        yield return null;
                        if (leg > 0 && frame < 8)
                            peakCameraStep = Mathf.Max(peakCameraStep, Vector3.Angle(previousView,
                                Vector3.ProjectOnPlane(camera.transform.forward, Vector3.up)));
                        if (rider.IsGrounded) support++;
                        Vector3 boardView = output.WorldToViewportPoint(body.position);
                        Assert.That(boardView.z, Is.GreaterThan(0f));
                        Assert.That(boardView.y, Is.InRange(0.02f, 0.95f), "Keep the board visible during linked turns.");
                        if (leg != 1) continue;
                        if (boardReversal < 0 && body.angularVelocity.y < -0.05f) boardReversal = frame + 1;
                        if (leanReversal < 0 && visual.CapturePose().lean < -0.012f) leanReversal = frame + 1;
                    }
                    if (leg == 0)
                    {
                        Vector3 travel = Vector3.ProjectOnPlane(body.linearVelocity, Vector3.up);
                        firstTurn = Vector3.SignedAngle(Vector3.ProjectOnPlane(aim, Vector3.up), travel, Vector3.up);
                        cameraLag = Mathf.Abs(Vector3.SignedAngle(
                            Vector3.ProjectOnPlane(camera.transform.forward, Vector3.up), travel, Vector3.up));
                    }
                }
                float finishSpeed = body.linearVelocity.magnitude;
                float remainingEnergy = (finishSpeed * finishSpeed +
                    2f * -Physics.gravity.y * (body.position.y - startHeight)) / (speed * speed);
                Debug.Log($"High Traverse {speed:F0}m/s: turn={firstTurn:F1}deg, reversal={boardReversal} frames, lean={leanReversal} frames, cameraLag={cameraLag:F1}deg, peakCameraStep={peakCameraStep:F2}deg, finish={finishSpeed:F3}m/s, energy={remainingEnergy:F3}, support={support}/144");
                Assert.That(rider.ResetCount, Is.EqualTo(resets));
                Assert.That(support, Is.GreaterThanOrEqualTo(137));
                Assert.That(boardReversal, Is.InRange(1, 15), "Change edges faster than the r4 18-frame baseline.");
                Assert.That(leanReversal, Is.InRange(1, 6));
                Assert.That(cameraLag, Is.LessThan(speed < 8f ? 12.3f : 6.9f),
                    "Keep the camera closer to the travel heading than the r4 baseline.");
                Assert.That(peakCameraStep, Is.LessThan(speed < 8f ? 1.0f : 0.6f),
                    "Reduce the largest camera yaw step at an edge change compared with r5.");
                Assert.That(remainingEnergy, Is.GreaterThan(speed < 8f ? 0.18f : 0.43f),
                    "Keep more speed after accounting for the downhill height change.");
                Assert.That(firstTurn, Is.GreaterThan(6f));
                Assert.That(boardReversal, Is.EqualTo(11), "Match r5 edge timing.");
                Assert.That(finishSpeed, Is.EqualTo(speed < 8f ? 8.501f : 16.943f).Within(0.10f));
            }
            finally
            {
                InputSystem.RemoveDevice(pad);
                InputSystem.settings.backgroundBehavior = oldBackground;
                InputSystem.settings.editorInputBehaviorInPlayMode = oldRouting;
                Time.captureDeltaTime = oldCapture;
            }
        }

        [UnityTest]
        public IEnumerator BrakingLoadsBothEdgesAndReleasesInTheAir()
        {
            yield return LoadBasin();
            var map = FindInBasin<FreeRoamMap>();
            var rider = FindInBasin<LabRider>();
            var body = rider.GetComponent<Rigidbody>();
            var visual = rider.GetComponent<LabRiderVisual>();
            var background = InputSystem.settings.backgroundBehavior;
            var routing = InputSystem.settings.editorInputBehaviorInPlayMode;
            float capture = Time.captureDeltaTime;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            Time.captureDeltaTime = Time.fixedDeltaTime;
            var pad = InputSystem.AddDevice<Gamepad>();
            try
            {
                var dropIn = map.DropIn(0);
                foreach (float direction in new[] { 1f, -1f })
                {
                    Quaternion rotation = direction > 0f ? dropIn.rotation
                        : dropIn.rotation * Quaternion.Euler(0f, 180f, 0f);
                    rider.SetSpawn(dropIn.position, rotation);
                    for (int frame = 0; frame < 25; frame++) yield return null;
                    Assert.That(rider.IsGrounded);
                    InputSystem.QueueStateEvent(pad, new GamepadState { leftTrigger = 1f });
                    for (int frame = 0; frame < 18; frame++)
                    {
                        body.linearVelocity = body.rotation * new Vector3(direction * 2f, 0f, direction * 9f);
                        yield return null;
                    }
                    var braking = visual.CapturePose();
                    Debug.Log($"Brake pose {direction:+0;-0}: slip={rider.LateralSlip:F2} shift={braking.brakeShift:F2} hips={braking.hipHeight:F2}");
                    Assert.That(rider.IsGrounded);
                    Assert.That(braking.brakeShift * direction, Is.LessThan(-0.7f));
                    Assert.That(braking.hipHeight, Is.LessThan(0.84f));

                    rider.RequestJump();
                    for (int frame = 0; frame < 16; frame++) yield return null;
                    Assert.That(rider.IsGrounded, Is.False);
                    Assert.That(Mathf.Abs(visual.CapturePose().brakeShift), Is.LessThan(0.15f));
                    InputSystem.QueueStateEvent(pad, new GamepadState());
                }
            }
            finally
            {
                InputSystem.RemoveDevice(pad);
                InputSystem.settings.backgroundBehavior = background;
                InputSystem.settings.editorInputBehaviorInPlayMode = routing;
                Time.captureDeltaTime = capture;
            }
        }

        [UnityTest]
        public IEnumerator HighTraversePopClearsSnowAndReturnsToRiding([Values(false, true)] bool frontflip)
        {
            var routing = InputSystem.settings.editorInputBehaviorInPlayMode;
            var background = InputSystem.settings.backgroundBehavior;
            float oldCapture = Time.captureDeltaTime;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            Time.captureDeltaTime = Time.fixedDeltaTime;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            try
            {
                yield return LoadBasin();
                var map = FindInBasin<FreeRoamMap>();
                var run = FindInBasin<MountainRun>();
                var rider = run.GetComponent<LabRider>();
                var body = rider.GetComponent<Rigidbody>();
                Vector3 start = new(0f, 0f, 113f);
                start.y = map.Terrain.SampleHeight(start) + 0.14f;
                Vector3 ahead = start + Vector3.forward;
                ahead.y = map.Terrain.SampleHeight(ahead) + 0.14f;
                body.position = start;
                body.rotation = Quaternion.LookRotation(ahead - start);
                body.linearVelocity = body.rotation * Vector3.forward * 13f;
                uint resets = rider.ResetCount;
                for (int i = 0; i < 120 && body.position.z < 130f; i++) yield return new WaitForFixedUpdate();
                Assert.That(body.position.z, Is.GreaterThanOrEqualTo(130f));
                Assert.That(rider.IsGrounded);
                if (frontflip)
                {
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W));
                    yield return null;
                    Assert.That(keyboard.wKey.isPressed, Is.True);
                }
                rider.RequestJump();
                float maximumClearance = 0f, maxPitch = 0f;
                for (int i = 0; i < 180 && rider.LandingCount == 0; i++)
                {
                    yield return null;
                    maxPitch = Mathf.Max(maxPitch, Mathf.Abs(run.Tricks.FlipRotation));
                    if (frontflip && maxPitch > 280f) InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                    maximumClearance = Mathf.Max(maximumClearance, body.position.y - map.Terrain.SampleHeight(body.position));
                }
                Debug.Log($"Basin jump: flip={frontflip}, max pitch={maxPitch:F0}, clearance {maximumClearance:F2} m, landing {rider.LastLanding}, position {body.position}");
                Assert.That(maximumClearance, Is.GreaterThan(0.85f));
                Assert.That(rider.LandingCount, Is.EqualTo(1));
                Assert.That(rider.LastLanding, Is.Not.EqualTo(LandingOutcome.Bail));
                Assert.That(rider.ResetCount, Is.EqualTo(resets));
                Assert.That(run.Phase, Is.EqualTo(MountainPhase.Riding));
                if (frontflip)
                {
                    Assert.That(run.Tricks.Feedback, Does.Contain("Frontflip"));
                    int points = run.Tricks.Points;
                    Assert.That(points, Is.GreaterThan(0));
                    float heading = body.rotation.eulerAngles.y;
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
                    for (int i = 0; i < 25; i++) yield return null;
                    Assert.That(Mathf.DeltaAngle(heading, body.rotation.eulerAngles.y), Is.GreaterThan(3f));
                    Assert.That(rider.ResetCount, Is.EqualTo(resets));
                    Assert.That(rider.LandingCount, Is.EqualTo(1));
                    Assert.That(run.Tricks.Points, Is.EqualTo(points));
                }
            }
            finally
            {
                Time.captureDeltaTime = oldCapture;
                InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.editorInputBehaviorInPlayMode = routing;
                InputSystem.settings.backgroundBehavior = background;
            }
        }

        [UnityTest]
        public IEnumerator NarrowRailSupportsBoardAndPopsOntoSnow([ValueSource(nameof(NarrowRails))] int index)
        {
            yield return LoadBasin();
            var map = FindInBasin<FreeRoamMap>();
            var run = FindInBasin<MountainRun>();
            var rider = run.GetComponent<LabRider>();
            var body = rider.GetComponent<Rigidbody>();
            var rail = map.Rails[index];
            Vector3 top = Vector3.Lerp(rail.start, rail.end, 0.53f);
            Vector3 normal = rail.surface.transform.up;
            Vector3 direction = rail.surface.transform.forward;
            Assert.That(rail.surface.Raycast(new Ray(top + normal, -normal), out var hit, 2f));
            Assert.That(Vector3.Distance(hit.point, top), Is.LessThan(0.01f));
            Assert.That(rail.surface.transform.lossyScale.x, Is.LessThan(0.30f));

            body.position = top + normal * 0.63f;
            body.rotation = Quaternion.LookRotation(direction, normal);
            body.linearVelocity = direction * 9f - normal * 1.5f;
            for (int step = 0; step < 60 && !rider.IsGrinding; step++) yield return new WaitForFixedUpdate();
            Assert.That(rider.IsGrinding);
            Vector3 entry = body.position;
            for (int step = 0; step < 16; step++)
            {
                yield return new WaitForFixedUpdate();
                Assert.That(rider.IsGrinding);
            }
            Assert.That(Vector3.Dot(body.position - entry, direction), Is.GreaterThan(1.8f));
            Assert.That(run.Tricks.Points, Is.Zero);
            rider.RequestJump();
            yield return new WaitForFixedUpdate();
            Assert.That(rider.IsGrinding, Is.False);
            Assert.That(Vector3.Dot(body.linearVelocity, normal), Is.GreaterThan(2f));
            for (int step = 0; step < 155 && rider.LandingCount == 0; step++) yield return new WaitForFixedUpdate();
            Assert.That(rider.LandingCount, Is.EqualTo(1));
            Assert.That(run.Tricks.Feedback, Does.Contain("Grind"));
            Assert.That(run.Tricks.Points, Is.GreaterThan(0));
        }

        [UnityTest]
        public IEnumerator VisibleDeckMeetsFlatAndSlopingSnow()
        {
            yield return LoadBasin();
            var map = FindInBasin<FreeRoamMap>();
            var rider = FindInBasin<LabRider>();
            var deck = rider.GetComponent<MeshFilter>().sharedMesh;
            float underside = deck.bounds.min.y;
            var flat = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Vector3 location = map.DropIn(0).position;
            flat.transform.position = location + Vector3.up * 5f;
            flat.transform.localScale = new Vector3(12f, 1f, 12f);
            try
            {
                rider.SetSpawn(flat.transform.position + Vector3.up * 0.66f, Quaternion.identity);
                for (int step = 0; step < 45; step++) yield return new WaitForFixedUpdate();
                Assert.That(rider.IsGrounded);
                Vector3 deckCenter = rider.transform.TransformPoint(0f, underside, 0f);
                float flatGap = deckCenter.y - (flat.transform.position.y + 0.5f);
                Assert.That(flatGap, Is.InRange(-0.015f, 0.025f));

                rider.SetSpawn(location, map.DropIn(0).rotation);
                for (int step = 0; step < 100; step++) yield return new WaitForFixedUpdate();
                Assert.That(rider.IsGrounded);
                deckCenter = rider.transform.TransformPoint(0f, underside, 0f);
                float slopeGap = deckCenter.y - map.Terrain.SampleHeight(deckCenter);
                Debug.Log($"Basin deck gap: flat={flatGap:F3} m, slope={slopeGap:F3} m");
                Assert.That(slopeGap, Is.InRange(-0.02f, 0.05f));
            }
            finally
            {
                Object.Destroy(flat);
            }
        }

        private IEnumerator LoadBasin()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(FreeRoamMap.ScenePath,
                new LoadSceneParameters(LoadSceneMode.Additive));
            basin = SceneManager.GetSceneByPath(FreeRoamMap.ScenePath);
            yield return null;
        }

        [UnityTest]
        public IEnumerator InvertedBasinImpactSupportsRiderAndBailsOnceWithoutFlipInput()
        {
            yield return LoadBasin();
            var rider = FindInBasin<LabRider>();
            var body = rider.GetComponent<Rigidbody>();
            var map = FindInBasin<FreeRoamMap>();
            for (int i = 0; i < 65; i++) yield return new WaitForFixedUpdate();
            Assert.That(rider.IsGrounded, Is.True);
            uint resets = rider.ResetCount;
            int landings = rider.LandingCount;
            body.position += 3f * Vector3.up;
            body.rotation *= Quaternion.AngleAxis(180f, Vector3.forward);
            body.linearVelocity = Vector3.down * 2f;
            body.angularVelocity = Vector3.zero;
            for (int i = 0; i < 80 && !rider.IsRecovering; i++) yield return new WaitForFixedUpdate();
            Assert.That(rider.LastLanding, Is.EqualTo(LandingOutcome.Bail));
            var skins = rider.transform.parent.Find("Segmented rider/Selected character").GetComponentsInChildren<SkinnedMeshRenderer>();
            Assert.That(skins, Is.Not.Empty);
            var baked = new Mesh();
            float clearance = float.PositiveInfinity;
            try
            {
                for (int i = 0; i < 20; i++)
                {
                    yield return null;
                    foreach (var skin in skins)
                    {
                        skin.BakeMesh(baked, true);
                        foreach (Vector3 vertex in baked.vertices)
                        {
                            Vector3 world = skin.transform.TransformPoint(vertex);
                            float snow = map.Terrain.SampleHeight(world) + map.Terrain.transform.position.y;
                            clearance = Mathf.Min(clearance, world.y - snow);
                        }
                    }
                }
            }
            finally { Object.Destroy(baked); }
            Debug.Log($"Basin inverted crash minimum visible clearance: {clearance:F3} m");
            Assert.That(clearance, Is.GreaterThanOrEqualTo(-0.025f));
            Assert.That(rider.LandingCount, Is.EqualTo(landings + 1));
            Assert.That(rider.ResetCount, Is.EqualTo(resets));
            for (int i = 0; i < 90 && rider.ResetCount == resets; i++) yield return new WaitForFixedUpdate();
            Assert.That(rider.ResetCount, Is.EqualTo(resets + 1));
        }

        private T FindInBasin<T>() where T : Component
        {
            foreach (var root in basin.GetRootGameObjects())
            {
                var component = root.GetComponentInChildren<T>();
                if (component) return component;
            }
            throw new AssertionException($"{typeof(T).Name} missing from Sunset Basin.");
        }

    }
}
#endif
