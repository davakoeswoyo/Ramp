using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    public TMP_Text highScoreText;
    public Image musicIcon;

    void Awake()
    {
        DisplayHighScore();
        UpdateMusicLabel();
    }
    
    private void DisplayHighScore()
    {
        highScoreText.text = $"High score: {PlayerPrefs.GetInt("HighScore")}";
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void ToggleMusic()
    {
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.ToggleMusic();
            UpdateMusicLabel();
        }
    }

    private void UpdateMusicLabel()
    {
        bool isMusicOn = PlayerPrefs.GetInt("MusicOn", 1) == 1;
        musicIcon.color = isMusicOn ? Color.white : Color.gray; 
    }
}