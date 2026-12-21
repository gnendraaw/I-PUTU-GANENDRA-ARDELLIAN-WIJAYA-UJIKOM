using GDPP3.UJIKOM.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GDPP3.UJIKOM.Weapon
{
    public class PizzaGun : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private string _fireActionName;
        
        [Header("Settings")]
        [SerializeField] private GameObject _pizzaPrefab;

        [Header("References")]
        [SerializeField] private Transform _firePoint;
        [SerializeField] private AudioSource _sfx;
        [SerializeField] private GameplayManager _gameplayManager;

        private InputAction _fireAction;
        private bool _canFire;
        
        private void Awake()
        {
            if (!_firePoint) _firePoint = transform;
            
            _fireAction = InputSystem.actions.FindAction(_fireActionName);
            _fireAction?.Enable();

            if (_fireAction != null)
                _fireAction.performed += HandleFireActionPerformed;

            _canFire = true;
        }

        private void OnEnable()
        {
            GameplayManager.OnGameOver += HandleGameOver;
        }

        private void HandleGameOver()
        {
            _canFire = false;
        }

        private void HandleFireActionPerformed(InputAction.CallbackContext ctx)
        {
            if (!_canFire) return;
            if (!_gameplayManager) return;
            if (_gameplayManager.IsPaused) return;
            
            FirePizza();
        }

        private void FirePizza()
        {
            GameObject pizzaInstance = Instantiate(_pizzaPrefab, _firePoint.position, transform.rotation);
            pizzaInstance.SetActive(true);
            
            if (_sfx)
            {
                _sfx.Stop();
                _sfx.Play();
            }
        }

        private void OnDisable()
        {
            GameplayManager.OnGameOver -= HandleGameOver;
        }

        private void OnDestroy()
        {
            if (_fireAction != null)
                _fireAction.performed -= HandleFireActionPerformed;
            
            _fireAction?.Disable();
        }
    }
}