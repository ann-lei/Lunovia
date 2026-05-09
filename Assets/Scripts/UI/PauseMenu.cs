using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;

    bool _paused;

    void Update()
    {
        if (UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame)
            Toggle();
    }

    void Toggle()
    {
        _paused = !_paused;
        pausePanel.SetActive(_paused);
        Time.timeScale = _paused ? 0f : 1f;
        Cursor.visible = _paused;
        Cursor.lockState = _paused ? CursorLockMode.None : CursorLockMode.Locked;
    }

    public void Resume()
    {
        _paused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void QuitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
