using DawnMods.DawnUI;
using DawnMods.PlayerHelper;
using ImGuiNET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace DawnMods.Mods;

public class TeleportMod : MonoBehaviour
{
    private void Awake()
    {
        Plugin.PluginObject.AddComponent<TeleportMod>();
    }

    public static Vector3 coords = new();

    public static int sourcePlayer_Index = 0;

    public static int dawnIndex = 0;

    public static bool forceExit = false;

    public static void DrawTeleporter()
    {
        if (ImGui.CollapsingHeader("Teleporter"))
        {
            coords = PlayerPos;
            ImGui.TextDisabled($"Player Pos: x: {coords.x:f2}, y: {coords.y:f2}, z: {coords.z:f2}");

            if (!GameInstance.InstanceExists || GameInstance.Instance == null)
            {
                return;
            }

            var players = GameInstance.Instance.GetPlayerControllers();
            if (players == null) { return; }

            List<PlayerController> list = players.Where(x => x != null).ToList();
            if (list.Count == 0)
            {
                return;
            }

            sourcePlayer_Index = Math.Clamp(sourcePlayer_Index, 0, list.Count - 1);

            dawnIndex = Math.Clamp(dawnIndex, 0, list.Count - 1);

            string[] names = list.Select(play => string.IsNullOrEmpty(play.GetPlayerName()) ? "name" : play.GetPlayerName()).ToArray();

            ImGui.Checkbox("Force Exit", ref forceExit);
            ImGui.Separator();

            ImGui.Text("Teleport One Player");

            ImGui.Combo("Player to Teleport", ref sourcePlayer_Index, names, names.Length);

            ImGui.Combo("Destination Player", ref dawnIndex, names, names.Length);

            var sourcePlayer = list[sourcePlayer_Index];
            var destinationPos = list[dawnIndex];

            if (ImGui.Button("Teleport to Player: " + sourcePlayer.GetPlayerName() + " -> " + destinationPos.GetPlayerName()))
            {
                MainPanel.ToggleEffect();
                TeleportPlayerToPlayer(sourcePlayer, destinationPos, forceExit);
            }

            if (ImGui.Button("Teleport All Players"))
            {
                TeleportPlayers(forceExit); 
                MainPanel.ToggleEffect();
            }

            ImGui.Separator();

            ImGui.Text("Misc");

            if (ImGui.Button("Teleport Player to Random Position")) 
            { 
                TpRandom(); MainPanel.ToggleEffect(); 
            }

            if (ImGui.TreeNode("Locations"))
            {
                ImGui.TextDisabled("Click to teleport");

                ImGui.Separator();

                Locations.RenderLocations();
            }
        }
    }

    public static void TpRandom()
    {
        var theposo = PlayerUtils.Character.GetPlayerPosition();
        var thepos = PlayerUtils.Character.GetPlayerPosition();

        float randomX = UnityEngine.Random.Range(653f, -98f);
        float randomZ = UnityEngine.Random.Range(-603f, 422f);
        thepos = new Vector3(theposo.x + randomX, thepos.y + 20.25f, theposo.z + randomZ);
       PlayerUtils.Controller.SetPosition(thepos);
    }

    public static void TeleportPlayers(bool forceExit)
    {
        if (PlayerUtils.Controller == null || !GameInstance.InstanceExists) return;

        var pos = PlayerUtils.Character.GetPlayerPosition();

        foreach (var player in GameInstance.Instance.GetPlayerControllers())
        {
            if (player == PlayerUtils.Controller) continue;

            if (forceExit)
            {
                player.GetPlayerControllerInteractor().ForceRequestExit();
            }

            player.GetPlayerCharacter().SetPlayerPosition(pos);
        }
    }

    public static void TeleportPlayerToPlayer(PlayerController sourcePlayer, PlayerController destinationPlayer, bool forceExit = false)
    {
        if (sourcePlayer == null || destinationPlayer == null) return;

        var targetCharacter = destinationPlayer.GetPlayerCharacter();
        if (targetCharacter == null) return;

        TeleportPlayerToPos(sourcePlayer, targetCharacter.GetPlayerPosition(), forceExit);
    }

    public static void TeleportPlayerToPos(PlayerController player, Vector3 targetPosition, bool forceExit = false)
    {
        if (player == null) return;

        if (forceExit)
        {
            player.GetPlayerControllerInteractor()?.ForceRequestExit();
        }

        var character = player.GetPlayerCharacter();
        if (character != null)
        {
            character.SetPlayerPosition(targetPosition);
        }
    }

    public static Vector3 PlayerPos
    {
        get =>  PlayerUtils.Body?.transform.position ?? Vector3.zero;
        set => PlayerUtils.Body.transform.position = value;
    }

    public static void Refresh()
    {
        coords = PlayerPos;
    }
}
