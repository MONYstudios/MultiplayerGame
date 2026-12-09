using UnityEngine;

public class LobbyMenu : MonoBehaviour
{
    [SerializeField] private GameObject[] openedPanel;

    void Start()
    {
        closeAllPanels();
    }
    public void quitApplication()
    {
        Debug.Log("See ya!");
        Application.Quit();
    }

    public void onPressCanva(GameObject canvaToOpen)
    {
        closeAllPanels();
        canvaToOpen.SetActive(true);
    }


    private void closeAllPanels()
    {
        foreach (GameObject panel in openedPanel)
            panel.SetActive(false);
        
    }
}
