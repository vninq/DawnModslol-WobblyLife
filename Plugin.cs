using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using DawnMods.DawnModsSpawner;
using DawnMods.DawnUI;
using DawnMods.PlayerHelper;
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using System.Reflection;
using UnityEngine.Networking;
using static DawnMods.DawnModsSpawner.PropCatalog;
using DawnMods.Mods;
using DawnMods.Patches;
using DawnMods.ModBased;

namespace DawnMods;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    public static GameObject PluginObject = new("DawnModslolImGui");

    public const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;

    public static ManualLogSource LogSource => Instance.Logger;

    public static Plugin Instance { get; private set; }

    public static bool showWindow = false;

    public static ConfigEntry<bool> configEntry;

    public const string version = "1.0.3";

    private static string versionUrl = "https://raw.githubusercontent.com/vninq/DawnModslol-WobblyLife/master/AutoUpdater/version.txt";

    private const string dllDownload = "https://raw.githubusercontent.com/vninq/DawnModslol-WobblyLife/master/AutoUpdater/DawnMods.dll";

    public static bool isChecking = false;

    public static bool isUpdateAvailable = false;

    public static bool isDownloading = false;

    public static bool installed = false;

    public static string latestVersion = "";

    public static string updateText = "";

    private static Updater _updater;

    public bool showFPS = false;

    private void Awake()
    {
        Instance = this;

        ApplyPatches.ApplyAllPatches();

        DontDestroyOnLoad(PluginObject);
        PluginObject.hideFlags = HideFlags.HideAndDontSave;
        PluginObject.AddComponent<PlayerModsUI>();
        PluginObject.AddComponent<ServerModsUI>();
        PluginObject.AddComponent<StyleEditorUI>();
        PluginObject.AddComponent<MainPanel>();
        PluginObject.AddComponent<UpdaterUI>();
        PluginObject.AddComponent<SpawnerUI>();
        PluginObject.AddComponent<ThrowingMod>();
        PluginObject.AddComponent<SetTimeMod>();
        PluginObject.AddComponent<EmploymentMod>();
        PluginObject.AddComponent<TankAutoFireMod>();
        PluginObject.AddComponent<MiscUI>();

        var gameObject = new GameObject("DawnModsUpdater");
        DontDestroyOnLoad(gameObject);
        gameObject.hideFlags = HideFlags.HideAndDontSave;
        _updater = gameObject.AddComponent<Updater>();

        configEntry = Config.Bind("Updater", "AutoCheckUpdate", true, "Check for updates when the game launches");
        if (configEntry.Value)
            CheckVersion();

        Logger.LogInfo($"Plugin {PluginInfo.PLUGIN_GUID} is loaded!");
    }

    public static void CheckVersion()
    {
        if (isChecking || isDownloading || _updater == null) return;
        _updater.StartCoroutine(CheckVersionOnly());
    }

    public static void DownloadUpdate()
    {
        if (isDownloading || installed || _updater == null) return;
        _updater.StartCoroutine(DownloadAndInstall());
    }

    private static IEnumerator CheckVersionOnly()
    {
        isChecking = true;
        updateText = "Checking for updates...";
        LogSource.LogInfo(updateText);

        string _versionUrl = $"{versionUrl}?t={DateTime.UtcNow.Ticks}";
        using (var versionRequest = UnityWebRequest.Get(_versionUrl))
        {
            yield return versionRequest.SendWebRequest();

            if (versionRequest.result != UnityWebRequest.Result.Success)
            {
                updateText = "Failed to check for update";
                LogSource.LogError($"{updateText}: {versionRequest.error}");
                isChecking = false;
                yield break;
            }

            latestVersion = versionRequest.downloadHandler.text.Trim();

            if(latestVersion != version)
            {
                isUpdateAvailable = true;
                updateText = $"Update v{latestVersion} is available";
            }
            else
            {
                isUpdateAvailable = false;
                updateText = $"{PluginInfo.PLUGIN_NAME} is up to date";
            }
        }
        isChecking = false;
    }

    private static IEnumerator DownloadAndInstall()
    {
        isDownloading = true;
        updateText = $"Downloading v{latestVersion}...";

        string dllUrl = $"{dllDownload}?t={DateTime.UtcNow.Ticks}";
        using (var dllRequest = UnityWebRequest.Get(dllUrl))
        {
            yield return dllRequest.SendWebRequest();

            if (dllRequest.result != UnityWebRequest.Result.Success)
            {
                updateText = $"Download failed: {dllRequest.error}";
                isDownloading = false;
                yield break;
            }

            string target = typeof(Plugin).Assembly.Location;
            string backup = $"{target}.disabled";

            if (File.Exists(backup))
            {
                File.Delete(backup);
            }

            File.Move(target, backup);
            File.WriteAllBytes(target, dllRequest.downloadHandler.data);

            installed = true;
            isUpdateAvailable = false;
            updateText = $"Updated to v{latestVersion} Restart game to use it";
        }

        isDownloading = false;
    }

    public static Coroutine _StartCoroutine(IEnumerator routine)
    {
        return Instance.StartCoroutine(routine);
    }
}

public class Updater : MonoBehaviour 
{
    public static Coroutine _StartCoroutine(IEnumerator routine)
    {
        return Plugin.Instance.StartCoroutine(routine);
    }
}