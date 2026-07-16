using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PauseMenu : MonoBehaviour
{
    public CanvasGroup pausePanel;
    public GameObject firstSelectedButton;

    private bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ContinueGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        isPaused = true;

        pausePanel.alpha = 1f;
        pausePanel.interactable = true;
        pausePanel.blocksRaycasts = true;

        Time.timeScale = 0f;

        EventSystem.current.SetSelectedGameObject(firstSelectedButton);
    }

    public void ContinueGame()
    {
        isPaused = false;

        pausePanel.alpha = 0f;
        pausePanel.interactable = false;
        pausePanel.blocksRaycasts = false;

        Time.timeScale = 1f;

        EventSystem.current.SetSelectedGameObject(null);
    }

    public void ExitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}