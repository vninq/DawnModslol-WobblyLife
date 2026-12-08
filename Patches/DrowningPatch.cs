using DawnMods.PlayerHelper;
using HarmonyLib;

namespace DawnMods.Patches;

[HarmonyPatch]
public static class DrowningPatch
{
    public static bool DrowningEnabled = false;
    public static bool DrowingEnabledForAll = false;

    [HarmonyPatch(typeof(PlayerCharacterMovement), "IsInWater")]
    [HarmonyPrefix]
    private static bool SetIsInWater_Prefix(ref bool __result, PlayerCharacterMovement __instance)
    {
        if (DrowingEnabledForAll && __instance != null)
        {
            __result = false;
        }

        if (PlayerUtils.CharacterMovement && PlayerUtils.CharacterMovement != null && DrowningEnabled)
        {
            return false;
        }

        return true;
    }
}
