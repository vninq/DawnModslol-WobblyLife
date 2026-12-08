using ImGuiNET;
using UnityEngine;

namespace DawnMods.Mods;

public class TimeAcceleration : MonoBehaviour
{
    private void Awake()
    {
        Plugin.PluginObject.AddComponent<TimeAcceleration>();
    }

    private static float Time = 1;
    private static bool pauseCalc = false;

    public static void DrawTime()
    {
        if (ImGui.CollapsingHeader("Time Acceleration"))
        {
            ImGui.DragFloat("Time Scale (default is 1)", ref Time);
            if (ImGui.IsItemHovered())
            {
                ImGui.SetTooltip("Info: Speed up the game to whatever speed (Control how fast or slow the game speed is)");
            }

            if (ImGui.Button("Apply Time"))
            {
                TimeScale = Time;
            }

            if (ImGui.Checkbox("Pause Calc", ref pauseCalc))
            {
                Pause(pauseCalc);
            }
            if (ImGui.IsItemHovered())
            {
                ImGui.SetTooltip("Info: Freezes the game(while still allowing Freecam to move around).");
            }
        }
    }

    public static float TimeScale
    {
        get => UnityEngine.Time.timeScale;
        set => UnityEngine.Time.timeScale = value;
    }

    private static void Pause( bool b )
    {
        if (pauseCalc == true)
        {
            TimeScale = 0;
        }
        else if (pauseCalc == false)
        {
            TimeScale = 1;
        }
    }
}
