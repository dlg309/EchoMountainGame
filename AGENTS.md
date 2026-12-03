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

- Spin controls are provisional. The current working design is an ordinary jump plus player-requested spins in 180-degree increments. Confirm whether the user wants every jump to rotate, and whether additional spins use held input or repeated presses, before finalizing the bindings.
- Reproduce the baseline on Unity 6000.3.28f1. Check any required same-stream patch separately from gameplay or art changes.
- Confirm the current IS218 requirements, the location of any account workflow, and which modes, ghost, and replay features belong in the first complete release.

## Session record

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
