# Handoff

### 2026-12-05 - Higher pop for flips at 25 HUD km/h

- MountainRun now applies jumpStrengthMultiplier 1.6; LabRider uses PopImpulse for both snow and rail takeoffs (6.72 m/s from serialized 4.2). Per-pop clean-impact budget is clamped to 5.5-7.5 m/s so the intended normal jump can land cleanly; other clean/Recover/Bail gates retained. r7 records separate the taller-jump preset and reuse existing preference migration.
- Tests added: flat-snow 25/35 HUD km/h front/back flips with real Free Roam crash hull, measured rise/airtime/pitch/landing/one bank. Uses existing half-speed HUD conversion, so 25 displayed km/h means 13.889 world m/s. Ordinary jump remains usable below that speed. Diagnostic 1x pop remains unchanged.
- Initial full run 123/124: all four target-speed flips Clean/300 (25: ~2.18 m rise / 1.333 s / +/-364.7 degrees; 35: 2.153 m / 1.317 s). Only old z=291 box takeoff overshot; test now pops 15 m before the box (z=285), retaining all physical grind/scoring checks. No runtime changes after target-speed results.
- Final checks: graphical full 124/124 passed, zero failed/skipped, runner exit 0. Build succeeded, exit 0. Exact-player menu/Ride/Pause and retained HUD inspected; player log has no startup Exception/Error/Crash matches. Evidence: %TEMP%/EchoMountain-HigherPop-Dec05 (final.xml/log, build.log, player.log).
- Next: physical feel review in C:/EchoMountainBuilds/V3-HigherPop-Dec05/EchoMountain.exe, PID 4432, left paused. LabRider.cs pop property open in the existing VS Code workspace. Earlier controls/speed/forgiving-landing source work, builds and records preserved; branch v3/asset-and-riding-refresh, base 6a0451a plus uncommitted changes.

### 2026-12-05 - Faster riding and more forgiving trick landings

- Same VS Code project/branch/base, with previous ergonomic-control work preserved. MountainRun applies tunable 1.15x SpeedMultiplier; LabRider scales slope driving/resistance and reciprocal drag. Diagnostics retain the 1x baseline unless configured. No velocity multiplication each frame or HUD-only speed change.
- LabLandingRules accepts bounded rotation-based forgiveness; LabRider passes the same value through support landings and tilted collisions. At full assist the recovery limits are upright >=0.45, travel alignment >=0.15 (or lateral speed <=5 m/s), impact <=12 m/s (14 for aligned glancing impacts) and residual spin <=16 rad/s. Clean criteria unchanged; real inverted/severe cases still bail. r6 record book preserves older files/preferences.
- Checked: graphical full PlayMode 119/119 passed with zero failed/skipped; speed fixture ratio 1.1500 and braking, seeded 60-degree double-flip Recover/one bank, severe bail limits, old records/preferences and prior regressions all passed. Build succeeded, exit 0. Evidence: %TEMP%/EchoMountain-Speed-Landings-Dec05 (full.xml/log, build.log, player.log).
- Next: physical feel review in C:/EchoMountainBuilds/V3-Faster-Forgiving-Dec05/EchoMountain.exe, PID 28128, left paused after exact-player menu/Ride/Pause and retained HUD inspection. No startup Exception/Error/Crash matches in player log. Landing rules open in VS Code; prior players/build folders/records retained. Branch v3/asset-and-riding-refresh, base 6a0451a plus uncommitted work.

### 2026-12-05 - Ergonomic ride and air controls

- Workspace is the existing VS Code project C:/Users/diego/OneDrive/Documents/EchoMountainGame. Branch v3/asset-and-riding-refresh, base 6a0451a; no original dirty changes or Unity editor/lock at start.
- Changed: LabRideControls resolves grounded brake versus airborne pitch/spin/grabs, LabRider refreshes held state after physics support changes, LabHud uses shared key labels. W/S, Q/E and J/L replace W/X, Z/C and Q/E; gamepad layout and continuous trick mechanics retained. README and relevant integration inputs updated.
- Checked: graphical focused 54/54 (controls.xml/log), full 108/108 (full.xml/log), Windows build exit 0 (build.log), exact-player rendered eight-row HUD and mouse Ride/Pause. Evidence: %TEMP%/EchoMountain-Ergonomic-Dec05. No startup Exception/Error/Crash matches in the inspected player log.
- Next: physical keyboard/gamepad feel review in C:/EchoMountainBuilds/V3-ErgonomicControls-Dec05/EchoMountain.exe, left paused (PID 1348). Original CornerHUD player and all older build folders preserved. Input mapping script open in the existing VS Code window. No commit made.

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


### 2026-12-04 - Local reference review

- Changed: inspected all four local References images and mapped their settings, rider/board silhouette, stance and route-readability cues in docs/RESEARCH.md. Retained the requested rider grid and current menu direction.
- Checked: visual inspection only; no runtime edits, Unity runs or new build in this follow-up.
- Next: use the mapping during the pending physical review of V3-MenuRefresh-Dec04-r2.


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

## V3 model handoff (2026-12-04)

The Sol pass is in the working tree on `v3/asset-and-riding-refresh`, based on `2ff69a0`. It adds low speed carve assistance, smoother poses across short support gaps, smaller Quaternius rider fitting with fixed limb lengths, speed-aware camera aim, and board gallery controls. Preserve the preexisting gallery and startup menu work, local files, and Unity GUIDs.

Switch to GPT-6.2 Astra for false bails, landing recovery, and crash clipping. Reproduce the reported post-frontflip lock on the affected Sunset Basin line. Record support probes, collision normal, impact speed, residual rotation, landing outcome, and reset timing. A false bail activates the existing recovery delay and may explain an apparent input lock. See QA for automated results and remaining checks.

## V3 implementation checkpoint — 2026-12-03

