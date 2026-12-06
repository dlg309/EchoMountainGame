using UnityEngine;
using UnityEngine.InputSystem;

namespace EchoMountain.Riding
{
    // Temporary in-game lab interface; rendering is independent of physics ownership.
    [RequireComponent(typeof(LabRider))]
    public sealed class LabHud : MonoBehaviour
    {
        private LabRider rider;
        private MountainRun run;
        private GUIStyle title, text, large, small, button, keycap, selectedButton;
        private readonly Color accent = MountainUiTheme.Accent;
        private readonly Color ink = MountainUiTheme.Ink;
        private readonly Color muted = MountainUiTheme.Muted;
        private readonly Color orange = MountainUiTheme.Amber;

        private float resumeTimeScale;
        private string pauseReason = "";
        internal bool IsPaused { get; private set; }
        internal bool ShowDiagnostics { get; set; } = true;
        internal bool ShowTricks { get; set; }
        internal bool ShowCustomization { get; set; }

        private void Awake()
        {
            rider = GetComponent<LabRider>();
            TryGetComponent(out run);
        }

        private void OnDisable() => SetPaused(false);

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (!IsPaused || ShowCustomization || (run && run.ShowSettings) || !run || !run.IsFreeRoam || run.BootMenuVisible || keyboard == null) return;

            for (int index = 0; index < Mathf.Min(run.DropInCount, 9); index++)
            {
                if (!keyboard[Key.Digit1 + index].wasPressedThisFrame) continue;
                SelectDropIn(index);
                return;
            }
        }

        private void SelectDropIn(int index)
        {
            run.MoveToDropIn(index);
            SetPaused(false);
        }

        internal void PauseForInputLoss(string reason)
        {
            SetPaused(true);
            if (IsPaused) pauseReason = reason;
        }

        internal void HandlePauseInput()
        {
            if (run && run.ShowSettings) { run.ShowSettings = false; GameSettings.Save(); }
            else if (ShowCustomization)
                ShowCustomization = false;
            else if (!run || !run.BootMenuVisible)
                SetPaused(!IsPaused);
        }

        internal void SetPaused(bool paused)
        {
            if (paused == IsPaused || (paused && Time.timeScale <= 0f)) return;
            IsPaused = paused;
            if (!paused) { ShowCustomization = false; if (run) run.ShowSettings = false; }
            pauseReason = "";
            if (paused)
            {
                resumeTimeScale = Time.timeScale;
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = resumeTimeScale;
            }
        }

        private void SetupStyles()
        {
            if (title != null) return;
            title = NewStyle(13, FontStyle.Bold, accent);
            text = NewStyle(16, FontStyle.Normal, ink);
            large = NewStyle(34, FontStyle.Bold, ink);
            small = NewStyle(12, FontStyle.Normal, muted);
            small.wordWrap = true;
            keycap = NewStyle(12, FontStyle.Bold, accent);
            button = GameSettings.MenuButton(); button.richText = true;
            selectedButton = new GUIStyle(button); selectedButton.normal = button.onNormal;
        }

        private static GUIStyle NewStyle(int size, FontStyle weight, Color color)
        {
            var style = new GUIStyle(GUI.skin.label) { fontSize = size, fontStyle = weight, richText = false };
            style.normal.textColor = color;
            return style;
        }

        private void OnGUI()
        {
            if (!rider || ShowCustomization || (run && run.ShowSettings) || (run && run.BootMenuVisible)) return;
            SetupStyles();
            Matrix4x4 previousMatrix = GUI.matrix;
            Color previousColor = GUI.color;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = Screen.width / scale;
            float height = Screen.height / scale;
            // Leave room for window chrome/desktop overlap as well as the normal panel inset.
            float bottomHudHeight = height - 44f;

            if (IsPaused)
            {
                DrawPauseMenu(width, height);
                GUI.color = previousColor;
                GUI.matrix = previousMatrix;
                return;
            }
            bool pad = rider.UsingGamepad;
            int rows = ShowTricks ? 8 : 5;
            float controlTop = bottomHudHeight - (rows * 23f + 49f);
            DrawRidePanel(new Rect(18f, controlTop, pad ? 370f : 284f, rows * 23f + 31f));
            RideLabel(new Rect(32f, controlTop + 8f, 270f, 22f), "RIDE CONTROLS", title);
            Control(0, pad ? "L STICK" : LabRideControls.SteerKeys, "Steer");
            Control(1, pad ? "LT" : LabRideControls.BrakeKeys, "Brake (ground)");
            Control(2, pad ? "A" : LabRideControls.PopKeys, "Pop");
            if (ShowTricks)
            {
                Control(3, pad ? "R STICK U/D" : LabRideControls.FlipKeys, "Frontflip / Backflip");
                Control(4, pad ? "R STICK L/R" : LabRideControls.SpinKeys, "Spin in the air");
                Control(5, pad ? "RB / LB" : LabRideControls.GrabKeys, "Indy / Melon");
            }
            Control(ShowTricks ? 6 : 3, pad ? "B" : LabRideControls.ResetKeys, "Reset");
            Control(ShowTricks ? 7 : 4, pad ? "START" : LabRideControls.PauseKeys, "Pause");
            void Control(int row, string key, string action)
            {
                float keyWidth = pad ? 112f : 64f;
                float y = controlTop + 34f + row * 23f;
                DrawRidePanel(new Rect(32f, y, keyWidth, 20f));
                RideLabel(new Rect(37f, y - 1f, keyWidth, 22f), key, keycap);
                RideLabel(new Rect(44f + keyWidth, y - 2f, 215f, 24f), action, text);
            }

            if (ShowDiagnostics)
            {
                float right = width - 270f;
                DrawRidePanel(new Rect(right, 18f, 252f, 184f));
                RideLabel(new Rect(right + 16f, 28f, 220f, 22f), "PHYSICS  /  LAB", title);
                RideLabel(new Rect(right + 16f, 53f, 220f, 22f), rider.IsRecovering ? "CONTACT    Recovering" : rider.IsGrounded ? "CONTACT    Grounded" : "CONTACT    Airborne", text);
                RideLabel(new Rect(right + 16f, 77f, 220f, 22f), $"SLIP             {rider.LateralSlip:F1} m/s", text);
                RideLabel(new Rect(right + 16f, 101f, 220f, 22f), $"EDGE           {rider.SteerInput:F2}", text);
                RideLabel(new Rect(right + 16f, 125f, 220f, 22f), $"GRIP             {rider.GripAcceleration:F1} m/s²", text);
                RideLabel(new Rect(right + 16f, 149f, 220f, 22f), $"NORMAL      {rider.ContactNormal.x:F1}, {rider.ContactNormal.y:F1}, {rider.ContactNormal.z:F1}", small);
                RideLabel(new Rect(right + 16f, 171f, 220f, 22f), $"LANDING     {rider.LandingText}", small);
            }

            CornerSpeedometer.Draw(width, bottomHudHeight, DisplaySpeed(rider.SpeedKmh));

            GUI.color = previousColor;
            GUI.matrix = previousMatrix;
        }

