using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HawkNetworking;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
namespace DawnMods.DawnModsSpawner;

public class PropSpawner : MonoBehaviour
{
    public static string text = "";

    private const float distance = 4f;
    private const float height = 1f;

    public static bool GetSpawnPos(PlayerController cp, out Vector3 cpos, out Quaternion quaternion)
    {
        cpos = default;
        quaternion = Quaternion.identity;
        var character = cp?.GetPlayerCharacter();
        if (character == null) 
        { 
            return false; 
        }

        var vector= Vector3.ProjectOnPlane(character.GetPlayerForward(), Vector3.up);
        if (vector.sqrMagnitude < 0.0001f) 
        {
            vector = Vector3.forward; 
        }
        vector.Normalize();

        cpos = character.GetPlayerPosition()+ vector * distance +Vector3.up *height;
        quaternion = Quaternion.LookRotation(vector, Vector3.up);
        return true;
    }

    public static void SpawnInFront(PropItem item, PlayerController controller, bool networked)
    {
        if (controller == null) 
        { 
           return; 
        }

        if (!GetSpawnPos(controller, out var pos, out var rot))
        {
            text = "there is not chracter to get the position from";
            return;
        }
        var cad = item.SpawnKeys();

        void _Finish(GameObject _object, bool networked, string note)
        {
            if (_object == null)
            {
                text = "Failed to spawn " + item.Name + ": no valid key";
                Debug.LogError("Failed to spawn \"" + item.Name + "\" gui("+ item.Guid +")");
                return;
            }
            VehicleFix.EnsureUnlocked(_object);
            text = "spawned " + item.Name + note;
        }

        if (networked)
        {
            SpawnNetworked(cad, pos, rot, _object =>
            {
                if (_object != null) 
                { 
                    _Finish(_object, true, ""); 
                    return; 
                }
                SpawnLocal(cad, pos, rot, local => _Finish(local, false, " local"));
            });
        }
        else
        {
            SpawnLocal(cad, pos, rot, game => _Finish(game, false, "localrn"));
        }
    }

    private static void SpawnNetworked(List<string> candidates, Vector3 pos, Quaternion rot, Action<GameObject> onDone)
    {
        void Tryit(int index)
        {
            if (index >= candidates.Count) 
            { 
                onDone?.Invoke(null); 
                return; 
            }

            NetworkPrefab.SpawnNetworkPrefab(candidates[index],behaviour =>
            {
                if (behaviour == null) 
                { 
                    Tryit(index + 1); return; 
                }
                onDone?.Invoke(behaviour.gameObject);
            },position: pos, rotation: rot, owner: null, bUseChunkSystem: true, bSendTransform: true, bCheckChunk: true);
        }
        Tryit(0);
    }

    private static void SpawnLocal(List<string> candidates, Vector3 pos, Quaternion rot, Action<GameObject> done)
    {
        void Tryit(int index)
        {
            if (index >= candidates.Count) 
            { 
                done?.Invoke(null); return;
            }

            AsyncOperationHandle<GameObject> handle;
            try
            {
                handle = Addressables.InstantiateAsync(candidates[index], pos, rot);
            }
            catch
            {
                Tryit(index + 1);
                return;
            }
            handle.Completed += complete =>
            {
                if (complete.Status == AsyncOperationStatus.Succeeded && complete.Result != null)
                {
                    done?.Invoke(complete.Result);
                    return;
                }
                if (complete.IsValid()) Addressables.Release(complete);
                Tryit(index + 1);
            };
        }
        Tryit(0);
    }
}

public static class VehicleFix
{
    public static void EnsureUnlocked(GameObject instance)
    {
        var vehicle = instance?.GetComponentInChildren<PlayerVehicle>();
        if (vehicle == null) 
        { 
            return; 
        }
        vehicle.SetIsOptimized(false);
        var movement = vehicle.GetComponent<PlayerVehicleMovement>();
        if (movement == null || !movement.IsLockedMovement()) 
        { 
            return;
        }
        if (movement.lockMovementHandles is IList list && list.Count != 0)
        {
            var handles = new object[list.Count];
            list.CopyTo(handles, 0);
            foreach (var handle in handles)
            {
                movement.ServerSetLockMovement(handle, false); 
            }
        }
    }
}
