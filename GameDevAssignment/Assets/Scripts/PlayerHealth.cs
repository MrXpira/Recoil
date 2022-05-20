using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;

public class PlayerHealth : MonoBehaviour
{
    public int health = 100;
    private float iTime = 0.2f;
    private float iCurrent = 0.0f;
    public Image healthBarImage;
    public GameObject takingDamage;
    private GameManager gameManager;
    public GameObject deathScreen;
    private GameTimer time;
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        //deathScreen = GameObject.Find("Death Screen").GetComponent<GameObject>();
        //takingDamage = GameObject.Find("Taking Damage").GetComponent<GameObject>();
        //healthBarImage = GameObject.Find("HealthBackground").GetComponent<Image>();
        time = GameObject.Find("Robot Kyle").GetComponent<GameTimer>();
    }

    void Update()
    {
        if(gameManager.isRunning())
        {
            if (health <= 0)
            {
                Debug.Log("Game over!");

                deathScreen.SetActive(true);
                gameManager.setStop();

                GameObject.Find("DiedIn").GetComponent<TextMeshProUGUI>().SetText("You Incredibly managed to die in " + Math.Round(time.currentTime, 3) + " seconds. WOW");
            }
           
            healthBarImage.fillAmount = health / 100.0f;
        }
    }

    public void damagePlayer(int damage)
    {
        if (Time.time > iCurrent)
        {
            iCurrent = Time.time + iTime;
            health -= damage;
            ShowDamageToPlayer();
        }
    }

    public IEnumerator ShowDamageToPlayer()
    {
        if (gameManager.isRunning())
        {
            takingDamage.SetActive(true);
            yield return new WaitForSeconds(1);
            takingDamage.gameObject.SetActive(false);
        } else
        {
            takingDamage.SetActive(false);
        }
        
    }
}
