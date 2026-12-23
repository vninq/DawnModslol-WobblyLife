using DawnMods.DawnUI;
using DawnMods.PlayerHelper;
using ImGuiNET;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DawnMods.DawnModsSpawner;

public class SpawnerUI : MonoBehaviour
{
    public const float tile = 64;
    public const float gapx = 10;

    public  static int rowPerPage = 8;
    public static int page = 0;
    public static string searchString = "";
    public static int catIndex = 0;

    public static bool bNetworked = true;

    public static List<PropItem> propItemsFiltered = new();

    public static string lastSearchString = "";

    public static int lastCat = -1;

    public static List<PropItem> lastItems = new();

    public static bool useSpawnSpam = true;

    //public const int labelLength = 25;

    public static void DrawSpawner()
    {
        var style = ImGui.GetStyle();
        PropCatalog.EnsureLoaded();
        if (!PropCatalog.Loaded)
        {
            ImGui.Text("Loading catalog...");
            return;
        }
        ImGui.Text("Spawn prop at "+ (PlayerUtils.Controller != null ? PlayerUtils.Controller.GetPlayerName() : "Unknown"));

        ImGui.Checkbox("Network Prop", ref bNetworked);
        //ImGui.Checkbox("Spam Spawn Selected Prop", ref useSpawnSpam);

        ImGui.SetNextItemWidth(225);

        ImGui.Combo("Category", ref catIndex, PropCatalog.Categories, PropCatalog.Categories.Length);
        if (catIndex >= PropCatalog.Categories.Length)
        {
            catIndex = 0;
        }
        ImGui.SetNextItemWidth(-1);
        ImGui.InputTextWithHint("##Search", "Search for props...", ref searchString, 78);
        RebuildFilter();

        ImGui.TextDisabled(propItemsFiltered.Count + " Props shown");
        if (!string.IsNullOrEmpty(PropSpawner.text))
        {
            ImGui.TextWrapped(PropSpawner.text);
        }
        ImGui.Separator();
        DrawPropPage();
    }

    private static void RebuildFilter()
    {
        if (lastSearchString == searchString && lastCat == catIndex && ReferenceEquals(lastItems, PropCatalog.Items))
            return;

        lastSearchString = searchString;
        lastCat = catIndex;
        lastItems = PropCatalog.Items;
        page = 0; 
        string category = catIndex == 0 ? null : PropCatalog.Categories[catIndex];

        propItemsFiltered = new();
        foreach (var item in PropCatalog.Items)
        {
            if (category != null && item.Category != category) continue;

            if (searchString.Length > 0 && item.Name.IndexOf(searchString, StringComparison.OrdinalIgnoreCase) < 0 && (item.Address == null || item.Address.IndexOf(searchString, StringComparison.OrdinalIgnoreCase) < 0))
            {
                continue;
            }

            propItemsFiltered.Add(item);
        }
    }

    public static void DrawPropPage()
    {
        int count = propItemsFiltered.Count;
        int perPage = Math.Max(1, rowPerPage);
        int pageCount = Math.Max(1, (count + perPage - 1) / perPage);

        // page controls
        if (ImGui.Button("<<")) page -= 10;

        ImGui.SameLine();
        if (ImGui.Button("<")) page -= 1;

        ImGui.SameLine();
        ImGui.Text("Page " + (Math.Min(Math.Max(page, 0), pageCount - 1) + 1) + " / " + pageCount);
        ImGui.SameLine();

        if (ImGui.Button(">")) page += 1;

        ImGui.SameLine();

        if (ImGui.Button(">>")) page += 10;

        page = Math.Max(0, Math.Min(page, pageCount - 1));

        int start = page * perPage;
        int end = Math.Min(count, start + perPage);

        for (int i = start; i < end; i++)
        {
            DrawRow(i, propItemsFiltered[i]);
        }
    }

    /*void Update()
    {
        var prop = new PropItem();
        SpawnSpam(prop);
    }

    public static void SpawnSpam(PropItem it)
    {
        var item = new PropItem();
        if (useSpawnSpam)
        {
            PropSpawner.SpawnInFront(item, PlayerUtils.Controller, true);
        }
    }*/

    private static void DrawRow(int index, PropItem item)
    {
        bool clicked;
        ImGui.PushID(index);
        try
        {
            clicked = ImGui.Button(item.Name);

            if (ImGui.IsItemHovered())
            {
                ImGui.SetTooltip(item.Name + "\n" + (item.Address ?? item.Guid ?? ""));
            }

            ImGui.SameLine();
            ImGui.TextDisabled(item.Category);
        }
        finally
        {
            ImGui.PopID();
        }

        if (clicked)
        { 
            PropSpawner.SpawnInFront(item, PlayerUtils.GetMyPlayer(), bNetworked);
        }
    }
}
