using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialUI : MonoBehaviour
{
    public GameObject ui;

    void OnEnable()
    {
        PlayerMovement.OnBoostApplied += DeactivateUI;
    }

    void OnDisable()
    {
        PlayerMovement.OnBoostApplied -= DeactivateUI;
    }

    private void DeactivateUI()
    {
        ui.SetActive(false);
    }
}
