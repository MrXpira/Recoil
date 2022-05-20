using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    private GameManager gm;
    public AudioSource click;
    public GameObject mainMenu;
    public GameObject settingsScreen;

    public void Start()
    {
        gm = GameObject.Find("GameManager").GetComponent<GameManager>();
    }
    public void LoadCurrentLevel ()
    {
        click.Play();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    
    public void LoadNextLevel()
    {
        click.Play();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void LoadLevel(int level)
    {
        SceneManager.LoadScene(level);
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

        try { gm.setRunning(); } 
        catch { Debug.Log("Cant find gm"); return; };

    }

    public void MainMenu()
    {
        click.Play();
        SceneManager.LoadScene(0);
    }

    public void OpenSettings()
    {
        settingsScreen.SetActive(true);
        mainMenu.SetActive(false);
    }
}
