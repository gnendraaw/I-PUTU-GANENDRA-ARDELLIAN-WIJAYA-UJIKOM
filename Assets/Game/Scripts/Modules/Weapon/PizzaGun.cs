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

        private InputAction _fireAction;
        
        private void Awake()
        {
            if (!_firePoint) _firePoint = transform;
            
            _fireAction = InputSystem.actions.FindAction(_fireActionName);
            _fireAction?.Enable();

            if (_fireAction != null)
                _fireAction.performed += HandleFireActionPerformed;
        }

        private void HandleFireActionPerformed(InputAction.CallbackContext ctx)
        {
            FirePizza();
        }

        private void FirePizza()
        {
            GameObject pizzaInstance = Instantiate(_pizzaPrefab, _firePoint.position, transform.rotation);
            pizzaInstance.SetActive(true);
        }

        private void OnDestroy()
        {
            if (_fireAction != null)
                _fireAction.performed -= HandleFireActionPerformed;
            
            _fireAction?.Disable();
        }
    }
}