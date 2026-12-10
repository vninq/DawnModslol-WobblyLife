using System;
using HarmonyLib;
using ImGuiNET;
using UnityEngine;

namespace DawnMods.Mods;

public class ThrowingMod : MonoBehaviour
{
    public static bool throwKeyEnabled = false;
    public static string throwKey = ("Q");
    public static float throwSpeed = 50;

    private static uint keybuff = 32;

    private static bool threw = false;

    public static void DrawThrowing()
    {
        if (ImGui.CollapsingHeader("Throwing"))
        {
            ImGui.Checkbox("Enable Throwing", ref throwKeyEnabled);

            ImGui.DragFloat("Throw Speed", ref throwSpeed, 0.1f);

            ImGui.InputText("key e.g.", ref throwKey, keybuff);

            ImGui.Separator();
        }
    }

    private void Update()
    {
        if (!throwKeyEnabled || string.IsNullOrEmpty(throwKey)) return;

        var kc = ParseToString(throwKey);
        if (kc != KeyCode.None && Input.GetKeyDown(kc))
        {
            threw = true;
            ThrowObject();
            Plugin.LogSource.LogWarning("Update ");
        }
    }

    private static KeyCode ParseToString(string ks)
    {
        var str = ks;
        if (string.IsNullOrEmpty(str))
            return KeyCode.None;
        string key = ks.Trim('\0', ' ');
        if (Enum.TryParse(key, true, out KeyCode code)) return code;
        return KeyCode.None;
    }

    private static void ThrowObject()
    {
        if (!GameInstance.InstanceExists) return;

        foreach (var controller in GameInstance.Instance.GetLocalPlayerControllers())
        {
            if (controller == null) continue;
            var body = controller.GetPlayerCharacter()?.GetPlayerBody();
            var cam = controller.GetGameplayCamera()?.GetCamera();
            var direction = cam != null ? cam.transform.forward : Vector3.forward;

            ThrowFromHand(body?.GetLeftHand(), direction);
            ThrowFromHand(body?.GetRightHand(), direction);
        }
    }

    private static void ThrowFromHand(RagdollHandJoint hand, Vector3 direction)
    {
        if (hand == null || !hand.IsGrabbing()) return;

        var joint = Traverse.Create(hand).Field("handJoint").GetValue<ConfigurableJoint>();
        if (joint == null || joint.connectedBody == null) return;

        var rb = joint.connectedBody;
        hand.ForceUngrab();
        rb.velocity = direction * throwSpeed;
    }
}
