# Ultrawide Fix for UNBEATABLE

UNBEATABLE caps its render resolution at 16:9, so on an ultrawide (21:9, 32:9)
monitor it draws a 16:9 image with black bars at the sides. This BepInEx plugin
lets the game render at your screen's full width.

Tested with UNBEATABLE 2.6.1 (Steam, Windows) and BepInEx 5.4.23.6 on a
3440×1440 monitor: 3440×1440 with the fix, 2560×1440 with it disabled.

## Install

1. Install [BepInEx 5](https://docs.bepinex.dev/articles/user_guide/installation/index.html)
   (the `win_x64` zip) into your UNBEATABLE folder. Run the game once and close it.
2. Unzip `UltrawideFix-<version>.zip` into the same folder, so the DLL ends up at
   `BepInEx/plugins/UltrawideFix/UltrawideFix.dll`.
3. Start the game and pick your monitor's resolution in the options if it isn't
   already selected.

## Turning it off

- **Just this fix:** set `Enabled = false` in
  `BepInEx/config/seridescent.unbeatable.ultrawidefix.cfg` (created on first run)
  and restart the game, or delete the plugin's folder. With
  [Configuration Manager](https://github.com/BepInEx/BepInEx.ConfigurationManager)
  installed, you can toggle it in game (F1) and it applies immediately.
- **All mods:** set `enabled = false` in `doorstop_config.ini` in the game folder.

## What it changes

`SystemOptions.UpdateResolution` shrinks any resolution wider than 16:9 to
`height × 16/9` before calling `Screen.SetResolution`. The plugin replaces that
method with the same logic minus the cap. It also compares against the window's
real size instead of the display mode, because otherwise a window restored at the
capped size would never get widened. Nothing on disk is modified. Scenes
already keep their vertical field of view at wide aspects, so you see more of the
stage at the sides.

## Build

Needs the .NET SDK (6 or later) and a copy of the game with BepInEx installed:

```sh
dotnet build -c Release                       # default Steam path on Windows
dotnet build -c Release -p:GamePath=/path/to/UNBEATABLE
./package.sh                                  # dist/UltrawideFix-<version>.zip
```
