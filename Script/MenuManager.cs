using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    
    public void LoadLevel1()
    {
        Debug.Log("Level 1 button pressed");
        SceneManager.LoadScene("RealLevel1"); // must match scene name exactly
    }

    public void QuitGame()
    {
        Debug.Log("Quit button pressed");
        Application.Quit(); // works only in a built game, not in editor
    }
}
