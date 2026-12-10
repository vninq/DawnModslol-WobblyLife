using DawnMods.DawnUI;
using DawnMods.Patches;
using DawnMods.PlayerHelper;
using ImGuiNET;
using System;
using UnityEngine;

namespace DawnMods.Mods;

public class PlayerMod
{
    public static uint playerNameBuffer = uint.MaxValue;

    public static string _playerName = PlayerName;

    public static float respawnTime = 1;

    public static void DrawPlayer()
    {
        if (ImGui.CollapsingHeader("Player"))
        {
            if (ImGui.InputText("Player Name", ref _playerName, (uint)playerNameBuffer))
            {
                PlayerName = _playerName;
            }

            ImGui.DragFloat("Kill Time", ref respawnTime, 0.1f);

            if (ImGui.Button("Kill Player with time: " + respawnTime))
            {
                if (!GameInstance.InstanceExists) return;

                PlayerUtils.Controller?.GetPlayerCharacter()?.Kill(respawnTime);
            }

            if (ImGui.Checkbox("No Drowning", ref DrowningPatch.DrowningEnabled))
            {
                MainPanel.ToggleEffect();
            }
        }
    }


    public static string PlayerName
    {
        get => PlayerUtils.Controller?.GetPlayerName() ?? "";
        set => PlayerUtils.Controller?.SetServerPlayerName(value);
    }

    public static void Refresh()
    {
        _playerName = PlayerName;
    }
}
