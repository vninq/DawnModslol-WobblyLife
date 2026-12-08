using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using Vec2 = System.Numerics.Vector2;

namespace DawnMods.DawnModsSpawner;

public class PropItem : MonoBehaviour
{
    public string Name;
    public string Category;
    public string Guid;
    public string Address;
    public string IconKey;

    public List<string> SpawnKeys()
    {
        var keys = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        void Add(string k) 
        {
            if (!string.IsNullOrEmpty(k) && seen.Add(k)) 
            { 
                keys.Add(k); 
            } 
        }
        Add(Guid);
        Add(Address);
        if (!string.IsNullOrEmpty(Address))
        {
            const string prefix = "Assets/Content/";
            const string suffix = ".prefab";
            var stripped = Address.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ? Address[prefix.Length..] : Address;
            Add(stripped);
            if (stripped.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            {
                Add(stripped[..^suffix.Length]);
            }
        }

        return keys;
    }
}

public class IconTextrue
{
    public IntPtr Id;
    public Vec2 UV0;
    public Vec2 UV1;
}

public class PropCatalog : MonoBehaviour
{
    public static List<PropItem> Items = new();
    public static string[] Categories = { "All" };
    public static bool Loaded, Loading;

    private static readonly ConcurrentDictionary<string, IconTextrue> icons = new();
    private static readonly HashSet<string> requested = new();
    private static readonly List<AsyncOperationHandle> operationHandles = new();

    private const string sandboxStuff = "Assets/Content/Arcade/Sandbox/ScriptableObject/Default_SandboxMenuPropSpawnerCategoriesData.asset";

    public const string other = "Other";

    public static void EnsureLoaded()
    {
        if (Loaded || Loading) return;
        Loading = true;

        var handle = Addressables.LoadAssetAsync<SandboxMenuPropSpawnerCategoriesData>(sandboxStuff);
        handle.Completed += complete =>
        {
            operationHandles.Add(complete);

            var all = new List<PropItem>();
            var cats = new List<string> { "All" };

            if (complete.Status == AsyncOperationStatus.Succeeded && complete.Result != null) 
            { 
                AddSandboxItems(complete.Result, all, cats); 
            }
            else
            {
                Debug.LogWarning("Could not load sandbox prop data: " + (complete.OperationException?.Message ?? "not found or idk"));
            }
            AddAllPrefabs(all, cats);

            all.Sort((a, b) =>
            {
                int byIcon = (a.IconKey == null ? 1 : 0).CompareTo(b.IconKey == null ? 1 : 0);
                return byIcon != 0 ? byIcon: string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
            });

            Items = all;
            Categories = cats.ToArray();
            Loaded = true;
            Loading = false;
        };
    }


