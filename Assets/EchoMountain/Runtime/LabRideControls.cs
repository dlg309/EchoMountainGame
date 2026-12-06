using UnityEngine;
using UnityEngine.InputSystem;

namespace EchoMountain.Riding
{
    internal sealed class LabRideControls
    {
        public const string SteerKeys = "A / D";
        public const string BrakeKeys = "S";
        public const string PopKeys = "SPACE";
        public const string FlipKeys = "W / S";
        public const string SpinKeys = "Q / E";
        public const string GrabKeys = "J / L";
        public const string ResetKeys = "R";
        public const string PauseKeys = "ESC";

        public readonly struct RideInput
        {
            public readonly float Steer, Brake, Spin, Flip;
            public readonly BoardGrab Grab;

            public RideInput(float steer, float brake, float spin, float flip, BoardGrab grab)
            {
                Steer = steer; Brake = brake; Spin = spin; Flip = flip; Grab = grab;
            }
        }

        private readonly InputActionMap actions = new("Lab riding");
        private readonly InputAction keyboardSteer;
        private readonly InputAction stick;
        private readonly InputAction brake;
        private readonly InputAction spinKeys;
        private readonly InputAction spinStick;
        private readonly InputAction flipKeys;
        private readonly InputAction indy;
        private readonly InputAction melon;
        public InputAction Pop { get; }
        public InputAction Reset { get; }
        public InputAction Pause { get; }
        public Gamepad LastGamepad { get; private set; }

        public LabRideControls()
        {
            keyboardSteer = actions.AddAction("Keyboard steer", InputActionType.Value);
            keyboardSteer.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/a")
                .With("Negative", "<Keyboard>/leftArrow")
                .With("Positive", "<Keyboard>/d")
                .With("Positive", "<Keyboard>/rightArrow");
            stick = actions.AddAction("Stick steer", InputActionType.Value, "<Gamepad>/leftStick");
            brake = actions.AddAction("Brake", InputActionType.Value, "<Gamepad>/leftTrigger");
            brake.AddBinding("<Keyboard>/s");
            brake.AddBinding("<Keyboard>/downArrow");
            Pop = AddButton("Pop", "<Keyboard>/space", "<Gamepad>/buttonSouth");
            Reset = AddButton("Reset", "<Keyboard>/r", "<Gamepad>/buttonEast");
            Pause = AddButton("Pause", "<Keyboard>/escape", "<Gamepad>/start");
            spinKeys = actions.AddAction("Air spin keys", InputActionType.Value);
            spinKeys.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/q")
                .With("Positive", "<Keyboard>/e");
            spinStick = actions.AddAction("Air spin stick", InputActionType.Value, "<Gamepad>/rightStick");
            flipKeys = actions.AddAction("Air flip keys", InputActionType.Value);
            flipKeys.AddCompositeBinding("1DAxis")
                .With("Positive", "<Keyboard>/w")
                .With("Negative", "<Keyboard>/s");
            indy = AddButton("Indy", "<Keyboard>/j", "<Gamepad>/rightShoulder");
            melon = AddButton("Melon", "<Keyboard>/l", "<Gamepad>/leftShoulder");
            actions.actionTriggered += RememberDevice;
        }

        private void RememberDevice(InputAction.CallbackContext context)
        {
            if (!context.performed) return;
            if (context.control.device is Gamepad pad) LastGamepad = pad;
            else if (context.control.device is Keyboard) LastGamepad = null;
        }

        public RideInput Read(bool isGrounded, bool tricksEnabled)
        {
            bool airTricks = !isGrounded && tricksEnabled;
            Vector2 airStick = airTricks ? spinStick.ReadValue<Vector2>() : Vector2.zero;
            BoardGrab grab = !airTricks || indy.IsPressed() == melon.IsPressed() ? BoardGrab.None :
                indy.IsPressed() ? BoardGrab.Indy : BoardGrab.Melon;
            return new RideInput(
                Mathf.Clamp(keyboardSteer.ReadValue<float>() + stick.ReadValue<Vector2>().x, -1f, 1f),
                isGrounded ? brake.ReadValue<float>() : 0f,
                airTricks ? Mathf.Clamp(spinKeys.ReadValue<float>() + airStick.x, -1f, 1f) : 0f,
                airTricks ? Mathf.Clamp(flipKeys.ReadValue<float>() + airStick.y, -1f, 1f) : 0f,
                grab);
        }
        public void Enable() => actions.Enable();
        public void Disable() => actions.Disable();
        public void Dispose()
        {
            actions.actionTriggered -= RememberDevice;
            actions.Dispose();
        }

        private InputAction AddButton(string name, string keyboard, string gamepad)
        {
            var action = actions.AddAction(name, InputActionType.Button, keyboard);
            action.AddBinding(gamepad);
            return action;
        }
    }
}
