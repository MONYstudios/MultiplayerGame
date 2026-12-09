using TMPro;
using Unity.Netcode;
using UnityEngine;


public class Potato : NetworkBehaviour
{
    [SerializeField] private NetworkVariable<bool> hasPotato = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
   
    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        hasPotato.Value = false;
    }

    public void SetPotato(bool value)
    {
        if (!IsServer) return;
        hasPotato.Value = value;
        Debug.Log("potato erhalten!");
    }
    public bool getHasPotato()
    {
        return hasPotato.Value;
    }

    [ServerRpc]
    public void TransferPotatoServerRpc(ulong targetNetworkObject)
    {
        if (!hasPotato.Value) return;

        // Zielobjekt finden
        if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(
            targetNetworkObject, out NetworkObject targetObject))
            return;

        Potato target = targetObject.GetComponent<Potato>();
        if (target == null || target == this)
            return;

        hasPotato.Value = false;
        Debug.Log("Potato abgeben!");
        target.hasPotato.Value = true;
        
    }

    void Update()
    {
        if (!IsOwner) return;
       
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 2f);

            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {

                Debug.Log("Getroffen: " + hit.collider.name);

                Potato target = hit.collider.GetComponentInParent<Potato>();

                if (target == null || target.NetworkObject == NetworkObject)
                    return;
                TransferPotatoServerRpc(target.NetworkObjectId);
            }
        }
    }

}