using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    public GameObject pauseMenuPanel;

    // Open the pause menu
    public void OpenPauseMenu()
    {
        pauseMenuPanel.SetActive(true);
    }

    // Resume the story
    public void ResumeGame()
    {
        pauseMenuPanel.SetActive(false);
    }

    // Go back to the main menu
    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    // Exit the game
    public void QuitGame()
    {
        Debug.Log("Game closed.");
        Application.Quit();
    }
}