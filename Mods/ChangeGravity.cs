using DawnMods.PlayerHelper;
using ImGuiNET;
using System;
using UnityEngine;

namespace DawnMods.Mods;

public class ChangeGravity : MonoBehaviour
{
    public static Vector3 gravity = new(0f, -19.62f, 0f);

    private void Awake()
    {
        Plugin.PluginObject.AddComponent<ChangeGravity>();
    }

    public static void DrawGravity()
    {
        if (ImGui.CollapsingHeader("Change Gravity"))
        {
            try
            {
                bool valueChanged = false;
                valueChanged |= ImGui.InputFloat("Gravity x", ref gravity.x);
                valueChanged |= ImGui.InputFloat("Gravity y", ref gravity.y);
                valueChanged |= ImGui.InputFloat("Gravity z", ref gravity.z);

                if (valueChanged)
                {
                    SetGravity = gravity;
                }
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError(ex.Message);
            }

            if (ImGui.Button("Reset Gravity")) { ResetIt(); }
        }
    }

    public static Vector3 SetGravity
    {
        get => Physics.gravity;
        set => Physics.gravity = value;
    }

    public static void ResetIt()
    {
        Physics.gravity = new(0, -19.62f, 0);
    }
}
