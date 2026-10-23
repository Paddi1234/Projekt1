using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject settingsPanel;
    public GameObject creditsPanel;

 
    public void NewGame()
    {
        SceneManager.LoadScene("Prologue");
    }

  
    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

   
    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }


    public void OpenCredits()
    {
        creditsPanel.SetActive(true);
    }


    public void CloseCredits()
    {
        creditsPanel.SetActive(false);
    }


    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Spiel beendet");
    }
}
