using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    private int health = 100;
    private float iTime = 1.0f;
    public TextMeshProUGUI healthCount;

    void Start()
    {
        
    }

    void Update()
    {
        if (health <= 0)
        {
            Debug.Log("Game over!");
        }
        healthCount.text = "Health: " + health;
    }

    public void damagePlayer(int damage)
    {
        if (Time.time > iTime)
        {
            iTime += Time.time;
            health -= damage;
        }
    }
}
