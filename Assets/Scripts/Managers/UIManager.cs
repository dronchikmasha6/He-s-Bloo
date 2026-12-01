using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("UI Элементы")]
    public TextMeshProUGUI countdownText;
    public TextMeshProUGUI timerText;
    public Image timerFillImage;
    public TextMeshProUGUI recipeText;
    public TextMeshProUGUI scoreText;

    [Header("Ошибки (Крестики)")]
    public Image[] mistakeCrosses;

    [Header("Экран проигрыша")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI statsText;
    public Transform restartButton;

    [Header("Префаб всплывающего текста")]
    public GameObject floatingTextPrefab;
    public GameObject tooltipPanel;
    public TextMeshProUGUI tooltipText;

    private Coroutine scoreAnimCoroutine;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (tooltipPanel != null) tooltipPanel.SetActive(false);
    }

    private void Start()
    {
        if (scoreText != null) scoreText.text = "Score: 0";
        if (recipeText != null) recipeText.text = "Waiting for recipe...";
    }

    private void Update()
    {
        if (tooltipPanel != null && tooltipPanel.activeSelf)
        {
            tooltipPanel.transform.position = Input.mousePosition + new Vector3(50, -50, 0);
        }
    }

    public void ShowTooltip(string itemName)
    {
        if (tooltipPanel == null || tooltipText == null) return;

        tooltipPanel.SetActive(true);
        tooltipText.text = itemName;
        tooltipPanel.transform.SetAsLastSibling();
    }

    public void HideTooltip()
    {
        if (tooltipPanel != null) tooltipPanel.SetActive(false);
    }

    public void ShowFloatingText(string text, Color color, Vector3 screenPosition)
    {
        if (floatingTextPrefab == null) return;

        GameObject popup = Instantiate(floatingTextPrefab, transform);
        screenPosition.z = 0;

        if (screenPosition == Vector3.zero)
            screenPosition = new Vector3(Screen.width / 2, Screen.height / 2, 0);

        popup.transform.position = screenPosition + new Vector3(Random.Range(-30f, 30f), 0, 0);
        popup.transform.SetAsLastSibling();

        TextMeshProUGUI tmp = popup.GetComponent<TextMeshProUGUI>();
        if (tmp != null)
        {
            tmp.text = text;
            tmp.color = color;
            tmp.gameObject.SetActive(true);
        }
    }

    public void UpdateScoreUI(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
            if (scoreAnimCoroutine != null) StopCoroutine(scoreAnimCoroutine);
            scoreAnimCoroutine = StartCoroutine(AnimateScore());
        }
    }

    private IEnumerator AnimateScore()
    {
        if (scoreText == null) yield break;

        Vector3 originalScale = Vector3.one;
        scoreText.transform.localScale = originalScale * 1.5f;
        scoreText.color = Color.yellow;

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * 6f;
            scoreText.transform.localScale = Vector3.Lerp(originalScale * 1.5f, originalScale, t);
            scoreText.color = Color.Lerp(Color.yellow, Color.white, t);
            yield return null;
        }
        scoreText.transform.localScale = originalScale;
        scoreText.color = Color.white;
    }

    public void ShowCountdown(string text)
    {
        if (countdownText != null) countdownText.text = text;
    }

    public void UpdateTimer(float currentTime, float maxTime)
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);

        if (timerText != null)
            timerText.text = string.Format("{0:0}:{1:00}", minutes, seconds);

        if (timerFillImage != null)
        {
            timerFillImage.fillAmount = currentTime / maxTime;

            if (currentTime <= 10f && currentTime > 0f)
            {
                timerFillImage.color = Color.red;
                if (timerText != null)
                {
                    timerText.color = Color.red;
                    float pulse = 1f + Mathf.Sin(Time.time * 15f) * 0.2f;
                    timerText.transform.localScale = new Vector3(pulse, pulse, 1f);
                }
            }
            else
            {
                timerFillImage.color = Color.white;
                if (timerText != null)
                {
                    timerText.color = Color.white;
                    timerText.transform.localScale = Vector3.one;
                }
            }
        }
    }

    public void UpdateRecipeUI(string recipeString, int currentMistakes)
    {
        if (recipeText != null) recipeText.text = recipeString;

        if (mistakeCrosses != null)
        {
            for (int i = 0; i < mistakeCrosses.Length; i++)
            {
                if (mistakeCrosses[i] != null)
                    mistakeCrosses[i].gameObject.SetActive(i < currentMistakes);
            }
        }
    }

    public void ShowGameOver(int finalScore, int mistakes)
    {
        if (timerText != null) timerText.transform.localScale = Vector3.one;

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (statsText != null) statsText.text = $"Final Score: {finalScore}\nTotal Mistakes: {mistakes}";

        StartCoroutine(AnimateGameOver());
    }

    private IEnumerator AnimateGameOver()
    {
        Vector3 textOriginalScale = Vector3.one;
        Vector3 buttonOriginalScale = Vector3.one;

        if (statsText != null) statsText.transform.localScale = Vector3.zero;
        if (restartButton != null) restartButton.localScale = Vector3.zero;

        yield return new WaitForSeconds(0.2f);

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * 6f;
            if (statsText != null)
            {
                float scale = Mathf.Sin(t * Mathf.PI * 0.5f);
                statsText.transform.localScale = Vector3.Lerp(Vector3.zero, textOriginalScale, scale);
            }
            yield return null;
        }

        yield return new WaitForSeconds(0.15f);

        t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * 6f;
            if (restartButton != null)
            {
                float scale = Mathf.Sin(t * Mathf.PI * 0.5f);
                restartButton.localScale = Vector3.Lerp(Vector3.zero, buttonOriginalScale, scale);
            }
            yield return null;
        }
    }

    private Coroutine timerAnimCoroutine;

    public void AnimateTimer()
    {
        if (timerText == null) return;
        if (timerAnimCoroutine != null) StopCoroutine(timerAnimCoroutine);
        timerAnimCoroutine = StartCoroutine(PulseTimer());
    }

    private IEnumerator PulseTimer()
    {
        Vector3 originalScale = Vector3.one;
        timerText.transform.localScale = originalScale * 1.5f; // Раздуваем

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * 8f;
            timerText.transform.localScale = Vector3.Lerp(originalScale * 1.5f, originalScale, t);
            yield return null;
        }
        timerText.transform.localScale = originalScale;
    }
}