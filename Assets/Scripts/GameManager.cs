using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI Elements")]
    public Text scoreText;
    public Text timerText;
    public GameObject pauseMenu;
    public GameObject gameOverPanel;
    public Text finalScoreText;
    
    [Header("Game Settings")]
    public int totalCollectibles = 10;
    public float gameTime = 180f; // 3 minutes
    
    private int score = 0;
    private float currentTime;
    private bool isPaused = false;
    private bool gameEnded = false;
    
    void Start()
    {
        currentTime = gameTime;
        UpdateUI();
        
        // Create UI if it doesn't exist
        CreateUIIfNeeded();
    }
    
    void Update()
    {
        if (!gameEnded)
        {
            // Update timer
            currentTime -= Time.deltaTime;
            
            if (currentTime <= 0)
            {
                currentTime = 0;
                EndGame();
            }
            
            UpdateUI();
            
            // Pause functionality
            if (Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }
        
        // Restart game
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
    }
    
    public void CollectItem()
    {
        score++;
        
        // Check win condition
        if (score >= totalCollectibles)
        {
            EndGame(true);
        }
    }
    
    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score + "/" + totalCollectibles;
            
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(currentTime / 60);
            int seconds = Mathf.FloorToInt(currentTime % 60);
            timerText.text = string.Format("Time: {0:00}:{1:00}", minutes, seconds);
        }
    }
    
    void TogglePause()
    {
        isPaused = !isPaused;
        
        if (isPaused)
        {
            Time.timeScale = 0f;
            if (pauseMenu != null) pauseMenu.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Time.timeScale = 1f;
            if (pauseMenu != null) pauseMenu.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
    
    void EndGame(bool won = false)
    {
        gameEnded = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null)
            {
                finalScoreText.text = won ? 
                    "Congratulations! You collected all items!\nFinal Score: " + score :
                    "Time's up! Final Score: " + score + "/" + totalCollectibles;
            }
        }
        
        Debug.Log(won ? "Player Won!" : "Game Over - Time's up!");
    }
    
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void QuitGame()
    {
        Application.Quit();
    }
    
    void CreateUIIfNeeded()
    {
        // This method can be expanded to create UI elements programmatically
        // For now, it's a placeholder for UI setup
        if (scoreText == null || timerText == null)
        {
            Debug.LogWarning("UI elements not assigned in GameManager. Please assign them in the inspector.");
        }
    }
}
