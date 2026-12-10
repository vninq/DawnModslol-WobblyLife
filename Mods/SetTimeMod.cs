using ImGuiNET;
using System;
using UnityEngine;

namespace DawnMods.Mods;

public class SetTimeMod : MonoBehaviour
{
    static float timeSpeed;
    static string timeText;
    static float timeDegrees;

    public static void DrawTime()
    {
        try
        {
            if (ImGui.CollapsingHeader("Set Time of Day"))
            {
                ImGui.Text(timeText);

                ImGui.DragFloat("Time Speed", ref timeSpeed, .05f);
                if (ImGui.Button("Apply Time Speed"))
                {
                    SetTimeSpeed(timeSpeed);
                }

                ImGui.DragFloat("Time of Day Degrees", ref timeDegrees, .05f);
                if (ImGui.Button("Apply Time of Day"))
                {
                    SetTimeDegrees(timeDegrees);
                }

                ImGui.Separator();

                ImGui.Text("Set Time to:");

                if (ImGui.Button("Morning")) { SetTimeMorning(); }

                if (ImGui.Button("Midday")) { SetTimeMidday(); }

                if (ImGui.Button("Evening")) { SetTimeEvening(); }

                if (ImGui.Button("Midnight")) { SetTimeMidnight(); }
            }
        } 
        catch (Exception) 
        { 
        }
    }

    private static void SetTimeDegrees(float degrees)
    {
        DayNightCycle.Instance?.SetTimeOfDay(degrees);
    }

    private static void SetTimeSpeed(float sp)
    {
        DayNightCycle.Instance?.SetSpeed(sp);
    }

    private static void SetTimeMorning()
    {
        DayNightCycle.Instance?.SetMorning();
    }

    private static void SetTimeMidday()
    {
        DayNightCycle.Instance?.SetMidday();
    }

    private static void SetTimeEvening()
    {
        DayNightCycle.Instance?.SetEvening();
    }

    private static void SetTimeMidnight()
    {
        DayNightCycle.Instance?.SetMidnight();
    }

    private void Update()
    {
        try
        {
            var dayCycle = DayNightCycle.Instance;
            if (dayCycle != null)
            {
                var time = dayCycle.GetTimeString();
                var day = dayCycle.GetDayNum();
                timeText = $"Time {time}, Current day {day}";
            }
        }
        catch (Exception e)
        {
            Plugin.LogSource.LogError(e);
        }
    }
}
