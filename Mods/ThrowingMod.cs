using System;
using ImGuiNET;
using UnityEngine;

namespace DawnMods.Mods;

public class ThrowingMod : MonoBehaviour
{
    private void Awake()
    {
        Plugin.PluginObject.AddComponent<ThrowingMod>();
    }

    public static bool throwKeyEnabled = false;
    public static string throwKey = ("4");
    public static float throwSpeed = 50;

    private const float referencemass = 5;
    public static bool bOn;
    private static float _lastReinforceLog;

    private static byte[] keyInputBuffer = [10];
    private static uint keybuff = 10;

    public static void DrawThrowing()
    {
        if (ImGui.CollapsingHeader("Throwing Mod"))
        {
            if (ImGui.Checkbox("Enable Throwing", ref throwKeyEnabled)) { }

            float currentspeed = 50;
            if (ImGui.DragFloat("Throw Speed", ref currentspeed, 0.1f))
            {
                throwSpeed = currentspeed;
            }

            if (ImGui.InputText("key e.g. (n, mouse button 1,2)", ref throwKey, keybuff))
            {

            }
        }
    }
}
