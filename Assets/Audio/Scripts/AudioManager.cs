

using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource fireSource;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip victory;
    [SerializeField] private AudioClip pickupHeart;
    [SerializeField] private AudioClip pickupDocument;
    [SerializeField] private AudioClip death;
    [SerializeField] private AudioClip hit;
    [SerializeField] private AudioClip jump;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        ConfigureSceneAudio(SceneManager.GetActiveScene());
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    // CONFIGURAR AUDIO ENTRE ESCENAS

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ConfigureSceneAudio(scene);
    }

    private void ConfigureSceneAudio(Scene scene)
    {
        if (scene.name == "Credits")
        {
            StopMusic();
            StopFire();
            return;
        }

        PlayMusic();
        PlayFire();
    }

    // MUSICA DE FONDO

    public void PlayMusic()
    {
        if (bgmSource != null &&
            bgmSource.clip != null &&
            !bgmSource.isPlaying)
        {
            bgmSource.Play();
        }
    }

    public void StopMusic()
    {
        if (bgmSource != null)
        {
            bgmSource.Stop();
        }
    }

    // SONIDO AMBIENTAL

    public void PlayFire()
    {
        if (fireSource != null &&
            fireSource.clip != null &&
            !fireSource.isPlaying)
        {
            fireSource.Play();
        }
    }

    public void StopFire()
    {
        if (fireSource != null)
        {
            fireSource.Stop();
        }
    }

    // EFECTOS DE SONIDO

    private void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    [ContextMenu("Test/Jump")]
    public void PlayJump()
    {
        PlaySFX(jump);
    }

    [ContextMenu("Test/Hit")]
    public void PlayHit()
    {
        PlaySFX(hit);
    }

    [ContextMenu("Test/Death")]
    public void PlayDeath()
    {
        PlaySFX(death);
    }

    [ContextMenu("Test/Pickup Heart")]
    public void PlayHeartPickup()
    {
        PlaySFX(pickupHeart);
    }

    [ContextMenu("Test/Pickup Document")]
    public void PlayDocumentPickup()
    {
        PlaySFX(pickupDocument);
    }

    [ContextMenu("Test/Victory")]
    public void PlayVictory()
    {
        PlaySFX(victory);
    }
}
