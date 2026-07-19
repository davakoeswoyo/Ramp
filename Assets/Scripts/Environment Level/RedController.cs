using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class RedController : MonoBehaviour
{
    public float distance = 1.5f, speed = 1.5f;
    public bool upDown, leftRight, isFlipped, canFlip;

    public static event Action OnPlayerDeath;

    private Vector3 _startPosition;
    private int _randomDirectionSetter, _directionMultiplier = 1;

    void Start()
    {
        if (!upDown && !leftRight)
        {
            enabled = false;
            return;
        }

        _startPosition = transform.position;
        
        if (isFlipped)
        {
            _directionMultiplier = -1;
        }
        else if (!isFlipped && canFlip)
        {
            _randomDirectionSetter = Random.Range(0, 2);
            _directionMultiplier = _randomDirectionSetter == 1 ? -1 : 1;
        }
    }
    
    void FixedUpdate()
    {
        float offset = Mathf.Sin(Time.time * speed) * distance * _directionMultiplier;
        
        if (upDown)
        {
            transform.position = _startPosition + new Vector3(0, offset, 0); 
        }
        else if (leftRight)
        {
            transform.position = _startPosition + new Vector3(offset, 0, 0); 
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OnPlayerDeath?.Invoke();
        }
    }
}
