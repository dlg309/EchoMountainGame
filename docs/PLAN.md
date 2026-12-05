# EchoMountain3D engineering plan — review draft (2026-11-17)

**2026-11-18 priority update:** the controls, bail, pause and polish R2 slice is complete in code with manual acceptance pending. The current isolated experiment trims high-speed carving yaw after measuring R2; braking distance was already effective, so its force remains unchanged. Landing assistance and camera changes are separate future slices after actual play review. Surface zones remain deferred and disabled.

## Goal and evidence boundary

Ship the smallest polished **Windows, offline, single-player** run: choose a difficulty, ride one readable downhill route with steering and momentum, avoid an obstacle, recover from a crash, see speed/progress, finish, and retry. Keep the existing Glacier Pass and physics labs. Tricks, records, and replay already in the code should remain working, but ghosts, rails, halfpipe, online features, and broader progression are outside this MVP. The older browser game's requirements are reference material, not Unity acceptance criteria.

At audit, `main` is clean at `d399011` (one commit ahead of `origin/main`). The project root has `Assets`, `Packages`, and `ProjectSettings`; `ProjectVersion.txt` pins Unity **6000.3.28f1**. Manifest has URP 17.3.0, Input System 1.20.1, Test Framework 1.6.0, and uGUI 2.0.0. Unity lists 6.3 as LTS and its October 2026 advisory lists 6000.3.27f2 as the patched floor; the recorded 28f1 is above that floor. Recheck advisories before shipping. No Unity editor was running during this documentation audit. Historical QA records 39/39 PlayMode tests on the menu-input commit and a successful corrected Windows build log; **no editor tests, new build, or gameplay were run for this review**. The corrected build exists locally, but its menu interaction, physical keyboard/controller use, save after restart, audio feel, and sustained performance still need observation. Older `PLANS.md`, `STATUS.md`, `HANDOFF.md`, and `PHYSICS_LAB.md` contain historical pending entries; use the latest evidence in `docs/QA.md`, Git, and this plan rather than treating every old pending build as active.

| MVP capability | Current evidence | Remaining gate |
| --- | --- | --- |
| Downhill, steering, gravity/momentum, jump/landing, recovery | `LabRider`, two Glacier Pass lines, physics lab, PlayMode regressions; prior Windows Pine run observed | Human steering/braking, crest/landing feel, reliable crash/restart in corrected player |
| Follow camera | `LabCamera`, obstruction/switch/reset regressions | Manual occlusion, horizon and comfort review on course |
| HUD, finish/retry | `LabHud`, `MountainRun`, results, pause; prior Pine finish/retry observed | Corrected IMGUI menu/keyboard acceptance and readable full run |
| Obstacles/crash | Bail on severe landing and out-of-bounds reset exist; authored firs and visual blocks lack colliders | One clearly signposted, fair, collision-based obstacle and one crash/retry path |
| Difficulty configurations | No selectable difficulty model found; `LocalRunStore.Assist` is a fixed compatibility label | Two small, explicit presets with visible rules and isolated records |
| Extras already present | Spins/grabs/score, local records, in-memory replay, sound/spray, opt-in surface response | Preserve with regression; persistent ghost and replay are **not** implemented |

## Technical decisions

- **Keep Unity Rigidbody + 60 Hz fixed step, URP, Input System, and current IMGUI menus** for this release. Gravity, bounded grip/roll/braking, contact probes, and camera already exist. Replace the UI or physics stack only after an observed defect warrants it. Keep Input Handling = Both while IMGUI and Input System coexist. No backend, multiplayer, paid service, DOTS, or framework migration.
- **Keep current ownership:** `LabRider` owns physical state/contact and samples `SnowSurfaceMap`; `MountainRun` owns run phase, finish and retry; `TrickScore` owns score rules; `LocalRunStore` owns file persistence; `MountainReplay`/`RunRecording` own bounded snapshot replay; HUD, camera, audio and spray read state. Editor builders remain in `Assets/EchoMountain/Editor`; runtime and PlayMode tests have separate assemblies. Add a tiny pure rule/config type only when a second difficulty or obstacle outcome requires it. Avoid a broad rewrite.
- **SOLID where useful:** single responsibility for physics, session, score and persistence; extend behavior through preset data or a surface map without branching through UI; keep pure rule functions independent of scene objects. Interface segregation/dependency inversion are justified only at a real boundary (for example, a replaceable save adapter), not for each MonoBehaviour. Composition with serialized references is sufficient now.
- **Patterns:** existing state machine (`MountainPhase`, rider support/recovery), data-driven strategy via surface coefficients and proposed difficulty presets, and snapshot replay are adequate. Do not add service locators, event buses, or factories for a one-scene MVP. A new ScriptableObject is optional if preset tuning is truly shared by scenes; two immutable definitions in code are simpler initially.
- **Quality gate:** add a small repository `.editorconfig` for whitespace, naming and common C# diagnostics; enable Unity-compatible Roslyn/.NET analyzers only after checking Unity 6000.3 support and baseline noise. Treat compiler errors and new warnings in touched code as failures; run Unity compile, focused test, full PlayMode regression, and Windows build at slice gates. Keep formatting of untouched generated/Unity YAML out of scope. Review allocations in `FixedUpdate` and `OnGUI` with the Unity Profiler before optimization. No lint success is claimed today; no `.editorconfig` or analyzer configuration was found.

