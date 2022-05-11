using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class GameManager : MonoBehaviour
{
    GameState g;
    public GameObject panel;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            switch (g)
            {
                case GameState.PAUSED:
                    // Makes menu visible
                    g = GameState.RUNNING;
                    panel.SetActive(false);
                    Debug.Log(g);
                    
                    break;
                case GameState.RUNNING:
                    // Stuff to pause game

                    g = GameState.PAUSED;
                    Debug.Log(g);
                    
                    panel.SetActive(true);
                    break;
                case GameState.EXITTOMENU:
                    //Go to main menu switch scene 
                    break;
            }

        }
       
    }

    public bool isRunning()
    {
        return g == GameState.RUNNING;
    }

    enum GameState
    {
        RUNNING,
        PAUSED,
        EXITTOMENU
    }
}
