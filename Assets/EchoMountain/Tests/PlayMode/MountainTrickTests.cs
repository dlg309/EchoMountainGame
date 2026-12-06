#if UNITY_EDITOR
using System.Collections;
using EchoMountain.Riding;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace EchoMountain.Tests
{
    public sealed class MountainTrickTests
    {
        private Scene loaded;
        private static readonly int[] Spins = { 180, 360 };
        private static readonly string[] Flips = { "Frontflip", "Backflip", "Keyboard backflip", "Late flip", "Downhill frontflip" };
        private static readonly string[] SpeedFlips = { "25 Frontflip", "25 Backflip", "35 Frontflip", "35 Backflip" };

        [UnityTearDown]
        public IEnumerator UnloadCourse()
        {
            if (loaded.IsValid() && loaded.isLoaded)
                yield return SceneManager.UnloadSceneAsync(loaded);
            loaded = default;
        }

        [Test]
        public void GrabMustBeHeldContinuously()
        {
            var score = new TrickScore();
            for (int tap = 0; tap < 5; tap++)
            {
                score.SampleAir(0f, BoardGrab.Indy, 0.04f);
                score.SampleAir(0f, BoardGrab.None, 0.02f);
            }
            Assert.That(score.PendingPoints, Is.Zero);
            score.Land(0f, LandingOutcome.Clean);
            Assert.That(score.Points, Is.Zero);

            score.SampleAir(0f, BoardGrab.Melon, 0.08f);
            score.SampleAir(0f, BoardGrab.Melon, 0.08f);
            score.SampleAir(0f, BoardGrab.None, 0.01f);
            score.Land(0f, LandingOutcome.Clean);
            Assert.That(score.Points, Is.EqualTo(90));
            Assert.That(score.CompletedTricks, Does.Contain("Melon +90"));
            score.Reset();
            Assert.That(score.CompletedTricks, Is.Empty);
        }

        [UnityTest]
        public IEnumerator FinishWaitsForThePendingLanding()
        {
            const string path = "Assets/EchoMountain/Scenes/GlacierPassPolished.unity";
            float oldCapture = Time.captureDeltaTime;
            var oldBackground = InputSystem.settings.backgroundBehavior;
            var oldRouting = InputSystem.settings.editorInputBehaviorInPlayMode;
            Time.captureDeltaTime = 1f / 60f;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            try
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Additive));
                loaded = SceneManager.GetSceneByPath(path);
                yield return null;
                var board = GameObject.Find("Diagnostic board");
                var run = board.GetComponent<MountainRun>();
                var rider = board.GetComponent<LabRider>();
                var body = board.GetComponent<Rigidbody>();
                run.StartPractice();
                for (int frame = 0; frame < 65; frame++) yield return null;
                Assert.That(rider.IsGrounded, Is.True);

                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Space, Key.J));
                for (int frame = 0; frame < 21; frame++) yield return null;
                Assert.That(run.Tricks.IsAirborne, Is.True);
                Assert.That(run.Tricks.PendingPoints, Is.EqualTo(80));
                float x = MountainCourse.LaneX(MountainLine.Summit);
                body.position = MountainCourse.Point(x, MountainRun.PracticeFinish + 0.2f, 0.8f);
                body.rotation = MountainCourse.Heading(x, MountainRun.PracticeFinish);
                body.linearVelocity = Vector3.forward * 4f;
                yield return null;
                Assert.That(run.Phase, Is.EqualTo(MountainPhase.Riding), "Keep the run active for the pending landing.");
                Assert.That(run.Tricks.Points, Is.Zero);

                for (int frame = 0; frame < 100 && run.Phase == MountainPhase.Riding; frame++) yield return null;
                Assert.That(run.Phase, Is.EqualTo(MountainPhase.Results));
                Assert.That(run.Tricks.Points, Is.EqualTo(80), "Bank the final grab before showing results.");
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.backgroundBehavior = oldBackground;
                InputSystem.settings.editorInputBehaviorInPlayMode = oldRouting;
                Time.captureDeltaTime = oldCapture;
            }
        }

        [Test]
        public void ScoreUsesMeasuredRotationQualityAndVariety()
        {
            var score = new TrickScore();
            Rotate(score, 360, BoardGrab.Indy);
            Assert.That(score.PendingPoints, Is.EqualTo(440));
            Assert.That(score.Points, Is.Zero);
            score.Land(350f, LandingOutcome.Clean);
            Assert.That(score.Points, Is.EqualTo(440));

            score.Land(350f, LandingOutcome.Clean);
            Assert.That(score.Points, Is.EqualTo(440), "Do not score the same landing twice.");
            Rotate(score, 360, BoardGrab.Indy);
            score.Land(350f, LandingOutcome.Clean);
            Assert.That(score.LastAward, Is.EqualTo(264));

            Rotate(score, -180, BoardGrab.Melon);
            score.Land(170f, LandingOutcome.Clean);
            Assert.That(score.LastAward, Is.EqualTo(338));
            Assert.That(score.Chain, Is.EqualTo(2));
            score.Tick(8f);
            Assert.That(score.Chain, Is.Zero);

            Rotate(score, 180, BoardGrab.None);
            score.Land(170f, LandingOutcome.Recover);
            Assert.That(score.LastAward, Is.EqualTo(90));
            Rotate(score, 360, BoardGrab.Melon);
            score.Land(350f, LandingOutcome.Bail);
            Assert.That(score.LastAward, Is.Zero);
            Assert.That(score.Points, Is.EqualTo(1132));
            score.Reset();
            Assert.That(score.Points, Is.Zero);
            Assert.That(score.PendingPoints, Is.Zero);
        }

        private static void Rotate(TrickScore score, int degrees, BoardGrab grab)
        {
            for (int step = 0; step <= 4; step++)
                score.SampleAir(Mathf.Repeat(350f + degrees * step / 4f, 360f), grab, 0.05f);
        }

        [UnityTest]
        public IEnumerator PopFlipAndLand([ValueSource(nameof(Flips))] string trick)
        {
            const string path = "Assets/EchoMountain/Scenes/GlacierPass.unity";
            float oldCapture = Time.captureDeltaTime;
            var oldBackground = InputSystem.settings.backgroundBehavior;
            var oldRouting = InputSystem.settings.editorInputBehaviorInPlayMode;
            Time.captureDeltaTime = 1f / 60f;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var pad = InputSystem.AddDevice<Gamepad>();
            var flat = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Quaternion slope = trick == "Downhill frontflip" ? Quaternion.Euler(8f, 0f, 0f) : Quaternion.identity;
            Vector3 start = new(9f, 160f, 180f);
            flat.transform.SetPositionAndRotation(start + slope * (5f * Vector3.forward), slope);
            flat.transform.localScale = new Vector3(20f, 1f, 40f);
            try
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Additive));
                loaded = SceneManager.GetSceneByPath(path);
                yield return null;
                var board = GameObject.Find("Diagnostic board");
                var rider = board.GetComponent<LabRider>();
                var run = board.GetComponent<MountainRun>();
                var body = board.GetComponent<Rigidbody>();
                run.StartPractice();
                rider.SetSpawn(start + slope * (0.63f * Vector3.up), slope);
                for (int frame = 0; frame < 42; frame++) yield return null;
                Assert.That(rider.IsGrounded, Is.True);
                body.linearVelocity = slope * (Vector3.forward * 4f);

                bool late = trick == "Late flip";
                bool back = trick == "Backflip" || trick == "Keyboard backflip";
                if (trick == "Backflip")
                    InputSystem.QueueStateEvent(pad, new GamepadState { rightStick = Vector2.down }.WithButton(GamepadButton.South));
                else
                    InputSystem.QueueStateEvent(keyboard, late ? new KeyboardState(Key.Space) : new KeyboardState(Key.Space, back ? Key.S : Key.W));

                float rotation = 0f;
                for (int frame = 0; frame < 110 && rider.LandingCount == 0; frame++)
                {
                    // Keep the late attempt late relative to the taller gameplay pop.
                    if (late && frame == 65) InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W));
                    yield return null;
                    if (rider.LandingCount != 0) break;
                    Assert.That(run.Tricks.Points, Is.Zero);
                    float measured = run.Tricks.FlipRotation;
                    if (!late && Mathf.Abs(measured) > 280f)
                    {
                        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                        InputSystem.QueueStateEvent(pad, new GamepadState());
                    }
                    if (Mathf.Abs(measured) > Mathf.Abs(rotation)) rotation = measured;
                }
                Debug.Log($"PlayMode {trick}: measured pitch={rotation:F1}°, landing={rider.LastLanding}, score={run.Tricks.Points}");
                Assert.That(rider.LandingCount, Is.EqualTo(1));
                if (late)
                {
                    Assert.That(rotation, Is.InRange(60f, 320f));
                    Assert.That(rider.LastLanding, Is.EqualTo(LandingOutcome.Bail));
                    Assert.That(run.Tricks.Points, Is.Zero);
                }
                else
                {
                    Assert.That(rotation * (back ? -1f : 1f), Is.InRange(335f, 375f));
                    Assert.That(rider.LastLanding, Is.EqualTo(LandingOutcome.Clean));
                    Assert.That(run.Tricks.Points, Is.EqualTo(300));
                    Assert.That(run.Tricks.Feedback, Does.Contain(back ? "Backflip" : "Frontflip"));

                    Vector3 originalHeading = body.rotation * Vector3.forward;
                    if (back)
                        InputSystem.QueueStateEvent(pad, new GamepadState { leftStick = Vector2.right });
                    else
                        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
                    for (int frame = 0; frame < 24; frame++) yield return null;
                    Assert.That(rider.IsGrounded, Is.True, "Steering after a clean flip should keep snow contact.");
                    Assert.That(Vector3.SignedAngle(originalHeading, body.rotation * Vector3.forward, Vector3.up),
                        Is.GreaterThan(4f), "Right steer must reach the board after touchdown.");
                    Assert.That(rider.LandingCount, Is.EqualTo(1));
                    Assert.That(run.Tricks.Points, Is.EqualTo(300));
                }
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
                InputSystem.RemoveDevice(pad);
                InputSystem.settings.backgroundBehavior = oldBackground;
                InputSystem.settings.editorInputBehaviorInPlayMode = oldRouting;
                Time.captureDeltaTime = oldCapture;
                Object.Destroy(flat);
            }
        }

        [UnityTest]
        public IEnumerator FlatSnowPopCompletesFlipAtDisplayedSpeed([ValueSource(nameof(SpeedFlips))] string attempt)
        {
            float displayedKmh = attempt.StartsWith("25") ? 25f : 35f;
            bool back = attempt.EndsWith("Backflip");
            float capture = Time.captureDeltaTime;
            var background = InputSystem.settings.backgroundBehavior;
            var routing = InputSystem.settings.editorInputBehaviorInPlayMode;
            Time.captureDeltaTime = Time.fixedDeltaTime;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var flat = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Vector3 start = new(0f, 300.63f, 185f);
            flat.transform.position = new Vector3(0f, 300f, 210f);
            flat.transform.localScale = new Vector3(50f, 1f, 150f);
            try
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode(FreeRoamMap.ScenePath,
                    new LoadSceneParameters(LoadSceneMode.Additive));
                loaded = SceneManager.GetSceneByPath(FreeRoamMap.ScenePath);
                yield return null;
                var board = GameObject.Find("Diagnostic board");
                var rider = board.GetComponent<LabRider>();
                var run = board.GetComponent<MountainRun>();
                var body = board.GetComponent<Rigidbody>();
                rider.SetSpawn(start, Quaternion.identity);
                for (int frame = 0; frame < 40; frame++) yield return null;
                Assert.That(rider.IsGrounded);
                Assert.That(rider.PopMultiplier, Is.EqualTo(1.6f));
                // Use the player's displayed units, including the existing HUD conversion.
                body.linearVelocity = Vector3.forward * (displayedKmh / LabHud.DisplaySpeed(3.6f));
                Assert.That(LabHud.DisplaySpeed(rider.SpeedKmh), Is.EqualTo(displayedKmh).Within(0.01f));
                float takeoffHeight = body.position.y, peak = takeoffHeight, pitch = 0f, airtime = 0f;
                uint resets = rider.ResetCount;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Space, back ? Key.S : Key.W));
                for (int frame = 0; frame < 180 && rider.LandingCount == 0; frame++)
                {
                    yield return null;
                    peak = Mathf.Max(peak, body.position.y);
                    if (!rider.IsGrounded) airtime += Time.fixedDeltaTime;
                    if (Mathf.Abs(run.Tricks.FlipRotation) > Mathf.Abs(pitch)) pitch = run.Tricks.FlipRotation;
                    if (Mathf.Abs(pitch) > 300f) InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                }
                Debug.Log($"Flat pop {attempt}: rise={peak - takeoffHeight:F3} m, air={airtime:F3} s, pitch={pitch:F1}, landing={rider.LastLanding}, points={run.Tricks.Points}");
                Assert.That(peak - takeoffHeight, Is.GreaterThan(1.8f));
                Assert.That(airtime, Is.GreaterThan(1.1f));
                Assert.That(pitch * (back ? -1f : 1f), Is.InRange(335f, 385f));
                Assert.That(rider.LandingCount, Is.EqualTo(1));
                Assert.That(rider.LastLanding, Is.Not.EqualTo(LandingOutcome.Bail));
                Assert.That(run.Tricks.Points, Is.GreaterThanOrEqualTo(150));
                int banked = run.Tricks.Points;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
                for (int frame = 0; frame < 20; frame++) yield return null;
                Assert.That(rider.ResetCount, Is.EqualTo(resets));
                Assert.That(rider.LandingCount, Is.EqualTo(1));
                Assert.That(run.Tricks.Points, Is.EqualTo(banked));
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.backgroundBehavior = background;
                InputSystem.settings.editorInputBehaviorInPlayMode = routing;
                Time.captureDeltaTime = capture;
                Object.Destroy(flat);
            }
        }

        [Test]
        public void TallerPopImpactBudgetStillRequiresAnUprightAlignedLanding()
        {
            Assert.That(LabLandingRules.Evaluate(0.98f, 0.95f, 14f, 6.6f, 0.5f, 3), Is.EqualTo(LandingOutcome.Recover));
            Assert.That(LabLandingRules.Evaluate(0.98f, 0.95f, 14f, 6.6f, 0.5f, 3, 0.5f, 7.1f), Is.EqualTo(LandingOutcome.Clean));
            Assert.That(LabLandingRules.Evaluate(-0.5f, 0.95f, 14f, 6.6f, 0.5f, 3, 0.5f, 7.1f), Is.EqualTo(LandingOutcome.Bail));
        }

        [Test]
        public void RecoverableSpinAndGrabBanksReducedPointsOnce()
        {
            var score = new TrickScore();
            Rotate(score, 180, BoardGrab.Indy);
            score.Land(170f, LandingOutcome.Recover);
            Assert.That(score.LastAward, Is.EqualTo(130));
            Assert.That(score.Points, Is.EqualTo(130));
            score.Land(170f, LandingOutcome.Recover);
            Assert.That(score.Points, Is.EqualTo(130));
        }

        [UnityTest]
        public IEnumerator PracticeBanksAnActualSpinAndGrab([ValueSource(nameof(Spins))] int target)
        {
            const string path = "Assets/EchoMountain/Scenes/GlacierPass.unity";
            float oldCapture = Time.captureDeltaTime;
            var oldBackground = InputSystem.settings.backgroundBehavior;
            var oldRouting = InputSystem.settings.editorInputBehaviorInPlayMode;
            Time.captureDeltaTime = 1f / 60f;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            try
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Additive));
                loaded = SceneManager.GetSceneByPath(path);
                yield return null;
                var board = GameObject.Find("Diagnostic board");
                var run = board.GetComponent<MountainRun>();
                var rider = board.GetComponent<LabRider>();
                var body = board.GetComponent<Rigidbody>();

                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.P));
                for (int frame = 0; frame < 85; frame++) yield return null;
                Assert.That(run.IsPractice, Is.True);
                Assert.That(run.Line, Is.EqualTo(MountainLine.Summit));
                Assert.That(run.Phase, Is.EqualTo(MountainPhase.Riding));
                Assert.That(rider.IsGrounded, Is.True);

                var grab = target == 180 ? Key.J : Key.L;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Space, Key.E, grab));
                bool released = false;
                float lastRotation = 0f;
                int airborneFrames = 0;
                for (int frame = 0; frame < 100 && rider.LandingCount == 0; frame++)
                {
                    yield return null;
                    if (!run.Tricks.IsAirborne) continue;
                    airborneFrames++;
                    lastRotation = run.Tricks.Rotation;
                    if (!released && lastRotation >= target - 35f)
                    {
                        released = true;
                        InputSystem.QueueStateEvent(keyboard, new KeyboardState(grab));
                    }
                }

                Debug.Log($"Glacier trick {target}: rotation={lastRotation:F1}, airtime={airborneFrames}, landing={rider.LastLanding}, score={run.Tricks.Points}, feedback={run.Tricks.Feedback}");
                Assert.That(released, Is.True, "The physical board must reach the spin target.");
                Assert.That(rider.LastLanding, Is.EqualTo(LandingOutcome.Clean));
                Assert.That(run.Tricks.Points, Is.EqualTo(target + (target == 180 ? 80 : 90)));

                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                body.position = MountainCourse.Point(MountainCourse.LaneX(MountainLine.Summit), MountainRun.PracticeFinish + 0.2f, 0.15f);
                yield return new WaitForFixedUpdate();
                Assert.That(run.Phase, Is.EqualTo(MountainPhase.Results));
                Assert.That(run.Tricks.Points, Is.GreaterThan(0));
                run.StartRun();
                Assert.That(run.IsPractice, Is.True);
                Assert.That(run.Tricks.Points, Is.Zero);
                Assert.That(body.position.z, Is.EqualTo(MountainRun.PracticeStart).Within(0.01f));

                yield return null;
                run.ShowStart();
                yield return null;
                yield return null;
                var camera = GameObject.Find("Lab Camera").transform;
                Assert.That(run.IsPractice, Is.False);
                Assert.That(Vector3.Distance(camera.position, body.position), Is.LessThan(8f),
                    "The camera should snap to the distant menu spawn.");
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.backgroundBehavior = oldBackground;
                InputSystem.settings.editorInputBehaviorInPlayMode = oldRouting;
                Time.captureDeltaTime = oldCapture;
            }
        }
    }
}
#endif
