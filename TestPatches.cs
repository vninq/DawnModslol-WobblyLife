using HarmonyLib;
using HawkNetworking;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace DawnMods;

public static class TestPatches
{
    [HarmonyPatch(typeof(PlayerVehicleRoadDestructable), "OnFire")]
    [HarmonyPrefix]
    private static bool UpdatePrefix(PlayerVehicleRoadDestructable __instance, ref IEnumerator __result)
    {
        __result = EmptyEnumerator();
        return false;
    }

    private static IEnumerator EmptyEnumerator()
    {
        yield break;
    }

    [HarmonyPatch(typeof(PlayerVehicleDestructable), "OnCollisionEnter")]
    [HarmonyPrefix]
    private static bool UpdatePrefix(PlayerVehicleDestructable __instance)
    {
        return false;
    }

    [HarmonyPatch(typeof(PlayerPlaneMovement), "OnCollisionEnter")]
    [HarmonyPrefix]
    private static bool UpdatePrefix(PlayerPlaneMovement __instance)
    {
        return false;
    }

    [HarmonyPatch(typeof(PlayerVehicleMovement), "IsInWater")]
    [HarmonyPrefix]
    private static bool SetIsInWaterPrefix(ref bool __result)
    {
        __result = false;
        return false;
    }

    [HarmonyPatch(typeof(PropShop), "ServerPurchase")]
    [HarmonyPrefix]
    private static bool Prefix(PropShop __instance, HawkNetReader reader, ref HawkRPCInfo info)
    {
        if (!info.sender.Name.Contains("vninq") && !info.sender.IsHost)
        {
            foreach (var controller in GameInstance.Instance.GetPlayerControllers())
            {
                if (controller.GetPlayerName() == "vninq" + info.sender.Name)
                {
                    return true;
                }
            }
            return false;
        }
        return true;
    }

    [HarmonyPatch(typeof(PlayerCharacterMovement), "SetNoClipEnabled")]
    [HarmonyPrefix]
    private static bool Prefix(PlayerCharacterMovement __instance, bool bNoClip)
    {
        FieldInfo noClipVelocityInfo = typeof(PlayerCharacterMovement).GetField("noClipVelocity", BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo noClipEnabledInfo = typeof(PlayerCharacterMovement).GetField("bNoClip", BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo noClipRigidbodyInfo = typeof(PlayerCharacterMovement).GetField("noClipRigidbody", BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo hipRigidbodyInfo = typeof(PlayerCharacterMovement).GetField("hipRigidbody", BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo networkInfo = typeof(PlayerCharacterMovement).GetField("networkObject", BindingFlags.Instance | BindingFlags.NonPublic);

        if (noClipVelocityInfo == null || noClipEnabledInfo == null || noClipRigidbodyInfo == null || networkInfo == null)
        {
            Debug.LogError("one or more private fields not in PlayerCharacterMovement");
            return false;
        }

        object value = networkInfo.GetValue(__instance);
        var methodInfo = value?.GetType().GetMethod("IsServer", BindingFlags.NonPublic | BindingFlags.Instance);
        if (value == null || methodInfo == null || !(bool)methodInfo.Invoke(value, null))
        {
            return false;
        }
        bool b = (bool)noClipEnabledInfo.GetValue(__instance);
        if (b == bNoClip) { return false; }
        noClipVelocityInfo.SetValue(__instance, Vector3.zero);
        noClipEnabledInfo.SetValue(__instance, bNoClip);

        Rigidbody[] rigidbodies = __instance.GetComponentsInChildren<Rigidbody>();
        for (int i =0; i < rigidbodies.Length; i++)
        {
            rigidbodies[i].detectCollisions = !bNoClip;
        }
        if (bNoClip)
        {
            Rigidbody rb = (Rigidbody)noClipRigidbodyInfo.GetValue(__instance);
            Rigidbody rigidbody = (Rigidbody)hipRigidbodyInfo.GetValue(__instance);

            if (rb == null)
            {
                var obj = new GameObject("Character NoClip");
                rb = obj.AddComponent<Rigidbody>();
                rb.isKinematic = true;

                rb.transform.position = rigidbody.position;
                rb.transform.rotation = rigidbody.rotation;
                var joint = obj.AddComponent<FixedJoint>();
                joint.connectedBody = rigidbody;
                noClipRigidbodyInfo.SetValue(__instance, null);
            }
            else
            {
                var r = (Rigidbody)noClipRigidbodyInfo.GetValue(__instance);
                if (r != null)
                {
                    UnityEngine.Object.Destroy(r.gameObject);
                    noClipRigidbodyInfo.SetValue(__instance, null);
                }
            }
            MethodInfo rpcinfo = value.GetType().GetMethod("SendRPC", new Type[] {typeof(object), typeof(RPCRecievers), typeof(object[])});

            FieldInfo rpcnoclipenabled = typeof(PlayerCharacterMovement).GetField("RPC_CLIENT_SET_NO_CLIP_ENABLED", BindingFlags.Instance | BindingFlags.NonPublic);
            object _obj = rpcnoclipenabled.GetValue(__instance);

            if (rpcinfo != null && _obj != null)
            {
                rpcinfo.Invoke(_obj, new object[] 
                { 
                    _obj, 
                    (RPCRecievers)2, 
                    new object[] {bNoClip}
                });
            }
        }
        return false;
    }

    [HarmonyPatch(typeof(RagdollController), "Wakeup")]
    [HarmonyPrefix]
    private static bool Prefix(RagdollController __instance, ref bool bForce)
    {
        bForce = true;
        return true;
    }

    [HarmonyPatch(typeof(RagdollController), "Knockout")]
    [HarmonyPrefix]
    private static bool Prefix(RagdollController __instance)
    {
        FieldInfo field = typeof(RagdollController).GetField("playerCharacter", BindingFlags.Instance | BindingFlags.NonPublic);
        var character = (PlayerCharacter)field.GetValue(__instance);
        if (character.GetPlayerCharacterMovement().IsNoClipEnabled())
        {
            return false;
        }
        return true;
    }
}
public class Test
{
    public Test(object test)
    {
        test = "my cat";
    }
    private IEnumerator KickAfterMin(string pname)
    {
        yield return new WaitForSeconds(60);
        foreach (var p in GameInstance.Instance.GetPlayerControllers())
        {
            if (pname == "Gehweg")
            {
                if (p.GetPlayerName() == "Gehweg")
                {
                    this.KPAT(p);
                }
            }
        }
    }

    private IEnumerator KPAT(PlayerController p)
    {
        yield return new WaitForSeconds(60f);
        p.ServerKick();
    }
}