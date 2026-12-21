using UnityEngine;

namespace GDPP3.UJIKOM.Animals
{
    [CreateAssetMenu(menuName = "Scriptable Objects/Animals/Running Animal Data", fileName = "Running Animal Data")]
    public class RunningAnimalData : ScriptableObject
    {
        [Header("Settings")]
        [SerializeField] private float _moveSpeed;
        [SerializeField] private RunningAnimal _prefab;
        [SerializeField] private float _lifeTime = 10f;
        
        public float MoveSpeed => _moveSpeed;
        public RunningAnimal Prefab => _prefab;
        public float LifeTime => _lifeTime;

        public RunningAnimal Create()
        {
            RunningAnimal instance = Instantiate(_prefab);
            return instance;
        }
    }
}