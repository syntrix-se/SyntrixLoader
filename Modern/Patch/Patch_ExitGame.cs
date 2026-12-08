using System;
using System.Diagnostics;
using System.Threading;
using HarmonyLib;
using Keen.VRage.Core;

namespace Pulsar.Modern.Patch;

[HarmonyPatchCategory("Early")]
[HarmonyPatch(typeof(VRageCore), "Exit")]
internal class Patch_ExitGame
{
    // Syntrix-Loader: Keens Beenden laufen lassen statt den Prozess sofort zu beenden.
    // Sonst fehlen Abbau und Abschluss-Log, und der naechste Start haengt im Menue.
    private const int EmergencyKillSeconds = 30;

    private static int exitStarted;

    internal static bool ExitStarted => Volatile.Read(ref exitStarted) != 0;

    private static void Prefix()
    {
        if (Interlocked.Exchange(ref exitStarted, 1) != 0)
            return;

        // Notbremse: haengt Keens Beenden, den Prozess nach 30 s hart beenden.
        Thread emergencyKill = new(() =>
        {
            Thread.Sleep(TimeSpan.FromSeconds(EmergencyKillSeconds));
            Process.GetCurrentProcess().Kill();
        })
        {
            IsBackground = true,
            Name = "Syntrix-Loader exit watchdog",
        };
        emergencyKill.Start();

        Launcher.Game.DiscordRpc?.Dispose();
    }
}
