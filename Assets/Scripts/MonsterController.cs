using System.Collections;
using UnityEngine;

public class MonsterController : MonoBehaviour
{
    public static MonsterController Instance { get; private set; }

    [Header("Визуал")]
    public SpriteRenderer bodySpriteRenderer;
    public Sprite normalMonsterSprite;
    public Sprite openMouthSprite;

    [Header("Эффекты")]
    public ParticleSystem successParticles;
    public ParticleSystem transformParticles;
    public ParticleSystem failParticles;

    private bool isAnimating = false;
    private Vector3 originalScale;

    private Sprite currentSprite;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        originalScale = transform.localScale;
    }

    private void Start()
    {
        currentSprite = normalMonsterSprite;
        bodySpriteRenderer.sprite = currentSprite;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<DraggableItem>(out _))
        {
            bodySpriteRenderer.sprite = openMouthSprite;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent<DraggableItem>(out _))
        {
            bodySpriteRenderer.sprite = currentSprite;
        }
    }

    public void ProcessEating(bool isSuccess)
    {
        if (!isSuccess)
        {
            StopAllCoroutines();
            bodySpriteRenderer.sprite = currentSprite;
            StartCoroutine(FailSequence());
        }
    }

    public void ProcessChewing()
    {
        StopAllCoroutines();
        StartCoroutine(ChewSequence());
    }

    public void TransformInto(Sprite newSprite)
    {
        if (newSprite == null)
        {
            ProcessChewing();
            return;
        }

        StopAllCoroutines();
        StartCoroutine(TransformSequence(newSprite));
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

    private IEnumerator TransformSequence(Sprite newSprite)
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

        currentSprite = newSprite;
        bodySpriteRenderer.sprite = newSprite;
        transform.localScale = originalScale * 1.5f;

        if (transformParticles != null) transformParticles.Play();
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.scoreSound);

        yield return new WaitForSeconds(0.15f);

        transform.localScale = originalScale;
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