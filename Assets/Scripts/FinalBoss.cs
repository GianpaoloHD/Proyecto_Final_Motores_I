using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class FinalBoss : MonoBehaviour
{
    [Header("Configuracion")]
    [SerializeField] private int requiredDocuments = 5;
    [SerializeField] private string firstLevelName = "NIVEL 1";

    [Header("Dialogo")]
    [SerializeField] private GameObject dialogueBox;
    [SerializeField] private TMP_Text bossName;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private TMP_Text buttonText;

    [Header("Efecto de escritura")]
    [SerializeField] private float typingSpeed = 0.04f;

    private bool encounterStarted = false;
    private bool playerHasAllDocuments = false;
    private bool victoryAchieved = false;
    private bool isTyping = false;

    private Coroutine typingCoroutine;

    private void Start()
    {
        if (dialogueBox != null)
            dialogueBox.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (encounterStarted || !other.CompareTag("Player"))
            return;

        encounterStarted = true;

        playerHasAllDocuments =
            GameSession.documents >= requiredDocuments;

        Time.timeScale = 0f;

        dialogueBox.SetActive(true);
        bossName.text = "JEFE FINAL";

        if (playerHasAllDocuments)
        {
            ShowDialogue(
                "Veo que has conseguido reunir todos los documentos... " +
                "Has llegado más lejos de lo que imaginaba. " +
                "¡Has demostrado ser digno de terminar esta historia!"
            );
        }
        else
        {
            ShowDialogue(
                "¿Eso es todo lo que has conseguido? " +
                "Te faltan documentos y aun así te atreves a enfrentarme. " +
                "¡No saldrás vivo de aquí!"
            );
        }

        buttonText.text = "CONTINUAR";
    }

    private void ShowDialogue(string message)
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        dialogueText.text = message;
        dialogueText.maxVisibleCharacters = 0;

        typingCoroutine = StartCoroutine(TypeDialogue());
    }

    private IEnumerator TypeDialogue()
    {
        isTyping = true;

        dialogueText.ForceMeshUpdate();

        int totalCharacters =
            dialogueText.textInfo.characterCount;

        for (int i = 0; i < totalCharacters; i++)
        {
            dialogueText.maxVisibleCharacters = i + 1;

            yield return new WaitForSecondsRealtime(typingSpeed);
        }

        dialogueText.maxVisibleCharacters = totalCharacters;

        isTyping = false;
        typingCoroutine = null;
    }

    public void ContinueDialogue()
    {
        if (!encounterStarted)
            return;

        // Si todavía se está escribiendo,
        // mostrar todo el texto inmediatamente.
        if (isTyping)
        {
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);

            dialogueText.maxVisibleCharacters =
                dialogueText.textInfo.characterCount;

            isTyping = false;
            typingCoroutine = null;

            return;
        }

        // Si no tiene todos los documentos, pierde.
        if (!playerHasAllDocuments)
        {
            LoseGame();
            return;
        }

        // Mostrar el mensaje final de victoria.
        if (!victoryAchieved)
        {
            victoryAchieved = true;

            // SONIDO DE VICTORIA
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopMusic();
                AudioManager.Instance.StopFire();
                AudioManager.Instance.PlayVictory();
            }

            ShowDialogue(
                "¡Lo has conseguido! Has reunido todos los documentos " +
                "y has completado tu misión. ¡Felicidades!"
            );

            buttonText.text = "FINALIZAR";

            return;
        }
       
        // Cerrar el diálogo al terminar.
        Time.timeScale = 1f;
        SceneManager.LoadScene("Credits");
    }

    private void LoseGame()
    {
        // SONIDO DE MUERTE
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayDeath();


        GameSession.StartNewGame();

        Time.timeScale = 1f;

        SceneManager.LoadScene(firstLevelName);
    }
}