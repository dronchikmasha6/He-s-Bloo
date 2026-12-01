using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource sfxSource;
    public AudioSource tickSource;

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

    [Header("Новые звуки (Бонусы и Время)")]
    public AudioClip jokerSound;
    public AudioClip timeBonusSound;
    public AudioClip timerTickSound;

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

    public void StartTickSound()
    {
        if (tickSource != null && timerTickSound != null && !tickSource.isPlaying)
        {
            tickSource.clip = timerTickSound;
            tickSource.loop = true;
            tickSource.Play();
        }
    }

    public void StopTickSound()
    {
        if (tickSource != null && tickSource.isPlaying)
        {
            tickSource.Stop();
        }
    }
}