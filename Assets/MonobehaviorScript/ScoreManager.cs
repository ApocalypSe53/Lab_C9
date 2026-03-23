using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int score;

    void Start()
    {
        LoadHighScore();
    }

    public void SaveHighScore()
    {
        score = 200;
        PlayerPrefs.SetInt("HighScore", score);
        PlayerPrefs.Save();

        Debug.Log("Saved HighScore: " + score);
    }

    public void LoadHighScore()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        Debug.Log("Loaded HighScore: " + highScore);
    }
}