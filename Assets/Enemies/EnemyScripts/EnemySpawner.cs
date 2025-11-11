using System;
using System.Collections;
using UnityEngine;

public class EnemySpawner : BoxTrigger
{
    [SerializeField]
    private GameObject enemyPrefab;

    [SerializeField]
    private bool spawnOnlyOnce = true;

    private bool hasSpawnedOnce = false;

    [SerializeField]
    private float spawnDelay = 0.0f;

    [SerializeField]
    private EnemySpawnPoint[] spawnPoints;

    private int numEnemies = 0;

    public Action OnAllEnmiesDied;

    private void Awake()
    {

        if (enemyPrefab == null)
        {
            Debug.LogWarning($"WARNING! No enemy prefab assigned on {gameObject.name}. Script will self destruct");
            Destroy(this);
        }

        else
        {
            if (spawnPoints.Length < 1)
            {
                Debug.LogWarning($"WARNING! No spawn points assigned on {gameObject.name}. Script will self destruct");
                Destroy(this);
            }
        }
    }

    protected override void Interact(GameObject triggeringObject)
    {
        base.Interact(triggeringObject);
        SpawnEnemies();
    }

    private void SpawnEnemies()
    {
        if (!spawnOnlyOnce)
        {
            StartCoroutine(SpawnEnemiesDelayed());
        }

        else
        {
            if(!hasSpawnedOnce)
            {
                hasSpawnedOnce = true;
                StartCoroutine(SpawnEnemiesDelayed());
            }
        }
    }

    private IEnumerator SpawnEnemiesDelayed()
    {
        yield return new WaitForSecondsRealtime(spawnDelay);
                
        for (int i = 0; i < spawnPoints.Length; i++) 
        {
            GameObject enemy = Instantiate(enemyPrefab, spawnPoints[i].transform.position, Quaternion.identity);
            EnemyStats stats = enemy.GetComponent<EnemyStats>();
            if (stats == null) 
            {
                Debug.LogWarning("WARNING! Trying to instantiate enemy prefab without statistics component");
                Destroy(enemy);
                yield break;
            }

            else
            {
                numEnemies++;
                stats.OnEnemyDeath += OnEnemyDeath;                
            }
        }
    }

    private void OnEnemyDeath()
    {
        numEnemies--;
        if (numEnemies == 0)
        {
            OnAllEnmiesDied?.Invoke();
        }
    }
}
