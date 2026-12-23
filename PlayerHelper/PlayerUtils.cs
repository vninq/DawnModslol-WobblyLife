using UnityEngine;

namespace DawnMods.PlayerHelper;

public class PlayerUtils
{
    public static PlayerUtils Instance { get; private set; }

    public static PlayerController Controller { get; private set; }

    public static PlayerControllerEmployment Employment { get; private set; }

    public static PlayerControllerInteractor Interactor { get; private set; }

    public static PlayerControllerPet ControllerPet { get; private set; }

    public static PlayerControllerSettings Settings { get; private set; }

    public static PlayerCharacter Character { get; private set; }

    public static CharacterCustomize CharacterCustomize { get; private set; }

    public static PlayerCharacterMovement CharacterMovement { get; private set; }

    public static PlayerBody Body { get; private set; }

    public static Transform PlayerTransform { get; private set; }

    public static RagdollController RagdollController { get; private set; }

    public static void SetPlayerController(PlayerController pc)
    {
        if (pc == null) return;

        Controller = pc;
        Employment = pc.GetPlayerControllerEmployment();
        Interactor = pc.GetPlayerControllerInteractor();
        ControllerPet = pc.GetPlayerControllerPet();
        Settings = pc.GetPlayerControllerSettings();
        Character = pc.GetPlayerCharacter();
        CharacterMovement = Character?.GetPlayerCharacterMovement();
        Body = Character?.GetPlayerBody();
        PlayerTransform = pc.GetPlayerTransform();
        RagdollController = Character?.GetRagdollController();
        CharacterCustomize = Character?.GetPlayerCharacterCustomize();
    }

    public static PlayerController GetMyPlayer()
    {
        if (!GameInstance.InstanceExists) 
        {
            Plugin.LogSource.LogError("Player controller is null right now");
            return null; 
        }
        return GameInstance.Instance.GetFirstLocalPlayerController();
    }

    public static PlayerCharacter GetMyCharacter()
    {
        if (!GameInstance.InstanceExists) { return null; }
        return GetMyPlayer().GetPlayerCharacter();
    }

    public static PlayerCharacterMovement GetMyMovment()
    {
        if (!GameInstance.InstanceExists) { return null; }

        return GetMyCharacter().GetPlayerCharacterMovement();
    }

    public static PlayerControllerInputManager GetMyInputMamager()
    {
        if (!GameInstance.InstanceExists) { return null; }

        return GetMyPlayer().GetPlayerControllerInputManager();
    }
}
