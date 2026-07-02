using UnityEngine;

public class ContinueUI : MonoBehaviour
{
    public GameObject continueUI, deathUI;

    void Start()
    {
        HideDeathScreens();
    }

    void OnEnable()
    {
        RedController.OnPlayerDeath += ShowDeathUI;
        RespawnManager.OnPlayerRespawn += HandlePlayerRespawn;
    }
    
    void OnDisable()
    {
        RedController.OnPlayerDeath -= ShowDeathUI;
        RespawnManager.OnPlayerRespawn -= HandlePlayerRespawn;
    }

    private void ShowDeathUI()
    {
        continueUI.SetActive(false);
        deathUI.SetActive(true);
        deathUI.GetComponentInChildren<DeathUI>()?.DisplayScore();
    }

    public void Skip()
    {
        ShowDeathUI();
    }

    private void HandlePlayerRespawn()
    {
        HideDeathScreens();
    }

    private void HideDeathScreens()
    {
        continueUI.SetActive(false);
        deathUI.SetActive(false);
    }
}
