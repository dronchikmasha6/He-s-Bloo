using System.Collections;
using UnityEngine;

public class MonsterController : MonoBehaviour
{
    public static MonsterController Instance { get; private set; }

    [Header("Визуал (Всего 2 спрайта)")]
    public SpriteRenderer bodySpriteRenderer;
    public Sprite normalMonsterSprite;
    public Sprite openMouthSprite;

    [Header("Эффекты")]
    public ParticleSystem successParticles;
    public ParticleSystem transformParticles;
    public ParticleSystem failParticles;

    [Header("Точки для анимации")]
    public Vector3 startPosition;
    public Vector3 exitPosition;
    public Vector3 enterPosition;

    private bool isAnimating = false;
    private Vector3 originalScale;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        startPosition = transform.position;
        originalScale = transform.localScale;
    }

    private void Start()
    {
        bodySpriteRenderer.sprite = normalMonsterSprite;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isAnimating) return;
        if (other.TryGetComponent<DraggableItem>(out _))
        {
            bodySpriteRenderer.sprite = openMouthSprite;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (isAnimating) return;
        if (other.TryGetComponent<DraggableItem>(out _))
        {
            bodySpriteRenderer.sprite = normalMonsterSprite;
        }
    }

    public void ProcessEating(bool isSuccess, Sprite dishSprite = null)
    {
        if (isAnimating) return;
        bodySpriteRenderer.sprite = normalMonsterSprite;

        if (isSuccess && dishSprite != null)
        {
            StartCoroutine(TransformSequence(dishSprite));
        }
        else
        {
            StartCoroutine(FailSequence());
        }
    }

    public void ProcessChewing()
    {
        if (isAnimating) return;
        StartCoroutine(ChewSequence());
    }

    private IEnumerator ChewSequence()
    {
        isAnimating = true;
        for (int i = 0; i < 2; i++)
        {
            transform.localScale = new Vector3(originalScale.x * 1.1f, originalScale.y * 0.9f, 1f);
            yield return new WaitForSeconds(0.08f);
            transform.localScale = new Vector3(originalScale.x * 0.95f, originalScale.y * 1.05f, 1f);
            yield return new WaitForSeconds(0.08f);
        }
        transform.localScale = originalScale;
        isAnimating = false;
    }

    private IEnumerator TransformSequence(Sprite dishSprite)
    {
        isAnimating = true;
        if (successParticles != null) successParticles.Play();

        for (int i = 0; i < 2; i++)
        {
            transform.localScale = new Vector3(originalScale.x * 1.15f, originalScale.y * 0.85f, 1f);
            yield return new WaitForSeconds(0.06f);
            transform.localScale = new Vector3(originalScale.x * 0.95f, originalScale.y * 1.05f, 1f);
            yield return new WaitForSeconds(0.06f);
        }
        transform.localScale = originalScale;

        transform.localScale = originalScale * 0.8f;
        yield return new WaitForSeconds(0.1f);

        bodySpriteRenderer.sprite = dishSprite;
        transform.localScale = originalScale * 1.5f;

        if (transformParticles != null) transformParticles.Play();
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.scoreSound);

        yield return new WaitForSeconds(0.15f);

        transform.localScale = originalScale;
        yield return new WaitForSeconds(0.3f);

        float t = 0;
        Vector3 currentPos = transform.position;
        while (t < 1)
        {
            t += Time.deltaTime * 3f;
            transform.position = Vector3.Lerp(currentPos, exitPosition, t);
            yield return null;
        }

        transform.position = enterPosition;
        bodySpriteRenderer.sprite = normalMonsterSprite;
        transform.localScale = originalScale;

        t = 0;
        currentPos = transform.position;
        while (t < 1)
        {
            t += Time.deltaTime * 3f;
            transform.position = Vector3.Lerp(currentPos, startPosition, t);
            yield return null;
        }

        isAnimating = false;
    }

    private IEnumerator FailSequence()
    {
        isAnimating = true;
        if (failParticles != null) failParticles.Play();

        for (int i = 0; i < 2; i++)
        {
            transform.localScale = new Vector3(originalScale.x * 1.2f, originalScale.y * 0.75f, 1f);
            yield return new WaitForSeconds(0.07f);
            transform.localScale = new Vector3(originalScale.x * 0.9f, originalScale.y * 1.1f, 1f);
            yield return new WaitForSeconds(0.07f);
        }

        transform.localScale = originalScale;
        yield return new WaitForSeconds(0.2f);
        isAnimating = false;
    }
}