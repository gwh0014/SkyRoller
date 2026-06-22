using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    public Transform player;
    public PlayerMovement playerMovement;

    [Header("UI")]
    public TMP_Text scoreText;
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;

    [Header("Settings")]
    public float fallThreshold = -5f;

    float startZ;
    float score;
    bool isGameOver;

    public bool IsGameOver => isGameOver;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        if (player != null) startZ = player.position.z;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        UpdateScoreText();
    }

    void Update()
    {
        if (isGameOver || player == null) return;

        float distance = player.position.z - startZ;
        if (distance > score) score = distance;
        UpdateScoreText();

        if (player.position.y < fallThreshold)
        {
            GameOver();
        }
    }

    void UpdateScoreText()
    {
        if (scoreText != null) scoreText.text = "Score: " + Mathf.FloorToInt(score);
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        if (playerMovement != null) playerMovement.StopMovement();
        if (finalScoreText != null) finalScoreText.text = "Score: " + Mathf.FloorToInt(score);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
