# EchoMountain3D implementation plan

### 2026-12-05 - Corner speedometer and fullscreen HUD scaling

- Changed: cached antialiased quarter-circle slate gauge, quarter-sweep tick scale, cyan SPEED label, local-transform amber needle and lower-corner digital readout. Preserved half-speed display conversion. Removed extra objective heading/recovery text so the card contains only drop-in name and focus; score/buttons and keycap controls retained.
- Fixed: removed RotateAroundPivot-based gauge line rendering and unified LabHud scaling with MountainRun. The old 1.4x cap disagreed with the score/objective scale in fullscreen; the old rotation helper also transformed already-scaled pivots, scattering lines across the viewport.
- Checked: graphical focused UI/menu/basin suite passed 21/21, zero failed/skipped; source whitespace check passed. New build and windowed/fullscreen rendered acceptance pending. Evidence: %TEMP%/EchoMountain-CornerHUD-Dec05.
- Additional fit change: raised both bottom HUD clusters by 44 reference pixels to protect the last control rows and digital speed from oversized-window/title-bar/desktop overlap. Main corner fix passed 21/21 focused checks before this simple margin adjustment. Both Windows builds exited 0; final output C:/EchoMountainBuilds/V3-CornerHUD-Dec05-r2/EchoMountain.exe.
- Checked visually: exact r2 in large windowed mode and borderless fullscreen; all control rows, digital speed and km/h visible with bottom clearance. Needle observed moving from 8 to 34 km/h without escaped ticks/lines. Left r2 paused in fullscreen (PID 9444).
- Next: user review. Existing working changes and older builds preserved; no commit made.


### 2026-12-05 - Markup refinement and curated roster

- Changed: full-screen scenic menu with navy fade, higher italic sports title/action stack; compact Objective/run/focus HUD, narrower controls and removed marker-help plate (marker controls retained in pause). Score panel retained.
- Changed: compact three-row Deck shape / Graphic / Bindings workshop with large fitted board preview; removed rider box and old board-top/base rows from Board tab. Graphic applies to both faces; independent bindings palette saves and migrates from previous graphic accent. Deck shape remains a draft awaiting design references. Board preview includes real bindings.
- Changed: hid requested 16 rider IDs, leaving 29 over four pages; saved IDs preserved, removed choices migrate to Casual Male ID 1. Fitted rider height 1.40 -> 1.65 m; full crash support adjusted, tucked flip envelope retained.
- Checked: first full run 102/103; obsolete binding-color coupling assertion updated for independent selection. All riding/landing/clearance checks passed in that run. Final full graphical regression passed 105/105, including new roster/migration checks and all larger-rider physics/clearance cases. Initial Windows build exited 0; exact-player menu, 29-rider gallery, large board workshop, simplified HUD and larger rider inspected. After small value-font/menu-hint polish, UI/customization suite passed 19/19; final r2 build succeeded (exit 0): C:/EchoMountainBuilds/V3-MarkupRefinement-Dec05-r2/EchoMountain.exe. Exact r2 menu and readable workshop values inspected. User began interacting with selectors; left game under user control (PID 14524). Evidence: %TEMP%/EchoMountain-Refinement-Dec05.
- Next: user review of final r2; physical keyboard/gamepad acceptance and incoming deck/design references remain separate. Existing working changes and old builds preserved, no commit made.


### 2026-12-05 - Session practice and next-phase gates

- Changed: M/D-pad Up sets a supported snow marker, T/D-pad Down retries, Delete clears; cyan world ring and HUD caption. Pause/replay/air/grind/recovery placement blocked. Retry clears motion/tricks and starts a new per-drop-in replay segment. New marker replaces the old one; drop-in/menu reset clears it. Clearing restores the default drop-in reset point.
- Changed: live combined trick names, airtime and pending points; Banked points/multiplier and Bailed resolution. Existing reduced recovered-landing awards retained. See docs/NEXT_PHASE.md for staged replay persistence/challenges/navigation/cameras and mandatory physical/curation gates before mountain expansion.
- Checked: full graphical Unity 6000.3.28f1 PlayMode suite passed 103/103, zero failed/skipped. Includes new marker pose/motion/reset/clear checks and Double Backflip + 720 feedback/landing-reset checks, plus replay and prior regressions. Added a defensive marker-shader fallback after this pass. Fresh Windows build exited 0: C:/EchoMountainBuilds/V3-SessionPractice-Dec05/EchoMountain.exe. Exact-player scenic menu, marker guidance HUD, expanded score panel and mouse pause navigation inspected. Player PID 21808 left paused. Evidence: %TEMP%/EchoMountain-Markers-Dec05.
- Next: exact-player HUD check; physical keyboard/gamepad marker and multi-flip/replay acceptance; user-provided rider removal list. No riders removed without that list. Existing source changes and old players preserved; no commit made.


