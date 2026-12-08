using ImGuiNET;
using System;
using TMPro;
using UnityEngine;

namespace DawnMods.Mods;

public class RainbowTextMod : MonoBehaviour
{
    private void Awake()
    {
        Plugin.PluginObject.AddComponent<RainbowTextMod>();
    }

    private void Start()
    {
        tmps = FindObjectsByType<TMP_Text>(FindObjectsSortMode.None);
    }

    public static float cycleSpeed = 0.6f;

    public static float currentCycleSpeed = 0.6f;
    public static float currentCharacterOffset = 0.6f;

    public static float charOffsets = 0.6f;
    private TMP_Text[] tmps;
    private static bool modEnabled = false;

    public static void DrawRainbow()
    {
        if (ImGui.CollapsingHeader("Rainbow Text"))
        {
            if (ImGui.Checkbox("Enable the mod", ref modEnabled)) { }

            ImGui.Separator();

            ImGui.DragFloat("Cycle Speed", ref cycleSpeed);

            if (ImGui.Button("Set Cycle Speed"))
            {
                cycleSpeed = currentCycleSpeed;
            }

            ImGui.DragFloat("Character Offset", ref charOffsets);

            if (ImGui.Button("Set Character Offset"))
            {
                charOffsets = currentCharacterOffset;
            }
        }
    }

    private void Update()
    {
        if (!modEnabled) return;

        foreach (var tmp in tmps)
        {
            if (!tmp.gameObject.activeInHierarchy)
            {
                continue;
            }


            tmp.ForceMeshUpdate();
            var textInfo = tmp.textInfo;

            for (int i = 0; i < textInfo.characterCount; i++)
            {
                if (!textInfo.characterInfo[i].isVisible)
                {
                    continue;
                }

                int materialIndex = textInfo.characterInfo[i].materialReferenceIndex;
                int vertexIndex = textInfo.characterInfo[i].vertexIndex;
                Color32[] vertexColors = textInfo.meshInfo[materialIndex].colors32;

                float hue = Mathf.Repeat(Time.time * cycleSpeed - (i * charOffsets), 1f);
                Color32 rainbowColor = Color.HSVToRGB(hue, 1f, 1f);

                vertexColors[vertexIndex + 0] = rainbowColor;
                vertexColors[vertexIndex + 1] = rainbowColor;
                vertexColors[vertexIndex + 2] = rainbowColor;
                vertexColors[vertexIndex + 3] = rainbowColor;
            }
            tmp.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
        }
    }
}
