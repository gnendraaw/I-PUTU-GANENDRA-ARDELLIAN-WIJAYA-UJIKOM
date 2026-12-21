using GDPP3.UJIKOM.Animals;
using UnityEngine;

namespace GDPP3.UJIKOM.Weapon
{
    public class Bullet : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float _speed = 30f;
        [SerializeField, Min(0f)] private float _destroyAfterSeconds = 1f;

        private float _lifeTimer = 0f;

        private void Awake()
        {
            Initialize();
        }

        private void Update()
        {
            TickLifetimer();
            MoveForward();
        }

        public void Initialize()
        {
            _lifeTimer = _destroyAfterSeconds;
        }

        private void TickLifetimer()
        {
            if (_destroyAfterSeconds == 0) return;
            
            _lifeTimer -= Time.deltaTime;
            if (_lifeTimer <= 0f) Kill();
        }

        private void MoveForward()
        {
            transform.Translate(transform.forward * _speed * Time.deltaTime);
        }

        public void Kill()
        {
            Destroy(gameObject);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Animals")) return;
            
            other.GetComponent<RunningAnimal>().Kill(gainScore: true);
            Kill();
        }
    }
}