using System.Collections.Generic;
using GDPP3.UJIKOM.Animals;
using UnityEngine;

namespace GDPP3.UJIKOM.Gameplay
{
    public class AnimalsSpawner : MonoBehaviour
    {
        [Header("Spawner Settings")]
        [SerializeField] private bool _autoActive = true;
        [SerializeField] private float _minSpawnRate = 0.4f;
        [SerializeField] private float _maxSpawnRate = 1.2f;
        [SerializeField] private float _minSpawnX = -8f;
        [SerializeField] private float _maxSpawnX = 8f;

        [Header("Animals")]
        [SerializeField] private List<RunningAnimalData> _availableAnimals;

        private float _spawnTimer = 0f;
        private bool _isActive;

        private void Awake()
        {
            _spawnTimer = GenerateRandomSpawnTime();
            _isActive = _autoActive;
        }

        private void Update()
        {
            TickSpawnTimer();
        }

        private void TickSpawnTimer()
        {
            if (!_isActive) return;
            
            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer <= 0f)
            {
                _spawnTimer = GenerateRandomSpawnTime();
                SpawnRandomAnimal();
            }
        }

        private void SpawnRandomAnimal()
        {
            RunningAnimalData randomData = _availableAnimals[Random.Range(0, _availableAnimals.Count)];
            SpawnAnimal(randomData);
        }

        private RunningAnimal SpawnAnimal(RunningAnimalData data)
        {
            float randomX =  Random.Range(_minSpawnX, _maxSpawnX);
            
            var instance = data.Create();
            instance.transform.SetParent(transform);

            Vector3 spawnPosition = new Vector3(randomX, transform.position.y, transform.position.z);
            instance.transform.position = spawnPosition;
            
            return instance;
        }

        private float GenerateRandomSpawnTime()
        {
            return Random.Range(_minSpawnRate, _maxSpawnRate);
        }

        public void ClearAndInactive()
        {
            _isActive = false;
            
            foreach (Transform animal in transform)
                Destroy(animal.gameObject);
        }
    }
}