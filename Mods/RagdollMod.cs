using DawnMods.DawnUI;
using DawnMods.Patches;
using DawnMods.PlayerHelper;
using ImGuiNET;
using System;
using UnityEngine;

namespace DawnMods.Mods;

public class RagdollMod : MonoBehaviour
{
    private void Awake()
    {
        Plugin.PluginObject.AddComponent<RagdollMod>();
    }

    public static void DrawRagdoll()
    {
        if (ImGui.CollapsingHeader("Ragdoll"))
        {
            if (ImGui.Checkbox("Prevent Knockout", ref KnockoutPatch.isKnockoutEnabled))
            {
                MainPanel.ToggleEffect();
            }

            if (ImGui.Button("Knockout"))
            {
                PlayerUtils.RagdollController?.Knockout();
                MainPanel.ToggleEffect();
            }

            if (ImGui.Button("Wakeup"))
            {
                PlayerUtils.RagdollController?.Wakeup();
                MainPanel.ToggleEffect();
            }

            if (ImGui.Button("Ragdoll"))
            {
                if (PlayerUtils.RagdollController != null)
                {
                    PlayerUtils.RagdollController.Ragdoll();
                }
                MainPanel.ToggleEffect();
            }

            ImGui.SeparatorText("Server##");

            if (ImGui.Button("Knockout All Players"))
            {
                foreach (var playerController in GameInstance.Instance.GetPlayerControllers())
                {
                    playerController?.GetPlayerCharacter().GetRagdollController().Knockout();
                }
            }

            if (ImGui.Button("Ragdoll All Players"))
            {
                foreach (var controller in GameInstance.Instance.GetPlayerControllers())
                {
                    controller?.GetPlayerCharacter().GetRagdollController().Ragdoll();
                }
            }

            if (ImGui.Button("Wakeup All Players"))
            {
                foreach (var character in GameInstance.Instance.GetPlayerCharacters())
                {
                    character?.GetRagdollController()?.Wakeup();
                }
            }
            if (ImGui.IsItemHovered())
            {
                ImGui.SetTooltip("Info: Wakes up all players from ragdoll/being knocked out");
            }

            if (ImGui.Checkbox("Prevent Knockout For All Players", ref KnockoutPatch.isKnockoutEnabledForAll)) { MainPanel.ToggleEffect(); }
        }
    }
}
