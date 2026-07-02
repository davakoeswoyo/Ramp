using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnManager : MonoBehaviour
{
    [SerializeField] private LevelGenerator levelGenerator;
    public GameObject player;
    [SerializeField] private GameObject blockPrefab;
    
    public static event Action OnPlayerRespawn;

    private GameObject _spawnedBlockPrefab;
    
    void OnEnable()
    {
        RewardedAdsButton.OnAdComplete += RespawnPlayer;
        RedController.OnPlayerDeath += HandlePlayerDeath;
    }
    
    void OnDisable()
    {
        RewardedAdsButton.OnAdComplete -= RespawnPlayer;
        RedController.OnPlayerDeath -= HandlePlayerDeath;
    }
    
    private void RespawnPlayer()
    {
        Destroy(_spawnedBlockPrefab);
        
        levelGenerator.GetRespawnPoint().SpawnPlayer();
        player.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        player.SetActive(true);
        
        OnPlayerRespawn?.Invoke();
    }

    private void HandlePlayerDeath()
    {
        BlockExplosionEffect();
        player.SetActive(false);
    }

    private void BlockExplosionEffect()
    {
        _spawnedBlockPrefab = Instantiate(blockPrefab, player.transform.position, player.transform.rotation);
        _spawnedBlockPrefab.transform.parent = transform;

        Rigidbody playerRigidbody = player.GetComponent<Rigidbody>();
        Rigidbody[] rigidbodies = _spawnedBlockPrefab.GetComponentsInChildren<Rigidbody>();

        foreach (var rigidbody in rigidbodies)
        {
            foreach (Rigidbody rb in rigidbodies)
            {
                Vector3 randomOffset = new Vector3(
                    UnityEngine.Random.Range(-1f, 1f),
                    UnityEngine.Random.Range(-1f, 1f),
                    UnityEngine.Random.Range(-1f, 1f)
                );

                rb.linearVelocity = playerRigidbody.linearVelocity + randomOffset;
            }
            
            rigidbody.linearVelocity = playerRigidbody.linearVelocity;
        }
    }
}
