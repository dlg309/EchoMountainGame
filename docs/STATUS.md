# Status

### 2026-12-05 - Higher pop for flips at 25 HUD km/h

- Changed: gameplay jump multiplier 1.6x, making the existing 4.2 m/s pop 6.72 m/s. Ground and rail pops share the impulse; diagnostic base tuning, gravity, steering, rotation rates and 1.15x speed preset retained. Clean impact allowance follows the stronger pop, clamped to 5.5-7.5 m/s; tilt/alignment and bail/recovery rules remain required.
- Tests: added actual front/back flips on flat snow at 25 and 35 displayed km/h using the Free Roam rider/crash support, plus pop-impact budget checks. Late-flip fixture moved later to match longer airtime. r7 preserves previous records/preferences.
- Checked: initial full suite 123/124 passed; 25/35 HUD km/h front/back flips all Clean/300. At 25, rise ~2.18 m, air 1.333 s, pitch +/-364.7 degrees. One short-rail approach used the old takeoff point and overshot; its fixture now takes off 15 m before the box.
- Final checks: graphical full suite 124/124 passed, zero failed/skipped, including earlier short-box takeoff. Windows build exited 0; exact player menu/Ride/Pause/HUD inspected, no startup Exception/Error/Crash matches. Evidence: %TEMP%/EchoMountain-HigherPop-Dec05 (final.xml/log, build.log, player.log).
- Next: physical feel review in C:/EchoMountainBuilds/V3-HigherPop-Dec05/EchoMountain.exe, left paused (PID 4432). LabRider.cs open in VS Code. Runtime unchanged after successful target-speed measurements; earlier source work/builds/records preserved and uncommitted.

### 2026-12-05 - Faster riding and more forgiving trick landings

- Changed: 1.15x gameplay speed preset through slope drive/resistance and reciprocal drag; pop, gravity in flight, spin rates and HUD conversion retained. Trick recovery expands with measured rotation, bounded at two revolutions, in both support evaluation and the tilted-collision gate. Severe crashes still bail and marginal trick landings use Recover scoring.
- Records: r6 uses a fresh book; older files remain intact, with sound/line preferences carried over. Prior ergonomic bindings and all existing working changes preserved.
- Checked: full graphical PlayMode 119/119 passed, zero failed/skipped. Matched slope measured +15.0% actual speed and both boards stopped under brake. Seeded 60-degree double-flip touchdown recovers/banks once; inverted/sideways/extreme impact cases still bail. Windows build exited 0 and exact-player menu/Ride/Pause/HUD inspected; no startup Exception/Error/Crash matches. Evidence: %TEMP%/EchoMountain-Speed-Landings-Dec05.
- Next: physical feel review in C:/EchoMountainBuilds/V3-Faster-Forgiving-Dec05/EchoMountain.exe, left paused (PID 28128). LabLandingRules.cs open in existing VS Code. No commit made; branch/base unchanged.

### 2026-12-05 - Ergonomic ride and air controls

- Changed: centralized state-resolved W/S flips, Q/E spins, J/L grabs and grounded-only S braking; HUD labels share the control layer and retain the navy/cyan keycap theme. Held rotation/grab combinations and existing controller bindings remain supported.
- Checked: source whitespace check, graphical focused PlayMode 54/54 and full regression 108/108 passed with zero failed/skipped. Windows build exited 0: C:/EchoMountainBuilds/V3-ErgonomicControls-Dec05/EchoMountain.exe. Exact-player HUD shows all eight labels, including ground brake, in the retained theme; mouse Ride/Pause checked. Evidence: %TEMP%/EchoMountain-Ergonomic-Dec05.
- Next: physical keyboard/gamepad feel review. New player left paused (PID 1348); previous player/build folders retained. LabRideControls.cs open in the existing VS Code window. Branch v3/asset-and-riding-refresh, base 6a0451a; changes uncommitted.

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


### 2026-12-04 - Menu refresh, settings and larger riders

- Changed: main menu keeps Echo Mountain, three primary buttons and tagline, with an equipped-rider stage on the right. Added settings, a three-second snowboard startup screen, Jason/Lucia gallery labels, manual board rotation, larger 1.40 m fitted riders and relaxed arms. Pause now offers Settings and Return to Main Menu. Larger crash support preserves the existing tucked-flip envelope.
- Checked: graphical full regression passed 81/81; final preview fix and menu checks passed 5/5. Initial standalone inspection caught URP render-request errors from OnGUI; moved previews to LateUpdate. Fresh r2 Windows build exited 0; equipped-rider main menu observed and inspected startup log has no exceptions. See docs/QA.md and %TEMP%/EchoMountain-Menus-Dec04.
- Next: physical menu/settings/gallery, loading-screen appearance, keyboard/gamepad riding feel, listening and three-run acceptance. Current player: C:/EchoMountainBuilds/V3-MenuRefresh-Dec04-r2/EchoMountain.exe (PID 8488 at handoff; verify before acting). Earlier folders preserved. Branch v3/asset-and-riding-refresh, HEAD 2ff69a0 plus working tree; no commit created.


### 2026-12-04 - Visible riders and rotating board preview

- Changed: corrected FBX scale compensation in CharacterModel fitting; added a spinning board preview above the gallery's right-column controls. It shares the ridden board graphics, shows both faces, runs while paused and releases its render target when closed.
- Checked: reproduced Zombie Male at about 4 cm tall, then inspected corrected ~1.06 m paused Toon/Soft captures. Graphical full suite passed 77/78 (preview update check failed); after preview fixes its focused check passed 1/1, including both face updates, paused rotation and cleanup. All 45 model size/pose checks and corrected crash-clearance check passed in the broader run. Evidence: `%TEMP%/EchoMountain-Gallery-Dec04` and docs/QA.md.
- Next: final Windows player `C:/EchoMountainBuilds/V3-Gallery-Dec04-r2/EchoMountain.exe` built successfully (return code 0) and was launched for review. Preserve existing players and working changes. Physical keyboard/gallery acceptance remains pending.
### 2026-12-04 - Landing continuation candidate

- Changed: preserved the existing landing fix and all other working changes; produced `C:/EchoMountainBuilds/V3-Landing-Dec04-r2/EchoMountain.exe` from the working tree on `v3/asset-and-riding-refresh`, HEAD `2ff69a0`. No runtime edits in this continuation.
- Checked: fresh Unity 6000.3.28f1 PlayMode run passed 75/75; Windows build succeeded (return code 0). Player started and initialized graphics/input, with no inspected startup exception. Capture returned the wrong window, so rendered playtesting is unverified. See `docs/QA.md` and `%TEMP%/EchoMountain-Landing-Continuation-Dec04`.
- Next: review the r2 player on the original High Traverse frontflip line: steer after landing, judge the crouch/recovery, deliberately bail and inspect terrain clearance, then reset. Physical keyboard/gamepad and three-run freeze remain pending. Player PID 30124 was left open at handoff; verify the process before acting. Prior player folders are preserved.
### 2026-12-04 - Astra landing pass

