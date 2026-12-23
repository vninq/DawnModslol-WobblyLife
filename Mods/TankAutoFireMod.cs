using DawnMods.PlayerHelper;
using ImGuiNET;
using System;
using UnityEngine;
using Obj = UnityEngine
    .Object;
namespace DawnMods.Mods;

public class TankAutoFireMod : MonoBehaviour
{
    public static PlayerTankCannon TankCannon => Obj.FindObjectOfType<PlayerTankCannon>();

    private static bool autoEnabled = false;

    public static PlayerVehicleRoad VehicleRoad => PlayerUtils.Interactor?.GetEnteredAction()?.GetGameObject()?.GetComponent<PlayerVehicleRoad>();

    public static void DrawTank()
    {
        if (ImGui.CollapsingHeader("Tank Auto Shoot"))
        {
            if (VehicleRoad == null)
                ImGui.TextDisabled("Enter a tank first");
            else
                ImGui.Checkbox("Enable", ref autoEnabled);
        }
    }

    private void AutoShoot()
    {
        if (!autoEnabled ||VehicleRoad == null)
            return;

        TankCannon?.SimulateShoot();
    }

    private void Update()
    {
        AutoShoot();
    }
}
