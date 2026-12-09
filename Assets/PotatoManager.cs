using System.Collections;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class PotatoManager : NetworkBehaviour
{
    [SerializeField] private TextMeshProUGUI playerList;
    public override void OnNetworkSpawn()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += updateList;
        NetworkManager.Singleton.OnClientDisconnectCallback+= updateList;

        updateList(0);
    }

    void Start()
    {
        qeueGame();
    }

    public void qeueGame()
    {
        GivePotato(0);
    }

    private IEnumerator startGame()
    {
        Debug.Log("Warte 10 sekunden!");
        yield return new WaitForSeconds(10);
        GivePotato(0);
    }
    private void updateList(ulong id)
    {
        string players = "";

        foreach(var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            playerList.text += "Player ID: " + client.ClientId + "\n";
        }
        playerList.text = players;
    }


    public void GivePotato(ulong targetID)
    {
        if (!IsServer) return;
        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            Potato potato = client.PlayerObject.GetComponent<Potato>();
            potato.SetPotato(client.ClientId == targetID);
        }
    }
}
