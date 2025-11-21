using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UISpawner : MonoBehaviour
{
    public RectTransform spawnArea;
    public GameObject[] recyclablePrefabs;
    public float spawnInterval = 2f;
    public Canvas canvas;

    private List<GameObject> spawnedObjects = new List<GameObject>();

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            SpawnRandom();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnRandom()
    {
        if (recyclablePrefabs.Length == 0) return;

        int index = Random.Range(0, recyclablePrefabs.Length);
        GameObject prefab = recyclablePrefabs[index];

        GameObject novo = Instantiate(prefab, canvas.transform);
        spawnedObjects.Add(novo);

        Vector2 randomPos = new Vector2(
            Random.Range(-spawnArea.rect.width / 2, spawnArea.rect.width / 2),
            Random.Range(-spawnArea.rect.height / 2, spawnArea.rect.height / 2)
        );

        novo.GetComponent<RectTransform>().anchoredPosition = randomPos;
    }

    public void ClearSpawnedObjects()
    {
        foreach (GameObject obj in spawnedObjects)
        {
            if (obj != null)
                Destroy(obj);
        }
        spawnedObjects.Clear();
    }
}
