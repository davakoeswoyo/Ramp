using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

[Serializable]
public class SlopeType
{
    public GameObject prefab;
    public float spawnChance;
    public float requiresNormalPlatform;
    public bool requiresEmptyPlatform;
    public bool canBeCombo;
}

public class LevelGenerator : MonoBehaviour
{
    public GameObject startingSlope;
    public Transform playerPosition;
    public List<SlopeType> slopeTypes = new List<SlopeType>();
    public int initialSpawnAmount = 12, platformsPerBoost = 20, xSlopeRandomizerChance = 20;
    public Vector2 ySlopeRandomizer = new Vector2(3f, 13f), xSlopeRandomizer = new Vector2(-3, 3);
    
    private List<GameObject> _slopesSpawned = new List<GameObject>();
    private GameObject _lastSlopeSpawned;
    private Rigidbody _playerRigidbody;
    private Vector3 _spawnPosition;
    private int _currentSlopeIndex, _platformCount = 0;
    private bool _lastSlopeWasEmpty = false;

    void Start()
    {
        _playerRigidbody = playerPosition.gameObject.GetComponent<Rigidbody>();
        GenerateInitialSlopes();
    }

    void Update()
    {
        if (playerPosition == null) 
            return;
        
        if (playerPosition.position.z > CalculateHalfwayPoint(_slopesSpawned[_currentSlopeIndex]))
        {
            GenerateSlope();
            _currentSlopeIndex++;
        }
        
        if (_currentSlopeIndex >= 4)
        {
            RemoveFirstSlope();
            _currentSlopeIndex--;
        }
    }
    
    private void GenerateInitialSlopes()
    {
        GameObject initialSlope = Instantiate(startingSlope, transform);
        initialSlope.transform.position = Vector3.zero;
        _lastSlopeSpawned = initialSlope;
        _slopesSpawned.Add(initialSlope);
        
        SpawnSpecificSlope(0);
        
        for (int i = 0; i < initialSpawnAmount; i++)
        {
            GenerateSlope();
        }
    }
    
    private void GenerateSlope()
    {
        bool requireEmptyPlatform = false;
        
        if (ShouldSpawnBoost())
        {
            SpawnSlope(slopeTypes[4]);
            requireEmptyPlatform = true;
        }
        else
        {
            SlopeType selectedSlopeType = ChooseRandomSlopeType();

            int comboAmount = selectedSlopeType.canBeCombo ? Random.Range(2, 4) : 1;

            for (int i = 0; i < comboAmount; i++)
            {
                SpawnNormalSlope(selectedSlopeType);
                SpawnSlope(selectedSlopeType);
                if (comboAmount > 1 && selectedSlopeType.requiresEmptyPlatform)
                {
                    SpawnSpecificSlope(0);
                }
            }

            if (comboAmount == 1 && selectedSlopeType.requiresEmptyPlatform) 
                requireEmptyPlatform = true; 
        }
        
        if (requireEmptyPlatform)
        {
            int emptyType = _playerRigidbody.linearVelocity.magnitude > 30f ? 1 : 0;
            SpawnSpecificSlope(emptyType);
        }
        
        _platformCount++;
    }

    private bool ShouldSpawnBoost()
    {
        return _platformCount > 0 && _platformCount % platformsPerBoost == 0;
    }

    private void SpawnNormalSlope(SlopeType selectedSlopeType)
    {
        if (selectedSlopeType.requiresNormalPlatform > 0)
        {
            _lastSlopeWasEmpty = false;
            for (int i = 0; i < selectedSlopeType.requiresNormalPlatform; i++)
            {
                SpawnSpecificSlope(2);
            }
        }
    }

    private void SpawnSlope(SlopeType selectedSlopeType)
    {
        GameObject newSlope = Instantiate(selectedSlopeType.prefab, transform);
        newSlope.transform.position = CalculateEndPoint(_lastSlopeSpawned);
        _lastSlopeSpawned = newSlope;
        _slopesSpawned.Add(newSlope);
        
        _lastSlopeWasEmpty = selectedSlopeType.requiresEmptyPlatform;
    }

