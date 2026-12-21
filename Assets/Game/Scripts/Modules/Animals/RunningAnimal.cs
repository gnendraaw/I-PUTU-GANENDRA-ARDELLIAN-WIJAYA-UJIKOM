using System;
using UnityEngine;

namespace GDPP3.UJIKOM.Animals
{
    public class RunningAnimal : MonoBehaviour
    {
        public static event Action OnAnyAnimalDead = delegate { };
        public static event Action OnAnyAnimalPassed = delegate { };
        
        [Header("Config")]
        [SerializeField] private RunningAnimalData _data;

        private float _lifeTimer = 0f;

        private void Update()
        {
            RunDown();
            TickSpawntimer();
        }

        private void RunDown()
        {
            Vector3 velocity = Vector3.forward * -1f * _data.MoveSpeed;
            transform.position += velocity * Time.deltaTime;
        }

        private void TickSpawntimer()
        {
            _lifeTimer += Time.deltaTime;
            if (_lifeTimer >= _data.LifeTime)
                Kill();
        }

        public void Kill(bool gainScore = false)
        {
            if (gainScore) OnAnyAnimalDead?.Invoke();
            else OnAnyAnimalPassed?.Invoke();
            Destroy(gameObject);
        }
    }
}
