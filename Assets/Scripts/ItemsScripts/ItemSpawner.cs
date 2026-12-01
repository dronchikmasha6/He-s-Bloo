using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class ItemSpawner : MonoBehaviour
{
    public static ItemSpawner Instance { get; private set; }

    public List<ItemData> allItems;
    public GameObject universalItemPrefab;

    [Header("Настройки спавна")]
    public int itemsOnScreen = 12;

    [Header("Границы экрана (в процентах от 0 до 1)")]
    [Range(0, 1)] public float minX = 0.1f;
    [Range(0, 1)] public float maxX = 0.9f;
    [Range(0, 1)] public float minY = 0.25f;
    [Range(0, 1)] public float maxY = 0.85f;

    private List<DraggableItem> activeItems = new List<DraggableItem>();
    private List<Vector3> availableGridPoints = new List<Vector3>();

    private void Awake()
    {
        if (Instance == null) Instance = this; else Destroy(gameObject);
    }

    private void Start()
    {
        if (allItems == null || allItems.Count == 0) return;

        GenerateGrid();
        InitialSpawn();
    }

    private void GenerateGrid()
    {
        availableGridPoints.Clear();
        int columns = Mathf.CeilToInt(Mathf.Sqrt(itemsOnScreen));
        int rows = Mathf.CeilToInt((float)itemsOnScreen / columns);

        float stepX = (maxX - minX) / columns;
        float stepY = (maxY - minY) / rows;

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                float randX = minX + (stepX * x) + (stepX / 2);
                float randY = minY + (stepY * y) + (stepY / 2);

                Vector3 worldPos = Camera.main.ViewportToWorldPoint(new Vector3(randX, randY, 10f));
                worldPos.z = 0;
                availableGridPoints.Add(worldPos);
            }
        }
        availableGridPoints = availableGridPoints.OrderBy(x => Random.value).ToList();
    }

    private void InitialSpawn()
    {
        for (int i = 0; i < itemsOnScreen; i++)
        {
            SpawnItemRandomly();
        }
    }

    public void SpawnItemRandomly()
    {
        if (allItems == null || allItems.Count == 0) return;
        if (availableGridPoints.Count == 0) GenerateGrid();

        List<ItemData> validItems = allItems.FindAll(x => x != null);
        if (validItems.Count == 0)
        {
            Debug.LogError("В ItemSpawner нет валидных предметов в списке All Items!");
            return;
        }

        ItemData itemToSpawn = validItems[Random.Range(0, validItems.Count)];

        Vector3 spawnPos = availableGridPoints[0];
        availableGridPoints.RemoveAt(0);

        GameObject newObj = Instantiate(universalItemPrefab, spawnPos, Quaternion.identity);
        DraggableItem draggable = newObj.GetComponent<DraggableItem>();

        if (draggable != null)
        {
            draggable.SetupItem(itemToSpawn);
            draggable.SetDepth(Random.Range(10, 20));
        }

        Rigidbody2D rb = newObj.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
        }

        if (Random.value < 0.1f)
        {
            SpoiledItem spoiled = newObj.GetComponent<SpoiledItem>();
            if (spoiled != null) spoiled.MakeSpoiled();
        }

        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.popSound);

        if (draggable != null) activeItems.Add(draggable);
    }

    public void OnItemEaten(DraggableItem item)
    {
        activeItems.Remove(item);
        Invoke(nameof(SpawnItemRandomly), 0.5f);
    }

    private void OnDrawGizmosSelected()
    {
        if (Camera.main == null) return;
        Gizmos.color = new Color(0, 1, 0, 0.3f);
        Vector3 bottomLeft = Camera.main.ViewportToWorldPoint(new Vector3(minX, minY, 10f));
        Vector3 topRight = Camera.main.ViewportToWorldPoint(new Vector3(maxX, maxY, 10f));
        Vector3 center = (bottomLeft + topRight) / 2f;
        Vector3 size = topRight - bottomLeft;
        Gizmos.DrawWireCube(center, size);
    }
}