using System.Text;
using ImGuiNET;
using UnityEngine;
using Obj = UnityEngine.Object;

namespace DawnMods.Mods;

public class AnnouncementMod : MonoBehaviour
{
    private void Awake()
    {
        Plugin.PluginObject.AddComponent<AnnouncementMod>();
    }

    private static byte[] _inputBuffer = new byte[256];
    private static string _announcementText = "";

    private static string _statusMessage = "";
    private static float _statusHideTime = 0f;

    public static NotificationManager Notification =>Obj.FindObjectOfType<NotificationManager>();

    public static void DrawAnnouncement()
    {
        if (ImGui.InputText("##AnnouncementInput", _inputBuffer, (uint)_inputBuffer.Length))
        {
            _announcementText = Encoding.UTF8.GetString(_inputBuffer).TrimEnd('\0');
        }
        ImGui.SameLine();
        ImGui.Text("Announcement");

        if (ImGui.Button("Send"))
        {
            SendAnnouncement(_announcementText);
        }

        if (Time.time < _statusHideTime)
        {
            ImGui.Text(_statusMessage);
        }

        ImGui.Spacing();
        ImGui.TextDisabled("Only works when you are hoasting the server");
    }

    private static void SendAnnouncement(string text)
    {
        if (Notification != null)
        {
            Notification.ServerQueuePrompt(text);
            _statusMessage = "Announcemnt Sent!";
        }
        else
            _statusMessage = "Failed to send announcement";
        _statusHideTime = Time.time + 5;
    }

}