## Agile delivery and acceptance

**Theme: Find your line. Ride it better.** Initiative A is a complete, trustworthy descent; B is readable surface and difficulty choice; C is Windows release confidence. Each epic below is a vertical slice with a player-visible story, not a subsystem rewrite.

| Priority / initiative / epic | User story | Measurable acceptance and gate |
| --- | --- | --- |
| 0 — A / close existing build gate | As a player I can start, finish and retry the corrected build. | On a fresh Windows launch, mouse and keyboard operate every primary menu; Pine finishes and Retry restarts at 0% with a reset timer; no player exceptions. Confirm save survives process restart. Record exact build hash/log. |
| 1 — B / visible surfaces | As a rider I can read packed, powder and ice before crossing them and feel the difference. | One owned course variant has aligned visual patches and map bounds; packed baseline unchanged; first supported tick after a boundary uses the new kind; airborne force unchanged; both lines finish/retry. Record version isolation passes; manual Windows pass identifies each zone without debug overlay. |
| 2 — A / fair obstacle/crash | As a rider I can avoid a visible obstacle and recover after striking it. | One obstacle collider matches the visible mesh, has a safe bypass on both lines, produces one crash outcome on a controlled hit, and Retry restores position, motion, pending score and timer. No false crash on normal course traversal. |
| 3 — B / difficulty choice | As a new or experienced rider I can choose a clear assist preset. | Two named configurations with specified steering/brake/landing values, shown before drop-in; same input fixture yields distinguishable bounded response; records/replays compare only matching preset/rules IDs; Retry preserves choice. Avoid claiming a wider progression system. |
| 4 — C / Windows MVP gate | As a player I can finish a comfortable run without setup. | Fresh build passes both lines, obstacle avoidance/hit, crash/retry, finish, pause, HUD and menu; physical keyboard tested; controller marked tested only if available. Review 1080p/60 FPS target with measured frame times and document hardware and limitations. |

The next planned content slice is **priority 1**, after the priority 0 Windows and r3 handling acceptance checks. `SnowSurfaceMap` already resolves half-open world X/Z rectangles by priority (first serialized zone wins ties), and `LabRider` applies packed/powder/ice grip, rolling resistance and braking only when supported. Existing `SurfaceResponseTests` cover classifier, flat motion, braking, flight and reset. No Glacier Pass scene currently assigns a surface map, so course zones and their appearance are not delivered.

Minimum slice: inspect reachable points on both authored lines; generate a separate owned `GlacierPassSurfaces` scene with a few high-contrast powder/ice patches and matching `SnowSurfaceZone` rectangles, refusing to overwrite either scene; assign the map to the rider; add a brief surface label (and only simple audio/spray variation if needed for recognition). Keep ground collision and landing/scoring rules unchanged. Choose boundaries from the actual mesh and rider trajectory, not the example coordinates in the research blueprint. Before admitting altered runs into records, increment the course/rules compatibility version or use a separate course ID, and verify old saves remain readable without mixing record rankings. Replay is in-memory and stores course/rules/assist metadata; confirm metadata changes without changing its physics snapshot playback.

