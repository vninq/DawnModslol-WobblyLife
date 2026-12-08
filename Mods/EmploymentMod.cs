using DawnMods.DawnUI;
using DawnMods.PlayerHelper;
using ImGuiNET;
using UnityEngine;

namespace DawnMods.Mods;

public class EmploymentMod : MonoBehaviour
{
    private void Awake()
    {
        Plugin.PluginObject.AddComponent<EmploymentMod>();
    }

    public static int money = 0;

    public static int moneySpawned = 2147483647;

    public static bool _isAutomaticMoneyEnabled = false;

    public static bool _isSpamEnabledForAll = false;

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
                if (moneySpawned < 0)
                {
                    return;
                }

                RewardManagerInstance.Instance.ServerReward(PlayerUtils.Controller, RewardType.MoneyBag, moneySpawned);

            }
           
            if (ImGui.Button("Destroy All Money"))
            {
                MoneyBag[] moneyBags = FindObjectsByType<MoneyBag>(FindObjectsSortMode.None);

                foreach (var moneyBag in moneyBags)
                {
                    Destroy(moneyBag.gameObject);
                }

                MainPanel.ToggleEffect();
            }
        }
    }

    public static void AutomaticSpawnMoney(int amount)
    {
        RewardManagerInstance.Instance.ServerReward(PlayerUtils.Controller, RewardType.MoneyBag, amount);
    }

    private void Update()
    {
        if (_isAutomaticMoneyEnabled == true)
        {
            AutomaticSpawnMoney(money);
        }
    }
}
