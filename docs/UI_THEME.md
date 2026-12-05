# Echo Mountain alpine UI

Palette and shared rendering live in `Assets/EchoMountain/Runtime/MountainUiTheme.cs`. Main menu, pause, gallery, settings and riding HUD use this theme. Preserve the low-poly mountain, snow, rider assets and sunset lighting.

| Role | Color |
| --- | --- |
| Canvas and preview wells | #071421 |
| Surfaces / raised controls | #10263A / #17344D |
| Glass | #0C1F30 at 88% opacity |
| Active borders and labels | #38D6E6 / #2BB6C4 |
| Primary / helper text | #F3F7FA / #9FB3C8 |
| Telemetry accent | #F59E2D |

Rounded nine-slice control plates share rest, hover, focus and selected textures. Active controls retain dark fills with white text, with cyan edges instead of putting white labels over a bright cyan fill. Body and label colors exceed 4.5:1 even when glass is composited over white snow. Warm color is reserved for the gauge needle and telemetry. No magenta, cyberpunk gradients or pure-black plates are used.

`UiFrostedBackdrop` renders a world-only 320x180 camera snapshot at a maximum of eight updates per unscaled second. It excludes both preview layers, disables snapshot shadows/post-processing, and applies a two-pass blur with approximately 12 screen-pixel sample spacing. Each glass cluster samples its corresponding screen region and biases it toward cool slate. Menu vignettes and preview fades blend toward night navy. This does not capture UI recursively or modify the live camera. Render targets, material and camera are released when disabled; unsupported graphics fall back to readable tinted plates. Added rendering cost has not been profiled in a standalone riding session.

The main menu has one vertical Ride / Character gallery / Settings / Quit stack. Gallery cards keep eight per page, add a selected badge, and split rider names from outfit descriptions. The settings portrait remains removed. Pause highlights Resume and the current drop-in; the settings toolbar, sliders, confirm buttons and HUD action buttons share theme states. Existing game settings and controls retain their behavior.
