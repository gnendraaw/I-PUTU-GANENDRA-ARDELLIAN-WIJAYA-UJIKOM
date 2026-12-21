using UnityEngine;

namespace GDPP3.UJIKOM.Movement
{
    [RequireComponent(typeof(PlayerInputReader))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float _moveSpeed = 12f;
        [SerializeField] private float _maxRightPosition = 8.6f;
        [SerializeField] private float _maxLeftPosition = -8.6f;

        private PlayerInputReader _inputReader;

        private void Awake()
        {
            _inputReader = GetComponent<PlayerInputReader>();
        }

        private void Update()
        {
            float horizontal = _inputReader ? _inputReader.MoveAxis.x : 0f;
            
            Vector3 velocity = Vector3.right * horizontal * _moveSpeed * Time.deltaTime;
            Vector3 target =  transform.position + velocity;
            target.x = Mathf.Clamp(target.x, _maxLeftPosition, _maxRightPosition);
            transform.position = target;
        }
    }
}