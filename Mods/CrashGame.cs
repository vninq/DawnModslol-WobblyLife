using DawnMods.PlayerHelper;
using ImGuiNET;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace DawnMods.Mods;

public class CrashGame : MonoBehaviour
{
    private static int iterations = 100;
    private static int _iterations = 100;
    private static float delayBetweenProps = 5;
    private static uint amountOfPropsForDelay = 2u;

    private static Coroutine coroutine;

    public static void DrawGameCrash()
    {
        ImGui.InputInt("iterations", ref iterations);

        if (ImGui.Button("Set")) { _iterations = iterations; }

        ImGui.Separator();

        if (ImGui.Button("Start Crash")) { Crash(); }
    }

    public static void Crash()
    {
        if (PlayerUtils.Controller == null || !PlayerUtils.Controller.networkObject.IsOwner()) return;
        if (coroutine != null) Plugin.Instance.StopCoroutine(coroutine);

        iterations = _iterations;
        coroutine = Plugin._StartCoroutine(Buy(PropShopUtils.FetchAllItems(), 0));
    }

    public static IEnumerator Buy(Dictionary<PropShop, AssetReferenceT<ShopPropItem>[]> allItems, int currentIteration)
    {
        foreach (var shop in allItems.Keys)
        {
            foreach (var item in allItems[shop])
            {
                if (currentIteration >= iterations)
                {
                    yield break;
                }

                shop.Purchase(PlayerUtils.Controller, item);
                currentIteration++;

                if (amountOfPropsForDelay > 0 && currentIteration % amountOfPropsForDelay == 0)
                {
                    yield return new WaitForSeconds(delayBetweenProps);
                }
            }
        }

        Plugin._StartCoroutine(Buy(allItems, currentIteration));
    }

    public static class PropShopUtils
    {
        public static Dictionary<PropShop, AssetReferenceT<ShopPropItem>[]> FetchAllItems()
        {
            var propShops = FindObjectsOfType<PropShop>();
            var allItems = new Dictionary<PropShop, AssetReferenceT<ShopPropItem>[]>();

            foreach (var shop in propShops)
            {
                var catalogue = shop.GetPropCatalog();

                if (catalogue && catalogue.GetPropItems() != null && catalogue.GetPropItems().Length > 0)
                {
                    allItems.Add(shop, catalogue.GetPropItems());
                }
            }

            return allItems;
        }
    }
}
