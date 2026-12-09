using System.Collections.Generic;
using UnityEngine;

public class LobbyMenu : MonoBehaviour
{
    [SerializeField] private List<GameObject> openedPanel;
    [SerializeField] private GameObject lobbyPanel;
    void Start()
    {
        closeAllPanels();
        if (lobbyPanel == null)
        {
            Debug.LogError("Hey the lobby-panel wasn't asigned!");
            return;
        }
        lobbyPanel.SetActive(true);
    }
    public void quitApplication()
    {
        Debug.Log("See ya!");
        Application.Quit();
    }

    public void onPressOpenPanel(GameObject panelToOpen)
    {
        if (panelToOpen == null)
        {
            Debug.LogError("Given Panel wasn't found!");
            return;
        }

        closeAllPanels();
        openedPanel.Add(panelToOpen.gameObject);

        panelToOpen.SetActive(true);
    }

    private void closeAllPanels()
    {

        foreach (GameObject panel in openedPanel)
        {
            panel.SetActive(false);
        }
        openedPanel.Clear();            
    }
}
