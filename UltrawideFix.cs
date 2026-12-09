using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace UltrawideFix;

[BepInPlugin(Guid, "Ultrawide Fix", Version)]
public sealed class UltrawideFixPlugin : BaseUnityPlugin
{
    public const string Guid = "seridescent.unbeatable.ultrawidefix";
    public const string Version = "1.0.1";

    internal static ConfigEntry<bool> Enabled;
    internal static ManualLogSource Log;

    private void Awake()
    {
        Log = Logger;
        Enabled = Config.Bind("General", "Enabled", true,
            "Render at the screen's full width instead of capping it to 16:9 with black bars.");
        Enabled.SettingChanged += (_, _) => Reapply();
        new Harmony(Guid).PatchAll(typeof(UltrawideFixPlugin).Assembly);
    }

    // Re-run the game's own resolution logic so a live toggle (e.g. from
    // Configuration Manager) takes effect without a restart.
    private static void Reapply()
    {
        try
        {
            var options = FileStorage.options;
            options?.UpdateResolution(options.resolution);
        }
        catch (Exception e)
        {
            Log.LogWarning($"could not reapply resolution: {e.Message}");
        }
    }
}

/// <summary>
/// SystemOptions.UpdateResolution caps the width at height * 16/9, so a 3440x1440
/// screen renders 2560x1440 and Unity pillarboxes it. This replaces the method
/// with the same logic minus the cap.
/// </summary>
[HarmonyPatch(typeof(SystemOptions), nameof(SystemOptions.UpdateResolution))]
internal static class UpdateResolutionPatch
{
    private static bool Prefix(SystemOptions __instance, Vector2Int resolution)
    {
        if (!UltrawideFixPlugin.Enabled.Value)
            return true; // run the game's original method

        var mode = __instance.GetFullScreenMode();
        // The saved resolution can be larger than the monitor the window is on now
        // (saved on a 3440x1440 ultrawide, playing on a 2560x1440 screen). The
        // original's 16:9 cap happened to hide that; without it Unity would
        // letterbox. In windowed and borderless modes Screen.currentResolution is
        // the desktop size of the window's monitor, so fit to that. Exclusive
        // fullscreen changes the display mode itself, so leave it alone.
        if (mode != FullScreenMode.ExclusiveFullScreen)
        {
            var display = Screen.currentResolution;
            if (resolution.x > display.width || resolution.y > display.height)
                resolution = new Vector2Int(display.width, display.height);
        }
        // The original skips SetResolution when Screen.currentResolution (the display
        // mode) already matches. In windowed and borderless modes that is the desktop
        // size, so after one capped run, when Unity restores the 2560x1440 window, it
        // would never widen it. Compare against the actual window instead.
        if (Screen.width != resolution.x || Screen.height != resolution.y || Screen.fullScreenMode != mode)
            Screen.SetResolution(resolution.x, resolution.y, mode);
        return false; // skip the original
    }
}
