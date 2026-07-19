using System.Collections;
using UnityEngine;

public class ContinueUI : MonoBehaviour
{
    public GameObject continueUI, deathUI;
    public float deathScreenDelay = 1f;

    void Start()
    {
        HideDeathScreens();
    }

    void OnEnable()
    {
        RedController.OnPlayerDeath += HandlePlayerDeath;
        RespawnManager.OnPlayerRespawn += HandlePlayerRespawn;
    }

    void OnDisable()
    {
        RedController.OnPlayerDeath -= HandlePlayerDeath;
        RespawnManager.OnPlayerRespawn -= HandlePlayerRespawn;
    }

    private void HandlePlayerDeath()
    {
        StartCoroutine(ShowDeathUIDelayed());
    }

    private IEnumerator ShowDeathUIDelayed()
    {
        yield return new WaitForSeconds(deathScreenDelay);
        ShowDeathUI();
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
