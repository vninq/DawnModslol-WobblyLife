using HarmonyLib;

namespace DawnMods.Patches;

public class ApplyPatches
{
    public static void ApplyAllPatches()
    {
        new Harmony("drowningpatch").PatchAll(typeof(DrowningPatch));
        new Harmony("knockoutpatch").PatchAll(typeof(KnockoutPatch));
    }
}
