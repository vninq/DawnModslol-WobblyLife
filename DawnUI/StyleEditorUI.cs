using System.Linq;
using ImGuiNET;
using System;
using System.Collections.Generic;
using UnityEngine;
using DawnMods.Mods;

namespace DawnMods.DawnUI
{
    public class StyleEditorUI : MonoBehaviour
    {
        public static string fpsText;

        public static float _framerounding = 4.0f;
        public static float _alpha = 1.2f;
        public static float _disabledalpha = 1.0f;
        public static float _framebordersize = 0.0f;
        public static float _windowrounding = 3.0f;
        public static float _windowbordersize = 1.0f;

        public static void DrawStyle()
        {
            var style = ImGui.GetStyle();

            style.FrameRounding       = _framerounding;
            style.Alpha               = _alpha;
            style.DisabledAlpha       = _disabledalpha;
            style.FrameBorderSize     = _framebordersize;
            style.WindowRounding      = _windowrounding;
            style.WindowBorderSize    = _windowbordersize;

            try
            {
                ImGui.TextDisabled(fpsText);
            }
            catch 
            { 
                Plugin.LogSource.LogInfo("Could not desplay fps gameinstance is null"); 
            }

            if (ImGui.CollapsingHeader("Style"))
            {
                ImGui.Separator();

                if (ImGui.DragFloat("Alpha", ref _alpha, 0.1f, 0.5f, 20))
                {
                    style.Alpha = _alpha;
                }

                if (ImGui.DragFloat("Frame Rounding", ref _framerounding, 0.1f))
                {
                    style.FrameRounding = _framerounding;
                }

                if (ImGui.DragFloat("Disabled Alpha", ref _disabledalpha, 0.1f)) { style.DisabledAlpha = _disabledalpha; }

                if (ImGui.DragFloat("Frame Border Size", ref _framebordersize))
                {
                    style.FrameBorderSize = _framebordersize;
                }

                if (ImGui.DragFloat("Window Rounding", ref _windowrounding, 0.1f)) { style.WindowRounding= _windowrounding; }

                if (ImGui.DragFloat("Window Border Size", ref _windowbordersize)) { style.WindowBorderSize = _windowbordersize;}

                if (ImGui.Button("Reset All"))
                {
                    _framerounding = 1.0f;
                    _alpha = 1.0f;
                    _disabledalpha = 1.0f;
                    _framebordersize = 1.0f;
                    _windowrounding = 1.0f;
                    _windowbordersize = 1.0f;
                }

                //if (ImGui.Button("Save config")) { }
                // if (ImGui.Button("Save to a file")) { }
            }

            if (ImGui.CollapsingHeader("Settings"))
            {
                if (ImGui.Checkbox("Play Toggle Effect", ref MainPanel.shouldPlayEffect)) { }
                if (ImGui.IsItemHovered())
                {
                    ImGui.SetTooltip("Play an effect when mods are toggled");
                }
            }

            UpdaterUI.DrawUpdaterContent();

            WindowColorsUI.DrawWindowCustumizer();

            //RainbowTextMod.DrawRainbow();
        }

        private void Update()
        {
            if (GameInstance.Instance == null)
            {
                return;
            }
            fpsText = "FPS: " + GameInstance.Instance.GetFPS();
        }
    }
}