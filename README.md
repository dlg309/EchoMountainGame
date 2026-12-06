# Echo Mountain

The V3 Windows player drops you directly into **Sunset Basin Free Roam**. Open `Assets/EchoMountain/Scenes/SunsetBasin.unity` for editor play, or choose **Echo Mountain → Build Windows with Free Roam** to build the standalone player.

The current riding preset uses a 1.15× speed multiplier and a 1.6× pop preset (6.72 m/s upward impulse). Trick landings gain bounded recovery tolerance as measured flips/spins accumulate, reaching the maximum at two total revolutions. Marginal landings recover for reduced points; inverted boards and extreme impacts still bail. The taller-jump rules use a separate r7 record book; earlier records remain intact and sound/line preferences carry forward.

## Optional private account prototype (historical Review 2 player)

The existing offline game and local records remain available. To use private account history on this PC, run the local ASP.NET Core service with .NET 10:

```powershell
dotnet dev-certs https --check --trust
dotnet run --project AccountService/EchoMountain.Accounts.csproj

& ".\Builds\Review2-Accounts\EchoMountain.exe"
```
The service listens on `https://localhost:7186` by default and creates `AccountService/bin/.../accounts.db` on first run. For a different HTTPS endpoint, set `ECHO_ACCOUNT_URL` for the game and `ECHO_ACCOUNT_URL` plus `ECHO_ACCOUNT_DB` for the service. Keep the database, its backups, and the HTTPS certificate outside Git. No public host is configured.

In the Glacier Pass menu or Results screen, select **Account [O]**. Sign up with an email, 12-character password, and display name, then sign in. Tab moves through account fields; Enter signs in and Ctrl+N creates an account. After a finished Pine, Summit, or Jump Practice run, open Account and select **Save result** (or Enter). **History [H]** shows private recent runs and personal bests. **Settings [S]** changes the display name (Ctrl+Enter saves); **Sign out [L]** revokes the current session. Escape closes the account panel. The service must be running for these actions; offline riding still works when it is unavailable. Sessions are held only in game memory and expire server-side after 12 hours.

Saved scores are personal and unverified because the server cannot prove a Unity client's trick or physics values. Free Roam has no completed-run save. See [Review 2 plan](docs/REVIEW2_IMPLEMENTATION.md) and [QA](docs/QA.md).

Glacier Pass is an 860 m snowboarding course for Windows. Ride the smooth **Pine line**, take the marked rollers on the **Summit line**, or use **Jump practice** for a shorter Summit run with a 250-point target.

## Free Roam in Sunset Basin

The **High Traverse** has open snow and rolling jumps. **West Ridge** has longer approaches and steeper landings. **Switchyard** has a wide box, two narrower rails, and side jumps. All three drop-ins lead into the same mountain. Pause with **Esc** or gamepad **Start** and pick a drop-in with **1–3** or the on-screen buttons. Press **R** or gamepad **B** during a ride to reset to your current drop-in. Crashes also return you to that drop-in. Banked points stay with you until you quit. The pause panel includes **Quit to Desktop**. Choose **Character gallery** to browse 45 Ultimate Character Pack riders across six pages. Click a portrait to select its original outfit and colors, or change board graphics, **Toon shading** and the **Cinemachine camera** beside the gallery. Choices save locally. See [the character guide](docs/CHARACTER_GALLERY.md). Both camera options use the closer 2.6 m follow distance and 1.7 m height.

At a rail, follow the teal markers, pop onto the solid top, and land with the board in line with the rail. Take off earlier for short boxes/rails with the taller pop. Ride off the end or pop out. Grind points bank after the snow landing. The sandbox has no race clock or finish line.

### Play mode checks

- **High Traverse and West Ridge** — build speed, take the marked jumps with and without a pop, and check that the camera shows the landing early.
- **Switchyard** — try the wide box first, then the narrower rails. Approach from the side once to check that the board makes physical contact without starting a grind. Try riding off, popping out, and linking two features.
- **Recovery** — compare aligned, sideways, and switch landings. Bail or press **R/B** and confirm the rider returns upright with banked points and a clear camera.
- **Visibility and performance** — watch the board and limbs against the sunset and in the fir shadows. Use the Unity Profiler to compare CPU/GPU frame times at the summit, through a grove, and across the park.

