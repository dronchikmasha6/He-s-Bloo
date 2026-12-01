using UnityEngine;

public class FallingBox : MonoBehaviour
{
    public float fallSpeed = 6f;
    [Range(0f, 1f)] public float stopAtScreenHeight = 0.5f;
    private float targetY;
    private bool isFalling = true;

    private void Start()
    {
        Vector3 targetWorldPos = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, stopAtScreenHeight, 10f));
        targetY = targetWorldPos.y;
    }

    private void Update()
    {
        if (!isFalling) return;

        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        if (transform.position.y <= targetY)
        {
            transform.position = new Vector3(transform.position.x, targetY, transform.position.z);
            isFalling = false;
        }
    }
}
