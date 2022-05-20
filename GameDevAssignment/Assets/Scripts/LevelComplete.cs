using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class LevelComplete : MonoBehaviour
{
    private GameManager gameManager;
    private string name;
    private TextMeshProUGUI text;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        name = SceneManager.GetActiveScene().name;
        text = gameObject.GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        text.text = name + " Complete";
    }
}
