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
        public static bool locked = false;

        public static bool bIsOn = false;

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
                    RespawnAllPlayers(); MainPanel.ToggleEffect();
                }

                //if (ImGui.Checkbox("Kill All Players (automatic)", ref bIsOn))

               // if (ImGui.Button("Reset All")) { ResetAll("Reseting"); }
            }

            if (ImGui.CollapsingHeader("Send Announcement")) { AnnouncementMod.DrawAnnouncement(); }

            ChangeGravity.DrawGravity();
            TimeAcceleration.DrawTime();
            ServerMovmentMod.DrawSJn();
        }

        public static void KillAllPlayers()
        {
            foreach (var playerController in GameInstance.Instance.GetPlayerControllers())
            {
                playerController?.GetPlayerCharacter().Kill(1f);
            }
        }

        public static void RespawnAllPlayers()
        {
            foreach (var playerController in GameInstance.Instance.GetPlayerControllers())
            {
                playerController?.GetPlayerCharacter().Kill(0f);
            }
        }

        public static void KillAutomatic()
        {
            var playerCharacters = GameInstance.Instance.GetPlayerCharacters();
            if (playerCharacters == null) { return; }

            var characters = playerCharacters.ToArray();
            for (int i = 1; i < characters.Length; i++)
            {
                characters[i]?.Kill();
            }
        }

        public static void ResetAll(string message)
        {
            Debug.Log(message);
            ServerMovmentMod.ResetIt();
            locked = false;
            //_lobbyName = ServerMods.LobbyName;
        }

        private void Update()
        {
            if (bIsOn)
            {
                KillAutomatic();
            }
        }
    }
}