using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject[] spawnPoints;
    public TextMeshProUGUI enemiesLeft;
    public TextMeshProUGUI enemiesDefeatedTxt;
    public int enemyCount;
    public int enemiesDefeated = 0;
    public int waveNumber = 1;
    void Start()
    {
        if (SceneManager.GetActiveScene().name == "Arena")
        {
            SpawnEnemyWave((int)Mathf.Pow(waveNumber, 2));
            enemiesLeft.gameObject.SetActive(true);
            enemiesDefeatedTxt.gameObject.SetActive(true);
        }
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().name == "Arena")
        {
            enemyCount = FindObjectsOfType<BasicEnemy>().Length;
            enemiesLeft.text = "Enemies\r\nRemaining:\r\n" + enemyCount;
            enemiesDefeatedTxt.text = "Enemies\r\nDefeated:\r\n" + enemiesDefeated;
            if (enemyCount == 0)
            {
                waveNumber++;
                SpawnEnemyWave((int)Mathf.Pow(waveNumber, 2));
            }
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
