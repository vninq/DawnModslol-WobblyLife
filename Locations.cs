using DawnMods.PlayerHelper;
using ImGuiNET;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DawnMods;

public class Locations : MonoBehaviour
{
    private GameObject Location = new("DawnMods Loacations");

    private void Awake()
    {
        Location.hideFlags = HideFlags.HideAndDontSave;
        DontDestroyOnLoad(Location);
        Location.AddComponent<Locations>();
    }

    // preset loactions
    private class Places
    {
        public static Vector3 bank = new(-300, 40, -169);
        public static Vector3 museum = new(-604, 60, -286);
        public static Vector3 disco = new(-286, 40, -230);
        public static Vector3 dye = new(-104, 40, -183);
        public static Vector3 firedep = new(-32, 40, -247);
        public static Vector3 cinema = new(-110, 40, -77);
        public static Vector3 mall = new(291, 41, -212);
        public static Vector3 mainhouse = new(265, 34, 10);
        public static Vector3 jelly = new(309, 31, 17);
        public static Vector3 football = new(571, 42, -468);
        public static Vector3 lighthouse = new(756, 72, -552);
        public static Vector3 observatory = new(991, 120, -541);
        public static Vector3 golf = new(1052, 88, -1016);
        public static Vector3 pets = new(-1006, 58, 363);
        public static Vector3 petsi2 = new(525, 15, -1078);
        public static Vector3 vehicle = new(-112, 41, -252);
        public static Vector3 vehiclei2 = new(770, 40, -908);
        public static Vector3 rubberband = new(-174, 59, -170);
        public static Vector3 mayor = new(-383, 41, -318);
        public static Vector3 tvstudio = new(-312, 40, -88);
        public static Vector3 hospital = new(-210, 42, 0);
        public static Vector3 bowling = new(-451, 67, -5);
        public static Vector3 atmo = new(-732, 72, -181);
        public static Vector3 mine = new(-883, 93, 1058);
        public static Vector3 icehocky = new(-393, 225, 708);
        public static Vector3 laboratory = new(-69, 250, 817);
        public static Vector3 weather = new(237, 105, 686);
        public static Vector3 junglebase = new(1041, 9, 141);
        public static Vector3 jungletemple = new(893, 48, 649);
        public static Vector3 waterfall = new(924, 32, 1045);
    }

    public static void TpBank()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.bank);
    }

    public static void TpMuseum()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.museum);
    }

    public static void TpDisco()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.disco);
    }

    public static void TpDye()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.dye);
    }

    public static void TpFire()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.firedep);
    }

    public static void TpCinema()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.cinema);
    }

    public static void TpMall()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.mall);
    }

    public static void TpMainHouse()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.mainhouse);
    }

    public static void TpJelly()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.jelly);
    }

    public static void TpFootBall()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.football);
    }

    public static void TpLightHouse()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.lighthouse);
    }

    public static void TpObservatory()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.observatory);
    }

    public static void TpGolf()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.golf);
    }

    public static void TpPets()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.pets);
    }

    public static void TpPetsI2()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.petsi2);
    }

    public static void TpVehicle()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.vehicle);
    }

    public static void TpVehicleI2()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.vehiclei2);
    }

    public static void TpRubberBand()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.rubberband);
    }

    public static void TpMayor()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.mayor);
    }

    public static void TpTvStudio()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.tvstudio);
    }

    public static void TpHospital()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.hospital);
    }

    public static void TpBowling()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.bowling);
    }

    public static void TpAtmo()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.atmo);
    }

    public static void TpMine()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.mine);
    }

    public static void TpIceHocky()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.icehocky);
    }

    public static void TpLaboratory()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.laboratory);
    }

    public static void TpWeather()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.weather);
    }

    public static void TpWood() { }

    public static void TpJungleBase()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.junglebase);
    }

    public static void TpJungleTemple()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.jungletemple);
    }

    public static void TpWaterFall()
    {
        PlayerUtils.Character?.SetPlayerPosition(Places.waterfall);
    }

    public static void RenderLocations()
    {
        ImGui.Text("Bank");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpBank();
        }

        ImGui.Text("Museum");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpMuseum();
        }

        ImGui.Text("Disco");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpDisco();
        }


        ImGui.Text("Dye Shop");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpDye();
        }


        ImGui.Text("Fire Department");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpFire();
        }


        ImGui.Text("Cinema");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpCinema();
        }


        ImGui.Text("Mall");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpMall();
        }


        ImGui.Text("Grandmas House");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpMainHouse();
        }


        ImGui.Text("Jelly");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpJelly();
        }


        ImGui.Text("Foot Ball");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpFootBall();
        }


        ImGui.Text("Light House");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpLightHouse();
        }


        ImGui.Text("Observatory");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpObservatory();
        }


        ImGui.Text("Golf");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpGolf();
        }


        ImGui.Text("Pets Main");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpPets();
        }


        ImGui.Text("Pets Paradise Island");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpPetsI2();
        }


        ImGui.Text("Vehicle Main");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpVehicle();
        }


        ImGui.Text("Vehicle Paradise Island");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpVehicleI2();
        }


        ImGui.Text("Rubberband Games");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpRubberBand();
        }


        ImGui.Text("Mayor office");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpMayor();
        }


        ImGui.Text("Tv Studio");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpTvStudio();
        }


        ImGui.Text("Hospital");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpHospital();
        }


        ImGui.Text("Bowling");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpBowling();
        }


        ImGui.Text("Toxic");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpAtmo();
        }


        ImGui.Text("Mining");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpMine();
        }


        ImGui.Text("Ice Hocky");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpIceHocky();
        }


        ImGui.Text("Laboratory");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpLaboratory();
        }


        ImGui.Text("Weather Change");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpWeather();
        }


        ImGui.Text("Jungle Base");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpJungleBase();
        }


        ImGui.Text("Jungle Temple");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpJungleTemple();
        }


        ImGui.Text("Waterfall");

        if (ImGui.IsItemHovered())
        {
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            TpWaterFall();
        }
    }
}
