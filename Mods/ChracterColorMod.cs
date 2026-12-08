using DawnMods.PlayerHelper;
using ImGuiNET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DawnMods.Mods;

public class ChracterColorMod : MonoBehaviour
{
    public static Action onColorChanged;

    public static float r = 1f;
    public static float g = 1f;
    public static float b = 1f;
    public static float a = 1f;

    public static float _ttd = 0f;
    public static bool _bSt = true;
    public static bool updateWhenChanged = true;

    private void Awake()
    {
        Plugin.PluginObject.AddComponent<ChracterColorMod>();
    }

    public static void DrawColor()
    {
        if (ImGui.CollapsingHeader("Player Color"))
        {


            ImGui.PushID("player_color");

            uint previewU32 = ((uint)(Math.Clamp(a, 0f, 1f) * 255f) << 24) | ((uint)(Math.Clamp(b, 0f, 1f) * 255f) << 16) |
             ((uint)(Math.Clamp(g, 0f, 1f) * 255f) << 8) |
             ((uint)(Math.Clamp(r, 0f, 1f) * 255f) << 0);

            ImGui.PushStyleColor(ImGuiCol.Button, previewU32);
            ImGui.PushStyleColor(ImGuiCol.ButtonHovered, previewU32);
            ImGui.PushStyleColor(ImGuiCol.ButtonActive, previewU32);
            ImGui.Button("##playercolorpreview");
            ImGui.PopStyleColor(3);

            ImGui.SameLine();
            ImGui.Text("Player Color");

            bool changed = false;

            ImGui.PushItemWidth(180f);

            changed |= ImGui.SliderFloat("Red (r)", ref r, 0f, 1f, "%.2f");
            changed |= ImGui.SliderFloat("Green (g)", ref g, 0f, 1f, "%.2f");
            changed |= ImGui.SliderFloat("Blue (b)", ref b, 0f, 1f, "%.2f");
            changed |= ImGui.SliderFloat("Alpha (a)", ref a, 0f, 1f, "%.2f");

            ImGui.Separator();

            changed |= ImGui.InputFloat("Time Till Default", ref _ttd, 0.1f, 1.0f, "%.2f");
            ImGui.PopItemWidth();

            changed |= ImGui.Checkbox("Smooth Transition", ref _bSt);
            ImGui.SameLine();
            ImGui.Checkbox("Update When Vlaue Changes", ref updateWhenChanged);

            if ((updateWhenChanged && changed) || ImGui.Button("Apply Color"))
            {
                Color _color = new(r, g, b, a);
                SetPlayerColor(_color, _ttd, _bSt);
            }

            if (ImGui.Button("Reset")) { ResetPlayerColor(); }

            ImGui.PopID();
        }
    }

    public static void ResetPlayerColor()
    {
        PlayerUtils.Controller?.ClientRequestRespawn();
    }
    
    public static void _Update()
    {
        if (onColorChanged != null)
        {
            var a = onColorChanged;

            onColorChanged = null;
            a.Invoke();
        }
    }

    public static void SetPlayerColor(Color colour, float timeTillDefalut = 0, bool bSmoothTransition = true)
    {
        onColorChanged = () =>
        {
            if (PlayerUtils.CharacterCustomize != null)
            {
                PlayerUtils.CharacterCustomize.SetCharacterColor(colour, bSmoothTransition, timeTillDefalut);
            }
            var ting = PlayerUtils.CharacterCustomize;
            if (ting == null)
            {
                return;
            }
            ting.SetCharacterColor(colour, bSmoothTransition, timeTillDefalut);
        };
    }
}
