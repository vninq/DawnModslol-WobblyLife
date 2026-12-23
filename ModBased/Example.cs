using DawnMods.ModBased;
using ImGuiNET;

namespace DawnMods.ModBased;
/// <summary>
/// Mod example.
/// make sure to add mods in your plugins awake
/// </summary>
internal class Example : ModUI
{
    float value = 1;
    public override string Name => "My First Mod";

    public override void DrawModUI()
    {
        ImGui.Text("Hey");

        ImGui.InputFloat("Float Value", ref value);
    }

    public override void UIRefersh()
    {
        
    }

    public override void UIUpdate()
    {
        
    }
}