**Record compatibility decision (updated 2026-11-18):** the earlier key `(course="glacier-pass", courseVersion=1, rulesVersion=1, assist="balanced-lab-v1")` remains in `runs-v1.json`. The R2 handling/landing slice uses `rulesVersion=2` and `runs-glacier-pass-c1-r2.json`; schema 1 describes JSON shape, not riding physics. Keep earlier files and backups byte-for-byte untouched, with no automatic best-time migration. A future surface variant should have its own course ID and filename; if it only authors zones under the current response rules, use `(course="glacier-pass-surfaces", courseVersion=1, rulesVersion=3, assist="balanced-lab-v1")`. Bump rules again if surface physics changes. Show records only for the active exact key. If a later change alters route geometry, bump that route's course version; if it alters motion, scoring or assists, bump rules version or the actual assist ID. Do not bump schema unless serialization changes. `RunRecording` carries course/rules/assist metadata but playback is memory-only; it must capture the active key and never be presented as a persistent compatible ghost.

The carving experiment changes motion again, so its key is `(course="glacier-pass", courseVersion=1, rulesVersion=3, assist="balanced-lab-v1")` in `runs-glacier-pass-c1-r3.json`. Keep r1 and r2 files and backups intact, with no migration or best-time comparison across rules versions. No schema change is needed. Editor tests and the Windows build passed; human handling and standalone record-reopen review remain open in QA.

**Surface verification:** one pure Edit Mode test (or keep the existing `[Test]` in PlayMode until an Edit Mode assembly is worthwhile) for exact boundary/overlap behavior; one focused PlayMode transition test for packed→powder/ice, airborne crossing→first supported tick, reset, and unchanged landing award; existing full PlayMode suite once after integration; both authored-line finish/retry checks; then one Windows visual/feel pass crossing each zone with real input. Do not duplicate all coefficient fixtures in another test suite. Compare elapsed times with the recorded Pine 84.49 s / Summit 87.14 s simulated baseline as a diagnostic, not a hard acceptance threshold. Manual review checks patch readability before contact, clear traction change, HUD/audio timing, camera, and no invisible transition. Record exact commands, XML, build result and observations in `docs/QA.md`.

## Test economy and release constraints

- **Edit Mode:** pure classifier, difficulty validation, save comparability and score rules only; create an Edit Mode assembly when pure tests justify it. **Play Mode:** Rigidbody/contact, scene wiring, obstacle collision, transitions, reset and finish. **Manual Windows:** controls, visual readability, camera, sound, perceived traction, UI and performance. Use focused tests during a slice and a single full regression at its gate; avoid duplicating the same rule in all three layers.
- **Research site:** the supplied GitHub Pages reference is a separate research artifact. Its URL could not be fetched in this audit, so its live content is not asserted; use the checked-in `agent-context/01-GAME-IDEAS.md` for the surface blueprint. GitHub Pages is suitable for static research notes/screenshots, with no game backend. Do not publish the Unity project or player there by default. An optional Web build needs the Web module, build size/performance/input testing and a hosting trial: Unity 6.3 requires correct compression headers or decompression fallback, and GitHub Pages provides static hosting with a 1 GB published-site limit and soft bandwidth limits. Windows remains the acceptance target.
- **AI context:** start each slice from `AGENTS.md`, this plan, latest `STATUS`/`HANDOFF` and relevant `QA` section; inspect only touched source/tests. Keep a short decision, exact command/result, commit and next action at each checkpoint. Preserve `.meta` GUIDs, scene assets and unrelated work; use a separate QA checkout if the project is open, never force a lock. Update `PLANS.md` only when milestone scope or completion actually changes.

