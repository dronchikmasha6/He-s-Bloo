using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class HandFollower : MonoBehaviour
{
    [Header("Настройки движения")]
    public float pullSpeed = 15f;
    public float grabPullSpeed = 30f;

    [Header("Визуал руки")]
    public SpriteRenderer handSpriteRenderer;
    public Sprite openHandSprite;
    public Sprite closedHandSprite;

    private Rigidbody2D rb;
    private bool isGrabbing = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (handSpriteRenderer != null)
        {
            handSpriteRenderer.sprite = openHandSprite;
            handSpriteRenderer.sortingOrder = 500;
        }
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.currentState != GameState.Playing) return;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        float currentSpeed = isGrabbing ? grabPullSpeed : pullSpeed;

        Vector2 newPos = Vector2.Lerp(rb.position, mousePos, Time.fixedDeltaTime * currentSpeed);
        rb.MovePosition(newPos);
    }

    public void SetGrabbingState(bool grabbing)
    {
        isGrabbing = grabbing;
        if (handSpriteRenderer != null)
        {
            handSpriteRenderer.sprite = grabbing ? closedHandSprite : openHandSprite;
        }
    }
}
