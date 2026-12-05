# Asset register

- 2026-12-03 character-gallery revision: retained **45 unmodified humanoid FBXs** from the Quaternius Ultimate Animated Character Pack plus its original `Rider/License.txt` (CC0 1.0). The complete source filenames, saved IDs, prefab and portrait mapping are in [Character gallery](CHARACTER_GALLERY.md). Generated studio portraits depict those same models. Original material colors and proportions replace the earlier recolored Alex/Riley fit. No Winter Props or other publisher models are included. Earlier entries below describe prior checkpoints.

- 2026-12-03. The retained Quaternius source files are listed below. Each source and license keeps its Unity `.meta` file. The two CC0 riders are exposed as Alex and Riley beside the original Echo Rider. The runtime adapts the original skin bones to Echo Mountain's joint targets, fits the head beneath the existing helmet and keeps the original board, boots and bindings. The source FBXs are unmodified.

| Retained file under `Assets/ThirdParty/Quaternius/` | Source and license | Use |
| --- | --- | --- |
| `Nature/PineTree_Snow_1.fbx` | Quaternius 150+ LowPoly Nature Models, CC0 1.0 | One High Traverse pine |
| `Nature/Rock_Snow_1.fbx` | Same pack, CC0 1.0 | Three decorative rocks |
| `Nature/License.txt` | CC0 declaration and original publisher URL | Nature provenance |
| `Rider/Casual_Male.fbx` | Ultimate Animated Character Pack, Quaternius, CC0 1.0 | Alex |
| `Rider/Casual_Female.fbx` | Same pack, CC0 1.0 | Riley |
| `Rider/License.txt` | Original pack license supplied by the user | Rider provenance |

The generated adaptations are `Assets/EchoMountain/Resources/Characters/1.prefab` and `2.prefab`. `RiderToon.mat` uses the installed Unity Toon Shader package under that package's license. Cinemachine 3.1.8, Splines 2.9.2 and Toon Shader 0.16.1-preview are pinned through the manifest and lockfile. High Traverse materials retain warm light and cool shadows. **Echo Mountain → Apply High Traverse scenery** reproduces the pine and rock placement. [Nature source](https://quaternius.itch.io/150-lowpoly-nature-models), [character source](https://quaternius.com/packs/ultimatedanimatedcharacter.html)

- 2026-12-03. Dependency pruning used Sunset Basin, PhysicsLabRider, all EchoMountain prefabs and all EchoMountain Resources entries. `AssetDatabase.GetDependencies` produced a 73-entry allowlist across 7 roots. `AssetDatabase.DeleteAsset` removed 607 unreferenced files from the duplicate Ultimate Nature Pack and Cozy Winter Props folders. Both pack folders and their folder metadata were removed. The deleted-file list and unresolved-GUID check are in `Logs/Dec7-QA/deleted-assets.txt` and `missing-active-guids.txt`. The active GUID check reported zero unresolved references. The previously imported full character pack and Kenney pack remain local user imports, outside this task's source selection and commits. Kenney's included `License.txt` declares CC0 and pack version 1.1. Its textures have not been assigned to the shipped snow effect.

- 2026-11-23. Sunset Basin uses original Unity terrain, snow layers, fir meshes, distant peaks, riding features, a twin-tip deck, and a sunset shader. Editable sources are in Assets/EchoMountain/Editor/SunsetBasin*.cs and Assets/EchoMountain/Runtime/SunsetBasinSky.shader. The supplied images and local Starter Kit informed shapes, palette, feature spacing, and framing. The mode uses Echo Mountain's own pose and sound scripts.

Historical foundation notes follow. Current retained third-party imports and their licenses are listed above. The original brief and `docs/BUILD_BRIEF.md` are user-provided project documentation.

- Unity 3D cross-platform template 17.0.14, supplied with locally installed Unity 6000.3.28f1: starter scene, render pipeline settings, sample input actions, tutorial assets and metadata. Creator/source: Unity Technologies, local editor installation. These are starter placeholders, not original Echo Mountain production art. Applicable Unity editor/template terms must be reviewed before external redistribution; no external art has been added.

- 2026-11-08: The readable physics lab uses original primitive geometry and four Unity URP/Lit materials created by `PhysicsLabPresentation` (board orange, snow blue-grey, markers dark teal, takeoff amber). Colored cubes are non-colliding landmarks; the capsule is a non-colliding diagnostic rider placeholder, not final art or a rig. Scene produced by editor tooling in the isolated QA copy and transferred with Unity-generated metadata. Visual clarity in the new build is awaiting user inspection.

- 2026-11-08. The rider lab adds an original intermediate segmented rider built by `LabRiderVisual.cs` from Unity primitives and colors derived from the lab's existing URP material. The source script defines the editable geometry, palette, and pose. Boots and bindings follow the board, with legs, arms, jacket, helmet, and visor posed by the rig. The earlier capsule remains in the HUD scene. The new rider uses no external model, textures, or motion clips.

- Glacier Pass adds an original connected snow mesh, seven URP materials, faceted firs and peaks, trail stakes, and a finish arch. `MountainCourse.cs` defines the height profile and `MountainBuilder.cs` generates the editable Unity assets and scene. The same mesh is used for the visible snow and its collision. Scenery and flags are decorative and have no colliders.

- Glacier Pass sound now uses three original synthesized mono clips from `MountainRideAudio.cs`. Filtered seeded noise supplies wind and board texture, and a short decaying noise and tone supplies landing impact. Editable source is in the runtime script. No external recordings are used.

- 2026-11-09: Original cosmetic snow spray from `MountainSnowSpray.cs`: 16x16 radial alpha texture generated by source code, bounded Unity Particle System and contact/landing emission. `MountainSnowAssets.Create` creates the owned transparent URP/Particles/Unlit material under `Assets/EchoMountain/Resources`. No external textures, recordings, models or paid assets were used. Editable sources are the runtime/editor scripts and Unity material; this is a basic intermediate effect, not deformable snow. Shader source/settings were checked against the locally resolved URP 17.3 package. Visual review remains pending until the new Windows build runs.

## 2026-12-04: separated run forest

The three-run refresh reuses the existing CC0 Quaternius `Assets/ThirdParty/Quaternius/Nature/PineTree_Snow_1.fbx` import for two rows on each of four boundaries (456 instances). It reuses the existing shared URP bark, bough and snow-cap materials. No new download or raw restricted winter asset was added. Terrain, barrier geometry and park additions are original Unity authoring geometry.
