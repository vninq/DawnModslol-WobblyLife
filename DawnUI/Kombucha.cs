using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DawnMods.DawnUI;

internal class Kombucha
{
    private Action onKombuchaDropped;
    private int kombuchaDroppedCurrent = 0;

    private void DroppedAction()
    {
        OnDropped("Kombucha dropped!");
    }

    private void OnDropped(string message)
    {
        onKombuchaDropped += DroppedAction;

        var kombucha = typeof(Kombucha).GetField("kombuchaDropped", BindingFlags.Instance | BindingFlags.NonPublic);
        kombucha.SetValue(this, kombuchaDroppedCurrent + 1);
    }
}
