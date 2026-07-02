using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    public TMP_Text uiText;
    public Transform player;
    public float distancePlayerNeeds = 50f;

    private int _currentScore = 0, _currentHighScore;

    void Update()
    {
        if (player == null)
            return;

        if (player.transform.position.z > distancePlayerNeeds * _currentScore)
        {
            UpdateScore();
        }
    }
    
    private void UpdateScore()
    {
        _currentScore++;

        uiText.text = $"{_currentScore}";

        if (_currentScore < _currentHighScore)
            return;
        _currentHighScore = _currentScore;
        
        if (_currentHighScore < PlayerPrefs.GetInt("HighScore"))
            return;
        SaveBestScore(_currentHighScore);
    }

    private void SaveBestScore(int score)
    {
        PlayerPrefs.SetInt("HighScore", score);
        PlayerPrefs.Save();
    }

    public int GetCurrentScore()
    {
        return _currentScore;
    }
}
