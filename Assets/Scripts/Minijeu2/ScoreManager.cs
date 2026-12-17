using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    private int score = 0;
    private TextMeshProUGUI scoreText;
    private void Start()
    {
        scoreText = GameObject.FindWithTag("Score").GetComponent<TextMeshProUGUI>();
    }

    public void Scoring(int points)
    {
        score += points;
        scoreText.text = score.ToString();
    }
}
