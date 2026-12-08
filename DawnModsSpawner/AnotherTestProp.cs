using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
//using Vector2 = System.Numerics.Vector2;

namespace DawnMods.DawnModsSpawner;

public class PropItems
{
    public string guid; // asset id for the prop
    public string name;
    public string category;
    public string icon;  // addressables of the icon or it could be null or something
}
public class IconTexture
{
    public IntPtr IdPtr;
    public Vector2 UV0;
    public Vector2 UV1;
}
/*
public class AnotherTestProp
{
    public string text = "";

    public static readonly List<PropItem> Items = new();
    public static string[] Categories = [ "All" ];
    public static bool Loaded;
    public static bool Loading;

    private static readonly ConcurrentDictionary<string, IconTexture> icons = new();
    private static readonly HashSet<string> requested = new();
    private static readonly List<AsyncOperationHandle> keepIt = new();
    private const string sandboxStuff = "Assets/Content/Arcade/Sandbox/ScriptableObject/Default_SandboxMenuPropSpawnerCategoriesData.asset";
    public static void _Loaded()
    {
        if (Loaded || Loading) 
        { 
            return;
        }
        Loading = true;
        var handle = Addressables.LoadAssetAsync<SandboxMenuPropSpawnerCategoriesData>(sandboxStuff);
        handle.Completed += completed =>
        {
            keepIt.Add(completed);
            if (completed.Status == AsyncOperationStatus.Succeeded && completed.Result != null)
            {
                var see = new HashSet<string>();
                var cat = new List<string> { "all" };

                foreach (var gr in completed.() ?? new SandBoxMenuPropSpawnerCategory[0])
                {
                    if (gr?.sandboxMenuCategories == null) continue;

                }
            }
        };
    }
}*/
