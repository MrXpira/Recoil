using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public GameManager gm;
    public AudioSource click;
    public void LevelSelect (int level)
    {
        click.Play();
        SceneManager.LoadScene(gm.currentScene + level);
    }

    public void QuitGame ()
    {
        click.Play();
        Application.Quit();
    }

    public void Continue()
    {
        click.Play();
        Debug.Log("Button Pressed");
        gm.setRunning();

    }

    public void MainMenu()
    {
        click.Play();
        SceneManager.LoadScene(0);
    }
}
