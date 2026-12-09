using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject EnemyPrefab;

    [Header("Spawn Points")]
    public Transform[] SpawnPoints;

    [Header("Settings")]
    public float SpawnInterval = 30f;
    public int MaxEnemies = 10;

    private int currentEnemies;
    
    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            if (currentEnemies < MaxEnemies)
            {
                SpawnEnemy();
            }

            yield return new WaitForSeconds(SpawnInterval);
        }
    }

    private void SpawnEnemy()
    {
        if (EnemyPrefab == null)
        {
            Debug.LogError("Enemy Prefab is missing!");
            return;
        }

        if (SpawnPoints.Length == 0)
        {
            Debug.LogError("No Spawn Points assigned!");
            return;
        }

        Transform spawnPoint =
            SpawnPoints[Random.Range(0, SpawnPoints.Length)];

        GameObject enemy = Instantiate(
            EnemyPrefab,
            spawnPoint.position,
            Quaternion.identity
        );

        Enemy enemyScript =
            enemy.GetComponent<Enemy>();

        if (enemyScript != null)
        {
            enemyScript.Spawner = this;
        }

        currentEnemies++;

        Debug.Log("Enemy Spawned");
    }

    public void EnemyDied()
    {
        currentEnemies--;

        if (currentEnemies < 0)
            currentEnemies = 0;
    }
}