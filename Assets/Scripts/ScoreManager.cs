using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public Text scoreText;
    public GameObject gameOverPanel;
    public Text rankingText;
    private float elapsedTime = 0f;
    private bool isGameOver = false;

    private List<float> highScores = new List<float>();

    // Start is called before the first frame update
    void Start()
    {
        gameOverPanel.SetActive(false);
        LoadHighScores();
        DisplayRanking();
    }

    public void ResetScore()
    {
        elapsedTime = 0f;
        isGameOver = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isGameOver)
        {
            elapsedTime += Time.deltaTime;
            scoreText.text = "スコア: " + elapsedTime.ToString("F2");
        }
        if (Input.GetKey(KeyCode.C) && Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.C) && Input.GetKey(KeyCode.R))
        {
            ClearRanking();
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        gameOverPanel.SetActive(true);
        scoreText.text = "スコア: " + elapsedTime.ToString("F5");
        AddScore(elapsedTime);
        DisplayRanking();
        SaveHighScores();
    }

    private void AddScore(float score)
    {
        highScores.Add(score);
        highScores.Sort((a, b) => b.CompareTo(a));

        if (highScores.Count > 5)
        {
            highScores.RemoveAt(5);
        }
    }

    private void DisplayRanking()
    {
        rankingText.text = "ランキング:\n";
        for (int i = 0; i < highScores.Count; i++)
        {
            rankingText.text += (i + 1) + "位. " + highScores[i].ToString("F5") + "s\n";
        }
    }

    private void SaveHighScores()
    {
        for (int i = 0; i < highScores.Count; i++)
        {
            PlayerPrefs.SetFloat("HighScore" + i, highScores[i]);
        }
        PlayerPrefs.Save();
    }

    private void LoadHighScores()
    {
        highScores.Clear();
        for(int i = 0;i < 5; i++)
        {
            if (PlayerPrefs.HasKey("HighScore" + i))
            {
                highScores.Add(PlayerPrefs.GetFloat("HighScore" + i));
            }
        }
    }

    public void ClearRanking()
    {
        highScores.Clear();
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        DisplayRanking();
    }
}