        private void DrawPauseMenu(float width, float height)
        {
            bool roam = run && run.IsFreeRoam;
            float panelHeight = roam ? 375f + 36f * run.DropInCount : 350f;
            float x = (width - 440f) * 0.5f, y = (height - panelHeight) * 0.5f;
            MountainUiTheme.Backdrop(width, height, true);
            DrawPanel(new Rect(x, y, 440f, panelHeight));
            GUI.Label(new Rect(x + 20f, y + 12f, 400f, 28f), GameSettings.T("ECHO MOUNTAIN / PAUSED", "ECHO MOUNTAIN / PAUSA"), title);
            GUI.Label(new Rect(x + 20f, y + 43f, 400f, 40f), string.IsNullOrEmpty(pauseReason) ? "M: set marker / T: retry / Delete: clear" : pauseReason, small);
            if (GUI.Button(new Rect(x + 20f, y + 86f, 400f, 36f), GameSettings.T("Resume", "Continuar"), selectedButton)) SetPaused(false);
            if (GUI.Button(new Rect(x + 20f, y + 130f, 400f, 36f), GameSettings.T("Reset to Drop-in", "Reiniciar descenso"), button))
            { SetPaused(false); if (run) run.RestartRun(); else rider.ResetRider(); }
            if (run && GUI.Button(new Rect(x + 20f, y + 174f, 400f, 36f), GameSettings.T("Return to Main Menu", "Men? principal"), button)) run.ShowStart();
            if (run && GUI.Button(new Rect(x + 20f, y + 218f, 400f, 36f), GameSettings.T("Settings", "Ajustes"), button)) run.ShowSettings = true;
            if (roam)
            {
                if (GUI.Button(new Rect(x + 20f, y + 262f, 400f, 36f), GameSettings.T("Character gallery", "Galer?a de personajes"), button)) ShowCustomization = true;
                GUI.Label(new Rect(x + 20f, y + 312f, 400f, 22f), GameSettings.T("CHANGE DROP-IN", "CAMBIAR SALIDA"), title);
                for (int i = 0; i < run.DropInCount; i++)
                    if (GUI.Button(new Rect(x + 20f, y + 342f + i * 36f, 400f, 32f), $"<color=#38D6E6>{i + 1}</color>   {run.DropInName(i)}", run.SelectedDropIn == i ? selectedButton : button)) SelectDropIn(i);
            }
        }

        private void DrawPanel(Rect rect) => MountainUiTheme.Glass(rect, true);

        public static float DisplaySpeed(float actualKmh) => Mathf.Max(0f, actualKmh) * 0.5f;

        internal static void DrawRidePanel(Rect rect) => MountainUiTheme.Glass(rect, true);

        internal static void RideLabel(Rect rect, string value, GUIStyle style)
        {
            if (Event.current.type != EventType.Repaint) return;
            Color previous = GUI.contentColor;
            GUI.contentColor = MountainUiTheme.Canvas;
            for (int offset = -1; offset <= 1; offset += 2)
            {
                GUI.Label(new Rect(rect.x + offset, rect.y, rect.width, rect.height), value, style);
                GUI.Label(new Rect(rect.x, rect.y + offset, rect.width, rect.height), value, style);
            }
            GUI.contentColor = previous;
            GUI.Label(rect, value, style);
        }

    }
}
