using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuUI; // assign your PauseMenu Canvas
    private bool isPaused = false;

    void Update()
    {
        // Toggle pause with Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    // ----- Pause Menu -----
    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // ----- Shared Actions -----
    public void RestartGame()
    {
        Debug.Log("Restart button pressed");
        Time.timeScale = 1f;
        PlayerHealth.savedHealth = -1; // reset health

        SceneManager.LoadScene("RealLevel1"); // reload level
        Debug.Log("TimeScale: " + Time.timeScale);
    }

    public void BackToMainMenu()
    {
        Debug.Log("Back to Main Menu button pressed");
        Time.timeScale = 1f;
        PlayerHealth.savedHealth = -1; // reset health

        SceneManager.LoadScene("Level1"); // replace with your menu scene name
    }

    public void QuitGame()
    {
        Debug.Log("Quit button pressed");
        Application.Quit();
    }
}
