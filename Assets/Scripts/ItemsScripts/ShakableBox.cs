using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ShakeableBox : MonoBehaviour
{
    [Header("Настройки тряски")]
    public float shakeThreshold = 8f;
    public int maxItems = 1;

    [Header("Визуал (Спрайты коробки)")]
    public Sprite closedBoxSprite;
    public Sprite openBoxSprite;

    private bool isDragging = false;
    private bool isOpened = false;
    private Vector3 lastMousePos;
    private Vector3 startPosition;
    private int spawnedCount = 0;
    private SpriteRenderer spriteRenderer;

    [Header("Что выпадает из коробки (Бонусы)")]
    public List<ItemData> bonusItems;

    private void Start()
    {
        startPosition = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (closedBoxSprite != null) spriteRenderer.sprite = closedBoxSprite;

        StartCoroutine(IdleShakeRoutine());
    }

    private IEnumerator IdleShakeRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);

            if (!isDragging && !isOpened)
            {
                StartCoroutine(DoShakeAnimation());
            }
        }
    }

    private IEnumerator DoShakeAnimation()
    {
        Quaternion originalRotation = transform.localRotation;

        for (int i = 0; i < 3; i++)
        {
            transform.localRotation = originalRotation * Quaternion.Euler(0, 0, 10f);
            yield return new WaitForSeconds(0.05f);
            transform.localRotation = originalRotation * Quaternion.Euler(0, 0, -10f);
            yield return new WaitForSeconds(0.05f);
        }
        transform.localRotation = originalRotation;
    }

    private void Update()
    {
        if (GameManager.Instance.currentState != GameState.Playing || isOpened) return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Collider2D[] hits = Physics2D.OverlapPointAll(mousePos);

            foreach (var hit in hits)
            {
                if (hit.gameObject == gameObject)
                {
                    isDragging = true;
                    lastMousePos = Input.mousePosition;
                    break;
                }
            }
        }

        if (isDragging && Input.GetMouseButton(0))
        {
            Vector3 curScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f);
            Vector3 targetPos = Camera.main.ScreenToWorldPoint(curScreenPoint);
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * 20f);

            float mouseDelta = (Input.mousePosition - lastMousePos).magnitude;
            lastMousePos = Input.mousePosition;

            if (mouseDelta > shakeThreshold && spawnedCount < maxItems)
            {
                OpenBox();
            }
        }

        if (isDragging && Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            if (!isOpened) transform.position = startPosition;
        }
    }

    private void OpenBox()
    {
        spawnedCount++;
        isOpened = true;
        isDragging = false;

        if (openBoxSprite != null && spriteRenderer != null)
            spriteRenderer.sprite = openBoxSprite;

        if (ItemSpawner.Instance == null)
        {
            Debug.LogError("ItemSpawner не найден на сцене!");
        }
        else if (bonusItems == null || bonusItems.Count == 0)
        {
            Debug.LogError("В коробке пустой список Bonus Items! Добавь туда Джокера, Часы и Ботинок.");
        }
        else
        {
            List<ItemData> validBonuses = bonusItems.FindAll(x => x != null);

            if (validBonuses.Count > 0)
            {
                ItemData randomBonus = validBonuses[Random.Range(0, validBonuses.Count)];
                Debug.Log("КОРОБКА: Выпал предмет - " + randomBonus.itemName);

                Vector3 spawnPos = transform.position + Vector3.down * 2f;
                GameObject newObj = Instantiate(ItemSpawner.Instance.universalItemPrefab, spawnPos, Quaternion.identity);

                DraggableItem draggable = newObj.GetComponent<DraggableItem>();
                if (draggable != null)
                {
                    draggable.SetupItem(randomBonus);
                    draggable.SetDepth(150);
                }

                Rigidbody2D rb = newObj.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.bodyType = RigidbodyType2D.Kinematic;
                    rb.gravityScale = 0f;
                }

                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.boxShakeSound);
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.popSound);
                }
            }
            else
            {
                Debug.LogError("ОШИБКА: В списке Bonus Items только пустые ячейки (None)!");
            }


            StartCoroutine(DestroyBox());
        }
    }

    private IEnumerator DestroyBox()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}