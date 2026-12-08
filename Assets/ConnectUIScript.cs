using UnityEngine;
using Unity.Netcode;
using UnityEngine.UI;
using TMPro;

public class ConnectUIScript : MonoBehaviour
{
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private TMP_InputField inputField;

    private void Start()
    {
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
            username = "Unknown-Player";
        }
        PlayerPrefs.SetString("PlayerName",username);
    }
    private void disableAll()
    {
        hostButton.gameObject.SetActive(false);
        clientButton.gameObject.SetActive(false);
        inputField.gameObject.SetActive(false);
        Debug.Log("UI-Objects deactivated!");
    }
}
