using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text scoreText;

    private int score = 0;

    void Start()
    {
        scoreText.text = "SCORE : 0";
    }

    public void AddScore(int point)
    {
        score += point;
        scoreText.text = "SCORE : " + score;
    }
}