### 2026-12-05 - Recent replays, customization draft and scenic menu

- Changed: latest run snapshots per Sunset Basin drop-in in runtime memory, recorded at up to 30 Hz; capture ends on reset/bail/switch/menu. Playback reuses interpolated rider poses with physics/input disabled and clean return to drop-in/menu. Main menu Replay handles empty slots. Recordings are session-only and bounded to 170-second segments; no disk replay archive is claimed.
- Changed: scenic mountain/sunset menu capture replaces rider portrait; Riders and Board Customizer tabs retain Done and previews. Existing board top/base choices work; deck/graphic/base/hardware slot records are explicitly draft placeholders. No riders removed because user will identify removals. Saved model IDs preserved.
- Changed: held flip inputs can continue through multiple revolutions; simultaneous spin input is allowed. Multi-flip/spin scoring counts completed rotations. Existing single-flip tests now release input near the first completed turn rather than requiring a single-flip lock.
- Checked: first full run 96/100; second 97/101. Four single-flip fixtures exposed a real released-input overshoot bug as well as obsolete held-input expectations. Latched rotation target fixed the overshoot. Latest affected suite passed 30/30 (RecentReplayTests, FreeRoamTests, MountainTrickTests, MenuFlowTests), including replay isolation/exit, multi-rotation scoring and clean single flips at +/-364.6 degrees. No final full-suite pass claimed. Fresh Windows build exited 0: C:/EchoMountainBuilds/V3-Replay-Customizer-Dec05/EchoMountain.exe. Scenic menu, disabled empty Replay entry, Riders tab and Board Customizer draft inspected in exact player; no inspected startup errors. Player PID 3024 left on Board Customizer for review. Evidence: %TEMP%/EchoMountain-Replay-Dec05.
- Next: physical multi-flip/replay review and user-provided roster removals. Preserve previous working changes/builds; no commit made.


### 2026-12-05 - Shared alpine UI theme

- Changed: centralized navy/slate/cyan palette, generated rounded control states, frosted world backdrop, menu/preview vignettes, themed sliders and toolbar/buttons. Main actions form one stack; gallery names/descriptions are separate with selection badges; current pause drop-in is highlighted. Fixed score readout clipping. Settings portrait remains removed. See docs/UI_THEME.md.
- Checked: focused UI/menu/customization/course suite passed 29/29; contrast, paused blur rendering and cleanup included. Full graphical regression passed 99/99. Fresh Windows build succeeded (exit 0): C:/EchoMountainBuilds/V3-AlpineUI-Dec05/EchoMountain.exe. Main menu, Audio/Display settings, gallery, riding HUD and pause rendered correctly; mouse navigation checked. Player left paused (PID 15132). Evidence: %TEMP%/EchoMountain-Theme-Dec05.
- Next: standalone blur performance, physical input and listening. Preserve prior builds and uncommitted user work; no commit made.


### 2026-12-04 - Three separated runs and riding HUD

- Changed: added an explicit, repeatable BasinCourseRefresh editor command; High Traverse big-air in-run and kicker on the left, banked S-shaped West Ridge with continuous solid white guides in the middle, eight progressive Switchyard features on the right, and dense imported CC0 Quaternius pine boundaries. Preserved existing rail IDs/splines and the original controlled handling fixture.
- Changed: teal riding panels/keycaps, live chain meter and speed gauge; only displayed speed is halved. Jason/Lucia labels now include original outfit descriptions. Removed the settings portrait; the main-menu equipped rider remains.
- Checked: Unity 6000.3.28f1 full graphical PlayMode suite passed 94/94. After final gauge/keycap and lower-landing polish, affected courses/menu suite passed 30/30. Big-air measured 3.95 seconds uninterrupted flight and 17.54 m clearance. Both fresh Windows builds exited 0. Latest: C:/EchoMountainBuilds/V3-Courses-HUD-Dec04-r2/EchoMountain.exe. Evidence: %TEMP%/EchoMountain-Courses-Dec04.
- Next: physical keyboard/gamepad, listening, performance and three-run acceptance. Final r2 menu, settings without portrait, gallery descriptions, riding HUD and mouse pause navigation were inspected. Player left paused (PID 6328); no physical riding acceptance claimed. Existing working changes and older players are preserved; no commit made.


### 2026-12-05 - Higher jump checkpoint

