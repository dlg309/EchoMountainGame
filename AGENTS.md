# Echo Mountain project guidance

Read `docs/BUILD_BRIEF.md`, `PLANS.md`, `docs/STATUS.md`, and `docs/HANDOFF.md` before continuing. The repository root is the selected Unity project; preserve existing user changes and Unity GUIDs. Check Git and applicable nested AGENTS.md files before editing, and do not create another project or touch the separate running tutorial.

Use the requested Unity 6.3 LTS and URP, subject to the project's recorded version and security status. Keep runtime and editor code separate, use reproducible scene setup that does not overwrite user scenes, and test in the actual editor or an isolated safe checkout. Never force a project lock. Record real test/build commands, outcomes and limitations in `docs/QA.md`; update status and handoff at checkpoints. Draft lab entry points are documented in `docs/PHYSICS_LAB.md` and remain unverified until Unity can import the project.

The snowboard reference survey and next surface response blueprint live in `agent-context/01-GAME-IDEAS.md`.
# Echo Mountain V3 agent guide

Use this file at the start of each work session. Update the session record at the end so the next agent can resume from the latest verified state.

Follow the **V3 continuation** section in the original game's **PLANS.md**. [PLANS.md](./PLANS.md) in this checkout preserves the earlier design and acceptance checks.

## Project direction

