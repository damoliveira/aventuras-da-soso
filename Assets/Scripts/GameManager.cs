using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Status do Jogo")]
    public int lives = 3;
    public int score = 0;
    public int questItemsCollected = 0;

    [Header("HUD (TextMeshPro)")]
    public TMP_Text livesText;
    public TMP_Text scoreText;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateHUD();
    }

    public void AddScore(int amount, bool isQuestItem)
    {
        score += amount;
        if (isQuestItem) questItemsCollected++;
        UpdateHUD();
    }

    public void LoseLife(int amount)
    {
        lives -= amount;
        UpdateHUD();

        if (lives <= 0)
        {
            // Reinicia a fase atual ao perder todas as vidas
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void LoadNextLevel()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
        else
            SceneManager.LoadScene(0); // Volta para o Menu Principal ao zerar
    }

    private void UpdateHUD()
    {
        if (livesText != null) livesText.text = "Vidas: " + lives;
        if (scoreText != null) scoreText.text = "Pontos: " + score;
    }
}