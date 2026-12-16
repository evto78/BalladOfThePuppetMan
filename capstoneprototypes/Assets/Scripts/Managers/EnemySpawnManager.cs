using System.Collections;
using System.Collections.Generic;
using System.Linq;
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

            spawnedEnemy.GetComponentInChildren<SpriteRenderer>().sortingOrder = Mathf.Abs(Mathf.RoundToInt(0f - spawnedEnemy.transform.position.y));

            Enemy enemyScript = spawnedEnemy.GetComponent<Enemy>();
            enemyScript.SetEnemyData(-1, validEnemies[i]);
            enemyScript.AddInitialOffset(dl.allEncounters[encounterIndex].offset[i]);
        }
    }

    public void SpawnRandomEncounter()
    {
        int encounter = Random.Range(0, dl.allRandomEncounters.Count);
        encounter = dl.allEncounters.IndexOf(dl.allRandomEncounters[encounter]);

        //encounter = 15;

        SpawnEncounter(encounter);
    }

    public void SpawnEnemyMidCombat(int id, int forceSlot)
    {
        //Check open slots
        int openSlot = -1;

        if (forceSlot != -1) { openSlot = forceSlot; }
        else
        {
            for (int i = 0; i < spawns.Length; i++)
            {
                if (spawns[i].childCount < 1) { openSlot = i; break; }
            }
            if (openSlot == -1) { return; } //All slots are full, cancel spawning.
        }

        GameObject spawnedEnemy = Instantiate(enemies[id], spawns[openSlot].position, Quaternion.identity, spawns[openSlot]);
        spawnedEnemy.GetComponentInChildren<SpriteRenderer>().sortingOrder = Mathf.Abs(Mathf.RoundToInt(0f - spawnedEnemy.transform.position.y));

        Enemy enemyScript = spawnedEnemy.GetComponent<Enemy>();
        enemyScript.SetEnemyData(-1, dl.allEnemies[id]);

        if (id == 7) //If spawning shams, give them relative offset
        {
            enemyScript.AddInitialOffset(0.25f * openSlot);
        }
    }
}