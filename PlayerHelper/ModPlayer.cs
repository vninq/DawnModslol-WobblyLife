using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DawnMods.PlayerHelper
{
    public class ModPlayer
    {
        public PlayerController GetMyPlayer()
        {
            if (!GameInstance.InstanceExists)
            {
                Plugin.LogSource.LogError("Player is null right now");
                return null;
            }
            return GameInstance.Instance.GetFirstLocalPlayerController();
        }

        public PlayerCharacter GetMyCharacter()
        {
            if (!GameInstance.InstanceExists) { return null; }
            return GetMyPlayer().GetPlayerCharacter();
        }

        public PlayerCharacterMovement GetMyMovment()
        {
            if (!GameInstance.InstanceExists) { return null; }

            return GetMyCharacter().GetPlayerCharacterMovement();
        }

        public PlayerControllerInputManager GetMyInputMamager()
        {
            if (!GameInstance.InstanceExists) { return null; }

            return GetMyPlayer().GetPlayerControllerInputManager();
        }

        public RagdollController GetMyRagdollController()
        {
            if (!GameInstance.InstanceExists) { return null; }
            return GetMyCharacter().GetRagdollController();
        }

        public float GetMySpeed
        {
            get
            {
               return GetMyMovment().GetSpeedMultiplier();
            }
        }
    }
}