Candidate source: `5791d50c3e09a69aa33a09e9a01d5596bf2ac301` on `v3/asset-and-riding-refresh`. The main project has the validated character prefabs and Toon material with preserved metadata, Sunset Basin spline references, saved character/shader/camera selections, and the closer camera (5.2 m / 2.4 m). The full PlayMode suite passed **70/70**. The fresh candidate is `C:/EchoMountainBuilds/V3-Dec7-Candidate/EchoMountain.exe`; build exited 0 and cold launch rendered Sunset Basin. **Await the three-run physical keyboard check before freezing the folder.** See QA for commands and separate graphical, automated and physical evidence. Temporary rendered-check fixtures remain in `%TEMP%/EchoMountain-V3-Characters-20261203`; do not promote those fixtures. Unused Nature/Winter imports were pruned using Unity APIs and retained CC0 sources are registered. Keep full local character/Kenney packs and unrelated working changes outside task commits.

The user confirmed Sunset Basin Free Roam as the sole December 7 demo mode. The branch is `v3/asset-and-riding-refresh` from `0734794`. The unchanged `Builds/V3-Baseline-0734794/EchoMountain.exe` passed 66/66 PlayMode tests and Diego confirmed the keyboard riding loop. `Builds/V3-SunsetBasin-20261203/EchoMountain.exe` passed 67/67, booted directly into High Traverse, and Diego confirmed pause, changing drop-ins and reset. Keep both complete comparison folders. The first scenery pass is in `Builds/V3-HighTraverse-Scenery-r2-20261203/EchoMountain.exe`. Use the `r2` path to see the upright pine. The Quaternius `Casual_Male.fbx` import check passed in the isolated baseline QA folder. The rider fitting, rendered inspection and promotion are now complete; retain the scenery r2 player as fallback. See [QA](QA.md) for commands and evidence.

## V3 open-world revamp prompt — 2026-12-03

Revamp the original Unity project at `C:/Users/diego/OneDrive/Documents/EchoMountainGame`, with origin `dlg309/EchoMountainGame`. The repo root is the Unity project. Start from the existing `experiment/carve-brake-r3` checkout at `0734794`, inspect Git status, and preserve the current documentation edits and historical player folders. Use Unity **6000.3.28f1** and the existing **URP 17.3.0**, **Input System 1.20.1**, and **Test Framework 1.6.0**. Read the root `AGENTS.md`, the V3 section of `PLANS.md`, and the latest evidence in `docs/QA.md`. The separate Echo-Mountain-V3 checkout holds earlier design work. Use its riding, visual and test plans in this project.

**Sunset Basin Free Roam is the sole player-facing mode.** Launch the Windows player directly into Sunset Basin. Remove Glacier Pass, Pine/Summit timed routes, standalone Jump Practice, separate trick sessions, race results, course replay, and account screens from the shipped game flow. Keep freestyle tricks, jumps, rails, boxes, open-world scoring and the existing drop-ins. Treat the old course scenes and tests as editor references during the transition. Keep PhysicsLabRider as an internal test scene. Exclude these scenes from the Windows player.

1. **Ship the single-mode flow first.** Inspect `ProjectSettings/EditorBuildSettings.asset`, `Assets/EchoMountain/Editor/LabBuild.cs`, and the runtime `MountainRun.cs`, `FreeRoamMap.cs`, and `LabHud.cs`. Use Sunset Basin as the entry scene for both a standard build and the custom Windows build. Replace the pause menu's Glacier Pass return path with in-world controls for resume, reset, drop-in selection, and a clear way to exit the standalone. Verify that startup and pause expose only Free Roam. Update the affected PlayMode scene-loading tests and README.
2. **Polish one practice line inside the world.** Use High Traverse or West Ridge for a readable drop-in, carve, brake to a stop, release, jump, land and reset. Add a shallow dip or a flat braking area only if the existing terrain leaves a test gap. Use Switchyard for straight rail and box checks. Keep the next iteration focused on bounded carve gain, a single pop on tap or hold, forgiving landings, spin continuity, and a chase camera that follows travel through a rider spin. Treat repeated 180° input as provisional.
3. **Swap visuals in small passes.** Import a few selected Quaternius snowy pines and rocks, then evaluate one Quaternius rider with the current board, physics, binding and camera anchors. Preserve GUIDs and check boot placement through turns, jumps, and landing. Add cool snow shadows, warm light and restrained spray, tracks and board audio. Evaluate Toon Shader on one material when available. Compare Cinemachine 3 with the existing camera after a baseline. Use Splines when a curved rail needs it. Keep archives and restricted winter prop source outside Git and record approved imports in `docs/ASSET_REGISTER.md`.
4. **Prove the build through the player.** Run the existing PlayMode suite and relevant updated cases. Build to a fresh Windows x64 folder. Cold-launch and verify that Sunset Basin is the only mode, then complete three keyboard runs covering brake and restart, jump and landing, pause and resume, reset, and changing drop-ins. Check straight rail entry and exit and one score award after landing. Record keyboard, physical gamepad and automated results separately, along with exact commands, commit and player path. Capture a short clip of the verified run for the December 7 presentation and use December 10 to show a retested improvement.

The last recorded Windows player is `Builds/Review2-Accounts/EchoMountain.exe`. Prior QA reported 66/66 PlayMode tests and a menu launch. The single-mode revamp begins with step 1. This handoff session produced documentation only, and the new startup flow and playtest remain pending.

## Review 2 account extension — 2026-11-26

