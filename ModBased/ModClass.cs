using DawnMods.PlayerHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DawnMods.ModBased
{
    public class ModClass : MonoBehaviour
    {
        public static ModPlayer Player { get; }

        public static void AddMod<T>() where T : ModUI
        {
            try
            {
                var obj = new GameObject(typeof(T).Name);
                DontDestroyOnLoad(obj);
                obj.AddComponent<T>();
            }
            catch (Exception exception)
            {
                Plugin.LogSource.LogError($"Failed to add {typeof(T).Name} error: {exception}");
            }
        }

    }
}
