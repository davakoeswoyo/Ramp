using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundBlock : MonoBehaviour
{
    public float distance = 1f, speed = 1f;

    private Vector3 _startPosition;

    void Start()
    {
        _startPosition = transform.position;
    }
    
    void FixedUpdate()
    {
        transform.position = _startPosition + new Vector3(0, Mathf.Sin(Time.time * speed) * distance, 0);
    }
}
