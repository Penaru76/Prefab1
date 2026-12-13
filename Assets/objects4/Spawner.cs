using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    public GameObject bonusPrefab;

    private Coroutine spawnCoroutine;

    void Start()
    {
        spawnCoroutine = StartCoroutine(SpawnWave());
        StartCoroutine(StopAfter());
    }

    IEnumerator SpawnWave()
    {
        while (true)
        {
            float x = Random.Range(-4f, 4f);
            float z = Random.Range(-4f, 4f);
            Vector3 pos = new Vector3(x, 1f, z);

            Instantiate(bonusPrefab, pos, Quaternion.identity);
            Debug.Log("Бонус создан");

            yield return new WaitForSeconds(2f);
        }
    }

    IEnumerator StopAfter()
    {
        yield return new WaitForSeconds(10f);
        StopCoroutine(spawnCoroutine);
        Debug.Log("Спавн остановлен");
    }
}