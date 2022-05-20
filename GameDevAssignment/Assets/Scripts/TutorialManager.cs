using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class TutorialManager : MonoBehaviour
{

    public GameObject[] tutorialMenus;
    private int currentMenu = 0;
    private GameManager gameManager;
    public GameObject panel;

    private void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }
    void Update()
    {
        if (gameManager.isRunning())
        {
            if (Input.GetKeyDown(KeyCode.LeftAlt))
            {
                gameObject.SetActive(false);
            }
            panel.SetActive(true);
            switch (currentMenu)
            {
                case 0:
                    if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Alpha4))
                    {
                        currentMenu++;
                    }
                    break;
                case 1:
                    if (Input.GetButton("Fire1"))
                    {
                        currentMenu++;
                    }
                    break;
                case 2:
                    if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.Tab))
                    {
                        currentMenu++;
                    }
                    break;
                case 3:
                    if (Input.GetKeyDown(KeyCode.LeftAlt))
                    {
                        gameObject.SetActive(false);
                    }
                    break;
            }
            activeMenu(currentMenu);
        }
        else
        {
            panel.SetActive(false);
        }
        
    }
    private void activeMenu(int menu)
    {
        for (int i = 0; i < tutorialMenus.Length; i++)
        {
            
            tutorialMenus[i].SetActive(false);
        }
        tutorialMenus[menu].SetActive(true);
    }


}
