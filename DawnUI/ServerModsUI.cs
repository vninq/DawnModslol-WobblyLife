using DawnMods.Mods;
using DawnMods.Patches;
using DawnMods.PlayerHelper;
using ImGuiNET;
using System;
using UnityEngine;

namespace DawnMods.DawnUI
{
    public class ServerModsUI : MonoBehaviour
    {
        private static bool bOn = false;

        public static void DrawServerContent()
        {
            if (ImGui.CollapsingHeader("Server"))
            {
                if (ImGui.Checkbox("Disable Drowning", ref DrowningPatch.DrowningEnabled)) 
                { 
                    MainPanel.ToggleEffect(); 
                }

                if (ImGui.Button("Respawn All Players")) 
                { 
                    RespawnAllPlayers(); 
                    MainPanel.ToggleEffect();
                }

                if (ImGui.Button("Kill All Players (1 time)"))
                {
                    RespawnAllPlayers(1);
                }

                if (ImGui.Checkbox("Kill All Players (Automatic)", ref bOn))
                {

                }
            }

            if (ImGui.CollapsingHeader("Send Announcement")) { AnnouncementMod.DrawAnnouncement(); }

            ChangeGravity.DrawGravity();
            TimeAcceleration.DrawTime();
            ServerMovmentMod.DrawSJn();
        }

        private static void RespawnAllPlayers(float time = 1f)
        {
            try
            {
                if (!GameInstance.InstanceExists) return;

                foreach (var controller in GameInstance.Instance.GetPlayerControllers())
                {
                    if (controller != null)
                    {
                        controller.GetPlayerCharacter().Kill(time);
                    }
                }
            }
            catch (Exception e) 
            {
                Plugin.LogSource.LogError($"An exception occurred when respawning all players: {e}");
            }
        }

        private static void UpdateKill()
        {
            RespawnAllPlayers(0);
        }

        private void Update()
        {
            if (bOn)
            {
                UpdateKill();
            }
        }
    }
}