using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class MainMenuController : MonoBehaviour
{
    public GameObject quitConfirmationPanel;
    public GameObject messagePanel;
    public TMP_Text messageText;

    private Coroutine messageCoroutine;

    private void Start()
    {
        quitConfirmationPanel.SetActive(false);
        messagePanel.SetActive(false);
    }

    // Start the game if the player is logged in
    public void PlayGame()
    {
        if (FirebaseManager.Instance == null ||
            !FirebaseManager.Instance.IsReady)
        {
            ShowMessage("Connecting to Firebase. Please wait.");
            return;
        }

        if (FirebaseManager.Instance.auth.CurrentUser == null)
        {
            ShowMessage("Please log in first.");
            return;
        }

        SceneManager.LoadScene("Story");
    }

    // Open the login scene
    public void OpenLogin()
    {
        SceneManager.LoadScene("Login");
    }

    // Show quit confirmation
    public void ShowQuitConfirmation()
    {
        quitConfirmationPanel.SetActive(true);
    }

    // Confirm quitting the game
    public void ConfirmQuit()
    {
        Application.Quit();
    }

    // Cancel quitting
    public void CancelQuit()
    {
        quitConfirmationPanel.SetActive(false);
    }

    // Show a message on the screen
    public void ShowMessage(string message)
    {
        if (messagePanel == null || messageText == null)
            return;

        if (messageCoroutine != null)
            StopCoroutine(messageCoroutine);

        messageText.text = message;
        messagePanel.SetActive(true);

        messageCoroutine = StartCoroutine(HideMessage());
    }

    // Hide the message after 3 seconds
    private IEnumerator HideMessage()
    {
        yield return new WaitForSeconds(3f);

        messagePanel.SetActive(false);
        messageCoroutine = null;
    }
}