using DawnMods.Mods;
using UnityEngine;

namespace DawnMods.DawnUI;

public class MiscUI : MonoBehaviour
{
    private void Awake()
    {
        Plugin.PluginObject.AddComponent<MiscUI>();
    }

    public static void DrawMiscContent()
    {
        //FreecamMod.DrawFreecam();
    }
}
