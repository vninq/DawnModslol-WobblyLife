using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace DawnMods.DawnModsSpawner;

public class TestClass
{
    private const string AddressableScriptable = "Assets/Content/Arcade/Sandbox/ScriptableObject/Default_SandboxMenuPropSpawnerCategoriesData.asset";
    private static readonly (string pack, string address)[] values = new (string, string)[]
    {
        ("World", "Game/RegisteredBehaviours.asset"),
        ("Space", "Space/RegisteredBehaviours.asset"),
        ("Arcade","Arcade/RegisteredBehaviours.asset")
    };

    private static readonly FieldInfo networkReferencesField = typeof(WobblyNetworkBehavioursData).GetField("networkBehaviourReferences", BindingFlags.Instance | BindingFlags.NonPublic);

    private static readonly string[] sorts = new string[]
    {
  "Objects", "Vehicles", "Animals fish", "Food", "Shop items", "Clothing", "Doors lifts", "NPCs", "Jobs missions", "Level stuff",
        "Effects"
    };



}