Sources checked 2026-11-17: [Unity 6.3 support](https://unity.com/releases/unity-6/support), [Unity security advisory](https://gw-prd.hexagon.unity.com/security/unity-emudhra-compromise), [Unity 6.3 Web deployment](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/webgl/building-distribution/deploying), [GitHub Pages overview](https://docs.github.com/en/pages/getting-started-with-github-pages/what-is-github-pages), [GitHub Pages limits](https://docs.github.com/en/pages/getting-started-with-github-pages/github-pages-limits).

# Echo Mountain V3 implementation plan

**December 3 direction change.** Continue in the existing **EchoMountainGame** Unity project from the local experiment at **0734794**. Its **PLANS.md** carries the active V3 roadmap. The sections below preserve the earlier design, milestones, and test cases. The original project's root and existing package setup supersede the fresh-project and **UnityProject/** setup steps below.

**Planning baseline: December 2, 2026.** Build an original Windows-first Unity snowboard game that rewards picking a line, linking turns, and landing tricks. Start with one small run where the board, camera, and inputs feel good together. Expand into free roam, timed descent, and trick sessions once that run is repeatable.

This is the build plan. Use [AGENTS.md](./AGENTS.md) for session status and the [published V3 research](https://dlg309.github.io/ai-game-dev-research/research/v3-unity-reuse.html) for source links, package details, and license notes. The older [Unity experiment at `0734794`](https://github.com/dlg309/EchoMountainGame/tree/0734794de0ae6575e9740eca744ea3f13a6f6080) provides reference code and historical tests. It has a separate history from this checkout.

## December 7 and 10 presentation plan

Aim for **one short, repeatable Windows riding demo on December 7**. Use the time before December 10 to address the biggest issue found during rehearsal or the first presentation. These are targets. Label each feature and check by what the frozen build actually does.

| Target date | Deliverable and decision |
| --- | --- |
| Thu, Dec 3 | Finish planning, confirm scope, and inventory packages and downloads. |
| Fri, Dec 4 | Create and open the Universal 3D project, check the build target, run a Windows smoke build, and start the slope, camera and keyboard reset. |
| Sat, Dec 5 | Make one demo route rideable. Verify steer/carve, brake hold and restart, jump and landing, and reset. Add a basic controls overlay. Add a few trees and rocks once the route works. |
| Sun, Dec 6 | Freeze the Dec 7 candidate after a cold Windows launch and three consecutive keyboard runs. Rehearse the demo and capture a short video from that exact build. Keep the entire player folder or a ZIP of it. |
| Mon, Dec 7 | Show the frozen build and describe verified features. Use its capture if the live setup fails. If the build misses the gate, present the latest verified prototype footage or the design and test plan, clearly labeled. Record feedback. |
| Dec 8–9 | Fix the highest-impact issue from the first rehearsal or presentation. Rebuild, replay the same loop, and keep the Dec 7 build as a fallback. Add at most one demo-ready improvement if the core checks pass. |
| Thu, Dec 10 | Show the latest verified build, the change prompted by feedback, and what the retest showed. Keep both the Windows build and its capture ready. |

**First playable scope.** One scene with a drop-in slope, flat brake area, small jump, clear landing, and reset point. Put the player straight into the lab with keyboard controls, a placeholder rider and board, a stable chase camera, and on-screen controls. The demo loop is steer or carve, brake to a stop, release and ride again, jump, land, and reset. A shallow dip, a clean 180° attempt, a speed display, and polish can join the presentation build if verified. The full M1 lab still includes their acceptance checks. The larger mountain, grind park, accounts, and replay follow in later milestones.

**Rehearsal checks.** Start from the packaged Windows executable with Unity closed. Check that the scene loads and the keyboard works. Run the core loop three times and check that reset clears speed and does not leave the camera behind. Try one jump tap and one hold to check for a single pop per press. Look for camera jumps, missed inputs, and bad materials during the run. Record the editor version, build path, machine, date, and each pass/fail. If the presentation uses another PC, test the complete player folder there. Record a 30–60 second backup capture of the same route.

### Put downloaded assets inside the Unity project after setup

Use **Unity Hub → Projects → New project → Universal 3D** to create the project on the selected Unity 6.3 LTS editor. For the quickest Hub setup in this nonempty checkout, choose the existing `Echo-Mountain-V3` folder as **Location** and enter `UnityProject` as the project name. Check the resulting path is `Echo-Mountain-V3/UnityProject/` and contains `Assets`, `Packages`, and `ProjectSettings`. The repository root holds the docs and the existing Windows starter demo. Runtime scripts and scenes belong under `UnityProject/Assets/EchoMountain/`.

| What is available | Import path and priority |
| --- | --- |
| `Ultimate Nature Pack by Quaternius.zip` | Keep the ZIP in Downloads. Extract selected FBX models into `UnityProject/Assets/ThirdParty/Quaternius/Nature/`. The archive contains `FBX/PineTree_Snow_1.fbx` and `FBX/Rock_Snow_1.fbx`. Start with one or two variants and bring in any required material or texture files. |
| `Ultimate Animated Character Pack` ZIP | Extract one selected FBX and its required texture or material into `UnityProject/Assets/ThirdParty/Quaternius/Rider/`. Verify the model, scale, and rig in Unity. Keep a primitive rider available for early testing. |
| `Cozy-Winter-Props-Unity6-URP-1.0.zip` | Extract `Unity/Cozy-Winter-Set-Unity6-URP-1.0.unitypackage` outside the repo. Test it in a scratch project with the same editor via **Assets → Import Package → Custom Package**. Its license restricts redistribution of source assets, so keep the presentation scene independent of this optional pack. |
| Input System and Cinemachine | Install inside the open Unity Editor using **Window → Package Manager → + → Install package by name**. Check for `com.unity.inputsystem` first, then add `com.unity.cinemachine` if needed. Unity records registry dependencies in the project package files. |
| Unity Toon Shader | **Pending.** Install `com.unity.toonshader` through Package Manager when ready and test a single rider or board material in URP. Use the template's URP materials for the first build if the shader is unavailable. |

Keep the original ZIPs outside the project. Use the Unity Project window to move assets after import so their metadata travels with them. After each import, check the Console, material appearance, and the scene in Play Mode. [Create a URP project](https://docs.unity3d.com/6000.1/Documentation/Manual/urp/creating-a-new-project-with-urp.html) · [Import local Unity packages](https://docs.unity3d.com/6000.3/Documentation/Manual/AssetPackagesImport.html) · [Install a package by name](https://docs.unity3d.com/6000.3/Documentation/Manual/upm-ui-quick.html)

## 1. Start here

| Order | Work | Evidence to record before moving on |
| --- | --- | --- |
| 1 | Create a fresh **Universal 3D** project in the single `UnityProject/` subfolder in the existing Git tree. Record the actual project path in `AGENTS.md` and the README. | Actual project root and `ProjectVersion.txt`, clean editor import, empty-scene Play Mode, and a launched Windows x64 smoke build. |
| 2 | Create one `RidingLab` scene and a simple rider prefab. Set up the first reset point, ground contact, downhill slide, steering, brake, and one damped camera. Use a simple collider and a separate visual board. | Fresh launch into the slope. A player can steer, stop, resume, and reset without a stale camera or momentum. |
| 3 | Add the shallow dip, flat brake pad, jump, landing strip, and a taller jump for comparison. Add single-press takeoff, requested spins, and recovery. Keep the route clear and give each test feature a quick reset position. | Repeatable runs proving the core behaviors in section 5, including a 180° attempt and a longer-airtime attempt. Record the first keyboard playtest. |
| 4 | Establish a baseline on the same Windows test route at multiple frame caps. Add the slim placeholder rider and first pass of visual and audio feedback after motion is readable. | A trace of input, physics, and frame time with a short capture showing carving, braking, a jump, and recovery. |

**Editor recommendation.** `6000.3.28f1` and `6000.6.8f1` were found on disk with `Unity.exe` present. Start by evaluating **the installed 6000.3 LTS stream**, since it matches the version used by the legacy source and tests. Before pinning the exact editor, verify launch, license, Windows build support, and any applicable patch decision. The winter-props publisher checked its Unity package in `6000.6.8f1`. If those prefabs fail to import on the selected editor, use the available source-format assets where the license allows or skip that pack for the first scene. Verify each import in the chosen project instead of selecting an editor based on a decorative asset.

**Source hygiene.** Stage Unity project settings, the package manifest and lockfile, source assets and `.meta` files. Ignore generated caches, build output, and `SnowboardStarter/`. Keep licensed local-only source assets out of Git and keep tracked scenes free of required references to them. Record approved third-party imports with source, version, license, and files used. The local starter demo is useful for observing control, framing, and feel if it launches.

## 2. Define the player loop

A first-time player should be able to start a game, learn steer/brake/jump, follow a readable line, land a trick, see feedback, and retry without searching menus. A returning player should be able to practice an obstacle or compare a completed run to a previous one. Free roam should have a wide enough slope to turn and several reachable practice lines with clear recovery paths. Course times and trick scores should each reflect their own mode rules.

| Mode | First version | Later improvement |
| --- | --- | --- |
| Practice / free roam | Start at a visible drop-in. Reset to a practice marker. Use jumps and rail lines repeatedly. Ride without a forced finish. | More connected areas, quick access to drop-ins, and optional session markers. |
| Timed descent | Start, optional route split, finish, time, top speed, and retry. Use a versioned route ID for comparisons. | Previous or best-run visual ghost after records and replay work across restart. |
| Trick session | One authored park line, completed tricks, landing feedback, banked score, and retry. | Combo timer and multiplier tuning, more grabs, and new lines after the basic park supports useful repetition. |

**Provisional lab controls.** Use the legacy mappings as the first keyboard/gamepad trial where they fit. Keep the bindings in one Input System action asset so they are easy to revise. Suggested keyboard controls are A/D or arrows for steer, S or down for brake, Space for jump, Z/C for spin, R for reset, and Esc for pause. Suggested gamepad controls are left stick for steer, left trigger for brake, south button for jump, right stick X for spin, east button for reset, and Start for pause. Prompt labels should reflect actual bindings. Tuck and grabs can enter after the basic ground/air loop. Revisit mappings with the user when deciding how repeated 180° spins should be requested.

## 3. Give each system one owner

Start with the few components the test scene needs. Add session, scoring, recording, and rail components when there is a playable caller for them.

| Owner | Reads and produces |
| --- | --- |
| Input | Reads the active device. Supplies current steering and brake values and timestamped one-use jump/reset transitions. One action source serves the rider, while menus use a UI action map. Clear latched values on pause, reset, focus loss, or active-device disconnect. |
| Rider physics | Owns the Rigidbody and board contact. On the fixed step, consumes input, resolves ground/air/grind, and applies bounded forces and movement assistance. Emits takeoff, landing, grind enter/exit and reset transitions with enough context for listeners. |
| Landing and trick rules | Read completed motion, impact, board/travel alignment, and support. Separate landing recovery from score recognition. A landing can preserve momentum and play a balance animation even if a partially completed trick earns zero points. |
| Presentation | Reads rider state and one-shot transitions. Owns mesh pose, binding targets, camera target, powder, tracks, and audio. Use a follow heading derived from stable travel and route direction. A visual spin changes the rider pose without steering the camera around the rider. |
| Session, results and storage | Own the run phase, immutable result, retry, save, settings and record policy. Reset produces a new attempt. Use one attempt ID to prevent duplicate reward or save events. Add a local or remote storage boundary when there is a real second caller or storage target. |
| Replay and ghost | Sample bounded presentation snapshots plus metadata from the active session. Playback controls only the replay representation. A ghost has no gameplay collision, score submission, or control over the current run. |

### Motion rules for the riding lab

- **Support and terrain.** Track supporting normals separately from collision impacts. Keep gravity and travel along the slope. Reduce sideways slip in board space with bounded grip, and keep visual alignment smooth over changes in slope. Confirm launch and landing transitions across the terrain seam before adding complex geometry.
- **Alternating carve gain.** Start with an input dead zone, a progressive edge transition, and a minimum meaningful turn. Grant bounded acceleration from alternating accepted edges while supported, with a low-speed entry path so a shallow dip can be escaped. Test spam, sustained one-direction input, braking, and airtime separately. Cap the assistance rather than clamping all real downhill momentum to the same value.
- **Brake and restart.** Give held brake priority over carve and restart assistance. Add controlled deceleration and hold on flat snow. On release, blend board alignment back toward travel or a stable downhill heading. At a flat stop, a small speed-limited assist gets the rider moving again. Keep the brake pose and powder tied to braking load and contact.
- **Jump and spin.** Buffer a press for one valid pop and consume it once. Takeoff impulse is independent of hold duration. For the first lab, jump only rotates after spin input. Test a short press for one smooth 180° increment. A held direction may provisionally queue another increment when appropriate airtime remains, with repeated presses evaluated as an alternative. Track signed accumulated rotation across the angle wrap and count completed increments. Avoid a last-frame snap or using a request itself as score evidence. Preserve momentum and permit recovery if the jump ends during an increment.
- **Landing and switch.** Classify a single touchdown after credible airborne motion and stable support. Sample impact, upright alignment, approach direction and residual spin. Treat regular and switch as valid stances when alignment warrants it. Use a visible compression and balance recovery for imperfect landings. Validate severe collisions separately before setting stricter bail rules.
- **Reset and pause.** Reset board pose and linear/angular velocity, pending action edges, contact and grind state, trick state, session timers, visual smoothing, trails and audio. Pause suspends the run and requires deliberate resume after focus loss or active controller disconnect. Flush stale input when control returns.

## 4. Reuse the smallest piece that fits

Check ownership, license, dependencies and the exact source revision before bringing older files into V3. For each candidate, run the relevant check in the lab before adopting the next dependency.

| Reference from the older game | What to carry forward | V3-specific change |
| --- | --- | --- |
| `LabLandingRules.cs` and `MountainTrickTests.cs` | Start with the compact clean/recover/bail input contract and switch-symmetry cases. | Retune thresholds after real launches and landings in the new scene. Decide score forgiveness separately from remaining upright. |
| `LabRideControls.cs`, `LabRider.cs`, `LabRiderTests.cs`, `HandlingExperimentTests.cs`, `InputContinuityTests.cs` | Use probe, pop-buffer, input continuity and turn fixtures as references. | Evaluate a focused motor port in the blank lab. Bind UI and play through Input System. The legacy test requiring both input backends describes an old menu dependency. |
| `TrickScore.cs` | Use one-shot landing settlement and pending/banked score cases as references. | The old recognition only checks 180° and 360° bands. Evaluate continuous unwrapped rotation and count all permitted increments, including 540° and beyond when the jump allows it. Defer legacy flip rules. |
| `LabCamera.cs` and `CameraObstructionTests.cs` | Reuse smoke checks for look-ahead, camera yaw and obstruction. | Compare a single Cinemachine camera with the lab's travel heading. Tune position damping, obstruction and speed/acceleration FOV separately. |
| `FreeRoamRailRide.cs`, `FreeRoamMap.cs`, `FreeRoamTests.cs` | Reuse valid top-contact, approach gating, bounded assist and launch-off scenarios. | The old helper uses one straight surface axis. Start with one straight cap, then use distance and a local tangent along a spline for curved travel. Use one speed controller, preserve entry speed and exit tangent, and clear attachment on reset. |
| `LocalRunStore.cs` and `RunRecording.cs` | Inspect atomic save/recovery ideas and bounded, interpolated snapshots. | Replace old course defaults with explicit route/rules/schema metadata. Compare results only across compatible route revisions, mode, and assist settings. Keep ghost snapshots non-interactive. |
| `AccountService` and `AccountService.Tests` | If required, compare the local ASP.NET Core/SQLite prototype before creating a new backend. | Verify actual provider, hosting, ownership, failure/retry, cross-account checks, and persistence. Keep scores private and unverified unless a separate validation system is approved. |

## 5. Record checks that prove the build is playable

The checks below are planned. Capture actual measurements from the chosen scene before setting release tolerances. The test scene should use the same rider prefab, actions, physics and camera as the normal game entry points.

| Check | Fixture and evidence |
| --- | --- |
| Carve speed and low-speed recovery | From the same start and elapsed time, compare coast, alternating turns, held steer and rapid input chatter. Log speed over time, turn reversal timing, accepted edge events, and dip exit. Check that brake and air suppress carve assist. |
| Brake priority and restart | Enter the flat pad at a repeatable speed. Log stop distance and drift while held, then release and observe alignment and resumed travel. Repeat in both stances and after a low-speed reset. |
| Pop, rotation and landing | Compare tap to hold from the same point. Log pop count, takeoff velocity, airtime, total angle and landing classification. Use the taller jump to demonstrate additional completed 180° increments. Check a partial spin and a mildly sideways landing for recovery. |
| Device continuity | Tap jump between physics ticks where practical, hold over several ticks, and rapidly retry. Test focus loss, gamepad unplug/reconnect, and keyboard fallback. Each valid press is consumed once, and input resumes only with player intent. Record physical keyboard and controller separately. |
| Camera and pose | Capture the same carve reversal, takeoff, spin and landing from the normal chase camera. Inspect yaw changes, target loss, obstruction, board/binding alignment and visible recovery. Offer a reduced motion setting before polishing camera effects. |
| Rail and box contact | Compare near-edge vs outside-grace approaches, two entry speeds, both directions, curved exits and reset mid-grind. Log entry/exit speed, active rail, and tangent along the path. Verify one valid landing can bank a completed grind once. |
| Session and persistence | From a cold Windows launch, finish, review, save, close, reopen, and locate the result. Retry or replay and confirm one result per attempt. Verify incompatible route/rules versions stay distinct and invalid local data has safe recovery. |
| Performance and feel | Use the same fixed-tick replayable input trace at proposed 30/60/120 render caps where achievable. Record actual caps, simulation tick, initial state, final position and speed, and takeoff/landing/reset counts. Separately profile a real descent with foliage and powder on screen. |

**Instrumentation.** Record fixed tick and render cap, input edge and consumption times, support count, speed, board/travel headings, measured air rotation and landing type. For performance, identify build, hardware, resolution, median and 95th-percentile frame time and recurring hitches. Use the 1080p/60 FPS target from the handoff as an initial evaluation point. A 60 FPS frame is about 16.7 ms. Set acceptance tolerances from the measured route and hardware after the first run. The legacy [QA record](https://github.com/dlg309/EchoMountainGame/blob/0734794de0ae6575e9740eca744ea3f13a6f6080/docs/QA.md) identifies a park hitch and render-cap-dependent travel. Probe those failure modes in V3 even when averages look good.

**Measurement order.** Compare player builds first for reproducible performance. Use a development build with Unity Profiler to find CPU, rendering, memory or physics costs. Try one measured change at a time, such as limiting particles, reducing long-distance shadows, using tree LOD, or removing allocations from the HUD update. Record the before/after trace and inspect the resulting visuals at speed. Keep editor compile, automated tests, build/launch, visual inspection, and hands-on playtesting as separate evidence.

## 6. Expand in this order

| Milestone | Deliverable and release evidence |
| --- | --- |
| M0 — Unity setup | Fresh Universal 3D project in this Git checkout, verified editor and packages, clean import, Windows smoke build, recorded launch path and commands. |
| M1 — Riding lab | Ground movement, dip recovery, brake/restart, single pop, requested spin, forgiving landing, camera, pause, and repeatable reset. Pass the applicable lab checks and play one Windows run with a physical keyboard. |
| M2 — Rider feedback | Slim rider with no backpack or side emblem, attached board and bindings, warm sun/cool snow, toon outlines when installed, readable lean/brake/pop/recovery, snow spray and tracks, wind, snow/landing audio, and separate levels. Verify the effects stop or suspend correctly on air, pause and reset. |
| M3 — Sandbox slice | One open run with connected jump and practice lines, straight and curved rails and boxes, and quick drop-ins. Begin with visible collision surfaces and safe landings. Confirm capture, exit, repeated practice, and accessible reset from a deep trap. |
| M4 — Complete session | Mode menu, tutorial cues, settings, HUD, results and save/retry. Give descent, trick and practice their own success criteria. Add previous/best ghosts after snapshot and record compatibility pass. Test cold launch through saved result and return to the menu. |
| M5 — IS218 account decision and delivery | Check the current course SPEC during M0. If account work is required, choose the game or companion UI early, evaluate the existing prototype, and schedule the work alongside M3/M4. Verify sign-in, completed run save, private history, account update, sign-out, retry and two-account authorization. Record the selected data flow, design-pattern comparison and observed tests on the research site. |
| M6 — Wider mountain and release candidate | Expand to broader slopes, useful routes and landmarks after the park and complete session pass. Validate free roam and both scored modes, performance, sound, controls, legibility and docs in an identified Windows build. Update README controls, build instructions and known limits with actual evidence. |

### Import order

1. **M0/M1:** URP from the template, Input System, one Cinemachine camera, and Unity Test Framework. Use primitive geometry first or ProBuilder if it speeds up the test track. Confirm the template's package versions before adding anything.
2. **M2:** Import a small representative set of CC0 Quaternius models, Kenney particles, and a low-resolution sunset sky or restrained snow texture if useful. Add Unity Toon Shader when available and test it on rider and board first. Evaluate Animation Rigging only if the chosen rider needs binding IK.
3. **M3 and later:** Add Splines when the straight rail works and the curve needs an editable path. Use optional resort props or winter prefabs only with compatible materials, measured rendering cost, and clear redistribution terms. Leave paid controllers and broad content packs for a specific gap with a side-by-side test.

## 7. Decisions to revisit with evidence

| Decision | When it matters |
| --- | --- |
| Automatic spin on a plain jump, explicit spin, and how to request additional half-turns | Test the provisional explicit-spin control on the lab jump, then confirm with the user before committing tutorial text or changing scoring. |
| Landing forgiveness and severe wipeouts | Evaluate normal, off-axis and high-impact landings on the new geometry. Keep ordinary recovery in the first playable build and treat elaborate bail animation as later work. |
| V3 launch location for accounts, remote provider, scope and costs | Check the actual course requirements at setup. Use the researched alternatives after a needed decision is confirmed. |
| Best-run ghost, replay depth, larger-world content and extra tricks | Prioritize after a full session, reliable local saves and a usable sandbox. Compare visible player value with implementation and test cost. |

## 8. Handoff for the next agent

1. Read the current session record in [AGENTS.md](./AGENTS.md). Pick the earliest milestone with a missing exit check.
2. For that check, open the smallest relevant source or fixture, identify one dependency or reusable module, and make the change through the real scene or menu entry point.
3. Capture the result and limits. At the end of the session, update **Changed / Checked / Next** with the editor/commit/build, measured behavior, and one concrete next action. Update this plan when the chosen design or milestone exit criteria actually change.

**Current next action:** reproduce the existing EchoMountainGame baseline on the recorded editor, verify the Windows loop, and continue with the riding lab in that repository.
