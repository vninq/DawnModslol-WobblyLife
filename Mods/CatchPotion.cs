using DawnMods.PlayerHelper;
using System;
using System.Collections;
using UnityEngine;

namespace DawnMods.Mods;

public class CatchPotion : MonoBehaviour, IWizardPropSmashableCallback
{
    private static IEnumerator myEnumerator;

    public void OnSmashedWizardPotion(WizardPropSmashable smashable)
    {
        if (PlayerUtils.GetMyPlayer() != null)
        {
            Potion("", myEnumerator);
        }
    }

    private void Potion(string poti, IEnumerator enumerator)
    {

    }
}
