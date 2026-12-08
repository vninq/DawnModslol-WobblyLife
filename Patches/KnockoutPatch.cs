using DawnMods.PlayerHelper;
using HarmonyLib;
using System;

namespace DawnMods.Patches;

[HarmonyPatch]
public static class KnockoutPatch
{
    public static bool isKnockoutEnabled = false;
    public static bool isKnockoutEnabledForAll = false;

    [HarmonyPatch(typeof(RagdollController), nameof(RagdollController.Knockout))]
    [HarmonyPrefix]
    private static bool Knockout_Prefix(RagdollController __instance)
    {
        if (isKnockoutEnabled)
        {
            return false;
        }

        if (__instance == PlayerUtils.RagdollController && isKnockoutEnabledForAll)
        {
            return false;
        }

        return true;
    }
}
