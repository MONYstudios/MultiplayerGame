using Unity.Netcode;
using UnityEngine.SceneManagement;
using UnityEngine;

public class WaitingRoomManager : NetworkBehaviour
{
    public void LoadGame()
    {
        if (!IsServer) return;

        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnSceneLoaded;
        Debug.Log("Loading...");
        NetworkManager.Singleton.SceneManager.LoadScene(
            "SampleScene",
            LoadSceneMode.Single
        );
    }

    private void OnSceneLoaded(
        string sceneName,
        LoadSceneMode mode,
        System.Collections.Generic.List<ulong> clientsCompleted,
        System.Collections.Generic.List<ulong> clientsTimedOut)
    {
        if (sceneName != "SampleScene") return;

        Debug.Log("Alle Spieler haben die Szene geladen!");

        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= OnSceneLoaded;
    }
}