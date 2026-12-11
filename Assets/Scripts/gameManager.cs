using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class gameManager : NetworkBehaviour
{
    private Playermovment playermovment;
    public override void OnNetworkSpawn()
    {
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        updatePlayer();
    }

    private void updatePlayer()
    {
        if (NetworkManager.Singleton.LocalClient == null)
            return;

        GameObject player = NetworkManager.Singleton.LocalClient.PlayerObject.gameObject;
        if (player == null)
            return;

        playermovment = player.GetComponent<Playermovment>();
        if (playermovment == null)
            return;

        bool canMove = SceneManager.GetActiveScene().name == "SampleScene";

        playermovment.setCanWalk(canMove);

        Cursor.lockState = canMove
            ? CursorLockMode.Locked
            : CursorLockMode.None;

        Cursor.visible = !canMove;


    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
