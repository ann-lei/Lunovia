using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject settingsPanel;
    public GameObject creditsPanel;

    void Start()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (creditsPanel  != null) creditsPanel.SetActive(false);
    }

    public void PlayGame()    { SceneManager.LoadScene("SampleScene"); }
    public void QuitGame()    { Application.Quit(); }

    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void OpenCredits()
    {
        if (creditsPanel != null) creditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        if (creditsPanel != null) creditsPanel.SetActive(false);
    }
}
