using TMPro;
using Unity.Netcode;
using UnityEngine;

public class playerManager : NetworkBehaviour
{
    [SerializeField] private TextMeshProUGUI playerList;

    public override void OnNetworkSpawn()
    {
        playerList.text = "";
        // Join
        NetworkManager.Singleton.OnClientConnectedCallback += updateList;
        // Leave
        NetworkManager.Singleton.OnClientDisconnectCallback += updateList;

        updateList(0);
    }


    private void updateList(ulong id)
    {
        Debug.Log("Connected Player ID's:");
         foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            Debug.Log("- " + client.ClientId);
            string myName = PlayerPrefs.GetString("PlayerName", "Player");
            playerList.text += myName;
        }
    }
}
