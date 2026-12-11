using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnManager : MonoBehaviour
{
    public Transform[] spawns;
    public DataList dl;
    public GameObject[] enemies;

    public void SpawnEncounter(int encounterIndex)
    {
        List<EnemyData> validEnemies = dl.allEncounters[encounterIndex].enemies;

        for (int i = 0; i < validEnemies.Count; i++)
        {
            GameObject spawnedEnemy = Instantiate(enemies[validEnemies[i].id], spawns[i].position, Quaternion.identity, spawns[i]);

            spawnedEnemy.GetComponentInChildren<SpriteRenderer>().sortingOrder = Mathf.Abs(Mathf.RoundToInt(0f - spawnedEnemy.transform.localPosition.y));

            Enemy enemyScript = spawnedEnemy.GetComponent<Enemy>();
            enemyScript.SetEnemyData(-1, validEnemies[i]);
            enemyScript.AddInitialOffset(dl.allEncounters[encounterIndex].offset[i]);
        }
    }

    public void SpawnRandomEncounter()
    {
        int encounter = Random.Range(0, dl.allRandomEncounters.Count);
        encounter = dl.allEncounters.IndexOf(dl.allRandomEncounters[encounter]);

        encounter = 14;

        SpawnEncounter(encounter);
    }
}