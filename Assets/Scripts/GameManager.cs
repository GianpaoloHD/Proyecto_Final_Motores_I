using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Configuración de vidas")]
    [SerializeField] private int startingLives = 3;
    [SerializeField] private int maxLives = 5;

    [Header("Interfaz")]
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text documentsText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text levelText;

    private bool gameOver = false;

    private void Start()
    {
        // Inicializar solamente al comenzar una partida nueva
        if (!GameSession.initialized)
        {
            GameSession.StartNewGame();
        }
        if (levelText != null)
        {
            levelText.text = "Nivel: " + SceneManager.GetActiveScene().name;
        }
        gameOver = false;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateUI();
    }

    // ACTUALIZAR INTERFAZ
    private void UpdateUI()
    {
        if (livesText != null)
            livesText.text = "Vidas: " + GameSession.lives;

        if (documentsText != null)
            documentsText.text = "Documentos: " + GameSession.documents;
    }

    // PERDER UNA VIDA
    public bool LoseLife()
    {
        if (gameOver)
            return true;

        GameSession.lives--;

        UpdateUI();

        Debug.Log("Vidas restantes: " + GameSession.lives);

        if (GameSession.lives <= 0)
        {
            GameOver();
            return true;
        }

        // SONIDO DE DAÑO
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayHit();

        return false;
    }
    // RECUPERAR UNA VIDA
    public bool AddLife()
    {
        if (gameOver || GameSession.lives >= maxLives)
            return false;

        GameSession.lives++;

        // SONIDO DE CORAZON
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayHeartPickup();

        UpdateUI();

        return true;
    }

    // RECOGER DOCUMENTO
    public void CollectDocument(string documentID, GameObject document)
    {
        if (gameOver || document == null)
            return;

        if (string.IsNullOrEmpty(documentID))
        {
            Debug.LogError("El documento no tiene un ID asignado.");
            return;
        }

        // Evitar recoger dos veces el mismo documento
        if (GameSession.collectedDocumentIDs.Add(documentID))
        {
            GameSession.documents++;

            // SONIDO DE DOCUMENTO
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayDocumentPickup();

            document.SetActive(false);

            UpdateUI();

            Debug.Log("Documentos recogidos: " +
                GameSession.documents);
        }
        else
        {
            document.SetActive(false);
        }
    }

    // COMPROBAR SI UN DOCUMENTO YA FUE RECOGIDO
    public bool HasDocument(string documentID)
    {
        return GameSession.collectedDocumentIDs.Contains(documentID);
    }

    // GAME OVER
    private void GameOver()
    {
        gameOver = true;

        // SONIDO DE MUERTE
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();
            AudioManager.Instance.StopFire();
            AudioManager.Instance.PlayDeath();
        }

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Debug.Log("GAME OVER");
    }

    // COMPROBAR SI LA PARTIDA HA TERMINADO
    public bool IsGameOver()
    {
        return gameOver;
    }

    // REINICIAR EL NIVEL ACTUAL
    public void RestartLevel()
    {
        GameSession.StartNewGame();

        Time.timeScale = 1f;

        SceneManager.LoadScene("NIVEL 1");
    }
}