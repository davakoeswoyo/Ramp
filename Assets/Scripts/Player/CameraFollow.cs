using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject target;
    
    [SerializeField] private Vector3 offset;
    private Camera _cam;
    private Coroutine _boostCoroutine;
    private readonly float _transitionRate = 1f, _boostEffectDuration = 3f;

    void Start()
    {
        _cam = GetComponent<Camera>();
        
    }

    void Update()
    {
        if (target == null) return;
        
        transform.position =
            new Vector3(target.transform.position.x, target.transform.position.y, target.transform.position.z) + offset;
    }

    void OnEnable()
    {
        PlayerMovement.OnBoostApplied += BoostEffect;
    }

    void OnDisable()
    {
        PlayerMovement.OnBoostApplied -= BoostEffect;
    }

    private void BoostEffect()
    {
        if (_boostCoroutine != null)
        {
            StopCoroutine(_boostCoroutine);
        }

        _boostCoroutine = StartCoroutine(BoostEffectCouroutine());
    }

    private IEnumerator BoostEffectCouroutine()
    {
        float initialFOV = _cam.fieldOfView;
        float targetFOV = initialFOV + 20f;
        
        float elapsedTime = 0f;
        
        while (elapsedTime < _transitionRate)
        {
            _cam.fieldOfView = Mathf.Lerp(initialFOV, targetFOV, elapsedTime / _transitionRate * 4);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        _cam.fieldOfView = targetFOV;
        yield return new WaitForSeconds(_boostEffectDuration);

        elapsedTime = 0f;
        while (elapsedTime < _transitionRate)
        {
            _cam.fieldOfView = Mathf.Lerp(targetFOV, initialFOV, elapsedTime / _transitionRate);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        _cam.fieldOfView = initialFOV;
        _boostCoroutine = null;
    }
}
