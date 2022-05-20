using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class GameTimer : MonoBehaviour
{
    private TextMeshProUGUI timer;
    private GameManager gameManager;
    private float time;
    private bool activeTime = true;


    public GameObject endLevelScreen;

    public void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        timer = GameObject.Find("Timer").GetComponent<TextMeshProUGUI>();
        //endLevelScreen = GameObject.Find("Win Screen").GetComponent<GameObject>();
    }

    void Update()
    {
        if (gameManager.isRunning())
        {
            if (activeTime)
            {
                time += Time.deltaTime;
                timer.SetText("Time: " + Math.Round(time, 3));
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag != "Player")
        {
            return;
        }
        activeTime = false;
        gameManager.setStop();

        endLevelScreen.SetActive(true);
        GameObject.Find("FinishedIn").GetComponent<TextMeshProUGUI>().SetText("Time: " + Math.Round(time, 3));
    }
    public float currentTime
    {
        get
        {
            return time;
        }
    }
}