- Changed: aligned downhill impacts can recover with a brief crouch and modest speed loss. Steep impacts use collision contacts with or without flip input. A body collider supports the rider while tilted or recovering in Sunset Basin.
- Checked: 75/75 Unity PlayMode cases passed, including steering and a single score after a frontflip on the High Traverse roller and a separate inverted crash. Evidence is in docs/QA.md.
- Next: physical review of steering on the original line, recovery feel, and visible terrain clearance before demo acceptance.

## V3 Sol pass (2026-12-04)

Low speed carving, rider fitting, camera aim, and gallery updates are in the working tree. The previous Windows players are the comparison builds. Latest source still needs hands-on Sunset Basin review for rider motion, camera readability, menus, and the reported post-frontflip lock. The next pass covers landing, bails, and crash clipping. See [QA](QA.md) and [handoff](HANDOFF.md).

## V3 continuation — 2026-12-03

Candidate source is `5791d50c3e09a69aa33a09e9a01d5596bf2ac301` on `v3/asset-and-riding-refresh`. **70/70 PlayMode tests pass** after the closer camera change (5.2 m back / 2.4 m high). All three riders were inspected through carving, jumps, grabs and landings in both scenes and shader styles. Character prefabs, Toon materials and spline references are promoted. Unity pruned 607 unused Nature/Winter files with zero unresolved active GUIDs. The fresh Windows x64 player at `C:/EchoMountainBuilds/V3-Dec7-Candidate/EchoMountain.exe` built successfully and cold-launched into Sunset Basin. **Three physical keyboard runs are pending**; this is not yet a frozen demo. Installed versions remain Cinemachine 3.1.8, Splines 2.9.2 and Toon Shader 0.16.1-preview.

V3 is on **v3/asset-and-riding-refresh**, branched from **0734794**. December 7 will use Sunset Basin Free Roam. The unchanged baseline passed **66/66** PlayMode tests and Diego confirmed its Windows keyboard riding loop. The one-scene V3 build passed **67/67**, opened directly into High Traverse, and Diego confirmed pause, drop-in selection and reset. Its comparison player is `Builds/V3-SunsetBasin-20261203/EchoMountain.exe`. The first scenery pass applied one Quaternius pine and three snow-covered rocks without changing collision. The corrected build is `Builds/V3-HighTraverse-Scenery-r2-20261203/EchoMountain.exe` and passed **67/67**. The Quaternius rider imported in isolated QA and awaits a mounted test. See [QA](QA.md), the [handoff](HANDOFF.md) and the [V3 roadmap](../PLANS.md).

## Review 2 account extension — 2026-11-26

