using DawnMods.Mods;
using DawnMods.Patches;
using DawnMods.PlayerHelper;
using DearImGuiInjection;
using ImGuiNET;
using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DawnMods.DawnUI;

public class PlayerModsUI : MonoBehaviour
{
    bool showByDefault = false;
    private static List<PlayerController> playerControllers = new();
    public static List<PlayerUtils> utils = new();

    public static PlayerController selectedPlayer { get; private set; }

    public static int selectedIndex = 0;
    public static PlayerController controller1;

    protected static PlayerCharacter character;

    protected static PlayerCharacterMovement characterMovement;

    protected static RagdollController ragdollController;

    public static void DrawPlayerContent()
    {
        if (PlayerUtils.Controller != controller1)
        {
            controller1 = PlayerUtils.Controller;
            MovementMod.Refresh();
            PlayerMod.Refresh();
            TeleportMod.Refresh();
        }

        MovementMod.DrawMovment();

        PlayerMod.DrawPlayer();

        RagdollMod.DrawRagdoll();

        TeleportMod.DrawTeleporter();

        EmploymentMod.DrawEmployment();

        ChracterColorMod.DrawColor();

        SmitePlayerMod.DrawSmitePlayer();

       //if (ImGui.CollapsingHeader("Prop")) { CrashGame.DrawGameCrash(); }

        if (ImGui.Button("Reset All")) { ResetAll("Resetting all vlaues"); }
        if (ImGui.IsItemHovered()) { ImGui.SetTooltip("Resets all values to default (only in Player Mods)"); }
    }

    public static void RefreshAll()
    {
        MovementMod.Refresh();
        PlayerMod.Refresh();
        TeleportMod.Refresh();
    }

    private static void ResetAll(string message)
    {
        Plugin.LogSource.LogInfo(message);

        MovementMod.noclipenabled = false;
        MovementMod.speed = 1;
        MovementMod.jump = 1;

        EmploymentMod.money = 0;
        EmploymentMod.moneySpawned = 2147483647;

        PlayerMod.respawnTime = 0;
        PlayerMod._playerName = PlayerMod.PlayerName;

        MovementMod.infiniteJump = false;
        DrowningPatch.DrowningEnabled = false;
    }


    public static void SetPlayerController(PlayerController controller)
    {
        selectedPlayer = controller;

        if (selectedPlayer == null) return;

        character = selectedPlayer.GetPlayerCharacter();
        characterMovement = character?.GetPlayerCharacterMovement();
        ragdollController = character?.GetRagdollController();

        PlayerUtils.SetPlayerController(controller);
    }
}
