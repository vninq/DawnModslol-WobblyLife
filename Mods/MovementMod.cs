using DawnMods.DawnUI;
using DawnMods.PlayerHelper;
using HarmonyLib;
using ImGuiNET;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DawnMods.Mods;

public class MovementMod : MonoBehaviour
{
    private void Awake()
    {
        Plugin.PluginObject.AddComponent<MovementMod>();
        MovementPatches.Apply();
    }

    public static bool noclipenabled = false;

    public static float speed = 1;

    public static float jump = 1;

    public static bool infiniteJump = false;

    public static void DrawMovment()
    {
        if (ImGui.CollapsingHeader("Movement"))
        {
            if (ImGui.DragFloat("Player Speed", ref speed, 0.1f))
            {
                PlayerSpeedMultiplier = speed;
            }

            if (ImGui.DragFloat("Player Jump Height", ref jump, 0.1f))
            {
                PlayerJumpMultiplier = jump;
            }

            if (ImGui.Checkbox("Noclip", ref noclipenabled))
            {
                Noclip = noclipenabled;
                MainPanel.ToggleEffect();
            }

            /*if (ImGui.Checkbox("Inifnite Jump", ref infiniteJump)) 
            { 
                MainPanel.ToggleEffect(); 
            }*/
        }
    }

    public static bool Noclip
    {
        get => PlayerUtils.CharacterMovement?.IsNoClipEnabled() ?? false;
        set => PlayerUtils.CharacterMovement?.SetNoClipEnabled(value);
    }

    public static float PlayerSpeedMultiplier
    {
        get => PlayerUtils.CharacterMovement?.GetSpeedMultiplier() ?? 0f;
        set => PlayerUtils.CharacterMovement?.SetSpeedMultiplier(value);
    }

    public static float PlayerJumpMultiplier
    {
        get => PlayerUtils.CharacterMovement?.GetJumpMultiplier() ?? 0f;
        set => PlayerUtils.CharacterMovement?.SetJumpMultiplier(value);
    }

    public static void Refresh()
    {
        speed = PlayerSpeedMultiplier;
        jump = PlayerJumpMultiplier;
        noclipenabled = Noclip;
    }
}

[HarmonyPatch]
public class MovementPatches
{
    public static void Apply()
    {
        new Harmony(PluginInfo.PLUGIN_GUID).PatchAll(typeof(MovementPatches));
    }

    private void Update()
    {
        if (!MovementMod.infiniteJump) return;
        var movement = PlayerUtils.GetMyMovment();
        if (movement == null) return;
        movement.bCanJump = true;
        movement.bIsGrounded = true;
    }

    [HarmonyPatch(typeof(PlayerCharacterMovement), "SimulateJump")]
    [HarmonyPrefix]
    private static void InfiniteJump(PlayerCharacterMovement __instance)
    {
        if (MovementMod.infiniteJump != true)
        {
            return;
        }

        __instance.bCanJump = true;
        __instance.bIsGrounded = true;
    }
}