Gameplay pop is 1.6x (6.72 m/s), with bounded clean-impact headroom and unchanged diagnostic base/gravity/rotation rates. At 25 displayed km/h, actual front/back flat-snow flips both landed Clean/300 with ~2.18 m rise and 1.333 s air; both passed at 35. Final graphical suite passed 124/124 after moving the old short-box takeoff earlier for the new arc. r7 keeps new records separate. Windows build exited 0; exact menu/Ride/Pause/HUD inspected. Candidate C:/EchoMountainBuilds/V3-HigherPop-Dec05/EchoMountain.exe left paused for physical review. See docs/QA.md and %TEMP%/EchoMountain-HigherPop-Dec05.

### 2026-12-05 - Faster, more forgiving riding checkpoint

1.15x actual riding preset and bounded rotation-based trick recovery are implemented, with the same assist in supported landings and tilted collisions. Graphical full suite passed 119/119; matched slope speed ratio 1.1500, brakes stop, seeded tilted double-flip recovers/banks once, severe crashes still bail. Separate r6 records preserve old files/preferences. Windows build exited 0; exact menu/Ride/Pause/HUD inspected. Candidate C:/EchoMountainBuilds/V3-Faster-Forgiving-Dec05/EchoMountain.exe is paused for physical feel review. Evidence: docs/QA.md and %TEMP%/EchoMountain-Speed-Landings-Dec05.

### 2026-12-05 - Ergonomic control checkpoint

W/S pitch, Q/E yaw and J/L grabs now share support-aware input routing and HUD labels; S brakes only while grounded. Continuous combinations and existing controller mappings retained. Graphical focused 54/54 and full 108/108 passed; Windows build exited 0 and exact-player controls HUD/mouse Ride/Pause inspected. Candidate: C:/EchoMountainBuilds/V3-ErgonomicControls-Dec05/EchoMountain.exe. Evidence: docs/QA.md and %TEMP%/EchoMountain-Ergonomic-Dec05. Physical keyboard/gamepad feel remains pending; no milestone advanced on virtual-device tests alone.

## V3 continuation — December 3, 2026

Continue in this repository from **0734794** on **experiment/carve-brake-r3**. Start a dedicated branch such as **v3/asset-and-riding-refresh** from that commit when implementation begins. The experiment is 13 commits ahead of the inspected origin/main at **94b91e6**, with no commits unique to main in that comparison. Open this repository root in **Unity 6000.3.28f1**. The project already includes **URP 17.3.0**, **Input System 1.20.1**, and **Test Framework 1.6.0**. Preserve existing scene and prefab GUIDs.

| Milestone | Integration and exit check |
| --- | --- |
| M0 — Open-world build | Make **Sunset Basin Free Roam** the sole playable mode and Windows startup scene. Remove old route, results, replay and account entry points from the player. Run PlayMode and cold-launch Windows x64. Verify ride, pause, reset, change drop-in and exit. Record the exact commit, build path and physical keyboard/gamepad results separately. |
| M1 — Ride feel | Use **PhysicsLabRider.unity** for controlled checks and a marked practice line within **SunsetBasin.unity** for the demo. Extend the lab only where a fixture is missing. Tune the existing rider, input, scoring, landing and camera in small passes. Compare coast, held steer and alternating carve, dip recovery, brake hold/release, tap/hold jump, spin continuity, landing and reset. Keep the new 180° input behavior provisional. Compare an identical fixed-tick trace at different render caps where achievable. |
| M2 — Presentation | Swap one snowy pine and rock cluster first, then evaluate the Quaternius rider through **LabRiderVisual**. Keep the rider Rigidbody, board collider, boot and camera anchors, customization and replay connections wired. Verify the boots, board, camera and materials through a complete run. Add warm sunlight, cool shadows, outlines and restrained contact effects. Check effects in air, pause and reset and compare frame times on the same route. |
| M3 — Sandbox | Extend **SunsetBasin.unity**, using Switchyard's existing straight rails and box before authoring one curved line. Check top entry, side misses, entry and exit speed, exit tangent, reset mid-grind and scoring once on landing. Recheck the recorded Switchyard approach/runout hitch. |
| M4 — Free Roam flow | Show clear controls, quick reset, and usable drop-ins. Keep tricks and rails in the world. Check that a valid landing banks once and that pause, reset and changing drop-ins clear transient riding state. |
| M5 — Wider mountain | Expand connected riding lines after the sandbox and Free Roam flow work. Verify performance, camera readability, sound, controls and known limits in a named Windows build. |

### Packages and imports

