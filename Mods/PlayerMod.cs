using DawnMods.DawnUI;
using DawnMods.Patches;
using DawnMods.PlayerHelper;
using ImGuiNET;
using System;
using UnityEngine;

namespace DawnMods.Mods;

public class PlayerMod : MonoBehaviour
{
    private void Awake()
    {
        Plugin.PluginObject.AddComponent<PlayerMod>();
    }

    public static uint playerNameBuffer = 100;

    public static string _playerName = PlayerName;

    public static float respawnTime = 0;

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
                RepawnPlayer(respawnTime); 
            }

            if (ImGui.Button("Respawn Player")) 
            {
                RepawnPlayer(0); 
            }

            if (ImGui.Checkbox("No Drowning", ref DrowningPatch.DrowningEnabled)) 
            { 
                MainPanel.ToggleEffect(); 
            }
        }
    }

    public static void RepawnPlayer(float time)
    {
        PlayerUtils.Character?.Kill(time);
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
