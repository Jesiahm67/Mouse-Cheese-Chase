using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text highScoreText;

    void Start()
    {
        scoreText.text = "Score: " + Playerscript.CurrentScore;

        highScoreText.text =
            "High Score: " +
            PlayerPrefs.GetInt("HighScore", 0);
    }
}