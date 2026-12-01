using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource sfxSource;
    public AudioSource musicSource;

    [Header("Audio Clips")]
    public AudioClip chewSound;
    public AudioClip scoreSound;
    public AudioClip errorSound;
    public AudioClip popSound;
    public AudioClip pickupSound;
    public AudioClip countdownSound;
    public AudioClip gameOverSound;
    public AudioClip boxShakeSound;
    public AudioClip badFoodSound;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}