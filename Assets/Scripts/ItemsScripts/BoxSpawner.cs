using UnityEngine;
using System.Collections;

public class BoxSpawner : MonoBehaviour
{
    public GameObject boxPrefab;
    public int initialBoxes = 2;
    public float spawnInterval = 20f;

    private void Start()
    {
        for (int i = 0; i < initialBoxes; i++)
        {
            SpawnBox();
        }

        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            if (GameManager.Instance.currentState == GameState.Playing)
            {
                SpawnBox();
            }
        }
    }

    private void SpawnBox()
    {
        float randX = Random.Range(0.2f, 0.8f);

        Vector3 spawnPos = Camera.main.ViewportToWorldPoint(new Vector3(randX, 1.2f, 10f));
        spawnPos.z = 0;

        GameObject box = Instantiate(boxPrefab, spawnPos, Quaternion.identity);

        SpriteRenderer sr = box.GetComponent<SpriteRenderer>();
        if (sr != null) sr.sortingOrder = 200;

        FallingBox fallScript = box.GetComponent<FallingBox>();
        if (fallScript == null) fallScript = box.AddComponent<FallingBox>();

        fallScript.stopAtScreenHeight = Random.Range(0.3f, 0.7f);
    }
}