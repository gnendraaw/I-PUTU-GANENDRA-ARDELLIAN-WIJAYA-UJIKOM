using UnityEngine;

namespace GDPP3.UJIKOM.Weapon
{
    public class PizzaGun : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private bool _activeOnStart = true;
        [SerializeField] private float _fireRate = 0.22f;
        [SerializeField] private GameObject _pizzaPrefab;

        [Header("References")]
        [SerializeField] private Transform _firePoint;

        private bool _isActive;
        private float _fireRateTimer = 0f;

        private void Awake()
        {
            if (!_firePoint) _firePoint = transform;
            SetActive(_activeOnStart);
        }
        
        public void SetActive(bool isActive)
        {
            _isActive = isActive;
        }

        private void Update()
        {
            TickFireRateTimer();
        }

        private void TickFireRateTimer()
        {
            if (!_isActive) return;

            _fireRateTimer += Time.deltaTime;
            if (_fireRateTimer < _fireRate) return;
            
            _fireRateTimer = 0f;
            FirePizza();
        }

        private void FirePizza()
        {
            GameObject pizzaInstance = Instantiate(_pizzaPrefab, _firePoint.position, transform.rotation);
            pizzaInstance.SetActive(true);
        }
    }
}