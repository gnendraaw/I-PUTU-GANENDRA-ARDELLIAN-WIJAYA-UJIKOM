using GDPP3.UJIKOM.Gameplay;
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
        private bool _canMove;

        private void Awake()
        {
            _inputReader = GetComponent<PlayerInputReader>();
            _canMove = true;
        }

        private void OnEnable()
        {
            GameplayManager.OnGameOver += HandleGameOver;
        }

        private void HandleGameOver()
        {
            _canMove = false;
        }

        private void Update()
        {
            if (!_canMove) return;
            
            float horizontal = _inputReader ? _inputReader.MoveAxis.x : 0f;
            
            Vector3 velocity = Vector3.right * horizontal * _moveSpeed * Time.deltaTime;
            Vector3 target =  transform.position + velocity;
            target.x = Mathf.Clamp(target.x, _maxLeftPosition, _maxRightPosition);
            transform.position = target;
        }
        
        private void OnDisable()
        {
            GameplayManager.OnGameOver -= HandleGameOver;
        }
    }
}