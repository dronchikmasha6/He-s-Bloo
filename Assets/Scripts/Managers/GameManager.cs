using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public enum GameState { Countdown, Playing, GameOver }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Настройки времени")]
    public float gameTime = 90f;
    private float currentTime;
    public GameState currentState;

    [HideInInspector] public int score = 0;
    [HideInInspector] public int totalMistakes = 0;

    private bool isTicking = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        StartCoroutine(StartGameSequence());
    }

    private void Update()
    {
        if (currentState == GameState.Playing)
        {
            currentTime -= Time.deltaTime;
            UIManager.Instance.UpdateTimer(currentTime, gameTime);

            // ЛОГИКА ТИКАНЬЯ
            if (currentTime <= 10f && currentTime > 0f)
            {
                if (!isTicking)
                {
                    if (AudioManager.Instance != null) AudioManager.Instance.StartTickSound();
                    isTicking = true;
                }
            }
            else
            {
                if (isTicking)
                {
                    if (AudioManager.Instance != null) AudioManager.Instance.StopTickSound();
                    isTicking = false;
                }
            }

            if (currentTime <= 0)
            {
                currentTime = 0;
                EndGame("Time's up!");
            }
        }
    }

    private IEnumerator StartGameSequence()
    {
        currentState = GameState.Countdown;

        UIManager.Instance.ShowCountdown("3");
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.countdownSound);
        yield return new WaitForSeconds(1f);

        UIManager.Instance.ShowCountdown("2");
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.countdownSound);
        yield return new WaitForSeconds(1f);

        UIManager.Instance.ShowCountdown("1");
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.countdownSound);
        yield return new WaitForSeconds(1f);

        UIManager.Instance.ShowCountdown("GO!");
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.scoreSound);
        yield return new WaitForSeconds(0.5f);
        UIManager.Instance.ShowCountdown("");

        currentTime = gameTime;
        currentState = GameState.Playing;
        RecipeManager.Instance.GenerateNewRecipe();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UIManager.Instance.UpdateScoreUI(score);
    }

    public void AddTime(float time)
    {
        currentTime += time;
        if (currentTime > gameTime) currentTime = gameTime;

        if (UIManager.Instance != null) UIManager.Instance.AnimateTimer();

        if (currentTime > 10f && isTicking)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.StopTickSound();
            isTicking = false;
        }
    }

    public void EndGame(string reason)
    {
        if (currentState == GameState.GameOver) return;

        currentState = GameState.GameOver;

        if (AudioManager.Instance != null) AudioManager.Instance.StopTickSound();
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.gameOverSound);

        Debug.Log("Игра окончена: " + reason);
        UIManager.Instance.ShowGameOver(score, totalMistakes);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}