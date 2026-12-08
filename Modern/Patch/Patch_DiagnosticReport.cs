using HarmonyLib;
using Keen.VRage.Core.Platform.CrashReporting;
using Pulsar.Shared;

namespace Pulsar.Modern.Patch;

// Syntrix-Loader: Keens Diagnose-Bericht am Ende des Beendens ueberspringen.
// Mit Plugins meldet er immer die Warnung "Blacklisted module detected: 0Harmony.dll"
// als Ausnahme, startet das Spiel zum Senden an Keen neu, und das Abschluss-Log fehlt.
[HarmonyPatchCategory("Early")]
[HarmonyPatch(typeof(DiagnosticReporter), "ReportIfNeeded")]
internal class Patch_DiagnosticReport
{
    private static bool Prefix()
    {
        LogFile.WriteLine("Skipping the game's diagnostic report on exit");
        return false;
    }
}