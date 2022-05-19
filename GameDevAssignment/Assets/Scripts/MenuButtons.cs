using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public GameManager gm;
    public void LevelSelect (int level)
    {
        SceneManager.LoadScene(level);
    }

    public void QuitGame ()
    {
        Application.Quit();
    }

    public void Continue()
    {
        gm.setRunning();
    }

    public void MainMenu()
    {

        SceneManager.LoadScene(0);
    }
}
