//using System.Numerics;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;

namespace DawnMods.PlayerHelper;

public class PlayerMods : PlayerUtils
{
    public static void Explode()
    {
        if (Input.GetMouseButtonDown(0))
        {
            var cam = Camera.main;
            if (cam == null)
            {
                var ray = cam.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, 100))
                {
                    var rb = hit.collider.attachedRigidbody;
                    if (rb != null)
                    {
                        rb.AddExplosionForce(1500, hit.point, 5, 1, ForceMode.Impulse);
                        Collider[] colliders = Physics.OverlapSphere(hit.point, 5);
                        foreach (var collider in colliders)
                        {
                            var attached = collider.attachedRigidbody;
                            if (attached != null && attached != rb)
                            {
                                attached.AddExplosionForce((float)(1500 * 0.5), hit.point, 5, 1, ForceMode.Impulse);
                            }
                        }
                    }
                }
            }
        }
    }
}