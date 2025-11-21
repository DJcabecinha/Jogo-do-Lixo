using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UISpawner : MonoBehaviour
{
    public RectTransform areaSpawn;
    public GameObject[] objetosReciclaveis;
    public float intervalo = 2f;
    public Canvas canvas;

    private List<GameObject> objetosSpawnados = new List<GameObject>();

    void Start()
    {
        StartCoroutine(SpawnObjetos());
    }

    IEnumerator SpawnObjetos()
    {
        while (true)
        {
            SpawnAleatorio();
            yield return new WaitForSeconds(intervalo);
        }
    }

    void SpawnAleatorio()
    {
        if (objetosReciclaveis.Length == 0) return;

        int index = Random.Range(0, objetosReciclaveis.Length);
        GameObject prefab = objetosReciclaveis[index];

        GameObject novo = Instantiate(prefab, canvas.transform);
        objetosSpawnados.Add(novo); // adiciona na lista

        Vector2 randomPos = new Vector2(
            Random.Range(-areaSpawn.rect.width / 2, areaSpawn.rect.width / 2),
            Random.Range(-areaSpawn.rect.height / 2, areaSpawn.rect.height / 2)
        );

        novo.GetComponent<RectTransform>().anchoredPosition = randomPos;
    }

    public void DeletarObjetosSpawnados()
    {
        foreach (GameObject obj in objetosSpawnados)
        {
            if (obj != null)
                Destroy(obj);
        }
        objetosSpawnados.Clear(); // limpa a lista
    }
}
