using UnityEngine;

public class RotateUI : MonoBehaviour
{
    [Tooltip("—корость вращени€. ћинус Ч по часовой, плюс Ч против часовой.")]
    public float rotationSpeed = -30f;

    private void Update()
    {
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }
}
