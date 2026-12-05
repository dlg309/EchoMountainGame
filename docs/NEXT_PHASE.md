# Next development phase: repeatable practice

## Deliver first

1. Session marker: M / D-pad Up places the current supported snow pose; T / D-pad Down returns to it with cleared motion, tricks and contacts. Delete clears it. A cyan world ring and compact HUD caption identify its state. Placement while airborne, grinding, recovering, paused or replaying is rejected. Marker retry finalizes the previous replay segment and starts the next under the same drop-in. Changing drop-in or returning to the main menu clears it. Ordinary reset remains available.
2. Trick feedback: cumulative flips/spins and grabs form a live combination name, with airtime and pending points. Landing resolves to Banked plus awarded points and multiplier, or Bailed with no award. Recovered landings retain the existing reduced award. Pending rotations and airtime clear on resolution/reset.

## Gates before mountain expansion

- Automated: marker pose/reset/replacement/clear, motion and pending-state cleanup; disabled input during pause/replay; replay per-drop-in isolation/seek/exit; completed multi-rotation scoring; single-flip clean/recovered landings; complete regression.
- Physical keyboard/gamepad: place and retry a snow marker approaching each course's jump/rail; retry after a bail, after braking, and after changing direction. Verify world ring, camera framing, pause/resume and no stale input.
- High Traverse acceptance: deliberately execute and release single/double/triple front- and backflips, then spin-plus-flip combinations. Record input, measured rotation, lowest clearance, landing result and score; verify a deliberately inverted touchdown bails. Simulated input and scoring checks do not substitute for this physical gate.
- Replay acceptance: record each drop-in, enter/seek/pause/exit repeatedly; verify zero velocity, normal steering/pop, chase camera recovery, HUD and marker restrictions. Repeat after bail and marker retry.
- Rider curation: await the user's exact removal screenshots/IDs. Hide excluded models through a curated list preserving saved IDs; remap a removed equipped option to an explicit fallback. Verify pagination, thumbnails and both customization tabs. Do not infer removals from illustrative mockups.

## Planned after these gates

| Order | Feature | Acceptance target |
| --- | --- | --- |
| 1 | Persistent replay library | Versioned disk files, safe atomic replacement, bounded size/duration and malformed-file handling; launch/relaunch retains a latest clip for each drop-in. Library shows drop-in selector, captured thumbnail, duration and score. |
| 2 | Drop-in challenges | High Traverse airtime targets; West Ridge steering/carving gates; Switchyard rail combinations. Explicit start/reset/finish, clear progress, repeatable scoring and no duplicate rewards. |
| 3 | Mountain navigation | Authored trail signs, text plus difficulty symbols, feature markers, and a compact map locating the rider and all three lanes. Maintain clear landings and safe rideable corridors. |
| 4 | Replay cameras | Chase, user-controlled Orbit, and Stationary jump-side cameras; camera switching preserves timeline, avoids terrain obstruction, and exits back to the normal chase rig cleanly. |

Keep the shared alpine navy/cyan theme, warm accents reserved for telemetry, and at least 4.5:1 body/control contrast. Preserve the existing recent-run runtime implementation until the persistent library passes relaunch and corrupted-file tests. No further mountain expansion is scheduled before the gates above.
