using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class Timer : MonoBehaviour
{
    public TMP_Text timeText;
    public GameObject boss;

    public float time = 60f;

    private bool gameEnded = false;

    void Start()
    {
        Time.timeScale = 1f;
        timeText.text = "TIME LEFT: " + Mathf.CeilToInt(time);
    }

    void Update()
    {
        if (gameEnded)
        {
            return;
        }

        // Boss‚ª‘S–Å‚µ‚½‚çƒNƒŠƒA
        if (GameObject.FindGameObjectsWithTag("Boss").Length == 0)
        {
            EndGame("CLEAR!");
            return;
        }

        time -= Time.deltaTime;

        if (time <= 0f)
        {
            time = 0f;
            EndGame("TIME UP!");
            return;
        }

        timeText.text = "TIME LEFT: " + Mathf.CeilToInt(time);
    }

 

    void EndGame(string message)
    {
        gameEnded = true;
        timeText.text = message;

        Time.timeScale = 0f;
    }
}