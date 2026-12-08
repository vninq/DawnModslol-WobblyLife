using DawnMods.PlayerHelper;
using ImGuiNET;
using System;
using System.Linq;
using UnityEngine;

namespace DawnMods.Mods;

public class SmitePlayerMod : MonoBehaviour
{
    private void Awake()
    {
        Plugin.PluginObject.AddComponent<SmitePlayerMod>();
    }

    public static void DrawSmitePlayer()
    {
        if (ImGui.CollapsingHeader("Smite Player"))
        {

            if (ImGui.Button("Spawn Lightning at Player"))
            {
                var data = WeatherSystem.Instance.GetCurrentWeatherData();
                var index = WeatherSystem.Instance.GetAllWeatherData().ToList().IndexOf(data);

                WeatherSystem.Instance.ServerSetWeatherByIndex(4);
                WeatherSystem.Instance.ServerLightingStrike(PlayerUtils.Character.GetPlayerPosition());
                WeatherSystem.Instance.ServerSetWeatherByIndex(index);
            }

            if (ImGui.Button("Spawn Lightnig at All Players"))
            {
                var data = WeatherSystem.Instance.GetCurrentWeatherData();
                var index = WeatherSystem.Instance.GetAllWeatherData().ToList().IndexOf(data);

                WeatherSystem.Instance.ServerSetWeatherByIndex(4);
                foreach (var chracter in GameInstance.Instance.GetPlayerCharacters())
                {
                    WeatherSystem.Instance.ServerLightingStrike(chracter.GetPlayerPosition());
                }
                WeatherSystem.Instance.ServerSetWeatherByIndex(index);
            }
        }
    }
}