## Play Glacier Pass in the historical player

Run `Builds/EchoMountain-Customization/EchoMountain.exe` from its full build folder. Choose a line and select **Drop in**, or select **Jump practice**. Results show time, top speed, and banked trick points. Use **Retry** to repeat the same route or practice segment.

Select **Customize rider and board** on the Glacier Pass menu to choose jacket, pants, helmet, and goggle colors. Topside and underside snowboard graphics can be selected separately; bindings match the topside. The color and graphic swatches update as you choose. Select **Done** before riding. Your look is saved on this PC and appears in Pine, Summit, Jump Practice, and Free Roam.

The table below describes current source bindings; historical builds keep their original controls. The riding bindings also apply in Sunset Basin.

| Action | Keyboard | Gamepad |
| --- | --- | --- |
| Choose a line | Left/Right | D-pad Left/Right |
| Drop in or retry | Enter | South button |
| Start jump practice | P | North button |
| Steer | A/D or Left/Right | Left stick |
| Brake (grounded) | S or Down | Left trigger |
| Pop | Space | South button |
| Spin in the air | Q / E | Right stick Left/Right |
| Frontflip / Backflip (airborne) | W / S | Right stick Up / Down |
| Hold Indy / Melon (airborne) | J / L | Right/Left bumper |
| Reset | R | East button |
| Pause or resume | Escape | Start |

The on-screen Pause button freezes the run and trick timer. Sound can be switched off from the menu or ride display. Gamepad actions have been tested with a virtual device. Current source pauses when the active controller disconnects or the window loses focus; reconnecting does not resume automatically. Ride prompts follow keyboard/gamepad use. Camera obstruction handling keeps the view in front of solid obstacles; heavily enclosed spawn points still need manual review.

### Scoring

From Results, select **Replay [V / gamepad West]** to watch the current completed attempt. Space/South pauses; arrows/D-pad seek five seconds; use the slider and 0.5x/1x/2x buttons for review. H/North hides or restores the overlay; Escape/East returns to Results. Replay uses recorded motion and poses, disables collisions and riding, and leaves scores and records unchanged. Recordings are limited to three minutes and remain in memory until retry or exit. Saved ghosts and replay files are still pending.

Completed runs also update local previous, fastest, and highest-score records for each line and jump practice. The practice target, sound preference, and last-selected line survive restart. Saves use a versioned JSON file with a backup under Unity's persistent data folder; invalid or incompatible data produces a visible notice. Editor tests use separate temporary stores.

A completed 180 earns 180 base points and a 360 earns 360. Continuously holding an Indy or Melon for 0.15 seconds adds 80 or 90 points. Release the spin input before touching down so the board can settle. The in-air display shows rotation and pending base points.

A clean landing banks the points. A recovered landing earns half and ends the chain. A bail earns zero. Different clean tricks within eight seconds build a multiplier from ×1 to ×1.75. Consecutive repeats earn 60% of their usual value and restart the chain. For example, a clean 180 Indy starts at 260 points, followed by a clean 360 Melon for 562 points at ×1.25.

Press a flip direction with the pop or in the air. Hold it to chain multiple flips during long airtime; spins and grabs can be held alongside flips. Each completed frontflip or backflip adds 300 base points on a valid landing. S brakes only while grounded and pitches backward only while airborne. The steeper Glacier Pass opening starts a new Pine and Summit record book. Sound and line preferences carry over, along with Jump Practice results from the previous r5 book.

## Edit, build, and test

Open the repository with Unity **6000.3.28f1**. The default player scene list contains Sunset Basin. The Free Roam build targets `Builds/SunsetBasin-V3` if that folder is free. To choose a fresh output in batch mode, pass `-echoBuildOutput <path-to-EchoMountain.exe>` with `-executeMethod EchoMountain.EditorTools.LabBuild.BuildWindowsFreeRoam`. Failed builds keep partial output in a sibling staging folder so the requested path remains retryable.

The rider lab remains at `Assets/EchoMountain/Scenes/PhysicsLabRider.unity`. Run **Window → General → Test Runner → PlayMode → Run All** in Unity. See the [QA record](docs/QA.md), [milestones](PLANS.md), and [snowboard research blueprint](agent-context/01-GAME-IDEAS.md).
