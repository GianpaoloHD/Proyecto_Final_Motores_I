using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditsController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private RectTransform creditsText;
    [SerializeField] private RectTransform viewport;

    [Header("Velocidad")]
    [SerializeField] private float scrollSpeed = 50f;

    private void Start()
    {
        Time.timeScale = 1f;

        // Comenzar debajo de la pantalla.
        creditsText.anchoredPosition = new Vector2(
            creditsText.anchoredPosition.x,
            -viewport.rect.height
        );
    }

    private void Update()
    {
        creditsText.anchoredPosition +=
            Vector2.up * scrollSpeed * Time.unscaledDeltaTime;

        // Cuando todo el texto haya salido de pantalla.
        if (creditsText.anchoredPosition.y >
            creditsText.rect.height)
        {
            FinishCredits();
        }
    }

    private void FinishCredits()
    {
        GameSession.StartNewGame();

        Time.timeScale = 1f;

        SceneManager.LoadScene("NIVEL 1");
    }
}
