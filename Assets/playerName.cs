using UnityEngine;
using Unity.Netcode;
using TMPro;
using Unity.Collections;

public class PlayerName : NetworkBehaviour
{
    [SerializeField] private TMP_Text nameText;

    private NetworkVariable<FixedString64Bytes> playerName = new NetworkVariable<FixedString64Bytes>();

    // Beim Beitreten des Netzwerkes
    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            string myName = PlayerPrefs.GetString("PlayerName", "Player");
            SetPlayerNameServerRpc(myName);
        }

        playerName.OnValueChanged += OnNameChanged;

        UpdateNameText(playerName.Value.ToString());
    }

    [ServerRpc]
    private void SetPlayerNameServerRpc(string newName)
    {
        playerName.Value = newName;
    }

    private void OnNameChanged(FixedString64Bytes oldValue, FixedString64Bytes newValue)
    {
        UpdateNameText(newValue.ToString());
    }

    private void UpdateNameText(string newName)
    {
        nameText.text = newName;
    }

    
}