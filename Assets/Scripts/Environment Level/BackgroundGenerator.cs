using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class BackgroundGenerator : MonoBehaviour
{
    private const int SpawnTriggerTowerIndex = 1;

    public Transform playerPosition;
    public List<GameObject> towers = new List<GameObject>();
    public Vector3 offset = new Vector3(0, -500, 680);
    [Min(0)]
    public int initialSpawnAmount = 10;

    private List<GameObject> _towersSpawned = new List<GameObject>();
    private GameObject _lastTowerSpawned;

    void Start()
    {
        if (!CanGenerate())
            return;

        GenerateInitialTowers();
    }

    private void Update()
    {
        if (playerPosition == null || !CanGenerate() || _towersSpawned.Count <= SpawnTriggerTowerIndex)
            return;

        if (playerPosition.position.z > _towersSpawned[SpawnTriggerTowerIndex].transform.position.z)
        {
            GenerateTower();
        }

        while (_towersSpawned.Count > initialSpawnAmount)
        {
            RemoveFirstTower();
        }
    }

    private void GenerateInitialTowers()
    {
        for (int i = 0; i < initialSpawnAmount; i++)
        {
            GenerateTower();
        }
    }
    
    private void GenerateTower()
    {
        GameObject newTower = Instantiate(GetRandomTower(), transform);
        Vector3 newPosition = _lastTowerSpawned == null ? Vector3.zero : _lastTowerSpawned.transform.position + offset;
        newTower.transform.position = newPosition;
        _lastTowerSpawned = newTower;
        _towersSpawned.Add(newTower);
    }

    private GameObject GetRandomTower()
    {
        int randomValue = Random.Range(0, towers.Count);
        return towers[randomValue];
    }

    private bool CanGenerate()
    {
        return towers.Count > 0 && initialSpawnAmount > 0;
    }

    private void RemoveFirstTower()
    {
        if (_towersSpawned.Count > 0)
        {
            GameObject firstTower = _towersSpawned[0];
            _towersSpawned.RemoveAt(0);
            Destroy(firstTower);
        }
    }
}
