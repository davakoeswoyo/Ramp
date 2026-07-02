using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject player;
    public bool isStartingSpawner;

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        if (isStartingSpawner)
            SpawnPlayer();
    }

    public void SpawnPlayer()
    {
        player.transform.position = transform.position;
    }
}
