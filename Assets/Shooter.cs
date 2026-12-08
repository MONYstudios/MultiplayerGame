using Unity.Netcode;
using UnityEngine;

public class Shooter : NetworkBehaviour
{
    void Update()
    {
        if (!IsOwner) return;
        if (Input.GetKeyDown(KeyCode.E))
        {
            GetComponent<Health>().takeDamage(20);
        }

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 2f);

            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                
                Debug.Log("Getroffen: " + hit.collider.name);

                Health targetHealth = hit.collider.GetComponentInParent<Health>();

                if (targetHealth == null || targetHealth.NetworkObject == NetworkObject)
                    return;

                DealDamageServerRpc(targetHealth.NetworkObject);
            }
        }
    }

    [Rpc(SendTo.Server)]
    private void DealDamageServerRpc(NetworkObjectReference target)
    {
        if (target.TryGet(out NetworkObject targetObject))
        {
            Health targetHealth = targetObject.GetComponent<Health>();

            if (targetHealth != null)
            {
                targetHealth.takeDamage(20);
            }
        }
    }
}
