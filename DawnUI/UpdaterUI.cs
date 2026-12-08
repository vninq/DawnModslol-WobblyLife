using ImGuiNET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DawnMods.DawnUI
{
    public class UpdaterUI : MonoBehaviour
    {
        public static void DrawUpdaterContent()
        {
            if (ImGui.CollapsingHeader("Updater"))
            {
                ImGui.Text("Current Version: " + Plugin.version);

             bool autoCheck = Plugin.configEntry.Value;

                ImGui.Separator();
                if (ImGui.Checkbox("Check for Updates on Launch", ref autoCheck))
                {
                    Plugin.configEntry.Value = autoCheck;
                }

                if (!Plugin.isDownloading && !Plugin.installed)
                {
                    if (Plugin.isChecking)
                    {
                        ImGui.BeginDisabled();
                        ImGui.Button("Checking...");
                        ImGui.EndDisabled();
                    }
                    else if (Plugin.isUpdateAvailable)
                    {
                        if (ImGui.Button("Check for Updates"))
                        {
                            Plugin.CheckVersion();
                        }
                    }
                }

                if (!string.IsNullOrEmpty(Plugin.updateText))
                {
                    if (Plugin.isUpdateAvailable)
                    {
                        ImGui.Text(Plugin.updateText);
                    }
                    else if (Plugin.installed)
                    {
                        ImGui.Text(Plugin.updateText);
                    }
                    else
                    {
                        ImGui.Text(Plugin.updateText);
                    }
                }

                if (Plugin.isUpdateAvailable && !Plugin.isDownloading && !Plugin.installed)
                {
                    if (ImGui.Button($"Update to v{Plugin.latestVersion}"))
                    {
                        Plugin.DownloadUpdate();
                    }
                }

            }
        }
    }
}
