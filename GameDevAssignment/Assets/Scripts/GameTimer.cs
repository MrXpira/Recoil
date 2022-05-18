using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class GameTimer : MonoBehaviour
{
    public TextMeshProUGUI timer;
    private float time;
    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        timer.SetText("Time:" + Math.Round(time, 3));
    }
}
