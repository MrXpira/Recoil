using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    private int health = 100;
    private float iTime = 0.2f;
    private float iCurrent = 0.0f;
    public TextMeshProUGUI healthCount;
    private static Image healthBarImage;

    void Start()
    {
        healthBarImage = GameObject.Find("Health").GetComponent<Image>();
    }

    void Update()
    {
        if (health <= 0)
        {
            Debug.Log("Game over!");
        }
        healthCount.text = "Health: " + health;
        healthBarImage.fillAmount = health / 100.0f;
    }

    public void damagePlayer(int damage)
    {
        if (Time.time > iCurrent)
        {
            iCurrent = Time.time + iTime;
            health -= damage;
        }
    }
}
