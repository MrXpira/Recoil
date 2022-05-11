using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject[] spawnPoints;
    public int enemyCount;
    public int waveNumber = 1;
    void Start()
    {
        SpawnEnemyWave((int)Mathf.Pow(waveNumber, 2));
    }

    void Update()
    {
        enemyCount = FindObjectsOfType<BasicEnemy>().Length;
        if(enemyCount == 0)
        {
            waveNumber++;
            SpawnEnemyWave((int)Mathf.Pow(waveNumber, 2));
        }
    }

    void SpawnEnemyWave(int enemiesToSpawn)
    {
        foreach(GameObject point in spawnPoints)
        {
            for(int i = 0; i < enemiesToSpawn; i++)
            {
                Instantiate(enemyPrefab, point.transform.position, enemyPrefab.transform.rotation);
            }
        }
    }
}
