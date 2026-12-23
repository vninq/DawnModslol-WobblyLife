using DawnMods.DawnModsSpawner;
using DawnMods.DawnUI;
using DawnMods.ModBased;
using DawnMods.Mods;
using DawnMods.PlayerHelper;
using DearImGuiInjection;
using ImGuiNET;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DawnMods.DawnUI
{
    public class MainPanel : MonoBehaviour
    {
        public static bool showByDefault = false;

        public static bool shouldPlayEffect = true;

        private List<PlayerController> playerControllers = new();
        public static List<PlayerUtils> utils = new();

        public static Color characterToggleColor = new(0, 4.0f, 1, 1);

        public PlayerController selectedPlayer { get; private set; }
        public int selectedIndex = 0;

        protected PlayerCharacter character;

        protected PlayerCharacterMovement characterMovement;

        protected RagdollController ragdollController;

        private void Awake()
        {
            DearImGuiInjection.DearImGuiInjection.Render += DrawMainPanel;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.End) && GameInstance.Instance.GetGamemode())
            {
                showByDefault = !showByDefault;

                var inputManager = PlayerUtils.GetMyInputMamager();

                if (showByDefault == true)
                {
                    playerControllers = FindObjectsOfType<PlayerController>().ToList();

                    if (playerControllers.Count > 0)
                    {
                        if (selectedPlayer == null || !playerControllers.Contains(selectedPlayer))
                        {
                            selectedPlayer = PlayerUtils.GetMyPlayer() ?? playerControllers[0];
                        }

                        selectedIndex = Math.Max(0, playerControllers.IndexOf(selectedPlayer));
                        SetPlayerController(playerControllers[selectedIndex]);
                        PlayerModsUI.RefreshAll();
                    }

                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;

                    inputManager?.DisableGameplayCameraInput(this);
                    inputManager?.DisableGameplayInput(this);
                    inputManager?.DisableInteratorInput(this);
                    inputManager?.DisablePlayerTransformInput(this);
                    inputManager?.DisableUIInput(this);
                }
                else
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;

                    inputManager?.EnableGameplayCameraInput(this);
                    inputManager?.EnableInteratorInput(this);
                    inputManager?.EnableUIInput(this);
                    inputManager?.EnableGameplayInput(this);
                    inputManager?.EnablePlayerTransformInput(this);
                }
                StyleEditorUI.refresh();
            }

            ChracterColorMod._Update();
        }

        private void DrawMainPanel()
        {
            if (showByDefault == true)
            {

                // if true draw the gui

                ImGui.StyleColorsDark();

                var io = ImGui.GetIO();

                io.ConfigFlags |= ImGuiConfigFlags.DockingEnable;
                ImGui.DockSpaceOverViewport(ImGui.GetMainViewport(), ImGuiDockNodeFlags.PassthruCentralNode);
                WindowColorsUI.Apply();

                if (ImGui.Begin("DawnModslol"))
                {
                    playerControllers.RemoveAll(player => player == null);

                    if (playerControllers.Count > 0)
                    {
                        if (selectedPlayer == null || !playerControllers.Contains(selectedPlayer))
                        {
                            selectedPlayer = PlayerUtils.GetMyPlayer() ?? playerControllers[0];
                            SetPlayerController(selectedPlayer);
                        }

                        selectedIndex = Math.Max(0, playerControllers.IndexOf(selectedPlayer));

                        string[] names = playerControllers.Select(play => play.GetPlayerName()).ToArray();
                        if (ImGui.Combo("Target", ref selectedIndex, names, names.Length))
                        {
                            selectedPlayer = playerControllers[selectedIndex];
                            SetPlayerController(selectedPlayer);
                            PlayerModsUI.RefreshAll();
                        }
                    }

                    ImGui.SameLine();

                    if (ImGui.Button("Refresh"))
                    {
                        playerControllers.RemoveAll(player => player == null);

                        foreach (var playerController in FindObjectsOfType<PlayerController>())
                        {
                            if (!playerControllers.Contains(playerController))
                            {
                                playerControllers.Add(playerController);
                            }
                        }

                        if (playerControllers.Count > 0 && (selectedPlayer == null || !playerControllers.Contains(selectedPlayer)))
                        {
                            selectedPlayer = PlayerUtils.GetMyPlayer() ?? playerControllers[0];
                            selectedIndex = Math.Max(0, playerControllers.IndexOf(selectedPlayer));
                            SetPlayerController(selectedPlayer);
                        }
                        PlayerModsUI.RefreshAll ();
                    }

                    ImGui.Separator();

                    if (ImGui.BeginTabBar("mainTapBar"))
                    {
                        if (ImGui.BeginTabItem("Player Mods")) { PlayerModsUI.DrawPlayerContent(); ImGui.EndTabItem(); }

                        if (ImGui.BeginTabItem("Server Mods")) { ServerModsUI.DrawServerContent(); ImGui.EndTabItem(); }

                        if (ImGui.BeginTabItem("Styles & Settings")) { StyleEditorUI.DrawStyle(); ImGui.EndTabItem(); }

                        if (ImGui.BeginTabItem("Spawner")) { ImGui.EndTabItem(); SpawnerUI.DrawSpawner(); }
                        
                        if (ImGui.BeginTabItem("Environment")) { ImGui.EndTabBar(); Environment.DrawEnviornment(); }

                        if (ImGui.BeginTabItem("Misc")) { ImGui.EndTabItem(); MiscUI.DrawMiscContent(); }

                        if (ImGui.BeginTabItem("User Mods"))
                        {
                            ImGui.SeparatorText($"Mods ({ModUI.m_ModUIList.Count})");

                            foreach (var mod in ModUI.m_ModUIList)
                            {
                                mod.LoadModUI();
                            }
                            ImGui.EndTabItem();
                        }
                        ImGui.EndTabBar();
                    }

                    WindowColorsUI.Pop();
                }
            }
            ImGui.End();
        }

        private void OnDisable()
        {
            DearImGuiInjection.DearImGuiInjection.Render -= DrawMainPanel;
        }

        public static void ToggleEffect()
        {
            var character = PlayerUtils.GetMyCharacter();
            if (shouldPlayEffect)
            {
                if (character != null)
                {
                    character.GetPlayerCharacterCustomize().SetCharacterColor(characterToggleColor, false, 0.000001f);
                }
            }
        }

        public void SetPlayerController(PlayerController controller)
        {
            selectedPlayer = controller;
            if (selectedPlayer == null) return;

            character = selectedPlayer?.GetPlayerCharacter();
            characterMovement = character?.GetPlayerCharacterMovement();
            ragdollController = character?.GetRagdollController();

            PlayerUtils.SetPlayerController(controller);
        }
    }
}
