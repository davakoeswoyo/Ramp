using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoostUI : MonoBehaviour
{
    public GameObject ui;
    public float activeTime = 3f;
    
    private Coroutine _flashCoroutine;

    void Start()
    {
        ui.SetActive(!ui.activeSelf);
    }
    
    void OnEnable()
    {
        PlayerMovement.OnBoostApplied += FlashUI;
    }

    void OnDisable()
    {
        PlayerMovement.OnBoostApplied -= FlashUI;
    }
    
    private void FlashUI()
    {
        if (_flashCoroutine != null)
        {
            StopCoroutine(_flashCoroutine);

            if (ui.activeSelf)
                ui.SetActive(false);
        }

        _flashCoroutine = StartCoroutine(FlashUICoroutine());
    }

    private IEnumerator FlashUICoroutine()
    {
        ui.SetActive(true);

        yield return new WaitForSeconds(activeTime);

        ui.SetActive(false);
        _flashCoroutine = null;
    }
}
