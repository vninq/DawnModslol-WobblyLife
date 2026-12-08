using ImGuiNET;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.EnterpriseServices;
using UnityEngine;

namespace DawnMods.Tests;

public class TestUI : MonoBehaviour
{
    private static string te = "coppy text";

    private static bool pauseCalc = false;

    private static GameObject[] objectInstances = Array.Empty<GameObject>();
    private static float refreshTime = -Mathf.Infinity;

    // create a and drawer
    public static void DrawerUI()
    {
        if (ImGui.Button("Demo window")) { ImGui.ShowDemoWindow(); }
        if (ImGui.IsItemHovered()) { ImGui.SetTooltip("Show the demo window"); }

        ImGui.Text(te);
        if (ImGui.IsItemClicked())
        {
            ImGui.LogText(te);
            ImGui.LogToClipboard();
        }

        ImGui.MenuItem("menu item", "other stuff");

        if (ImGui.BeginMenu("Test"))
        {
            ImGui.MenuItem("Open a new menu");
        }

        if (ImGui.TreeNode("Tree node")) 
        { 
            if (ImGui.Button("This a button"))
            {
                UnityEngine.Debug.Log("HELLO?");
            }

            if (ImGui.RadioButton("this is a cool button", true))
            {
                UnityEngine.Debug.Log("radio buttons are cool, they are so good in tast");
            }
        }
        int clicked = 0;

        if (ImGui.Button("Click the button"))
            clicked += 1;

        if (clicked == 1)
        {
            ImGui.SameLine();

            ImGui.Text("Ye dawn!");
        }

        ImGui.Selectable("Select");

        ImGui.DebugTextEncoding("what does this do?");

        ImGui.Checkbox("Pause Calc", ref pauseCalc);
       if (ImGui.IsItemHovered())
        {
            ImGui.SetTooltip("Freezes the game(while still allowing Freecam to move around).");
        }

        try
        {
           // ImGui.ProgressBar(55);
        }
        catch (Exception e)
        {
            Plugin.LogSource.LogError("Failed to display ProgressBar: " + e);
        }
        /* if(Time.realtimeSinceStartup -  refreshTime >= 2)
         {
             objectInstances = FindObjectsOfType<GameObject>();
             refreshTime = Time.realtimeSinceStartup;
         }

         ImGui.Text(
             $"Objects :{objectInstances.Length}");

         for (int i = 0; i < objectInstances.Length; i++)
         {
             var ob = objectInstances[i];
             if (ob == null) {
                 continue;
             }

             var objename = ob.name;
             var objePos = ob.transform.position;
             var isActive = ob.gameObject.activeInHierarchy;
             ImGui.Separator();

             ImGui.Text($"[{i}] Name: {objename}");
             ImGui.Text($"Active: {isActive}");
             ImGui.Text($"Pos {objePos}");
         }*/
    }

    private void ClearWindowTest()
    {
        var io = ImGui.GetIO();

        // disable erverything on the window
        ImGuiWindowFlags flags = ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.AlwaysAutoResize
        | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoFocusOnAppearing | ImGuiWindowFlags.NoNav;

        if (ImGui.Begin("Transparent window", flags))
        {
            ImGui.SetNextWindowBgAlpha(0);
            ImGui.SetNextWindowPos(new System.Numerics.Vector2(0.5f, 0.5f));

            ImGui.Text($"FPS: {io.Framerate:f1}");
        }
    }
}
