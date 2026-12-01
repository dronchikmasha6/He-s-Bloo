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

        if (ItemSpawner.Instance != null && bonusItems.Count > 0)
        {
            ItemData randomBonus = bonusItems[Random.Range(0, bonusItems.Count)];

            Vector3 spawnPos = transform.position + Vector3.down * 1.5f;
            GameObject newObj = Instantiate(ItemSpawner.Instance.universalItemPrefab, spawnPos, Quaternion.identity);

            DraggableItem draggable = newObj.GetComponent<DraggableItem>();
            if (draggable != null)
            {
                draggable.SetupItem(randomBonus);
                draggable.SetDepth(Random.Range(10, 20));
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.boxShakeSound);
                AudioManager.Instance.PlaySFX(AudioManager.Instance.popSound);
            }
        }

        StartCoroutine(DestroyBox());
    }

    private IEnumerator DestroyBox()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}