On `experiment/carve-brake-r3`, issue [#2](https://github.com/dlg309/EchoMountainGame/issues/2) tracks an optional local HTTPS account prototype. The Unity Results flow now snapshots a completed attempt ID, distance, score and trick summary; `AccountPanel` offers register, login, explicit private save, history, bests, display-name update and logout. The ASP.NET Core/SQLite service owns account and run data and filters every private read by the verified session owner. Existing offline local records, riding systems and Free Roam remain in place. Backend tests passed 3/3; isolated Unity 6000.3.28f1 PlayMode tests passed 66/66 against final source. The Windows build succeeded and was copied to `Builds/Review2-Accounts`; its menu rendered and startup log showed no inspected errors. Desktop input injection did not interact with the menu, so the account journey is unverified. See `docs/QA.md` for exact commands and limits.

Next: test a real keyboard account journey with a trusted local HTTPS certificate and verify account persistence after restart. Public deployment needs hosting/provider, consent/deletion, backup/restore and a same-stream Unity security patch decision. Scores are private client-reported results, not validated rankings.

## Windows performance QA — 2026-11-25

On `experiment/carve-brake-r3` at `eac7c06`, an isolated copy at `%TEMP%/EchoMountain-SunsetBasin-QA-20261123` produced source-matched release-style and development Windows players with QA-only ride instrumentation. The normal player, source scenes, GUIDs, and main Unity project lock remain untouched. Three 61-second 1080p riding runs each for Pine, Summit, and Free Roam are in `Logs/Performance-QA` and summarized in `docs/QA.md`. Average frame time met the capped 16.67 ms target, but P95 was 18.05–18.45 ms and a focused Switchyard approach/runout reached 96.18 ms. A development pass completed ten customization/retry/scene cycles and ten replays with no growing Unity allocated-memory trend, but with frequent Gen 0 collections. A 35-second 30/60/120 comparison matched landing/reset counts yet diverged by about 5.3 m between 30 and 60 FPS; 120 cap delivered about 105 FPS. Next: reproduce and profile the Switchyard hitch, reduce riding HUD allocations, and fix or isolate render-cadence input differences with a fixed-tick trace. The exact previously built customization executable was not directly measured because desktop input automation could not start its ride; all numbers are from an instrumented source-matched rebuild.

## Rider customization — 2026-11-25

The current branch includes saved jacket, pants, helmet, and goggle colors plus independent topside and underside snowboard graphics and matching binding colors. A new Customize button opens choices from the main menu. The four modes use the same cosmetic save, while the existing riding mesh, collider, physics, and camera remain in place. The final focused tests passed 2/2 and the full PlayMode suite passed 65/65 in Unity. The Windows build succeeded and opened at `Builds/EchoMountain-Customization/EchoMountain.exe`. Actual menu interaction and riding visuals still need a hands-on check. See [QA](QA.md).

## Glacier Pass drop-in — 2026-11-25

On `experiment/carve-brake-r3` from `d233726`, Pine and Summit have a steeper 60 m opening. Both reached 23.64 km/h after five seconds, up from 10.87 km/h. All 63 PlayMode tests passed. The updated geometry starts a new descent record book and carries forward earlier preferences and same-rules Jump Practice results. The Windows playtest is at `Builds/GlacierPass-FasterDropIn/EchoMountain.exe`. See [QA](QA.md).

## Riding parity — 2026-11-25

On `experiment/carve-brake-r3` from `204e0a0`, Pine, Summit, and Jump Practice now use the Free Roam snow recovery thresholds. Matched regular and switch rides reproduced Free Roam braking distance, jump height, and landing timing. All 62 PlayMode tests passed on the full rerun. The Windows build succeeded at `Builds/EchoMountain-RidingParity/EchoMountain.exe`. See [QA](QA.md).

## Riding presentation — 2026-11-24

On `experiment/carve-brake-r3` from `3e58735`, added heel/toe braking poses, quieter arm movement, smoother chase aiming, a shared rider/deck, and 15% riding HUD backgrounds. The 6 and 16 m/s High Traverse fixtures matched r5 turn timing and exit speed, with about 70% smaller peak view yaw steps at edge changes. Braking distance also matched r5. All 56 PlayMode tests passed. The Windows build succeeded at `Builds/SunsetBasin-RidePolish/EchoMountain.exe`. The next hands-on check is the camera and brake animation through linked High Traverse turns. See [QA](QA.md).

## Linked turns — 2026-11-23

The r5 tuning is in the selected project. The High Traverse baseline passed 3/3. The first r5 PlayMode run passed 55/55 and showed earlier edge changes and improved speed retention at 6 and 16 m/s. The final run passed 55/55 with the improved camera look-ahead. The Windows build is at `Builds/SunsetBasin-Carving/EchoMountain.exe`. Starter Kit activation blocked the direct comparison.

## Riding and park update — 2026-11-23

The riding and park specs were updated before implementation. The new deck sits at the physics collider, the r4 carve and flip code is in place, and Sunset Basin has solid grind surfaces. The first Unity run passed 52/53. The thin-wall camera check missed its limit by 3.8 mm. The camera sweep radius increased by 1 cm. All 53 PlayMode tests then passed. The Windows build is at `Builds/SunsetBasin-Riding/EchoMountain.exe`. A visible Windows capture confirmed the transparent HUD. Direct comparison with the Starter Kit and hands-on riding remain open.

## Sunset Basin Free Roam — 2026-11-23

On `experiment/carve-brake-r3` at starting commit `3b55431`, the selected project now contains the Sunset Basin scene, terrain, three drop-ins, marked jumps and rails, and a Free Roam main-menu entry. Unity 6000.3.28f1 generated the assets in `%TEMP%/EchoMountain-SunsetBasin-QA-20261123`. Focused PlayMode tests passed 4/4. The full graphical run passed 48/48, including both existing routes and the capture fixture. The Windows x64 build succeeded and initialized graphics, physics, and input from `Builds/SunsetBasin/EchoMountain.exe`. Hands-on traversal and profiling remain open. The older rider redesign worktree is separate.

## Wide Board v7 — 2026-11-23

The snowboard deck now measures 0.3048 m (12 inches) at the waist in PlayMode. It retains the twin-tip profile, and grab targets match the wider deck. The Windows player at `Builds/StarterRedesign-WideBoard-v7/EchoMountain.exe` is open in the foreground (PID 10120). Four focused tests passed, the Windows build succeeded, and its close view was inspected. Hands-on riding remains open.

## Floor Recovery v6 relaunch — 2026-11-23

Relaunched the latest Windows playtest, `Builds/StarterRedesign-FloorRecovery-v6/EchoMountain.exe`, and brought its responsive Glacier Pass window to the foreground (PID 19480). Hands-on testing is ready.

## Snow recovery v6 — 2026-11-23

The Starter run now checks the actual snow collider and restarts from the run start if the rider ends up upside down at snow level or the board body sinks below the surface. Upright travel and airborne rotation passed the targeted test. Full PlayMode suite passed 45/45, including both routes. The new Windows player at `Builds/StarterRedesign-FloorRecovery-v6/EchoMountain.exe` is open (PID 29808 at launch). Hands-on reproduction in the standalone build remains open.

## Twin-tip snowboard v5 — 2026-11-23

Snowboard v5 replaces the Starter board cube with a 24 mm deck, rounded raised tips, and a narrow waist. The visual rig and grab targets follow the new deck. The original physics collider and board body settings are retained. Focused tests passed 3/3, the Windows build succeeded, and three player captures were checked. Latest playtest is open at `Builds/StarterRedesign-Snowboard-v5/EchoMountain.exe` (PID 13140 at launch). Full hands-on riding remains open.

## Slim rider v4 — 2026-11-23

Slim Rider v4 removes the backpack, orange straps, hood emblem, and protruding thigh panels, and reduces jacket and limb thickness by 13–14%. The Windows player at `Builds/StarterRedesign-SlimRider-v4/EchoMountain.exe` in the selected repository is open (PID 20620 at launch). Unity focused tests passed 3/3, the build succeeded, and two close views were checked. Full run and visual checks in motion remain open.

## Skinned rider playtest launch — 2026-11-23

The latest local Windows playtest, `Builds/StarterRedesign-SkinnedRider-v3/EchoMountain.exe`, is open and responsive (PID 11248). It was built from the isolated `redesign/starter-r2` source at `4f432db`. Hands-on testing is ready. See QA for the launch command and observed startup.

## Player running — 2026-11-19 14:45 EST

The current r3 Windows build, `Builds/GlacierPass-Carve-r3/EchoMountain.exe`, was launched windowed from `experiment/carve-brake-r3` at `fa9b608`. PID 26092 showed a responsive `Echo Mountain - Glacier Pass` window; graphics and input initialized in the startup log. It is left open for hands-on review. No new tests or build were run, and gameplay/record reopening remain unverified. The pre-existing untracked `Assets/Resources/GDKEditionAutoGen*` remains untouched. Next: play Pine and Summit and report handling, landing, UI, and saved-record reopen behavior; see QA and the r3 gate below.

## Isolated carving experiment r3 — 2026-11-18

Review branch `experiment/carve-brake-r3` from `94b91e6`; work and Unity verification took place in `%TEMP%/EchoMountain3D-CarveBrake-20261118-94b91e6`. Unmodified R2 passed 41/41 PlayMode tests. The reference Windows executable ran and showed downhill motion, chase camera, terrain and spray; brief key taps did not establish controlled turning/braking/landing behavior. Its Unity 2020.2.1f1 assembly metadata suggested smoothing, edge friction and landing/camera helpers, used only as behavioral context. Echo R2's menu rendered, while Windows automation could not reliably start its run; prior Pine/Summit/control/score/replay passes remain user observations.

Final change only trims supported yaw authority above 8 m/s, reaching 0.68 of R2 by 16 m/s. At 16 m/s the controlled first turn fell from 10.77°/0.678 rad/s to 7.35°/0.464 rad/s; low-speed response, full contact, and braking distance remained effectively unchanged. A planar-brake trial showed no benefit and was discarded. Landing rules, camera, surface zones, scenes, scoring and replay code are unchanged. Motion rules use a new r3 record filename; r1/r2 files stay separate and unmigrated. New r3 preferences start at defaults. Final isolated PlayMode suite **43/43 passed**, Windows build **succeeded**, and `Builds/GlacierPass-Carve-r3/EchoMountain.exe` launched to a visible menu with graphics/input initialized. Actual r3 route play, physical feel, records after reopening, visual/HUD quality and performance remain unverified. R2 executable and scene hashes were preserved; pre-existing untracked `Assets/Resources/GDKEditionAutoGen*` was not touched. See QA for exact commands, metrics and manual gate. Do not proceed to landing/camera or surfaces until the handling playtest is accepted.

## Controls, bail, UI and polish slice — 2026-11-18

Selected project `C:/Users/diego/OneDrive/Documents/EchoMountainGame`, `main` at starting commit `580aff9`. Main Unity 6000.3.28f1 editor was open at discovery; its lock was not touched. At final inspection no Unity process or project lock was present; this task did not close the editor. Pre-existing untracked `Assets/Resources/GDKEditionAutoGen*` was preserved. Implemented in a separate `%TEMP%/EchoMountain3D-ControlsPolish-20261118` copy and transferred only tested source, tests, and a new scene with its `.meta`. Original `GlacierPass.unity` hash/GUID remain unchanged. Ground steering now ramps and damps yaw, supported braking reduces turn authority slightly, and recoverable spin landings are less strict while severe sideways/impact bails remain. Pause offers Resume, Restart Run, and Return to Main Menu; HUD colors/buttons align more closely with the course UI. `GlacierPassPolished.unity` adjusts light/fog/ambient and adds non-colliding route beacons. No surface map was added.

Unity created the polished scene (exit 0); full PlayMode regression ultimately passed **41/41** (exit 0); the final Windows build succeeded (exit 0) at `Builds/GlacierPass-Polished-r2/EchoMountain.exe`. One earlier 40-case run had a marginal camera obstruction failure (4.7 mm below its threshold); focused camera 2/2 and full 40/40 reruns passed, then the r2 full 41/41 passed. A static QA camera render shows readable blue/orange route markers, snow lanes, firs and ridges, but a simple flat art style remains. A pre-r2 polished player launched and logged graphics/input initialization, but Windows capture returned an unrelated browser image, so no new human visual/feel or pause-button pass is claimed. The final r2 build has not been manually launched. The user's earlier Pine/Summit/menu/score/replay passes and steering/bail/polish/persistence failures are reported findings, not new verification. Existing `runs-v1.json` remained hash-identical after the smoke attempt. New handling rules use `rulesVersion=2` and a separate `runs-glacier-pass-c1-r2.json`; reported persistence after reopen is still unresolved. See QA for commands and manual checklist. Next: user playtest final r2 build; surface zones remain deferred.

## Baseline gate — 2026-11-17

On clean source `d399011` plus the existing documentation edits, a fresh isolated Unity 6000.3.28f1 copy passed 39/39 PlayMode tests (exit 0) and built a Windows x64 player (exit 0). The player launched, was responsive, and logged graphics/input initialization. Windows Computer Use failed to activate/capture the game window reliably, so corrected menus, physical movement, both routes, replay UI, and standalone record persistence remain manually unverified. The existing user `runs-v1.json` hash was unchanged. No gameplay script, scene or GUID changed. **NO-GO for enabling surface zones** until the corrected Windows interaction gate can be observed and separate record-version storage is implemented/tested. Exact commands/results: `docs/QA.md`; compatibility design: `docs/PLAN.md`. No editor or task player remains running.

## Planning review — 2026-11-17

Selected project is `C:/Users/diego/OneDrive/Documents/EchoMountainGame`, `main` at `d399011` (one local commit ahead of `origin/main` before this documentation edit). Working tree was clean at audit; no Unity editor process was observed. Project records 6000.3.28f1 and URP 17.3.0. `docs/PLAN.md` is the proposed MVP audit and prioritized slice plan for user review; gameplay code, scenes, and GUIDs were not changed. The previously pending corrected Windows build now has an existing local `Builds/GlacierPass-MenuFixed/EchoMountain.exe`; its isolated `menu-build.log` reports success/return code 0. No new Unity test/build/gameplay was run this turn. Next after review: verify corrected player UI, physical input, finish/retry and persistence; then implement visible surface zones with record-version isolation. See `docs/QA.md` for exact audit commands and limits.

## Menu input correction in progress, 2026-11-13

Found a concrete runtime-menu defect: `activeInputHandler: 1` enables only new input, while the current menus use IMGUI. Unity's Input System documentation states runtime OnGUI receives no input events in that configuration. Changed only this setting to Both (2), added a regression requiring both backends, and a build guard. Previous Windows menu click failures must not be attributed solely to automation. Keyboard injection/hardware response remains a separate unverified question.

The pre-correction `verified-build.log` completed exit 0 but that executable retains the menu defect and is not the delivery candidate. Full 39-case `menu-regression.xml` / `.log` passed, exit 0. The corrected Windows build is running to `<QA>/Builds/GlacierPass-MenuFixed`, log `menu-build.log`. Check its result, copy without overwrite, and verify actual menu buttons/replay/retry/persistence. Task-owned old player PID 20164 has been stopped. No existing scene or user work was overwritten.


## Current checkpoint, 2026-11-13

Repository: `C:/Users/diego/OneDrive/Documents/EchoMountainGame`, branch `main`. Foundation checkpoint `96efc3d` passed 36/36 tests and produced `Builds/GlacierPass-Foundation/EchoMountain.exe`. Its runtime DLL matches the QA build; startup and menu rendering were observed. The task-launched player PID 20164 may remain open. Automated UI click/Enter had no observed effect; physical playtest feedback is pending. No editor lock or existing scene/GUID was modified.

The opt-in surface response now passed the full 38/38 suite (`surface.xml`) plus the updated 2/2 focused surface/braking suite (`surface-braking.xml`), exit 0 for both. The isolated QA project remains `%TEMP%/EchoMountain3D-Resume-20261112`. Packed preserves the current behavior; powder/ice alter grip, rolling and braking only while supported. Reset clears the surface display; flight ignores surface forces. These are prototype ratios. Existing scenes are unchanged and have NO powder/ice zones enabled.

A fresh final Windows build is running (`verified-build.log`, PID 14552 at launch), output `<QA>/Builds/GlacierPass-20261113/EchoMountain.exe`. Inspect actual process/result before another Unity launch. Next: verify/copy/launch that build, update README and checkpoint. Then continue the earliest incomplete M1/M2 standalone/hardware and settings gates; next independent surface work is visible authored zones, boundary-flight tests, and versioned record comparability before changing the course. Ghosts/session markers, rails/pipe, final art and performance acceptance remain incomplete. Do not claim the game is finished.

## Current integrated checkpoint, 2026-11-11

The remote branch added local route records, bounded in-memory replay, and snow spray. This checkout added continuous-grab, finish-after-landing, and retryable-build fixes, plus the snowboard research blueprint. The combined source passed 32/32 Unity 6000.3.28f1 PlayMode tests in the isolated QA project. A fresh Windows x64 build succeeded and its player launched responsively with Direct3D 11 and Input System initialization and no inspected startup errors. The current build is `Builds/GlacierPass-Integrated/EchoMountain.exe`; the complete ZIP is in the Codex task `outputs` folder. See `docs/QA.md` and `agent-context/01-GAME-IDEAS.md`. Physical controller input, listening, save/restart in the standalone player, and a visual replay playtest remain open.

## Current resume — 2026-11-09 20:35 EST (Windows verification in progress)

The current repository is `C:\Users\diego\EchoMountainGame`, branch `main`, resumed clean at `5ee28f3`. This section supersedes the historical location and process information below. No editor or player was running at resume; no lock was forced. Unity 6000.3.28f1, URP 17.3.0, Input System 1.20.1 and the existing scene GUIDs were retained.

Reproduced the stable baseline in the actual closed project: 22/22 PlayMode tests passed; `Logs/Resume-20261109/baseline.xml` and `baseline.log` contain the evidence, including Unity's test-run exit code 0. This machine is Ryzen 5 5600X / RTX 3060 / approximately 32 GiB RAM, different from the prior recorded laptop. Ignored caches and earlier Builds are absent in this workspace; do not claim the older executable was relaunched.

Local records/settings checkpoint is `7be5d0a` (28/28 tests), snapshot replay is `375e1fe` (30/30). Basic bounded contact/landing snow spray and the owned URP material now also passed the complete 30/30 suite, process exit 0 (`slice-final.xml`, `slice-final.log`). Summit's virtual gamepad replay exit stayed on Results, and both routes emitted <=160 cosmetic particles with cleanup outside Riding. Replay is memory-only for the current attempt, capped at 180 seconds / 3602 frames; audio/particles are suppressed in playback.

Unity batch PID 28200 is building the fresh Windows player via `LabBuild.BuildWindowsMountain`; inspect actual process and `Logs/Resume-20261109/windows-build.log` before another Unity launch. Output is `Builds/GlacierPass-Replay/EchoMountain.exe`, preserving earlier build paths. Import/build caused unrelated template/URP settings serialization; compare against the clean starting tree and restore only these generated changes after the process exits. Next: check build exit/artifacts, launch and verify actual save/replay/retry/restart, update evidence and checkpoint. Physical hardware, listening, persistent replay/ghosts and remaining M1/M2 review remain open; no milestone gate was silently marked complete.

## 2026-11-11 checkpoint

The latest debugged Glacier Pass source has a continuous grab-hold rule and finishes only after the board lands. Unity 6000.3.28f1 passed 24/24 PlayMode tests in an isolated copy. The failed-build retry path was reproduced and repaired, and the rebuilt Windows player launched without inspected startup errors. `Builds/GlacierPass-Debugged` contains the current player; the complete ZIP is in the Codex task `outputs` folder. Research and a terrain-response implementation blueprint are in `agent-context/01-GAME-IDEAS.md`. ICM toolkit tests pass 13/13. Manual physical input, sound, terrain feel, persistent records, ghost, and replay remain open.

Checkpoint: 2026-11-06 19:29 EST (partial foundation).

- Repository: `C:\Users\diego\OneDrive\Documents\EchoMountainGame`, branch `main`, base commit `fcb144a` (brief was committed externally during initial inspection). Origin is `dlg309/EchoMountainGame`.
- Unity project: **not found in the selected workspace**. No `Assets`, `Packages/manifest.json`, `Packages/packages-lock.json`, or `ProjectSettings/ProjectVersion.txt` was found there. User asked for the actual folder path.
- Running editor: 6000.6.8f1, project `C:\Users\diego\Setup Guide In-Editor Tutorial`; this is a separate project and must be left intact. Installed: 6000.3.28f1 and 6000.6.8f1; 6000.3.28f1 contains Windows standalone support files. Activation for the intended project is unverified.
- Completed: read entire brief; checked applicable ancestor instructions (none existed), workspace, Git, installation, machine specs and selected primary security advisory. Copied brief and established living records and ignore rules. No Unity project, scenes, scripts or build created.
- Active: M0, blocked on actual project path; M1 physics lab has not started. Exact next action: inspect the folder provided by the user for project markers, nested instructions, Git status, editor lock, existing assets, version and URP; reconcile its location with this repository before edits. Then establish Unity compile/test/build entry points and start M1.
- Verification: discovery commands only. No Unity compilation, test, gameplay, performance or build has been run.
- Working tree at checkpoint: task documentation/ignore files newly created; consult `git status --short --branch` for current truth. No task processes or builds running. No pending editor save action requested; do not close the tutorial.

## Update 2026-11-06 19:33 EST

The user selected this repository as the intended Unity project root. Seeded it with Unity's locally installed 3D cross-platform URP template (no overwrite). Manifest contains URP 17.0.1; packages, project version and imported assets remain unverified. 6000.3.28f1 batch import failed before import: `No valid Unity Editor license found`, Unity log says return code 198. Asked user to activate in Unity Hub. The earlier project-location blocker is resolved; license activation is now the immediate blocker for compiling, running tests and builds. Next: retry import once activation is confirmed, inspect actual version, resolve packages, and implement/validate the physics lab. No Unity task process is running. Template files and documentation are WIP pending checkpoint; inspect Git for current state.

## Update 2026-11-06 19:34 EST — physics-lab WIP

Created uncompiled, untested starter scripts under `Assets/EchoMountain`: a diagnostic rigidbody rider with multiple probes, limited lateral grip, braking, steering, buffered pop, reset, simple landing alignment display and overlay; a camera; an explicit one-time lab scene generator; and a draft flat-support/reset PlayMode test. The scene has not been generated. No editor-created `.meta` files exist for these new folders/files yet; let Unity generate them after activation and commit them with the verified assets. None of M1's physics, controls, switch, tests or gameplay is verified. The generator does not add its scene to build settings. Template checkpoint is `311df29`; inspect HEAD for the newer WIP checkpoint and current Git status. Unity import remains blocked on activation, and no task process is running. Next: after activation, run the 6000.3.28f1 import and repair compile/package failures, generate the owned lab without overwriting a scene, run PlayMode tests, observe gameplay, add reproducible build/test tooling and iterate against `docs/PHYSICS_LAB.md`.

## Update 2026-11-06 19:43 EST — license still blocks import

The user reported a Unity Student license. Hub displays it as activated; a fresh 6000.3.28f1 batch attempt returned 198 and `No valid Unity Editor license found`. Registered this repository in Hub and chose 6000.3.28f1; the Hub-launched editor showed the same license error before import. Closed only that failed editor, left the tutorial open, refreshed Hub licenses, and repeated batch import: same error 198. No task editor process remains; no `ProjectVersion.txt` was generated. Asked the user to save the tutorial as needed and sign out/in to Hub before retrying; this is a troubleshooting step, not an established diagnosis. Do not record license credentials or modify license files. Added an uncompiled Windows lab build menu that refuses to overwrite an existing build directory. Latest committed code before this update was `1581b15`; inspect Git for the subsequent checkpoint. Next: retry import after the user finishes the Hub action; then generate the lab, compile, test and inspect it. No build/test/gameplay has been verified.

## Resume 2026-11-08 17:40 EST

Branch `main`, clean at start, HEAD `bb2b9c9` (also observed at origin). Existing 6000.3.28f1 editor PID 21020 has this project open. Initial process inspection incorrectly matched only quoted project paths and missed this existing editor; an attempted batch launch against the locked project returned exit 1 without importing. No lock was removed and the running editor was not stopped. Follow-up inspection found the editor via its unquoted project path. Its log shows license processing progressed to package resolution and an initial asset refresh, unlike the earlier exit 198; successful completion and compilation are not yet confirmed. Unity modified `Packages/manifest.json` during initialization and reported package updates including URP 17.3.0 and Input System 1.20.1; preserve and review this change and its eventual lockfile. As of this checkpoint `ProjectSettings/ProjectVersion.txt` and new lab `.meta` files are absent. Editor and package manager processes remain running; the editor log last changed 17:38:10, package manager has been consuming CPU. Unity window activation failed twice in the computer-use helper; do not force-close the editor. Next: monitor ongoing import and inspect the editor once available; repair compilation, generate the scene, run tests and observe gameplay without starting a second editor on this project.

## Resume checkpoint 2026-11-08 17:49 EST

Unity 6000.3.28f1 completed first project load and script compilation (Tundra success, initial compilation 212.6 s); `ProjectVersion.txt` now records 6000.3.28f1 and Unity created `.meta` files for the lab. Unity resolved URP 17.3.0, Input System 1.20.1 and Test Framework 1.6.0; manifest, lockfile and URP settings were changed during initialization and are not yet checkpointed. The GUI editor is PID 21020 and remains open. Computer-use window activation failed twice with `failed to activate captured window`, so no gameplay was observed. To avoid its lock and preserve its unsaved scene, a separate copy was created at `%TEMP%\EchoMountain3D_QA_20261108` with its own Library. Batch editor PID 18444 was launched there to run `EchoMountain.EditorTools.PhysicsLabBuilder.CreateLab`; shell session 33250 waits for it. Do not start another Unity process on either copy while locked. Check that session and its `create-lab.log`, generated scene, actual result, and any compiler errors; then test and build the copy, and transfer only verified owned assets back while retaining their generated GUIDs. The main project's editor still needs in-editor visual verification. No test/build/gameplay result yet.

## Checkpoint 2026-11-08 17:55 EST

Unity 6000.3.28f1 successfully imported and compiled the main project. In `%TEMP%\EchoMountain3D_QA_20261108`, with an independent Library, the lab generator completed exit 0; its new scene and metadata were copied to `Assets/EchoMountain/Scenes` without overwriting, and rider/camera GUID references matched. One isolated PlayMode test passed (flat support and reset; see `docs/QA.md`). Main editor PID 21020 remains open; its window could not be activated by the computer-use helper. Isolated Windows development build is running via shell session 44291; inspect its process/log/output before retrying. No visible gameplay, build success, frame-rate test or broader M1 acceptance is established. Unity-generated project files and metadata are being checkpointed; inspect current Git status and preserve `.vsconfig` if present. Next: check build, launch and inspect the lab where possible, test slope/turn/brake/jump/landing and repair failures. Do not start another process on an already open project.

## Checkpoint 2026-11-08 18:01 EST

The isolated Windows development build completed successfully with exit 0. Copied the complete build directory without overwrite to `Builds/PhysicsLab`; launched `EchoMountainLab.exe` as PID 28712, observed it remain responsive and initialize Direct3D 11/PhysX/input, with no exception lines in the startup log at inspection. The computer-use helper failed twice with `failed to activate captured window`, so the actual display and gameplay have not been inspected. The user was asked for optional observation. Added a second slope-acceleration PlayMode test in the isolated QA copy only; shell session 64500 is running it, currently importing packages. Check its result and repair any failure before transferring the test or related changes into the main project. Main Unity PID 21020 and player PID 28712 were running at checkpoint. `Builds/` and logs are ignored; do not overwrite the build. Existing `.vsconfig` remains untracked and preserved. Last checkpoint before this update: `3d87d74`.

## Checkpoint 2026-11-08 18:05 EST — contact repair

User tested the first Windows lab build and reported the board did not visibly move, Space and brake did not work, and reset worked. An isolated 15-degree slope PlayMode test reproduced near-zero downhill displacement (-0.00053 m after 150 fixed ticks; required >2 m). Inspection found probes could hit the rider's own collider before the ground, and the default collider friction could prevent sliding. In the isolated copy, changed the rider to use a zero-friction board material and explicit limited resistance, and to select the nearest non-self ground hit from an unordered nonallocating probe buffer (full buffer fails closed). Added tests for slope acceleration and a supported pop. Unity 6000.3.28f1 PlayMode suite passed 3/3 (flat support/reset, slope acceleration, grounded pop); copied those two validated source files to the main project, retaining metadata. This does not prove physical keyboard input, braking, turning, realistic landing or observed gameplay. A virtual-keyboard brake/Space test exists only in the isolated copy and is running in shell session 37171. Original Windows build is outdated and still contains the reported faults; do not present it as fixed. Main editor and old player may still be open. Unity/user changes to manifest, lockfile, ShaderGraph settings, `.vsconfig` and `Assets/Resources/` are unrelated to this repair and remain unstaged/preserved. Next: inspect keyboard test, repair failures, transfer verified tests, build to a new path without overwriting the old build, and request player verification.

## Checkpoint 2026-11-08 18:09 EST — simulated keyboard checks

The isolated PlayMode suite now passes 4/4: flat support/reset, slope acceleration, supported direct pop, and a virtual-keyboard check of S braking and Space pop. The latter initially failed because the hidden test editor lost keyboard focus; the test temporarily sets Input System background and editor routing options, restores them afterward, and queues virtual key events. Its first Space attempt also consumed the transient key press with an extra manual input update; removing that extra update made the test pass. These tests do not prove physical keyboard behavior, camera presentation, or real-device compatibility. Copied the tested runtime diagnostic property and test files into the main project. The initial faulty build was archived in the QA copy and a repaired Windows development build is running in shell session 42680; main `Builds/PhysicsLab` remains the old faulty build and must not be overwritten. Main editor and initial player may still be running. Preserve unrelated package/ShaderGraph/Resources/.vsconfig changes. Next: verify build exit/log/artifacts, copy the complete build to a fresh `Builds/PhysicsLab-Repaired` folder, request a real gameplay check, and continue M1 turn/landing testing.

## Checkpoint 2026-11-08 18:15 EST — repaired build still fails user inspection

The repaired build completed exit 0 in the QA copy, was copied without overwrite to `Builds/PhysicsLab-Repaired`, and launched as PID 15708. Its startup log showed no exception lines. The user then reported that movement, turning, braking, jumping and reset still did not work in the new window; do not claim the repair solved real gameplay. Asked whether the `PHYSICS LAB` overlay and speed/contact values appear. An isolated simulated D steering test passed, bringing the simple-fixture PlayMode suite to 5/5, but this does not overturn the user's observation. A sixth PlayMode test loading the actual generated scene and checking downhill movement and virtual Space is running in QA shell session 70593; it is not yet copied to the main project. Check results, investigate scene/camera/input and physical device focus, then fix/rebuild into a fresh folder. The previous test copy's source includes extra tests not yet checkpointed. Main editor and both player processes may still be open; do not kill them or remove locks. Preserve unrelated working-tree package/settings changes.

## Checkpoint 2026-11-08 18:21 EST — user confirms repaired player

After initially reporting the repaired window did not respond, the user subsequently reported "it works now" and supplied a screenshot of the lab. The screenshot shows the diagnostic overlay reporting 48.1 km/h and contact, a small low-contrast board on a plain grey surface, and tall walls. This supports improving visibility; it does not prove every individual control or M1 acceptance. In the isolated QA copy, corrected scene-test asynchronous loading and teardown, then the 6/6 PlayMode suite passed, including simulated controls and a test that loads the actual lab scene and checks downhill movement and Space. Added colored markers/materials and a non-colliding capsule rider placeholder in the isolated copy and adjusted its camera; the one-time rider authoring command is running in session 35615. These presentation changes have not yet been tested or transferred. Next: wait for that command, rerun all tests in the copy, transfer only task-owned verified files while preserving scene GUIDs and user edits, and build to a new location. The previous build remains `Builds/PhysicsLab-Repaired`; its gameplay works per user but its readability is poor. Preserve unrelated package/settings/Resources/.vsconfig changes and open sessions.

## Checkpoint 2026-11-08 18:27 EST — readable lab scene

User reported the repaired player now works; supplied screenshot revealed low visual contrast. In the isolated copy, built a separate task-owned `PhysicsLabReadable.unity` with a closer camera, URP/Lit board/snow/marker colors, 20 non-colliding slope markers and a non-colliding capsule rider placeholder. The original `PhysicsLab.unity` is preserved. Unity generated all assets/meta; material GUID references were checked. Six isolated PlayMode tests passed including the new scene, virtual steering/brake/Space, flat support/reset, slope acceleration and direct pop. Transferred the tested new scene, materials, editor tool, camera, test suite and build entry changes to the main project after confirming no conflicting task-owned edits. The Windows rebuild using the readable scene is running in shell session 5096 in the isolated copy. Check completion before copying to a fresh `Builds/PhysicsLab-Readable` directory. Actual user review of this new presentation and broader M1 handling/landing checks remain pending. Main Unity editor and prior players may be open. Preserve unrelated manifest/lockfile/ShaderGraph, `.vsconfig`, and `Assets/Resources` changes.

## Checkpoint 2026-11-08 18:29 EST — readable build launched

The separate readable lab Windows development build completed with exit 0, was copied without overwrite to `Builds/PhysicsLab-Readable/EchoMountainLab.exe`, and launched as PID 24012. Process responded and displayed window title `Echo Mountain Physics Lab - Markers`; its startup log showed Direct3D 11/PhysX/input initialization and no exception lines at inspection. Awaiting user review of this version. The earlier repaired build remains at `Builds/PhysicsLab-Repaired`. M0 is complete; M1 remains partial, especially robust ground/landing detection, camera and edge cases. Tests: 6/6 isolated PlayMode passed against the readable scene with simulated input; real controls were reported working by the user in the previous build, without a detailed acceptance pass. Main editor and other players may still be open; no locks removed. Preserve unrelated unstaged changes (`Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/ShaderGraphSettings.asset`, `.vsconfig`, `Assets/Resources/`). Continue with measurable landing/contact validation and user feedback.

## Checkpoint 2026-11-08 18:35 EST — HUD request and landing work

The user requested a more readable speedometer-style speed display and controls, with other physics values in a themed side panel instead of the current top-left overlay. This is active work and not yet implemented. In the isolated QA copy, a pure `LabLandingRules` draft passed its first rule test (7/7 suite); then experimental contact/landing integration and an additional anti-phantom-contact test were added and are running in session 85888. These latest changes are QA-only and may fail; do not claim integrated landings. The first draft rules and test were copied to the main working tree but are not yet committed. The readable Windows player remains at `Builds/PhysicsLab-Readable`; preserve open editors/players and unrelated package/settings changes. Next: inspect test results, repair landing tracking including preventing initial-spawn phantom landings, implement the requested HUD, rerun Unity tests, build to a fresh folder and seek user feedback.

## Checkpoint 2026-11-08 18:42 EST — requested HUD and landing diagnostics

User asked for a readable speedometer and controls plus a separate themed side panel for physics values. Added `LabHud` with bottom-right speedometer, bottom-left controls and upper-right diagnostics, and saved the versioned scene `PhysicsLabHUD.unity` without overwriting earlier scenes. The HUD is compiled and has not yet been visually inspected. Added initial landing classification from prior airborne velocity, board/travel alignment (switch accepted), angular speed and probe support. Contact range was reduced and hysteresis/stable support added to avoid early ground latching and initial-spawn phantom landings. The outcome currently changes diagnostic feedback only: it is not physical bail/recovery, scoring, or a complete landing system. The isolated Unity 6000.3.28f1 suite passed 8/8 against this scene; tests include rule outcomes, virtual controls, actual-scene motion and Space, flat support/reset, and anti-phantom landing. Transferred tested files and Unity metadata to the main project; earlier scenes/builds remain. A new HUD Windows development build runs in isolated session 35595; check output and copy to a new `Builds/PhysicsLab-HUD` folder, then request real visual/control review. Preserve other unstaged package/URP/user files and open editor/player processes.

## Checkpoint 2026-11-08 18:43 EST — HUD build launched

The requested HUD development build completed exit 0 and was copied without overwriting earlier builds to `Builds/PhysicsLab-HUD/EchoMountainLab.exe`. Launched as PID 8560; process responded with title `Echo Mountain Physics Lab - HUD`, and startup log showed Direct3D/PhysX/input initialization without exception lines at inspection. User has been asked to assess layout/readability; feedback pending. Eight isolated PlayMode tests passed before the build. The initial landing classification is diagnostic and does not implement physical recovery or score. Continue visual review, fix issues, then progress contact, landing and riding tests. Preserve main editor and unrelated working changes in packages/URP settings, `.vsconfig`, and `Assets/Resources/`.

## Checkpoint 2026-11-08 18:46 EST — switch landing check

In the isolated QA copy, a new controlled switch pop/landing test passed: the board left the surface, regained support, emitted one landing and classified aligned switch travel clean. Full suite 9/9 passed in Unity 6000.3.28f1. The tested test source was copied to the main project. This is a single flat-ground scenario and does not complete M1; recovery/bail, seams, slope/impact variations, frame-rate sensitivity and real human review remain open. HUD build `Builds/PhysicsLab-HUD/EchoMountainLab.exe` was launched; user feedback on layout remains pending. Preserve unrelated unstaged Unity/user changes and active editor/player sessions.

## Checkpoint 2026-11-08 18:49 EST — user HUD feedback and recovery

User reviewed the HUD build and said it is better, requesting continued game development. In an isolated QA copy, added a minimal bail recovery: a severe sideways landing displays recovery, suppresses riding forces briefly, then resets to the default spawn and clears motion/state. A new PlayMode test exercised severe sideways landing, entry into recovery and return to spawn. The complete isolated suite passed 10/10; copied tested runtime/HUD/test source into main. This is a simple reset, not a ragdoll or complete recovery/score system, and is not included in the currently distributed HUD build. M1 remains partial (seams, ramps, speed/impact extremes, FPS and visual tests); proceed toward M2 only after foundation is credible. Main editor/user package/URP changes remain unstaged and preserved. Latest verified HUD build is `Builds/PhysicsLab-HUD` (user said layout better), built before the recovery change.

## Checkpoint 2026-11-08 18:53 EST — 60 Hz test experiment

The isolated 10-test PlayMode suite passed at `Time.fixedDeltaTime = 1/60`, restoring original timing per test. This does not establish 30/60/120 rendered-frame consistency or change the main project's 0.02 s default. Copied the test setup to main. The HUD build predates the latest tested timed recovery; it remains at `Builds/PhysicsLab-HUD` and the user called its layout better. M1 remains partial. Next: validate frame-rate/contact seam/landing cases and build a new player with the recovery code; continue toward M2 without disturbing open editor/user modifications.

## Resume checkpoint (2026-11-08 22:52 -05:00)

M1 physics lab remains in progress. Main branch was clean at `11d1ca1` on arrival. Recovered and restored the high-speed flat-seam test. Unity 6000.3.28f1 compiled a fresh isolated snapshot of the current project and passed all 11 PlayMode cases. The previously launched Windows build with basic bail recovery is at `Builds/PhysicsLab-Recovery`. Next: check a center-line descent in the actual HUD scene across 30/60/120 simulated frame cadences, repair any ramp/landing failures, and build and inspect the current Windows lab. No main editor locks were changed.

## Descent and camera checkpoint (2026-11-08 22:57 -05:00)

All 15 PlayMode tests passed. The center line through the existing HUD lab is rideable across 30/60/120 simulated frame cadences. Adopted the verified 60 Hz physics step and started M2 camera work by following travel direction and snapping to spawn on reset. A Windows build is running in the isolated snapshot. Pending: verify the Windows build and playthrough, then continue controller actions, pause, and the intermediate rider. M1 remains open for the final standalone check.

## Controls checkpoint (2026-11-08 23:02 -05:00)

M2 is in progress. Added named keyboard/gamepad actions, Escape or Start to pause/resume, and Resume/Reset Run controls in the pause panel. All 16 PlayMode tests passed, including the virtual gamepad pause and recovery flow. The development build rendered its HUD, but the firewall prompt blocked input. The standalone playtest build without development profiling is running in the isolated snapshot. Next: launch and verify it, then continue the intermediate rider and camera review.

## Rider checkpoint (2026-11-08 23:09 -05:00)

Added the articulated lab rider in a separate scene and preserved the prior HUD scene. Unity generated the scene and the full PlayMode suite passed 17/17. The Windows rider build is running in the isolated copy. Next: verify its startup and manual controls where the desktop allows, then continue M2 rider/camera tuning and the first authored mountain run.

## Windows rider playtest (2026-11-08 23:11 -05:00)

The 17-case suite and Windows x64 rider playtest build succeeded. The player launched and rendered the HUD with a changing speed readout. The firewall dialog obstructed manual control and rider inspection. Latest executable: `Builds/PhysicsLab-RiderPlaytest/EchoMountainLab.exe`. Next: manual input and visual review, physical device behavior and camera tuning, then the first connected mountain run.

## Glacier Pass checkpoint (2026-11-08 23:52 -05:00)

M3 has begun with Glacier Pass, the first 860 m connected run. The smooth Pine line and the Summit rollers are selectable at drop-in. Progress, elapsed time, top speed, finish results, retry and line switching are implemented. Both full course tests and all 17 lab tests passed in the isolated QA copy. The standalone build is underway. The rest of the vertical slice includes tricks, scoring, and replay.

## Glacier Pass Windows verification (2026-11-08 23:56 -05:00)

Built and launched the Windows x64 player. Mouse-driven Pine selection, drop-in, finish, results, and retry worked. The results screen displayed 01:24.48 and 45 km/h. Both routes passed the full PlayMode suite, with Summit steered by a virtual gamepad. Current Windows executable is `Builds/GlacierPass/EchoMountain.exe`. Remaining work includes physical input and Summit playtesting, then tricks, scoring, and replay.

## Tricks checkpoint (2026-11-09 00:12 -05:00)

Added measured 180s and 360s, Indy and Melon poses, landing-based scoring with chains and repetition, Summit jump practice, a score HUD, on-screen Pause and mute, and synthesized riding audio. Unity passed 22/22, including real board rotation and banking in the authored scene with virtual keyboard input. Windows build and desktop verification are underway. Ghosts, replay, and progression remain open.

## Windows tricks playtest (2026-11-09 00:19 -05:00)

The final build is at `Builds/GlacierPass-Tricks/EchoMountain.exe`. The revised Windows playtest passed the mouse-driven practice, pause, resume, retry, mute, full Pine descent, and quit flow. The final camera revision passed the full 22-case suite and launched to the title screen. Hardware input and listening remain open. The next independent milestone is saved records, then previous-run ghost and replay.

### Latest camera preview � 2026-12-03

Source `3fdd2ba`: both cameras now follow at 2.6 m back / 1.7 m high, with a lower aim target to keep the board visible. The user requested roughly twice the rider screen height. New player: `C:/EchoMountainBuilds/V3-Dec7-CloseCamera-r2/EchoMountain.exe`. Build succeeded; 70/70 distance regression tests and the final rendered framing check passed. User camera review and three physical keyboard runs remain pending. Earlier 5.2 m notes describe the previous candidate.

### 2026-12-07 - Presentation build with replay menu update

- Changed: built the current working tree on v3/asset-and-riding-refresh at a004bb6 plus the scoped LabHud.cs and MountainRun.cs replay UI changes. Main-menu replay/hint removed; pause Replay Last Run calls existing StartReplay; drop-in buttons preserved.
- Checked: Unity 6000.3.28f1 Windows x64 build exited 0 using -batchmode -quit -buildTarget StandaloneWindows64 -executeMethod EchoMountain.EditorTools.LabBuild.BuildWindowsFreeRoam -echoBuildOutput <repo>/Builds/ReplayUI-2026-12-07/EchoMountain.exe. Logs: Logs/ReplayUI-2026-12-07/build.log and player.log. Cold launch produced a responsive Echo Mountain window, initialized graphics/physics/input, and no Error/Exception/Crash matches in the inspected startup log. Runtime Assembly-CSharp.dll SHA-256: 888180EF6C4F0E3082A87CCE21E821F158D2AF89297581FE8D7385C89E171D87. Scoped git diff --check passed. No new gameplay tests or visual inspection performed.
- Presentation player: C:/Users/diego/OneDrive/Documents/EchoMountainGame/Builds/ReplayUI-2026-12-07/EchoMountain.exe. Keep its complete folder together. Prior builds preserved; no commit made. Player left running (PID 8768).
- Next: hands-on menu, ride, pause, last-run replay and drop-in check before presenting. User designated this as the final presentation version; no further gameplay changes made.

### 2026-12-07 - Presentation r2 menu spacing

- Changed: moved main-menu Settings and Quit up one 56-unit row in MountainRun.cs to close the removed replay button's gap. Other layout and behavior preserved.
- Checked: Unity 6000.3.28f1 BuildWindowsFreeRoam Windows x64 build exited 0; exact r2 player launched and menu visually inspected with all four buttons in a compact, consistently spaced stack. Startup log initialized input/physics/graphics. Build/player logs: Logs/ReplayUI-2026-12-07/spacing-build.log and spacing-player.log. No gameplay regression run for this two-coordinate layout change.
- Presentation output: C:/Users/diego/OneDrive/Documents/EchoMountainGame/Builds/Presentation-2026-12-07-r2/EchoMountain.exe. This supersedes ReplayUI-2026-12-07 for presenting; older builds preserved. New player left open (PID 26484). Next: user presentation review.
