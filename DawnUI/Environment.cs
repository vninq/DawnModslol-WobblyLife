using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DawnMods.DawnUI;

public class Environment : MonoBehaviour
{
    private void Awake()
    {
        Plugin.PluginObject.AddComponent<Environment>();

        Instance = this;
    }

    public static Environment Instance { get; private set; }
    public static string DawnPath { get; private set; }
}
