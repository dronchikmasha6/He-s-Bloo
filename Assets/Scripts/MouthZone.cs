using UnityEngine;

public class MouthZone : MonoBehaviour
{
    public static MouthZone Instance { get; private set; }
    public bool IsItemInside { get; private set; } = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<DraggableItem>(out _)) IsItemInside = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent<DraggableItem>(out _)) IsItemInside = false;
    }

    public void TryFeed(GameObject itemObj, DraggableItem item)
    {
        IsItemInside = false;
        if (MonsterController.Instance == null) return;

        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.chewSound);

        int mistakesBefore = RecipeManager.Instance.currentMistakes;
        RecipeManager.Instance.ProcessItem(item);

        bool isError = RecipeManager.Instance.currentMistakes > mistakesBefore;

        if (isError)
        {
            MonsterController.Instance.ProcessEating(false);
        }
        else
        {
            Sprite transformSprite = RecipeManager.Instance.GetLastTransformSprite();

            if (transformSprite != null)
            {
                MonsterController.Instance.TransformInto(transformSprite);
            }
            else
            {
                MonsterController.Instance.ProcessChewing();
            }
        }

        if (ItemSpawner.Instance != null) ItemSpawner.Instance.OnItemEaten(item);
        Destroy(itemObj);
    }
}