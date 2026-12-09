using TMPro;
using Unity.Netcode;
using UnityEngine;


public class Potato : NetworkBehaviour
{
    [SerializeField] private NetworkVariable<bool> hasPotato = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    [SerializeField] private TextMeshProUGUI potatoText;
    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            hasPotato.Value = false;
        }

        hasPotato.OnValueChanged += OnPotatoChanged;
        UpdatePotatoUI(hasPotato.Value);
    }

    public override void OnNetworkDespawn()
    {
        hasPotato.OnValueChanged -= OnPotatoChanged;
    }

    private void OnPotatoChanged(bool oldValue, bool newValue)
    {
        UpdatePotatoUI(newValue);
    }

    private void UpdatePotatoUI(bool value)
    {
        if (potatoText == null) return;

        potatoText.text = value ? "HOT POTATO!" : "...";
    }


    public void SetPotato(bool value)
    {
        if (!IsServer) return;
        hasPotato.Value = value;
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
        target.hasPotato.Value = true;
        target.GetComponent<Health>().takeDamage(101);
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