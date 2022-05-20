using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class GameManager : MonoBehaviour
{
    GameState g;
    public GameObject panel;
    public int currentScene;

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
                    Cursor.visible = false;
                    Cursor.lockState = CursorLockMode.Confined;

                    break;
                case GameState.RUNNING:
                    // Stuff to pause game
                    Cursor.visible = true;
                    Cursor.lockState = CursorLockMode.None;
                    g = GameState.PAUSED;
                    Debug.Log(g);
                    
                    panel.SetActive(true);
                    break;
                case GameState.EXITTOMENU:
                    //Go to main menu switch scene 
                    break;
                case GameState.STOP:

                    break;
            }

        }
       
    }

    public bool isRunning()
    {
        return g == GameState.RUNNING;
    }

    public void setRunning()
    {
        g = GameState.RUNNING;
        panel.SetActive(false);
        Debug.Log(g);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
    }

    public void setPaused()
    {
        g = GameState.PAUSED;
    }

    public void setStop()
    {
        g = GameState.STOP;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Debug.Log(g);
    }

    public void setExitToMenu()
    {
        g = GameState.EXITTOMENU;
    }
    enum GameState
    {
        RUNNING,
        PAUSED,
        EXITTOMENU,
        STOP
    }
}
