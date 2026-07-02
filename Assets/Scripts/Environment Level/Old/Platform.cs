using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platform : MonoBehaviour
{
    private Renderer _renderer;

    void Start()
    {
        _renderer = GetComponent<Renderer>();
    }

    public Vector3 GetBoxSize()
    {
        print(_renderer != null);
        return _renderer.bounds.size;
    }
}