    private static void AddSandboxItems(SandboxMenuPropSpawnerCategoriesData data, List<PropItem> all, List<string> cats)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var group in data.GetPropSpawners() ?? [])
        {
            if (group?.sandboxMenuCategories == null) continue;

            foreach (var cat in group.sandboxMenuCategories)
            {
                if (cat == null) continue;
                var catName = SandboxCategoryName(cat.name);

                foreach (var prop in cat.GetProps() ?? [])
                {
                    if (prop == null || !prop.IsValid())
                    { 
                        continue; 
                    }
                    var guid = prop.GetPropPrefab().AssetGUID;
                    if (string.IsNullOrEmpty(guid) || !seen.Add(guid)) { continue; }

                    var iconRef = prop.GetPropTexture();
                    string iconKey = (iconRef != null && iconRef.RuntimeKeyIsValid()) ? iconRef.RuntimeKey?.ToString() : null;

                    all.Add(new PropItem
                    {
                        Name = NameCleanUp(prop.name),
                        Category = catName,
                        Guid = guid,
                        IconKey = iconKey,
                    });

                    if (!cats.Contains(catName)) 
                    { 
                        cats.Add(catName); 
                    }
                }
            }
        }
    }

    public class KeyGroup : MonoBehaviour
    {
        public string InternalId;
        public readonly HashSet<string> Keys = new(StringComparer.OrdinalIgnoreCase);
    }

    private static void AddAllPrefabs(List<PropItem> all, List<string> cats)
    {
        var byPrimary = new Dictionary<string, KeyGroup>(StringComparer.OrdinalIgnoreCase);
        foreach (var locate in Addressables.ResourceLocators)
        {
            foreach (var rawer in locate.Keys)
            {
                string key = rawer as string;
                if (key == null) continue;

                if (!locate.Locate(key, null, out IList<IResourceLocation> resources) || resources == null) continue;

                foreach (var resource in resources)
                {
                    if (resource.ResourceType != typeof(GameObject)) continue;

                    if (!byPrimary.TryGetValue(resource.PrimaryKey, out KeyGroup group))
                    {
                        byPrimary[resource.PrimaryKey] = group = new()
                        { 
                            InternalId = resource.InternalId 
                        };
                        group.Keys.Add(key);
                    }
                }
            }
        }

        var byGuid = new Dictionary<string, PropItem>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in all)
        {
            if (item.Guid != null) byGuid[item.Guid] = item;
        }
        bool addedOther = false;
        foreach (var _keyValue in byPrimary)
        {
            var keys = _keyValue.Value.Keys;
            var guid = keys.FirstOrDefault(IsGuid);
            var address = keys.Where(key => !IsGuid(key)).OrderBy(key => key.Length).FirstOrDefault();
            if (guid == null && address == null) 
            { 
                continue; 
            
            }
            if (guid != null && byGuid.TryGetValue(guid, out PropItem existing))
            {
                existing.Address ??= address;
                continue;
            }
            PropItem item = new()
            {
                Name = GetName(_keyValue.Value.InternalId, address ?? guid),
                Category = other,
                Guid = guid,
                Address = address,
            };
            all.Add(item);
            if (guid != null) 
            { 
                byGuid[guid] = item; 
            }
            addedOther = true;
        }
        if (addedOther && !cats.Contains(other)) 
        { 
            cats.Add(other); 
        }
    }

    public static bool IsGuid(string key)
    {
        if (key.Length != 32) { return false; }
        foreach (var car in key)
        {
            if (!((car >= '0' && car <= '9') || (car >= 'a' && car <= 'f') || (car >= 'A' && car <= 'F'))) return false;
        }
        return true;
    }

    public static string GetName(string internalId, string fallback)
    {
        var src = string.IsNullOrEmpty(internalId) ? fallback : internalId;

        var normaliz= src.Replace('\\', '/');

        var last = normaliz.Contains("/") ? normaliz.Substring(normaliz.LastIndexOf('/') + 1) : normaliz;

        var name = last.Contains(".") ? last[..last.LastIndexOf('.')] : last;

        return string.IsNullOrEmpty(name) ? fallback : name;
    }

    static string SandboxCategoryName(string an_n)
    {
        var text = an_n ?? "";
        const string marke = "SandboxMenuCategoryScriptableObject_";
        int aWt = text.LastIndexOf(marke, StringComparison.Ordinal);
        return NameCleanUp(aWt < 0 ? text : text[(aWt + marke.Length)..]);
    }

    private static string NameCleanUp(string nOa)
    {
        var text = nOa ?? "";
        foreach (var sux in new[] { "_SandboxMenuPropScriptableObject", "_SandboxMenuCategoryScriptableObject" })
        {
            if (text.EndsWith(sux, StringComparison.OrdinalIgnoreCase))
            {
                text = text.Substring(0, text.Length - sux.Length);
            }
        }

        foreach (var prefix in new[] { "Prop_", "Vehicle_", "PropSpawner_", "VehicleSpawner_" })
        {
            if (text.StartsWith(prefix, StringComparison.Ordinal))
            {
                text = text[prefix.Length..];
            }
        }
        text = text.Replace('_', ' ').Trim();

        var build = new StringBuilder(text.Length + 8);

        for (int i = 0; i < text.Length; i++)
        {
            if (i > 0 && char.IsUpper(text[i]) && char.IsLower(text[i - 1])) {
                build.Append(' '); 
            }
            build.Append(text[i]);
        }
        text = build.ToString();

        if (text.Length == 0) return nOa ??"";
        return char.ToUpper(text[0], CultureInfo.InvariantCulture) + text.Substring(1);
    }


    public static IconTextrue GetIcon(PropItem item)
    {
        if (item.IconKey == null) { return null; }

        if (icons.TryGetValue(item.IconKey, out IconTextrue tex)) 
        { 
            return tex; 
        }

        if (requested.Add(item.IconKey)) LoadIcon(item.IconKey);
        { 
            return null; 
        }
    }

    private static void LoadIcon(string key)
    {
        try
        {
            if (key.IndexOf('[') >= 0)
            {
                Addressables.LoadAssetAsync<Sprite>(key).Completed += op => _Sprite(key, op, op.Result);
            }
            else
            {
                Addressables.LoadAssetAsync<UnityEngine.Object>(key).Completed += op => _Sprite(key, op, op.Result);
            }
        }
        catch (Exception uha)
        {
            Debug.LogWarning("Icon loading failed for " + key + ": " + uha.Message);
        }
    }

    private static void _Sprite(string key, AsyncOperationHandle operationHandle, UnityEngine.Object ueoa)
    {
        operationHandles.Add(operationHandle);
        if (operationHandle.Status != AsyncOperationStatus.Succeeded || ueoa == null) return;

        Texture textrue;
        Rect _rect; // in pixels

        var sprite = ueoa as Sprite;
        var texture = ueoa as Texture;

        if (sprite != null && sprite.texture != null)
        {
            textrue = sprite.texture; _rect = sprite.textureRect;
        }
        else if (texture != null)
        {
            textrue = texture; _rect = new Rect(0, 0, texture.width, texture.height);
        }
        else 
        { 
            return; 
        }
        float _width =textrue.width, _height = textrue.height;

        icons[key] = new ()
        {
            Id = textrue.GetNativeTexturePtr(),
            UV0 =new Vec2(_rect.x / _width, (_rect.y + _rect.height) / _width),
            UV1 =new Vec2((_rect.x + _rect.width) / _width, _rect.y / _width),
        };
    }
}
