using UnityEngine;

public class planetSpawner : MonoBehaviour
{
    [SerializeField] planets _planetPrefab;
    [SerializeField] float _spawnInterval = 3f;
    [SerializeField] float _minY = 0f;
    [SerializeField] float _maxY = 3f;
    


    float _spawnTimer;

    void Start()
    {
        _spawnTimer = _spawnInterval; 
    }

    void Update()
    {
        _spawnTimer -= Time.deltaTime;

        if (_spawnTimer <= 0f)
        {
            SpawnPlanet();
            _spawnTimer = _spawnInterval;
        }
    }

    void SpawnPlanet()
    {
        Vector2 spawnPosition = transform.position;
        spawnPosition.y = Random.Range(_minY, _maxY);
        Instantiate(_planetPrefab, spawnPosition, Quaternion.identity);
    }
}
