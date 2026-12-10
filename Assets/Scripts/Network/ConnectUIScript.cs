using UnityEngine;
using Unity.Netcode;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class ConnectUIScript : MonoBehaviour
{
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private string sceneToLoad = "WaitingRoom";

    private bool checkForNullReference()
    {
        if (hostButton == null || clientButton == null || inputField == null)
        {
            Debug.LogError("Hey a very important element wasn't found or asigned, please make sure to connect them!");
            return false;
        }
        return true;
    }
    private void Start()
    {
        if (!checkForNullReference())
            return;
        
        Debug.Log("InputField: " + inputField);
        Debug.Log("HostButton: " + hostButton);
        Debug.Log("ClientButton: " + clientButton);

        hostButton.onClick.AddListener(HostButtonOnClick);
        clientButton.onClick.AddListener(ClientButtonOnClick);
    }

    private void HostButtonOnClick()
    {
        handleUsername();

        bool success = NetworkManager.Singleton.StartHost();

        Debug.Log("Host gestartet: " + success);
        NetworkManager.Singleton.SceneManager.LoadScene(sceneToLoad, LoadSceneMode.Single);
        disableAll();
    }

    private void ClientButtonOnClick()
    {
        handleUsername();

        bool success = NetworkManager.Singleton.StartClient();
        Debug.Log("Client gestartet: " + success);
        disableAll();
    }
    private void handleUsername()
    {
        string username = inputField.text.ToString();
        if (string.IsNullOrWhiteSpace(username))
        {
            // TODO:
            // Random Hash-Value statt gleichbleibender Name für alle Spieler
            username = "Player-" + generateRandomName();
        }

        // PlayerName ist der Variablen Name unterwelchem die Username Variable gespeichert wird
        // z.B PlayerName = MONYtry
        // Ich dokumentiere mir das hier damit ich bei der Implemetation des WaitingRooms mehr Übersicht behalte!
        PlayerPrefs.SetString("PlayerName", username);
    }
    private string generateRandomName()
    {
        string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        int lengthOfString = 5;

        System.Random random = new System.Random();
        
        string userName = "";
        for (int i = 0; i < lengthOfString; i++)
            // Erstellt eine Random Zahl von 0 - länge von verfügbaren Zeichen!
            userName += chars[random.Next(0, chars.Length)];

        return userName;
    }

    private void disableAll()
    {
        hostButton.gameObject.SetActive(false);
        clientButton.gameObject.SetActive(false);
        inputField.gameObject.SetActive(false);
        Debug.Log("UI-Objects deactivated!");
    }
}
