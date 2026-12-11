using Unity.Netcode;
using UnityEngine.SceneManagement;
using UnityEngine;

public class WaitingRoomManager : NetworkBehaviour
{
    private GameObject player;
    private Playermovment playermovment;
    public void LoadGame()
    {
        Debug.Log("Loading...");
        NetworkManager.Singleton.SceneManager.LoadScene("SampleScene", LoadSceneMode.Single);
    }
}