Continue on `experiment/carve-brake-r3`; tracking issue [#2](https://github.com/dlg309/EchoMountainGame/issues/2). Read `docs/REVIEW2_IMPLEMENTATION.md` and the top of `docs/QA.md`. The backend is `AccountService/`, its tests are `AccountService.Tests/`, and Unity account UI/network is `Assets/EchoMountain/Runtime/AccountPanel.cs`. Results metadata is in `MountainRun.cs` and trick names in `TrickScore.cs`. Final isolated Unity PlayMode suite passed 66/66; backend suite passed 3/3. The Windows build at `Builds/Review2-Accounts/EchoMountain.exe` succeeded from `%TEMP%/EchoMountain-Review2-QA-20261126`; source/destination runtime hashes match. The actual menu rendered, but the desktop input helper did not interact with it, and Kestrel reported an untrusted local HTTPS development certificate. Do not touch the separate tutorial or replace old builds. Next: trust/verify the local certificate through the user's chosen OS process, then play the account journey with a physical keyboard and check persistence after restart. README has service commands. No public host or external identity provider was selected; account scores remain unverified.

## Windows performance QA — 2026-11-25

Continue on `experiment/carve-brake-r3` from `eac7c06` plus the task's documentation/probe changes. The main Unity project was not opened. Full commands, hardware, nine one-minute riding measurements, focused rail measurements, development profiles, ten transition/replay cycles, cadence comparison, and exclusions are at the top of `docs/QA.md`. Raw CSV, player logs, and process-memory samples are in `Logs/Performance-QA`; the reproducible QA-only probe and analyzer are in `tools/performance`. The isolated Unity copy and builds are at `%TEMP%/EchoMountain-SunsetBasin-QA-20261123`. All task-launched QA players exited after their runs; the earlier `Builds/EchoMountain-Customization` player was preserved. Next concrete work: profile the 96.18 ms non-grinding Switchyard hitch with aligned CPU/GPU timing, reduce riding IMGUI allocations, and compare an identical fixed-tick input trace at 30/60/120 FPS. Direct hands-on riding of the exact customization player remains pending because the desktop helper's clicks/Enter did not register.

## Rider customization — 2026-11-25

Continue on `experiment/carve-brake-r3`. The new Windows player is open from `Builds/EchoMountain-Customization/EchoMountain.exe`. From Glacier Pass's main menu, use **Customize rider and board**, change each of six choices, select Done, and check the look while riding all four modes. Restart the player and verify the same look is restored. Cosmetic data is saved separately as `rider-look-v1.json` under Unity's persistent data folder; existing course records remain in their own versioned file. The shared runtime implementation is `LabRiderVisual.cs`, `RiderCustomization.cs`, and `MountainRun.cs`. The isolated QA project is `%TEMP%/EchoMountain-SunsetBasin-QA-20261123`, with copied results in `Logs/Customization-QA`. Unity passed 65/65 PlayMode tests. Desktop input automation did not operate the standalone menu, so visual customization and restart checks are pending. See [QA](QA.md).

## Glacier Pass drop-in — 2026-11-25

Continue on `experiment/carve-brake-r3`. Use `Builds/GlacierPass-FasterDropIn/EchoMountain.exe` for the current playtest. `EchoMountain.EditorTools.MountainBuilder.UpdateDropIn` updates the owned Glacier Pass snow asset and aligns the starts and early route markers in both scenes. The isolated project is `%TEMP%/EchoMountain-SunsetBasin-QA-20261123`. Evidence is in `Logs/DropIn-QA`. See [QA](QA.md).

## Riding parity — 2026-11-25

Continue in the selected checkout on `experiment/carve-brake-r3`. Launch `Builds/EchoMountain-RidingParity/EchoMountain.exe` for the playtest. `EchoMountain.EditorTools.MountainBuilder.LinkRecoverySurface` wires both owned Glacier Pass scenes to their snow collider. The parity fixture loads each mode and feeds the same input on an identical slope. The isolated project is `%TEMP%/EchoMountain-SunsetBasin-QA-20261123` and copied evidence is in `Logs/RidingParity-QA`. See [QA](QA.md).

## Riding presentation — 2026-11-24

Continue in the selected repository on `experiment/carve-brake-r3`. Launch `Builds/SunsetBasin-RidePolish/EchoMountain.exe` for the current playtest. The isolated project is `%TEMP%/EchoMountain-SunsetBasin-QA-20261123` and copied evidence is in `Logs/RidePresentation-QA`. The two Glacier Pass scenes use the original Sunset Basin twin-tip mesh and material. `EchoMountain.EditorTools.MountainBuilder.ApplySharedDeck` reapplies those references in the owned Glacier Pass scenes. See [QA](QA.md) for the test, build, and runtime verification.

## Linked turns — 2026-11-23

Resume the linked-turn update in the selected checkout. The isolated QA project is %TEMP%/EchoMountain-SunsetBasin-QA-20261123. Use `Builds/SunsetBasin-Carving/EchoMountain.exe` for the verified Windows build. All 55 Unity PlayMode tests passed. The r4 baseline, final r5 log, and Windows build log are in `Logs/LinkedTurnsR5-QA`.

## Riding and park update — 2026-11-23

The r4 implementation is in the selected repository. The existing Sunset Basin scene and Twin-tip mesh use the same Unity GUIDs. Reapply authored geometry with EchoMountain.EditorTools.SunsetBasinBuilder.UpdateRidingGeometry. The isolated project is %TEMP%/EchoMountain-SunsetBasin-QA-20261123. All 53 PlayMode tests passed. Use `Builds/SunsetBasin-Riding/EchoMountain.exe` for the new Windows player. The final test log, Windows build log, and HUD images are in `Logs/RidingParkR4-QA`. See QA for verified scope and reference input limitations.

## Sunset Basin Free Roam — 2026-11-23

Use the selected EchoMountainGame repository on `experiment/carve-brake-r3`. Open `GlacierPassPolished.unity`, enter Play mode, and use the Free Roam menu entry. `EchoMountain.EditorTools.SunsetBasinBuilder.Create` is for generating a fresh copy. The scene and its assets are already in the project. The focused and full graphical tests passed in `%TEMP%/EchoMountain-SunsetBasin-QA-20261123`. See QA and README for verification and riding checks.

The tested Windows player is at `Builds/SunsetBasin/EchoMountain.exe`. Use `EchoMountain.EditorTools.LabBuild.BuildWindowsFreeRoam` for a fresh build. The current notes and graphical captures are in `Logs/SunsetBasin-QA`.

## Wide Board v7 — 2026-11-23

Continue on `redesign/starter-r2` in `%TEMP%/EchoMountain-StarterR2-20261119`. `StarterLookBuilder.ApplyRider` regenerates the deck mesh in place, accounting for the runtime board scale. Latest playtest is `Builds/StarterRedesign-WideBoard-v7/EchoMountain.exe` in the selected repository. See the worktree QA for commands. Verified source checkpoint: 2cf073b.

## Floor Recovery v6 relaunch — 2026-11-23

The latest Floor Recovery v6 player is open in the foreground (PID 19480 at relaunch). Use `Builds/StarterRedesign-FloorRecovery-v6/EchoMountain.exe` for the current test and see the v6 checkpoint below for source and test evidence.

## Snow recovery v6 — 2026-11-23

Continue in `%TEMP%/EchoMountain-StarterR2-20261119` on `redesign/starter-r2`. The Starter scene wires `MountainRun.snowSurface` through `StarterLookBuilder.ApplyRiding`; the existing collider supplies the recovery surface. The new player is `Builds/StarterRedesign-FloorRecovery-v6/EchoMountain.exe` in the selected repository. See worktree QA for test and build commands. Verified source checkpoint: 1c975e1.

## Twin-tip snowboard v5 — 2026-11-23

Continue in `%TEMP%/EchoMountain-StarterR2-20261119` on `redesign/starter-r2`. `StarterLookBuilder.ApplyRider` creates and assigns the owned deck asset in the Starter scene. The selected repository has the v5 executable in `Builds/StarterRedesign-Snowboard-v5`. Earlier builds remain available. See the isolated worktree QA for visual evidence and exact flags. Verified source checkpoint: c556761.

## Slim rider v4 — 2026-11-23

Rider source is in the existing `redesign/starter-r2` worktree at `%TEMP%/EchoMountain-StarterR2-20261119`. `RiderMeshBuilder.Rebuild` updated the owned mesh asset in place. Test the latest Windows player at `Builds/StarterRedesign-SlimRider-v4/EchoMountain.exe` in the selected repository. The previous v3 build remains available. See the isolated worktree QA for commands and captures. Verified source checkpoint: 02786b5.

## Skinned rider playtest launch — 2026-11-23

The latest local player is open in a window from `Builds/StarterRedesign-SkinnedRider-v3/EchoMountain.exe` (PID 11248 at launch). The corresponding source is `redesign/starter-r2` at `4f432db` in `%TEMP%/EchoMountain-StarterR2-20261119`. The selected checkout remains on `experiment/carve-brake-r3`. Next, manually ride and check the skinned rider during carving, jumps, landings, and replay.

## Player launch — 2026-11-19 14:45 EST

The r3 player is open from `Builds/GlacierPass-Carve-r3/EchoMountain.exe` (PID 26092 at launch) on `experiment/carve-brake-r3`, commit `fa9b608`. Its window was responsive and startup graphics/input initialization logged to `%TEMP%/EchoMountain-r3-launch-20261119.log`. No test/build or hands-on gameplay was performed in this launch. Leave the player available for the user's Pine/Summit handling and record-reopen check; consult the r3 section and QA for the acceptance gate. Untracked `Assets/Resources/GDKEditionAutoGen*` was not changed.

## Carving experiment r3 — 2026-11-18

Continue on review branch `experiment/carve-brake-r3` in the selected project `C:/Users/diego/OneDrive/Documents/EchoMountainGame`; starting R2 HEAD was `94b91e6`. Tested QA copy/logs: `%TEMP%/EchoMountain3D-CarveBrake-20261118-94b91e6`. R2 baseline `r2-baseline.xml` 41/41; measured baseline `r2-handling.xml` 2/2; final `r3-final.xml` 43/43; `r3-build.log` exit 0. New Windows player: `Builds/GlacierPass-Carve-r3/EchoMountain.exe`; previous `Builds/GlacierPass-Polished-r2` remains intact. Changed source: `LabRider.cs` high-speed yaw trim, `LocalRunStore.cs` r3 record key, `LocalRunStoreTests.cs` r1/r2 preservation, new `HandlingExperimentTests.cs` and `.meta`; docs PLAN/QA/STATUS/HANDOFF. No scene or GUID change. The untracked `Assets/Resources/GDKEditionAutoGen*` belongs to the pre-existing workspace state and was preserved.

The r3 player launched and displayed the menu, but automated Return did not start a route. Next obtain human Pine and Summit play on R2 versus r3: low/high-speed S-turns, S while carving, crest contact, clean spin+grab and intentional bail, then finish/score/replay/pause/restart/menu. Close/reopen r3 and verify its own record book while checking r1/r2 files. Do not mark the user's standalone persistence report fixed without that check. If handling is accepted, evaluate landing assistance and camera comfort as separate experiments; surface zones stay disabled. `docs/QA.md` contains exact commands, observed metrics, failures and limitations.

## Controls, bail, UI and polish slice — 2026-11-18

Use `main` in the selected repository; starting HEAD `580aff9`. Current tested source is in the repository; latest Windows player is `Builds/GlacierPass-Polished-r2/EchoMountain.exe`. Open `Assets/EchoMountain/Scenes/GlacierPassPolished.unity` for the new appearance; the original Glacier Pass scene/GUID are unchanged. The main editor was open at discovery but no Unity process or project lock was present at final inspection; this task did not close it. Never force a future lock. Pre-existing untracked `Assets/Resources/GDKEditionAutoGen*` is unrelated and untouched. QA copy and logs: `%TEMP%/EchoMountain3D-ControlsPolish-20261118`. Final `slice-r2-final.xml` passed 41/41 and `slice-r2-build.log` reports a successful Windows x64 build. A prior polished player launched but could not be visually inspected because Windows capture returned an unrelated browser; final r2 player is not manually checked. `docs/QA.md` has the full sequence and manual checklist. The older player record `runs-v1.json` is preserved; r2 starts a separate book. Do not mark the user-reported reopen-persistence issue fixed. Surface zones remain disabled.

## Baseline gate — 2026-11-17

Fresh isolated QA project: `%TEMP%/EchoMountain3D-Baseline-20261117-d399011`, copied from current `Assets`, `Packages`, `ProjectSettings` with independent Library. Unity PlayMode XML `baseline.xml` passed 39/39; `baseline-build.log` reports a successful Windows x64 build at `<QA>/Builds/GlacierPass-Baseline-20261117/EchoMountain.exe`. The player launched and closed, but Windows Computer Use activation/capture failed, leaving actual menu/run/replay/save acceptance open. Existing `runs-v1.json` remained byte-identical (hash in QA). The selected project lock was not touched; no gameplay/scene changes. Read latest `docs/QA.md` and `docs/PLAN.md` record compatibility decision. Next: obtain a reliable physical or UI-assisted corrected-player check, then implement separate versioned save storage before enabling surface zones. NO-GO for zone activation at this checkpoint.

## Planning review — 2026-11-17

Use this repository root, `main` at `d399011` before documentation edits. Read `docs/PLAN.md` for the current MVP audit and proposed first surface-zone slice. Audit found no running Unity editor; preserved all gameplay assets and GUIDs. The corrected menu build exists at `Builds/GlacierPass-MenuFixed/EchoMountain.exe`, and `%TEMP%/EchoMountain3D-Resume-20261112/menu-build.log` reports success, but corrected standalone interaction remains unverified. No Unity test or gameplay was run during planning. User requested review before implementation; next action is the corrected build acceptance check, then visible zones only after plan review. Historical entries below describe earlier checkpoints.

## Menu input correction in progress, 2026-11-13

Found a concrete runtime-menu defect: `activeInputHandler: 1` enables only new input, while the current menus use IMGUI. Unity's Input System documentation states runtime OnGUI receives no input events in that configuration. Changed only this setting to Both (2), added a regression requiring both backends, and a build guard. Previous Windows menu click failures must not be attributed solely to automation. Keyboard injection/hardware response remains a separate unverified question.

The pre-correction `verified-build.log` completed exit 0 but that executable retains the menu defect and is not the delivery candidate. Full 39-case `menu-regression.xml` / `.log` passed, exit 0. The corrected Windows build is running to `<QA>/Builds/GlacierPass-MenuFixed`, log `menu-build.log`. Check its result, copy without overwrite, and verify actual menu buttons/replay/retry/persistence. Task-owned old player PID 20164 has been stopped. No existing scene or user work was overwritten.


## Current checkpoint, 2026-11-13

Repository: `C:/Users/diego/OneDrive/Documents/EchoMountainGame`, branch `main`. Foundation checkpoint `96efc3d` passed 36/36 tests and produced `Builds/GlacierPass-Foundation/EchoMountain.exe`. Its runtime DLL matches the QA build; startup and menu rendering were observed. The task-launched player PID 20164 may remain open. Automated UI click/Enter had no observed effect; physical playtest feedback is pending. No editor lock or existing scene/GUID was modified.

The opt-in surface response now passed the full 38/38 suite (`surface.xml`) plus the updated 2/2 focused surface/braking suite (`surface-braking.xml`), exit 0 for both. The isolated QA project remains `%TEMP%/EchoMountain3D-Resume-20261112`. Packed preserves the current behavior; powder/ice alter grip, rolling and braking only while supported. Reset clears the surface display; flight ignores surface forces. These are prototype ratios. Existing scenes are unchanged and have NO powder/ice zones enabled.

A fresh final Windows build is running (`verified-build.log`, PID 14552 at launch), output `<QA>/Builds/GlacierPass-20261113/EchoMountain.exe`. Inspect actual process/result before another Unity launch. Next: verify/copy/launch that build, update README and checkpoint. Then continue the earliest incomplete M1/M2 standalone/hardware and settings gates; next independent surface work is visible authored zones, boundary-flight tests, and versioned record comparability before changing the course. Ghosts/session markers, rails/pipe, final art and performance acceptance remain incomplete. Do not claim the game is finished.

## Current integrated handoff, 2026-11-11

This branch merges local records, in-memory replay, and snow spray with scoring, finish, and build-retry fixes. The combined Unity regression passed 32/32 in `%TEMP%/EchoMountain3D-Resume-b7aee1a6/merge-regression.xml`. `merge-build.log` records a successful Windows x64 build. Use `Builds/GlacierPass-Integrated/EchoMountain.exe` for the latest local player. `merge-player-smoke.log` records a responsive startup with Direct3D 11 and Input System, but manual save/restart and replay viewing remain unverified. The previous `Builds/GlacierPass-Debugged` player predates records and replay. See `agent-context/01-GAME-IDEAS.md` for the next surface-response feature blueprint. Preserve existing scenes and GUIDs.

## Current resume — 2026-11-09 20:35 EST (Windows build in progress)

Use `C:\Users\diego\EchoMountainGame`, branch `main`, stable base `5ee28f3`. The historical entries below are retained for provenance, not current instructions. The actual closed project reproduced 22/22 tests in `Logs/Resume-20261109/baseline.xml`; `baseline.log` records test exit 0. The installed editor is still 6000.3.28f1. Earlier ignored builds and QA snapshots are not present here.

Local saves are `7be5d0a`; replay is `375e1fe`. Basic snow spray/material and virtual gamepad replay exit then passed the full 30/30 suite (`slice-final.xml`, `slice-final.log`, exit 0). Unity batch PID 28200 is building `Builds/GlacierPass-Replay/EchoMountain.exe`; inspect process and `windows-build.log` before another Unity launch. Never force locks. Next: check build exit/artifacts, observe actual save/replay/retry/restart, update QA and checkpoint. Inspect generated template/URP serialization changes separately; restore only changes caused by this clean-start import after build exits. Preserve scenes and GUIDs. Physical input, listening, persistent replay/ghosts and M1/M2 review remain pending.

## 2026-11-11 debug and research handoff

Current Unity source and Windows build include the continuous-grab and finish-after-landing fixes. Read `agent-context/01-GAME-IDEAS.md` for the source-labeled snowboard survey, exact code mapping, and proposed surface-response slice. Use `Builds/GlacierPass-Debugged/EchoMountain.exe` for the current local player. QA evidence is `%TEMP%/EchoMountain3D-Resume-b7aee1a6/debug-game-after.xml`, `debug-build-staged-failure.log`, `debug-build-retry.log`, and `debug-player-smoke.log`; the QA-only failure injector was removed. All 24 PlayMode tests and 13 ICM toolkit tests passed. The failed-build staging folder in the isolated copy is retained as evidence. The next implementation slice is the pure surface classifier and physics regression, then visible authored zones and standalone inspection. Physical controls and listening remain unverified.

As of 2026-11-06 19:29 EST this is a **partial M0**, not a playable game. Read `AGENTS.md`, `PLANS.md`, `docs/STATUS.md`, `docs/QA.md`, and `docs/BUILD_BRIEF.md`; inspect Git and relevant nested instructions. Repository: `C:\Users\diego\OneDrive\Documents\EchoMountainGame`, branch `main`; original brief commit `fcb144a` was the base at documentation time. Check current HEAD and working tree before continuing.

The repository has no Unity project markers. The open editor is 6000.6.8f1 on `C:\Users\diego\Setup Guide In-Editor Tutorial`, not Echo Mountain. Do not close it, overwrite scenes, force locks, or create a duplicate project. The user was asked for the EchoMountain3D folder containing Assets, Packages and ProjectSettings. Once supplied, inspect it and its repository relationship; preserve all user changes, confirm recorded Unity version, URP, compilation, activation and Windows support, and establish reproducible test/build entry points. Then implement M1's physics lab and validate in Unity before expanding. There are no test results, gameplay, build artifacts or running task processes to resume.

## Update 2026-11-06 19:33 EST

User selected the repository as the project location. The repository root now has starter `Assets`, `Packages`, and `ProjectSettings` extracted from the installed Unity 3D cross-platform URP template. 6000.3.28f1 failed before import with `No valid Unity Editor license found` (log reports exit 198); activation was requested in Unity Hub. Do not mistake template presence for an imported or playable project. Once activated, retry 6000.3.28f1 import, verify version, package resolution, compilation and Windows target, then begin M1 tests and implementation. Preserve the separate tutorial editor. Current task process: none; inspect Git and the latest status for later work.

## Update 2026-11-06 19:34 EST — unverified lab draft

A WIP diagnostic rider, camera, one-time scene generator and draft PlayMode flat-support/reset test now exist under `Assets/EchoMountain`. Nothing has been compiled or run, the scene is not yet generated, and `.meta` files for these new assets await Unity import. The template checkpoint was `311df29`; inspect HEAD and `git status` for the later lab checkpoint. Activate Unity, retry import, repair any errors, generate the lab using its editor menu, then test and inspect before claiming progress on M1. See `docs/PHYSICS_LAB.md` for scope and limitations.

## Update 2026-11-06 19:43 EST — license retry

Hub shows a Student license, yet 6000.3.28f1 failed both batch and Hub-launched opens with `No valid Unity Editor license found`; after a Hub license refresh batch still returned 198. The project was added to Hub and 6000.3.28f1 selected. Only the failed Echo Mountain editor was closed; the separate tutorial was left open. No `ProjectVersion.txt` or imported project exists yet. User was asked to save tutorial work and sign out/in to Hub. Once completed, retry import; do not remove licenses or force locks. A draft Windows lab build menu was added but remains uncompiled. Inspect current Git state and `docs/STATUS.md` for latest checkpoint.

## Resume 2026-11-08 17:40 EST

The project is open in Unity 6000.3.28f1 (PID 21020) and package manager is active. Initial resume inspection missed the editor's unquoted project path, so a second batch start was attempted; it exited 1 while the existing project was locked. Nothing was killed or unlocked. The running editor progressed past previous license failure into package resolution/import, but completion, compile and gameplay remain unverified. Unity changed the package manifest; preserve it, inspect lockfile and version after import. The computer-use helper failed twice to activate the "Opening project..." window. Monitor import and use the existing editor for scene generation/tests. Check actual process and lock state before any new launch. See `docs/STATUS.md` for exact observations.

## Resume checkpoint 2026-11-08 17:49 EST

The main Unity 6000.3.28f1 editor PID 21020 completed initial import/compilation and generated project version and metadata. GUI activation failed twice. A separate temporary copy `%TEMP%\EchoMountain3D_QA_20261108` has batch editor PID 18444 generating the lab; wait for shell session 33250 or inspect its `create-lab.log` and current process state. Its Library is separate; preserve both project locks. Main project manifest, lockfile and some Unity-generated settings remain modified; review and checkpoint after initialization settles. No Unity test, gameplay or build is verified yet.

## Checkpoint 2026-11-08 17:55 EST

Main editor 6000.3.28f1 imported/compiled successfully, but GUI activation failed. The lab scene was generated in `%TEMP%\EchoMountain3D_QA_20261108` and copied into the main project with its metadata; script GUID references match. One PlayMode test passed in the copy, checking flat support and reset. Isolated Windows development build is in shell session 44291; inspect its log/artifact and process before proceeding. No gameplay observation or complete M1 validation yet. Preserve the main editor and all working changes; see `docs/QA.md` and `docs/STATUS.md` for commands and limits.

## Checkpoint 2026-11-08 18:01 EST

Windows development build succeeded and was copied to `Builds/PhysicsLab/EchoMountainLab.exe`; player PID 28712 was launched and remained responsive, but helper window activation failed twice and no visual/gameplay verification was possible. Optional user feedback was requested. A new slope-acceleration test exists only in the isolated QA copy and is running in shell session 64500; inspect results, fix failures, then transfer verified changes. Do not overwrite the existing build. Main editor PID 21020 remains open. See `docs/QA.md` for observed checks.

## Checkpoint 2026-11-08 18:05 EST — reported controls failure

User reported the first lab build appeared stationary, Space and brake failed, and reset worked. Isolated slope test confirmed near-zero downhill movement. A repair for default board friction and self-obstructed contact probes passed 3/3 isolated PlayMode tests (flat support/reset, downhill acceleration, grounded pop), and the runtime/test source was copied into the main project. Original executable is outdated. Virtual-keyboard braking/Space test is running only in `%TEMP%\EchoMountain3D_QA_20261108` via shell session 37171; check results and retain the QA copy before copying any further change. Preserve unrelated current package/settings changes and the user-open editor/player. Rebuild to a fresh location and obtain real gameplay feedback; M1 remains incomplete.

## Checkpoint 2026-11-08 18:09 EST

Four isolated PlayMode tests passed, including simulated S and Space; the test temporarily overrides and restores input focus settings, so this is not hardware verification. Tested files have been copied to the main project. A repaired Windows development build is running in session 42680 in the isolated QA copy; after exit verify it and copy to a new `Builds/PhysicsLab-Repaired` directory without overwriting the old faulty build. Main editor and original player may remain open. Check `docs/STATUS.md` and `docs/QA.md` for results and preserved unrelated changes.

## Checkpoint 2026-11-08 18:15 EST — user reports second build failure

`Builds/PhysicsLab-Repaired` was built and launched, but user reports none of the controls or movement work in the new window; consider the gameplay issue open despite simple-fixture automated passes. Requested overlay/speed/contact details. An isolated test loading the actual scene runs under shell session 70593 in `%TEMP%\EchoMountain3D_QA_20261108`; inspect its result and the latest status. A virtual D test passed separately (5/5), but is not yet copied into the repository. Preserve editor, player, and unrelated user changes.

## Checkpoint 2026-11-08 18:21 EST

User reports the repaired player works now and supplied a screenshot: diagnostic board and ground have poor contrast and few motion cues. A corrected isolated PlayMode suite passed 6/6 including actual lab scene + virtual Space; extra tests and presentation work are not yet copied into the main project. An isolated scene authoring command adding a non-colliding rider placeholder and marker colors is running in session 35615; camera was also adjusted in the copy. Rerun tests, transfer only verified task-owned files with GUIDs preserved, and build a new version. Continue M1; no claim that all controls, camera scenarios, landings or later milestones are complete.

## Checkpoint 2026-11-08 18:27 EST

M0 complete; M1 partial. User reports repaired player works and supplied a low-contrast screenshot. The separately saved `PhysicsLabReadable.unity` adds task-owned marker materials and a diagnostic rider/camera adjustment, without replacing the original lab; six PlayMode tests passed in the isolated QA copy. The readable Windows build is running in shell session 5096; inspect its exit/log and copy it to a fresh build directory, then seek visual/real controls feedback. The main editor may still be open; unrelated package/settings and generated files are unstaged and must be preserved. See `docs/STATUS.md`, `docs/QA.md`, and `README.md`.

## Checkpoint 2026-11-08 18:29 EST — readable player

Readable lab build succeeded, was copied to `Builds/PhysicsLab-Readable/EchoMountainLab.exe`, and launched as PID 24012 with title `Echo Mountain Physics Lab - Markers`. Process responded, no startup exception lines observed; user feedback on its new appearance is pending. Previous repaired player was reported working by user. Six isolated PlayMode tests passed, including actual scene and simulated input, but robust landings/contact and gameplay edge cases remain incomplete. Preserve the open editor, previous builds, and unrelated unstaged package/settings files. See latest `docs/STATUS.md`.

## Checkpoint 2026-11-08 18:35 EST

User requested a readable speedometer and controls, and separate themed side physics panel. Not implemented yet. A pure landing-rules draft/test passed in isolated QA (7/7) and was copied to main working tree, uncommitted. Experimental integration and contact test runs in QA session 85888; inspect results and prevent initial spawn from counting as a landing. Continue requested HUD in QA, test, copy verified files, and build a fresh version. Preserve unrelated user/package changes and open sessions.

## Checkpoint 2026-11-08 18:42 EST — HUD and diagnostic landing

Implemented requested speedometer, readable controls, and separate diagnostics in `LabHud`; saved as new `PhysicsLabHUD.unity`, preserving earlier scenes. Eight isolated PlayMode tests passed. Added preliminary contact/landing classification with switch-aware direction and startup phantom-landing protection; its feedback is diagnostic only, without bail/recovery or scoring. The isolated HUD Windows build is running in session 35595. Verify exit, copy to a new build folder and obtain the user's visual feedback. Existing non-task working-tree changes and running editor/player windows are preserved.

## Checkpoint 2026-11-08 18:43 EST — HUD build

Requested HUD build succeeded and is running from `Builds/PhysicsLab-HUD/EchoMountainLab.exe`, PID 8560, title `Echo Mountain Physics Lab - HUD`; startup log showed no exception lines at inspection. Asked user to review layout; no response yet. Eight isolated PlayMode tests passed before build. Landing outcomes remain diagnostic, without real bail/recovery or scoring. Preserve unrelated unstaged changes and open processes.

## Checkpoint 2026-11-08 18:46 EST

Nine isolated PlayMode tests passed, including one actual flat-ground switch pop and landing with one clean result. HUD player remains at `Builds/PhysicsLab-HUD/EchoMountainLab.exe`; visual feedback is pending. M1 remains incomplete: evaluate other landing conditions, contact seams, recovery/bail, frame-rate sensitivity and real gameplay. Preserve unrelated working changes and open editor/player windows.

## Checkpoint 2026-11-08 18:49 EST

User said the new HUD is better and asked to continue building the game. In isolated QA, a basic severe-sideways-landing recovery was added and the complete PlayMode suite passed 10/10. Source copied to main; current HUD executable predates recovery and must be rebuilt to include it. Recovery is a timed reset, not a ragdoll or complete score/session flow. Continue M1 tests and M2 once appropriate; preserve unrelated user changes and open editor/player windows.

## Checkpoint 2026-11-08 18:53 EST

Isolated Unity PlayMode tests passed 10/10 at 1/60-second fixed timestep, with teardown restoring timing. The project setting remains 0.02 s, and render-frame consistency is untested. Newest HUD build predates basic recovery; rebuild to a fresh directory after further foundation checks. See `docs/STATUS.md` and `docs/QA.md`; preserve unrelated changes and open Unity/player sessions.

## Resume checkpoint (2026-11-08 22:52 -05:00)

The interrupted flat-seam test is back in the repository. The 11-case baseline passed in the current project snapshot at `%TEMP%/EchoMountain3D-Resume-b7aee1a6`. Read `baseline.xml` and `baseline.log` there. The next QA-only check in that same snapshot is the actual HUD scene from spawn through launch, landing, and runout at 30/60/120 simulated frame cadences. Inspect `descent.xml` and `descent.log` before transferring the new check. The latest earlier player is `Builds/PhysicsLab-Recovery/EchoMountainLab.exe`. Keep the main project and the older build intact while testing.

## Descent and camera checkpoint (2026-11-08 22:57 -05:00)

Read `%TEMP%/EchoMountain3D-Resume-b7aee1a6/camera-and-descent.xml` and its log for the 15-case pass. The current lab now uses the tested 60 Hz physics step. The camera follows switch travel and snaps to the spawn on reset. The isolated Windows build uses `build-descent.log` in the same folder. Inspect its result and preserve previous builds when copying it into the repository. Next: standalone inspection and M2 controls, pause, and rider.

## Controls checkpoint (2026-11-08 23:02 -05:00)

See the 16-case result in `controls.xml` and the PlayMode log in the isolated snapshot. The current HUD scene now supports pause and resume via Escape or gamepad Start. The version without a development profiler is building. Inspect `build-playtest.log`, copy a successful result to a fresh build folder, and test the pause and reset flow in its window. Physical gamepad testing and the intermediate rider remain open.

## Rider checkpoint (2026-11-08 23:09 -05:00)

The current snapshot contains `PhysicsLabRider.unity`, a separate version of the physics lab with the board-mounted visual rig. Unity generated the scene successfully, and all 17 cases passed. Inspect `rider.xml`, `rider.log`, and `build-rider.log` in the isolated snapshot. Keep previous builds and scenes. The desktop firewall prompt prevented the earlier manual input check. Resume with the rider build, then continue M2 before the mountain slice.

## Windows rider playtest (2026-11-08 23:11 -05:00)

The latest Windows playtest is `Builds/PhysicsLab-RiderPlaytest/EchoMountainLab.exe`. It contains the articulated rider, pause panel, switch camera and verified 60 Hz physics. Review `build-rider.log` in the isolated snapshot and `rider-player.log` in the build folder. Startup and HUD rendering were observed. Interactive verification still requires clearing the desktop firewall dialog. Then ride a complete run, check input and camera, and continue the authored course.

## Glacier Pass checkpoint (2026-11-08 23:52 -05:00)

Glacier Pass is generated and transferred alongside the preserved rider lab. Run `EchoMountain.EditorTools.MountainBuilder.Create` only if authoring a fresh copy without existing course assets. The build entry is `EchoMountain.EditorTools.LabBuild.BuildWindowsMountain`. Inspect `mountain-regression.xml` and `mountain-build.log` in the isolated snapshot. Both lines finished in the 60–90 second target with retry verified. Continue standalone UI/input review and then M3 tricks and scoring.

## Glacier Pass Windows verification (2026-11-08 23:56 -05:00)

The first mountain course is playable through results and retry on Windows. Use `Builds/GlacierPass/EchoMountain.exe` and keep the complete build folder together. Pine was run through the actual player, and Summit passed with simulated steering in PlayMode. See `mountain-build.log` and `mountain-player.log` in the isolated snapshot. Resume with a physical input playtest or the next independent M3 feature, starting with tricks and landing-based scoring.

## Tricks checkpoint (2026-11-09 00:12 -05:00)

The current course scene enables `TrickScore` and the original procedural sound component at runtime. No scene reauthoring is needed. Read `tricks-baseline.xml`, `tricks-regression.xml` and `tricks-build.log` in the isolated copy. The revised build outputs to `Builds/GlacierPass-Tricks`, keeping the previous Windows version available. Next, verify the revised standalone and move toward previous-run ghosts and replay.

## Windows tricks playtest (2026-11-09 00:19 -05:00)

Use `Builds/GlacierPass-Tricks/EchoMountain.exe` for the latest build. Review `tricks-final.xml`, `tricks-final-build.log`, and `tricks-final-player.log` in the isolated copy. The revised player passed Windows practice and a full Pine run before the last camera-only fix. Final startup and the 22-case regression passed after that fix. Physical inputs and listening remain open. Proceed toward local run records and replay.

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
