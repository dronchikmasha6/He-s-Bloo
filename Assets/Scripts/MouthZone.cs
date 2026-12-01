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
        bool isFullRecipe = false;

        if (item.itemData != null)
        {
            isFullRecipe = RecipeManager.Instance.ProcessItem(item);
        }

        if (isFullRecipe)
        {
            MonsterController.Instance.ProcessEating(true, RecipeManager.Instance.GetLastDishSprite());
        }
        else
        {
            if (RecipeManager.Instance.currentMistakes > mistakesBefore)
            {
                MonsterController.Instance.ProcessEating(false);
            }
            else if (item.itemData != null && !item.itemData.isTrash)
            {
                MonsterController.Instance.ProcessChewing();
            }
        }

        if (ItemSpawner.Instance != null) ItemSpawner.Instance.OnItemEaten(item);
        Destroy(itemObj);
    }
}