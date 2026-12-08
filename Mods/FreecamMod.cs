using Crosstales.Common.Tool;
using ImGuiNET;
using System;
using System.Numerics;
using UnityEngine;
using UVc3 = UnityEngine.Vector3;

namespace DawnMods.Mods;

public class FreecamMod : MonoBehaviour
{
    private void Awake()
    {
        Plugin.PluginObject.AddComponent<FreecamMod>();

        Instance = this;
    }

    public static FreecamMod Instance { get; private set; }

    public static bool isFreecamOn = false;
    public static bool isFreecamOff = false;
    public static bool pauseCalc = false;

    public static float defaultMoveSpeed = 10;
    public static float maxMoveSpeed = 5;
    public static float mouseSensitivity = 0.25f;

    private Camera main;
    private Camera freecam;
    private float yaw;
    private float pitch;
    private float savTimeScales = 1;
    private UVc3 lastMousePoss;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F9))
        {
            ToggleFreecam();
        }

        if (!isFreecamOn || freecam == null)
        {
            return;
        }
        HandleMove();
    }

    private void HandleMove()
    {
        try
        {
            var io = ImGui.GetIO();

            if (io.WantCaptureMouse && !Input.GetMouseButton(1))
            {
                lastMousePoss = Input.mousePosition;
                return;
            }

            float udeltaTime = Time.unscaledDeltaTime;

            if (Input.GetMouseButton(1))
            {
                lastMousePoss = Input.mousePosition;
            }
            else if (Input.GetMouseButton(1))
            {
                UVc3 mousedelta = Input.mousePosition - lastMousePoss;
                lastMousePoss = Input.mousePosition;

                yaw += mousedelta.x * mouseSensitivity;
                pitch -= mousedelta.y * mouseSensitivity;
                pitch = Mathf.Clamp(pitch, -89.9f, 89.9f);

                freecam.transform.eulerAngles = new UVc3(pitch, yaw, 0);

            }
            else
            {
                lastMousePoss = Input.mousePosition;
            }

            float moScroll = Input.mouseScrollDelta.y;

            if (Mathf.Abs(moScroll) > 0.01f && !io.WantCaptureMouse)
            {
                defaultMoveSpeed = Mathf.Clamp(defaultMoveSpeed + moScroll * (defaultMoveSpeed * 0.16f), 0.1f, 500);
            }

            if (Input.GetMouseButton(1) && !io.WantCaptureMouse)
            {
                float currentspeed = defaultMoveSpeed;

                if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
                {
                    UVc3 mov = UVc3.zero;


                    if (Input.GetKey(KeyCode.W)) mov += freecam.transform.forward;
                    if (Input.GetKey(KeyCode.S)) mov -= freecam.transform.forward;
                    if (Input.GetKey(KeyCode.D)) mov += freecam.transform.right;
                    if (Input.GetKey(KeyCode.A)) mov -= freecam.transform.right;
                    if (Input.GetKey(KeyCode.E)) mov += UVc3.up;
                    if (Input.GetKey(KeyCode.Q)) mov -= UVc3.up;

                    if (mov.sqrMagnitude > 0f)
                    {
                        freecam.transform.position += mov.normalized * currentspeed * udeltaTime;
                    }
                }
            }
        }
        catch (Exception e)
        {
            Plugin.LogSource.LogError("Error handleing free cams movment"+ e);
        }
  
    }

    public static void DrawFreecam()
    {
        try
        {
            if (ImGui.CollapsingHeader("Freecam"))
            {
                string bShf = isFreecamOn ? "Disable Frecam" : "Enable Freecam";
                if (ImGui.Button(bShf))
                {
                    Instance.ToggleFreecam();
                }

                ImGui.Separator();

                bool freeze = pauseCalc;
                if (ImGui.Checkbox("Pause Calc", ref freeze))
                {
                    Instance.PauseCalc(freeze);
                }
                if (ImGui.IsItemHovered())
                {
                    ImGui.SetTooltip("Freezes the game(while still allowing Freecam to move around).");
                }

                ImGui.Separator();

                ImGui.SliderFloat("Move Speed", ref defaultMoveSpeed, 0.5f, 100f, "%.1f");
                ImGui.SliderFloat("Shift Multiplier", ref maxMoveSpeed, 1.5f, 10f, "%.1fx");
                ImGui.SliderFloat("Look Sensitivity", ref mouseSensitivity, 0.05f, 1.0f, "%.2f");

                ImGui.SeparatorText("Controls");

                ImGui.TextDisabled("Hold right click Look & Move");
                ImGui.TextDisabled("Wasd Move Qe: DownUp");
                ImGui.TextDisabled("Shift | Scroll Speed");
            }
        }
        catch (Exception e)
        {
            Plugin.LogSource.LogError("Error dawing ui: "+ e);
        }
    }

    public void EnableFreecam()
    {
        try
        {
            main = Camera.main;
            if (main == null)
            {
                return;
            }

            var cam = new GameObject("DawnModsFreecm");
            DontDestroyOnLoad(cam);

            freecam = cam.AddComponent<Camera>();
            freecam.CopyFrom(main);
            freecam.depth = main.depth + 10;

            UVc3 euler = freecam.transform.eulerAngles;
            pitch = euler.x > 180f ? euler.x - 360f : euler.x;
            yaw = euler.y;

            main.enabled = false;
            isFreecamOn = true;
        }
        catch (Exception ex)
        {
            Plugin.LogSource.LogError("Error Enableding freecam" + ex);
        }
    }

    public void ToggleFreecam()
    {
        try
        {
            if (isFreecamOn)
            {
                DisableFreecam();
            }
            else
            {
                EnableFreecam();
            }
        }catch (Exception ex)
        {
            Plugin.LogSource.LogError("Error taggleing freecam" + ex);
        }
    }

    public void DisableFreecam()
    {
        try
        {
            if (freecam != null)
            {
                Destroy(freecam.gameObject);
                freecam = null;
            }

            if (main != null)
            {
                main.enabled = true;
            }

            isFreecamOn = false;
        }
        catch (Exception e)
        {
            Plugin.LogSource.LogError("Error Disableing freecam" + e);
        }
    }

    public void PauseCalc(bool paused) 
    {
        try
        {
            if (paused && !pauseCalc)
            {
                savTimeScales = Time.timeScale > 0 ? Time.timeScale : 1;
                Time.timeScale = 0;
                pauseCalc = true;
            }
            else if (!paused && pauseCalc)
            {
                Time.timeScale = savTimeScales;
                pauseCalc = false;
            }
        }
        catch (Exception e)
        {
            Plugin.LogSource.LogError("Error pauseing the calculations" + e);
        }
    }

    private void OnDestroy()
    {
        try
        {
            if (isFreecamOn) DisableFreecam();
            if (pauseCalc) PauseCalc(false);
        }
        catch (Exception ex)
        {
            Plugin.LogSource.LogError("Error destroying" + ex);
        }
    }
}
