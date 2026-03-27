using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject enemyPrefab;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    void RandomSpawn()
    {
        var spawnIndex = Random.Range(0, spawnPoints.Length);
        var spawnPoint = spawnPoints[spawnIndex];
        Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
    }

    IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(5f);
        while (true)
        {
            RandomSpawn();
            yield return new WaitForSeconds(3f);
        }
    }
}
