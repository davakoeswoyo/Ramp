using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }
    [SerializeField] private AudioSource musicSource;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        bool isMusicOn = PlayerPrefs.GetInt("MusicOn", 1) == 1;
        musicSource.mute = !isMusicOn;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnEnable()
    {
        RedController.OnPlayerDeath += HandlePlayerDeath;
        RespawnManager.OnPlayerRespawn += HandlePlayerRespawn;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        RedController.OnPlayerDeath -= HandlePlayerDeath;
        RespawnManager.OnPlayerRespawn -= HandlePlayerRespawn;
    }

    public void ToggleMusic()
    {
        bool isMusicOn = PlayerPrefs.GetInt("MusicOn", 1) == 1;
        isMusicOn = !isMusicOn;
        musicSource.mute = !isMusicOn;

        PlayerPrefs.SetInt("MusicOn", isMusicOn ? 1 : 0);
        PlayerPrefs.Save();
    }
    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (musicSource.mute) return;
        musicSource.Stop();
        musicSource.Play();
    }

    private void HandlePlayerDeath()
    {
        musicSource.Stop();
    }

    private void HandlePlayerRespawn()
    {
        musicSource.Play();
    }
}
