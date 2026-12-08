using ImGuiNET;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

namespace DawnMods.DawnUI;

public class WindowColorsUI : MonoBehaviour
{
 // TODO: add save config option
    private GameObject WindowCustomize = new();

    private void Awake()
    {
        WindowCustomize.hideFlags = HideFlags.HideAndDontSave;
        DontDestroyOnLoad(WindowCustomize);
        WindowCustomize.AddComponent<WindowColorsUI>();
    }


   /* [DllImport("cimgui", CallingConvention = CallingConvention.Cdecl)]
    private static extern unsafe byte igColorEdit4(byte* label, float* col, ImGuiColorEditFlags flags);*/

    private static uint[] customColor;
    private static bool init = false;
    private static string filter = string.Empty;

    public static void Apply()
    {
        int count = (int)ImGuiCol.COUNT;

        if (!init)
        {
            customColor = new uint[count];
            for (int i = 0; i < count; i++)
            {
                customColor[i] = ImGui.GetColorU32((ImGuiCol)i);
            }
            init = true;
        }

        for (int i = 0; i < count; i++)
        {
            ImGui.PushStyleColor((ImGuiCol)i, customColor[i]);
        }
    }

    public static void Pop()
    {
        if (init)
        {
            ImGui.PopStyleColor((int)ImGuiCol.COUNT);
        }
    }

    public static void DrawWindowCustumizer()
    {
        if (!init) 
            return;

        if (ImGui.CollapsingHeader("Ui Colours")) // Dawn: lol
        {
            if (ImGui.Button("Reset")) ResetTheme(0);

            ImGui.Separator();
            ImGui.InputText("Filter", ref filter, 64);
            ImGui.Separator();

            for (int i = 0; i < (int)ImGuiCol.COUNT; i++)
            {
                ImGuiCol col = (ImGuiCol)i;
                var name = ImGui.GetStyleColorName(col);

                if (!string.IsNullOrEmpty(filter) && !name.Contains(filter, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                ImGui.PushID(i);

                uint c = customColor[i];
                float r = ((c >> 0) & 0xFF) / 255f;
                float g = ((c >> 8) & 0xFF) / 255f;
                float b = ((c >> 16) & 0xFF) / 255f;
                float a = ((c >> 24) & 0xFF) / 255f;

                ImGui.PushStyleColor(ImGuiCol.Button, c);
                ImGui.PushStyleColor(ImGuiCol.ButtonHovered, c);
                ImGui.PushStyleColor(ImGuiCol.ButtonActive, c);
                ImGui.Button("##preview");
                ImGui.PopStyleColor(3);

                ImGui.SameLine();
                ImGui.Text(name);

                ImGui.PushItemWidth(65f);
                bool changed = false;
                changed |= ImGui.SliderFloat("R", ref r, 0f, 1f, "%.2f"); ImGui.SameLine();
                changed |= ImGui.SliderFloat("G", ref g, 0f, 1f, "%.2f"); ImGui.SameLine();
                changed |= ImGui.SliderFloat("B", ref b, 0f, 1f, "%.2f"); ImGui.SameLine();
                changed |= ImGui.SliderFloat("A", ref a, 0f, 1f, "%.2f");
                ImGui.PopItemWidth();

                if (changed)
                {
                    uint nr = (uint)(Math.Clamp(r, 0f, 1f) * 255f);
                    uint ng = (uint)(Math.Clamp(g, 0f, 1f) * 255f);
                    uint nb = (uint)(Math.Clamp(b, 0f, 1f) * 255f);
                    uint na = (uint)(Math.Clamp(a, 0f, 1f) * 255f);
                    customColor[i] = (na << 24) | (nb << 16) | (ng << 8) | nr;
                }

                ImGui.Separator();
                ImGui.PopID();
            }
        }
    }

    private static void ResetTheme(int preset)
    {
        if (preset == 0) ImGui.StyleColorsDark();
        else if (preset == 1) ImGui.StyleColorsLight();
        else ImGui.StyleColorsClassic();

        ImGui.PopStyleColor((int)ImGuiCol.COUNT);
        for (int i = 0; i < (int)ImGuiCol.COUNT; i++)
        {
            customColor[i] = ImGui.GetColorU32((ImGuiCol)i);
        }
        for (int i = 0; i < (int)ImGuiCol.COUNT; i++)
        {
            ImGui.PushStyleColor((ImGuiCol)i, customColor[i]);
        }
    }
}
