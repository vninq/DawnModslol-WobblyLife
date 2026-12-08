using System;
using System.Collections.Generic;
using ImGuiNET;
using UnityEngine;

namespace DawnMods.Mods;

public class ServerMovmentMod : MonoBehaviour
{
    private void Awake()
    {
        Plugin.PluginObject.AddComponent<ServerMovmentMod>();
    }

    private static float PlayerJump = 1;
    private static float PlayerMove = 1;
    private static bool Noclip = false;

    public static void DrawSJn()
    {
        if (ImGui.CollapsingHeader("Server Movment"))
        {

            if (ImGui.DragFloat("Speed", ref PlayerMove, 0.1f))
            {
                Speed(PlayerMove);
            }
            if (ImGui.IsItemHovered())
            {
                ImGui.SetTooltip("Info: Set the speed every player will have");
            }

            if (ImGui.DragFloat("Jump Height", ref PlayerJump))
            {
                Jump(PlayerJump);
            }
            if (ImGui.IsItemHovered())
            {
                ImGui.SetTooltip("Info: Set the jump height every player will have");
            }

            if (ImGui.Checkbox("Noclip", ref Noclip))
            {
                _Noclip(Noclip);
            }
            if (ImGui.IsItemHovered())
            {
                ImGui.SetTooltip("Info: Enable noclip for every player");
            }
        }
    }

    private static void Speed(float speed)
    {
        foreach (var character in GameInstance.Instance.GetPlayerCharacters())
        {
            character?.GetPlayerCharacterMovement().SetSpeedMultiplier(speed);
        }
    }

    private static void Jump(float jumpHeight)
    {
        foreach (var character in GameInstance.Instance.GetPlayerCharacters())
        {
            character?.GetPlayerCharacterMovement().SetJumpMultiplier(jumpMultiplier: jumpHeight);
        }
    }

    private static void _Noclip(bool b)
    {
        foreach (var character in GameInstance.Instance.GetPlayerCharacters())
        {
            character?.GetPlayerCharacterMovement().SetNoClipEnabled(b);
        }
    }

    public static void ResetIt()
    {
        PlayerJump = 1;
        PlayerMove = 1;
        Noclip = false;
    }
}