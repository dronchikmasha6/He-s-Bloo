using UnityEngine;

public class FallingItem : MonoBehaviour
{
    public float fallSpeed = 8f;
    public float destroyY = -10f;

    private float randomRotation;

    private void Start()
    {
        randomRotation = Random.Range(-100f, 100f);
    }

    private void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        transform.Rotate(0, 0, randomRotation * Time.deltaTime);

        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }
}