    private void SpawnSpecificSlope(int slopeType)
    {
        GameObject newSlope = Instantiate(slopeTypes[slopeType].prefab, transform);
        newSlope.transform.position = CalculateEndPoint(_lastSlopeSpawned);
        _lastSlopeSpawned = newSlope;
        _slopesSpawned.Add(newSlope);
    }
    
    private SlopeType ChooseRandomSlopeType()
    {
        float totalWeight = 0f;
        
        foreach (var slopeType in slopeTypes)
        {
            totalWeight += slopeType.spawnChance;
        }

        float randomValue = Random.Range(0f, totalWeight);
        
        foreach (var slopeType in slopeTypes)
        {
            if (randomValue < slopeType.spawnChance) 
                return slopeType;
            
            randomValue -= slopeType.spawnChance;
        }

        return slopeTypes[2];
    }

    private float CalculateHalfwayPoint(GameObject slope)
    {
        return slope.transform.position.z + (slope.GetComponentInChildren<Collider>().bounds.size.z / 2);
    }
    
    private Vector3 CalculateEndPoint(GameObject slope)
    {
        Collider collider = slope.GetComponentInChildren<Collider>();
        float boundsSize = collider.bounds.size.z * 1.12f;
        Vector3 endPoint = slope.transform.position - slope.transform.right * boundsSize;
        endPoint.y -= 0.1f;
      
        if (_lastSlopeWasEmpty)
        {
            endPoint.y += Random.Range(ySlopeRandomizer.x, ySlopeRandomizer.y);
            
            int randomValue = Random.Range(0, 100);
            if (randomValue > xSlopeRandomizerChance)
                endPoint.x += Random.Range(xSlopeRandomizer.x, xSlopeRandomizer.y);
        }
        
        return endPoint;
    }
    
    private void RemoveFirstSlope()
    {
        if (_slopesSpawned.Count > 0)
        {
            GameObject firstSlope = _slopesSpawned[0];
            _slopesSpawned.RemoveAt(0);
            Destroy(firstSlope);
        }
    }

    public PlayerSpawner GetRespawnPoint()
    {
        for (int i = _currentSlopeIndex; i < _slopesSpawned.Count; i++)
        {
            var respawnPoint = _slopesSpawned[i].GetComponentInChildren<PlayerSpawner>();
            if (respawnPoint != null)
            {
                return respawnPoint;
            }
        }

        return null;
    }
}


// if (ShouldSpawnBoost())
// {
//     SpawnSlope(slopeTypes[4].prefab);
//     requireEmptyPlatform = true;
// }
// else
// {
//     SlopeType selectedSlopeType = ChooseRandomSlopeType();
//
//     if (selectedSlopeType.canBeCombo)
//     {
//         int randomComboAmount = Random.Range(2, 4);
//         
//         if (selectedSlopeType.requiresEmptyPlatform)
//         {
//             for (int i = 0; i < randomComboAmount; i++)
//             {
//                 SpawnNormalSlope(selectedSlopeType);
//                 SpawnSlope(selectedSlopeType.prefab);
//                 SpawnSpecificSlope(0);
//             }
//             
//             _lastSlopeWasEmpty = true;
//         }
//         else
//         {
//             for (int i = 0; i < randomComboAmount; i++)
//             {
//                 SpawnNormalSlope(selectedSlopeType);
//                 SpawnSlope(selectedSlopeType.prefab);
//             }
//             if (selectedSlopeType.requiresEmptyPlatform) requireEmptyPlatform = true;
//         }
//     }
//     else
//     {
//         SpawnNormalSlope(selectedSlopeType);
//         SpawnSlope(selectedSlopeType.prefab);
//         if (selectedSlopeType.requiresEmptyPlatform) requireEmptyPlatform = true;
//     }
// }
