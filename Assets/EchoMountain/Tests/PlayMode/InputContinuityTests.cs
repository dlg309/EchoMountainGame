using System.Collections;
using EchoMountain.Riding;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace EchoMountain.Tests
{
    public sealed class InputContinuityTests
    {
        private static float RideAxis(LabRider rider, string name) =>
            (float)typeof(LabRider).GetField(name, System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic).GetValue(rider);

        private sealed class RideFixture : System.IDisposable
        {
            private readonly InputSettings.BackgroundBehavior background = InputSystem.settings.backgroundBehavior;
            private readonly InputSettings.EditorInputBehaviorInPlayMode routing = InputSystem.settings.editorInputBehaviorInPlayMode;
            private readonly float capture = Time.captureDeltaTime;
            public readonly Keyboard Keyboard;
            public readonly GameObject Board, Ground;
            public readonly Rigidbody Body;
            public readonly LabRider Rider;
            public readonly TrickScore Tricks = new();

            public RideFixture()
            {
                Time.captureDeltaTime = Time.fixedDeltaTime;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                Keyboard = InputSystem.AddDevice<Keyboard>();
                Ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Ground.transform.position = Vector3.down * 0.5f;
                Ground.transform.localScale = new Vector3(100f, 1f, 100f);
                Board = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Board.transform.position = Vector3.up * 0.2f;
                Board.transform.localScale = new Vector3(0.55f, 0.2f, 1.25f);
                Body = Board.AddComponent<Rigidbody>();
                Rider = Board.AddComponent<LabRider>();
                typeof(LabRider).GetMethod("EnableTricks", System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic).Invoke(Rider, new object[] { Tricks });
            }

            public void Dispose()
            {
                Board.SetActive(false);
                InputSystem.RemoveDevice(Keyboard);
                InputSystem.settings.backgroundBehavior = background;
                InputSystem.settings.editorInputBehaviorInPlayMode = routing;
                Time.captureDeltaTime = capture;
                Object.Destroy(Board);
                Object.Destroy(Ground);
            }
        }

        [UnityTest]
        public IEnumerator HeldSChangesFromBrakeToBackflipAndBackOnLanding()
        {
            using var ride = new RideFixture();
            for (int frame = 0; frame < 40; frame++) yield return null;
            Assert.That(ride.Rider.IsGrounded, Is.True);
            InputSystem.QueueStateEvent(ride.Keyboard, new KeyboardState(Key.S));
            yield return null;
            yield return null;
            Assert.That(ride.Rider.BrakeInput, Is.EqualTo(1f));
            Assert.That(RideAxis(ride.Rider, "flipInput"), Is.Zero);

            InputSystem.QueueStateEvent(ride.Keyboard, new KeyboardState(Key.Space, Key.S));
            for (int frame = 0; frame < 12 && ride.Rider.IsGrounded; frame++) yield return null;
            Assert.That(ride.Rider.IsGrounded, Is.False);
            Assert.That(ride.Rider.BrakeInput, Is.Zero, "Brake must clear on the takeoff tick.");
            Assert.That(RideAxis(ride.Rider, "flipInput"), Is.EqualTo(-1f));
            InputSystem.QueueStateEvent(ride.Keyboard, new KeyboardState(Key.S));
            for (int frame = 0; frame < 12; frame++) yield return null;
            Assert.That(ride.Tricks.FlipRotation, Is.LessThan(-30f), "Held S must pitch the physical board backward.");

            // Keep S held and restore an upright touchdown to isolate input routing from flip completion.
            ride.Body.position = Vector3.up * 0.11f;
            ride.Body.rotation = Quaternion.identity;
            ride.Body.linearVelocity = Vector3.zero;
            ride.Body.angularVelocity = Vector3.zero;
            for (int frame = 0; frame < 12 && !ride.Rider.IsGrounded; frame++) yield return null;
            Assert.That(ride.Rider.IsGrounded, Is.True);
            Assert.That(ride.Rider.BrakeInput, Is.EqualTo(1f), "Held S must brake on the landing tick.");
            Assert.That(RideAxis(ride.Rider, "flipInput"), Is.Zero);
            Assert.That(RideAxis(ride.Rider, "spinInput"), Is.Zero);
            Assert.That(ride.Rider.ActiveGrab, Is.EqualTo(BoardGrab.None));
        }

        [UnityTest]
        public IEnumerator HeldFlipSpinAndIndependentGrabsContinueThroughLongAirtime()
        {
            using var ride = new RideFixture();
            for (int frame = 0; frame < 40; frame++) yield return null;
            Assert.That(ride.Rider.IsGrounded, Is.True);
            InputSystem.QueueStateEvent(ride.Keyboard, new KeyboardState(Key.W, Key.E, Key.J));
            yield return null;
            yield return null;
            Assert.That(RideAxis(ride.Rider, "flipInput"), Is.Zero);
            Assert.That(RideAxis(ride.Rider, "spinInput"), Is.Zero);
            Assert.That(ride.Rider.ActiveGrab, Is.EqualTo(BoardGrab.None));

            ride.Body.useGravity = false;
            ride.Body.position = Vector3.up * 50f;
            ride.Body.linearVelocity = Vector3.zero;
            for (int frame = 0; frame < 125; frame++) yield return null;
            Assert.That(ride.Rider.IsGrounded, Is.False);
            Assert.That(ride.Rider.BrakeInput, Is.Zero);
            Assert.That(ride.Tricks.FlipRotation, Is.GreaterThan(720f), "Held input must continue beyond a double flip.");
            Assert.That(ride.Body.angularVelocity.y, Is.GreaterThan(1f), "Yaw must remain active alongside pitch.");
            Assert.That(ride.Rider.ActiveGrab, Is.EqualTo(BoardGrab.Indy));

            InputSystem.QueueStateEvent(ride.Keyboard, new KeyboardState(Key.W, Key.Q, Key.L));
            for (int frame = 0; frame < 15; frame++) yield return null;
            Assert.That(RideAxis(ride.Rider, "spinInput"), Is.EqualTo(-1f));
            Assert.That(RideAxis(ride.Rider, "flipInput"), Is.EqualTo(1f));
            Assert.That(ride.Rider.ActiveGrab, Is.EqualTo(BoardGrab.Melon));

            InputSystem.QueueStateEvent(ride.Keyboard, new KeyboardState(Key.W, Key.S, Key.Q, Key.E, Key.J, Key.L));
            yield return null;
            yield return null;
            Assert.That(RideAxis(ride.Rider, "spinInput"), Is.Zero);
            Assert.That(RideAxis(ride.Rider, "flipInput"), Is.Zero);
            Assert.That(ride.Rider.BrakeInput, Is.Zero);
            Assert.That(ride.Rider.ActiveGrab, Is.EqualTo(BoardGrab.None));

            InputSystem.QueueStateEvent(ride.Keyboard, new KeyboardState(Key.X, Key.Z, Key.C));
            yield return null;
            yield return null;
            Assert.That(RideAxis(ride.Rider, "spinInput"), Is.Zero, "Bottom-row spin bindings must be retired.");
            Assert.That(RideAxis(ride.Rider, "flipInput"), Is.Zero);
            InputSystem.QueueStateEvent(ride.Keyboard, new KeyboardState(Key.R));
            yield return null;
            yield return null;
            Assert.That(ride.Tricks.FlipRotation, Is.Zero);
            Assert.That(ride.Tricks.PendingPoints, Is.Zero);
            Assert.That(ride.Rider.ActiveGrab, Is.EqualTo(BoardGrab.None));
        }

        [Test]
        public void RuntimeMenusAndRidingHaveBothRequiredInputBackends()
        {
#if ENABLE_INPUT_SYSTEM && ENABLE_LEGACY_INPUT_MANAGER
            Assert.Pass();
#else
            Assert.Fail("Riding requires Input System and current OnGUI menus require legacy input. Set Active Input Handling to Both.");
#endif
        }

        [UnityTest]
        public IEnumerator ActiveControllerLossPausesUntilExplicitKeyboardResume()
        {
            var background = InputSystem.settings.backgroundBehavior;
            var editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            float timeScale = Time.timeScale;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var pad = InputSystem.AddDevice<Gamepad>();
            var unused = InputSystem.AddDevice<Gamepad>();
            var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var body = board.AddComponent<Rigidbody>();
            body.useGravity = false;
            var rider = board.AddComponent<LabRider>();
            try
            {
                InputSystem.QueueStateEvent(pad, new GamepadState { leftStick = Vector2.right, leftTrigger = 0.6f });
                yield return null;
                yield return null;
                Assert.That(rider.UsingGamepad, Is.True);
                Assert.That(rider.SteerInput, Is.GreaterThan(0.8f));
                InputSystem.RemoveDevice(unused);
                yield return null;
                Assert.That(Time.timeScale, Is.EqualTo(timeScale), "An unused controller must not interrupt the rider.");
                body.linearVelocity = Vector3.forward * 5f;
                rider.RequestJump();
                InputSystem.RemoveDevice(pad);
                yield return null;
                Assert.That(Time.timeScale, Is.Zero);
                Assert.That(rider.SteerInput, Is.Zero);
                Assert.That(rider.BrakeInput, Is.Zero);
                Assert.That(rider.UsingGamepad, Is.False);
                Vector3 paused = body.position;
                pad = InputSystem.AddDevice<Gamepad>();
                for (int i = 0; i < 5; i++) yield return null;
                Assert.That(Time.timeScale, Is.Zero, "Reconnecting must not resume without a deliberate action.");
                Assert.That(body.position, Is.EqualTo(paused));
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Escape));
                yield return null;
                yield return null;
                Assert.That(Time.timeScale, Is.EqualTo(timeScale));
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.A));
                yield return null;
                yield return null;
                Assert.That(rider.UsingGamepad, Is.False);
                Assert.That(rider.SteerInput, Is.LessThan(-0.8f));
            }
            finally
            {
                // Disable listeners before removing test devices and restoring global time.
                board.SetActive(false);
                if (pad.added) InputSystem.RemoveDevice(pad);
                if (unused.added) InputSystem.RemoveDevice(unused);
                InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.backgroundBehavior = background;
                InputSystem.settings.editorInputBehaviorInPlayMode = editorInput;
                Time.timeScale = timeScale;
                Object.Destroy(board);
            }
        }

        [UnityTest]
        public IEnumerator LosingWindowFocusPausesWithoutAutomaticResume()
        {
            float previous = Time.timeScale;
            var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.AddComponent<Rigidbody>().useGravity = false;
            var rider = board.AddComponent<LabRider>();
            try
            {
                rider.SendMessage("OnApplicationFocus", false);
                yield return null;
                Assert.That(Time.timeScale, Is.Zero);
                rider.SendMessage("OnApplicationFocus", true);
                yield return null;
                Assert.That(Time.timeScale, Is.Zero);
                board.SetActive(false);
                Assert.That(Time.timeScale, Is.EqualTo(previous), "Leaving the riding state restores time.");
            }
            finally
            {
                board.SetActive(false);
                Time.timeScale = previous;
                Object.Destroy(board);
            }
        }
    }
}
