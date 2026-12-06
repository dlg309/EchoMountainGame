using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace EchoMountain.Riding
{
    public enum MountainPhase { Ready, Riding, Results, Replay }

    // Read the landing and any awarded trick after the rider's physics update.
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(LabRider), typeof(LabHud))]
    public sealed partial class MountainRun : MonoBehaviour
    {
        public MountainPhase Phase { get; private set; }
        public MountainLine Line { get; private set; }
        public float Elapsed { get; private set; }
        public float PeakSpeed { get; private set; }
        public float DistanceMeters { get; private set; }
        public string CompletedAttemptId { get; private set; }
        public const float PracticeStart = 155f;
        public const float PracticeFinish = 285f;
        public const int PracticeGoal = 250;
        public bool IsPractice { get; private set; }
        [SerializeField] private FreeRoamMap freeRoam;
        [SerializeField] private MeshCollider courseSnow;
        [SerializeField, Range(0.5f, 2f)] private float rideSpeedMultiplier = 1.15f;
        [SerializeField, Range(0.5f, 2f)] private float jumpStrengthMultiplier = 1.6f;
        public bool IsFreeRoam => freeRoam;
        public int DropInCount => IsFreeRoam ? freeRoam.DropInCount : 0;
        public int SelectedDropIn => dropIn;
        public string DropInName(int index) => freeRoam.DropIn(index).name;
        public bool SoundEnabled { get; private set; } = true;
        public LocalRunStore Records { get; private set; }
        public RiderCustomizationStore Customization { get; private set; }
        public MountainReplay Replay { get; private set; }
        public TrickScore Tricks { get; } = new();
        public float StartZ => IsPractice ? PracticeStart : MountainCourse.Start;
        public float FinishZ => IsPractice ? PracticeFinish : MountainCourse.Finish;
        public float Progress => Mathf.InverseLerp(StartZ, FinishZ, body.position.z);

        private Rigidbody body;
        private Vector3 previousRidePosition;
        private LabRider rider;
        private LabHud hud;
        private uint resetCount;
        private int replayEndedFrame = -1;
        private InputAction advance, choose, left, right, practice, watch, sandbox, account;
        private AccountPanel accountPanel;
        private int dropIn;
        private bool changingScene;
        private bool customizing;
        private BoardPreview boardPreview;
        private MenuRiderPreview menuRider;
        internal bool ShowSettings { get; set; }
        private int settingsTab;
        private readonly string[] settingsTabs = { "Audio", "Display", "Camera", "Graphics", "Language" };
        private GUIStyle headline, copy, eyebrow, button, primaryButton, menuHint;
        private readonly Color ink = MountainUiTheme.Ink;
        private readonly Color ice = MountainUiTheme.Accent;
        private readonly Color orange = MountainUiTheme.Amber;

        private void Awake()
        {
            rider = GetComponent<LabRider>();
            rider.SpeedMultiplier = rideSpeedMultiplier;
            rider.PopMultiplier = jumpStrengthMultiplier;
            body = GetComponent<Rigidbody>();
            hud = GetComponent<LabHud>();
            advance = Button("Start or retry", "<Keyboard>/enter", "<Gamepad>/buttonSouth");
            choose = Button("Choose a line", "<Keyboard>/escape", "<Gamepad>/buttonEast");
            left = Button("Pine line", "<Keyboard>/leftArrow", "<Gamepad>/dpad/left");
            right = Button("Summit line", "<Keyboard>/rightArrow", "<Gamepad>/dpad/right");
            practice = Button("Practice jumps", "<Keyboard>/p", "<Gamepad>/buttonNorth");
            watch = Button("Watch run replay", "<Keyboard>/v", "<Gamepad>/buttonWest");
            sandbox = Button("Free Roam", "<Keyboard>/f", "<Gamepad>/rightShoulder");
            account = Button("Account", "<Keyboard>/o", "<Gamepad>/leftShoulder");
        }

        private void OnEnable()
        {
            advance.Enable();
            choose.Enable();
            left.Enable();
            right.Enable();
            practice.Enable();
            watch.Enable();
            sandbox.Enable();
            account.Enable();
        }

        private void Start()
        {
            GameSettings.Apply();
            if (!GetComponent<UiFrostedBackdrop>()) gameObject.AddComponent<UiFrostedBackdrop>();
            Records ??= LocalRunStore.OpenDefault();
            Customization ??= RiderCustomizationStore.OpenDefault();
            GetComponent<LabRiderVisual>()?.ApplyCustomization(Customization.Look);
            SoundEnabled = Records.Data.sound;
            Line = Records.Data.selectedLine;
            hud.ShowDiagnostics = false;
            hud.ShowTricks = true;
            body.maxAngularVelocity = Mathf.Max(body.maxAngularVelocity, 18f);
            rider.EnableTricks(Tricks);
            gameObject.AddComponent<MountainRideAudio>();
            gameObject.AddComponent<MountainSnowSpray>();
            if (IsFreeRoam)
            {
                Replay = gameObject.AddComponent<MountainReplay>();
                gameObject.AddComponent<SessionMarker>();
                Phase = MountainPhase.Riding;
                SetRiding(true);
                rider.EnableFreeRoam(freeRoam);
                MoveToDropIn(0);
                if (!Application.isEditor)
                {
                    hud.SetPaused(true);
                    bootMenu = true;
                    bootReadyAt = Time.realtimeSinceStartup + 3f;
                }
                return;
            }
            Replay = gameObject.AddComponent<MountainReplay>();
            accountPanel = gameObject.AddComponent<AccountPanel>();
            ShowStart();
        }

        private void OnDisable()
        {
            ReleaseVista();
            if (settingsDirty) GameSettings.Save();
            if (loadingBackdrop) Destroy(loadingBackdrop);
            boardPreview?.Dispose();
            boardPreview = null;
            menuRider?.Dispose();
            menuRider = null;
            advance.Disable();
            choose.Disable();
            left.Disable();
            right.Disable();
            practice.Disable();
            watch.Disable();
            sandbox.Disable();
            account.Disable();
        }

        private void OnDestroy()
        {
            advance.Dispose();
            choose.Dispose();
            left.Dispose();
            right.Dispose();
            practice.Dispose();
            watch.Dispose();
            sandbox.Dispose();
            account.Dispose();
        }

        private static InputAction Button(string name, string keyboard, string gamepad)
        {
            var action = new InputAction(name, InputActionType.Button, keyboard);
            action.AddBinding(gamepad);
            return action;
        }

        private void Update()
        {
            if (boardPreview != null && !((customizing && Phase == MountainPhase.Ready) || (hud.IsPaused && hud.ShowCustomization)))
            {
                boardPreview.Dispose();
                boardPreview = null;
            }
            if (menuRider != null && !bootMenu && !hud.IsPaused && !customizing)
            { menuRider.Dispose(); menuRider = null; }
            // The same Escape/B event that exits replay must not also leave Results.
            if (replayEndedFrame == Time.frameCount) return;
            if (Phase == MountainPhase.Riding || Phase == MountainPhase.Replay) return;
            if (accountPanel != null && accountPanel.IsOpen) return;
            if (account.WasPressedThisFrame()) { accountPanel?.Open(); return; }
            if (Phase == MountainPhase.Results && watch.WasPressedThisFrame()) { StartReplay(); return; }
            if (Phase == MountainPhase.Ready)
            {
                if (sandbox.WasPressedThisFrame() && Application.CanStreamedLevelBeLoaded(FreeRoamMap.ScenePath))
                {
                    StartFreeRoam();
                    return;
                }
                if (left.WasPressedThisFrame()) SelectLine(MountainLine.Pine);
                if (right.WasPressedThisFrame()) SelectLine(MountainLine.Summit);
                if (practice.WasPressedThisFrame())
                {
                    StartPractice();
                    return;
                }
            }
            if (Phase == MountainPhase.Results && choose.WasPressedThisFrame())
                ShowStart();
            else if (advance.WasPressedThisFrame())
                StartRun();
        }

        private void LateUpdate()
        {
            RenderVista();
            // URP requests must run before camera rendering, outside IMGUI callbacks.
            if (boardPreview != null) boardPreview.Render(Time.unscaledTime);
            if (menuRider != null && !ShowSettings) menuRider.Render();
        }

        private void FixedUpdate()
        {
            if (Phase != MountainPhase.Riding) return;
            Vector3 position = body.position;
            bool outside = IsFreeRoam ? freeRoam.IsOutside(position) :
                Mathf.Abs(position.x) > MountainCourse.HalfWidth - 0.25f || position.z < StartZ - 11f || position.y < 4f;
            if (outside || NeedsSnowRecovery(position))
                rider.ResetRider();
            if (IsFreeRoam) { TickRecentRecording(); return; }

            if (resetCount != rider.ResetCount)
            {
                resetCount = rider.ResetCount;
                Elapsed = 0f;
                PeakSpeed = 0f;
                DistanceMeters = 0f;
                previousRidePosition = position;
                Replay.BeginCapture();
                return;
            }

            Elapsed += Time.fixedDeltaTime;
            DistanceMeters += Mathf.Min(Vector3.Distance(position, previousRidePosition), 30f);
            previousRidePosition = position;
            PeakSpeed = Mathf.Max(PeakSpeed, rider.SpeedKmh);
            bool finished = position.z >= FinishZ && rider.IsGrounded && !rider.IsRecovering;
            Replay.Capture(Elapsed, finished);
            if (finished)
            {
                Tricks.CancelAir();
                Replay.Clip.Seal();
                Phase = MountainPhase.Results;
                SetRiding(false);
                Records.Finish(Line, IsPractice, Elapsed, PeakSpeed, Tricks.Points, Application.version);
                CompletedAttemptId = System.Guid.NewGuid().ToString();
            }
        }

        private bool NeedsSnowRecovery(Vector3 position)
        {
            float snowHeight;
            if (freeRoam)
            {
                snowHeight = freeRoam.SnowHeight(position);
            }
            else
            {
                if (!courseSnow) return false;
                Bounds bounds = courseSnow.bounds;
                if (position.y >= bounds.max.y + 0.32f) return false;
                Vector3 aboveSnow = new(position.x, bounds.max.y + 1f, position.z);
                if (!courseSnow.Raycast(new Ray(aboveSnow, Vector3.down), out var hit, bounds.size.y + 2f))
                    return false;
                snowHeight = hit.point.y;
            }

            float height = position.y - snowHeight;
            return height < -0.55f ||
                (height < 0.32f && Vector3.Dot(body.rotation * Vector3.up, Vector3.up) < -0.25f);
        }

        public void SelectLine(MountainLine line)
        {
            if (Phase != MountainPhase.Ready) return;
            bool changed = Line != line;
            Line = line;
            float x = MountainCourse.LaneX(line);
            body.position = MountainCourse.Point(x, StartZ, 0.15f);
            body.rotation = MountainCourse.Heading(x, StartZ);
            if (changed) Records?.SetPreferences(SoundEnabled, Line);
        }

        public void StartRun()
        {
            if (Phase == MountainPhase.Riding) return;
            if (Phase == MountainPhase.Replay) EndReplay();
            Phase = MountainPhase.Riding;
            Elapsed = 0f;
            PeakSpeed = 0f;
            DistanceMeters = 0f;
            CompletedAttemptId = null;
            SetRiding(true);
            float x = MountainCourse.LaneX(Line);
            rider.SetSpawn(MountainCourse.Point(x, StartZ, 0.15f),
                MountainCourse.Heading(x, StartZ));
            resetCount = rider.ResetCount;
            previousRidePosition = body.position;
            Replay.BeginCapture();
        }

        public void RestartRun()
        {
            if (Phase != MountainPhase.Riding) return;
            if (IsFreeRoam)
            {
                MoveToDropIn(dropIn);
                return;
            }
            Phase = MountainPhase.Ready;
            StartRun();
        }

        public void StartPractice()
        {
            if (Phase != MountainPhase.Ready) return;
            IsPractice = true;
            Line = MountainLine.Summit;
            StartRun();
        }

        public void ShowStart()
        {
            if (IsFreeRoam)
            {
                if (Phase == MountainPhase.Replay) EndReplay();
                FinalizeRecentRun();
                hud.ShowCustomization = false; ShowSettings = false;
                RestartRun(); hud.SetPaused(true); bootMenu = true;
                bootReadyAt = Time.realtimeSinceStartup;
                return;
            }
            bool abandonedRide = Phase == MountainPhase.Riding;
            if (Phase == MountainPhase.Replay) EndReplay();
            if (abandonedRide)
            {
                rider.ResetRider();
                Elapsed = PeakSpeed = 0f;
                resetCount = rider.ResetCount;
            }
            IsPractice = false;
            Phase = MountainPhase.Ready;
            SetRiding(false);
            SelectLine(Line);
        }

        public void StartFreeRoam()
        {
            if (Phase != MountainPhase.Ready || IsFreeRoam || changingScene ||
                !Application.CanStreamedLevelBeLoaded(FreeRoamMap.ScenePath)) return;
            LoadScene(FreeRoamMap.ScenePath);
        }

        private void LoadScene(string path)
        {
            if (changingScene) return;
            changingScene = true;
            SceneManager.LoadSceneAsync(path, LoadSceneMode.Single);
        }

        public void MoveToDropIn(int index)
        {
            if (!IsFreeRoam || index < 0 || index >= DropInCount) return;
            FinalizeRecentRun();
            GetComponent<SessionMarker>()?.Clear();
            dropIn = index;
            var start = freeRoam.DropIn(index);
            rider.SetSpawn(start.position, start.rotation);
            if (Replay) BeginRecentRun();
        }

        public void RetrySessionMarker(Vector3 position, Quaternion rotation)
        {
            if (!IsFreeRoam || Phase != MountainPhase.Riding) return;
            FinalizeRecentRun();
            rider.SetSpawn(position, rotation);
            BeginRecentRun();
        }

        public void StartReplay()
        {
            if (IsFreeRoam)
            {
                FinalizeRecentRun();
                if (!recentRuns.TryGetValue(dropIn, out var clip)) return;
                hud.SetPaused(false); bootMenu = false;
                Replay.LoadClip(clip); SetRiding(false);
                if (!Replay.BeginPlayback()) { SetRiding(true); return; }
                Phase = MountainPhase.Replay; return;
            }
            if (Phase != MountainPhase.Results || !Replay.BeginPlayback()) return;
            Phase = MountainPhase.Replay;
        }

        public void EndReplay()
        {
            if (Phase != MountainPhase.Replay) return;
            Replay.EndPlayback();
            if (IsFreeRoam)
            {
                Phase = MountainPhase.Riding; SetRiding(true);
                MoveToDropIn(dropIn); hud.SetPaused(true); bootMenu = true;
            }
            else Phase = MountainPhase.Results;
            replayEndedFrame = Time.frameCount;
        }

        // Allows scene integration tests to use a temporary store without touching player data.
        public void UseRecords(LocalRunStore store)
        {
            if (Phase == MountainPhase.Riding || Phase == MountainPhase.Replay || store == null) return;
            Records = store;
            SoundEnabled = store.Data.sound;
        }

        public void UseCustomization(RiderCustomizationStore store)
        {
            if (store == null) return;
            Customization = store;
            GetComponent<LabRiderVisual>()?.ApplyCustomization(store.Look);
        }

        public void ChooseLookPart(int part, int direction)
        {
            if ((Phase != MountainPhase.Ready && !(IsFreeRoam && hud.IsPaused)) ||
                Customization == null || part < 0 || part > 8) return;
            RiderLook look = Customization.Look.Copy();
            if (part >= 6)
            {
                if (part == 6)
                {
                    int models = RiderCustomization.Roster.Length;
                    int current = System.Array.IndexOf(RiderCustomization.Roster, look.character);
                    look.character = RiderCustomization.Roster[(Mathf.Max(0, current) + (direction < 0 ? models - 1 : 1)) % models];
                }
                if (part == 7) look.toon = !look.toon;
                if (part == 8) look.cinemachine = !look.cinemachine;
                Customization.Set(look);
                GetComponent<LabRiderVisual>()?.ApplyCustomization(look);
                menuRider?.Dispose(); menuRider = null;
                return;
            }
            int count = part < 4 ? RiderCustomization.ColorNames.Length : RiderCustomization.DeckNames.Length;
            int value = part == 0 ? look.jacket : part == 1 ? look.pants : part == 2 ? look.helmet
                : part == 3 ? look.goggles : part == 4 ? look.topside : look.underside;
            value = (value + (direction < 0 ? count - 1 : 1)) % count;
            switch (part)
            {
                case 0: look.jacket = value; break;
                case 1: look.pants = value; break;
                case 2: look.helmet = value; break;
                case 3: look.goggles = value; break;
                case 4: look.topside = value; break;
                case 5: look.underside = value; break;
            }
            Customization.Set(look);
            GetComponent<LabRiderVisual>()?.ApplyCustomization(look);
                menuRider?.Dispose(); menuRider = null;
        }

        public void ToggleSound()
        {
            SoundEnabled = !SoundEnabled;
            if (!IsFreeRoam) Records?.SetPreferences(SoundEnabled, Line);
        }

        private void SetRiding(bool active)
        {
            hud.enabled = active;
            if (active)
            {
                body.isKinematic = false;
                body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            }
            else
            {
                body.collisionDetectionMode = CollisionDetectionMode.Discrete;
                body.isKinematic = true;
            }
            rider.enabled = active;
        }

        private void OnGUI()
        {
            if (Phase == MountainPhase.Replay) return;
            if (accountPanel != null && accountPanel.IsOpen) return;
            if (headline == null)
            {
                headline = Style(44, ink, FontStyle.Bold);
                eyebrow = Style(15, ice, FontStyle.Bold);
                copy = Style(19, ink, FontStyle.Normal);
                menuHint = Style(14, MountainUiTheme.Muted, FontStyle.Normal);
                button = GameSettings.MenuButton();
                compactButton = MountainUiTheme.Button(12);
                primaryButton = new GUIStyle(button); primaryButton.normal = button.onNormal;
            }

            Matrix4x4 matrix = GUI.matrix;
            Color color = GUI.color;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = Screen.width / scale;
            float height = Screen.height / scale;

            if (ShowSettings)
            {
                MountainUiTheme.Backdrop(width, height);
                DrawSettings(width, height);
                GUI.color = color; GUI.matrix = matrix; return;
            }
            if ((customizing && Phase == MountainPhase.Ready) || (hud.IsPaused && hud.ShowCustomization))
            {
                MountainUiTheme.Backdrop(width, height);
                DrawCustomization(width, height);
                GUI.color = color;
                GUI.matrix = matrix;
                return;
            }

            if (IsFreeRoam && bootMenu)
            {
                DrawBootMenu(width, height);
                GUI.color = color;
                GUI.matrix = matrix;
                return;
            }
            if (IsFreeRoam && hud.IsPaused)
            {
                GUI.color = color;
                GUI.matrix = matrix;
                return;
            }
            if (Phase == MountainPhase.Riding)
            {
                courseCopy ??= new GUIStyle(copy) { fontSize = 13, wordWrap = true };
                scoreCopy ??= new GUIStyle(copy) { fontSize = 30, fontStyle = FontStyle.Bold };
                LabHud.DrawRidePanel(new Rect(18f, 18f, 360f, IsFreeRoam ? 92f : 98f));
                if (IsFreeRoam)
                {
                    LabHud.RideLabel(new Rect(36f, 29f, 326f, 32f),
                        DropInName(dropIn), copy);
                    LabHud.RideLabel(new Rect(36f, 65f, 324f, 32f),
                        BasinCourseInfo.Focus(dropIn), courseCopy);
                }
                else
                {
                    LabHud.RideLabel(new Rect(36f, 28f, 293f, 25f), IsPractice ? "SUMMIT   /   JUMP PRACTICE" : $"GLACIER PASS   /   {LineName}", eyebrow);
                    LabHud.RideLabel(new Rect(36f, 52f, 293f, 31f), $"{TimeText(Elapsed)}        {Progress:P0} complete", copy);
                    Fill(new Rect(38f, 98f, 286f, 5f), new Color(0.18f, 0.26f, 0.32f));
                    Fill(new Rect(38f, 98f, 286f * Progress, 5f), LineColor);
                }
                DrawScore(new Rect(width - 368f, 18f, 350f, 216f));
            }
            else
            {
                float x = (width - 644f) * 0.5f;
                bool showSandbox = Phase == MountainPhase.Ready && Application.CanStreamedLevelBeLoaded(FreeRoamMap.ScenePath);
                float panelHeight = showSandbox ? 556f : 496f;
                float y = (height - panelHeight) * 0.5f;
                Panel(new Rect(x, y, 644f, panelHeight), LineColor);
                GUI.Label(new Rect(x + 29f, y + 20f, 580f, 27f), "ECHO MOUNTAIN    /    COURSE 01", eyebrow);
                if (GUI.Button(new Rect(x + 475f, y + 20f, 140f, 30f), "Account [O]", button)) accountPanel?.Open();
                GUI.Label(new Rect(x + 27f, y + 48f, 590f, 70f),
                    Phase == MountainPhase.Ready ? "Glacier Pass" : IsPractice ? "Practice complete" : "Descent complete", headline);
                if (Phase == MountainPhase.Ready)
                {
                    GUI.Label(new Rect(x + 29f, y + 125f, 580f, 30f), showSandbox
                        ? "Choose a line or explore Sunset Basin." : "Two lines. One finish. Choose your drop-in.", copy);
                    DrawChoice(new Rect(x + 29f, y + 178f, 281f, 54f), MountainLine.Pine, "PINE LINE   /   Smooth");
                    DrawChoice(new Rect(x + 334f, y + 178f, 281f, 54f), MountainLine.Summit, "SUMMIT LINE   /   Jumps");
                    GUI.Label(new Rect(x + 29f, y + 246f, 440f, 30f), "Land your spins and grabs to bank points.", copy);
                    SoundButton(new Rect(x + 489f, y + 247f, 126f, 28f));
                    if (GUI.Button(new Rect(x + 29f, y + 299f, 198f, 44f), "Drop in  [Enter / A]", button)) StartRun();
                    if (GUI.Button(new Rect(x + 243f, y + 299f, 254f, 44f), "Jump practice  [P / Y]", button)) StartPractice();
                    if (GUI.Button(new Rect(x + 513f, y + 299f, 102f, 44f), "Quit", button)) Application.Quit();
                    if (showSandbox && GUI.Button(new Rect(x + 29f, y + 354f, 586f, 44f),
                        "Free Roam  /  Sunset Basin  [F / RB]", button)) StartFreeRoam();
                    if (GUI.Button(new Rect(x + 29f, y + (showSandbox ? 410f : 354f), 586f, 44f),
                        "Customize rider and board", button)) customizing = true;
                }
                else
                {
                    GUI.Label(new Rect(x + 29f, y + 132f, 580f, 33f), $"{LineName}    •    {TimeText(Elapsed)}", copy);
                    GUI.Label(new Rect(x + 29f, y + 179f, 580f, 33f), $"Top speed    {PeakSpeed:F0} km/h", copy);
                    string goal = IsPractice ? $"   /   Target {PracticeGoal:N0}" : "";
                    GUI.Label(new Rect(x + 29f, y + 223f, 350f, 36f), $"{Tricks.Points:N0} pts{goal}", copy);
                    GUI.enabled = Replay.Clip.CanReplay;
                    if (GUI.Button(new Rect(x + 400f, y + 223f, 215f, 36f), "Replay [V / X]", button)) StartReplay();
                    GUI.enabled = true;
                    if (GUI.Button(new Rect(x + 29f, y + 299f, 281f, 44f), "Retry  [Enter / A]", button)) StartRun();
                    if (GUI.Button(new Rect(x + 334f, y + 299f, 281f, 44f), "Choose line  [Esc / B]", button)) ShowStart();
                }
                DrawRecords(x + 29f, y + (showSandbox ? 469f : 413f));
            }

            GUI.color = color;
            GUI.matrix = matrix;
        }

        private void DrawBootMenu(float width, float height)
        {
            if (Time.realtimeSinceStartup < bootReadyAt) { DrawLoading(width, height); return; }
            float x = width * 0.075f, y = height * 0.08f;
            DrawVista(new Rect(0f, 0f, width, height));
            MountainUiTheme.MenuScrim(width, height);
            var hero = new GUIStyle(headline) { fontSize = 68, fontStyle = FontStyle.BoldAndItalic };
            GUI.Label(new Rect(x - 3f, y + 10f, 520f, 100f), "ECHO", hero);
            GUI.Label(new Rect(x - 3f, y + 78f, 520f, 100f), "MOUNTAIN", hero);
            if (GUI.Button(new Rect(x, y + 235f, 375f, 48f), GameSettings.T("Ride", "Montar"), primaryButton))
            { bootMenu = false; hud.SetPaused(false); }
            if (GUI.Button(new Rect(x, y + 291f, 375f, 44f), GameSettings.T("Character gallery", "Galer?a de personajes"), button)) hud.ShowCustomization = true;
            if (GUI.Button(new Rect(x, y + 403f, 375f, 44f), GameSettings.T("Settings", "Ajustes"), button)) ShowSettings = true;
            if (GUI.Button(new Rect(x, y + 459f, 375f, 44f), GameSettings.T("Quit", "Salir"), button)) Application.Quit();
            GUI.enabled = recentRuns.ContainsKey(dropIn);
            if (GUI.Button(new Rect(x, y + 347f, 375f, 44f), "Replay / " + DropInName(dropIn), button)) StartReplay();
            GUI.enabled = true;
            if (!recentRuns.ContainsKey(dropIn)) GUI.Label(new Rect(x, y + 509f, 400f, 22f), "Ride and reset to save a recent replay.", menuHint);
            GUI.Label(new Rect(x, height - 40f, 430f, 35f), GameSettings.T("One mountain. Your line.", "Una monta?a. Tu camino."), copy);
        }

        private bool bootMenu;
        private float bootReadyAt;
        internal bool BootMenuVisible => bootMenu;
        private int galleryPage;
        private Texture2D[] portraits;
        public void ChooseCharacter(int index)
        {
            if ((Phase != MountainPhase.Ready && !(IsFreeRoam && hud.IsPaused)) ||
                Customization == null || index < 0 || !RiderCustomization.IsAvailable(index)) return;
            var look = Customization.Look.Copy();
            look.character = index;
            Customization.Set(look);
            GetComponent<LabRiderVisual>()?.ApplyCustomization(look);
                menuRider?.Dispose(); menuRider = null;
        }

        private void DrawCustomization(float width, float height)
        {
            float x = (width - 1120f) * 0.5f, y = (height - 660f) * 0.5f;
            Panel(new Rect(x, y, 1120f, 660f), ice);
            GUI.Label(new Rect(x + 28f, y + 17f, 850f, 28f), "ECHO MOUNTAIN    /    CHARACTER GALLERY", eyebrow);
            GUI.Label(new Rect(x + 26f, y + 45f, 850f, 60f), GameSettings.T("Choose your rider", "Elige tu personaje"), headline);
            galleryBadge ??= Style(11, ice, FontStyle.Bold);
            galleryName ??= new GUIStyle(copy) { fontSize = 16, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            galleryDescription ??= new GUIStyle(copy) { fontSize = 12, alignment = TextAnchor.MiddleCenter, normal = { textColor = MountainUiTheme.Muted } };
            customizationTab = (CustomizationTab)GUI.Toolbar(new Rect(x + 28f, y + 112f, 745f, 32f), (int)customizationTab,
                new[] { "Riders", "Board Customizer" }, button);
            if (customizationTab == CustomizationTab.Riders)
            {
            int count = RiderCustomization.Roster.Length;
            if (portraits == null) portraits = new Texture2D[RiderCustomization.CharacterModels.Length];
            const int perPage = 8;
            int pages = (count + perPage - 1) / perPage;
            for (int slot = 0; slot < perPage; slot++)
            {
                int rosterIndex = galleryPage * perPage + slot;
                if (rosterIndex >= count) break;
                int index = RiderCustomization.Roster[rosterIndex];
                float cx = x + 28f + (slot % 4) * 191f, cy = y + 156f + (slot / 4) * 207f;
                bool selected = Customization.Look.character == index;
                MountainUiTheme.Glass(new Rect(cx - 3f, cy - 3f, 180f, 202f), selected, false);
                if (!portraits[index]) portraits[index] = Resources.Load<Texture2D>("Characters/Portraits/" + index);
                if (GUI.Button(new Rect(cx, cy, 174f, 196f), GUIContent.none, button)) ChooseCharacter(index);
                if (portraits[index]) MountainUiTheme.Preview(new Rect(cx + 3f, cy + 3f, 168f, 149f), portraits[index]);
                if (selected) GUI.Label(new Rect(cx + 8f, cy + 5f, 158f, 20f), "SELECTED", galleryBadge);
                GUI.Label(new Rect(cx + 2f, cy + 151f, 170f, 22f), RiderCustomization.CharacterNames[index], galleryName);
                GUI.Label(new Rect(cx + 2f, cy + 173f, 170f, 22f), RiderCustomization.CharacterDescriptions[index], galleryDescription);
            }
            if (GUI.Button(new Rect(x + 28f, y + 593f, 135f, 40f), "< Previous", button)) galleryPage = (galleryPage + pages - 1) % pages;
            GUI.Label(new Rect(x + 185f, y + 600f, 380f, 30f), "Page " + (galleryPage + 1) + " / " + pages + "    /    " + count + " riders", copy);
            if (GUI.Button(new Rect(x + 610f, y + 593f, 135f, 40f), "Next >", button)) galleryPage = (galleryPage + 1) % pages;
            }
            else DrawBoardDraft(x, y);
            float sx = x + 810f;
            if (customizationTab == CustomizationTab.BoardCustomizer)
            {
                var area = new Rect(x + 590f, y + 155f, 500f, 400f);
                boardPreview ??= new BoardPreview(transform);
                boardPreview.HandleInput(area);
                MountainUiTheme.Preview(area, boardPreview.Texture);
                GUI.Label(new Rect(area.x, area.yMax + 6f, 420f, 25f), "Drag to rotate board", eyebrow);
            }
            else DrawEquipped(new Rect(sx, y + 90f, 270f, 450f));
            if (GUI.Button(new Rect(sx, y + 585f, 270f, 48f), GameSettings.T("Done", "Listo"), primaryButton))
            {
                Customization.Set(Customization.Look.Copy());
                customizing = false;
                hud.ShowCustomization = false;
            }
        }

        private GUIStyle compactButton, trickCopy;
        private GUIStyle courseCopy, scoreCopy, galleryName, galleryDescription, galleryBadge;

        private void DrawScore(Rect rect)
        {
            LabHud.DrawRidePanel(rect);
            LabHud.RideLabel(new Rect(rect.x + 17f, rect.y + 10f, 175f, 24f), "TRICK SCORE", eyebrow);
            if (GUI.Button(new Rect(rect.x + 244f, rect.y + 11f, 90f, 29f), hud.IsPaused ? "Resume >" : "Pause II", compactButton))
                hud.SetPaused(!hud.IsPaused);
            string target = IsPractice ? $" / {PracticeGoal:N0}" : "";
            LabHud.RideLabel(new Rect(rect.x + 17f, rect.y + 39f, 222f, 42f), $"{Tricks.Points:N0}{target} pts", scoreCopy);

            string feedback = rider.IsGrinding ? "Grinding / Pop to exit" : Tricks.IsAirborne
                ? $"{Tricks.LiveName}\nAIR {Tricks.AirTime:0.00}s / {Tricks.PendingPoints:N0} pending"
                : Tricks.FeedbackTime > 0f ? Tricks.Feedback : "Land a trick to bank points.";
            trickCopy ??= new GUIStyle(copy) { fontSize = 15, wordWrap = true };
            LabHud.RideLabel(new Rect(rect.x + 17f, rect.y + 88f, 316f, 60f), feedback, trickCopy);
            SoundButton(new Rect(rect.x + 244f, rect.y + 46f, 90f, 27f));
            var meter = new Rect(rect.x + 17f, rect.y + 159f, rect.width - 34f, 32f);
            Fill(meter, MountainUiTheme.Canvas);
            Fill(new Rect(meter.x, meter.y, meter.width * Mathf.Clamp01(Tricks.ChainTime / 8f), meter.height),
                MountainUiTheme.Teal * 0.65f);
            Fill(new Rect(meter.x, meter.yMax - 2f, meter.width, 2f), ice);
            LabHud.RideLabel(new Rect(meter.x + 8f, meter.y + 3f, meter.width - 10f, 26f),
                $"{Tricks.Multiplier:0.0}x MULTIPLIER", eyebrow);
        }

        private void SoundButton(Rect rect)
        {
            if (GUI.Button(rect, SoundEnabled ? "Sound on" : "Sound off", compactButton)) ToggleSound();
        }

        private void DrawRecords(float x, float y)
        {
            var record = Records?.Record(Line, IsPractice);
            string best = record?.fastest == null ? "Finish a run to set your first local record."
                : $"Best {TimeText(record.fastest.seconds)}   /   {record.highestScore.points:N0} pts   /   {record.finishes} finishes";
            GUI.Label(new Rect(x, y, 585f, 28f), best, eyebrow);
            string saved = IsPractice && record?.highestScore?.points >= PracticeGoal
                ? "Practice target achieved. " : "";
            GUI.Label(new Rect(x, y + 29f, 585f, 34f), saved + (Records?.Notice ?? ""), GUI.skin.label);
        }

        private string LineName => Line == MountainLine.Pine ? "PINE LINE" : "SUMMIT LINE";
        private Color LineColor => Line == MountainLine.Pine ? ice : orange;
        private static string TimeText(float seconds)
        {
            int centiseconds = Mathf.FloorToInt(seconds * 100f);
            return $"{centiseconds / 6000:00}:{centiseconds / 100 % 60:00}.{centiseconds % 100:00}";
        }

        private void DrawChoice(Rect rect, MountainLine line, string text)
        {
            Color previous = GUI.backgroundColor;
            GUI.backgroundColor = Line == line ? LineColor : Color.white;
            if (GUI.Button(rect, text, button)) SelectLine(line);
            GUI.backgroundColor = previous;
        }

        private void Panel(Rect rect, Color accent)
        {
            MountainUiTheme.Glass(rect, true);
        }

        private static void Fill(Rect rect, Color tint)
        {
            GUI.color = tint;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        private static GUIStyle Style(int size, Color color, FontStyle weight)
        {
            var style = new GUIStyle(GUI.skin.label) { fontSize = size, fontStyle = weight };
            style.normal.textColor = color;
            return style;
        }
    }
}