- Implement V3 in **C:/Users/diego/OneDrive/Documents/EchoMountainGame**, whose origin is **dlg309/EchoMountainGame**. That repository root is the Unity project. Keep this V3 checkout as planning history.
- Use the existing Unity **6000.3.28f1** and **URP 17.3.0** setup as the Windows baseline. Read the original project's agent guide, roadmap, status and handoff before editing.
- Make an original 3D snowboarding game with responsive carving, controlled momentum, a readable chase camera, and room to choose a line. Build toward a broad mountain with free-roam practice and distinct timed descent and trick sessions.
- Use the local `SnowboardStarter/` Windows demo as a play reference for feel, framing, and presentation. Keep it outside the Unity `Assets` folder and out of commits. The original editable kit and its license would need separate verification if they become available.
- The longer background brief is `C:\Users\diego\Downloads\Echo_Mountain_V3_Agent_Handoff.md`, if available. Use it for project history and rationale. This guide records the current direction and flags open decisions.
- For an implementation task, use the [V3 research and reuse plan](https://dlg309.github.io/ai-game-dev-research/research/v3-unity-reuse.html) to find the relevant source, package and acceptance check. Use the systems and focused tests already present in the [original experiment at `0734794`](https://github.com/dlg309/EchoMountainGame/tree/0734794de0ae6575e9740eca744ea3f13a6f6080).

## First playable milestone

Use the existing PhysicsLabRider scene for controlled checks on slopes, flat ground, dips, jumps, landing and reset. Extend it where a fixture is missing. Use Glacier Pass Jump Practice to check board and camera behavior through the normal game flow.

| Behavior | What to verify in a run |
| --- | --- |
| Carving | Alternating left and right adds bounded speed. Turn reversals take time and the rider leans with the board. At low speed, carving can recover momentum in a shallow dip. |
| Braking | Holding brake brings the rider to a stop on flat ground and keeps them there. Releasing brake lets the board straighten and movement resume. |
| Jumping | Tap and hold produce the same jump power. Each valid press produces one takeoff and one body extension synchronized to it. |
| Spinning | Under the provisional controls, spin input starts a gradual rotation in 180-degree increments. More airtime permits more completed increments. Score completed rotation and keep rotation continuous through touchdown. |
| Landing | A slightly sideways touchdown shows balance recovery and allows the run to continue. Check for heading snaps and repeated ground contact transitions. |
| Camera | The camera follows through the jump and keeps its heading through a rider spin. It widens smoothly with speed and reacts faster to sharp acceleration while keeping the landing readable. |
| Reset | Retry quickly from the scene start. Clear motion, contacts, pending spins, camera state, and any active effects or score state. |

Capture keyboard and gamepad input through Unity Input System. Preserve discrete button events across the render and physics updates. Keep gameplay assists and timings tunable, including carve gain, brake release assistance, spin rate, landing forgiveness, and later grind capture. Record measured or tested values with their units.

## Milestones after the test slope

1. **Rider and presentation.** Develop a slim, stylized rider with a clean head silhouette and no backpack. Keep feet attached to the board while carving, braking, jumping, and landing. Add contact-driven powder spray, tracks, wind, board noise, and landing sounds. Clear contact effects in the air and check cleanup on pause and reset.
2. **Sandbox slice.** Add accessible jumps, straight and curved rails and boxes, repeatable approaches, and safe exits. Grind assistance engages only near the usable surface. Faster entry should produce a faster slide. Check curved travel, exit velocity, and reset mid-grind.
3. **Complete session.** Add clear controls, pause, retry, mode selection, results, and persistence. Keep timed descent, trick challenges, and free roam distinct. Bank trick points on a valid landing and verify each landing scores once. Evaluate ghost and replay against the current scope.
4. **Course workflow.** Verify the current IS218 requirements before building accounts. The handoff calls for sign-in, saving a run, private history, and account updates. Confirm whether this belongs in the game or a companion app. If in scope, verify persistence across relaunch and prove ownership with two accounts and a direct backend authorization check. Keep the research site and project record aligned with the delivered work.
5. **Mountain expansion.** Connect wider slopes and meaningful routes after the sandbox loop works. Verify high-speed contacts, clear landings, camera visibility, and performance in a Windows build.

## Visual direction and package checklist

Use low-poly geometry, cool snow shadows, warm golden-hour light, and thin outlines on the rider and board. Keep the snow fairly clean so changes in slope and landing zones read at speed. Start with a few pines and rocks around one test line.

| Asset or package | Status and intended use |
| --- | --- |
| [Unity Toon Shader](https://github.com/Unity-Technologies/com.unity.toonshader) (`com.unity.toonshader`) | **Pending.** User plans to get it later. Add through Package Manager and test the rider and board materials with URP. |
| [Quaternius 150+ LowPoly Nature Models](https://quaternius.itch.io/150-lowpoly-nature-models) | User reported downloading it. CC0 snowy pines, rocks, and logs. Import only scene assets used. |
| [Quaternius Ultimate Animated Character Pack](https://quaternius.com/packs/ultimatedanimatedcharacter.html) | User reported downloading it. CC0 base for a placeholder rider. Author the snowboard poses around the controller. |
| [Midnight Misfit Free Low Poly Winter Props](https://midnight-misfit-studio.itch.io/free-low-poly-winter-props) | User reported downloading it. Optional signs, fences, and snowfall. Verify the download and editor compatibility. The publisher restricts redistribution of raw models, so keep them out of Git unless the license or permission allows it. |
| [Cinemachine 3](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.cinemachine.html) (`com.unity.cinemachine`) | Recommended for camera follow and damping. Track a target whose heading stays independent of board spins. |
| [Input System](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.inputsystem.html) (`com.unity.inputsystem`) | Recommended for input actions, keyboard and gamepad bindings, and stick dead-zone tuning. Check whether the project template already includes it. |
| [Splines](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.splines.html) (`com.unity.splines`) | Optional when curved rails enter scope. Splines provide editable paths. Grind speed, attachment, and exit behavior belong to the riding controller. |
| [Qwantani Sunset Pure Sky](https://polyhaven.com/a/qwantani_sunset_puresky) | Optional CC0 2K HDR sky for a warm horizon. Use a Unity directional light for the sun and test both together. |
| [Kenney Particle Pack](https://kenney.nl/assets/particle-pack) | Optional CC0 particle textures for contact-driven powder. Use a bounded particle count. |
| [ambientCG Snow 001](https://ambientcg.com/view?id=Snow001) | Optional CC0 snow texture for subtle detail close to the rider. |

Downloaded status comes from the user. Local download paths, imports, and working materials are still unverified. Record the source and license of any imported asset. Preserve Unity `.meta` files and ignore generated caches and local builds.

## Smoothness and verification

- Test feel and frame pacing separately. For feel, check steering response, jump timing, slope seams, and camera motion at multiple render rates. If the rider jitters, test Rigidbody interpolation and camera update timing together.
- Profile a Windows development build during a fast descent with trees, shadows, and brake spray visible. Record the test machine, resolution, scene, and any frame-time spikes. Use Unity Profiler to identify the cost before changing settings. Tune shadow distance, tree detail, and particle count based on the run.
- Record exactly what was checked. Distinguish editor compilation, Windows launch, automated checks, keyboard or gamepad playtesting, and visual or audio inspection. Mark checks as unrun until observed.

## Open decisions

- The December 5 ergonomic controls request specifies held air rotation: W/S for front/back pitch, Q/E for yaw, J/L for Indy/Melon, and S for grounded braking. Preserve continuous multi-rotation combinations and explicit pop; do not reintroduce a single-trick lockout.
- Reproduce the baseline on Unity 6000.3.28f1. Check any required same-stream patch separately from gameplay or art changes.
- Confirm the current IS218 requirements, the location of any account workflow, and which modes, ghost, and replay features belong in the first complete release.

## Session record

### 2026-12-05 - Higher jump for 25 km/h flips

- Changed: tunable 1.6x gameplay pop (6.72 m/s), shared snow/rail impulse, bounded clean-impact budget for the stronger jump, r7 record isolation/preferences. Prior speed, forgiving bails, controls/theme and scene GUIDs retained.
- Checked: final full graphical 124/124, zero failed/skipped. At 25 HUD km/h, actual front/back flips rose ~2.18 m, air 1.333 s, pitch +/-364.7 degrees, Clean/300 each; both also passed at 35. Short-box test now takes off earlier for the higher arc. Windows build exit 0; exact-player menu/Ride/Pause and retained HUD inspected. Evidence: %TEMP%/EchoMountain-HigherPop-Dec05 and docs/QA.md.
- Next: physical feel review in C:/EchoMountainBuilds/V3-HigherPop-Dec05/EchoMountain.exe, left paused (PID 4432). LabRider.cs open in VS Code. Existing builds/records retained; branch v3/asset-and-riding-refresh, base 6a0451a plus uncommitted work.

### 2026-12-05 - Faster riding and more forgiving trick landings

- Changed: 1.15x actual riding preset (ground drive/resistance and reciprocal drag), bounded rotation-based recovery tolerance in landing rules and tilted-collision gate, separate r6 records with preference carryover. Prior ergonomic controls/theme and existing working changes preserved.
- Checked: full graphical 119/119, zero failed/skipped. Matched slope measured 8.679 -> 9.981 m/s (1.1500x), braking retained; seeded tilted double-flip touchdown recovers/banks once, severe crashes still bail. Windows build exit 0; exact-player menu/Ride/Pause and HUD inspected. Evidence: %TEMP%/EchoMountain-Speed-Landings-Dec05 and docs/QA.md.
- Next: physical feel review in C:/EchoMountainBuilds/V3-Faster-Forgiving-Dec05/EchoMountain.exe, left paused (PID 28128). Source landing rules open in existing VS Code; older builds/records preserved. Branch v3/asset-and-riding-refresh, base 6a0451a; changes uncommitted.

### 2026-12-05 - Ergonomic ride and air controls

- Changed: shared W/S pitch, Q/E yaw and J/L grabs; physics-tick ground/air routing for S; HUD prompts in ride order from the control layer. Existing gamepad layout, multi-rotation mechanics, scene GUIDs and alpine theme retained.
- Checked: graphical focused 54/54 and full PlayMode 108/108 passed; Windows build exited 0. Exact-player eight-row HUD and mouse Ride/Pause inspected. Evidence: %TEMP%/EchoMountain-Ergonomic-Dec05.
- Next: physical keyboard/gamepad feel review. New player C:/EchoMountainBuilds/V3-ErgonomicControls-Dec05/EchoMountain.exe left paused (PID 1348); previous player preserved. Input script open in VS Code. Branch v3/asset-and-riding-refresh, base 6a0451a; changes uncommitted.

### 2026-12-05 - Corner gauge, fullscreen scaling and bottom margins

- Changed: quarter-circle corner gauge with stable local transforms, smooth plate/ticks, amber needle and digital readout; unified HUD scale, raised both bottom clusters by 44 reference units, objective card only name/focus. Score/control functions retained.
- Checked: focused graphical suite 21/21 before final bottom-offset change; both Windows builds exit 0. Exact r2 windowed and borderless fullscreen HUD observed: all controls/readouts visible, moving needle contained. See docs/QA.md and %TEMP%/EchoMountain-CornerHUD-Dec05.
- Next: user review. C:/EchoMountainBuilds/V3-CornerHUD-Dec05-r2/EchoMountain.exe, PID 9444, left paused fullscreen. Existing work/builds preserved; no commit made.

### 2026-12-05 - Markup refinement and roster curation

- Changed: seamless scenic main menu and higher sports title/buttons, objective-only run/focus HUD, compact controls/no marker help plate; three-row workshop with larger fitted board/bindings preview and independent graphic/binding palettes; requested 16 outfits hidden (29 riders/four pages), stable IDs with removed-save fallback to ID 1; rider fit 1.65 m with larger full crash support.
- Checked: full graphical 105/105; post-readability UI/customization 19/19. Both Windows builds exit 0. Menu/workshop/roster/HUD/larger-rider rendering and mouse flow inspected. See docs/QA.md, docs/CHARACTER_GALLERY.md, %TEMP%/EchoMountain-Refinement-Dec05.
- Next: user review and incoming design references. Final C:/EchoMountainBuilds/V3-MarkupRefinement-Dec05-r2/EchoMountain.exe (PID 14524); user began interacting, left under user control. Physical riding remains separate. Branch v3/asset-and-riding-refresh plus preserved working tree; no commit made.

### 2026-12-05 - Practice markers and trick feedback

- Changed: supported-snow markers (M/T/Delete; gamepad D-pad Up/Down), cyan ring and HUD cue, retry/reset/replay-boundary cleanup; combined live trick names, airtime/pending points and Banked/Bailed resolution. Roadmap and expansion gates: docs/NEXT_PHASE.md.
- Checked: graphical full PlayMode 103/103; defensive marker shader fallback added afterward. Windows build exit 0; exact-player HUD and mouse pause inspected, no startup errors found. Injected M did not visibly register; physical riding/marker acceptance remains pending.
- Next: physical multi-flip/marker/replay review and rider removal list. Player C:/EchoMountainBuilds/V3-SessionPractice-Dec05/EchoMountain.exe, PID 21808, paused. Evidence %TEMP%/EchoMountain-Markers-Dec05. Existing work/builds preserved; no commit made.

### 2026-12-05 - Recent replay and customization draft

- Changed: per-drop-in session recordings, isolated replay playback/menu entry, continuous multi-flips/spins with multi-rotation scoring, scenic menu capture, Riders/Board Customizer tabs and modular placeholder slots. Roster unchanged pending removal screenshots.
- Checked: broad pre-fix 97/101; fixed released-input flip overshoot and passed all 30 affected checks. Fresh Windows build exit 0; exact menu/customizer rendering inspected. See docs/QA.md and %TEMP%/EchoMountain-Replay-Dec05.
- Next: physical replay/multi-flip review and requested rider curation. Player C:/EchoMountainBuilds/V3-Replay-Customizer-Dec05/EchoMountain.exe, PID 3024, left on Board Customizer. Clips remain session-only, bounded to 170-second segments. No commit made; existing work preserved.

### 2026-12-05 - Shared alpine UI theme

- Changed: centralized palette and rounded state textures, world-only frosted blur, navy vignettes, themed tabs/sliders/buttons, selected rider/drop-in states and readable gallery labels. See docs/UI_THEME.md. Existing terrain/handling and settings portrait removal retained.
- Checked: focused graphical suite 29/29; full graphical suite 99/99; fresh Windows build exited 0. Player: C:/EchoMountainBuilds/V3-AlpineUI-Dec05/EchoMountain.exe. Evidence: %TEMP%/EchoMountain-Theme-Dec05 and docs/QA.md.
- Next: physical input and standalone blur performance. Exact-player menu/settings/gallery/HUD/pause and mouse navigation inspected; player left paused (PID 15132). Branch v3/asset-and-riding-refresh, HEAD 2ff69a0 plus preserved working tree; no commit made.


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

### 2026-12-04: Sol pass and Astra handoff

- **Changed:** Added bounded low speed carve assistance, rider pose and fitting updates, lower camera aim at speed, and board and pause gallery controls on `v3/asset-and-riding-refresh`.
- **Checked:** See `docs/QA.md` for the Unity runs. The reported lock still needs reproduction on the affected Sunset Basin line.
- **Next:** Pause for Diego to switch to Astra. Investigate false bails, landing and balance recovery, and crash clipping together.

Keep the snapshot current and append a dated **Changed / Checked / Next** entry after each work session. Include the branch and commit when useful, a build path when verified, and any blocker with its next concrete action. Keep entries short and place the latest one first.

- **Current milestone** — complete the three-run physical keyboard check of the closer-camera December 7 candidate.
- **Implementation checkout** — **EchoMountainGame**, **v3/asset-and-riding-refresh** from **0734794**.
- **Last recorded build** — `C:/EchoMountainBuilds/V3-Dec7-Candidate/EchoMountain.exe` from `5791d50`. Built and cold-launched successfully; final PlayMode run **70/70**. The scenery r2 player remains unchanged as fallback.
- **Next action** — record the physical three-run result for this exact candidate, then freeze the complete player folder and capture a riding clip.

### 2026-12-03 — Character choices and closer-camera candidate

- **Changed** — fitted Alex and Riley to the existing board rig, added saved pause-menu character and Toon/Cinemachine choices, promoted resources and rail splines, pruned unused Nature/Winter imports and moved both cameras to 5.2 m back / 2.4 m high. Source commit `5791d50`.
- **Checked** — 70/70 main PlayMode tests; rendered motion for all three riders in both scenes and shader styles; closer framing in both cameras; zero unresolved active GUIDs; Windows candidate built and cold-launched. Fallback hashes unchanged. See QA for commands.
- **Next** — physical three-run freeze check is pending because Windows integrity prevents injected player input. Keep the candidate unfrozen until Diego reports the keyboard results.

### 2026-12-03 — V3 Windows and first scenery pass

- **Changed** — switched the V3 player to Sunset Basin only and added the High Traverse pine and rock cluster. Kept the original modes available for editor reference.
- **Checked** — reproduced 66/66 at `0734794`. Diego confirmed the original Windows keyboard loop and the V3 pause, drop-in and reset flow. The scenery revision passed 67/67 and rendered in the Windows player. See `docs/QA.md` for separate keyboard, automated and capture evidence.
- **Next** — retain the named comparison player folders, fit the imported rider in the lab, then compare camera behavior on the same practice line.

### 2026-12-03 — continue in the original game

- **Changed** — moved the active V3 roadmap into the original game's PLANS.md and linked it from its status and handoff. Updated this checkout's direction.
- **Checked** — inspected the original branch, Unity version, package manifest, scene and build entry points, historical QA and player files. Unity and Windows runs were not performed during this planning session.
- **Next** — branch from the original experiment, verify the baseline, then stage art and handling changes independently.

### 2026-12-03

- **Changed** — added the December 7 and 10 build, rehearsal, and fallback plan and the concrete `UnityProject/` import layout to [PLANS.md](./PLANS.md).
- **Checked** — verified the three ZIPs in Downloads, including the nature and rider FBX files and the winter pack's nested `.unitypackage` and license. The repo is still at the planning stage.
- **Next** — when implementation starts, create the Universal 3D project under `UnityProject/` and verify the Windows smoke build before adding the test slope and selected art.

### 2026-12-02

- **Changed** — added the detailed build plan, verified legacy reuse candidates, and kept Unity Toon Shader on the presentation checklist.
- **Checked** — verified the current checkout, the local starter demo, Unity executable files for `6000.3.28f1` and `6000.6.8f1`, the earlier game's source, and the published research page. Unity launch, setup, asset imports, and gameplay checks are unrun.
- **Next** — complete M0 and replace the snapshot with the actual project root, editor version, compile result, and Windows smoke-build result.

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
