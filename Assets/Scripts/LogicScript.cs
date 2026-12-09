using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LogicScript : MonoBehaviour
{
    public int score;
    public Text scoreText;
    public Text lastScoureText;
    public Text bestScoureText;
    public GameObject gameOverScreen;
    public GameObject pauseText;
    public bool isGameStarted;
    public float increasePipeSpeed = 1.0f;
    public float pipeMoveSpeed = 5;
    public int playerHealth = 0;

    private void Start()
    {
        Time.timeScale = 0.0f;
    }
    void Update()
    {
        if(isGameStarted && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Pause();
        }
        // If the game hasn't started AND the player presses Space
        if (!isGameStarted && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            StartGame();
        }
    }

    private void StartGame()
    {
        isGameStarted = true;
        Time.timeScale = 1.0f;
        pauseText.SetActive(false); // Hide the start text
    }
    [ContextMenu("Increase Score")]
    public void addScore(int scoreToAdd)
    {
        score += scoreToAdd;
        scoreText.text = score.ToString();
        if (score % 5 == 0)
        {
            pipeMoveSpeed += increasePipeSpeed;
        }
    }
    public void reset()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void Pause()
    {
        Time.timeScale = 0f;
        isGameStarted = false;
        pauseText.SetActive(true);
    }
    public void GameOver()
    {
        Time.timeScale = 0f;
        PlayerPrefs.SetInt("LastScore", score);
        var bestScoure=PlayerPrefs.GetInt("BestScore", 0);
        if (score > bestScoure)
        {
            PlayerPrefs.SetInt("BestScore", score);
            PlayerPrefs.Save();
            bestScoure = score;
        }
        
        lastScoureText.text = $"LastScore: {score}";
        bestScoureText.text = $"BestScore: {bestScoure}";
        gameOverScreen.SetActive(true);
    }
    
}
