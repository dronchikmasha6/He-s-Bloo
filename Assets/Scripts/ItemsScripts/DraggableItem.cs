using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DraggableItem : MonoBehaviour
{
    public ItemData itemData;

    [Header("Œ·‚Ó‰Í‡ (Outline)")]
    public GameObject outlineVisual;

    private SpriteRenderer spriteRenderer;
    private SpriteRenderer outlineRenderer;

    [HideInInspector] public int originalSortingOrder;

    private Vector3 startPosition;
    private Vector3 mouseOffset;
    private bool isDragging = false;

    public Transform characterBody;
    public float bodyTiltAmount = 5f;

    private Vector3 originalScale;
    private Vector3 targetScale;
    private Color originalColor;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (outlineVisual != null)
            outlineRenderer = outlineVisual.GetComponent<SpriteRenderer>();

        originalColor = Color.white;
        if (spriteRenderer != null) spriteRenderer.color = originalColor;
    }

    public void SetupItem(ItemData newData)
    {
        // «¿Ÿ»“¿: ≈ÒÎË ‰‡ÌÌ˚Â ÔÛÒÚ˚Â, ÌË˜Â„Ó ÌÂ ‰ÂÎ‡ÂÏ Ë ÔË¯ÂÏ Ó¯Ë·ÍÛ
        if (newData == null)
        {
            Debug.LogError("œŒœ€“ ¿ Õ¿—“–Œ»“‹ œ–≈ƒÃ≈“ — œ”—“€Ã» ƒ¿ÕÕ€Ã» (ItemData = null)!");
            return;
        }

        itemData = newData;
        if (spriteRenderer != null) spriteRenderer.sprite = newData.icon;

        if (outlineVisual != null && outlineRenderer != null)
        {
            outlineRenderer.sprite = newData.icon;
            outlineVisual.transform.localScale = new Vector3(1.15f, 1.15f, 1f);
            outlineVisual.SetActive(false);
        }
        gameObject.name = newData.itemName;
    }

    public void SetOutline(bool isActive)
    {
        if (outlineVisual != null) outlineVisual.SetActive(isActive);
    }

    public void SetDepth(int order)
    {
        originalSortingOrder = Mathf.Max(10, order);

        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = originalSortingOrder;
            float brightness = Mathf.Lerp(0.7f, 1f, originalSortingOrder / 20f);
            originalColor = new Color(brightness, brightness, brightness, 1f);

            if (GetComponent<SpoiledItem>() == null)
                spriteRenderer.color = originalColor;
        }
        if (outlineRenderer != null) outlineRenderer.sortingOrder = originalSortingOrder - 1;
    }

    private void Start()
    {
        startPosition = transform.position;
        originalScale = transform.localScale;
        targetScale = originalScale;
        transform.localScale = Vector3.zero;
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * 15f);

        if (isDragging)
        {
            Vector3 curScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f);
            Vector3 curPosition = Camera.main.ScreenToWorldPoint(curScreenPoint) + mouseOffset;
            transform.position = curPosition;

            if (characterBody != null)
            {
                float tilt = Mathf.Clamp(transform.position.x - startPosition.x, -1f, 1f) * bodyTiltAmount;
                characterBody.rotation = Quaternion.Euler(0, 0, -tilt);
            }
        }
    }

    public void StartDrag()
    {
        if (GameManager.Instance.currentState != GameState.Playing) return;

        isDragging = true;
        mouseOffset = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        targetScale = originalScale * 1.2f;

        if (spriteRenderer != null) spriteRenderer.sortingOrder = 100;
        if (outlineRenderer != null) outlineRenderer.sortingOrder = 99;

        if (spriteRenderer != null && GetComponent<SpoiledItem>() == null)
            spriteRenderer.color = Color.white;

        HandFollower hand = FindAnyObjectByType<HandFollower>();
        if (hand != null) hand.SetGrabbingState(true);

        if (AudioManager.Instance != null && AudioManager.Instance.pickupSound != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.pickupSound);
    }

    public void StopDrag()
    {
        if (!isDragging) return;
        isDragging = false;

        if (characterBody != null) characterBody.rotation = Quaternion.identity;
        targetScale = originalScale;

        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = originalSortingOrder;
            if (GetComponent<SpoiledItem>() == null)
                spriteRenderer.color = originalColor;
        }
        if (outlineRenderer != null) outlineRenderer.sortingOrder = originalSortingOrder - 1;

        HandFollower hand = FindAnyObjectByType<HandFollower>();
        if (hand != null) hand.SetGrabbingState(false);

        MouthZone mouthZone = FindAnyObjectByType<MouthZone>();
        bool fed = false;

        if (mouthZone != null)
        {
            float distance = Vector2.Distance(transform.position, mouthZone.transform.position);
            if (distance < 1.5f)
            {
                mouthZone.TryFeed(gameObject, this);
                fed = true;
            }
        }

        if (!fed) startPosition = transform.position;
    }
}