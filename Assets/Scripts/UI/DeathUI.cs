using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class DeathUI : MonoBehaviour
{
    public ScoreUI ScoreUI;
    public TMP_Text currentScoreText, highScoreText;

    void Awake()
    {
        DisplayScore();
    }

    public void DisplayScore()
    {
        currentScoreText.text = $"{ScoreUI.GetCurrentScore()}";
        highScoreText.text = $"High score: {PlayerPrefs.GetInt("HighScore")}";
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void TryAgain()
    {
        SceneManager.LoadScene("GameScene");
    }
}
