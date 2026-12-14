using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [SerializeField]
    TMP_Text scoreTextLabel;

    int score = 0;

    public void IncrementScore()
    {
        score++;
        scoreTextLabel.text = "Score: " + score;
    }

    void OnEnable()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    void OnDisable()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
