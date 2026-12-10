using DawnMods.DawnUI;
using DawnMods.PlayerHelper;
using ImGuiNET;
using UnityEngine;

namespace DawnMods.Mods;

public class EmploymentMod : MonoBehaviour
{
    public static int money = 0;

    public static int moneySpawned = 2147483647;

    public static bool _isAutomaticMoneyEnabled = false;

    public static int _money = 0;

    public static int _amount = 0;

    public static void DrawEmployment()
    {
        if (ImGui.CollapsingHeader("Employment"))
        {
            ImGui.InputInt("Money supports negative", ref money);

            if (ImGui.Button("Give"))
            {
                PlayerUtils.Employment?.UpdateMoney(money);
            }

            if (ImGui.InputInt("Spawn Money", ref moneySpawned)) { }

            if (ImGui.Button("Spawn")) 
            {
                RewardManagerInstance.Instance.ServerReward(PlayerUtils.Controller, RewardType.MoneyBag, moneySpawned);
            }

            if (ImGui.Checkbox("Auto Spawn Money", ref _isAutomaticMoneyEnabled)) { }
            if (ImGui.IsItemHovered())
            {
                ImGui.SetTooltip("Warning: May cause the game to crash");
            }

            if (ImGui.Button("Destroy All Money"))
            {
                MoneyBag[] moneyBags = FindObjectsByType<MoneyBag>(FindObjectsSortMode.None);

                foreach (var moneyBag in moneyBags)
                {
                    moneyBag.networkObject.Destroy();
                }

                MainPanel.ToggleEffect();
            }

            ImGui.SeparatorText("Job Related");

            if(ImGui.Button("Complete Job"))
            {
                MainPanel.ToggleEffect();
                PlayerUtils.Employment?.GetActiveJob().ServerJobCompleted();
            }

            if (ImGui.Button("Fail Job"))
            {
                MainPanel.ToggleEffect();

                PlayerUtils.Employment?.GetActiveJob().ServerJobFailed("");
            }
        }
    }

    private static void AutoMoneySpawn()
    {
        RewardManagerInstance.Instance.ServerReward(PlayerUtils.Controller, RewardType.MoneyBag, moneySpawned);
    }

    private static void AutoMoneyBagUpdate()
    {
        AutoMoneySpawn();
    }

    private void Update()
    {
        if (_isAutomaticMoneyEnabled)
        {
            AutoMoneyBagUpdate();
        }
    }
}
