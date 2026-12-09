# Ultrawide Fix for UNBEATABLE

UNBEATABLE caps its render resolution at 16:9, so on an ultrawide (21:9, 32:9)
monitor it draws a 16:9 image with black bars at the sides. This BepInEx plugin
patches UNBEATABLE to stop clamping resolution to 16:9 before setting the screen resolution.

Tested with UNBEATABLE 2.6.1 (Steam, Windows) and BepInEx 5.4.23.6 on a
3440×1440 monitor: 3440×1440 with the fix, 2560×1440 with it disabled.

## Install

1. Install [BepInEx 5](https://docs.bepinex.dev/articles/user_guide/installation/index.html)
   into your UNBEATABLE folder. Run the game once and close it.
2. Unzip `UltrawideFix-<version>.zip` into the same folder, so the DLL ends up at
   `BepInEx/plugins/UltrawideFix/UltrawideFix.dll`.
3. Start the game and pick your monitor's resolution in the options if it isn't
   already selected.

## Build

Needs the .NET SDK (6 or later) and a copy of the game with BepInEx installed:

```sh
dotnet build -c Release                       # default Steam path on Windows
dotnet build -c Release -p:GamePath=/path/to/UNBEATABLE
./package.sh                                  # dist/UltrawideFix-<version>.zip
```
