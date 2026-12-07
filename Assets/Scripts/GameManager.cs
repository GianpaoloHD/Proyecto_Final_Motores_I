using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Sistema de vidas")]
    [SerializeField] private int startingLives = 3;
    [SerializeField] private int maxLives = 5;

    private int currentLives;
    

    [Header("Interfaz")]
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private GameObject gameOverPanel;


    

    private bool gameOver = false;

    private void Start()
    {
        currentLives = startingLives;
        UpdateLivesUI();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateLivesUI();
    }

    public bool LoseLife()
    {
        if (gameOver)
            return true;

        currentLives--;

        UpdateLivesUI();

        Debug.Log("Vidas restantes: " + currentLives);

        if (currentLives <= 0)
        {
            GameOver();
            return true;
        }

        return false;
    }

    private void UpdateLivesUI()
    {
        if (livesText != null)
        {
            livesText.text = "Vidas: " + currentLives;
        }
    }

    private void GameOver()
    {
        gameOver = true;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Debug.Log("GAME OVER");
    }

    public bool IsGameOver()
    {
        return gameOver;
    }

    public void RestartLevel()
    {
        // Restaurar las vidas
        currentLives = startingLives;

        // Quitar el estado de Game Over
        gameOver = false;

        // Actualizar contador
        UpdateLivesUI();

        // Ocultar panel de derrota
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        // Buscar al jugador
        PlayerMovement2D player = FindFirstObjectByType<PlayerMovement2D>();

        if (player != null)
            player.RestartPlayer();

        Debug.Log("Nivel reiniciado");
    }

    public bool AddLife()
    {
        if (gameOver)
            return false;

        if (currentLives >= maxLives)
        {
            Debug.Log("Ya tienes el máximo de vidas.");
            return false;
        }

        currentLives++;

        UpdateLivesUI();

        Debug.Log("Vida obtenida. Vidas actuales: " + currentLives);

        return true;
    }
}