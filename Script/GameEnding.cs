using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEnding : MonoBehaviour
{
    public float fadeDuration = 1f;
    public float displayImageDuration = 1f;
    public GameObject player;
    public CanvasGroup exitBackgroundImageCanvasGroup;
    public CanvasGroup caughtBackgroundImageCanvasGroup;
    public GameObject overImageBackground; // assign in Inspector

    public AudioClip exitSound;           // assign in Inspector
    public AudioClip caughtSound;         // assign in Inspector
    public AudioSource backgroundMusic; // assign in Inspector


    public BoxCollider exitZoneCollider; // assign in Inspector
    public int requiredKeyCards = 1;

    bool m_IsPlayerAtExit;
    bool m_IsPlayerCaught;
    float m_Timer;
    

    private PlayerMovement playerMovement;
    private PlayerHealth playerHealth;

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        playerMovement = player.GetComponent<PlayerMovement>();
        playerHealth = player.GetComponent<PlayerHealth>();
        exitZoneCollider.enabled = false; // disabled until keycard collected
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player)
    {
        m_IsPlayerAtExit = true;

        if (playerMovement.keyCards >= requiredKeyCards)
        {
            EndLevel(exitBackgroundImageCanvasGroup, false);
            exitBackgroundImageCanvasGroup.gameObject.SetActive(true);

    if (exitSound != null)
        AudioSource.PlayClipAtPoint(exitSound, player.transform.position);
            // add timer logic here if you want delay before load
            if (backgroundMusic != null)
        backgroundMusic.Pause(); // pause background music
            
        }
        else
        {
            Debug.Log("You need a Keycard to escape!");
        }
    }
    }

    public void CaughtPlayer()
    {
        m_IsPlayerCaught = true;
        if (caughtSound != null)
    AudioSource.PlayClipAtPoint(caughtSound, player.transform.position);
    if (backgroundMusic != null)
    backgroundMusic.Pause(); // pause background music

        // Decrease health by 25 when caught
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(25);

            if (playerHealth.currentHealth <= 0)
            {
                ShowGameOver();
            }
            else
            {
                m_IsPlayerCaught = true; // still show caught canvas
            }
        }
        
    }

    void ShowGameOver()
    {
        overImageBackground.SetActive(true); // show UI
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Debug.Log("Restart button pressed");

        // Unpause game
        Time.timeScale = 1f;

        // Reset health for new run
        PlayerHealth.savedHealth = -1;

        // Reload your scene cleanly
        SceneManager.LoadScene("RealLevel1");
        Debug.Log("TimeScale: " + Time.timeScale);
    }



    public void BackToMainMenu()
    {
        Debug.Log("Back to Main Menu button pressed");
        Time.timeScale = 1f;
        PlayerHealth.savedHealth = -1; // reset health
        SceneManager.LoadScene("Level1"); // replace with your menu scene name
    }



    void Update()
    {
        if (m_IsPlayerAtExit)
        {
            if (playerMovement.keyCards >= requiredKeyCards)
            {
                EndLevel(exitBackgroundImageCanvasGroup, false);
                // Mark exit as active → pause menu should check this
                exitBackgroundImageCanvasGroup.gameObject.SetActive(true);
                
            }
            else
            {
                Debug.Log("You need a Keycard to escape!");
            }
        }
        else if (m_IsPlayerCaught)
        {
            if (playerHealth.currentHealth > 0)
            {
                // Show caught UI
                caughtBackgroundImageCanvasGroup.gameObject.SetActive(true);
                caughtBackgroundImageCanvasGroup.alpha = 1f;

                // Increase timer
                m_Timer += Time.deltaTime;

                // After 2 seconds, hide UI and respawn
                if (m_Timer > 2f)
                {
                    caughtBackgroundImageCanvasGroup.alpha = 0f;
                    caughtBackgroundImageCanvasGroup.gameObject.SetActive(false);

                    player.GetComponent<PlayerMovement>().RespawnPlayer();

                    m_IsPlayerCaught = false;
                    m_Timer = 0f;
                }
            }
            else
            {
                // HP = 0 → show Game Over UI
                ShowGameOver();
            }
        }
    }

    void EndLevel(CanvasGroup imageCanvasGroup, bool doRestart)
{
    m_Timer += Time.deltaTime;
    imageCanvasGroup.alpha = m_Timer / fadeDuration;

    if (m_Timer > fadeDuration + displayImageDuration)
    {
        // Stop fading once fully visible
        imageCanvasGroup.alpha = 1f;

        // Keep the exit image active and allow button interaction
        imageCanvasGroup.interactable = true;
        imageCanvasGroup.blocksRaycasts = true;

        Debug.Log("Exit image fully visible — staying in scene.");
    }
}


    void ShowCaught()
    {
        caughtBackgroundImageCanvasGroup.gameObject.SetActive(true);
        caughtBackgroundImageCanvasGroup.alpha = 1f;

        // Respawn player
        player.GetComponent<PlayerMovement>().RespawnPlayer();

        // Reset flags and timer
        m_IsPlayerCaught = false;
        m_Timer = 0f;

        HideCaught();
    }

    void HideCaught()
{
    caughtBackgroundImageCanvasGroup.alpha = 0f;
    caughtBackgroundImageCanvasGroup.gameObject.SetActive(false);
}


}