- Use the existing package manifest and lockfile. Keep **Active Input Handling = Both** while the current OnGUI menus and build guard require it.
- Import selected CC0 Quaternius environment models and one rider candidate under **Assets/ThirdParty/Quaternius/** with their material or texture dependencies. Swap rendered meshes first on the existing scene or prefab objects. Keep terrain and collision changes in their own pass. Register the source, license and imported files in [the asset register](docs/ASSET_REGISTER.md).
- Compare **Cinemachine 3** to the current chase camera after the baseline. Trial it in the riding lab with a travel-heading target. Use one active camera controller and check jump framing, spin independence and reset.
- Add **Unity Toon Shader** when available and test a single URP rider or board material first. Evaluate Kenney particles, the sunset sky and snow texture in a small presentation pass. Add **Splines** when the first curved rail needs an editable path. Verify version compatibility and redistribution terms before using the optional winter props, and keep tracked scenes free of required references to restricted files.
- Keep source archives, local builds and **SnowboardStarter/** outside tracked assets.

### December 7 and 10 presentations

Use a Sunset Basin drop-in for one short loop showing steer/carve, brake to a stop, release, jump, land and reset. Freeze the December 7 Windows candidate on December 6 after a cold launch and three consecutive keyboard runs. Keep the complete player folder and a 30–60 second recording of that build. Use verified Free Roam footage with its scope labeled if the live build misses the gate. For December 10, fix and retest the biggest observed issue and keep the December 7 player available.

## Earlier milestones and checkpoints

The current MVP audit, risk-ranked slices, and proposed surface-zone implementation are in `docs/PLAN.md` (2026-11-17 review draft). This historical milestone log remains as provenance; no gameplay work is authorized by the review draft.

The complete brief and acceptance gates are in `docs/BUILD_BRIEF.md`. The latest observed results are in the QA record.

- [x] **M0 Foundation:** repository root selected; Unity 6000.3.28f1 / URP imported and compiled; recovery records, ignore rules, and a Windows lab build entry point exist. The isolated Windows development build succeeded and launched. See QA for caveats.
- [ ] **M1 Physics lab** (after M0): construct an owned flat/slope/crest/jump/landing/reset test scene, rigidbody and multiple contact probes, force-limited edge and slip, braking, buffered pop, switch-aware landing and diagnostics. Verify support, acceleration, turning, braking, trajectory, landing and reset through Unity PlayMode tests and observed gameplay; record tolerances and results.
- [ ] **M2 Rider/input/camera:** keyboard and controller-ready semantic actions, settings, intermediate rider and camera; test pause/reset, a deliberate run and foot/board relationships. Record real hardware limitations.
- [ ] **M3 Vertical slice:** connected mountain with alternate lines; tricks, grabs, scoring, practice, HUD, menus/results, saves, sound, spray and replay. Verify cold launch through retry in a Windows build.
- [ ] **M4 Echo Sessions:** safe retry markers, comparable previous/best ghosts, feedback, replay controls, visual/audio polish and accessibility; verify persistence and integrity across restart.
- [ ] **M5 Expanded demo:** rails, physical halfpipe, surfaces, challenges, cosmetics, weather and authoring tools; validate each addition without regressing the slice.
- [ ] **M6 Release candidate:** regression suite, Windows launch, reproducible build, gameplay performance and QA, known limitations and handoff.

2026-11-25 performance checkpoint: nine one-minute 1080p riding captures from source-matched instrumented Windows players are recorded in `docs/QA.md`. Mean frame time met the capped 60 FPS target; P95/P99 exceeded 16.67 ms, and a focused Switchyard approach/runout had a 96.18 ms hitch. Ten customization/retry/scene cycles and ten replays showed no short-term Unity allocated-memory growth but frequent Gen 0 collections. The 30/60/120 comparison retained landing/reset counts but diverged in path at 30 FPS. M6 remains open for hitch root cause, allocation work, exact-player hands-on verification, and a fixed-tick input comparison.

## Decisions and dependencies

The Unity project is on 6000.3.28f1 with URP. The current physics step is 60 Hz. The standalone target remains 1080p at 60 FPS, pending gameplay measurement.

M1 covers the center-line descent, switch landing, high-speed seam, and basic recovery in PlayMode. The current standalone input check is pending. M2 has named keyboard and gamepad actions, pause/reset, a travel-aware camera, and an intermediate articulated rider. Finish the manual controls, rider/camera review, and device behavior checks before expanding the course.

M3 is underway. Glacier Pass has two selectable lines, an 860 m connected surface, elapsed time and top speed, and a finish-to-retry flow. Both lines met the 60–90 second target in PlayMode. Tricks, scoring, audio, and replay remain open.

Glacier Pass now includes spins, grabs, landing-based scoring, a short practice segment, and riding audio.

2026-11-09: Local route/practice records, practice-goal status, sound and last-line preferences now persist through versioned recoverable files. Snapshot replay provides pause, seeking, speed and HUD hiding. The full 30-case Unity regression passed, including both routes' record banking, replay isolation and retry. Next: basic snow spray and the actual Windows acceptance flow. Standalone persistence/replay, M1/M2 hardware review, persistent ghosts and further progression remain open.


2026-11-12: Reproduced 32/32 stable baseline; camera obstruction and active-controller/focus-loss pause plus dynamic ride prompts passed the expanded 36/36 suite. Windows build verification underway. No milestone checkbox advanced on simulated hardware evidence. Next foundation gaps: real standalone interaction/camera review, sensitivity/deadzone/stance settings; then the current research site's surface response experiment and Echo Sessions.


2026-11-13: Opt-in surface classifier and supported grip/roll/braking integration passed 38/38 full tests, then 2/2 expanded focused tests. Existing course remains packed. Next surface gate: visible authored zones, transition tests and versioned comparable records; do not activate invisible zones.

2026-11-18: The user prioritized controls, bail logic, an in-game menu, and visual polish before surface zones. An isolated Unity copy passed 41/41 PlayMode tests, and a fresh polished Windows r2 build succeeded. Steering/landing tuning, a pause return-to-menu flow, and an independent polished scene are implemented. Manual feel, visual and pause-button review remain open; user-reported record persistence after reopen remains unresolved. Surface zones are still disabled. See `docs/QA.md` and `docs/STATUS.md`.

2026-11-23. Sunset Basin adds a 600 × 980 m Free Roam map, three drop-ins, and landing-based rail scoring within M5. The expanded demo milestone still includes separate halfpipe, surface, and challenge work. The sandbox riding and frame-time checklist is in `README.md`.

## Riding and park update

- Grounded deck and boots should follow the actual support plane. Check flat snow, slopes, edge changes, and a jump release so the board separates naturally.
- Use the playable Snowboard Starter Kit to judge turn onset and edge changes. Measure Echo Mountain's first turn and travel direction at low and high speeds against the previous Echo tuning. Keep grip bounded and brake, jump, and landing behavior usable.
- Add keyboard and controller inputs for frontflips and backflips in the air. Track the rotation the board actually completes and award completed flips on valid landings.
- Give the Sunset Basin box and rails solid colliders on their visible surfaces. Check a top-down entry, a missed approach, a ride-off and a pop-off, and score only after landing on snow.
- Remove opaque riding HUD backplates and use high-contrast text that stays readable over snow and sky. Keep menu and pause controls readable.
- Run PlayMode checks in Unity 6.3 LTS and verify Pine, Summit, Jump Practice, and Free Roam. Record reference observations, measured results, and any manual checks still open in `docs/QA.md`.

## Linked turns

Measure slow and fast edge changes on High Traverse. Track turn timing, speed retention, rider lean, and camera heading against the previous build. Keep skids and braking effective. Verify the roller jump, flips, grind entries and exits, and all existing modes. Use a separate record book when handling changes.

## Riding presentation

- Keep r5 handling and compare edge-change timing, exit speed, and straight and turning braking distance against the r5 baseline.
- Show heel or toe pressure with a grounded weight shift and knee compression. Blend the pose out during jumps and carry it into replay.
- Smooth chase aim and orbit through edge releases while keeping the camera focused ahead. Retain camera obstruction and reset behavior.
- Use one simple rider and the Sunset Basin deck in Pine, Summit, Jump Practice, and Free Roam. Reduce arm swing and use a 15% tint behind riding HUD text.

## Riding parity

- Use Sunset Basin as the movement reference. Compare regular and switch rides on the same test slope with matching start speed, steering, braking, pop, and aerial input.
- Apply the same snow-level recovery in every mode. Keep route boundaries, spawn points, scoring, and finish rules tied to their courses.
- Run the authored routes and full PlayMode regression before building the Windows playtest.

## Glacier Pass drop-in

- Steepen the 60 m lead-in to Pine and Summit with a smooth return to the original grade. Match the authored snow mesh and collider to the start pose and early route markers.
- Measure speed five seconds after a standing drop-in. Check both route finishes, retry, Jump Practice, and Free Roam.
- Keep pre-change descent times in the original course record book. Carry forward preferences and same-rules Jump Practice records.
